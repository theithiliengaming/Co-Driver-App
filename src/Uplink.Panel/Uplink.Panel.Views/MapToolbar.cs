using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Navigation.Editing;

namespace Uplink.Panel.Views;

/// <summary>What a view does with the shared toolbar's commands.</summary>
public interface IMapCommandHost
{
	/// <summary>Whether the command can run now (otherwise it's grayed out).</summary>
	bool Can(string id);

	/// <summary>Whether the command's tool or switch is on now (it's lit).</summary>
	bool IsOn(string id);

	void Run(string id);

	/// <summary>
	/// Whether this view has the command at all. Commands a view never supports aren't shown (owner, 27 Dec 2026: "a waste of
	/// space to show the ones it can't use"); ones it supports but can't run right now are faded.
	/// </summary>
	bool Supports(string id) => true;
}

/// <summary>
/// v2.1 (owner, 27 Dec 2026): the one map toolbar shared by the Route Map, 3D (Terrain), Flight Course and My Routes, built
/// from <see cref="MapCommands"/>: the view's commands in the same groups and order with the same small icons; hovering
/// shows the name, description and shortcut. Commands that can't run now are grayed out; a tool or switch that's on is lit.
/// Shortcuts work while the view has the keyboard (never while typing in a box, and never in the game).
/// </summary>
public sealed class MapToolbar : CommandRibbon
{
	private static readonly IBrush OnBack = UiTheme.Brush(0x553DC9D6u);
	private readonly IMapCommandHost _host;
	private readonly MapViews _view;
	private readonly Dictionary<string, Button> _buttons = new(StringComparer.Ordinal);
	private readonly DispatcherTimer _tick;

	/// <summary>The quick commands a collapsed toolbar keeps showing.</summary>
	private static readonly string[] Quick = ["save", "undo", "redo", "copy", "paste", "erase"];
	private readonly List<(string Id, Button Button)> _quick = new();
	private readonly bool _collapsible;
	private static readonly HashSet<MapViews> Expanded = new();
	private Button? _expand;

	/// <param name="collapsible">
	/// Starts as one slim row - Tools ▾ and the quick commands (Save, Undo, Redo, Copy, Paste, Erase); Tools ▾ shows every group.
	/// The choice is remembered for the view while Uplink runs.
	/// </param>
	public MapToolbar(MapViews view, IMapCommandHost host, bool collapsible = false)
	{
		// v2.1: the same commands as big buttons on the Touch Deck, while this view is on screen.
		TouchCommands.While(this, TouchName(view), () => TouchSet(view, host));
		_view = view;
		_host = host;
		_collapsible = collapsible;
		if (collapsible)
		{
			_expand = Ui.Little(new Button { Content = "Tools ▾", FontSize = 11.5, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 2, 6, 0) });
			ToolTip.SetTip(_expand, "Show or hide all the tools");
			_expand.Click += (object? _, Avalonia.Interactivity.RoutedEventArgs _) =>
			{
				if (!Expanded.Remove(_view)) Expanded.Add(_view);
				Fold();
			};
			var quick = new List<Control> { _expand };
			foreach (var id in Quick)
			{
				if (!host.Supports(id) || !MapCommands.TryGet(id, out var c) || !c.In(view)) continue;
				Button b = Cmd(c.Glyph, c.Name, c.Tip, () => { if (_host.Can(c.Id)) { _host.Run(c.Id); Refresh(); } });
				_quick.Add((id, b));
				quick.Add(b);
			}
			Group("Tools", quick.ToArray());
		}
		foreach (var (group, all) in MapCommands.For(view))
		{
			var commands = all.Where(c => host.Supports(c.Id)).ToList();
			if (commands.Count == 0) continue;
			var buttons = commands.Select(c =>
			{
				Button b = Cmd(c.Glyph, c.Name, c.Tip, () => { if (_host.Can(c.Id)) { _host.Run(c.Id); Refresh(); } });
				_buttons[c.Id] = b;
				return (Control)b;
			}).ToArray();
			Group(group, buttons);
		}
		Fold();
		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(300), DispatcherPriority.Background, (object? _, EventArgs _) => Refresh());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tick.Start(); Refresh(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
	}

	/// <summary>Collapsed: only the Tools row (Tools ▾ and the quick commands). Expanded: every group (the quick ones hide, as they're in their groups).</summary>
	private void Fold()
	{
		if (!_collapsible || _expand == null) return;
		bool open = Expanded.Contains(_view);
		_expand.Content = open ? "Tools ▴" : "Tools ▾";
		for (int i = 1; i < GroupBoxes.Count; i++) GroupBoxes[i].IsVisible = open;
		foreach (var (_, b) in _quick) b.IsVisible = !open;
	}

	/// <summary>Grays out what can't run and lights what's on.</summary>
	public void Refresh()
	{
		foreach (var (id, b) in _quick)
		{
			bool can = _host.Can(id);
			b.Opacity = can ? 1.0 : 0.3;
		}
		foreach (var (id, b) in _buttons)
		{
			// Not available now: faded, but still there to hover for its name and what it does (a click does nothing).
			bool can = _host.Can(id);
			b.Opacity = can ? 1.0 : 0.3;
			b.Cursor = can ? Cursor.Default : new Cursor(StandardCursorType.No);
			b.Background = _host.IsOn(id) ? OnBack : Brushes.Transparent;
		}
	}

	/// <summary>
	/// Wires a view's keyboard to the toolbar: a key press that matches a command's shortcut runs it (when it can). Typing in a
	/// text box is left alone, except Esc.
	/// </summary>
	public void ListenTo(InputElement view)
	{
		view.AddHandler(KeyDownEvent, (object? _, KeyEventArgs e) =>
		{
			if (e.Handled) return;
			if (e.Source is TextBox && e.Key != Key.Escape) return;
			if (e.Source is NumericUpDown or ComboBox && e.Key != Key.Escape) return;
			string keys = Keys(e);
			if (keys.Length == 0 || MapCommands.ForShortcut(keys, _view) is not { } c || !_buttons.ContainsKey(c.Id)) return;
			if (!_host.Can(c.Id)) return;
			// + and - zoom in and out: the host reads which from the key.
			LastKey = keys;
			_host.Run(c.Id);
			Refresh();
			e.Handled = true;
		}, Avalonia.Interactivity.RoutingStrategies.Tunnel);
	}

	/// <summary>The keys of the shortcut that ran the last command ("" from a click): Zoom tells + from -.</summary>
	public static string LastKey { get; set; } = "";

	private static string TouchName(MapViews view) => view switch
	{
		MapViews.MyRoutes => "Route Builder",
		MapViews.RouteMap => "Map",
		MapViews.Terrain => "3D Terrain",
		MapViews.FlightCourse => "Course Builder",
		_ => "Map"
	};

	/// <summary>The commands that suit a finger, per view, in the order they show; each only if the view has it.</summary>
	private static readonly Dictionary<MapViews, string[]> TouchIds = new()
	{
		[MapViews.MyRoutes] = new[] { "select", "markhere", "move", "rotate", "erase", "undo", "redo", "save", "record", "start", "finish", "checkpoint", "navigateto" },
		[MapViews.RouteMap] = new[] { "pan", "select", "zoomin", "zoomout", "fit", "me", "north", "toggle3d", "mark", "markhere", "measure", "move", "erase", "undo", "save", "navigateto" },
		[MapViews.Terrain] = new[] { "pan", "zoomin", "zoomout", "fit", "me", "north", "toggle3d", "select", "markhere", "measure", "erase", "undo", "save" },
		[MapViews.FlightCourse] = new[] { "select", "planegate", "spheregate", "ceiling", "floor", "move", "rotate", "erase", "undo", "redo", "save", "pan", "zoomin", "zoomout", "fit", "toggle3d" }
	};

	private static readonly Dictionary<string, string> TouchIcons = new()
	{
		["select"] = "select", ["pan"] = "hand", ["zoomin"] = "zoomin", ["zoomout"] = "zoomout", ["fit"] = "fit", ["me"] = "user", ["north"] = "nav",
		["toggle3d"] = "orbit", ["mark"] = "plus", ["markhere"] = "pin", ["measure"] = "ruler", ["move"] = "move", ["rotate"] = "rotate",
		["erase"] = "trash", ["undo"] = "undo", ["redo"] = "redo", ["save"] = "save", ["record"] = "rec", ["start"] = "play", ["finish"] = "flag",
		["checkpoint"] = "star", ["navigateto"] = "route", ["planegate"] = "gate", ["spheregate"] = "sphere", ["ceiling"] = "vtol", ["floor"] = "agl"
	};

	private IReadOnlyList<TouchCommand> TouchSet(MapViews view, IMapCommandHost host)
	{
		var list = new List<TouchCommand>();
		if (!TouchIds.TryGetValue(view, out string[]? ids)) return list;
		foreach (string id in ids)
		{
			if (id is "zoomin" or "zoomout")
			{
				if (!host.Supports("zoom") || !MapCommands.TryGet("zoom", out var z) || !z.In(view)) continue;
				bool outward = id == "zoomout";
				list.Add(new TouchCommand(id, TouchIcons[id], outward ? "Zoom Out" : "Zoom In", () => { LastKey = outward ? "-" : "+"; host.Run("zoom"); LastKey = ""; Refresh(); }));
				continue;
			}
			if (!host.Supports(id) || !MapCommands.TryGet(id, out var c) || !c.In(view)) continue;
			string cid = id;
			list.Add(new TouchCommand(cid, TouchIcons.GetValueOrDefault(cid, "star"), c.Name.Replace(" (Point)", ""), () => { if (host.Can(cid)) { host.Run(cid); Refresh(); } },
				() => host.IsOn(cid), () => host.Can(cid), Accent: cid is "save" or "markhere" or "record"));
		}
		return list;
	}

	/// <summary>A key press as a shortcut's words: "Ctrl+Shift+S", "Del", "Esc", "F2", "+", "M".</summary>
	public static string Keys(KeyEventArgs e)
	{
		string key = e.Key switch
		{
			Key.Delete => "Del",
			Key.Escape => "Esc",
			Key.Home => "Home",
			Key.OemPlus or Key.Add => "+",
			Key.OemMinus or Key.Subtract => "-",
			>= Key.A and <= Key.Z => e.Key.ToString(),
			>= Key.F1 and <= Key.F12 => e.Key.ToString(),
			_ => ""
		};
		if (key.Length == 0) return "";
		var mods = new List<string>();
		if (e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta)) mods.Add("Ctrl");
		if (e.KeyModifiers.HasFlag(KeyModifiers.Shift) && key is not ("+" or "-")) mods.Add("Shift");
		if (e.KeyModifiers.HasFlag(KeyModifiers.Alt)) mods.Add("Alt");
		mods.Add(key);
		return string.Join("+", mods);
	}
}

/// <summary>
/// A small form for a tool's numbers (Move's bearing and distance, a circle's radius...): shown over the map, with OK and
/// Cancel. Enter is OK, Esc is Cancel.
/// </summary>
public sealed class ToolForm : Border
{
	private readonly List<Func<bool>> _reads = new();
	private readonly StackPanel _fields = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _problem = new TextBlock { FontSize = 11.5, Foreground = UiTheme.Brush(0xFFFF6B6Bu), TextWrapping = TextWrapping.Wrap };

	public ToolForm(string title, string? help, Action ok, Action cancel)
	{
		Background = UiTheme.Brush(0xF20A1618u);
		BorderBrush = UiTheme.Brush(0xFF1B525Cu);
		BorderThickness = new Thickness(1);
		CornerRadius = new CornerRadius(8);
		Padding = new Thickness(12);
		MinWidth = 280;
		MaxWidth = 360;
		var okButton = new Button { Content = "OK", Classes = { "accent" }, IsDefault = true };
		okButton.Click += (object? _, Avalonia.Interactivity.RoutedEventArgs _) => { if (_reads.All(r => r())) ok(); };
		var cancelButton = new Button { Content = "Cancel", IsCancel = true };
		cancelButton.Click += (object? _, Avalonia.Interactivity.RoutedEventArgs _) => cancel();
		var body = new StackPanel { Spacing = 8.0 };
		body.Children.Add(new TextBlock { Text = title, FontWeight = FontWeight.Bold, FontSize = 14 });
		if (help != null) body.Children.Add(new TextBlock { Text = help, FontSize = 11.5, Foreground = UiTheme.Brush(0xBFCFE9F5u), TextWrapping = TextWrapping.Wrap });
		body.Children.Add(_fields);
		body.Children.Add(_problem);
		body.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { okButton, cancelButton } });
		Child = body;
	}

	private void Row(string label, Control field) => _fields.Children.Add(new DockPanel
	{
		Children = { Docked(new TextBlock { Text = label, Width = 130, VerticalAlignment = VerticalAlignment.Center, FontSize = 12.5 }), field }
	});

	private static Control Docked(Control c) { DockPanel.SetDock(c, Dock.Left); return c; }

	/// <summary>A number field; <paramref name="set"/> gets it on OK (refused outside min..max).</summary>
	public ToolForm Number(string label, double value, double min, double max, Action<double> set, string format = "0.###")
	{
		var box = new TextBox { Text = value.ToString(format, System.Globalization.CultureInfo.InvariantCulture), Width = 120, HorizontalAlignment = HorizontalAlignment.Left };
		Row(label, box);
		_reads.Add(() =>
		{
			if (!double.TryParse((box.Text ?? "").Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v) || v < min || v > max)
			{
				_problem.Text = $"{label}: a number from {min:0.###} to {max:0.###}";
				return false;
			}
			set(v);
			return true;
		});
		return this;
	}

	public ToolForm Text(string label, string value, Action<string> set)
	{
		var box = new TextBox { Text = value, MinWidth = 180 };
		Row(label, box);
		_reads.Add(() => { set((box.Text ?? "").Trim()); return true; });
		return this;
	}

	/// <summary>A choice; <paramref name="set"/> gets the chosen index on OK.</summary>
	public ToolForm Choice(string label, IReadOnlyList<string> options, int chosen, Action<int> set)
	{
		var box = new ComboBox { MinWidth = 180 };
		foreach (var o in options) box.Items.Add(new ComboBoxItem { Content = o });
		box.SelectedIndex = Math.Clamp(chosen, 0, Math.Max(0, options.Count - 1));
		Row(label, box);
		_reads.Add(() => { set(Math.Max(0, box.SelectedIndex)); return true; });
		return this;
	}
}
