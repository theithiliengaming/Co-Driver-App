using Avalonia.Media.Immutable;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;

namespace Uplink.Panel;

/// <summary>
/// The app's windows in the same look as the in-game route bar: 6 px rounded corners, panels with a 3 px
/// coloured edge along the top instead of a box outline, pale-blue labels, and the accent colour for small
/// section titles (like the bar's "NEXT"). Added after the app's own styles, so these win.
/// Colours are the dark-theme values; <see cref="UiTheme"/> turns them into the light look when chosen.
/// </summary>
public static class RouteBarLook
{
	public const double Radius = 6.0;

	/// <summary>The route bar's coloured top edge.</summary>
	public const double Edge = 3.0;

	/// <summary>Panels: a little lighter than the page, so they stand apart without an outline.</summary>
	public const uint PanelArgb = 0xFF0A1618;

	public const uint AccentArgb = 0xFF03B4C9;

	/// <summary>The route bar's label colour (#CFE9F5) at three quarters.</summary>
	public const uint LabelArgb = 0xBFCFE9F5;

	/// <summary>
	/// v2.0: the theme's accent is the Interstellar teal (#3dc9d6) - accent buttons, selections, sliders and focus all take it,
	/// with dark text on teal buttons (owner's mockups).
	/// </summary>
	public static void AddResources(IResourceDictionary resources)
	{
		Color teal = UiTheme.ColorOf(0xFF3DC9D6);
		resources["SystemAccentColor"] = teal;
		resources["SystemAccentColorDark1"] = UiTheme.ColorOf(0xFF23B2BF);
		resources["SystemAccentColorDark2"] = UiTheme.ColorOf(0xFF1B8F99);
		resources["SystemAccentColorDark3"] = UiTheme.ColorOf(0xFF136A72);
		resources["SystemAccentColorLight1"] = UiTheme.ColorOf(0xFF5CE1E6);
		resources["SystemAccentColorLight2"] = UiTheme.ColorOf(0xFF8AEAEE);
		resources["SystemAccentColorLight3"] = UiTheme.ColorOf(0xFFB8F3F5);
		var dark = new ImmutableSolidColorBrush(Color.FromUInt32(0xFF050C0D));
		resources["AccentButtonForeground"] = dark;
		resources["AccentButtonForegroundPointerOver"] = dark;
		resources["AccentButtonForegroundPressed"] = dark;
		resources["AccentButtonBackground"] = new ImmutableSolidColorBrush(teal);
		resources["AccentButtonBackgroundPointerOver"] = new ImmutableSolidColorBrush(UiTheme.ColorOf(0xFF5CE1E6));
		resources["AccentButtonBackgroundPressed"] = new ImmutableSolidColorBrush(UiTheme.ColorOf(0xFF23B2BF));
	}

	public static void AddTo(Styles styles)
	{
		var radius = new CornerRadius(Radius);
		// v2.0: cards wear their colored edge down the left side.
		var topEdge = new Thickness(Edge, 0, 0, 0);

		Add(styles, Sel.OfType(typeof(Border)).Class("card"),
			(Border.BackgroundProperty, UiTheme.Brush(PanelArgb)),
			(Border.BorderBrushProperty, UiTheme.Brush(AccentArgb)),
			(Border.BorderThicknessProperty, topEdge),
			(Border.CornerRadiusProperty, radius));
		Add(styles, Sel.OfType(typeof(Expander)).Class("card"),
			(TemplatedControl.BackgroundProperty, UiTheme.Brush(PanelArgb)),
			(TemplatedControl.BorderBrushProperty, UiTheme.Brush(AccentArgb)),
			(TemplatedControl.BorderThicknessProperty, topEdge),
			(TemplatedControl.CornerRadiusProperty, radius));

		foreach (var type in new[] { typeof(Button), typeof(ToggleButton), typeof(TextBox), typeof(ComboBox), typeof(NumericUpDown), typeof(AutoCompleteBox), typeof(CalendarDatePicker), typeof(TimePicker) })
		{
			Add(styles, Sel.OfType(type), (TemplatedControl.CornerRadiusProperty, radius));
			// v1.5 (owner's 24 / 52 standard): every button, dropdown and text box is the small height, 24 px, with 12 px text,
			// so a row of them lines up. Big main actions are Ui.Large (52 = two small stacked with a 4 px gap).
			Add(styles, Sel.OfType(type), (TemplatedControl.FontSizeProperty, Ui.TextControl));
			Add(styles, Sel.OfType(type), (Layoutable.MinHeightProperty, Ui.Small));
		}
		foreach (var type in new[] { typeof(Button), typeof(ToggleButton) })
		{
			Add(styles, Sel.OfType(type), (TemplatedControl.PaddingProperty, Ui.SmallPadding));
			Add(styles, Sel.OfType(type), (ContentControl.VerticalContentAlignmentProperty, VerticalAlignment.Center));
		}
		Add(styles, Sel.OfType(typeof(TextBox)), (TemplatedControl.PaddingProperty, new Thickness(8.0, 2.0)));
		Add(styles, Sel.OfType(typeof(TextBox)), (TemplatedControl.VerticalContentAlignmentProperty, VerticalAlignment.Center));
		Add(styles, Sel.OfType(typeof(ComboBox)), (TemplatedControl.PaddingProperty, new Thickness(8.0, 2.0, 4.0, 2.0)));
		Add(styles, Sel.OfType(typeof(ComboBox)), (TemplatedControl.VerticalContentAlignmentProperty, VerticalAlignment.Center));

		Add(styles, Sel.OfType(typeof(TextBlock)).Class("label"), (TextBlock.ForegroundProperty, UiTheme.Brush(LabelArgb)));

		// Every on/off checkbox is a pill switch: the switch first, on the left, then its words (v1.4), so the switch stays put
		// however wide the window is.
		Add(styles, Sel.OfType(typeof(CheckBox)),
			(StyledElement.ThemeProperty, SwitchTheme()),
			(Layoutable.HorizontalAlignmentProperty, HorizontalAlignment.Stretch));
		Add(styles, Sel.OfType(typeof(TextBlock)).Class("section"), (TextBlock.ForegroundProperty, UiTheme.Brush(AccentArgb)));
	}

	/// <summary>A panel in the route bar's look, with its top edge in <paramref name="edge"/> (default: the accent).</summary>
	public static Border Panel(IBrush? edge = null, double padding = 12.0) => new Border
	{
		Background = UiTheme.Brush(PanelArgb),
		BorderBrush = edge ?? UiTheme.Brush(AccentArgb),
		// v2.0: the colored edge runs down the left side (it ran along the top before).
		BorderThickness = new Thickness(Edge, 0, 0, 0),
		CornerRadius = new CornerRadius(Radius),
		Padding = new Thickness(padding)
	};

	// v2.0 switches: light teal with a white knob when on, warm grey with a pale knob when off.
	public const uint SwitchOnArgb = 0xFF5CE1E6;
	public const uint SwitchOffArgb = 0xFF666258;

	private static ControlTheme? _switch;

	/// <summary>The pill switch every CheckBox wears.</summary>
	public static ControlTheme SwitchTheme() => _switch ??= new ControlTheme(typeof(CheckBox))
	{
		Setters =
		{
			new Setter(TemplatedControl.BackgroundProperty, Brushes.Transparent),
			new Setter(TemplatedControl.PaddingProperty, new Thickness(0.0, 3.0)),
			new Setter(Avalonia.Input.InputElement.CursorProperty, new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)),
			new Setter(TemplatedControl.TemplateProperty, new FuncControlTemplate<CheckBox>((box, scope) =>
			{
				Border track = new Border { Width = 38.0, Height = 20.0, CornerRadius = new CornerRadius(10.0), VerticalAlignment = VerticalAlignment.Center };
				Ellipse knob = new Ellipse { Width = 14.0, Height = 14.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(3.0, 0.0) };
				track.Child = knob;
				ContentPresenter content = new ContentPresenter
				{
					Name = "PART_ContentPresenter",
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
					[!ContentPresenter.ContentProperty] = box[!ContentControl.ContentProperty],
					[!ContentPresenter.ContentTemplateProperty] = box[!ContentControl.ContentTemplateProperty]
				};
				content.RegisterInNameScope(scope);
				Grid grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Background = Brushes.Transparent };
				grid.Children.Add(track);
				Grid.SetColumn(content, 1);
				grid.Children.Add(content);
				void Paint()
				{
					bool on = box.IsChecked == true;
					track.Background = UiTheme.Brush(on ? SwitchOnArgb : SwitchOffArgb);
					knob.Fill = on ? Brushes.White : UiTheme.Brush(0xFFE6E4DE);
					knob.HorizontalAlignment = on ? HorizontalAlignment.Right : HorizontalAlignment.Left;
					grid.Opacity = box.IsEnabled ? 1.0 : 0.45;
					content.IsVisible = box.Content != null;
				}
				box.PropertyChanged += (object? _, AvaloniaPropertyChangedEventArgs e) =>
				{
					if (e.Property == ToggleButton.IsCheckedProperty || e.Property == Avalonia.Input.InputElement.IsEnabledProperty || e.Property == ContentControl.ContentProperty) Paint();
				};
				Paint();
				return new Border { Background = Brushes.Transparent, Padding = box.Padding, Child = grid };
			}))
		}
	};

	private static Selector Sel => null!;

	private static void Add(Styles styles, Selector selector, params (AvaloniaProperty Property, object Value)[] setters)
	{
		var style = new Style { Selector = selector };
		foreach (var (property, value) in setters)
		{
			style.Add(new Setter(property, value));
		}
		styles.Add(style);
	}
}
