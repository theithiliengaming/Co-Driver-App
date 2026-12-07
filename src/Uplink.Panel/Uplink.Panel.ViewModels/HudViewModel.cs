using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Uplink.Capture;
using Uplink.Contracts;

namespace Uplink.Panel.ViewModels;

public sealed class HudViewModel : ObservableObject
{
	private readonly OcrSession _session;

	[ObservableProperty]
	private string _zone = "—";

	[ObservableProperty]
	private double _scale = 1.0;

	[ObservableProperty]
	private bool _showsPosition = true;

	[ObservableProperty]
	private bool _showsKeys = true;

	[ObservableProperty]
	private IReadOnlyList<KeyHint> _keys = Array.Empty<KeyHint>();

	[ObservableProperty]
	private bool _captureShown;

	[ObservableProperty]
	private string _targetName = "";

	[ObservableProperty]
	private string _targetDistance = "";

	[ObservableProperty]
	private string _targetDetail = "";

	[ObservableProperty]
	private bool _hasTarget;

	[ObservableProperty]
	private IReadOnlyList<RadarRow> _radar = Array.Empty<RadarRow>();

	[ObservableProperty]
	private bool _hasRadar;

	private DateTime _radarUntil;

	[ObservableProperty]
	[NotifyPropertyChangedFor("EngineBrush", new string[] { "StateText", "StateBrush" })]
	private string _engineText = "OFF";

	[ObservableProperty]
	[NotifyPropertyChangedFor("EngineBrush", new string[] { "StateText", "StateBrush" })]
	private EngineTone _engineTone;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ModeBrush", new string[] { "StateText", "StateBrush" })]
	private string _modeText = "RACE";

	[ObservableProperty]
	[NotifyPropertyChangedFor("ModeBrush", new string[] { "StateText", "StateBrush" })]
	private ModeTone _modeTone;

	private static readonly IBrush Recording = new SolidColorBrush(Color.Parse("#FF8A93"));

	private static readonly IBrush Running = new SolidColorBrush(Color.Parse("#5FE0A0"));

	private static readonly IBrush Warn = new SolidColorBrush(Color.Parse("#FF7700"));

	private static readonly IBrush Wire = new SolidColorBrush(Color.Parse("#5CE1E6"));

	private static readonly IBrush Failed = new SolidColorBrush(Color.Parse("#FF5F6D"));

	private static readonly IBrush Idle = new SolidColorBrush(Color.Parse("#908C80"));

	[ObservableProperty]
	private string _startStopHint = "Ctrl + F9";

	[ObservableProperty]
	[NotifyPropertyChangedFor("HasOcrHint")]
	private string _ocrHint = "";

	[ObservableProperty]
	private string _hudToggleHint = "Ctrl + F10";

	[ObservableProperty]
	private string _markHint = "Ctrl + F8";

	[ObservableProperty]
	[NotifyPropertyChangedFor("HasMarkHint")]
	private bool _navigationOn;

	[ObservableProperty]
	private string _readyHint = "Ctrl + F6";

	private string _acted = "";

	private DateTime _actedUntil = DateTime.MinValue;

	[ObservableProperty]
	[NotifyPropertyChangedFor("NoticeBrush")]
	[NotifyPropertyChangedFor("HasNotice")]
	private string _noticeText = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("NoticeBrush")]
	private bool _noticeIsSevere;

	[ObservableProperty]
	private string _raceText = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("CountdownBrush")]
	private string _countdownText = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("CountdownBrush")]
	private bool _countdownIsUrgent;

	[ObservableProperty]
	private bool _hasRace;

	[ObservableProperty]
	private bool _raceIsAsking;

	[ObservableProperty]
	private string _xText = "—";

	[ObservableProperty]
	private string _yText = "—";

	[ObservableProperty]
	private string _zText = "—";

	[ObservableProperty]
	[NotifyPropertyChangedFor("CoordinateBrush")]
	private string _coordinateLabel = "local";

	[ObservableProperty]
	private string _anchorText = "";

	[ObservableProperty]
	private bool _hasAnchor;

	[ObservableProperty]
	private string _orientationText = "—";

	[ObservableProperty]
	private string _samplesText = "0";

	public string StateText
	{
		get
		{
			if (ModeTone == ModeTone.Inactive)
			{
				return EngineText;
			}
			return ModeText;
		}
	}

	public IBrush StateBrush
	{
		get
		{
			if (ModeTone == ModeTone.Inactive)
			{
				return EngineBrush;
			}
			return ModeBrush;
		}
	}

	public IBrush EngineBrush
	{
		get
		{
			switch (EngineTone)
			{
			case EngineTone.Running:
				return Running;
			case EngineTone.Starting:
			case EngineTone.NoGame:
				return Warn;
			case EngineTone.Failed:
				return Failed;
			default:
				return Idle;
			}
		}
	}

	public IBrush ModeBrush
	{
		get
		{
			switch (ModeTone)
			{
			case ModeTone.Race:
				return Recording;
			case ModeTone.Remote:
			case ModeTone.Lobby:
				return Wire;
			case ModeTone.Nav:
				return Running;
			default:
				return Idle;
			}
		}
	}

	public string Acted
	{
		set
		{
			_acted = value;
			_actedUntil = DateTime.UtcNow.AddSeconds(4.0);
			OnPropertyChanged("ActedText");
			OnPropertyChanged("HasActed");
		}
	}

	public string ActedText
	{
		get
		{
			if (!HasActed)
			{
				return "";
			}
			return _acted;
		}
	}

	public bool HasActed
	{
		get
		{
			if (_acted.Length > 0)
			{
				return DateTime.UtcNow < _actedUntil;
			}
			return false;
		}
	}

	public bool HasNotice => NoticeText.Length > 0;

	public IBrush NoticeBrush
	{
		get
		{
			if (!NoticeIsSevere)
			{
				return Wire;
			}
			return Failed;
		}
	}

	public IBrush CountdownBrush
	{
		get
		{
			if (!CountdownIsUrgent)
			{
				return Wire;
			}
			return Failed;
		}
	}

	public IBrush CoordinateBrush
	{
		get
		{
			if (!(CoordinateLabel == "global"))
			{
				return Idle;
			}
			return Warn;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Zone
	{
		get
		{
			return _zone;
		}
		[MemberNotNull("_zone")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_zone, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Zone);
				_zone = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Zone);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_scale, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Scale);
				_scale = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Scale);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowsPosition
	{
		get
		{
			return _showsPosition;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showsPosition, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowsPosition);
				_showsPosition = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowsPosition);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowsKeys
	{
		get
		{
			return _showsKeys;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showsKeys, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowsKeys);
				_showsKeys = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowsKeys);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<KeyHint> Keys
	{
		get
		{
			return _keys;
		}
		[MemberNotNull("_keys")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<KeyHint>>.Default.Equals(_keys, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Keys);
				_keys = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Keys);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CaptureShown
	{
		get
		{
			return _captureShown;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_captureShown, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CaptureShown);
				_captureShown = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CaptureShown);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TargetName
	{
		get
		{
			return _targetName;
		}
		[MemberNotNull("_targetName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_targetName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TargetName);
				_targetName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TargetName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TargetDistance
	{
		get
		{
			return _targetDistance;
		}
		[MemberNotNull("_targetDistance")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_targetDistance, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TargetDistance);
				_targetDistance = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TargetDistance);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TargetDetail
	{
		get
		{
			return _targetDetail;
		}
		[MemberNotNull("_targetDetail")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_targetDetail, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TargetDetail);
				_targetDetail = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TargetDetail);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasTarget
	{
		get
		{
			return _hasTarget;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasTarget, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasTarget);
				_hasTarget = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasTarget);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<RadarRow> Radar
	{
		get
		{
			return _radar;
		}
		[MemberNotNull("_radar")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<RadarRow>>.Default.Equals(_radar, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Radar);
				_radar = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Radar);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasRadar
	{
		get
		{
			return _hasRadar;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasRadar, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasRadar);
				_hasRadar = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasRadar);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EngineText
	{
		get
		{
			return _engineText;
		}
		[MemberNotNull("_engineText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_engineText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineBrush);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateBrush);
				_engineText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineBrush);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public EngineTone EngineTone
	{
		get
		{
			return _engineTone;
		}
		set
		{
			if (!EqualityComparer<EngineTone>.Default.Equals(_engineTone, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineTone);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EngineBrush);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateBrush);
				_engineTone = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineTone);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EngineBrush);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ModeText
	{
		get
		{
			return _modeText;
		}
		[MemberNotNull("_modeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_modeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeBrush);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateBrush);
				_modeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeBrush);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ModeTone ModeTone
	{
		get
		{
			return _modeTone;
		}
		set
		{
			if (!EqualityComparer<ModeTone>.Default.Equals(_modeTone, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeTone);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeBrush);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StateBrush);
				_modeTone = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeTone);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeBrush);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StateBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StartStopHint
	{
		[MemberNotNull("_startStopHint")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_startStopHint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartStopHint);
				_startStopHint = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartStopHint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OcrHint
	{
		[MemberNotNull("_ocrHint")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_ocrHint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OcrHint);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasOcrHint);
				_ocrHint = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OcrHint);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasOcrHint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HudToggleHint
	{
		[MemberNotNull("_hudToggleHint")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_hudToggleHint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HudToggleHint);
				_hudToggleHint = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HudToggleHint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MarkHint
	{
		[MemberNotNull("_markHint")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_markHint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MarkHint);
				_markHint = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MarkHint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NavigationOn
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_navigationOn, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NavigationOn);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasMarkHint);
				_navigationOn = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NavigationOn);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasMarkHint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ReadyHint
	{
		[MemberNotNull("_readyHint")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_readyHint, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReadyHint);
				_readyHint = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReadyHint);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NoticeText
	{
		get
		{
			return _noticeText;
		}
		[MemberNotNull("_noticeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_noticeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoticeText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoticeBrush);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasNotice);
				_noticeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoticeText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoticeBrush);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasNotice);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NoticeIsSevere
	{
		get
		{
			return _noticeIsSevere;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_noticeIsSevere, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoticeIsSevere);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoticeBrush);
				_noticeIsSevere = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoticeIsSevere);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoticeBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RaceText
	{
		get
		{
			return _raceText;
		}
		[MemberNotNull("_raceText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_raceText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceText);
				_raceText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CountdownText
	{
		get
		{
			return _countdownText;
		}
		[MemberNotNull("_countdownText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_countdownText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CountdownText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CountdownBrush);
				_countdownText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CountdownText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CountdownBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CountdownIsUrgent
	{
		get
		{
			return _countdownIsUrgent;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_countdownIsUrgent, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CountdownIsUrgent);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CountdownBrush);
				_countdownIsUrgent = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CountdownIsUrgent);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CountdownBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasRace
	{
		get
		{
			return _hasRace;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasRace, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasRace);
				_hasRace = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasRace);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RaceIsAsking
	{
		get
		{
			return _raceIsAsking;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_raceIsAsking, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceIsAsking);
				_raceIsAsking = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceIsAsking);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string XText
	{
		get
		{
			return _xText;
		}
		[MemberNotNull("_xText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_xText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.XText);
				_xText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.XText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string YText
	{
		get
		{
			return _yText;
		}
		[MemberNotNull("_yText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_yText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.YText);
				_yText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.YText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ZText
	{
		get
		{
			return _zText;
		}
		[MemberNotNull("_zText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_zText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ZText);
				_zText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ZText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CoordinateLabel
	{
		get
		{
			return _coordinateLabel;
		}
		[MemberNotNull("_coordinateLabel")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_coordinateLabel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CoordinateLabel);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CoordinateBrush);
				_coordinateLabel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CoordinateLabel);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CoordinateBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AnchorText
	{
		get
		{
			return _anchorText;
		}
		[MemberNotNull("_anchorText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_anchorText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnchorText);
				_anchorText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnchorText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasAnchor
	{
		get
		{
			return _hasAnchor;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasAnchor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasAnchor);
				_hasAnchor = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasAnchor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OrientationText
	{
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
	public string SamplesText
	{
		[MemberNotNull("_samplesText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_samplesText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SamplesText);
				_samplesText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SamplesText);
			}
		}
	}

	public HudViewModel(OcrSession session)
	{
		_session = session;
	}

	public void ShowRadar(IReadOnlyList<RadarRow> rows)
	{
		List<RadarRow> list = new List<RadarRow>();
		list.AddRange(rows.Take(3));
		Radar = new _003C_003Ez__ReadOnlyList<RadarRow>(list);
		HasRadar = Radar.Count > 0;
		_radarUntil = DateTime.UtcNow.AddSeconds(10.0);
	}

	public void ShowTarget(string name, string distance, string detail)
	{
		TargetName = name;
		TargetDistance = distance;
		TargetDetail = detail;
		HasTarget = name.Length > 0;
	}

	public void Refresh(string zone, EngineReadout engine, ModeReadout mode, RaceReadout race, string anchors = "")
	{
		Zone = ((zone.Length == 0) ? "—" : zone);
		EngineText = engine.Text;
		EngineTone = engine.Tone;
		ModeText = mode.Text;
		ModeTone = mode.Tone;
		RaceText = race.Line;
		CountdownText = race.Clock;
		CountdownIsUrgent = race.Urgent;
		HasRace = race.Any;
		RaceIsAsking = race.Asking;
		AnchorText = anchors;
		HasAnchor = anchors.Length > 0;
		SamplesText = _session.SamplesSeen.ToString("N0", CultureInfo.InvariantCulture);
		_session.TryGetLatest(out PositionSample sample);
		Vec3? vec = sample?.Local ?? sample?.Global;
		CoordinateLabel = ((!(sample?.Local).HasValue && (sample?.Global).HasValue) ? "global" : "local");
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			XText = Axis(valueOrDefault.X);
			YText = Axis(valueOrDefault.Y);
			ZText = Axis(valueOrDefault.Z);
		}
		else
		{
			string text = (ZText = "—");
			string xText = (YText = text);
			XText = xText;
		}
		if ((object)sample != null)
		{
			PositionSample positionSample = sample;
			if (positionSample.Pitch.HasValue || positionSample.Yaw.HasValue || positionSample.Roll.HasValue)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 3, invariantCulture);
				handler.AppendLiteral("p");
				handler.AppendFormatted(positionSample.Pitch.GetValueOrDefault(), 5, "0");
				handler.AppendLiteral(" y");
				handler.AppendFormatted(positionSample.Yaw.GetValueOrDefault(), 5, "0");
				handler.AppendLiteral(" r");
				handler.AppendFormatted(positionSample.Roll.GetValueOrDefault(), 5, "0");
				OrientationText = string.Create(invariantCulture, ref handler);
				goto IL_02af;
			}
		}
		OrientationText = "—";
		goto IL_02af;
		IL_02af:
		if (HasRadar && DateTime.UtcNow >= _radarUntil)
		{
			HasRadar = false;
		}
		if (_acted.Length > 0 && DateTime.UtcNow >= _actedUntil)
		{
			_acted = "";
			OnPropertyChanged("ActedText");
			OnPropertyChanged("HasActed");
		}
	}

	private static string Axis(double v)
	{
		return v.ToString("0.000", CultureInfo.InvariantCulture);
	}
}
