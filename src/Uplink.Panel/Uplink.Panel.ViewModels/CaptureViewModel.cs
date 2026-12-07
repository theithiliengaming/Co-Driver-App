using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Capture;

namespace Uplink.Panel.ViewModels;

public sealed class CaptureViewModel : ObservableObject
{
	private readonly OcrSession _session;

	private readonly Func<PanelSettings> _settings;

	private readonly Action<PanelSettings> _save;

	private readonly bool _loaded;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ArmedText")]
	private string _boxesRoot;

	[ObservableProperty]
	[NotifyPropertyChangedFor("SamplingText")]
	private double _fps;

	[ObservableProperty]
	private ObservableCollection<double> _rates;

	[ObservableProperty]
	private bool _loose;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanPlay", new string[] { "SelectedCaptureDetail", "ArmedText" })]
	private string? _selectedCapture;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ArmedText")]
	private bool _isPlayArmed;

	[ObservableProperty]
	private bool _recalibrate;

	[ObservableProperty]
	[NotifyPropertyChangedFor("LoopWarning")]
	private bool _loop;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanPlay", new string[] { "CanArm" })]
	private bool _isBusy;

	[ObservableProperty]
	private string? _error;

	[ObservableProperty]
	private string _status = "idle";

	private bool _boxesRootIsDerived;

	private bool _movingWithTheRunsRoot;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? refreshCapturesCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? disarmCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openFolderCommand;

	public string SamplingText
	{
		get
		{
			int trackingHz = _settings().TrackingHz;
			int num = BoxCapture.EveryNthFor(trackingHz, Fps);
			double num2 = (double)trackingHz / (double)num;
			PanelSettings panelSettings = _settings();
			string value = ((double)BoxFrameFormat.RecordSize(panelSettings.CaptureWidth * 4, panelSettings.CaptureHeight) * num2 / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture);
			return $"one frame in {num} of {trackingHz} Hz = {num2.ToString("0.##", CultureInfo.InvariantCulture)} fps, about {value} MB/s";
		}
	}

	public ObservableCollection<string> Captures { get; } = new ObservableCollection<string>();

	public string ArmedText
	{
		get
		{
			if (!IsPlayArmed)
			{
				return "Not armed. The engine reads the game, as it always does.";
			}
			string selectedCapture = SelectedCapture;
			if (selectedCapture == null || selectedCapture.Length <= 0)
			{
				return "ARMED to play, but no capture is selected - the engine will read the screen";
			}
			return "ARMED: the engine will read " + selectedCapture + " instead of the screen";
		}
	}

	public BoxCaptureRequest CaptureRequest => new BoxCaptureRequest
	{
		Root = BoxesRoot,
		Fps = Fps,
		Loose = Loose
	};

	public CapturePlayRequest? CapturePlayRequest
	{
		get
		{
			if (IsPlayArmed)
			{
				string selectedCapture = SelectedCapture;
				if (selectedCapture != null && selectedCapture.Length > 0)
				{
					return new CapturePlayRequest
					{
						Folder = Path.Combine(BoxesRoot, selectedCapture),
						Recalibrate = Recalibrate,
						Loop = Loop
					};
				}
			}
			return null;
		}
	}

	public string LoopWarning
	{
		get
		{
			if (!Loop)
			{
				return "";
			}
			return "Looping, so no run file - a second lap repeats the timestamps.";
		}
	}

	public bool CanPlay
	{
		get
		{
			string selectedCapture = SelectedCapture;
			if (selectedCapture != null && selectedCapture.Length > 0)
			{
				return !IsBusy;
			}
			return false;
		}
	}

	public string SelectedCaptureDetail
	{
		get
		{
			string selectedCapture = SelectedCapture;
			if (selectedCapture == null || selectedCapture.Length <= 0)
			{
				return "";
			}
			if (!BoxManifestFile.TryLoad(Path.Combine(BoxesRoot, selectedCapture), out BoxCaptureManifest manifest, out string problem))
			{
				return problem ?? "";
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return $"{manifest.FrameCount} frames at {manifest.BoxRateHz.ToString("0.##", invariantCulture)} fps" + ((manifest.DroppedFrames > 0) ? $" ({manifest.DroppedFrames} dropped)" : "") + $" · {manifest.Layout.Width}x{manifest.Layout.Height}" + $" · grid g={manifest.Layout.GlobalX0.ToString("0.###", invariantCulture)}/{manifest.Layout.GlobalBaseline}" + $" l={manifest.Layout.LocalX0.ToString("0.###", invariantCulture)}/{manifest.Layout.LocalBaseline}" + $" o={manifest.Layout.OrientationX0.ToString("0.###", invariantCulture)}/{manifest.Layout.OrientationBaseline}" + " · " + manifest.Zone + ((!manifest.EndedAtUtc.HasValue) ? " · did not close cleanly" : "");
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string BoxesRoot
	{
		get
		{
			return _boxesRoot;
		}
		[MemberNotNull("_boxesRoot")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_boxesRoot, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BoxesRoot);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ArmedText);
				_boxesRoot = value;
				OnBoxesRootChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BoxesRoot);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ArmedText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double Fps
	{
		get
		{
			return _fps;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_fps, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Fps);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SamplingText);
				_fps = value;
				OnFpsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Fps);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SamplingText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<double> Rates
	{
		get
		{
			return _rates;
		}
		[MemberNotNull("_rates")]
		set
		{
			if (!EqualityComparer<ObservableCollection<double>>.Default.Equals(_rates, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Rates);
				_rates = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Rates);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Loose
	{
		get
		{
			return _loose;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_loose, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Loose);
				_loose = value;
				OnLooseChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Loose);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? SelectedCapture
	{
		get
		{
			return _selectedCapture;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_selectedCapture, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedCapture);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanPlay);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedCaptureDetail);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ArmedText);
				_selectedCapture = value;
				OnSelectedCaptureChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedCapture);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanPlay);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedCaptureDetail);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ArmedText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPlayArmed
	{
		get
		{
			return _isPlayArmed;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPlayArmed, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPlayArmed);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ArmedText);
				_isPlayArmed = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPlayArmed);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ArmedText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Recalibrate
	{
		get
		{
			return _recalibrate;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_recalibrate, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Recalibrate);
				_recalibrate = value;
				OnRecalibrateChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Recalibrate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Loop
	{
		get
		{
			return _loop;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_loop, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Loop);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LoopWarning);
				_loop = value;
				OnLoopChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Loop);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LoopWarning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBusy, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBusy);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanPlay);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanArm);
				_isBusy = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBusy);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanPlay);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanArm);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Error
	{
		get
		{
			return _error;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_error, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Error);
				_error = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Error);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Status
	{
		get
		{
			return _status;
		}
		[MemberNotNull("_status")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_status, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Status);
				_status = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Status);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RefreshCapturesCommand => refreshCapturesCommand ?? (refreshCapturesCommand = new RelayCommand(RefreshCaptures));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DisarmCommand => disarmCommand ?? (disarmCommand = new RelayCommand(Disarm));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenFolderCommand => openFolderCommand ?? (openFolderCommand = new RelayCommand(OpenFolder));

	public CaptureViewModel(OcrSession session, Func<PanelSettings> settings, Action<PanelSettings> save)
	{
		_session = session;
		_settings = settings;
		_save = save;
		PanelSettings panelSettings = settings();
		_boxesRoot = PanelSettingsStore.ResolveBoxesRoot(panelSettings);
		string boxesRoot = panelSettings.BoxesRoot;
		_boxesRootIsDerived = boxesRoot == null || boxesRoot.Length <= 0;
		_fps = panelSettings.BoxCaptureFps;
		_loose = panelSettings.BoxCaptureLoose;
		_recalibrate = panelSettings.BoxPlayRecalibrate;
		_loop = panelSettings.BoxPlayLoop;
		_rates = new ObservableCollection<double>(BoxCapture.RatesFor(panelSettings.TrackingHz));
		RefreshCaptures();
		string lastBoxCapture = panelSettings.LastBoxCapture;
		if (lastBoxCapture != null && lastBoxCapture.Length > 0 && Captures.Contains(lastBoxCapture))
		{
			SelectedCapture = lastBoxCapture;
		}
		_loaded = true;
	}

	public void Refresh()
	{
		SessionState state = _session.State;
		bool flag = (uint)(state - 1) <= 1u;
		bool flag2 = (IsBusy = flag);
		CapturePlayCapture capturePlay = _session.CapturePlay;
		if (capturePlay != null)
		{
			Status = $"playing {capturePlay.Manifest.CaptureId} - frame {capturePlay.Cursor} of {capturePlay.FrameCount}, {_session.SamplesSeen} decoded";
			return;
		}
		BoxCaptureWriter boxes = _session.Boxes;
		if (boxes != null)
		{
			Status = $"capturing - {boxes.Written} boxes, {((double)boxes.BytesOnDisk / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture)} MB" + ((boxes.Dropped > 0) ? $", {boxes.Dropped} dropped" : "");
		}
		else
		{
			Status = (flag2 ? "engine running, no corpus - switch Capture on to save boxes" : "idle");
		}
	}

	[RelayCommand]
	public void RefreshCaptures()
	{
		string selectedCapture = SelectedCapture;
		Captures.Clear();
		foreach (string item in BoxCapture.ListCaptures(BoxesRoot))
		{
			Captures.Add(Path.GetFileName(item));
		}
		SelectedCapture = ((selectedCapture != null && selectedCapture.Length > 0 && Captures.Contains(selectedCapture)) ? selectedCapture : Captures.FirstOrDefault());
	}

	[RelayCommand]
	private void Disarm()
	{
		IsPlayArmed = false;
	}

	[RelayCommand]
	private void OpenFolder()
	{
		RevealResult revealResult = FolderLauncher.Reveal(BoxesRoot, create: true, "captures folder");
		if (!revealResult.Opened)
		{
			Error = revealResult.Message;
		}
	}

	public void RunsRootMovedTo(string runsRoot)
	{
		if (!_boxesRootIsDerived)
		{
			return;
		}
		_movingWithTheRunsRoot = true;
		try
		{
			BoxesRoot = BoxCapture.RootFor(runsRoot);
		}
		finally
		{
			_movingWithTheRunsRoot = false;
		}
	}

	private PanelSettings Remember()
	{
		PanelSettings panelSettings = _settings() with
		{
			BoxesRoot = (_boxesRootIsDerived ? "" : BoxesRoot),
			BoxCaptureFps = Fps,
			BoxCaptureLoose = Loose,
			BoxPlayRecalibrate = Recalibrate,
			BoxPlayLoop = Loop,
			LastBoxCapture = (SelectedCapture ?? "")
		};
		_save(panelSettings);
		return panelSettings;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnBoxesRootChanged(string value)
	{
		if (!_movingWithTheRunsRoot)
		{
			_boxesRootIsDerived = false;
		}
		RefreshCaptures();
		if (_loaded)
		{
			Remember();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnFpsChanged(double value)
	{
		if (_loaded)
		{
			Remember();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLooseChanged(bool value)
	{
		if (_loaded)
		{
			Remember();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedCaptureChanged(string? value)
	{
		if (_loaded)
		{
			Remember();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRecalibrateChanged(bool value)
	{
		if (_loaded)
		{
			Remember();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLoopChanged(bool value)
	{
		if (_loaded)
		{
			Remember();
		}
	}
}
