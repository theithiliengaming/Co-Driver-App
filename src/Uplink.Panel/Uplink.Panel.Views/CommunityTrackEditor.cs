using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race Control ▸ Tracks ▸ Community… (v2.1, staff): puts an official track on the Interstellar Community Leaderboard -
/// published or not, race type, place, prize, instructions, the countdown, the pre-start steps (each with its spot, set from
/// where you stand in the game) and an optional finish zone (e.g. a shelter entered through its airlock).
/// </summary>
public sealed class CommunityTrackEditor : Window
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	private static readonly (string Kind, string Words)[] StepKinds =
	[
		(CommunityStepKinds.At, "Be at a Spot"),
		(CommunityStepKinds.Zone, "Be Inside a Zone (Hab, Shelter, Airlock)"),
		(CommunityStepKinds.OnFootAt, "Leave the Vehicle Here (On Foot at a Spot)"),
		(CommunityStepKinds.InVehicle, "Be in a Vehicle"),
		(CommunityStepKinds.Tick, "A Box the Racer Ticks")
	];

	private readonly IEventDeskSource _desk;
	private readonly ITrackLibrarySource _tracks;
	private readonly CommunityTrackSettings _s;
	private readonly StackPanel _steps = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _finish = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap };

	public static void Open(Window? owner, IEventDeskSource desk, ITrackLibrarySource tracks, MapSummary track)
	{
		var editor = new CommunityTrackEditor(desk, tracks, track);
		if (owner != null) editor.Show(owner); else editor.Show();
	}

	private CommunityTrackEditor(IEventDeskSource desk, ITrackLibrarySource tracks, MapSummary track)
	{
		_desk = desk;
		_tracks = tracks;
		Title = "Uplink · Community Track · " + track.Name;
		Width = 760;
		Height = 760;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		var was = desk.Desk?.Community.FirstOrDefault(c => c.Settings.TrackId == track.Id)?.Settings;
		// Work on a copy, so closing without saving changes nothing.
		_s = was == null ? new CommunityTrackSettings { TrackId = track.Id, Region = track.Location }
			: System.Text.Json.JsonSerializer.Deserialize<CommunityTrackSettings>(System.Text.Json.JsonSerializer.Serialize(was))!;

		var published = new CheckBox { Content = "Published (on the Community Leaderboard for everyone)", IsChecked = _s.Published };
		published.IsCheckedChanged += (object? _, RoutedEventArgs _) => _s.Published = published.IsChecked == true;
		var type = new ComboBox { MinWidth = 160 };
		foreach (var t in CommunityRaceTypes.All) type.Items.Add(new ComboBoxItem { Content = CommunityRaceTypes.Words(t), Tag = t });
		type.SelectedIndex = Math.Max(0, Array.IndexOf(CommunityRaceTypes.All, _s.RaceType));
		type.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (type.SelectedItem is ComboBoxItem { Tag: string t }) _s.RaceType = t; };
		var region = Box(_s.Region, v => _s.Region = v, "e.g. Stanton · Daymar");
		var prize = Box(_s.Prize, v => _s.Prize = v, "Optional, e.g. Top time on 1 Feb wins a Cyclone");
		var instructions = Box(_s.Instructions, v => _s.Instructions = v, "What racers read before the start");
		instructions.AcceptsReturn = true;
		instructions.TextWrapping = TextWrapping.Wrap;
		instructions.Height = 90;
		var countdown = Number(_s.CountdownSeconds, 3, 120, v => _s.CountdownSeconds = (int)v);
		var radius = Number(_s.CheckpointRadiusM, 5, 2000, v => _s.CheckpointRadiusM = v);
		ToolTip.SetTip(radius, "For a track made from a route (no gates): each point after the first is a checkpoint, reached within this many meters.");
		var discord = new CheckBox { Content = "Post New Records to Discord", IsChecked = _s.DiscordPosts };
		discord.IsCheckedChanged += (object? _, RoutedEventArgs _) => _s.DiscordPosts = discord.IsChecked == true;

		var add = new Button { Content = "+ Add a Step" };
		add.Click += (object? _, RoutedEventArgs _) =>
		{
			if (_s.Steps.Count >= CommunityRules.MaxSteps) { Say($"At most {CommunityRules.MaxSteps} steps.", bad: true); return; }
			_s.Steps.Add(new CommunityStep { Kind = CommunityStepKinds.At, Text = "" });
			BuildSteps();
		};
		var save = new Button { Content = "Save", Classes = { "accent" } };
		save.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (CommunityRules.Problem(_s) is { } problem) { Say("Can't save: " + problem + ".", bad: true); return; }
			var reply = await _desk.AskAsync(new EventRequest { Action = EventRequest.CommunitySave, Community = _s });
			Say(reply.Ok ? Cap(reply.Detail) : "Not saved: " + reply.Error, bad: !reply.Ok);
		};
		var close = new Button { Content = "Close" };
		close.Click += (object? _, RoutedEventArgs _) => Close();

		BuildSteps();
		BuildFinish();
		Content = new ScrollViewer
		{
			Content = new StackPanel
			{
				Spacing = 10, Margin = new Thickness(16),
				Children =
				{
					new TextBlock { Text = track.Name, FontSize = 18, FontWeight = FontWeight.Bold },
					new TextBlock { Text = "Racers race it solo whenever they like; the server times every run from their position. Steps are met before Start unlocks; Start begins the countdown.", Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap },
					published,
					Row("Race Type", type), Row("Place", region), Row("Prize", prize), Row("Instructions", instructions),
					Row("Countdown (s)", countdown), Row("Checkpoint Radius (m)", radius), discord,
					new TextBlock { Text = "Before the Start", Classes = { "section" } },
					new TextBlock { Text = "Every step must be met before the racer can press Start. Spots and zones are checked by the server from the racer's position; stand on the spot in the game and press Use My Position. On foot and in a vehicle come from game telemetry on the racer's PC (it never leaves their PC).", Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap },
					_steps, add,
					new TextBlock { Text = "Finish", Classes = { "section" } },
					_finish,
					_status,
					new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { save, close } }
				}
			}
		};
	}

	private static string Cap(string? s) => string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s[1..] + ".";

	private void Say(string text, bool bad = false) { _status.Text = text; _status.Foreground = bad ? Bad : Good; }

	private static TextBox Box(string value, Action<string> set, string watermark)
	{
		var box = new TextBox { Text = value, Watermark = watermark, MinWidth = 360 };
		box.TextChanged += (object? _, TextChangedEventArgs _) => set(box.Text ?? "");
		return box;
	}

	private static NumericUpDown Number(double value, double min, double max, Action<double> set)
	{
		var n = new NumericUpDown { Value = (decimal)value, Minimum = (decimal)min, Maximum = (decimal)max, Increment = 1, Width = 140, FormatString = "0" };
		n.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs e) => { if (e.NewValue is { } v) set((double)v); };
		return n;
	}

	private static Control Row(string label, Control field) => new StackPanel
	{
		Orientation = Orientation.Horizontal, Spacing = 10,
		Children = { new TextBlock { Text = label, Width = 170, VerticalAlignment = VerticalAlignment.Center, FontSize = 13 }, field }
	};

	/// <summary>Sets a spot from where you stand in the game now; false (with a message) when Uplink doesn't know.</summary>
	private bool Here(Action<Vec3> set)
	{
		if (_tracks.HereKm() is not { } here) { Say("Uplink doesn't know where you are - stand on the spot in the game with r_DisplayInfo on, then try again.", bad: true); return false; }
		set(here);
		Say($"Spot set: {here.X:0.000}, {here.Y:0.000}, {here.Z:0.000} km.");
		return true;
	}

	private void BuildSteps()
	{
		_steps.Children.Clear();
		if (_s.Steps.Count == 0) _steps.Children.Add(new TextBlock { Text = "No steps: racers can start as soon as they pick the track.", Foreground = Muted, FontSize = 12 });
		for (int i = 0; i < _s.Steps.Count; i++)
		{
			var step = _s.Steps[i];
			var kind = new ComboBox { Width = 290 };
			foreach (var (k, words) in StepKinds) kind.Items.Add(new ComboBoxItem { Content = words, Tag = k });
			kind.SelectedIndex = Math.Max(0, Array.FindIndex(StepKinds, x => x.Kind == step.Kind));
			kind.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (kind.SelectedItem is ComboBoxItem { Tag: string k }) { step.Kind = k; BuildSteps(); } };
			var text = Box(step.Text, v => step.Text = v, "What the racer reads, e.g. Begin inside the shelter");
			text.MinWidth = 300;
			var remove = Ui.Little(new Button { Content = "✕" });
			ToolTip.SetTip(remove, "Remove this step");
			int at = i;
			remove.Click += (object? _, RoutedEventArgs _) => { _s.Steps.RemoveAt(at); BuildSteps(); };
			var up = Ui.Little(new Button { Content = "▲", IsEnabled = i > 0 });
			ToolTip.SetTip(up, "Move up");
			up.Click += (object? _, RoutedEventArgs _) => { (_s.Steps[at - 1], _s.Steps[at]) = (_s.Steps[at], _s.Steps[at - 1]); BuildSteps(); };
			var panel = new StackPanel { Spacing = 4 };
			panel.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { new TextBlock { Text = $"{i + 1}.", VerticalAlignment = VerticalAlignment.Center, Width = 18 }, kind, up, remove } });
			panel.Children.Add(text);
			if (CommunityStepKinds.HasSpot(step.Kind))
			{
				bool set = step.X != 0 || step.Y != 0 || step.Z != 0;
				var spot = new TextBlock { Text = set ? $"Spot: {step.X:0.000}, {step.Y:0.000}, {step.Z:0.000} km" : "No spot yet", Foreground = set ? Muted : Bad, FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
				var mine = Ui.Little(new Button { Content = "📍 Use My Position" });
				mine.Click += (object? _, RoutedEventArgs _) => { if (Here(v => { step.X = v.X; step.Y = v.Y; step.Z = v.Z; })) BuildSteps(); };
				var row = new WrapPanel { Orientation = Orientation.Horizontal, Children = { mine, new TextBlock { Text = "  ", Width = 6 }, spot } };
				panel.Children.Add(row);
				panel.Children.Add(Row(step.Kind == CommunityStepKinds.Zone ? "Zone Radius (m)" : "Within (m)", Number(step.RadiusM, 1, 2000, v => step.RadiusM = v)));
				if (step.Kind == CommunityStepKinds.Zone) panel.Children.Add(Row("Zone Half Height (m)", Number(step.HalfHeightM, 0, 200, v => step.HalfHeightM = v)));
			}
			_steps.Children.Add(new Border { Padding = new Thickness(8), CornerRadius = new CornerRadius(6), Background = UiTheme.Brush(0x14FFFFFFu), Child = panel });
		}
	}

	private void BuildFinish()
	{
		_finish.Children.Clear();
		var zoned = new CheckBox { Content = "Finish on Entering a Zone (instead of the track's finish gate)", IsChecked = _s.FinishZone != null };
		ToolTip.SetTip(zoned, "E.g. a shelter entered through its airlock: draw the zone around the inside. The track's last gate is then not used; any gates before it are checkpoints.");
		zoned.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			_s.FinishZone = zoned.IsChecked == true ? (_s.FinishZone ?? new CommunityZone { Name = "the shelter" }) : null;
			BuildFinish();
		};
		_finish.Children.Add(zoned);
		if (_s.FinishZone is not { } z) return;
		bool set = z.X != 0 || z.Y != 0 || z.Z != 0;
		var mine = Ui.Little(new Button { Content = "📍 Use My Position (Stand Inside)" });
		mine.Click += (object? _, RoutedEventArgs _) => { if (Here(v => { z.X = v.X; z.Y = v.Y; z.Z = v.Z; })) BuildFinish(); };
		_finish.Children.Add(Row("Zone Name", Box(z.Name, v => z.Name = v, "e.g. Eager Flats Aid Shelter")));
		_finish.Children.Add(new WrapPanel { Children = { mine, new TextBlock { Text = set ? $"   Center: {z.X:0.000}, {z.Y:0.000}, {z.Z:0.000} km" : "   No center yet", Foreground = set ? Muted : Bad, FontSize = 12, VerticalAlignment = VerticalAlignment.Center } } });
		_finish.Children.Add(Row("Zone Radius (m)", Number(z.RadiusM, 1, 500, v => z.RadiusM = v)));
		_finish.Children.Add(Row("Zone Half Height (m)", Number(z.HalfHeightM, 0, 200, v => z.HalfHeightM = v)));
	}
}
