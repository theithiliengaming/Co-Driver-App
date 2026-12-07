using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Recording;

namespace Uplink.Panel.ViewModels;

public sealed class RunsListViewModel : ObservableObject
{
	private readonly Func<string> _runsRoot;

	[ObservableProperty]
	private int _filter;

	[ObservableProperty]
	private IReadOnlyList<RunRow> _rows = Array.Empty<RunRow>();

	[ObservableProperty]
	private string _summary = "";

	private IReadOnlyList<RunRow> _all = Array.Empty<RunRow>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<RunRow?>? showCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openFolderCommand;

	public IReadOnlyList<string> Filters { get; } = new _003C_003Ez__ReadOnlyArray<string>(new string[3] { "all", "your own", "a Core's races" });

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int Filter
	{
		get
		{
			return _filter;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_filter, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Filter);
				_filter = value;
				OnFilterChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Filter);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IReadOnlyList<RunRow> Rows
	{
		get
		{
			return _rows;
		}
		[MemberNotNull("_rows")]
		set
		{
			if (!EqualityComparer<IReadOnlyList<RunRow>>.Default.Equals(_rows, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Rows);
				_rows = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Rows);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Summary
	{
		get
		{
			return _summary;
		}
		[MemberNotNull("_summary")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_summary, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Summary);
				_summary = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Summary);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<RunRow?> ShowCommand => showCommand ?? (showCommand = new RelayCommand<RunRow>(Show));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenFolderCommand => openFolderCommand ?? (openFolderCommand = new RelayCommand(OpenFolder));

	public RunsListViewModel(Func<string> runsRoot)
	{
		_runsRoot = runsRoot;
	}

	[RelayCommand]
	public void Refresh()
	{
		string runsRoot = _runsRoot();
		List<(DateTime, RunRow)> list = new List<(DateTime, RunRow)>();
		RunVisibility[] array = new RunVisibility[2]
		{
			RunVisibility.Private,
			RunVisibility.Public
		};
		foreach (RunVisibility runVisibility in array)
		{
			string path = RunLayout.FolderFor(runsRoot, runVisibility);
			if (!Directory.Exists(path))
			{
				continue;
			}
			foreach (FileInfo item in new DirectoryInfo(path).EnumerateFiles("*.csv"))
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.Name);
				int num = fileNameWithoutExtension.LastIndexOf("__", StringComparison.Ordinal);
				string runId = ((num > 0) ? fileNameWithoutExtension.Substring(0, num) : fileNameWithoutExtension);
				bool flag = runVisibility == RunVisibility.Public;
				list.Add((item.LastWriteTimeUtc, new RunRow(runId, flag ? "a Core's race" : "your own", item.LastWriteTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), Size(item.Length), item.FullName, flag)));
			}
		}
		List<RunRow> list2 = new List<RunRow>();
		list2.AddRange(list.OrderByDescending(((DateTime At, RunRow Row) r) => r.At).Select(((DateTime At, RunRow Row) r) => r.Row));
		_all = new _003C_003Ez__ReadOnlyList<RunRow>(list2);
		Apply();
	}

	private void Apply()
	{
		List<RunRow> list = _all.Where((RunRow r) => Filter switch
		{
			1 => !r.IsPublic, 
			2 => r.IsPublic, 
			_ => true, 
		}).ToList();
		List<RunRow> list2 = new List<RunRow>();
		list2.AddRange(list.Take(200));
		Rows = new _003C_003Ez__ReadOnlyList<RunRow>(list2);
		string summary;
		if (list.Count != 0)
		{
			summary = ((list.Count > 200) ? $"{200} newest of {list.Count}" : $"{list.Count} run(s)");
		}
		else
		{
			summary = "No runs here yet.";
		}
		Summary = summary;
	}

	[RelayCommand]
	private void Show(RunRow? row)
	{
		if ((object)row != null)
		{
			Summary = FolderLauncher.Reveal(Path.GetDirectoryName(row.Path), create: false, "run's folder").Message ?? Summary;
		}
	}

	[RelayCommand]
	private void OpenFolder()
	{
		Summary = FolderLauncher.Reveal(_runsRoot(), create: true, "runs folder").Message ?? Summary;
	}

	private static string Size(long bytes)
	{
		IFormatProvider invariantCulture;
		if (bytes >= 1024)
		{
			if (bytes < 1048576)
			{
				invariantCulture = CultureInfo.InvariantCulture;
				IFormatProvider provider = invariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 1, invariantCulture);
				handler.AppendFormatted((double)bytes / 1024.0, "0.#");
				handler.AppendLiteral(" kB");
				return string.Create(provider, ref handler);
			}
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider2 = invariantCulture;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(3, 1, invariantCulture);
			handler2.AppendFormatted((double)bytes / 1048576.0, "0.#");
			handler2.AppendLiteral(" MB");
			return string.Create(provider2, ref handler2);
		}
		invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider3 = invariantCulture;
		DefaultInterpolatedStringHandler handler3 = new DefaultInterpolatedStringHandler(2, 1, invariantCulture);
		handler3.AppendFormatted(bytes);
		handler3.AppendLiteral(" B");
		return string.Create(provider3, ref handler3);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnFilterChanged(int value)
	{
		Apply();
	}
}
