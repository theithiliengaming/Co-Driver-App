using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using Uplink.Contracts;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class BoxCaptureWriter : IDisposable
{
	private readonly record struct Pending(byte[] Buffer, int Length, int Width, int Height, int Stride, DateTime StampedAtUtc, int SessionFrame);

	private sealed class Row(int index, string file, long offset, int sessionFrame, long stampTicks)
	{
		public int Index { get; } = index;

		public string File { get; } = file;

		public long Offset { get; } = offset;

		public int SessionFrame { get; } = sessionFrame;

		public long StampTicks { get; } = stampTicks;

		public PositionSample? Sample { get; set; }
	}

	private readonly Channel<Pending> _queue;

	private readonly Thread _thread;

	private readonly CancellationTokenSource _stopping = new CancellationTokenSource();

	private readonly bool _loose;

	private readonly StreamWriter _index;

	private readonly object _rowGate = new object();

	private readonly Queue<Row> _rows = new Queue<Row>();

	private FileStream? _pack;

	private int _packNumber;

	private long _packBytes;

	private int _frameIndex;

	private long _written;

	private long _dropped;

	private long _bytes;

	private long _unwritable;

	private int _rowsSinceFlush;

	private BoxCaptureManifest _manifest;

	private bool _disposed;

	public string Folder { get; }

	public long Written => Interlocked.Read(in _written);

	public long Dropped => Interlocked.Read(in _dropped);

	public long BytesOnDisk => Interlocked.Read(in _bytes);

	public BoxCaptureWriter(string folder, BoxCaptureManifest manifest, bool loose)
	{
		Folder = folder;
		_loose = loose;
		_manifest = manifest;
		Directory.CreateDirectory(folder);
		if (loose)
		{
			Directory.CreateDirectory(Path.Combine(folder, "frames"));
		}
		BoxManifestFile.Save(folder, manifest);
		_index = new StreamWriter(new FileStream(Path.Combine(folder, "frames.csv"), FileMode.Create, FileAccess.Write, FileShare.Read, 65536), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		WriteIndexHeader(manifest);
		_queue = Channel.CreateBounded<Pending>(new BoundedChannelOptions(32)
		{
			FullMode = BoundedChannelFullMode.Wait,
			SingleReader = true,
			SingleWriter = true
		});
		_thread = new Thread(WriteLoop)
		{
			IsBackground = true,
			Name = "pathfinder-box-writer"
		};
		_thread.Start();
	}

	public bool Offer(ReadOnlySpan<byte> bgra, int width, int height, int stride, DateTime stampedAtUtc, int sessionFrame)
	{
		int num = stride * height;
		if (bgra.Length < num)
		{
			return false;
		}
		byte[] array = ArrayPool<byte>.Shared.Rent(num);
		bgra.Slice(0, num).CopyTo(array);
		Pending item = new Pending(array, num, width, height, stride, stampedAtUtc, sessionFrame);
		if (_queue.Writer.TryWrite(item))
		{
			return true;
		}
		ArrayPool<byte>.Shared.Return(array);
		Interlocked.Increment(ref _dropped);
		return false;
	}

	public void NoteDecode(PositionSample sample)
	{
		if (_manifest.Zone.Length == 0)
		{
			string text = sample.ContainerName ?? sample.ContainerClassification;
			if (text != null && text.Length > 0)
			{
				_manifest = _manifest with
				{
					Zone = text
				};
			}
		}
		lock (_rowGate)
		{
			bool flag = false;
			foreach (Row row in _rows)
			{
				if (row.StampTicks == sample.TimestampUtc.Ticks)
				{
					row.Sample = sample;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				while (_rows.Count > 0 && (object)_rows.Peek().Sample != null)
				{
					Emit(_rows.Dequeue());
				}
			}
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		_queue.Writer.TryComplete();
		if (!_thread.Join(TimeSpan.FromSeconds(5L)))
		{
			_stopping.Cancel();
			_thread.Join(TimeSpan.FromSeconds(1L));
		}
		Pending item;
		while (_queue.Reader.TryRead(out item))
		{
			ArrayPool<byte>.Shared.Return(item.Buffer);
			Interlocked.Increment(ref _dropped);
		}
		lock (_rowGate)
		{
			while (_rows.Count > 0)
			{
				Emit(_rows.Dequeue());
			}
			_index.Flush();
			_index.Dispose();
		}
		_pack?.Dispose();
		_pack = null;
		_manifest = _manifest with
		{
			EndedAtUtc = DateTime.UtcNow,
			FrameCount = (int)Written,
			DroppedFrames = (int)Dropped
		};
		try
		{
			BoxManifestFile.Save(Folder, _manifest);
		}
		catch (IOException)
		{
		}
		_stopping.Dispose();
	}

	private void WriteLoop()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			while (_queue.Reader.WaitToReadAsync(_stopping.Token).AsTask().GetAwaiter()
				.GetResult())
			{
				Pending item;
				while (_queue.Reader.TryRead(out item))
				{
					try
					{
						WriteOne(item);
					}
					catch (IOException)
					{
						Interlocked.Increment(ref _dropped);
					}
					catch (UnauthorizedAccessException)
					{
						Interlocked.Increment(ref _dropped);
					}
					finally
					{
						ArrayPool<byte>.Shared.Return(item.Buffer);
					}
				}
				if (stopwatch.ElapsedMilliseconds >= 1000)
				{
					_pack?.Flush();
					stopwatch.Restart();
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (ChannelClosedException)
		{
		}
	}

	private void WriteOne(Pending pending)
	{
		int num = BoxFrameFormat.RecordSize(pending.Stride, pending.Height);
		byte[] array = ArrayPool<byte>.Shared.Rent(num);
		try
		{
			int index = _frameIndex++;
			BoxFrameFormat.Write(array, pending.Buffer.AsSpan(0, pending.Length), pending.Width, pending.Height, pending.Stride, pending.StampedAtUtc, index);
			string text;
			long offset;
			if (_loose)
			{
				text = Path.Combine("frames", index.ToString("D6", CultureInfo.InvariantCulture) + ".box");
				offset = 0L;
				using FileStream fileStream = new FileStream(Path.Combine(Folder, text), FileMode.Create, FileAccess.Write, FileShare.Read, num);
				fileStream.Write(array, 0, num);
			}
			else
			{
				if (_pack == null || _packBytes + num > 536870912)
				{
					RollPack();
				}
				text = PackName(_packNumber);
				offset = _packBytes;
				_pack.Write(array, 0, num);
				_packBytes += num;
				if (_packBytes == num)
				{
					_pack.Flush();
				}
			}
			lock (_rowGate)
			{
				_rows.Enqueue(new Row(index, text, offset, pending.SessionFrame, pending.StampedAtUtc.Ticks));
			}
			Interlocked.Increment(ref _written);
			Interlocked.Add(ref _bytes, num);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private void RollPack()
	{
		_pack?.Flush();
		_pack?.Dispose();
		if (_pack != null)
		{
			_packNumber++;
		}
		_pack = new FileStream(Path.Combine(Folder, PackName(_packNumber)), FileMode.Create, FileAccess.Write, FileShare.Read, 1048576, FileOptions.SequentialScan);
		_packBytes = 0L;
	}

	private static string PackName(int number)
	{
		return number.ToString("D4", CultureInfo.InvariantCulture) + ".boxpack";
	}

	private void WriteIndexHeader(BoxCaptureManifest manifest)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		_index.NewLine = "\r\n";
		_index.WriteLine($"# pathfinder boxes capture={manifest.CaptureId} version={manifest.Version} rate={manifest.BoxRateHz.ToString("0.###", invariantCulture)} box={manifest.Layout.Width}x{manifest.Layout.Height} format={manifest.PixelFormat}");
		_index.WriteLine("# clock=" + manifest.ClockNote);
		_index.WriteLine("# zone=" + ((manifest.Zone.Length > 0) ? manifest.Zone : "UNDECLARED"));
		_index.WriteLine("frame,file,offset,session_frame,utc,gx,gy,gz,lx,ly,lz,pitch,yaw,roll,fov,focal,fstop,flags,depth,cid,container");
	}

	private void Emit(Row row)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		PositionSample sample = row.Sample;
		string value;
		if ((object)sample != null && CsvSampleFormat.TryFormatLine(sample, out string line, out string _))
		{
			value = line;
		}
		else
		{
			if ((object)row.Sample != null)
			{
				Interlocked.Increment(ref _unwritable);
			}
			value = CsvSampleFormat.FormatLine(new PositionSample
			{
				TimestampUtc = new DateTime(row.StampTicks, DateTimeKind.Utc)
			});
		}
		_index.WriteLine($"{row.Index.ToString(invariantCulture)},{row.File},{row.Offset.ToString(invariantCulture)},{row.SessionFrame.ToString(invariantCulture)},{value}");
		if (++_rowsSinceFlush >= 100)
		{
			_index.Flush();
			_rowsSinceFlush = 0;
		}
	}
}
