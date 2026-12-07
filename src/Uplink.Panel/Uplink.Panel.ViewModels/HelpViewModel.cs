using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Uplink.Capture;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class HelpViewModel : ObservableObject
{
	private readonly Func<string> _askCoreVersion;

	private readonly Func<bool> _askConnected;

	[ObservableProperty]
	private string _coreVersion = "";

	[ObservableProperty]
	private string _comparison = "";

	[ObservableProperty]
	private bool _releasesDiffer;

	[ObservableProperty]
	private string _report = "";

	public string Version => BuildInfo.Describe;

	public string Companion => "1.2.0";

	public string Decoder => new RecorderOptions
	{
		RunsRoot = ""
	}.DecoderVersion;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CoreVersion
	{
		get
		{
			return _coreVersion;
		}
		[MemberNotNull("_coreVersion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_coreVersion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CoreVersion);
				_coreVersion = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CoreVersion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Comparison
	{
		get
		{
			return _comparison;
		}
		[MemberNotNull("_comparison")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_comparison, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Comparison);
				_comparison = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Comparison);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ReleasesDiffer
	{
		get
		{
			return _releasesDiffer;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_releasesDiffer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReleasesDiffer);
				_releasesDiffer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReleasesDiffer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Report
	{
		get
		{
			return _report;
		}
		[MemberNotNull("_report")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_report, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Report);
				_report = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Report);
			}
		}
	}

	public HelpViewModel(Func<string> coreVersion, Func<bool> connected)
	{
		_askCoreVersion = coreVersion;
		_askConnected = connected;
		Refresh();
	}

	public void Refresh()
	{
		bool flag = _askConnected();
		string text = (flag ? _askCoreVersion() : "");
		string coreVersion;
		if (flag)
		{
			coreVersion = ((text.Length > 0) ? text : "does not say (older than 1.2.0)");
		}
		else
		{
			coreVersion = "not connected";
		}
		CoreVersion = coreVersion;
		Comparison = BuildInfo.CompareWithCore(text, Version, flag);
		ReleasesDiffer = Comparison.StartsWith("different releases", StringComparison.Ordinal);
		InlineArray5<string> buffer = default;
		buffer[0] = "Uplink panel " + Version;
		buffer[1] = "Core             " + CoreVersion;
		buffer[2] = "companion        " + "1.2.0";
		buffer[3] = "decoder          " + Decoder;
		buffer[4] = "Windows          " + RuntimeInformation.OSDescription;
		Report = string.Join("\r\n", buffer);
	}
}
