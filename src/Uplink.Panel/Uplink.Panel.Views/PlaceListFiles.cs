using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Uplink.Contracts;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Settings ▸ Game Data Database ▸ your own files: one row per file, and always one empty row under them, so choosing a
/// file opens a place for the next. Browse can pick several at once. ✕ takes a file off the list (the file itself stays).
/// </summary>
public sealed class PlaceListFiles : StackPanel
{
	private SettingsViewModel? _vm;

	public PlaceListFiles()
	{
		Spacing = 6.0;
		DataContextChanged += (object? _, EventArgs _) => Follow(DataContext as SettingsViewModel);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => Follow(DataContext as SettingsViewModel);
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => Follow(null);
	}

	private void Follow(SettingsViewModel? vm)
	{
		if (ReferenceEquals(vm, _vm)) return;
		if (_vm != null) _vm.PropertyChanged -= Changed;
		_vm = vm;
		if (_vm == null) return;
		_vm.PropertyChanged += Changed;
		Draw();
	}

	private void Changed(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == nameof(SettingsViewModel.ObjectContainersCsvPath)) Draw();
	}

	private List<string> Files() => ContainerCatalog.SplitPaths(_vm?.ObjectContainersCsvPath);

	private void Draw()
	{
		Children.Clear();
		List<string> files = Files();
		for (int i = 0; i < files.Count; i++) Children.Add(Row(i, files[i]));
		Children.Add(Row(files.Count, ""));
	}

	/// <summary>Puts <paramref name="paths"/> in row <paramref name="at"/> (none: takes the row out).</summary>
	private void Put(int at, IReadOnlyList<string> paths)
	{
		if (_vm == null) return;
		List<string> files = Files();
		if (at < files.Count) files.RemoveAt(at);
		files.InsertRange(Math.Min(at, files.Count), paths);
		string joined = ContainerCatalog.JoinPaths(files);
		if (joined == _vm.ObjectContainersCsvPath) Draw();
		else _vm.ObjectContainersCsvPath = joined;
	}

	private Control Row(int at, string path)
	{
		bool empty = path.Length == 0;
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto") };
		TextBox box = new TextBox { Text = path, FontSize = 11.0, Watermark = at == 0 ? "add a file (optional)" : "add another file" };
		void Commit()
		{
			string text = (box.Text ?? "").Trim().Trim('"');
			if (text != path) Put(at, text.Length == 0 ? Array.Empty<string>() : new[] { text });
		}
		box.LostFocus += (object? _, RoutedEventArgs _) => Commit();
		box.KeyDown += (object? _, KeyEventArgs e) => { if (e.Key == Key.Enter) Commit(); };
		row.Children.Add(box);

		Button browse = new Button { Content = "Browse…", Margin = new Thickness(6.0, 0.0, 0.0, 0.0) };
		browse.Classes.Add("ghost");
		ToolTip.SetTip(browse, "Pick one or more place list files (.csv)");
		browse.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return;
			var picked = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Place list files (.csv)",
				AllowMultiple = true,
				FileTypeFilter = new[] { new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } } }
			});
			List<string> paths = picked.Select(f => f.TryGetLocalPath()).OfType<string>().ToList();
			if (paths.Count > 0) Put(at, paths);
		};
		Grid.SetColumn(browse, 1);
		row.Children.Add(browse);

		if (!empty)
		{
			Button remove = new Button { Content = "✕", Margin = new Thickness(6.0, 0.0, 0.0, 0.0) };
			remove.Classes.Add("ghost");
			ToolTip.SetTip(remove, "Take this file off the list (the file itself isn't deleted)");
			remove.Click += (object? _, RoutedEventArgs _) => Put(at, Array.Empty<string>());
			Grid.SetColumn(remove, 2);
			row.Children.Add(remove);
		}
		return row;
	}
}
