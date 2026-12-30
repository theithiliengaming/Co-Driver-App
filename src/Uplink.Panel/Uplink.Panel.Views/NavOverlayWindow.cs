using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using CompiledAvaloniaXaml;
using Uplink.Capture;
using Uplink.Navigation;
using Uplink.Panel.Interop;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public class NavOverlayWindow : Window
{
	private static readonly IBrush MarkerBrush = new SolidColorBrush(Color.FromRgb(127, 227, 255));

	private static readonly IBrush LabelBrush = new SolidColorBrush(Color.FromRgb(207, 233, 245));

	private static readonly IBrush ClassicShadow = new SolidColorBrush(Color.FromArgb(176, 4, 10, 16));

	/// <summary>Marker labels' backing: the theme's glass in the Instruments look (v2.1), else the classic dark.</summary>
	private static IBrush ShadowBrush => OverlayGlass.On ? OverlayGlass.Back(176) : ClassicShadow;

	private static readonly IBrush EdgeBrush = new SolidColorBrush(Color.FromArgb(176, 79, 168, 204));

	private static readonly IBrush IconEdgeBrush = new SolidColorBrush(Color.FromArgb(230, 4, 10, 16));

	private double _scale = 1.0;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Canvas MarkerCanvas;

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public NavOverlayWindow()
	{
		InitializeComponent();
		// Over the game: always the dark look, whatever the panel's theme (UiTheme).
		RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
		Foreground = new ImmutableSolidColorBrush(4293321950u);
		Opened += OnOpened;
	}

	private void OnOpened(object? sender, EventArgs e)
	{
		Background = Brushes.Transparent;
		TransparencyLevelHint = new _003C_003Ez__ReadOnlySingleElementList<WindowTransparencyLevel>(WindowTransparencyLevel.Transparent);
		Win32ClickThrough.Apply(this, clickThrough: true);
	}

	public void Track(GameWindowState game)
	{
		if (game.Found)
		{
			if (Position.X != game.X || Position.Y != game.Y)
			{
				Position = new PixelPoint(game.X, game.Y);
			}
			_scale = ((RenderScaling <= 0.0) ? 1.0 : RenderScaling);
			double num = (double)game.Width / _scale;
			double num2 = (double)game.Height / _scale;
			if (Math.Abs(Width - num) > 0.5 || Math.Abs(Height - num2) > 0.5)
			{
				Width = num;
				Height = num2;
			}
		}
	}

	public void Draw(IReadOnlyList<NavTargetViewModel> targets)
	{
		Draw(targets, null, shortLabels: false);
	}

	private bool _shortLabels;

	/// <summary>
	/// Draws the markers, and the route banner when <paramref name="next"/> is given. With
	/// <paramref name="shortLabels"/>, route markers show only their number and distance, and the banner
	/// carries the next point's details all the time (its note still only when close).
	/// </summary>
	public void Draw(IReadOnlyList<NavTargetViewModel> targets, RouteNext? next, bool shortLabels)
	{
		_shortLabels = shortLabels;
		Canvas canvas = this.FindControl<Canvas>("MarkerCanvas");
		if (canvas == null)
		{
			return;
		}
		canvas.Children.Clear();
		double num = Width * _scale;
		double num2 = Height * _scale;
		if (num <= 0.0 || num2 <= 0.0)
		{
			return;
		}
		if (next != null && (shortLabels || (next.Approaching && next.Target.Note.Length > 0)))
		{
			RouteBanner(canvas, num / 2.0, num2 * 0.035, next, targets);
		}
		int num3 = 0;
		foreach (NavTargetViewModel item in targets.Where((NavTargetViewModel t) => t.Near))
		{
			Pinned(canvas, num / 2.0, num2 * 0.12 + (double)(num3++ * 44) * _scale, item);
		}
		foreach (NavTargetViewModel target in targets)
		{
			ScreenPoint? screen = target.Screen;
			if (target.Party != null)
			{
				// Party members: a marker in their colour when in view, else an arrow at the screen edge (also behind you).
				// With "keep party and team markers in focus", anyone outside the focus box rides its edge instead.
				if (screen is { InFront: true, OnScreen: true } seen && (!OverlayExtras.Current.PartyFocus || FocusBox(num, num2).Contains(seen.X, seen.Y)))
				{
					PartyMarker(canvas, seen.X, seen.Y, target, target.Party);
				}
				else
				{
					PartyEdge(canvas, num, num2, target, target.Party);
				}
				continue;
			}
			if (!screen.HasValue)
			{
				continue;
			}
			ScreenPoint valueOrDefault = screen.GetValueOrDefault();
			if (valueOrDefault.InFront)
			{
				if (valueOrDefault.OnScreen)
				{
					if (target.Route != null)
					{
						RouteMarker(canvas, valueOrDefault.X, valueOrDefault.Y, target, target.Route);
					}
					else
					{
						Marker(canvas, valueOrDefault.X, valueOrDefault.Y, target);
					}
				}
				else if (!target.Faded)
				{
					EdgeIndicator(canvas, valueOrDefault.X, valueOrDefault.Y, num, num2, (target.Route != null) ? Faded(target.Route.Colour) : EdgeBrush);
				}
			}
		}
	}

	private void Pinned(Canvas canvas, double centreX, double top, NavTargetViewModel target)
	{
		Border border = new Border
		{
			Background = ShadowBrush,
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(8.0, 3.0),
			Child = new StackPanel
			{
				Spacing = 0.0,
				Children = 
				{
					(Control)new TextBlock
					{
						Text = "◆ " + target.Name,
						Foreground = (target.Route != null) ? BrushOf(target.Route.Colour) : LabelBrush,
						FontSize = 13.0,
						FontWeight = FontWeight.DemiBold,
						HorizontalAlignment = HorizontalAlignment.Center
					},
					(Control)new TextBlock
					{
						Text = target.Fix,
						Foreground = MarkerBrush,
						FontSize = 12.0,
						FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"),
						HorizontalAlignment = HorizontalAlignment.Center
					}
				}
			}
		};
		border.Measure(Size.Infinity);
		Add(canvas, border, centreX - border.DesiredSize.Width * _scale / 2.0, top);
	}

	private void Marker(Canvas canvas, double x, double y, NavTargetViewModel target)
	{
		Add(canvas, new Ellipse
		{
			Width = 18.0,
			Height = 18.0,
			Stroke = MarkerBrush,
			StrokeThickness = 1.5,
			Fill = Brushes.Transparent
		}, x - 9.0, y - 9.0);
		Add(canvas, new Ellipse
		{
			Width = 3.0,
			Height = 3.0,
			Fill = MarkerBrush
		}, x - 1.5, y - 1.5);
		Border control = new Border
		{
			Background = ShadowBrush,
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(5.0, 2.0),
			Child = new StackPanel
			{
				Spacing = 0.0,
				Children = 
				{
					(Control)new TextBlock
					{
						Text = target.Name,
						Foreground = LabelBrush,
						FontSize = 12.0,
						FontWeight = FontWeight.DemiBold
					},
					(Control)new TextBlock
					{
						Text = target.Fix,
						Foreground = MarkerBrush,
						FontSize = 11.0,
						FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace")
					}
				}
			}
		};
		Add(canvas, control, x + 9.0 + 4.0, y - 10.0);
	}

	/// <summary>A point from the racer's route layer: its icon in its colour, numbered label beside it.</summary>
	private void RouteMarker(Canvas canvas, double x, double y, NavTargetViewModel target, RouteTarget route)
	{
		IBrush brush = BrushOf(route.Colour);
		Control icon = RouteIconControl.Create(RouteIcons.Find(route.Icon), brush, IconEdgeBrush, 24.0);
		if (_shortLabels)
		{
			ShortRouteMarker(canvas, x, y, target, route, brush, icon);
			return;
		}
		if (target.Faded)
		{
			// Not one of the bright points: icon and name at the marker's brightness, so the bright ones stand out.
			icon.Opacity = target.Opacity;
			Add(canvas, icon, x - 12.0, y - 12.0);
			Add(canvas, new TextBlock
			{
				Text = target.Name,
				Foreground = LabelBrush,
				FontSize = 11.0,
				Opacity = LabelOpacity(target.Opacity)
			}, x + 12.0 + 4.0, y - 7.0);
			return;
		}
		if (target.IsNext)
		{
			Add(canvas, new Ellipse
			{
				Width = 36.0,
				Height = 36.0,
				Stroke = brush,
				StrokeThickness = 2.0,
				Fill = ShadowBrush
			}, x - 18.0, y - 18.0);
		}
		Add(canvas, icon, x - 12.0, y - 12.0);
		Border control = new Border
		{
			Background = ShadowBrush,
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(5.0, 2.0),
			BorderBrush = brush,
			BorderThickness = new Thickness(2.0, 0.0, 0.0, 0.0),
			Child = new StackPanel
			{
				Spacing = 0.0,
				Children =
				{
					(Control)new TextBlock
					{
						Text = target.Name,
						Foreground = LabelBrush,
						FontSize = 12.0,
						FontWeight = FontWeight.DemiBold
					},
					(Control)new TextBlock
					{
						Text = target.Fix,
						Foreground = brush,
						FontSize = 11.0,
						FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace")
					}
				}
			}
		};
		Add(canvas, control, x + (target.IsNext ? 18.0 : 12.0) + 4.0, y - 10.0);
	}

	/// <summary>Label text a little brighter than its faded icon, so it stays readable.</summary>
	private static double LabelOpacity(double opacity) => Math.Min(1.0, opacity + 0.1);

	/// <summary>Short label: the icon, with "name · distance" just above it.</summary>
	private void ShortRouteMarker(Canvas canvas, double x, double y, NavTargetViewModel target, RouteTarget route, IBrush brush, Control icon)
	{
		double half = 12.0;
		if (target.Faded)
		{
			icon.Opacity = target.Opacity;
		}
		else if (target.IsNext)
		{
			half = 18.0;
			Add(canvas, new Ellipse
			{
				Width = 36.0,
				Height = 36.0,
				Stroke = brush,
				StrokeThickness = 2.0,
				Fill = ShadowBrush
			}, x - 18.0, y - 18.0);
		}
		Add(canvas, icon, x - 12.0, y - 12.0);
		Border label = new Border
		{
			Background = ShadowBrush,
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(3.0, 0.0),
			Opacity = target.Faded ? LabelOpacity(target.Opacity) : 1.0,
			Child = new TextBlock
			{
				Text = target.Faded ? target.Name : RouteFormat.ShortLabel(target.Name, target.StraightKm),
				Foreground = target.Faded ? LabelBrush : brush,
				FontSize = 11.0,
				FontWeight = FontWeight.Bold,
				FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace")
			}
		};
		label.Measure(Size.Infinity);
		Add(canvas, label, x - label.DesiredSize.Width * _scale / 2.0, y - half - 2.0 - label.DesiredSize.Height * _scale);
	}

	/// <summary>
	/// Top-centre banner: the next point on the racer's route (icon, number and name, distance and
	/// heading), then its note in large type once they are within <see cref="RouteProgress.NoteKm"/>.
	/// </summary>
	private void RouteBanner(Canvas canvas, double centreX, double top, RouteNext next, IReadOnlyList<NavTargetViewModel> targets)
	{
		RouteTarget target = next.Target;
		IBrush brush = BrushOf(target.Colour);
		string fix = targets.FirstOrDefault((NavTargetViewModel t) => t.Point.Id == target.Point.Id)?.Fix ?? "";
		StackPanel head = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		head.Children.Add(new TextBlock
		{
			Text = "NEXT",
			Foreground = brush,
			FontSize = 11.0,
			FontWeight = FontWeight.Bold,
			VerticalAlignment = VerticalAlignment.Center
		});
		Control icon = RouteIconControl.Create(RouteIcons.Find(target.Icon), brush, IconEdgeBrush, 20.0);
		icon.VerticalAlignment = VerticalAlignment.Center;
		head.Children.Add(icon);
		head.Children.Add(new TextBlock
		{
			Text = target.Point.Name,
			Foreground = LabelBrush,
			FontSize = 14.0,
			FontWeight = FontWeight.DemiBold,
			VerticalAlignment = VerticalAlignment.Center
		});
		head.Children.Add(new TextBlock
		{
			Text = fix,
			Foreground = brush,
			FontSize = 12.0,
			FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"),
			VerticalAlignment = VerticalAlignment.Center
		});
		StackPanel body = new StackPanel
		{
			Spacing = 3.0
		};
		body.Children.Add(head);
		if (next.Approaching && target.Note.Length > 0)
		{
			body.Children.Add(new TextBlock
			{
				Text = target.Note,
				Foreground = Brushes.White,
				FontSize = 17.0,
				FontWeight = FontWeight.SemiBold,
				TextWrapping = TextWrapping.Wrap,
				MaxWidth = 560.0,
				TextAlignment = TextAlignment.Center,
				HorizontalAlignment = HorizontalAlignment.Center
			});
		}
		if (next.Then != null)
		{
			body.Children.Add(new TextBlock
			{
				Text = "then " + next.Then.Point.Name,
				Foreground = LabelBrush,
				Opacity = 0.7,
				FontSize = 11.0,
				HorizontalAlignment = HorizontalAlignment.Center
			});
		}
		Border banner = new Border
		{
			Background = ShadowBrush,
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(12.0, 5.0),
			BorderBrush = brush,
			BorderThickness = new Thickness(0.0, next.Approaching ? 3.0 : 1.0, 0.0, 0.0),
			Opacity = next.Approaching ? 1.0 : 0.85,
			Child = body
		};
		banner.Measure(Size.Infinity);
		Add(canvas, banner, centreX - banner.DesiredSize.Width * _scale / 2.0, top);
	}

	private static IBrush BrushOf(string colour)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(colour);
		return new SolidColorBrush(Color.FromRgb(r, g, b));
	}

	private static IBrush Faded(string colour)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(colour);
		return new SolidColorBrush(Color.FromArgb(200, r, g, b));
	}

	/// <summary>A party member in view: a dot in their colour, their name, role and distance under it.</summary>
	private void PartyMarker(Canvas canvas, double x, double y, NavTargetViewModel target, PartyLook look)
	{
		IBrush colour = BrushOf(look.Colour);
		Add(canvas, new Ellipse
		{
			Width = 22.0,
			Height = 22.0,
			Stroke = colour,
			StrokeThickness = 2.5,
			Fill = Brushes.Transparent
		}, x - 11.0, y - 11.0);
		Add(canvas, new Ellipse
		{
			Width = 10.0,
			Height = 10.0,
			Fill = colour,
			Stroke = IconEdgeBrush,
			StrokeThickness = 1.0
		}, x - 5.0, y - 5.0);
		Border label = PartyLabel(target, look, colour);
		label.Measure(Size.Infinity);
		Add(canvas, label, x - label.DesiredSize.Width * _scale / 2.0, y + 14.0);
	}

	private static Border PartyLabel(NavTargetViewModel target, PartyLook look, IBrush colour)
	{
		StackPanel lines = new StackPanel { Spacing = 0.0 };
		lines.Children.Add(new TextBlock
		{
			Text = look.Name + ((target.StraightKm is double km) ? ("  " + RouteFormat.ShortDistance(km)) : ""),
			Foreground = colour,
			FontSize = 12.0,
			FontWeight = FontWeight.Bold,
			HorizontalAlignment = HorizontalAlignment.Center
		});
		if (!string.IsNullOrEmpty(look.Role))
		{
			lines.Children.Add(new TextBlock
			{
				Text = look.Role,
				Foreground = LabelBrush,
				FontSize = 10.5,
				Opacity = 0.85,
				HorizontalAlignment = HorizontalAlignment.Center
			});
		}
		return new Border
		{
			Background = ShadowBrush,
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(6.0, 2.0),
			Child = lines
		};
	}

	/// <summary>
	/// A party member out of view: an arrow at the edge of the screen pointing their way (behind you: along the bottom
	/// edge, left or right), with their name and distance beside it.
	/// </summary>
	/// <summary>
	/// Flight-course gates on top of the markers: the next one bright orange, the rest faint white, gates already
	/// passed faint green; ceilings and floors dashed red. Lines stop where they go behind you.
	/// </summary>
	public void DrawGates(IReadOnlyList<Uplink.Navigation.Flight.GateOutline> gates)
	{
		if (gates.Count == 0) return;
		Canvas? canvas = this.FindControl<Canvas>("MarkerCanvas");
		if (canvas == null) return;
		foreach (var g in gates.OrderBy(g => g.Next ? 1 : 0))
		{
			bool limit = g.Kind is Uplink.Navigation.Flight.LimitKinds.Ceiling or Uplink.Navigation.Flight.LimitKinds.Floor;
			IBrush stroke = limit ? new SolidColorBrush(Color.FromArgb(170, 255, 90, 90))
				: g.Next ? new SolidColorBrush(Color.FromRgb(255, 138, 61))
				: g.Passed ? new SolidColorBrush(Color.FromArgb(90, 95, 224, 160))
				: new SolidColorBrush(Color.FromArgb(150, 255, 255, 255));
			double thick = g.Next ? 3.0 : limit ? 1.5 : 2.0;
			var run = new Avalonia.Collections.AvaloniaList<Point>();
			void Flush()
			{
				if (run.Count >= 2)
				{
					var line = new Avalonia.Controls.Shapes.Polyline { Points = run, Stroke = stroke, StrokeThickness = thick, IsHitTestVisible = false };
					if (limit) line.StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 6, 4 };
					canvas.Children.Add(line);
				}
				run = new Avalonia.Collections.AvaloniaList<Point>();
			}
			foreach (var p in g.Points)
			{
				if (p.DepthKm > 0 && double.IsFinite(p.X) && double.IsFinite(p.Y) && Math.Abs(p.X) < 20000 && Math.Abs(p.Y) < 20000) run.Add(new Point(p.X, p.Y));
				else Flush();
			}
			Flush();
			if (!limit && g.Centre is { OnScreen: true } c && (g.Next || g.DistanceKm < 3))
			{
				double top = g.Points.Where(p => p.DepthKm > 0 && double.IsFinite(p.Y)).Select(p => p.Y).DefaultIfEmpty(c.Y).Min();
				TextBlock label = new TextBlock
				{
					Text = g.Name + "  " + (g.DistanceKm < 1 ? $"{g.DistanceKm * 1000:0} m" : $"{g.DistanceKm:0.0} km"),
					Foreground = stroke, FontSize = g.Next ? 15 : 12, FontWeight = g.Next ? FontWeight.Bold : FontWeight.Normal, IsHitTestVisible = false
				};
				Canvas.SetLeft(label, c.X - 40);
				Canvas.SetTop(label, Math.Max(0, top - 22));
				canvas.Children.Add(label);
			}
		}
	}

	/// <summary>The focus box for party and team markers (Panels / HUD), in this overlay's units.</summary>
	private static Uplink.Navigation.ScreenBox FocusBox(double w, double h) =>
		Uplink.Navigation.ScreenArea.Focus(new Uplink.Navigation.ScreenBox(0, 0, w, h), OverlayExtras.Current.FocusWidthPct, OverlayExtras.Current.FocusHeightPct);

	/// <summary>
	/// Where out-of-view party and team markers ride: in the edge buffer (half-way into it), or round the focus box when
	/// "keep in focus" is on.
	/// </summary>
	private Uplink.Navigation.ScreenBox PartyRing(double w, double h)
	{
		var ex = OverlayExtras.Current;
		if (ex.PartyFocus) return FocusBox(w, h);
		double dip = VisualRoot?.RenderScaling is double rs && rs > 0 ? rs : 1.0;
		return new Uplink.Navigation.ScreenBox(0, 0, w, h).Inset(Math.Max(14.0, ex.Buffer / dip / 2.0));
	}

	private void PartyEdge(Canvas canvas, double w, double h, NavTargetViewModel target, PartyLook look)
	{
		var ring = PartyRing(w, h);
		double dx;
		double dy;
		if (target.Screen is { InFront: true } ahead)
		{
			dx = ahead.X - ring.CentreX;
			dy = ahead.Y - ring.CentreY;
		}
		else if (target.ViewAngleDeg is double angle)
		{
			double a = angle * Math.PI / 180.0;
			dx = Math.Sin(a);
			dy = -Math.Cos(a);
			if (Math.Abs(angle) > 90.0)
			{
				// Behind: keep it low on the screen, on the side they are.
				dy = Math.Max(dy, 0.35);
			}
		}
		else
		{
			return;
		}
		if (Math.Abs(dx) < 1E-06 && Math.Abs(dy) < 1E-06)
		{
			return;
		}
		var (x, y) = Uplink.Navigation.ScreenArea.EdgePoint(ring, dx, dy);
		double rotate = Math.Atan2(dy, dx) * 180.0 / Math.PI;
		IBrush colour = BrushOf(look.Colour);
		Add(canvas, new Path
		{
			Data = Geometry.Parse("M 0,0 L 22,11 L 0,22 L 5,11 Z"),
			Fill = colour,
			Stroke = IconEdgeBrush,
			StrokeThickness = 1.5,
			RenderTransform = new RotateTransform(rotate)
		}, x - 11.0, y - 11.0);
		Border label = PartyLabel(target, look, colour);
		label.Measure(Size.Infinity);
		double lw = label.DesiredSize.Width * _scale;
		double lh = label.DesiredSize.Height * _scale;
		// The label sits inside the screen from the arrow.
		double lx = Math.Clamp(x - dx / Math.Max(Math.Abs(dx), Math.Abs(dy)) * 30.0 - lw / 2.0, 4.0, w - lw - 4.0);
		double ly = Math.Clamp(y - dy / Math.Max(Math.Abs(dx), Math.Abs(dy)) * 30.0 - lh / 2.0, 4.0, h - lh - 4.0);
		Add(canvas, label, lx, ly);
	}

	private void EdgeIndicator(Canvas canvas, double x, double y, double w, double h, IBrush fill)
	{
		double num = w / 2.0;
		double num2 = h / 2.0;
		double num3 = x - num;
		double num4 = y - num2;
		if (!(Math.Abs(num3) < 1E-06) || !(Math.Abs(num4) < 1E-06))
		{
			double num5 = Math.Max(1.0, num - 26.0);
			double num6 = Math.Max(1.0, num2 - 26.0);
			double num7 = Math.Min((Math.Abs(num3) > 1E-06) ? (num5 / Math.Abs(num3)) : 1.7976931348623157E+308, (Math.Abs(num4) > 1E-06) ? (num6 / Math.Abs(num4)) : 1.7976931348623157E+308);
			double num8 = num + num3 * num7;
			double num9 = num2 + num4 * num7;
			double angle = Math.Atan2(num4, num3) * 180.0 / Math.PI;
			Path control = new Path
			{
				Data = Geometry.Parse($"M 0,0 L {11.0},{5.5} L 0,{11.0} Z"),
				Fill = fill,
				RenderTransform = new RotateTransform(angle)
			};
			Add(canvas, control, num8 - 5.5, num9 - 5.5);
		}
	}

	private void Add(Canvas canvas, Control control, double left, double top)
	{
		Canvas.SetLeft(control, left / _scale);
		Canvas.SetTop(control, top / _scale);
		canvas.Children.Add(control);
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
		INameScope nameScope = this.FindNameScope();
		MarkerCanvas = ((nameScope != null) ? nameScope.Find<Canvas>("MarkerCanvas") : null);
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, NavOverlayWindow P_1)
	{
		XamlIlContext.Context<NavOverlayWindow> context = new XamlIlContext.Context<NavOverlayWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FNavOverlayWindow_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/NavOverlayWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		P_1.Title = "Uplink navigation";
		P_1.WindowStartupLocation = WindowStartupLocation.Manual;
		P_1.Topmost = true;
		P_1.ShowActivated = false;
		P_1.ShowInTaskbar = false;
		P_1.CanResize = false;
		P_1.SystemDecorations = SystemDecorations.None;
		P_1.TransparencyLevelHint = new WindowTransparencyLevel[1] { WindowTransparencyLevel.Transparent };
		P_1.Background = new ImmutableSolidColorBrush(16777215u);
		P_1.IsHitTestVisible = false;
		Canvas canvas2;
		Canvas canvas = (canvas2 = new Canvas());
		((ISupportInitialize)canvas).BeginInit();
		P_1.Content = canvas;
		canvas2.Name = "MarkerCanvas";
		object element = canvas2;
		context.AvaloniaNameScope.Register("MarkerCanvas", element);
		canvas2.Background = new ImmutableSolidColorBrush(16777215u);
		canvas2.IsHitTestVisible = false;
		((ISupportInitialize)canvas2).EndInit();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(NavOverlayWindow P_0)
	{
		if (_0021XamlIlPopulateOverride != null)
		{
			_0021XamlIlPopulateOverride(P_0);
		}
		else
		{
			_0021XamlIlPopulate(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(null), P_0);
		}
	}
}
