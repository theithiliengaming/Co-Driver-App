using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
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
	}

	/// <summary>On the game (click-through follows the HUD) or on its own screen (taps work, never takes focus).</summary>
	public void SetMode(bool onGame, bool clickThrough)
	{
		bool want = onGame && clickThrough;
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
		Build(s, _seenVehicle);
		foreach (var it in _items) it.View.Update(d);
		Arrange();
	}

	private void Build(SideBarSettings s, bool vehicle)
	{
		List<SideBarItem> list = s.ListFor(vehicle);
		string key = vehicle + "|" + s.Edge + "|" + s.Gap + "|" + s.Match + "|" + string.Join(",", list.Select(i => i.Id + ":" + i.Size))
			+ "|" + string.Join(",", list.Select(i => TelemetryPanelsSettings.Current.StyleKey(i.Id, onGame: true)));
		if (key == _built) return;
		_built = key;
		_items.Clear();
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
			_stack.Children.Add(box);
		}
		// Gap 0: the panels share one glass frame.
		for (int i = 0; i < _items.Count; i++)
		{
			bool first = i == 0, last = i == _items.Count - 1;
			if (s.Gap == 0)
				_items[i].View.SetJoined(!s.Upright && !first, s.Upright && !first, !s.Upright && !last, s.Upright && !last);
		}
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
