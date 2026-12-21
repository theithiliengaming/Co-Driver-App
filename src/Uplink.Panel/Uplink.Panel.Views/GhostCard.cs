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
/// Race ▸ Practice ▸ RACE AGAINST A RUN: save the run you just did, pick a saved run (or load a .ghost.json file) and race it.
/// Its marker moves along with your clock on the game, each checkpoint you both pass is paired (^ is the saved run), and the
/// route bar's Position shows P1 or P2 with the gap.
/// </summary>
public sealed class GhostCard : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly FontFamily Mono = new FontFamily("Consolas, Cascadia Mono, monospace");

	private readonly ShellViewModel _shell;
	private readonly StackPanel _last = new StackPanel { Spacing = 6.0 };
	private readonly ComboBox _runs = new ComboBox { MinWidth = 320.0, PlaceholderText = "a saved run" };
	private readonly Grid _pairs = new Grid { ColumnDefinitions = new ColumnDefinitions("*,110,110,90") };
	private readonly TextBlock _status = new TextBlock { FontSize = TypeScale.Note, Foreground = Muted, TextWrapping = TextWrapping.Wrap };
	private string _lastShape = "", _pairShape = "";
	private bool _filling;

	public GhostCard(ShellViewModel shell)
	{
		_shell = shell;
		Button load = new Button { Content = "Import run…" };
		ToolTip.SetTip(load, "Bring in a run file someone shared (.ghost.json). It's kept with your saved runs (Activity ▸ Saved runs).");
		load.Click += async (object? _, RoutedEventArgs _) => await LoadFileAsync();
		Button stop = new Button { Content = "Stop racing it" };
		stop.Click += (object? _, RoutedEventArgs _) => { _shell.Ghost.RaceAgainst(null); _runs.SelectedIndex = -1; Say("Not racing a saved run."); };
		_runs.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_filling || (_runs.SelectedItem as ComboBoxItem)?.Tag is not GhostRun run) return;
			_shell.Ghost.RaceAgainst(run);
			Say($"Racing \"{run.Name}\": start a practice race and its ^ marker sets off with your GO.");
		};

		Border card = RouteBarLook.Panel();
		card.Child = new StackPanel
		{
			Spacing = 10.0,
			Children =
			{
				new TextBlock { Text = "Race Against a Run", Classes = { "section" } },
				new TextBlock { Text = "Every practice race is recorded. Save one, then race against it: its ^ marker drives along with your clock, your Position shows P1 or P2, and each checkpoint you both pass is paired with the time gap. Checkpoints are the waypoints of the route you're using (pass within 120 m, in order). A run from another route works too - see which route is faster.", Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap },
				_last,
				new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = "Race against", VerticalAlignment = VerticalAlignment.Center, Width = 96.0 }, _runs, load, stop } },
				_pairs,
				_status
			}
		};
		Content = card;
		DispatcherTimer tick = new DispatcherTimer(TimeSpan.FromMilliseconds(300.0), DispatcherPriority.Background, (object? _, EventArgs _) => Draw());
		Action changed = () => Dispatcher.UIThread.Post(() => FillRuns());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { FillRuns(); Draw(); tick.Start(); GhostStore.Changed += changed; };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { tick.Stop(); GhostStore.Changed -= changed; };
	}

	private void Say(string text, bool bad = false)
	{
		_status.Text = text;
		_status.Foreground = bad ? Bad : Muted;
	}

	private void FillRuns(GhostRun? select = null)
	{
		_filling = true;
		try
		{
			_runs.Items.Clear();
			foreach (var (_, run) in GhostStore.All())
			{
				string route = run.RouteName.Length > 0 && !run.Name.StartsWith(run.RouteName, StringComparison.Ordinal) ? "  ·  " + run.RouteName : "";
				string who = run.Driver.Length > 0 ? "  ·  " + run.Driver : "";
				_runs.Items.Add(new ComboBoxItem { Content = run.Name + route + who + (run.FinishMs == null ? "  (stopped early)" : ""), Tag = run });
				if (select != null && run.Name == select.Name) _runs.SelectedIndex = _runs.Items.Count - 1;
			}
			if (select == null && _shell.Ghost.Opponent is { } now)
				for (int i = 0; i < _runs.Items.Count; i++)
					if (((_runs.Items[i] as ComboBoxItem)?.Tag as GhostRun)?.Name == now.Name) _runs.SelectedIndex = i;
		}
		finally { _filling = false; }
	}

	private void Draw()
	{
		GhostRun? last = _shell.Ghost.LastRun;
		string shape = last == null ? "" : last.Name + last.Samples.Count;
		if (shape != _lastShape)
		{
			_lastShape = shape;
			_last.Children.Clear();
			if (last == null)
			{
				_last.Children.Add(new TextBlock { Text = "No run yet this session - press START RACE (or the race key), drive, and cross the finish (or stop).", Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap });
			}
			else
			{
				TextBox name = new TextBox { Text = last.Name, MinWidth = 320.0 };
				Button save = new Button { Content = "Save run" };
				save.Classes.Add("accent");
				save.Click += (object? _, RoutedEventArgs _) =>
				{
					last.Name = string.IsNullOrWhiteSpace(name.Text) ? last.Name : name.Text.Trim();
					var (path, problem) = GhostStore.Save(last);
					if (path == null) { Say("Couldn't save: " + problem, bad: true); return; }
					FillRuns();
					Say($"Saved as {Path.GetFileName(path)} in runs/ghosts - pick it under Race against, or share the file.");
				};
				_last.Children.Add(new TextBlock { Text = $"YOUR LAST RUN · {RacePanel.Clock(last.LengthMs)}{(last.FinishMs == null ? " (stopped before the finish)" : "")} · {last.Splits.Count} checkpoint{(last.Splits.Count == 1 ? "" : "s")}", FontWeight = FontWeight.SemiBold });
				_last.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { name, save } });
			}
		}

		var pairs = _shell.Ghost.Pairs();
		string pshape = string.Join("|", pairs.Select(p => $"{p.Name}{p.Ghost}{p.You}")) + (_shell.Ghost.Opponent?.Name ?? "");
		if (pshape == _pairShape) return;
		_pairShape = pshape;
		_pairs.Children.Clear();
		_pairs.RowDefinitions.Clear();
		if (_shell.Ghost.Opponent is not { } opp || pairs.Count == 0) return;
		int row = 0;
		if (_shell.Ghost.OtherRoute)
		{
			TextBlock note = new TextBlock { Text = $"The saved run is on another route ({(opp.RouteName.Length > 0 ? opp.RouteName : "no route")}). Checkpoints don't pair up, so Position goes by how far along each route you both are, and the finish times decide it - a quick way to see which route is faster.", Foreground = Muted, FontSize = TypeScale.Note, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) };
			Grid.SetColumnSpan(note, 4);
			_pairs.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			_pairs.Children.Add(note);
			row++;
		}
		void Cell(string text, int col, IBrush? brush = null, bool bold = false)
		{
			TextBlock t = new TextBlock { Text = text, FontFamily = col > 0 ? Mono : FontFamily.Default, Foreground = brush ?? UiTheme.Text, FontWeight = bold ? FontWeight.Bold : FontWeight.Normal, Margin = new Thickness(0, 1) };
			Grid.SetRow(t, row);
			Grid.SetColumn(t, col);
			_pairs.Children.Add(t);
		}
		_pairs.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		Cell(_shell.Ghost.OtherRoute ? "" : "CHECKPOINT", 0, Muted, true);
		Cell("^ SAVED", 1, Muted, true);
		Cell("YOU", 2, Muted, true);
		Cell("±", 3, Muted, true);
		foreach (var (name, ghost, you) in pairs)
		{
			row++;
			_pairs.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			Cell(name, 0);
			Cell(ghost is { } g ? "^ " + RacePanel.Clock(g) : "—", 1);
			Cell(you is { } y ? RacePanel.Clock(y) : "—", 2);
			if (ghost is { } a && you is { } b) Cell((b - a >= 0 ? "+" : "−") + (Math.Abs(b - a) / 1000.0).ToString("0.0") + " s", 3, b - a <= 0 ? Good : Bad);
		}
	}

	private async Task LoadFileAsync()
	{
		if (TopLevel.GetTopLevel(this)?.StorageProvider is not { } storage) return;
		var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "Load a saved run",
			AllowMultiple = false,
			FileTypeFilter = new[] { new FilePickerFileType("Co-Driver runs") { Patterns = new[] { "*.ghost.json", "*.json" } } }
		});
		if (files.Count == 0 || files[0].TryGetLocalPath() is not { } path) return;
		var (run, problem) = GhostStore.Import(path);
		if (run == null) { Say("Couldn't import: " + problem, bad: true); return; }
		FillRuns(run);
		_shell.Ghost.RaceAgainst(run);
		Say($"Loaded \"{run.Name}\" - start a practice race to race it.");
	}
}
