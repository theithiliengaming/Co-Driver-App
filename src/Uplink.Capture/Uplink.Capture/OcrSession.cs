using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Uplink.Contracts;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class OcrSession : IRecorderObserver, IDisposable
{
	private readonly record struct Tally(long Seen, long NoPosition, long Dropped, long Late, long Failed, long Behind);

	private sealed class OutputLog(SessionLogFile file, IDisposable attachment, Tally start) : IDisposable
	{
		public SessionLogFile File => file;

		public Tally Start => start;

		public void Dispose()
		{
			attachment.Dispose();
			file.Dispose();
		}
	}

	private readonly object _gate = new object();

	private readonly ISessionEnvironment _environment;

	private CancellationTokenSource? _cts;

	private Thread? _thread;

	private RecorderLoop? _loop;

	private IRoiCapture? _capture;

	private RecordingBoxCapture? _boxes;

	private PreparedSession? _prepared;

	private SessionState _state;

	private PositionSample? _latest;

	private long _samplesSeen;

	private long _samplesAccepted;

	private long _samplesWithoutPosition;

	private long _samplesWithUnresolvedLayout;

	private string? _lastError;

	private string? _lastNotice;

	private string? _lastRunDirectory;

	private Stopwatch? _clock;

	private OutputLog? _runLog;

	private OutputLog? _boxLog;

	private StartStep? _startStep;

	private string? _hudNote;

	public IRecorderObserver? Observer { get; set; }

	public BoxCaptureWriter? Boxes
	{
		get
		{
			lock (_gate)
			{
				return _boxes?.Writer;
			}
		}
	}

	public CapturePlayCapture? CapturePlay
	{
		get
		{
			lock (_gate)
			{
				return (_capture as CapturePlayCapture) ?? ((object?)_boxes as CapturePlayCapture);
			}
		}
	}

	public SessionState State
	{
		get
		{
			lock (_gate)
			{
				return _state;
			}
		}
	}

	public string? LastError
	{
		get
		{
			lock (_gate)
			{
				return _lastError;
			}
		}
	}

	public SessionLog Messages { get; } = new SessionLog();

	public StartStep? StartProgress
	{
		get
		{
			lock (_gate)
			{
				return _startStep;
			}
		}
	}

	public string? HudNote
	{
		get
		{
			lock (_gate)
			{
				return _hudNote;
			}
		}
	}

	public long SamplesSeen
	{
		get
		{
			lock (_gate)
			{
				return _samplesSeen;
			}
		}
	}

	public long SamplesWithoutPosition
	{
		get
		{
			lock (_gate)
			{
				return _samplesWithoutPosition;
			}
		}
	}

	public long SamplesWithUnresolvedLayout
	{
		get
		{
			lock (_gate)
			{
				return _samplesWithUnresolvedLayout;
			}
		}
	}

	public double EffectiveHz
	{
		get
		{
			lock (_gate)
			{
				double num = _clock?.Elapsed.TotalSeconds ?? 0.0;
				return (num > 0.25) ? ((double)_samplesSeen / num) : 0.0;
			}
		}
	}

	public FrameTimings? Timings
	{
		get
		{
			lock (_gate)
			{
				return _loop?.Timings;
			}
		}
	}

	public bool CaptureFailing
	{
		get
		{
			lock (_gate)
			{
				return _loop?.CaptureFailing ?? false;
			}
		}
	}

	public DecodeErrorCounts? DecodeErrors
	{
		get
		{
			lock (_gate)
			{
				return _loop?.DecodeErrors;
			}
		}
	}

	public bool IsRecording
	{
		get
		{
			lock (_gate)
			{
				return _loop?.CurrentRun != null;
			}
		}
	}

	public string? RunDirectory
	{
		get
		{
			lock (_gate)
			{
				return _loop?.CurrentRun?.RunDirectory ?? _lastRunDirectory;
			}
		}
	}

	public long RunSamples
	{
		get
		{
			lock (_gate)
			{
				return (_loop?.CurrentRun?.SamplesWritten).GetValueOrDefault();
			}
		}
	}

	private Tally CurrentTally()
	{
		FrameTimings timings = Timings;
		lock (_gate)
		{
			return new Tally(_samplesSeen, _samplesWithoutPosition, timings?.Dropped ?? 0, timings?.DroppedLate ?? 0, timings?.DroppedCaptureFailed ?? 0, timings?.DroppedQueueFull ?? 0);
		}
	}

	private OutputLog? OpenOutputLog(string path, IEnumerable<string> header)
	{
		SessionLogFile sessionLogFile = SessionLogFile.TryOpen(path, overwrite: false, out string error);
		if (sessionLogFile == null)
		{
			Messages.Add(MessageLevel.Warning, "no log could be written at " + path + ": " + error);
			return null;
		}
		foreach (string item in header)
		{
			sessionLogFile.Write(new SessionMessage(DateTime.Now, MessageLevel.Info, item));
		}
		return new OutputLog(sessionLogFile, Messages.Attach(sessionLogFile), CurrentTally());
	}

	private void CloseOutputLog(OutputLog? log, string what, long? rows)
	{
		if (log != null)
		{
			Tally start = log.Start;
			Tally tally = CurrentTally();
			string text;
			IFormatProvider invariantCulture;
			if (rows.HasValue)
			{
				long valueOrDefault = rows.GetValueOrDefault();
				invariantCulture = CultureInfo.InvariantCulture;
				IFormatProvider provider = invariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(15, 1, invariantCulture);
				handler.AppendFormatted(valueOrDefault, "N0");
				handler.AppendLiteral(" rows written, ");
				text = string.Create(provider, ref handler);
			}
			else
			{
				text = "";
			}
			string value = text;
			SessionLog messages = Messages;
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider2 = invariantCulture;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(93, 8, invariantCulture);
			handler2.AppendFormatted(what);
			handler2.AppendLiteral(" closed: ");
			handler2.AppendFormatted(value);
			handler2.AppendFormatted(tally.Seen - start.Seen, "N0");
			handler2.AppendLiteral(" frames decoded, ");
			handler2.AppendFormatted(tally.NoPosition - start.NoPosition, "N0");
			handler2.AppendLiteral(" without a position, ");
			handler2.AppendFormatted(tally.Dropped - start.Dropped, "N0");
			handler2.AppendLiteral(" dropped ");
			handler2.AppendLiteral("(");
			handler2.AppendFormatted(tally.Late - start.Late, "N0");
			handler2.AppendLiteral(" late, ");
			handler2.AppendFormatted(tally.Failed - start.Failed, "N0");
			handler2.AppendLiteral(" grab failed, ");
			handler2.AppendFormatted(tally.Behind - start.Behind, "N0");
			handler2.AppendLiteral(" decode behind)");
			messages.Add(MessageLevel.Info, string.Create(provider2, ref handler2));
			log.Dispose();
		}
	}

	private static List<string> EngineHeader(PreparedSession prepared)
	{
		List<string> list = new List<string>();
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(21, 2, invariantCulture);
		handler.AppendLiteral("engine: ");
		handler.AppendFormatted(prepared.Options.RateHz);
		handler.AppendLiteral(" Hz, capture ");
		handler.AppendFormatted(prepared.Capture.Name);
		list.Add(string.Create(invariantCulture, ref handler));
		list.Add("clock: " + ClockNote(prepared.Options.Time.Detail, prepared.Capture));
		List<string> list2 = list;
		string hudNote = prepared.HudNote;
		if (hudNote != null && hudNote.Length > 0)
		{
			list2.Add("HUD: " + hudNote);
		}
		return list2;
	}

	public OcrSession(ISessionEnvironment environment)
	{
		_environment = environment;
	}

	private void SetError(string error)
	{
		lock (_gate)
		{
			_lastError = error;
		}
		Messages.Add(MessageLevel.Error, error);
	}

	public bool TryGetLatest([NotNullWhen(true)] out PositionSample? sample)
	{
		lock (_gate)
		{
			sample = _latest;
			return (object)sample != null;
		}
	}

	public static bool IsUsableZone(string? zone, bool allowUnnamed, out string reason)
	{
		reason = "";
		if (string.IsNullOrWhiteSpace(zone))
		{
			if (allowUnnamed)
			{
				return true;
			}
			reason = "Name the container first. Local coordinates are measured from its centre, so a run without one cannot be compared with anything.";
			return false;
		}
		if (zone.Trim().Equals("UNDECLARED", StringComparison.OrdinalIgnoreCase))
		{
			reason = "\"UNDECLARED\" is the placeholder for a missing container, not a name.";
			return false;
		}
		if (zone.IndexOfAny('\r', '\n') >= 0)
		{
			reason = "A container name cannot contain a line break - it is written into the file header.";
			return false;
		}
		return true;
	}

	public bool TryStartRun(RunRequest request, out string error)
	{
		if (!IsUsableZone(request.Zone, request.AllowUnnamedContainer, out error))
		{
			SetError(error);
			return false;
		}
		RecorderLoop loop;
		PreparedSession prepared;
		lock (_gate)
		{
			if (_state != SessionState.Running || _loop == null || (object)_prepared == null)
			{
				error = "The OCR engine is not running, so there is nothing to record.";
				return false;
			}
			if (_loop.CurrentRun != null)
			{
				error = "Already recording.";
				return false;
			}
			string runRefusal = _prepared.RunRefusal;
			if (runRefusal != null && runRefusal.Length > 0)
			{
				error = runRefusal;
				return false;
			}
			loop = _loop;
			prepared = _prepared;
		}
		try
		{
			CsvRunWriter csvRunWriter = prepared.NewRunWriter(request);
			csvRunWriter.SetZoneLabel(string.IsNullOrWhiteSpace(request.Zone) ? "UNDECLARED" : request.Zone.Trim());
			csvRunWriter.SetClockNote(ClockNote(prepared.Options.Time.Detail, prepared.Capture));
			loop.AttachRun(csvRunWriter, string.IsNullOrWhiteSpace(request.Zone) ? new Func<PositionSample, string>(NameFromContainer) : null);
			lock (_gate)
			{
				_lastRunDirectory = csvRunWriter.RunDirectory;
				if (_state == SessionState.Running)
				{
					_lastError = null;
				}
			}
			List<string> list = EngineHeader(prepared);
			list.Insert(0, $"run {csvRunWriter.RunId} ({csvRunWriter.Visibility.ToString().ToLowerInvariant()}) in {csvRunWriter.RunDirectory}");
			OutputLog value = OpenOutputLog(Path.Combine(csvRunWriter.RunDirectory, csvRunWriter.RunId + ".log"), list);
			CloseOutputLog(Interlocked.Exchange(ref _runLog, value), "run", null);
			Messages.Add(MessageLevel.Info, "run " + csvRunWriter.RunId + " started");
			error = "";
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? true : false)
		{
			error = ex.Message;
			SetError(error);
			return false;
		}
	}

	public static string ClockNote(string clockDetail, IRoiCapture capture)
	{
		if (!capture.StampsAtPresentation)
		{
			return clockDetail;
		}
		return clockDetail + "; stamped when the game presented the frame (Windows.Graphics.Capture)";
	}

	public static string? NameFromContainer(PositionSample sample)
	{
		string containerName = sample.ContainerName;
		if (containerName == null || containerName.Length <= 0)
		{
			return sample.ContainerClassification;
		}
		return containerName;
	}

	public void NoteRun(string text)
	{
		RecorderLoop loop;
		lock (_gate)
		{
			loop = _loop;
		}
		loop?.CurrentRun?.Note(text);
	}

	public void StopRun()
	{
		RecorderLoop loop;
		lock (_gate)
		{
			loop = _loop;
		}
		CsvRunWriter csvRunWriter = loop?.DetachRun();
		if (csvRunWriter != null)
		{
			csvRunWriter.Flush();
			csvRunWriter.Dispose();
			CloseOutputLog(Interlocked.Exchange(ref _runLog, null), "run " + csvRunWriter.RunId, csvRunWriter.SamplesWritten);
		}
	}

	public bool TryStartBoxes(BoxCaptureRequest request, out string error)
	{
		RecordingBoxCapture boxes;
		PreparedSession prepared;
		lock (_gate)
		{
			if (_state != SessionState.Running)
			{
				error = "The OCR engine is not running, so there are no frames to save.";
				return false;
			}
			boxes = _boxes;
			prepared = _prepared;
		}
		if (boxes == null || prepared?.NewBoxWriter == null)
		{
			error = "This session cannot save boxes - it is replaying stored ones.";
			return false;
		}
		if (boxes.Writer != null)
		{
			error = "Already saving boxes.";
			return false;
		}
		try
		{
			var (boxCaptureWriter2, num2) = prepared.NewBoxWriter(request);
			boxes.Attach(boxCaptureWriter2, num2);
			List<string> list = EngineHeader(prepared);
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(30, 2, invariantCulture);
			handler.AppendLiteral("box capture in ");
			handler.AppendFormatted(boxCaptureWriter2.Folder);
			handler.AppendLiteral(", one frame in ");
			handler.AppendFormatted(num2);
			list.Insert(0, string.Create(invariantCulture, ref handler));
			OutputLog value = OpenOutputLog(Path.Combine(boxCaptureWriter2.Folder, "capture.log"), list);
			CloseOutputLog(Interlocked.Exchange(ref _boxLog, value), "box capture", null);
			Messages.Add(MessageLevel.Info, "box capture started in " + boxCaptureWriter2.Folder);
			error = "";
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			error = ex.Message;
			SetError(error);
			return false;
		}
	}

	public void StopBoxes()
	{
		RecordingBoxCapture boxes;
		lock (_gate)
		{
			boxes = _boxes;
		}
		BoxCaptureWriter boxCaptureWriter = boxes?.Detach();
		boxCaptureWriter?.Dispose();
		if (boxCaptureWriter != null)
		{
			CloseBoxLog(boxCaptureWriter);
		}
	}

	private void CloseBoxLog(BoxCaptureWriter writer)
	{
		OutputLog outputLog = Interlocked.Exchange(ref _boxLog, null);
		if (outputLog != null)
		{
			SessionLogFile file = outputLog.File;
			DateTime now = DateTime.Now;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(33, 2, invariantCulture);
			handler.AppendLiteral("boxes on disk ");
			handler.AppendFormatted(writer.Written, "N0");
			handler.AppendLiteral(", not kept up with ");
			handler.AppendFormatted(writer.Dropped, "N0");
			file.Write(new SessionMessage(now, MessageLevel.Info, string.Create(invariantCulture, ref handler)));
			CloseOutputLog(outputLog, "box capture", null);
		}
	}

	public bool TryStart(SessionRequest request, out string error)
	{
		bool flag;
		lock (_gate)
		{
			SessionState state = _state;
			flag = (uint)(state - 1) <= 1u;
			if (flag)
			{
				error = "The OCR engine is already running.";
				flag = false;
				goto IL_02c0;
			}
			_state = SessionState.Starting;
			_lastError = null;
			_startStep = null;
		}
		Messages.Add(MessageLevel.Info, "OCR engine starting");
		Action<StartStep> callerProgress = request.Progress;
		IRoiCapture roiCapture = null;
		try
		{
			PreparedSession preparedSession = _environment.Prepare(request with
			{
				Progress = Step
			});
			roiCapture = preparedSession.Capture;
			RecorderLoop loop = new RecorderLoop(roiCapture, preparedSession.Decoder, preparedSession.Options, this);
			CancellationTokenSource cts = new CancellationTokenSource();
			Thread thread = new Thread(() =>
			{
				RunLoop(loop, cts.Token);
			})
			{
				IsBackground = true,
				Name = "uplink-capture",
				// Mostly asleep between grabs; WGC stamps frames when the game presents them, so normal priority keeps
				// timing exact without competing with the game.
				Priority = ThreadPriority.Normal
			};
			lock (_gate)
			{
				_capture = roiCapture;
				_loop = loop;
				_cts = cts;
				_thread = thread;
				_prepared = preparedSession;
				_hudNote = preparedSession.HudNote;
				_startStep = null;
				_boxes = roiCapture as RecordingBoxCapture;
				_samplesSeen = (_samplesAccepted = (_samplesWithoutPosition = 0L));
				_samplesWithUnresolvedLayout = 0L;
				_latest = null;
				_clock = Stopwatch.StartNew();
				_state = SessionState.Running;
				thread.Start();
			}
			string hudNote = preparedSession.HudNote;
			if (hudNote != null && hudNote.Length > 0)
			{
				Messages.Add(MessageLevel.Info, hudNote);
			}
			Messages.Add(MessageLevel.Info, "OCR engine running");
			error = "";
			flag = true;
		}
		catch (Exception ex)
		{
			roiCapture?.Dispose();
			lock (_gate)
			{
				_state = SessionState.Failed;
				_lastError = ex.Message;
				_startStep = null;
				_capture = null;
				_loop = null;
				_boxes = null;
				_prepared = null;
			}
			Messages.Add(MessageLevel.Error, ex.Message);
			error = ex.Message;
			flag = false;
		}
		goto IL_02c0;
		IL_02c0:
		return flag;
		void Step(StartStep step)
		{
			lock (_gate)
			{
				_startStep = step;
			}
			Messages.Add(MessageLevel.Info, $"step {step.Number}/{step.Of}: {step.Describe()}");
			callerProgress?.Invoke(step);
		}
	}

	private void RunLoop(RecorderLoop loop, CancellationToken token)
	{
		Exception failure = null;
		try
		{
			loop.Run(token);
			lock (_gate)
			{
				if (_state == SessionState.Running)
				{
					_state = SessionState.Stopping;
				}
			}
		}
		catch (Exception ex)
		{
			failure = ex;
			lock (_gate)
			{
				_state = SessionState.Stopping;
			}
		}
		finally
		{
			Cleanup(failure);
		}
	}

	public void Stop()
	{
		Thread thread;
		lock (_gate)
		{
			SessionState state = _state;
			if ((uint)(state - 1) > 1u)
			{
				return;
			}
			_state = SessionState.Stopping;
			_cts?.Cancel();
			thread = _thread;
		}
		thread?.Join(TimeSpan.FromSeconds(5L));
	}

	private void Cleanup(Exception? failure = null)
	{
		CsvRunWriter csvRunWriter = _loop?.DetachRun();
		csvRunWriter?.Flush();
		csvRunWriter?.Dispose();
		if (failure != null)
		{
			Messages.Add(MessageLevel.Error, failure.Message);
		}
		if (csvRunWriter != null)
		{
			CloseOutputLog(Interlocked.Exchange(ref _runLog, null), "run " + csvRunWriter.RunId, csvRunWriter.SamplesWritten);
		}
		BoxCaptureWriter boxCaptureWriter;
		lock (_gate)
		{
			boxCaptureWriter = _boxes?.Writer;
		}
		lock (_gate)
		{
			if (csvRunWriter != null)
			{
				_lastRunDirectory = csvRunWriter.RunDirectory;
			}
			_capture?.Dispose();
			_cts?.Dispose();
			_cts = null;
			_thread = null;
			_boxes = null;
			_capture = null;
			_prepared = null;
			_clock?.Stop();
			if (failure != null)
			{
				_state = SessionState.Failed;
				_lastError = failure.Message;
			}
			else if (_state != SessionState.Failed)
			{
				_state = SessionState.Off;
			}
		}
		if (boxCaptureWriter != null)
		{
			CloseBoxLog(boxCaptureWriter);
		}
	}

	void IRecorderObserver.Sample(PositionSample sample, bool accepted)
	{
		RecordingBoxCapture boxes;
		lock (_gate)
		{
			_latest = sample;
			_samplesSeen++;
			if (accepted)
			{
				_samplesAccepted++;
			}
			if (!sample.HasPosition)
			{
				_samplesWithoutPosition++;
			}
			if (sample.Flags.HasFlag(SampleFlags.LayoutUnresolved))
			{
				_samplesWithUnresolvedLayout++;
			}
			boxes = _boxes;
		}
		boxes?.NoteDecode(sample);
		Observer?.Sample(sample, accepted);
	}

	void IRecorderObserver.Notice(RecorderNotice kind, string message)
	{
		lock (_gate)
		{
			_lastNotice = message;
		}
		Messages.Add((kind != RecorderNotice.CaptureRecovered) ? MessageLevel.Warning : MessageLevel.Info, message, kind);
		Observer?.Notice(kind, message);
	}

	void IRecorderObserver.Timing(string report)
	{
		Observer?.Timing(report);
	}

	public void Dispose()
	{
		Stop();
	}
}
