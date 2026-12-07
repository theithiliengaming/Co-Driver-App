using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Capture;
using Uplink.Ocr;

namespace Uplink.Panel.ViewModels;

public sealed class CaptureAreaViewModel : ObservableObject
{
	private readonly CaptureProbe _probe;

	private readonly Func<HudLayout> _load;

	private readonly Func<HudLayout, string?, string> _save;

	[ObservableProperty]
	private int _offsetX = -540;

	[ObservableProperty]
	private int _offsetY;

	[ObservableProperty]
	private int _width = 535;

	[ObservableProperty]
	private int _height = 70;

	[ObservableProperty]
	private int _orientationY = 4;

	[ObservableProperty]
	private int _localY = 31;

	[ObservableProperty]
	private int _globalY = 56;

	[ObservableProperty]
	private int _lineHeight = 14;

	private double _scale = 1.0;

	private double _charPitch = 7.5;

	private int _baseline;

	[ObservableProperty]
	private string _scaleText = "";

	[ObservableProperty]
	private string _windowText = "";

	[ObservableProperty]
	private bool _gameFound;

	[ObservableProperty]
	private string _problems = "";

	[ObservableProperty]
	private bool _hasProblems;

	[ObservableProperty]
	private string _globalText = "";

	[ObservableProperty]
	private string _localText = "";

	[ObservableProperty]
	private string _orientationText = "";

	[ObservableProperty]
	private string _calibrationText = "";

	[ObservableProperty]
	private string _status = "Grab a frame to see what this box reads.";

	[ObservableProperty]
	private bool _statusIsBad;

	[ObservableProperty]
	private bool _allLinesDecoded;

	[ObservableProperty]
	private ProbeFrame? _frame;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? refreshWindowCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? applyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? reloadCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? restoreDefaultsCommand;

	public HudLayout Current => new HudLayout
	{
		OffsetX = OffsetX,
		OffsetY = OffsetY,
		Width = Width,
		Height = Height,
		OrientationY = OrientationY,
		LocalY = LocalY,
		GlobalY = GlobalY,
		LineHeight = LineHeight
	}.WithScale(_scale, _charPitch, _baseline);

	public string ResolvedText
	{
		get
		{
			(bool, int, int, int, int, string, string) tuple = _probe.Window();
			if (!tuple.Item1)
			{
				return "";
			}
			ResolvedArea resolvedArea = CaptureArea.Resolve(Current, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5);
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(28, 4, invariantCulture);
			handler.AppendLiteral("x ");
			handler.AppendFormatted(resolvedArea.OffsetX);
			handler.AppendLiteral("..");
			handler.AppendFormatted(resolvedArea.OffsetX + Width);
			handler.AppendLiteral(" in the window, ");
			handler.AppendLiteral("screen ");
			handler.AppendFormatted(resolvedArea.X);
			handler.AppendLiteral(",");
			handler.AppendFormatted(resolvedArea.Y);
			return string.Create(invariantCulture, ref handler);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int OffsetX
	{
		get
		{
			return _offsetX;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_offsetX, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OffsetX);
				_offsetX = value;
				OnOffsetXChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OffsetX);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int OffsetY
	{
		get
		{
			return _offsetY;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_offsetY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OffsetY);
				_offsetY = value;
				OnOffsetYChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OffsetY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int Width
	{
		get
		{
			return _width;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_width, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Width);
				_width = value;
				OnWidthChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Width);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int Height
	{
		get
		{
			return _height;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_height, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Height);
				_height = value;
				OnHeightChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Height);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int OrientationY
	{
		get
		{
			return _orientationY;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_orientationY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OrientationY);
				_orientationY = value;
				OnOrientationYChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OrientationY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int LocalY
	{
		get
		{
			return _localY;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_localY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LocalY);
				_localY = value;
				OnLocalYChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LocalY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int GlobalY
	{
		get
		{
			return _globalY;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_globalY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlobalY);
				_globalY = value;
				OnGlobalYChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlobalY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int LineHeight
	{
		get
		{
			return _lineHeight;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_lineHeight, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LineHeight);
				_lineHeight = value;
				OnLineHeightChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LineHeight);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ScaleText
	{
		get
		{
			return _scaleText;
		}
		[MemberNotNull("_scaleText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_scaleText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ScaleText);
				_scaleText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ScaleText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string WindowText
	{
		get
		{
			return _windowText;
		}
		[MemberNotNull("_windowText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_windowText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WindowText);
				_windowText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WindowText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool GameFound
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_gameFound, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameFound);
				_gameFound = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameFound);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Problems
	{
		get
		{
			return _problems;
		}
		[MemberNotNull("_problems")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_problems, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Problems);
				_problems = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Problems);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasProblems
	{
		get
		{
			return _hasProblems;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasProblems, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasProblems);
				_hasProblems = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasProblems);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GlobalText
	{
		get
		{
			return _globalText;
		}
		[MemberNotNull("_globalText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_globalText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlobalText);
				_globalText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlobalText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LocalText
	{
		get
		{
			return _localText;
		}
		[MemberNotNull("_localText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_localText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LocalText);
				_localText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LocalText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OrientationText
	{
		get
		{
			return _orientationText;
		}
		[MemberNotNull("_orientationText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_orientationText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OrientationText);
				_orientationText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OrientationText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CalibrationText
	{
		get
		{
			return _calibrationText;
		}
		[MemberNotNull("_calibrationText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_calibrationText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CalibrationText);
				_calibrationText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CalibrationText);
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

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool StatusIsBad
	{
		get
		{
			return _statusIsBad;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_statusIsBad, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusIsBad);
				_statusIsBad = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusIsBad);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AllLinesDecoded
	{
		get
		{
			return _allLinesDecoded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_allLinesDecoded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AllLinesDecoded);
				_allLinesDecoded = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AllLinesDecoded);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ProbeFrame? Frame
	{
		set
		{
			if (!EqualityComparer<ProbeFrame>.Default.Equals(_frame, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Frame);
				_frame = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Frame);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RefreshWindowCommand => refreshWindowCommand ?? (refreshWindowCommand = new RelayCommand(RefreshWindow));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ApplyCommand => applyCommand ?? (applyCommand = new RelayCommand(Apply));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ReloadCommand => reloadCommand ?? (reloadCommand = new RelayCommand(Reload));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RestoreDefaultsCommand => restoreDefaultsCommand ?? (restoreDefaultsCommand = new RelayCommand(RestoreDefaults));

	public event Action<ProbeFrame>? FrameGrabbed;

	public CaptureAreaViewModel(Func<HudLayout> load, Func<HudLayout, string?, string> save, CaptureProbe? probe = null)
	{
		_load = load;
		_save = save;
		_probe = probe ?? new CaptureProbe();
		Reload();
		RefreshWindow();
	}

	[RelayCommand]
	private void RefreshWindow()
	{
		(GameFound, _, _, _, _, _, WindowText) = _probe.Window();
		Validate();
	}

	public void Grab()
	{
		ProbeFrame probeFrame = (Frame = _probe.Grab(Current));
		if (!probeFrame.Ok)
		{
			Status = probeFrame.Problem ?? "the grab failed";
			StatusIsBad = true;
			string text = (OrientationText = "");
			string globalText = (LocalText = text);
			GlobalText = globalText;
			CalibrationText = "";
			AllLinesDecoded = false;
			return;
		}
		GlobalText = Text(probeFrame, HudLine.Global);
		LocalText = Text(probeFrame, HudLine.Local);
		OrientationText = Text(probeFrame, HudLine.Orientation);
		CalibrationText = probeFrame.Calibration ?? "";
		AllLinesDecoded = probeFrame.AllLinesDecoded;
		int num = new string[3] { GlobalText, LocalText, OrientationText }.Count((string t) => t.Length > 0);
		StatusIsBad = num < 3;
		Status = num switch
		{
			3 => "All three lines decoded. This box will record.", 
			0 => "Nothing decoded. Is the box over the HUD, and is the HUD visible?", 
			_ => $"{num} of 3 lines decoded - the box is close but not right. " + "Check each line's Y against the preview.", 
		};
		FrameGrabbed?.Invoke(probeFrame);
	}

	public void Find()
	{
		GameSessionEnvironment.HudScaleDecision hudScaleDecision = _probe.FindHud(Current, out HudCornerLook _);
		if (!hudScaleDecision.Found)
		{
			Status = hudScaleDecision.Note;
			StatusIsBad = true;
		}
		else
		{
			Set(hudScaleDecision.Layout);
			Grab();
			Status = hudScaleDecision.Note + " " + Status + (AllLinesDecoded ? " Apply to keep it." : "");
		}
	}

	[RelayCommand]
	private void Apply()
	{
		if (CaptureAreaProblems().Count > 0)
		{
			Status = "Not saved - fix the problems above first.";
			StatusIsBad = true;
		}
		else
		{
			(bool, int, int, int, int, string, string) tuple = _probe.Window();
			Status = _save(Current, tuple.Item1 ? tuple.Item6 : null);
			StatusIsBad = false;
		}
	}

	[RelayCommand]
	private void Reload()
	{
		Set(_load());
	}

	private void Set(HudLayout layout)
	{
		_scale = layout.Scale;
		_charPitch = layout.CharPitch;
		_baseline = ((!HudAtlases.IsReferencePitch(layout.CharPitch)) ? layout.OrientationBaseline : 0);
		string scaleText;
		if (!HudAtlases.IsReferencePitch(layout.CharPitch))
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(52, 2, invariantCulture);
			handler.AppendLiteral("Scale ");
			handler.AppendFormatted(layout.Scale, "0.###");
			handler.AppendLiteral(", character pitch ");
			handler.AppendFormatted(layout.CharPitch, "0.####");
			handler.AppendLiteral(" px - found from the pixels.");
			scaleText = string.Create(invariantCulture, ref handler);
		}
		else
		{
			scaleText = "Scale 1 - the HUD as it is drawn up to 1440 px of screen height.";
		}
		ScaleText = scaleText;
		OffsetX = layout.OffsetX;
		OffsetY = layout.OffsetY;
		Width = layout.Width;
		Height = layout.Height;
		OrientationY = layout.OrientationY;
		LocalY = layout.LocalY;
		GlobalY = layout.GlobalY;
		LineHeight = layout.LineHeight;
		Validate();
	}

	[RelayCommand]
	private void RestoreDefaults()
	{
		Set(new HudLayout());
		Status = "Back to the defaults. Grab a frame to check them against this screen.";
		StatusIsBad = false;
	}

	private IReadOnlyList<string> CaptureAreaProblems()
	{
		(bool, int, int, int, int, string, string) tuple = _probe.Window();
		return CaptureArea.Problems(Current, tuple.Item1 ? tuple.Item4 : 7680, tuple.Item1 ? tuple.Item5 : 4320);
	}

	private void Validate()
	{
		IReadOnlyList<string> readOnlyList = CaptureAreaProblems();
		HasProblems = readOnlyList.Count > 0;
		Problems = string.Join("\n", readOnlyList);
	}

	private static string Text(ProbeFrame frame, HudLine line)
	{
		if (!frame.Lines.TryGetValue(line, out string value))
		{
			return "";
		}
		return value;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnOffsetXChanged(int value)
	{
		Validate();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnOffsetYChanged(int value)
	{
		Validate();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnWidthChanged(int value)
	{
		Validate();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHeightChanged(int value)
	{
		Validate();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnOrientationYChanged(int value)
	{
		Validate();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLocalYChanged(int value)
	{
		Validate();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGlobalYChanged(int value)
	{
		Validate();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLineHeightChanged(int value)
	{
		Validate();
	}
}
