using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;

namespace Uplink.MapEditor;

public sealed class MapEditorSession(MapEditorViewModel editor, string title, Func<MapEditorViewModel, Task<string?>> save, IMapFiles? files, string saveText = "Save to the Core") : ObservableObject
{
	[ObservableProperty]
	private string _status = "";

	[ObservableProperty]
	private bool _saved;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? addModelCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? saveCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? exportCommand;

	public MapEditorViewModel Editor { get; } = editor;

	public string Title { get; } = title;

	public string SaveText { get; } = saveText;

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
	public bool Saved
	{
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_saved, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Saved);
				_saved = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Saved);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand AddModelCommand => addModelCommand ?? (addModelCommand = new AsyncRelayCommand(AddModel));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SaveCommand => saveCommand ?? (saveCommand = new AsyncRelayCommand(Save));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ExportCommand => exportCommand ?? (exportCommand = new AsyncRelayCommand(Export));

	[RelayCommand]
	private async Task AddModel()
	{
		if (files != null)
		{
			(string, byte[])? tuple = await files.OpenAsync("Add a model", ".glb").ConfigureAwait(continueOnCapturedContext: true);
			if (tuple.HasValue)
			{
				(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
				Status = (Editor.TryAddModel(valueOrDefault.Item1, valueOrDefault.Item2, out string problem) ? (Path.GetFileName(valueOrDefault.Item1) + " added - measure its scale and type it in; a file's own unit is a guess") : (problem ?? ""));
			}
		}
	}

	[RelayCommand]
	private async Task Save()
	{
		Status = "saving...";
		string text = await save(Editor).ConfigureAwait(continueOnCapturedContext: true);
		Saved = text == null;
		Status = text ?? "saved";
	}

	[RelayCommand]
	private async Task Export()
	{
		if (files != null)
		{
			if (!Editor.TryPackage(out byte[] package, out MapDefinition map))
			{
				Status = Editor.Problem;
			}
			else if (await files.SaveAsync("Export a map", MapEditing.FileNameFor(map), package).ConfigureAwait(continueOnCapturedContext: true))
			{
				Status = "exported";
			}
		}
	}
}
