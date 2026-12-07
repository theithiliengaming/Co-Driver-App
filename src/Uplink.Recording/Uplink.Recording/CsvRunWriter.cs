using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Recording;

public sealed class CsvRunWriter : IDisposable
{
	private readonly string _runDirectory;

	private readonly string _runId;

	private readonly int _rateHz;

	private readonly string _decoderVersion;

	private StreamWriter? _writer;

	private DateTime _currentHourUtc = DateTime.MinValue;

	private string? _zoneLabel;

	private readonly object _gate = new object();

	private readonly bool _ownFolder;

	private readonly RunVisibility _visibility;

	private string? _clockNote;

	private readonly List<string> _pendingNotes = new List<string>();

	public string RunDirectory => _runDirectory;

	public long SamplesWritten { get; private set; }

	public string? CurrentFile { get; private set; }

	public RunVisibility Visibility => _visibility;

	public string RunId => _runId;

	public long Rejected { get; private set; }

	public CsvRunWriter(string runsRoot, string runId, RunVisibility visibility, int rateHz, string decoderVersion)
	{
		if (!RunLayout.IsSafeRunId(runId))
		{
			throw new ArgumentException("unsafe run id: " + runId, "runId");
		}
		_runId = runId;
		_visibility = visibility;
		_rateHz = rateHz;
		_decoderVersion = decoderVersion;
		_runDirectory = RunLayout.FolderFor(runsRoot, visibility);
		Directory.CreateDirectory(_runDirectory);
	}

	public void SetClockNote(string? note)
	{
		lock (_gate)
		{
			_clockNote = note;
		}
	}

	public void SetZoneLabel(string? zone)
	{
		lock (_gate)
		{
			_zoneLabel = zone;
		}
	}

	public bool TryAppend(PositionSample sample, out string? reason)
	{
		if (!CsvSampleFormat.TryFormatLine(sample, out string line, out reason))
		{
			lock (_gate)
			{
				Rejected++;
			}
			return false;
		}
		lock (_gate)
		{
			RollIfNeeded(sample.TimestampUtc);
			_writer.WriteLine(line);
			SamplesWritten++;
		}
		return true;
	}

	public void Flush()
	{
		lock (_gate)
		{
			_writer?.Flush();
		}
	}

	public void Note(string text)
	{
		string text2 = "# " + text.Replace('\r', ' ').Replace('\n', ' ');
		lock (_gate)
		{
			if (_writer == null)
			{
				_pendingNotes.Add(text2);
			}
			else
			{
				_writer.WriteLine(text2);
			}
		}
	}

	private void RollIfNeeded(DateTime utc)
	{
		DateTime dateTime = new DateTime(utc.Year, utc.Month, utc.Day, utc.Hour, 0, 0, DateTimeKind.Utc);
		if (_writer != null && dateTime == _currentHourUtc)
		{
			return;
		}
		_writer?.Flush();
		_writer?.Dispose();
		_currentHourUtc = dateTime;
		CurrentFile = Path.Combine(_runDirectory, _ownFolder ? (RunLayout.HourStamp(dateTime) + ".csv") : RunLayout.FileName(_runId, dateTime));
		bool num = !File.Exists(CurrentFile) || new FileInfo(CurrentFile).Length == 0;
		_writer = new StreamWriter(new FileStream(CurrentFile, FileMode.Append, FileAccess.Write, FileShare.Read), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		if (num)
		{
			WriteHeader(dateTime);
		}
		foreach (string pendingNote in _pendingNotes)
		{
			_writer.WriteLine(pendingNote);
		}
		_pendingNotes.Clear();
	}

	private void WriteHeader(DateTime hourUtc)
	{
		StreamWriter? writer = _writer;
		writer.WriteLine($"# pathfinder run={_runId} hour={RunLayout.HourStamp(hourUtc)} rate={_rateHz} unit=km decimals={5} decoder={_decoderVersion} angles={"pitch,roll,yaw"} linewidth={CsvSampleFormat.LineWidth}");
		writer.WriteLine("# zone=" + (_zoneLabel ?? "UNDECLARED"));
		writer.WriteLine("# clock=" + (_clockNote ?? "UNKNOWN"));
		writer.WriteLine("utc,gx,gy,gz,lx,ly,lz,pitch,yaw,roll,fov,focal,fstop,flags,depth,cid,container");
	}

	public void Dispose()
	{
		lock (_gate)
		{
			_writer?.Flush();
			_writer?.Dispose();
			_writer = null;
		}
	}
}
