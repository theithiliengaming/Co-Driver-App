using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Uplink.Capture;

public sealed class SessionLogFile : ISessionLogSink, IDisposable
{
	private readonly Channel<string> _queue = Channel.CreateBounded<string>(new BoundedChannelOptions(4096)
	{
		FullMode = BoundedChannelFullMode.Wait,
		SingleReader = true,
		SingleWriter = false
	});

	private readonly StreamWriter _file;

	private readonly Task _writer;

	private long _dropped;

	private int _disposed;

	[CompilerGenerated]
	private readonly string FilePath__BackingField;

	public long Dropped => Interlocked.Read(in _dropped);

	public SessionLogFile(string path, bool overwrite)
	{
		FilePath__BackingField = path;
		string directoryName = Path.GetDirectoryName(path);
		if (directoryName != null && directoryName.Length > 0)
		{
			Directory.CreateDirectory(directoryName);
		}
		_file = new StreamWriter(new FileStream(path, overwrite ? FileMode.Create : FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		_writer = Task.Run((Func<Task?>)WriteLoop);
	}

	public static SessionLogFile? TryOpen(string path, bool overwrite, out string error)
	{
		try
		{
			error = "";
			return new SessionLogFile(path, overwrite);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) ? true : false)
		{
			error = ex.Message;
			return null;
		}
	}

	public void Write(SessionMessage message)
	{
		Line(Format(message));
	}

	public void Line(string text)
	{
		if (Volatile.Read(in _disposed) == 0 && !_queue.Writer.TryWrite(text))
		{
			Interlocked.Increment(ref _dropped);
		}
	}

	public static string Format(SessionMessage message)
	{
		MessageLevel level = message.Level;
		string text = message.At.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + level switch
		{
			MessageLevel.Error => "ERROR", 
			MessageLevel.Warning => "WARN ", 
			_ => "INFO ", 
		} + " ";
		string text2 = message.Text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n');
		return text + text2.Replace("\n", "\r\n" + new string(' ', text.Length), StringComparison.Ordinal);
	}

	private async Task WriteLoop()
	{
		ChannelReader<string> reader = _queue.Reader;
		try
		{
			while (await reader.WaitToReadAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				string item;
				while (reader.TryRead(out item))
				{
					await _file.WriteLineAsync(item).ConfigureAwait(continueOnCapturedContext: false);
				}
				await _file.FlushAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is ObjectDisposedException) ? true : false)
		{
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0)
		{
			return;
		}
		_queue.Writer.TryComplete();
		bool flag = _writer.Wait(TimeSpan.FromSeconds(2L));
		try
		{
			if (flag && Dropped > 0)
			{
				StreamWriter file = _file;
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(54, 1, invariantCulture);
				handler.AppendLiteral("(");
				handler.AppendFormatted(Dropped);
				handler.AppendLiteral(" line(s) were not written: the log could not keep up)");
				file.WriteLine(string.Create(invariantCulture, ref handler));
			}
			_file.Dispose();
		}
		catch (Exception ex) when ((ex is IOException || ex is ObjectDisposedException) ? true : false)
		{
		}
	}
}
