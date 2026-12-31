using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Uplink.Panel.Interop;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1.2 Side Bar: telemetry panels in one bar on one edge, on the game or on another screen. It holds its place and
/// length; at a vehicle's controls it shows the vehicle list, on foot the on-foot list. Each panel keeps its look - the
/// bar only scales it (its size, then all a little smaller when the list wouldn't fit the bar's length).
/// </summary>
public sealed class SideBarWindow : Window
{
	private readonly StackPanel _stack = new();
	private readonly List<(TelemetryModuleView View, LayoutTransformControl Box, double Size, double Own)> _items = new();
	private string _built = "";
	private bool? _vehicle;
	private bool _seenVehicle;
	private long _flipAt;
	private bool _clickThrough;
	private bool _onGame;
	private (double X, double Y, double W, double H, double K) _area;
	private TelemetryData? _last;
	// Editing: which panel is being dragged, and whether the bar itself is.
	private int _drag = -1;
	private bool _dragBar;
	private readonly List<Control> _wraps = new();

	public SideBarWindow()
	{
		Title = "Uplink Side Bar";
		SystemDecorations = SystemDecorations.None;
		Background = Brushes.Transparent;
		TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		SizeToContent = SizeToContent.Manual;
		Content = _stack;
		Opened += (_, _) =>
		{
			Win32ClickThrough.Apply(this, _clickThrough);
			if (!_clickThrough) Win32ClickThrough.NoActivate(this);
		};
		PointerMoved += OnDragMove;
		PointerReleased += OnDragEnd;
		PointerCaptureLost += (_, _) => EndDrag();
	}

	private bool _editing;

	/// <summary>Editing at full size: clicks reach the bar (never click-through), and each panel gets a grip.</summary>
	public void SetEditing(bool on)
	{
		if (on == _editing) return;
		_editing = on;
		_built = "";
		if (!IsVisible) return;
		if (on) Win32ClickThrough.Apply(this, false);
		else if (_clickThrough) Win32ClickThrough.Apply(this, true);
		if (_last != null) Update(_last);
	}

	/// <summary>On the game (click-through follows the HUD) or on its own screen (taps work, never takes focus).</summary>
	public void SetMode(bool onGame, bool clickThrough)
	{
		bool want = onGame && clickThrough && !_editing;
		if (onGame == _onGame && want == _clickThrough) return;
		_onGame = onGame;
		_clickThrough = want;
		if (!IsVisible) return;
		if (want) Win32ClickThrough.Apply(this, true);
		else { Win32ClickThrough.Apply(this, false); Win32ClickThrough.NoActivate(this); }
	}

	/// <summary>The area it stands in, in pixels, and the screen's scaling.</summary>
	public void PlaceIn(double x, double y, double w, double h, double k)
	{
		_area = (x, y, w, h, k <= 0 ? 1 : k);
		Arrange();
	}

	public void Update(TelemetryData d)
	{
		SideBarSettings s = SideBarSettings.Current;
		// At a vehicle's controls, or on foot: a change has to hold for a second and a half (no flicker at the door).
		bool vehicle = !SideBarSettings.ForceOnFoot && d.Has("vehicle.state.");
		long now = Environment.TickCount64;
		if (_vehicle == null) { _vehicle = vehicle; _flipAt = 0; }
		else if (vehicle != _vehicle)
		{
			if (_flipAt == 0) _flipAt = now + 1500;
			else if (now >= _flipAt) { _vehicle = vehicle; _flipAt = 0; }
		}
		else _flipAt = 0;
		_seenVehicle = _vehicle == true;
		_last = d;
		Build(s, _editing ? SideBarSettings.EditingVehicle : _seenVehicle);
		foreach (var it in _items) it.View.Update(d);
		Arrange();
	}

	private void Build(SideBarSettings s, bool vehicle)
	{
		List<SideBarItem> list = s.ListFor(vehicle);
		string key = _editing + "|" + vehicle + "|" + s.Edge + "|" + s.Gap + "|" + s.Match + "|" + string.Join(",", list.Select(i => i.Id + ":" + i.Size))
			+ "|" + string.Join(",", list.Select(i => TelemetryPanelsSettings.Current.StyleKey(i.Id, onGame: true)));
		if (key == _built) return;
		_built = key;
		_items.Clear();
		_wraps.Clear();
		_stack.Children.Clear();
		_stack.Orientation = s.Upright ? Orientation.Vertical : Orientation.Horizontal;
		_stack.Spacing = s.Gap;
		foreach (SideBarItem item in list)
		{
			if (TelemetryPanelsSettings.All.FirstOrDefault(p => p.Id == item.Id) is not { } info) continue;
			var view = new TelemetryModuleView(info, onGame: true, across: !s.Upright);
			var box = new LayoutTransformControl
			{
				Child = view,
				HorizontalAlignment = s.Edge == "right" ? HorizontalAlignment.Right : HorizontalAlignment.Left,
				VerticalAlignment = s.Edge == "bottom" ? VerticalAlignment.Bottom : VerticalAlignment.Top
			};
			_items.Add((view, box, item.Size, view.Width));
			if (_editing)
			{
				// A grip above each panel: drag it to reorder; − and + size it; ✕ takes it out of the bar.
				int at = _items.Count - 1;
				var wrap = new StackPanel { Spacing = 2, Children = { Grip(info.Name, at, vehicle), box } };
				_wraps.Add(wrap);
				_stack.Children.Add(wrap);
			}
			else _stack.Children.Add(box);
		}
		if (_editing)
		{
			// The bar's own grip, first: drag it to any edge, and along it.
			var bar = new Border
			{
				Background = new SolidColorBrush(Color.FromArgb(230, 253, 144, 76)), CornerRadius = new CornerRadius(4), Padding = new Thickness(8, 4),
				Cursor = new Cursor(StandardCursorType.SizeAll),
				Child = new TextBlock { Text = "⠿  SIDE BAR · " + (vehicle ? "IN A VEHICLE" : "ON FOOT") + " · drag to place", FontSize = 11, FontWeight = FontWeight.Bold, Foreground = Brushes.Black }
			};
			bar.PointerPressed += (_, e) => { _dragBar = true; e.Pointer.Capture(this); e.Handled = true; };
			_stack.Children.Insert(0, bar);
		}
		// Gap 0: the panels share one glass frame.
		for (int i = 0; i < _items.Count; i++)
		{
			bool first = i == 0, last = i == _items.Count - 1;
			if (s.Gap == 0)
				_items[i].View.SetJoined(!s.Upright && !first, s.Upright && !first, !s.Upright && !last, s.Upright && !last);
		}
	}

	private Control Grip(string name, int at, bool vehicle)
	{
		Button Small(string text, string tip, Action click)
		{
			var b = new Button { Content = text, FontSize = 11, Padding = new Thickness(7, 0), MinHeight = 20, Height = 20, VerticalContentAlignment = VerticalAlignment.Center };
			ToolTip.SetTip(b, tip);
			b.Click += (_, e) => { e.Handled = true; click(); };
			return b;
		}
		void Change(Func<List<SideBarItem>, bool> edit)
		{
			var list = SideBarSettings.Current.ListFor(vehicle).ToList();
			if (at >= list.Count || !edit(list)) return;
			SideBarSettings.Set(SideBarSettings.Current.WithList(vehicle, list));
			if (_last != null) Update(_last);
		}
		var label = new TextBlock { Text = "⠿  " + name, FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
		var buttons = new StackPanel
		{
			Orientation = Orientation.Horizontal, Spacing = 3, HorizontalAlignment = HorizontalAlignment.Right,
			Children =
			{
				Small("−", "Smaller", () => Change(l => { double n = SideBarSettings.Step(l[at].Size, -1); if (n == l[at].Size) return false; l[at] = l[at] with { Size = n }; return true; })),
				Small("+", "Bigger", () => Change(l => { double n = SideBarSettings.Step(l[at].Size, 1); if (n == l[at].Size) return false; l[at] = l[at] with { Size = n }; return true; })),
				Small("✕", "Take it out of the bar", () => Change(l => { l.RemoveAt(at); return true; }))
			}
		};
		var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		g.Children.Add(label);
		Grid.SetColumn(buttons, 1);
		g.Children.Add(buttons);
		var grip = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(215, 14, 30, 42)), BorderBrush = new SolidColorBrush(Color.FromArgb(255, 0, 200, 200)), BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(3), Padding = new Thickness(6, 2), Cursor = new Cursor(StandardCursorType.Hand), Child = g, MinWidth = 160
		};
		ToolTip.SetTip(grip, "Drag to move " + name + " up or down the bar (across: left or right)");
		grip.PointerPressed += (_, e) =>
		{
			if (e.Source is Visual v && v.FindAncestorOfType<Button>(true) != null) return;
			_drag = at;
			e.Pointer.Capture(this);
			e.Handled = true;
			if (at < _wraps.Count) _wraps[at].Opacity = 0.6;
		};
		return grip;
	}

	private void OnDragMove(object? sender, PointerEventArgs e)
	{
		if (!_editing) return;
		SideBarSettings s = SideBarSettings.Current;
		if (_dragBar)
		{
			// The bar goes to the edge nearest the pointer, its start under the pointer.
			PixelPoint p = this.PointToScreen(e.GetPosition(this));
			double k = _area.K;
			double l = p.X - _area.X, r = _area.X + _area.W - p.X, t = p.Y - _area.Y, b = _area.Y + _area.H - p.Y;
			double min = Math.Min(Math.Min(l, r), Math.Min(t, b));
			string edge = min == l ? "left" : min == r ? "right" : min == t ? "top" : "bottom";
			bool upright = edge is "left" or "right";
			double room = upright ? _area.H : _area.W;
			double lengthPx = room * s.LengthPct / 100.0;
			double from = Math.Max(s.Margin * k, (room - lengthPx) / 2);
			double along = upright ? p.Y - _area.Y : p.X - _area.X;
			int offset = (int)Math.Round((along - from) / k);
			if (edge != s.Edge || offset != s.Offset || s.Align != "start")
			{
				SideBarSettings.Preview(s with { Edge = edge, Align = "start", Offset = offset });
				if (_last != null) Update(_last);
			}
			return;
		}
		if (_drag < 0 || _wraps.Count < 2) return;
		// Reorder: the dragged panel goes where the pointer is among the others' middles.
		Point at = e.GetPosition(_stack);
		double pos = s.Upright ? at.Y : at.X;
		int target = 0;
		for (int i = 0; i < _wraps.Count; i++)
		{
			if (i == _drag) continue;
			Rect bnd = _wraps[i].Bounds;
			double mid = s.Upright ? bnd.Y + bnd.Height / 2 : bnd.X + bnd.Width / 2;
			if (pos > mid) target++;
		}
		target = Math.Clamp(target, 0, _wraps.Count - 1);
		if (target == _drag) return;
		bool vehicle = SideBarSettings.EditingVehicle;
		var list = s.ListFor(vehicle).ToList();
		if (_drag >= list.Count) return;
		SideBarItem moved = list[_drag];
		list.RemoveAt(_drag);
		list.Insert(Math.Min(target, list.Count), moved);
		SideBarSettings.Preview(s.WithList(vehicle, list));
		_drag = target;
		if (_last != null) Update(_last);
		if (_drag < _wraps.Count) _wraps[_drag].Opacity = 0.6;
	}

	private void OnDragEnd(object? sender, PointerReleasedEventArgs e) => EndDrag();

	private void EndDrag()
	{
		if (_drag < 0 && !_dragBar) return;
		_drag = -1;
		_dragBar = false;
		foreach (Control w in _wraps) w.Opacity = 1;
		SideBarSettings.Set(SideBarSettings.Current); // saves what the drag previewed
	}

	/// <summary>Sizes each panel (its size × the bar's scale, then all smaller to fit the length) and places the bar.</summary>
	private void Arrange()
	{
		if (_area.W <= 0) return;
		SideBarSettings s = SideBarSettings.Current;
		double k = _area.K;
		double lengthPx = (s.Upright ? _area.H : _area.W) * s.LengthPct / 100.0;
		double length = lengthPx / k;
		// One shared column: each frame is widened (or, across, made taller) so that once scaled, all are as wide (tall)
		// as the biggest. Its graphics keep their own size.
		double biggest = _items.Count == 0 ? 1 : _items.Max(i => i.Size);
		foreach (var it in _items)
		{
			// A panel laid out for a bar (the Loadout) sizes itself: its own width is NaN.
			double own = double.IsNaN(it.Own) ? TelemetryModuleView.PanelWidth : it.Own;
			it.View.Width = s.Match && s.Upright ? own * biggest / it.Size : it.Own;
			it.View.MinHeight = 0;
		}
		var natural = new List<Size>();
		foreach (var it in _items)
		{
			it.View.Measure(Size.Infinity);
			natural.Add(it.View.DesiredSize);
		}
		if (s.Match && !s.Upright && _items.Count > 0)
		{
			double tallest = Enumerable.Range(0, _items.Count).Max(i => natural[i].Height * _items[i].Size);
			for (int i = 0; i < _items.Count; i++)
			{
				_items[i].View.MinHeight = tallest / _items[i].Size;
				natural[i] = new Size(natural[i].Width, tallest / _items[i].Size);
			}
		}
		double want = 0;
		for (int i = 0; i < _items.Count; i++) want += (s.Upright ? natural[i].Height : natural[i].Width) * s.Scale * _items[i].Size;
		want += s.Gap * Math.Max(0, _items.Count - 1);
		double fit = want > length && want > 0 ? Math.Max(0.3, (length - s.Gap * Math.Max(0, _items.Count - 1)) / Math.Max(1, want - s.Gap * Math.Max(0, _items.Count - 1))) : 1;
		double cross = 0, along = 0;
		for (int i = 0; i < _items.Count; i++)
		{
			double sc = s.Scale * _items[i].Size * fit;
			var box = _items[i].Box;
			if (box.LayoutTransform is not ScaleTransform st || Math.Abs(st.ScaleX - sc) > 0.002) box.LayoutTransform = new ScaleTransform(sc, sc);
			cross = Math.Max(cross, (s.Upright ? natural[i].Width : natural[i].Height) * sc);
			along += (s.Upright ? natural[i].Height : natural[i].Width) * sc;
		}
		along += s.Gap * Math.Max(0, _items.Count - 1);
		double w = Math.Max(20, s.Upright ? cross : Math.Min(length, along));
		double h = Math.Max(20, s.Upright ? Math.Min(length, along) : cross);
		if (_editing)
		{
			// The grips take room too while editing.
			_stack.Measure(Size.Infinity);
			w = Math.Max(w, _stack.DesiredSize.Width);
			h = Math.Max(h, _stack.DesiredSize.Height);
		}
		if (Math.Abs(Width - w) > 0.5) Width = w;
		if (Math.Abs(Height - h) > 0.5) Height = h;
		double m = s.Margin * k;
		// The bar's length sits in the middle of its edge; panels start at the top (upright) or the left (across) of it,
		// so a panel that grows or shrinks (Vector on or off, quantum shown or not) never moves the ones above it.
		// The group sits at the start, middle or end of the bar's length, plus the nudge.
		double room = (s.Upright ? _area.H : _area.W);
		double from = Math.Max(m, (room - lengthPx) / 2), to = Math.Min(room - m, from + lengthPx);
		double groupPx = (s.Upright ? h : w) * k;
		double at0 = s.Align switch
		{
			"center" => (from + to - groupPx) / 2,
			"end" => to - groupPx,
			_ => from
		} + s.Offset * k;
		at0 = Math.Clamp(at0, 0, Math.Max(0, room - groupPx));
		double startX = _area.X + at0;
		double startY = _area.Y + at0;
		double x = s.Edge switch
		{
			"left" => _area.X + m,
			"right" => _area.X + _area.W - m - w * k,
			_ => startX
		};
		double y = s.Edge switch
		{
			"top" => _area.Y + m,
			"bottom" => _area.Y + _area.H - m - h * k,
			_ => startY
		};
		var at = new PixelPoint((int)Math.Round(x), (int)Math.Round(y));
		if (Position != at) Position = at;
	}
}
