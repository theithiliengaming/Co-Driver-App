using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Uplink.Capture;

public sealed class CapturePlayCapture : IRoiCapture, IDisposable
{
	private readonly FileStream[] _packs;

	private readonly string[] _looseFiles;

	private readonly byte[] _record;

	private readonly byte[] _pixels;

	private readonly bool _loose;

	private readonly bool _loop;

	private readonly int _recordSize;

	private int _cursor;

	private bool _ended;

	public BoxCaptureManifest Manifest { get; }

	public DateTime[] Stamps { get; }

	public int FrameCount => Stamps.Length;

	public long Served { get; private set; }

	public int Cursor => _cursor;

	public string Name => $"playback ({Manifest.CaptureId}, {FrameCount} frames)";

	public bool IsLive => false;

	public bool Calibrating { get; set; }

	private CapturePlayCapture(BoxCaptureManifest manifest, DateTime[] stamps, FileStream[] packs, string[] looseFiles, bool loose, int recordSize, bool loop)
	{
		Manifest = manifest;
		Stamps = stamps;
		_packs = packs;
		_looseFiles = looseFiles;
		_loose = loose;
		_recordSize = recordSize;
		_loop = loop;
		_record = new byte[recordSize];
		_pixels = new byte[recordSize - 32];
	}

	public void Rewind()
	{
		_cursor = 0;
		_ended = false;
	}

	public static bool TryOpen(string folder, bool loop, out CapturePlayCapture? capture, out string? problem)
	{
		capture = null;
		if (!BoxManifestFile.TryLoad(folder, out BoxCaptureManifest manifest, out problem))
		{
			return false;
		}
		DateTime[] array = ReadStamps(folder, out problem);
		if (array == null)
		{
			return false;
		}
		if (array.Length == 0)
		{
			problem = folder + " has an index with no frames in it";
			return false;
		}
		FileStream[] array2 = Array.Empty<FileStream>();
		string[] array3 = Array.Empty<string>();
		try
		{
			int recordSize;
			if (manifest.Loose)
			{
				array3 = Directory.EnumerateFiles(Path.Combine(folder, "frames"), "*.box").OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase).ToArray();
				if (array3.Length == 0)
				{
					problem = folder + " says it is a loose capture but its frames folder is empty";
					return false;
				}
				recordSize = (int)new FileInfo(array3[0]).Length;
			}
			else
			{
				array2 = (from p in Directory.EnumerateFiles(folder, "*.boxpack").OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase)
					select new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.Read, 1048576)).ToArray();
				if (array2.Length == 0)
				{
					problem = folder + " has no .boxpack files in it";
					return false;
				}
				byte[] array4 = new byte[32];
				int num = array2[0].Read(array4, 0, array4.Length);
				if (num < array4.Length)
				{
					problem = $"{folder}: the first pack is {num} bytes, which is not a whole box header - " + "a capture that is still being written has nothing to replay yet";
					FileStream[] array5 = array2;
					for (int num2 = 0; num2 < array5.Length; num2++)
					{
						array5[num2].Dispose();
					}
					return false;
				}
				if (!BoxFrameFormat.TryReadHeader(array4, out var header, out problem))
				{
					problem = folder + ": the first pack does not start with a box record - " + problem;
					FileStream[] array5 = array2;
					for (int num2 = 0; num2 < array5.Length; num2++)
					{
						array5[num2].Dispose();
					}
					return false;
				}
				recordSize = header.RecordLength;
			}
			capture = new CapturePlayCapture(manifest, array, array2, array3, manifest.Loose, recordSize, loop);
			problem = null;
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			FileStream[] array5 = array2;
			for (int num2 = 0; num2 < array5.Length; num2++)
			{
				array5[num2].Dispose();
			}
			problem = "could not open " + folder + ": " + ex.Message;
			return false;
		}
	}

	public CaptureResult Capture(out ReadOnlySpan<byte> bgra)
	{
		bgra = default;
		if (FrameCount == 0)
		{
			return CaptureResult.Failed("this capture has no frames");
		}
		int num = (int)(Calibrating ? (Served * Math.Max(1, FrameCount / 6) % FrameCount) : _cursor);
		if (!Calibrating && _cursor >= FrameCount)
		{
			if (!_loop)
			{
				if (!_ended)
				{
					_ended = true;
					return CaptureResult.Failed($"end of capture: {Served} frames played");
				}
				return CaptureResult.Failed("end of capture");
			}
			_cursor = 0;
			num = 0;
		}
		if (!TryReadRecord(num, out string problem))
		{
			return CaptureResult.Failed(problem);
		}
		if (!BoxFrameFormat.TryReadHeader(_record, out BoxFrameFormat.Header header, out problem))
		{
			return CaptureResult.Failed($"frame {num}: {problem}");
		}
		int num2 = header.Stride * header.Height;
		if (header.HeaderLength + num2 > _record.Length)
		{
			return CaptureResult.Failed($"frame {num} needs {header.HeaderLength + num2} bytes, the records here are {_record.Length}");
		}
		Array.Copy(_record, header.HeaderLength, _pixels, 0, num2);
		bgra = new ReadOnlySpan<byte>(_pixels, 0, num2);
		Served++;
		if (!Calibrating)
		{
			_cursor++;
		}
		return new CaptureResult(Ok: true, header.Width, header.Height, header.Stride, null);
	}

	public DateTime PeekNextStampUtc()
	{
		if (FrameCount == 0)
		{
			return DateTime.UtcNow;
		}
		int num = Math.Min(_cursor, FrameCount - 1);
		return Stamps[num];
	}

	public void Dispose()
	{
		FileStream[] packs = _packs;
		for (int i = 0; i < packs.Length; i++)
		{
			packs[i].Dispose();
		}
	}

	private bool TryReadRecord(int index, out string? problem)
	{
		problem = null;
		try
		{
			if (_loose)
			{
				if (index >= _looseFiles.Length)
				{
					problem = $"frame {index} is not on disk";
					return false;
				}
				using FileStream stream = new FileStream(_looseFiles[index], FileMode.Open, FileAccess.Read, FileShare.Read);
				return Fill(stream, 0L, out problem);
			}
			long num = ((_packs.Length != 0) ? Math.Max(1L, _packs[0].Length / _recordSize) : 1);
			int num2 = (int)(index / num);
			long offset = index % num * _recordSize;
			if (num2 >= _packs.Length)
			{
				problem = $"frame {index} is past the end of the last pack";
				return false;
			}
			return Fill(_packs[num2], offset, out problem);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			problem = $"could not read frame {index}: {ex.Message}";
			return false;
		}
	}

	private bool Fill(FileStream stream, long offset, out string? problem)
	{
		stream.Seek(offset, SeekOrigin.Begin);
		int i;
		int num;
		for (i = 0; i < _record.Length; i += num)
		{
			num = stream.Read(_record, i, _record.Length - i);
			if (num <= 0)
			{
				break;
			}
		}
		if (i < 32)
		{
			problem = $"only {i} bytes at offset {offset}, which is not a whole record";
			return false;
		}
		problem = null;
		return true;
	}

	private static DateTime[]? ReadStamps(string folder, out string? problem)
	{
		string text = Path.Combine(folder, "frames.csv");
		if (!File.Exists(text))
		{
			problem = "no frames.csv in " + folder;
			return null;
		}
		try
		{
			List<DateTime> list = new List<DateTime>();
			foreach (string item in File.ReadLines(text))
			{
				if (item.Length == 0 || item[0] == '#' || item.StartsWith("frame,", StringComparison.Ordinal))
				{
					continue;
				}
				int num = 0;
				for (int i = 0; i < 4; i++)
				{
					int num2 = item.IndexOf(',', num);
					if (num2 < 0)
					{
						num = -1;
						break;
					}
					num = num2 + 1;
				}
				if (num >= 0)
				{
					int num3 = item.IndexOf(',', num);
					string text2;
					if (num3 >= 0)
					{
						int num4 = num;
						text2 = item.Substring(num4, num3 - num4);
					}
					else
					{
						text2 = item.Substring(num);
					}
					if (DateTime.TryParse(text2.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
					{
						list.Add(result);
					}
				}
			}
			problem = null;
			return list.ToArray();
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			problem = "could not read " + text + ": " + ex.Message;
			return null;
		}
	}
}
