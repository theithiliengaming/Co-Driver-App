using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Activity ▸ Saved runs: every run you saved, plus run files others shared with you. Import a file, race any run in
/// Practice (its route doesn't have to be the one you're on), or delete it.
/// </summary>
public sealed class SavedRunsView : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	private readonly ShellViewModel _shell;
	private readonly Action _openPractice;
	private readonly StackPanel _list = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _status = new TextBlock { FontSize = TypeScale.Note, Foreground = Muted, TextWrapping = TextWrapping.Wrap };

	public SavedRunsView(ShellViewModel shell, Action openPractice)
	{
		_shell = shell;
		_openPractice = openPractice;
		Button import = new Button { Content = "Import run…" };
		import.Classes.Add("accent");
		import.Click += async (object? _, RoutedEventArgs _) => await ImportAsync();
		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel
		{
			Spacing = 10.0,
			Children =
			{
				new TextBlock { Text = "SAVED RUNS", Classes = { "section" } },
				new TextBlock { Text = "Runs you saved in Race ▸ Practice, and run files friends shared with you (.ghost.json). Race any of them in Practice: on the same route each checkpoint pairs up; on another route the finish decides it, so you can test which route is faster.", Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap },
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { import } },
				_list,
				_status
			}
		};
		Content = new ScrollViewer { Content = new Border { Padding = new Thickness(14.0, 0.0, 14.0, 14.0), Child = card }, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
		Action changed = () => Dispatcher.UIThread.Post(Fill);
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { Fill(); GhostStore.Changed += changed; };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => GhostStore.Changed -= changed;
	}

	private void Say(string text, bool bad = false)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Muted;
	}

	private void Fill()
	{
		_list.Children.Clear();
		var runs = GhostStore.All();
		if (runs.Count == 0)
		{
			_list.Children.Add(new TextBlock { Text = "No saved runs yet.", Foreground = Muted });
			return;
		}
		foreach (var (path, run) in runs)
		{
			Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
			StackPanel text = new StackPanel { Spacing = 1.0 };
			text.Children.Add(new TextBlock { Text = run.Name, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
			string bits = string.Join("  ·  ", new[]
			{
				run.RouteName.Length > 0 ? "Route: " + run.RouteName : "no route",
				run.Driver.Length > 0 ? run.Driver : null,
				run.FinishMs is { } f ? RacePanel.Clock(f) : "stopped early",
				run.Splits.Count + " checkpoint" + (run.Splits.Count == 1 ? "" : "s")
			}.Where(b => b != null));
			text.Children.Add(new TextBlock { Text = bits, Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap });
			row.Children.Add(text);
			GhostRun r = run;
			string p = path;
			Button race = new Button { Content = "Race it in Practice" };
			race.Click += (object? _, RoutedEventArgs _) =>
			{
				_shell.Ghost.RaceAgainst(r);
				_openPractice();
			};
			Button delete = new Button { Content = "Delete" };
			delete.Click += (object? _, RoutedEventArgs _) =>
			{
				if (!Equals(delete.Tag, "sure")) { delete.Tag = "sure"; delete.Content = "Really delete?"; return; }
				if (_shell.Ghost.Opponent?.Name == r.Name) _shell.Ghost.RaceAgainst(null);
				GhostStore.Delete(p);
				Say("Deleted \"" + r.Name + "\".");
			};
			StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, VerticalAlignment = VerticalAlignment.Center, Children = { race, delete } };
			Grid.SetColumn(buttons, 1);
			row.Children.Add(buttons);
			Border frame = new Border { Padding = new Thickness(8.0, 6.0), CornerRadius = new CornerRadius(RouteBarLook.Radius), BorderBrush = UiTheme.Brush(0x1FCFE9F5u), BorderThickness = new Thickness(1.0), Child = row };
			_list.Children.Add(frame);
		}
	}

	private async Task ImportAsync()
	{
		if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return;
		var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "Import run files",
			AllowMultiple = true,
			FileTypeFilter = new[] { new FilePickerFileType("Co-Driver runs") { Patterns = new[] { "*.ghost.json", "*.json" } } }
		});
		int ok = 0;
		string? problem = null;
		foreach (var file in files)
		{
			if (file.TryGetLocalPath() is not { } path) continue;
			var (run, why) = GhostStore.Import(path);
			if (run != null) ok++; else problem = why;
		}
		if (files.Count == 0) return;
		Say(ok > 0 ? $"Imported {ok} run{(ok == 1 ? "" : "s")}." + (problem != null ? " Some files weren't runs." : "") : "Couldn't import: " + problem, bad: ok == 0);
	}
}
