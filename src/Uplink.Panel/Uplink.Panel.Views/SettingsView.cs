using System;
using System.Linq;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using CompiledAvaloniaXaml;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public class SettingsView : UserControl
{
	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public SettingsView()
	{
		InitializeComponent();
	}

	/// <summary>The cards the Panels / HUD page shows: what is drawn on the game.</summary>
	public static readonly string[] HudSections = { "Game HUD", "Game Overlay", "Routes", "Nav Map", "Race Panel" };

	/// <summary>The cards the Account page shows (beside the server login).</summary>
	public static readonly string[] AccountSections = { "Core & Privacy" };

	/// <summary>The Settings page's categories, each a set of cards.</summary>
	public static readonly (string Name, string[] Sections)[] SettingsGroups =
	{
		("General", new[] { "Appearance", "Updates" }),
		("Reading the Game", new[] { "OCR Game Info", "Debug Text Capture" }),
		("Race & Recording", new[] { "Race", "Map & Race", "Recording" }),
		("Hotkeys", new[] { "Hotkeys" }),
		("Data & Storage", new[] { "Storage", "Game Data Database" })
	};

	/// <summary>Shows only the cards whose titles are given (the rest are hidden, not removed).</summary>
	public void ShowSections(params string[] titles)
	{
		if ((Content as ContentControl)?.Content is not Avalonia.Controls.Panel cards) return;
		static string? TitleOf(Control card) => card is HeaderedContentControl { Header: TextBlock t } ? t.Text : null;
		foreach (Control card in cards.Children)
		{
			string? title = TitleOf(card);
			// Titles match whatever their case (v2.0 headings are Title Case).
			card.IsVisible = title != null && titles.Any(t => string.Equals(t, title, StringComparison.OrdinalIgnoreCase));
		}
		// In the order given.
		for (int i = titles.Length - 1; i >= 0; i--)
		{
			Control? card = cards.Children.FirstOrDefault(c => string.Equals(TitleOf(c), titles[i], StringComparison.OrdinalIgnoreCase));
			if (card == null) continue;
			cards.Children.Remove(card);
			cards.Children.Insert(0, card);
		}
	}

	/// <summary>Starts a new Uplink and closes this one, so a new look (UiTheme) takes effect.</summary>
	internal static void RestartUplink(TextBlock note)
	{
		try
		{
			string exe = Environment.ProcessPath;
			if (string.IsNullOrEmpty(exe))
			{
				note.Text = "Could not find Uplink's program file - close it and open it again.";
				return;
			}
			System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe)
			{
				UseShellExecute = false,
				WorkingDirectory = AppContext.BaseDirectory
			});
			if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
			{
				desktop.Shutdown();
			}
		}
		catch (Exception ex)
		{
			note.Text = "Could not restart (" + ex.Message + ") - close Uplink and open it again.";
		}
	}

	/// <summary>APPEARANCE: dark or light panel (UiTheme). Applies at the next start.</summary>
	private static Control AppearanceCard()
	{
		Expander card = new Expander
		{
			IsExpanded = true,
			Header = new TextBlock
			{
				Text = "Appearance",
				Classes = { "section" }
			}
		};
		card.Classes.Add("card");
		TextBlock note = new TextBlock
		{
			TextWrapping = TextWrapping.Wrap,
			Text = "Switch between the dark and light look. Uplink restarts to apply it (not during a race). The Game HUD and Game Overlay stay dark either way, so they read over the game."
		};
		note.Classes.Add("value-dim");
		StackPanel row = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 12.0,
			Children = { ThemeToggle.Make(compact: false, note) }
		};
		Button restart = new Button { Content = "Restart Uplink Now", IsVisible = false };
		restart.Click += (object? _, RoutedEventArgs _) => RestartUplink(note);
		row.Children.Add(restart);
		// Uplink is now Co-Driver: bring settings, routes and places over from an old Uplink folder.
		TextBlock carried = new TextBlock
		{
			Text = Program.CarryOverNote ?? "",
			IsVisible = Program.CarryOverNote != null,
			TextWrapping = TextWrapping.Wrap,
			Opacity = 0.8
		};
		Button bring = new Button { Content = "Bring over from Uplink…" };
		ToolTip.SetTip(bring, "Pick your old Uplink folder: its settings (with your server login), routes, saved places, recordings and maps are copied here. Nothing here is overwritten; the old folder is left as it is. Then restart Uplink.");
		bring.Click += async (object? _, RoutedEventArgs _) =>
		{
			TopLevel? top = TopLevel.GetTopLevel(bring);
			if (top == null)
			{
				return;
			}
			var picked = await top.StorageProvider.OpenFolderPickerAsync(new Avalonia.Platform.Storage.FolderPickerOpenOptions { Title = "Your old Uplink folder", AllowMultiple = false });
			string? folder = (picked.Count > 0) ? picked[0].TryGetLocalPath() : null;
			if (folder == null)
			{
				return;
			}
			carried.IsVisible = true;
			if (!UplinkCarryOver.LooksLikeUplink(folder))
			{
				carried.Text = "That folder has no Uplink settings (panel-settings.json) - pick the folder with Uplink.Panel.exe in it.";
				return;
			}
			try
			{
				var done = UplinkCarryOver.Copy(folder, Uplink.Contracts.UserData.Folder);
				carried.Text = (done.Count == 0) ? "Nothing new to bring over - this folder already has it all." : ("Brought over: " + string.Join(", ", done) + ". Restart Uplink to use them.");
				restart.IsVisible = done.Count > 0;
			}
			catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
			{
				carried.Text = "Could not copy: " + ex.Message;
			}
		};
		card.Content = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				(Control)row,
				(Control)note,
				(Control)new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { (Control)bring } },
				(Control)carried
			}
		};
		return card;
	}

	/// <summary>RACE PANEL: the panel on the game during a race (start number, STANDBY, 3·2·1·GO, time, logged checkpoints).</summary>
	private static Control RacePanelCard()
	{
		Expander card = new Expander { IsExpanded = true, Header = new TextBlock { Text = "Race Panel", Classes = { "section" } } };
		card.Classes.Add("card");
		RaceHudSettings now = RaceHudSettings.Current;
		CheckBox shown = new CheckBox { Content = "Show the race panel on the game", IsChecked = now.Shown };
		ComboBox anchor = new ComboBox { MinWidth = 160.0 };
		foreach (Uplink.Navigation.ScreenAnchor a in Enum.GetValues<Uplink.Navigation.ScreenAnchor>())
			anchor.Items.Add(new ComboBoxItem { Content = System.Text.RegularExpressions.Regex.Replace(a.ToString(), "([a-z])([A-Z])", "$1 $2"), Tag = a });
		anchor.SelectedIndex = (int)now.Anchor;
		NumericUpDown padX = new NumericUpDown { Minimum = -4000, Maximum = 4000, Value = now.PadX, Increment = 10, FormatString = "0", Width = 120.0 };
		NumericUpDown padY = new NumericUpDown { Minimum = -4000, Maximum = 4000, Value = now.PadY, Increment = 10, FormatString = "0", Width = 120.0 };
		NumericUpDown scale = new NumericUpDown { Minimum = 0.5m, Maximum = 3m, Value = (decimal)now.Scale, Increment = 0.1m, FormatString = "0.0", Width = 120.0 };
		void Save() => RaceHudSettings.Set(RaceHudSettings.Current with
		{
			Shown = shown.IsChecked == true,
			Anchor = (anchor.SelectedItem as ComboBoxItem)?.Tag is Uplink.Navigation.ScreenAnchor chosen ? chosen : Uplink.Navigation.ScreenAnchor.TopCentre,
			PadX = (int)(padX.Value ?? 0),
			PadY = (int)(padY.Value ?? 170),
			Scale = (double)(scale.Value ?? 1m)
		});
		shown.IsCheckedChanged += (object? _, RoutedEventArgs _) => Save();
		anchor.SelectionChanged += (object? _, SelectionChangedEventArgs _) => Save();
		padX.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs _) => Save();
		padY.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs _) => Save();
		scale.ValueChanged += (object? _, NumericUpDownValueChangedEventArgs _) => Save();
		RaceHudSettings.Changed += () =>
		{
			if (padX.IsFocused || padY.IsFocused || scale.IsFocused) return;
			padX.Value = RaceHudSettings.Current.PadX;
			padY.Value = RaceHudSettings.Current.PadY;
			scale.Value = (decimal)RaceHudSettings.Current.Scale;
		};
		TextBlock note = new TextBlock
		{
			TextWrapping = TextWrapping.Wrap,
			Text = "During an event: your start number, STANDBY when you are next, the 3·2·1 count and GO, your running time, and a green \"CP1/3 ✓ LOGGED\" each time the server times you through a checkpoint - so you know it is on the record. Drag it on the game or use the mouse wheel over it when the Game HUD is not click-through."
		};
		note.Classes.Add("value-dim");
		card.Content = new StackPanel
		{
			Spacing = 8.0,
			Children =
			{
				(Control)shown,
				(Control)new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { (Control)new TextBlock { Text = "place", VerticalAlignment = VerticalAlignment.Center, Classes = { "label" } }, (Control)anchor,
					(Control)new TextBlock { Text = "sideways", VerticalAlignment = VerticalAlignment.Center, Classes = { "label" } }, (Control)padX,
					(Control)new TextBlock { Text = "down", VerticalAlignment = VerticalAlignment.Center, Classes = { "label" } }, (Control)padY } },
				(Control)new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { (Control)new TextBlock { Text = "size", VerticalAlignment = VerticalAlignment.Center, Classes = { "label" } }, (Control)scale } },
				(Control)note,
				(Control)LapBoardOptions()
			}
		};
		return card;
	}

	/// <summary>
	/// v2.1.4: the lap board in practice - its size, who turns lap timing on (the route or you), your switch, the keys
	/// (keyboard, mouse or joystick/HOTAS/HOSAS buttons), how many latest laps, and sector times.
	/// </summary>
	private static Control StopwatchNote()
	{
		var t = new TextBlock
		{
			TextWrapping = TextWrapping.Wrap,
			Text = "Time laps by hand, anywhere: Start/Stop starts the clock, or stops it and keeps the time as a lap. Lap keeps the time and carries straight on with the next lap. Reset clears it. The lap board shows it with your best on top and your latest laps under it, whenever it's running or holding laps (not during an event)."
		};
		t.Classes.Add("value-dim");
		return t;
	}

	private static Control LapBoardOptions()
	{
		RaceHudSettings now = RaceHudSettings.Current;
		void Set(Func<RaceHudSettings, RaceHudSettings> f) => RaceHudSettings.Set(f(RaceHudSettings.Current));
		var size = PlaceControls.Choice(new[] { ("small", "Small: lap, best, last lap"), ("normal", "Normal"), ("large", "Large: bigger, sectors, ideal lap") }, now.LapSize, v => Set(x => x with { LapSize = v }), 240);
		var mine = new ToggleSwitch { Content = "Lap timing on", IsChecked = now.LapsOn, IsVisible = now.LapMode == "racer" };
		mine.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { LapsOn = mine.IsChecked == true });
		var mode = PlaceControls.Choice(new[] { ("route", "The route (its own Lap Timing switch)"), ("racer", "Me, the racer (my switch or key)") }, now.LapMode, v => { Set(x => x with { LapMode = v }); mine.IsVisible = v == "racer"; }, 280);
		var laps = PlaceControls.Slider("Latest laps", 0, 15, 1, now.RecentLaps, v => $"{v:0}",
			v => { }, v => Set(x => x with { RecentLaps = (int)v }), "How many of your latest laps the board lists under your best lap.", 180);
		var sectors = new ToggleSwitch { Content = "Sector times beside each lap", IsChecked = now.LapSectors };
		sectors.IsCheckedChanged += (object? _, RoutedEventArgs _) => Set(x => x with { LapSectors = sectors.IsChecked == true });
		var status = new TextBlock { FontSize = 11.5, Opacity = 0.75, TextWrapping = TextWrapping.Wrap };
		(bool Ok, string? Problem) Key(string k, Func<RaceHudSettings, string, RaceHudSettings> with)
		{
			Set(x => with(x, k));
			return (true, null);
		}
		Control Row(string label, Control c) => new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { new TextBlock { Text = label, Width = 150, VerticalAlignment = VerticalAlignment.Center, Classes = { "label" } }, c } };
		var note = new TextBlock
		{
			TextWrapping = TextWrapping.Wrap,
			Text = "Lap practice: on a route with a start/finish gate (right-click a point in My Routes ▸ Make It a Timing Gate), Race ▸ Practice times a lap every time you drive through the line. The panel then shows the lap under way (00'00\"000), your split at each checkpoint gate against your best, your best lap on top and your latest laps under it. The keys work from the game without taking your hands off the controls."
		};
		note.Classes.Add("value-dim");
		return new StackPanel
		{
			Spacing = 8.0, Margin = new Thickness(0, 6, 0, 0),
			Children =
			{
				new TextBlock { Text = "Lap Board", FontWeight = FontWeight.SemiBold },
				Row("Size", size),
				Row("Lap timing is set by", mode),
				mine,
				laps,
				sectors,
				RouteSettingsPanels.KeyRow("Lap timing on/off", () => RaceHudSettings.Current.LapToggleKey, k => Key(k, (x, v) => x with { LapToggleKey = v }), status),
				RouteSettingsPanels.KeyRow("Restart the lap", () => RaceHudSettings.Current.LapRestartKey, k => Key(k, (x, v) => x with { LapRestartKey = v }), status),
				RouteSettingsPanels.KeyRow("Board size", () => RaceHudSettings.Current.LapSizeKey, k => Key(k, (x, v) => x with { LapSizeKey = v }), status),
				new TextBlock { Text = "Stopwatch (no route or gates needed)", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 6, 0, 0) },
				RouteSettingsPanels.KeyRow("Start / stop", () => RaceHudSettings.Current.StopwatchKey, k => Key(k, (x, v) => x with { StopwatchKey = v }), status),
				RouteSettingsPanels.KeyRow("Lap", () => RaceHudSettings.Current.StopwatchLapKey, k => Key(k, (x, v) => x with { StopwatchLapKey = v }), status),
				RouteSettingsPanels.KeyRow("Reset", () => RaceHudSettings.Current.StopwatchResetKey, k => Key(k, (x, v) => x with { StopwatchResetKey = v }), status),
				StopwatchNote(),
				status,
				note
			}
		};
	}

	/// <summary>ROUTES: the route keys (keyboard, mouse or joystick buttons) and where the route bar sits on the game.</summary>
	private static Control RoutesCard()
	{
		Expander card = new Expander
		{
			IsExpanded = true,
			Header = new TextBlock
			{
				Text = "Routes",
				Classes = { "section" }
			}
		};
		card.Classes.Add("card");
		void Fill()
		{
			if (card.Content == null && TopLevel.GetTopLevel(card)?.DataContext is ShellViewModel shell)
			{
				card.Content = RouteSettingsPanels.Live(shell.Routes, () => (shell.Routes.BarAnchor, shell.Routes.BarOffsetX, shell.Routes.BarPadTop, shell.Routes.TurnScale, shell.Routes.BarShown), () => RouteSettingsPanels.KeysAndBar(shell.Routes));
			}
		}
		card.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => Fill();
		// The window's data may arrive after the card is shown: keep trying until it is filled.
		card.LayoutUpdated += (object? _, EventArgs _) => Fill();
		return card;
	}

	/// <summary>NAV MAP: the heading-up route map on the game.</summary>
	private static Control NavMapCard()
	{
		Expander card = new Expander
		{
			IsExpanded = true,
			Header = new TextBlock
			{
				Text = "Nav Map",
				Classes = { "section" }
			}
		};
		card.Classes.Add("card");
		void Fill()
		{
			if (card.Content == null && TopLevel.GetTopLevel(card)?.DataContext is ShellViewModel shell)
			{
				card.Content = RouteSettingsPanels.Live(shell.Routes, () => shell.Routes.NavMap with { }, () => RouteSettingsPanels.NavMap(shell.Routes, shell.RebuildNavMap));
			}
		}
		card.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => Fill();
		card.LayoutUpdated += (object? _, EventArgs _) => Fill();
		return card;
	}

	private void OpenCaptureArea(object? sender, RoutedEventArgs e)
	{
		if (DataContext is SettingsViewModel settingsViewModel && TopLevel.GetTopLevel(this) is Window window)
		{
			CaptureAreaWindow captureAreaWindow = new CaptureAreaWindow
			{
				DataContext = settingsViewModel.CreateCaptureAreaViewModel()
			};
			if (window.DataContext is ShellViewModel shell)
			{
				WindowMemory.Track(captureAreaWindow, shell, RememberedWindow.CaptureArea);
			}
			captureAreaWindow.Show(window);
		}
	}

	private async void BrowseRuns(object? sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		if (!(dataContext is SettingsViewModel vm))
		{
			return;
		}
		TopLevel topLevel = TopLevel.GetTopLevel(this);
		if (topLevel != null)
		{
			IReadOnlyList<IStorageFolder> readOnlyList = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
			{
				Title = "Runs folder",
				AllowMultiple = false
			});
			if (readOnlyList.Count > 0)
			{
				vm.RunsRoot = readOnlyList[0].Path.LocalPath;
			}
		}
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, SettingsView P_1)
	{
		XamlIlContext.Context<SettingsView> context = new XamlIlContext.Context<SettingsView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FSettingsView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/SettingsView.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		PageScroller pageScroller2;
		PageScroller pageScroller = (pageScroller2 = new PageScroller());
		((ISupportInitialize)pageScroller).BeginInit();
		P_1.Content = pageScroller;
		PageScroller pageScroller4;
		PageScroller pageScroller3 = (pageScroller4 = pageScroller2);
		context.PushParent(pageScroller4);
		StackPanel stackPanel2;
		StackPanel stackPanel = (stackPanel2 = new StackPanel());
		((ISupportInitialize)stackPanel).BeginInit();
		pageScroller4.Content = stackPanel;
		StackPanel stackPanel4;
		StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
		context.PushParent(stackPanel4);
		StackPanel stackPanel5 = stackPanel4;
		stackPanel5.Margin = new Thickness(16.0, 16.0, 16.0, 16.0);
		stackPanel5.Spacing = 12.0;
		Controls children = stackPanel5.Children;
		children.Add(AppearanceCard());
		children.Add(RoutesCard());
		children.Add(NavMapCard());
		children.Add(RacePanelCard());
		children.Add(UpdatePanel.Card());
		Expander expander2;
		Expander expander = (expander2 = new Expander());
		((ISupportInitialize)expander).BeginInit();
		children.Add(expander);
		Expander expander4;
		Expander expander3 = (expander4 = expander2);
		context.PushParent(expander4);
		Expander expander5 = expander4;
		expander5.Classes.Add("card");
		expander5.IsExpanded = true;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		expander5.Header = textBlock;
		textBlock2.Classes.Add("section");
		textBlock2.Text = "OCR Game Info";
		((ISupportInitialize)textBlock2).EndInit();
		StackPanel stackPanel7;
		StackPanel stackPanel6 = (stackPanel7 = new StackPanel());
		((ISupportInitialize)stackPanel6).BeginInit();
		expander5.Content = stackPanel6;
		StackPanel stackPanel8 = (stackPanel4 = stackPanel7);
		context.PushParent(stackPanel4);
		StackPanel stackPanel9 = stackPanel4;
		stackPanel9.Spacing = 8.0;
		Controls children2 = stackPanel9.Children;
		Grid grid2;
		Grid grid = (grid2 = new Grid());
		((ISupportInitialize)grid).BeginInit();
		children2.Add(grid);
		Grid grid4;
		Grid grid3 = (grid4 = grid2);
		context.PushParent(grid4);
		Grid grid5 = grid4;
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 3;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid5.ColumnDefinitions = columnDefinitions;
		Controls children3 = grid5.Children;
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = new TextBlock());
		((ISupportInitialize)textBlock3).BeginInit();
		children3.Add(textBlock3);
		Grid.SetColumn(textBlock4, 0);
		textBlock4.Classes.Add("label");
		textBlock4.Text = "OCR sample rate";
		textBlock4.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock4).EndInit();
		Controls children4 = grid5.Children;
		ComboBox comboBox2;
		ComboBox comboBox = (comboBox2 = new ComboBox());
		((ISupportInitialize)comboBox).BeginInit();
		children4.Add(comboBox);
		ComboBox comboBox4;
		ComboBox comboBox3 = (comboBox4 = comboBox2);
		context.PushParent(comboBox4);
		ComboBox comboBox5 = comboBox4;
		Grid.SetColumn(comboBox5, 2);
		comboBox5.Width = 110.0;
		StyledProperty<IEnumerable?> itemsSourceProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableRates_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox5, itemsSourceProperty, binding);
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ETrackingHz_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension3 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox5, compiledBindingExtension3);
		context.PopParent();
		((ISupportInitialize)comboBox3).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		Controls children5 = stackPanel9.Children;
		TextBlock textBlock6;
		TextBlock textBlock5 = (textBlock6 = new TextBlock());
		((ISupportInitialize)textBlock5).BeginInit();
		children5.Add(textBlock5);
		textBlock6.Classes.Add("label");
		textBlock6.TextWrapping = TextWrapping.Wrap;
		textBlock6.Text = "How often the engine reads the HUD - and therefore the rate of everything that comes out of it: a run's rows, the positions sent to a Core, and the frames a capture keeps. 20 Hz is the floor that still catches a maneuver between samples; above 30 there is nothing to gain, because the HUD itself does not update faster.";
		((ISupportInitialize)textBlock6).EndInit();
		Controls children6 = stackPanel9.Children;
		Border border2;
		Border border = (border2 = new Border());
		((ISupportInitialize)border).BeginInit();
		children6.Add(border);
		border2.Classes.Add("subhead");
		TextBlock textBlock8;
		TextBlock textBlock7 = (textBlock8 = new TextBlock());
		((ISupportInitialize)textBlock7).BeginInit();
		border2.Child = textBlock7;
		textBlock8.Classes.Add("subhead");
		textBlock8.Text = "Debug Text Capture";
		((ISupportInitialize)textBlock8).EndInit();
		((ISupportInitialize)border2).EndInit();
		Controls children7 = stackPanel9.Children;
		StackPanel stackPanel11;
		StackPanel stackPanel10 = (stackPanel11 = new StackPanel());
		((ISupportInitialize)stackPanel10).BeginInit();
		children7.Add(stackPanel10);
		StackPanel stackPanel12 = (stackPanel4 = stackPanel11);
		context.PushParent(stackPanel4);
		StackPanel stackPanel13 = stackPanel4;
		stackPanel13.Spacing = 8.0;
		Controls children8 = stackPanel13.Children;
		TextBlock textBlock10;
		TextBlock textBlock9 = (textBlock10 = new TextBlock());
		((ISupportInitialize)textBlock9).BeginInit();
		children8.Add(textBlock9);
		textBlock10.Classes.Add("label");
		textBlock10.TextWrapping = TextWrapping.Wrap;
		textBlock10.Text = "Where the HUD box is inside the game window. The first time the engine starts it finds the HUD - its position, and its size on a screen taller than 1440 px - and keeps that box. After changing the resolution or the window size, find it again here: Find the HUD in the capture-area window.";
		((ISupportInitialize)textBlock10).EndInit();
		Controls children9 = stackPanel13.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children9.Add(button);
		button2.Classes.Add("ghost");
		button2.HorizontalAlignment = HorizontalAlignment.Right;
		button2.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.OpenCaptureArea), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		button2.Content = "Set the capture area…";
		((ISupportInitialize)button2).EndInit();
		Controls children10 = stackPanel13.Children;
		Grid grid7;
		Grid grid6 = (grid7 = new Grid());
		((ISupportInitialize)grid6).BeginInit();
		children10.Add(grid6);
		Grid grid8 = (grid4 = grid7);
		context.PushParent(grid4);
		Grid grid9 = grid4;
		ColumnDefinitions columnDefinitions2 = new ColumnDefinitions();
		columnDefinitions2.Capacity = 3;
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid9.ColumnDefinitions = columnDefinitions2;
		grid9.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		Controls children11 = grid9.Children;
		TextBlock textBlock12;
		TextBlock textBlock11 = (textBlock12 = new TextBlock());
		((ISupportInitialize)textBlock11).BeginInit();
		children11.Add(textBlock11);
		Grid.SetColumn(textBlock12, 0);
		textBlock12.Classes.Add("label");
		textBlock12.Text = "capture method";
		textBlock12.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock12).EndInit();
		Controls children12 = grid9.Children;
		ComboBox comboBox7;
		ComboBox comboBox6 = (comboBox7 = new ComboBox());
		((ISupportInitialize)comboBox6).BeginInit();
		children12.Add(comboBox6);
		ComboBox comboBox8 = (comboBox4 = comboBox7);
		context.PushParent(comboBox4);
		ComboBox comboBox9 = comboBox4;
		Grid.SetColumn(comboBox9, 2);
		comboBox9.Width = 110.0;
		StyledProperty<IEnumerable?> itemsSourceProperty2 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableCaptureMethods_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox9, itemsSourceProperty2, binding2);
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ECaptureMethod_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension6 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox9, compiledBindingExtension6);
		context.PopParent();
		((ISupportInitialize)comboBox8).EndInit();
		context.PopParent();
		((ISupportInitialize)grid8).EndInit();
		Controls children13 = stackPanel13.Children;
		TextBlock textBlock14;
		TextBlock textBlock13 = (textBlock14 = new TextBlock());
		((ISupportInitialize)textBlock13).BeginInit();
		children13.Add(textBlock13);
		TextBlock textBlock16;
		TextBlock textBlock15 = (textBlock16 = textBlock14);
		context.PushParent(textBlock16);
		TextBlock textBlock17 = textBlock16;
		textBlock17.Classes.Add("label");
		textBlock17.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ECaptureMethodDescription_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock17, textProperty, binding3);
		context.PopParent();
		((ISupportInitialize)textBlock15).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel12).EndInit();
		Controls children14 = stackPanel9.Children;
		Border border4;
		Border border3 = (border4 = new Border());
		((ISupportInitialize)border3).BeginInit();
		children14.Add(border3);
		border4.Classes.Add("subhead");
		TextBlock textBlock19;
		TextBlock textBlock18 = (textBlock19 = new TextBlock());
		((ISupportInitialize)textBlock18).BeginInit();
		border4.Child = textBlock18;
		textBlock19.Classes.Add("subhead");
		textBlock19.Text = "Recording";
		((ISupportInitialize)textBlock19).EndInit();
		((ISupportInitialize)border4).EndInit();
		Controls children15 = stackPanel9.Children;
		StackPanel stackPanel15;
		StackPanel stackPanel14 = (stackPanel15 = new StackPanel());
		((ISupportInitialize)stackPanel14).BeginInit();
		children15.Add(stackPanel14);
		StackPanel stackPanel16 = (stackPanel4 = stackPanel15);
		context.PushParent(stackPanel4);
		StackPanel stackPanel17 = stackPanel4;
		stackPanel17.Spacing = 8.0;
		Controls children16 = stackPanel17.Children;
		CheckBox checkBox2;
		CheckBox checkBox = (checkBox2 = new CheckBox());
		((ISupportInitialize)checkBox).BeginInit();
		children16.Add(checkBox);
		CheckBox checkBox4;
		CheckBox checkBox3 = (checkBox4 = checkBox2);
		context.PushParent(checkBox4);
		CheckBox checkBox5 = checkBox4;
		StyledProperty<bool?> isCheckedProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EKeepMissDecodes_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox5, isCheckedProperty, binding4);
		checkBox5.Content = "Keep frames the decoder could not read";
		context.PopParent();
		((ISupportInitialize)checkBox3).EndInit();
		Controls children17 = stackPanel17.Children;
		TextBlock textBlock21;
		TextBlock textBlock20 = (textBlock21 = new TextBlock());
		((ISupportInitialize)textBlock20).BeginInit();
		children17.Add(textBlock20);
		textBlock21.Classes.Add("label");
		textBlock21.TextWrapping = TextWrapping.Wrap;
		textBlock21.Text = "Off by default. Pointing the camera at the sun washes the HUD out completely - nothing can read coordinates off it, a person included - and those frames are left out, leaving a gap whose timestamps say exactly how long it lasted. Turn this on to find out why a HUD is unreadable: the rows are then written with empty columns and their flags set. Either way the counts are shown on the control page while recording.";
		((ISupportInitialize)textBlock21).EndInit();
		Controls children18 = stackPanel17.Children;
		StackPanel stackPanel19;
		StackPanel stackPanel18 = (stackPanel19 = new StackPanel());
		((ISupportInitialize)stackPanel18).BeginInit();
		children18.Add(stackPanel18);
		StackPanel stackPanel20 = (stackPanel4 = stackPanel19);
		context.PushParent(stackPanel4);
		StackPanel stackPanel21 = stackPanel4;
		stackPanel21.Spacing = 4.0;
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension9 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECaptureToolsVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(stackPanel21, isVisibleProperty, binding5);
		Controls children19 = stackPanel21.Children;
		CheckBox checkBox7;
		CheckBox checkBox6 = (checkBox7 = new CheckBox());
		((ISupportInitialize)checkBox6).BeginInit();
		children19.Add(checkBox6);
		CheckBox checkBox8 = (checkBox4 = checkBox7);
		context.PushParent(checkBox4);
		CheckBox checkBox9 = checkBox4;
		StyledProperty<bool?> isCheckedProperty2 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension10 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECaptureOn_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding6 = compiledBindingExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox9, isCheckedProperty2, binding6);
		checkBox9.Content = "Capture Boxes - store images with captured HUD frames";
		context.PopParent();
		((ISupportInitialize)checkBox8).EndInit();
		Controls children20 = stackPanel21.Children;
		TextBlock textBlock23;
		TextBlock textBlock22 = (textBlock23 = new TextBlock());
		((ISupportInitialize)textBlock22).BeginInit();
		children20.Add(textBlock22);
		textBlock23.Classes.Add("label");
		textBlock23.TextWrapping = TextWrapping.Wrap;
		textBlock23.Text = "The frames the OCR reads, in any mode and with or without a run, for as long as the engine runs - about 90 MB a minute at 10 frames a second, into boxes beside the runs unless CAPTURE TOOLS on RUNS names another folder. Off every time the panel starts. The Game HUD shows a yellow CAPTURE while frames are being saved.";
		((ISupportInitialize)textBlock23).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel20).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel16).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel8).EndInit();
		context.PopParent();
		((ISupportInitialize)expander3).EndInit();
		Controls children21 = stackPanel5.Children;
		Expander expander7;
		Expander expander6 = (expander7 = new Expander());
		((ISupportInitialize)expander6).BeginInit();
		children21.Add(expander6);
		Expander expander8 = (expander4 = expander7);
		context.PushParent(expander4);
		Expander expander9 = expander4;
		expander9.Classes.Add("card");
		expander9.IsExpanded = true;
		TextBlock textBlock25;
		TextBlock textBlock24 = (textBlock25 = new TextBlock());
		((ISupportInitialize)textBlock24).BeginInit();
		expander9.Header = textBlock24;
		textBlock25.Classes.Add("section");
		textBlock25.Text = "Map & Race";
		((ISupportInitialize)textBlock25).EndInit();
		StackPanel stackPanel23;
		StackPanel stackPanel22 = (stackPanel23 = new StackPanel());
		((ISupportInitialize)stackPanel22).BeginInit();
		expander9.Content = stackPanel22;
		StackPanel stackPanel24 = (stackPanel4 = stackPanel23);
		context.PushParent(stackPanel4);
		StackPanel stackPanel25 = stackPanel4;
		stackPanel25.Spacing = 8.0;
		Controls children22 = stackPanel25.Children;
		Grid grid11;
		Grid grid10 = (grid11 = new Grid());
		((ISupportInitialize)grid10).BeginInit();
		children22.Add(grid10);
		Grid grid12 = (grid4 = grid11);
		context.PushParent(grid4);
		Grid grid13 = grid4;
		ColumnDefinitions columnDefinitions3 = new ColumnDefinitions();
		columnDefinitions3.Capacity = 2;
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid13.ColumnDefinitions = columnDefinitions3;
		Controls children23 = grid13.Children;
		TextBlock textBlock27;
		TextBlock textBlock26 = (textBlock27 = new TextBlock());
		((ISupportInitialize)textBlock26).BeginInit();
		children23.Add(textBlock26);
		Grid.SetColumn(textBlock27, 0);
		textBlock27.Classes.Add("label");
		textBlock27.Text = "map";
		textBlock27.VerticalAlignment = VerticalAlignment.Center;
		textBlock27.Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
		((ISupportInitialize)textBlock27).EndInit();
		Controls children24 = grid13.Children;
		ComboBox comboBox11;
		ComboBox comboBox10 = (comboBox11 = new ComboBox());
		((ISupportInitialize)comboBox10).BeginInit();
		children24.Add(comboBox10);
		ComboBox comboBox12 = (comboBox4 = comboBox11);
		context.PushParent(comboBox4);
		ComboBox comboBox13 = comboBox4;
		Grid.SetColumn(comboBox13, 1);
		comboBox13.Width = 240.0;
		StyledProperty<IEnumerable?> itemsSourceProperty3 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavigationMaps_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding7 = compiledBindingExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox13, itemsSourceProperty3, binding7);
		CompiledBindingExtension compiledBindingExtension12 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ESelectedNavigationMap_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension13 = compiledBindingExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox13, compiledBindingExtension13);
		comboBox13.PlaceholderText = "choose a map";
		context.PopParent();
		((ISupportInitialize)comboBox12).EndInit();
		context.PopParent();
		((ISupportInitialize)grid12).EndInit();
		Controls children25 = stackPanel25.Children;
		TextBlock textBlock29;
		TextBlock textBlock28 = (textBlock29 = new TextBlock());
		((ISupportInitialize)textBlock28).BeginInit();
		children25.Add(textBlock28);
		textBlock29.Classes.Add("label");
		textBlock29.TextWrapping = TextWrapping.Wrap;
		textBlock29.Text = "The maps shipped beside the panel. A Core's race brings its own map, which wins.";
		((ISupportInitialize)textBlock29).EndInit();
		Controls children26 = stackPanel25.Children;
		Border border6;
		Border border5 = (border6 = new Border());
		((ISupportInitialize)border5).BeginInit();
		children26.Add(border5);
		Border border8;
		Border border7 = (border8 = border6);
		context.PushParent(border8);
		border8.Classes.Add("subhead");
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension14 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EIsRaceMode_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding8 = compiledBindingExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border8, isVisibleProperty2, binding8);
		TextBlock textBlock31;
		TextBlock textBlock30 = (textBlock31 = new TextBlock());
		((ISupportInitialize)textBlock30).BeginInit();
		border8.Child = textBlock30;
		textBlock31.Classes.Add("subhead");
		textBlock31.Text = "Race";
		((ISupportInitialize)textBlock31).EndInit();
		context.PopParent();
		((ISupportInitialize)border7).EndInit();
		Controls children27 = stackPanel25.Children;
		StackPanel stackPanel27;
		StackPanel stackPanel26 = (stackPanel27 = new StackPanel());
		((ISupportInitialize)stackPanel26).BeginInit();
		children27.Add(stackPanel26);
		StackPanel stackPanel28 = (stackPanel4 = stackPanel27);
		context.PushParent(stackPanel4);
		StackPanel stackPanel29 = stackPanel4;
		stackPanel29.Spacing = 8.0;
		StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension15 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EIsRaceMode_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding9 = compiledBindingExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(stackPanel29, isVisibleProperty3, binding9);
		Controls children28 = stackPanel29.Children;
		Grid grid15;
		Grid grid14 = (grid15 = new Grid());
		((ISupportInitialize)grid14).BeginInit();
		children28.Add(grid14);
		Grid grid16 = (grid4 = grid15);
		context.PushParent(grid4);
		Grid grid17 = grid4;
		ColumnDefinitions columnDefinitions4 = new ColumnDefinitions();
		columnDefinitions4.Capacity = 2;
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid17.ColumnDefinitions = columnDefinitions4;
		Controls children29 = grid17.Children;
		TextBlock textBlock33;
		TextBlock textBlock32 = (textBlock33 = new TextBlock());
		((ISupportInitialize)textBlock32).BeginInit();
		children29.Add(textBlock32);
		Grid.SetColumn(textBlock33, 0);
		textBlock33.Classes.Add("label");
		textBlock33.Text = "countdown (seconds)";
		textBlock33.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock33).EndInit();
		Controls children30 = grid17.Children;
		ComboBox comboBox15;
		ComboBox comboBox14 = (comboBox15 = new ComboBox());
		((ISupportInitialize)comboBox14).BeginInit();
		children30.Add(comboBox14);
		ComboBox comboBox16 = (comboBox4 = comboBox15);
		context.PushParent(comboBox4);
		ComboBox comboBox17 = comboBox4;
		Grid.SetColumn(comboBox17, 1);
		comboBox17.Width = 110.0;
		StyledProperty<IEnumerable?> itemsSourceProperty4 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension16 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableCountdowns_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding10 = compiledBindingExtension16.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox17, itemsSourceProperty4, binding10);
		CompiledBindingExtension compiledBindingExtension17 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ERaceCountdownSeconds_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension18 = compiledBindingExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox17, compiledBindingExtension18);
		context.PopParent();
		((ISupportInitialize)comboBox16).EndInit();
		context.PopParent();
		((ISupportInitialize)grid16).EndInit();
		Controls children31 = stackPanel29.Children;
		CheckBox checkBox11;
		CheckBox checkBox10 = (checkBox11 = new CheckBox());
		((ISupportInitialize)checkBox10).BeginInit();
		children31.Add(checkBox10);
		CheckBox checkBox12 = (checkBox4 = checkBox11);
		context.PushParent(checkBox4);
		CheckBox checkBox13 = checkBox4;
		StyledProperty<bool?> isCheckedProperty3 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension19 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ERaceTones_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding11 = compiledBindingExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox13, isCheckedProperty3, binding11);
		checkBox13.Content = "Sound the start - low tones at 3, 2, 1 and a high one at the start";
		context.PopParent();
		((ISupportInitialize)checkBox12).EndInit();
		Controls children32 = stackPanel29.Children;
		Grid grid19;
		Grid grid18 = (grid19 = new Grid());
		((ISupportInitialize)grid18).BeginInit();
		children32.Add(grid18);
		Grid grid20 = (grid4 = grid19);
		context.PushParent(grid4);
		Grid grid21 = grid4;
		ColumnDefinitions columnDefinitions5 = new ColumnDefinitions();
		columnDefinitions5.Capacity = 2;
		columnDefinitions5.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions5.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid21.ColumnDefinitions = columnDefinitions5;
		Controls children33 = grid21.Children;
		TextBlock textBlock35;
		TextBlock textBlock34 = (textBlock35 = new TextBlock());
		((ISupportInitialize)textBlock34).BeginInit();
		children33.Add(textBlock34);
		Grid.SetColumn(textBlock35, 0);
		textBlock35.Classes.Add("label");
		textBlock35.Text = "finish";
		textBlock35.VerticalAlignment = VerticalAlignment.Center;
		textBlock35.Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
		((ISupportInitialize)textBlock35).EndInit();
		Controls children34 = grid21.Children;
		ComboBox comboBox19;
		ComboBox comboBox18 = (comboBox19 = new ComboBox());
		((ISupportInitialize)comboBox18).BeginInit();
		children34.Add(comboBox18);
		ComboBox comboBox20 = (comboBox4 = comboBox19);
		context.PushParent(comboBox4);
		ComboBox comboBox21 = comboBox4;
		Grid.SetColumn(comboBox21, 1);
		comboBox21.Width = 240.0;
		StyledProperty<IEnumerable?> itemsSourceProperty5 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension20 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ERaceFinishes_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding12 = compiledBindingExtension20.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox21, itemsSourceProperty5, binding12);
		CompiledBindingExtension compiledBindingExtension21 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ESelectedRaceFinish_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension22 = compiledBindingExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox21, compiledBindingExtension22);
		context.PopParent();
		((ISupportInitialize)comboBox20).EndInit();
		context.PopParent();
		((ISupportInitialize)grid20).EndInit();
		Controls children35 = stackPanel29.Children;
		TextBlock textBlock37;
		TextBlock textBlock36 = (textBlock37 = new TextBlock());
		((ISupportInitialize)textBlock36).BeginInit();
		children35.Add(textBlock36);
		textBlock37.Classes.Add("label");
		textBlock37.TextWrapping = TextWrapping.Wrap;
		textBlock37.Text = "The race key starts the recording and the countdown. Flying through the finish gate stops the clock, and the recording ends a few seconds later. The gates are the map's - with none chosen, the race ends when you stop it.";
		((ISupportInitialize)textBlock37).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel28).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel24).EndInit();
		context.PopParent();
		((ISupportInitialize)expander8).EndInit();
		Controls children36 = stackPanel5.Children;
		Expander expander11;
		Expander expander10 = (expander11 = new Expander());
		((ISupportInitialize)expander10).BeginInit();
		children36.Add(expander10);
		Expander expander12 = (expander4 = expander11);
		context.PushParent(expander4);
		Expander expander13 = expander4;
		expander13.Classes.Add("card");
		expander13.IsExpanded = true;
		TextBlock textBlock39;
		TextBlock textBlock38 = (textBlock39 = new TextBlock());
		((ISupportInitialize)textBlock38).BeginInit();
		expander13.Header = textBlock38;
		textBlock39.Classes.Add("section");
		textBlock39.Text = "Game HUD";
		((ISupportInitialize)textBlock39).EndInit();
		StackPanel stackPanel31;
		StackPanel stackPanel30 = (stackPanel31 = new StackPanel());
		((ISupportInitialize)stackPanel30).BeginInit();
		expander13.Content = stackPanel30;
		StackPanel stackPanel32 = (stackPanel4 = stackPanel31);
		context.PushParent(stackPanel4);
		StackPanel stackPanel33 = stackPanel4;
		stackPanel33.Spacing = 8.0;
		Controls children37 = stackPanel33.Children;
		CheckBox checkBox15;
		CheckBox checkBox14 = (checkBox15 = new CheckBox());
		((ISupportInitialize)checkBox14).BeginInit();
		children37.Add(checkBox14);
		CheckBox checkBox16 = (checkBox4 = checkBox15);
		context.PushParent(checkBox4);
		CheckBox checkBox17 = checkBox4;
		StyledProperty<bool?> isCheckedProperty4 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension23 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding13 = compiledBindingExtension23.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox17, isCheckedProperty4, binding13);
		checkBox17.Content = "Show the Game HUD";
		context.PopParent();
		((ISupportInitialize)checkBox16).EndInit();
		Controls children38 = stackPanel33.Children;
		Grid grid23;
		Grid grid22 = (grid23 = new Grid());
		((ISupportInitialize)grid22).BeginInit();
		children38.Add(grid22);
		Grid grid24 = (grid4 = grid23);
		context.PushParent(grid4);
		Grid grid25 = grid4;
		ColumnDefinitions columnDefinitions6 = new ColumnDefinitions();
		columnDefinitions6.Capacity = 3;
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid25.ColumnDefinitions = columnDefinitions6;
		Controls children39 = grid25.Children;
		TextBlock textBlock41;
		TextBlock textBlock40 = (textBlock41 = new TextBlock());
		((ISupportInitialize)textBlock40).BeginInit();
		children39.Add(textBlock40);
		Grid.SetColumn(textBlock41, 0);
		textBlock41.Classes.Add("label");
		textBlock41.Text = "size";
		textBlock41.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock41).EndInit();
		Controls children40 = grid25.Children;
		Slider slider2;
		Slider slider = (slider2 = new Slider());
		((ISupportInitialize)slider).BeginInit();
		children40.Add(slider);
		Slider slider4;
		Slider slider3 = (slider4 = slider2);
		context.PushParent(slider4);
		Slider slider5 = slider4;
		Grid.SetColumn(slider5, 1);
		slider5.Margin = new Thickness(12.0, 0.0, 12.0, 0.0);
		slider5.Minimum = 0.8;
		slider5.Maximum = 1.6;
		slider5.SmallChange = 0.05;
		slider5.LargeChange = 0.1;
		StyledProperty<double> valueProperty = RangeBase.ValueProperty;
		CompiledBindingExtension compiledBindingExtension24 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudScale_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = RangeBase.ValueProperty;
		CompiledBindingExtension binding14 = compiledBindingExtension24.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(slider5, valueProperty, binding14);
		context.PopParent();
		((ISupportInitialize)slider3).EndInit();
		Controls children41 = grid25.Children;
		TextBlock textBlock43;
		TextBlock textBlock42 = (textBlock43 = new TextBlock());
		((ISupportInitialize)textBlock42).BeginInit();
		children41.Add(textBlock42);
		TextBlock textBlock44 = (textBlock16 = textBlock43);
		context.PushParent(textBlock16);
		TextBlock textBlock45 = textBlock16;
		Grid.SetColumn(textBlock45, 2);
		textBlock45.Classes.Add("value");
		textBlock45.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension25 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudScale_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "{0:P0}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding15 = compiledBindingExtension25.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock45, textProperty2, binding15);
		context.PopParent();
		((ISupportInitialize)textBlock44).EndInit();
		context.PopParent();
		((ISupportInitialize)grid24).EndInit();
		Controls children42 = stackPanel33.Children;
		CheckBox checkBox19;
		CheckBox checkBox18 = (checkBox19 = new CheckBox());
		((ISupportInitialize)checkBox18).BeginInit();
		children42.Add(checkBox18);
		CheckBox checkBox20 = (checkBox4 = checkBox19);
		context.PushParent(checkBox4);
		CheckBox checkBox21 = checkBox4;
		StyledProperty<bool?> isCheckedProperty5 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension26 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudShowsPosition_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding16 = compiledBindingExtension26.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox21, isCheckedProperty5, binding16);
		checkBox21.Content = "Show the position";
		context.PopParent();
		((ISupportInitialize)checkBox20).EndInit();
		Controls children43 = stackPanel33.Children;
		CheckBox checkBox23;
		CheckBox checkBox22 = (checkBox23 = new CheckBox());
		((ISupportInitialize)checkBox22).BeginInit();
		children43.Add(checkBox22);
		CheckBox checkBox24 = (checkBox4 = checkBox23);
		context.PushParent(checkBox4);
		CheckBox checkBox25 = checkBox4;
		StyledProperty<bool?> isCheckedProperty6 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension27 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudShowsKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding17 = compiledBindingExtension27.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox25, isCheckedProperty6, binding17);
		checkBox25.Content = "Show the keys that work now";
		context.PopParent();
		((ISupportInitialize)checkBox24).EndInit();
		Controls children44 = stackPanel33.Children;
		CheckBox checkBox27;
		CheckBox checkBox26 = (checkBox27 = new CheckBox());
		((ISupportInitialize)checkBox26).BeginInit();
		children44.Add(checkBox26);
		CheckBox checkBox28 = (checkBox4 = checkBox27);
		context.PushParent(checkBox4);
		CheckBox checkBox29 = checkBox4;
		StyledProperty<bool?> isCheckedProperty7 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension28 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudClickThrough_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding18 = compiledBindingExtension28.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox29, isCheckedProperty7, binding18);
		checkBox29.Content = "Ignore the mouse (click through)";
		context.PopParent();
		((ISupportInitialize)checkBox28).EndInit();
		Controls children45 = stackPanel33.Children;
		TextBlock textBlock47;
		TextBlock textBlock46 = (textBlock47 = new TextBlock());
		((ISupportInitialize)textBlock46).BeginInit();
		children45.Add(textBlock46);
		textBlock47.Classes.Add("label");
		textBlock47.TextWrapping = TextWrapping.Wrap;
		textBlock47.Text = "Click-through on means the HUD cannot be dragged. Turn it off to move it, then on again - a window over the cockpit that eats clicks is worse than one in the wrong place.";
		((ISupportInitialize)textBlock47).EndInit();
		Controls children46 = stackPanel33.Children;
		Grid grid27;
		Grid grid26 = (grid27 = new Grid());
		((ISupportInitialize)grid26).BeginInit();
		children46.Add(grid26);
		Grid grid28 = (grid4 = grid27);
		context.PushParent(grid4);
		Grid grid29 = grid4;
		ColumnDefinitions columnDefinitions7 = new ColumnDefinitions();
		columnDefinitions7.Capacity = 3;
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid29.ColumnDefinitions = columnDefinitions7;
		Controls children47 = grid29.Children;
		TextBlock textBlock49;
		TextBlock textBlock48 = (textBlock49 = new TextBlock());
		((ISupportInitialize)textBlock48).BeginInit();
		children47.Add(textBlock48);
		Grid.SetColumn(textBlock49, 0);
		textBlock49.Classes.Add("label");
		textBlock49.Text = "opacity";
		textBlock49.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock49).EndInit();
		Controls children48 = grid29.Children;
		Slider slider7;
		Slider slider6 = (slider7 = new Slider());
		((ISupportInitialize)slider6).BeginInit();
		children48.Add(slider6);
		Slider slider8 = (slider4 = slider7);
		context.PushParent(slider4);
		Slider slider9 = slider4;
		Grid.SetColumn(slider9, 1);
		slider9.Margin = new Thickness(12.0, 0.0, 12.0, 0.0);
		slider9.Minimum = 0.2;
		slider9.Maximum = 1.0;
		StyledProperty<double> valueProperty2 = RangeBase.ValueProperty;
		CompiledBindingExtension compiledBindingExtension29 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudOpacity_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = RangeBase.ValueProperty;
		CompiledBindingExtension binding19 = compiledBindingExtension29.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(slider9, valueProperty2, binding19);
		context.PopParent();
		((ISupportInitialize)slider8).EndInit();
		Controls children49 = grid29.Children;
		TextBlock textBlock51;
		TextBlock textBlock50 = (textBlock51 = new TextBlock());
		((ISupportInitialize)textBlock50).BeginInit();
		children49.Add(textBlock50);
		TextBlock textBlock52 = (textBlock16 = textBlock51);
		context.PushParent(textBlock16);
		TextBlock textBlock53 = textBlock16;
		Grid.SetColumn(textBlock53, 2);
		textBlock53.Classes.Add("value");
		textBlock53.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<string?> textProperty3 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension30 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudOpacity_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "{0:0.00}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding20 = compiledBindingExtension30.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock53, textProperty3, binding20);
		context.PopParent();
		((ISupportInitialize)textBlock52).EndInit();
		context.PopParent();
		((ISupportInitialize)grid28).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel32).EndInit();
		context.PopParent();
		((ISupportInitialize)expander12).EndInit();
		Controls children50 = stackPanel5.Children;
		Expander expander15;
		Expander expander14 = (expander15 = new Expander());
		((ISupportInitialize)expander14).BeginInit();
		children50.Add(expander14);
		Expander expander16 = (expander4 = expander15);
		context.PushParent(expander4);
		Expander expander17 = expander4;
		expander17.Classes.Add("card");
		expander17.IsExpanded = true;
		TextBlock textBlock55;
		TextBlock textBlock54 = (textBlock55 = new TextBlock());
		((ISupportInitialize)textBlock54).BeginInit();
		expander17.Header = textBlock54;
		textBlock55.Classes.Add("section");
		textBlock55.Text = "Game Overlay";
		((ISupportInitialize)textBlock55).EndInit();
		StackPanel stackPanel35;
		StackPanel stackPanel34 = (stackPanel35 = new StackPanel());
		((ISupportInitialize)stackPanel34).BeginInit();
		expander17.Content = stackPanel34;
		StackPanel stackPanel36 = (stackPanel4 = stackPanel35);
		context.PushParent(stackPanel4);
		StackPanel stackPanel37 = stackPanel4;
		stackPanel37.Spacing = 8.0;
		Controls children51 = stackPanel37.Children;
		TextBlock textBlock57;
		TextBlock textBlock56 = (textBlock57 = new TextBlock());
		((ISupportInitialize)textBlock56).BeginInit();
		children51.Add(textBlock56);
		textBlock57.Classes.Add("label");
		textBlock57.TextWrapping = TextWrapping.Wrap;
		textBlock57.Text = "Markers over the game on the map's places, the ones you mark, your team and lobby racers. Distances and headings are worked out whenever there is a map, with this on or off.";
		((ISupportInitialize)textBlock57).EndInit();
		Controls children52 = stackPanel37.Children;
		StackPanel stackPanel39;
		StackPanel stackPanel38 = (stackPanel39 = new StackPanel());
		((ISupportInitialize)stackPanel38).BeginInit();
		children52.Add(stackPanel38);
		StackPanel stackPanel40 = (stackPanel4 = stackPanel39);
		context.PushParent(stackPanel4);
		StackPanel stackPanel41 = stackPanel4;
		stackPanel41.Spacing = 8.0;
		stackPanel41.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		Controls children53 = stackPanel41.Children;
		CheckBox checkBox31;
		CheckBox checkBox30 = (checkBox31 = new CheckBox());
		((ISupportInitialize)checkBox30).BeginInit();
		children53.Add(checkBox30);
		CheckBox checkBox32 = (checkBox4 = checkBox31);
		context.PushParent(checkBox4);
		CheckBox checkBox33 = checkBox4;
		StyledProperty<bool?> isCheckedProperty8 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension31 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavOverlayVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding21 = compiledBindingExtension31.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox33, isCheckedProperty8, binding21);
		checkBox33.Content = "Show the Game Overlay";
		context.PopParent();
		((ISupportInitialize)checkBox32).EndInit();
		Controls children54 = stackPanel41.Children;
		CheckBox checkBox35;
		CheckBox checkBox34 = (checkBox35 = new CheckBox());
		((ISupportInitialize)checkBox34).BeginInit();
		children54.Add(checkBox34);
		CheckBox checkBox36 = (checkBox4 = checkBox35);
		context.PushParent(checkBox4);
		CheckBox checkBox37 = checkBox4;
		StyledProperty<bool?> isCheckedProperty9 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension32 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavOverlayKeepsUp_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding22 = compiledBindingExtension32.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox37, isCheckedProperty9, binding22);
		checkBox37.Content = "Keep it up when the game is not in front - for screenshots";
		context.PopParent();
		((ISupportInitialize)checkBox36).EndInit();
		Controls children55 = stackPanel41.Children;
		CheckBox checkBox39;
		CheckBox checkBox38 = (checkBox39 = new CheckBox());
		((ISupportInitialize)checkBox38).BeginInit();
		children55.Add(checkBox38);
		CheckBox checkBox40 = (checkBox4 = checkBox39);
		context.PushParent(checkBox4);
		CheckBox checkBox41 = checkBox4;
		StyledProperty<bool?> isCheckedProperty10 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension33 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavSurfaceDistance_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding23 = compiledBindingExtension33.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox41, isCheckedProperty10, binding23);
		checkBox41.Content = "Surface distance - over the ground, ignoring height";
		ToolTip.SetTip(checkBox41, "Off: the straight line to each place, true at any height. On: the distance over the body's surface - what driving there covers, but 67 km straight above a place reads as 0.");
		context.PopParent();
		((ISupportInitialize)checkBox40).EndInit();
		Controls children56 = stackPanel41.Children;
		TextBlock textBlock59;
		TextBlock textBlock58 = (textBlock59 = new TextBlock());
		((ISupportInitialize)textBlock58).BeginInit();
		children56.Add(textBlock58);
		textBlock59.Classes.Add("label");
		textBlock59.TextWrapping = TextWrapping.Wrap;
		textBlock59.Text = "A separate, full-screen overlay that passes the mouse through. It tracks the game window and hides when the game is not in front, so it never sits over the desktop.";
		((ISupportInitialize)textBlock59).EndInit();
		Controls children57 = stackPanel41.Children;
		Grid grid31;
		Grid grid30 = (grid31 = new Grid());
		((ISupportInitialize)grid30).BeginInit();
		children57.Add(grid30);
		Grid grid32 = (grid4 = grid31);
		context.PushParent(grid4);
		Grid grid33 = grid4;
		ColumnDefinitions columnDefinitions8 = new ColumnDefinitions();
		columnDefinitions8.Capacity = 3;
		columnDefinitions8.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions8.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions8.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid33.ColumnDefinitions = columnDefinitions8;
		Controls children58 = grid33.Children;
		TextBlock textBlock61;
		TextBlock textBlock60 = (textBlock61 = new TextBlock());
		((ISupportInitialize)textBlock60).BeginInit();
		children58.Add(textBlock60);
		Grid.SetColumn(textBlock61, 0);
		textBlock61.Classes.Add("label");
		textBlock61.Text = "marker opacity";
		textBlock61.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock61).EndInit();
		Controls children59 = grid33.Children;
		Slider slider11;
		Slider slider10 = (slider11 = new Slider());
		((ISupportInitialize)slider10).BeginInit();
		children59.Add(slider10);
		Slider slider12 = (slider4 = slider11);
		context.PushParent(slider4);
		Slider slider13 = slider4;
		Grid.SetColumn(slider13, 1);
		slider13.Margin = new Thickness(12.0, 0.0, 12.0, 0.0);
		slider13.Minimum = 0.2;
		slider13.Maximum = 1.0;
		StyledProperty<double> valueProperty3 = RangeBase.ValueProperty;
		CompiledBindingExtension compiledBindingExtension34 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavOverlayOpacity_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = RangeBase.ValueProperty;
		CompiledBindingExtension binding24 = compiledBindingExtension34.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(slider13, valueProperty3, binding24);
		context.PopParent();
		((ISupportInitialize)slider12).EndInit();
		Controls children60 = grid33.Children;
		TextBlock textBlock63;
		TextBlock textBlock62 = (textBlock63 = new TextBlock());
		((ISupportInitialize)textBlock62).BeginInit();
		children60.Add(textBlock62);
		TextBlock textBlock64 = (textBlock16 = textBlock63);
		context.PushParent(textBlock16);
		TextBlock textBlock65 = textBlock16;
		Grid.SetColumn(textBlock65, 2);
		textBlock65.Classes.Add("value");
		textBlock65.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<string?> textProperty4 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension35 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavOverlayOpacity_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "{0:0.00}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding25 = compiledBindingExtension35.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock65, textProperty4, binding25);
		context.PopParent();
		((ISupportInitialize)textBlock64).EndInit();
		context.PopParent();
		((ISupportInitialize)grid32).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel40).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel36).EndInit();
		context.PopParent();
		((ISupportInitialize)expander16).EndInit();
		Controls children61 = stackPanel5.Children;
		Expander expander19;
		Expander expander18 = (expander19 = new Expander());
		((ISupportInitialize)expander18).BeginInit();
		children61.Add(expander18);
		Expander expander20 = (expander4 = expander19);
		context.PushParent(expander4);
		Expander expander21 = expander4;
		expander21.Classes.Add("card");
		expander21.IsExpanded = true;
		TextBlock textBlock67;
		TextBlock textBlock66 = (textBlock67 = new TextBlock());
		((ISupportInitialize)textBlock66).BeginInit();
		expander21.Header = textBlock66;
		textBlock67.Classes.Add("section");
		textBlock67.Text = "Hotkeys";
		((ISupportInitialize)textBlock67).EndInit();
		StackPanel stackPanel43;
		StackPanel stackPanel42 = (stackPanel43 = new StackPanel());
		((ISupportInitialize)stackPanel42).BeginInit();
		expander21.Content = stackPanel42;
		StackPanel stackPanel44 = (stackPanel4 = stackPanel43);
		context.PushParent(stackPanel4);
		StackPanel stackPanel45 = stackPanel4;
		stackPanel45.Spacing = 8.0;
		Controls children62 = stackPanel45.Children;
		TextBlock textBlock69;
		TextBlock textBlock68 = (textBlock69 = new TextBlock());
		((ISupportInitialize)textBlock68).BeginInit();
		children62.Add(textBlock68);
		textBlock69.Classes.Add("label");
		textBlock69.TextWrapping = TextWrapping.Wrap;
		textBlock69.Text = "Work while the game has focus. They are polled rather than registered with Windows, so they do not take the combination away from anything else.";
		((ISupportInitialize)textBlock69).EndInit();
		Controls children63 = stackPanel45.Children;
		Grid grid35;
		Grid grid34 = (grid35 = new Grid());
		((ISupportInitialize)grid34).BeginInit();
		children63.Add(grid34);
		Grid grid36 = (grid4 = grid35);
		context.PushParent(grid4);
		Grid grid37 = grid4;
		ColumnDefinitions columnDefinitions9 = new ColumnDefinitions();
		columnDefinitions9.Capacity = 5;
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		columnDefinitions9.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid37.ColumnDefinitions = columnDefinitions9;
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 15;
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid37.RowDefinitions = rowDefinitions;
		Controls children64 = grid37.Children;
		TextBlock textBlock71;
		TextBlock textBlock70 = (textBlock71 = new TextBlock());
		((ISupportInitialize)textBlock70).BeginInit();
		children64.Add(textBlock70);
		Grid.SetRow(textBlock71, 0);
		Grid.SetColumn(textBlock71, 0);
		textBlock71.Classes.Add("label");
		textBlock71.Text = "mode on / off";
		textBlock71.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock71).EndInit();
		Controls children65 = grid37.Children;
		ComboBox comboBox23;
		ComboBox comboBox22 = (comboBox23 = new ComboBox());
		((ISupportInitialize)comboBox22).BeginInit();
		children65.Add(comboBox22);
		ComboBox comboBox24 = (comboBox4 = comboBox23);
		context.PushParent(comboBox4);
		ComboBox comboBox25 = comboBox4;
		Grid.SetRow(comboBox25, 0);
		Grid.SetColumn(comboBox25, 2);
		comboBox25.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty6 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension36 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding26 = compiledBindingExtension36.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox25, itemsSourceProperty6, binding26);
		CompiledBindingExtension compiledBindingExtension37 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EStartStopModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension38 = compiledBindingExtension37.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox25, compiledBindingExtension38);
		context.PopParent();
		((ISupportInitialize)comboBox24).EndInit();
		Controls children66 = grid37.Children;
		ComboBox comboBox27;
		ComboBox comboBox26 = (comboBox27 = new ComboBox());
		((ISupportInitialize)comboBox26).BeginInit();
		children66.Add(comboBox26);
		ComboBox comboBox28 = (comboBox4 = comboBox27);
		context.PushParent(comboBox4);
		ComboBox comboBox29 = comboBox4;
		Grid.SetRow(comboBox29, 0);
		Grid.SetColumn(comboBox29, 4);
		comboBox29.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty7 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension39 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding27 = compiledBindingExtension39.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox29, itemsSourceProperty7, binding27);
		CompiledBindingExtension compiledBindingExtension40 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EStartStopHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension41 = compiledBindingExtension40.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox29, compiledBindingExtension41);
		context.PopParent();
		((ISupportInitialize)comboBox28).EndInit();
		Controls children67 = grid37.Children;
		TextBlock textBlock73;
		TextBlock textBlock72 = (textBlock73 = new TextBlock());
		((ISupportInitialize)textBlock72).BeginInit();
		children67.Add(textBlock72);
		Grid.SetRow(textBlock73, 2);
		Grid.SetColumn(textBlock73, 0);
		textBlock73.Classes.Add("label");
		textBlock73.Text = "OCR on / off";
		textBlock73.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock73).EndInit();
		Controls children68 = grid37.Children;
		ComboBox comboBox31;
		ComboBox comboBox30 = (comboBox31 = new ComboBox());
		((ISupportInitialize)comboBox30).BeginInit();
		children68.Add(comboBox30);
		ComboBox comboBox32 = (comboBox4 = comboBox31);
		context.PushParent(comboBox4);
		ComboBox comboBox33 = comboBox4;
		Grid.SetRow(comboBox33, 2);
		Grid.SetColumn(comboBox33, 2);
		comboBox33.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty8 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension42 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding28 = compiledBindingExtension42.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox33, itemsSourceProperty8, binding28);
		CompiledBindingExtension compiledBindingExtension43 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EOcrModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension44 = compiledBindingExtension43.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox33, compiledBindingExtension44);
		context.PopParent();
		((ISupportInitialize)comboBox32).EndInit();
		Controls children69 = grid37.Children;
		ComboBox comboBox35;
		ComboBox comboBox34 = (comboBox35 = new ComboBox());
		((ISupportInitialize)comboBox34).BeginInit();
		children69.Add(comboBox34);
		ComboBox comboBox36 = (comboBox4 = comboBox35);
		context.PushParent(comboBox4);
		ComboBox comboBox37 = comboBox4;
		Grid.SetRow(comboBox37, 2);
		Grid.SetColumn(comboBox37, 4);
		comboBox37.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty9 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension45 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableOcrKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding29 = compiledBindingExtension45.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox37, itemsSourceProperty9, binding29);
		CompiledBindingExtension compiledBindingExtension46 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EOcrHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension47 = compiledBindingExtension46.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox37, compiledBindingExtension47);
		context.PopParent();
		((ISupportInitialize)comboBox36).EndInit();
		Controls children70 = grid37.Children;
		TextBlock textBlock75;
		TextBlock textBlock74 = (textBlock75 = new TextBlock());
		((ISupportInitialize)textBlock74).BeginInit();
		children70.Add(textBlock74);
		Grid.SetRow(textBlock75, 4);
		Grid.SetColumn(textBlock75, 0);
		textBlock75.Classes.Add("label");
		textBlock75.Text = "toggle HUD";
		textBlock75.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock75).EndInit();
		Controls children71 = grid37.Children;
		ComboBox comboBox39;
		ComboBox comboBox38 = (comboBox39 = new ComboBox());
		((ISupportInitialize)comboBox38).BeginInit();
		children71.Add(comboBox38);
		ComboBox comboBox40 = (comboBox4 = comboBox39);
		context.PushParent(comboBox4);
		ComboBox comboBox41 = comboBox4;
		Grid.SetRow(comboBox41, 4);
		Grid.SetColumn(comboBox41, 2);
		comboBox41.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty10 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension48 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding30 = compiledBindingExtension48.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox41, itemsSourceProperty10, binding30);
		CompiledBindingExtension compiledBindingExtension49 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudToggleModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension50 = compiledBindingExtension49.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox41, compiledBindingExtension50);
		context.PopParent();
		((ISupportInitialize)comboBox40).EndInit();
		Controls children72 = grid37.Children;
		ComboBox comboBox43;
		ComboBox comboBox42 = (comboBox43 = new ComboBox());
		((ISupportInitialize)comboBox42).BeginInit();
		children72.Add(comboBox42);
		ComboBox comboBox44 = (comboBox4 = comboBox43);
		context.PushParent(comboBox4);
		ComboBox comboBox45 = comboBox4;
		Grid.SetRow(comboBox45, 4);
		Grid.SetColumn(comboBox45, 4);
		comboBox45.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty11 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension51 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding31 = compiledBindingExtension51.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox45, itemsSourceProperty11, binding31);
		CompiledBindingExtension compiledBindingExtension52 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudToggleHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension53 = compiledBindingExtension52.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox45, compiledBindingExtension53);
		context.PopParent();
		((ISupportInitialize)comboBox44).EndInit();
		Controls children73 = grid37.Children;
		TextBlock textBlock77;
		TextBlock textBlock76 = (textBlock77 = new TextBlock());
		((ISupportInitialize)textBlock76).BeginInit();
		children73.Add(textBlock76);
		Grid.SetRow(textBlock77, 6);
		Grid.SetColumn(textBlock77, 0);
		textBlock77.Classes.Add("label");
		textBlock77.Text = "mark this place";
		textBlock77.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock77).EndInit();
		Controls children74 = grid37.Children;
		ComboBox comboBox47;
		ComboBox comboBox46 = (comboBox47 = new ComboBox());
		((ISupportInitialize)comboBox46).BeginInit();
		children74.Add(comboBox46);
		ComboBox comboBox48 = (comboBox4 = comboBox47);
		context.PushParent(comboBox4);
		ComboBox comboBox49 = comboBox4;
		Grid.SetRow(comboBox49, 6);
		Grid.SetColumn(comboBox49, 2);
		comboBox49.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty12 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension54 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding32 = compiledBindingExtension54.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox49, itemsSourceProperty12, binding32);
		CompiledBindingExtension compiledBindingExtension55 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EMarkModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension56 = compiledBindingExtension55.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox49, compiledBindingExtension56);
		context.PopParent();
		((ISupportInitialize)comboBox48).EndInit();
		Controls children75 = grid37.Children;
		ComboBox comboBox51;
		ComboBox comboBox50 = (comboBox51 = new ComboBox());
		((ISupportInitialize)comboBox50).BeginInit();
		children75.Add(comboBox50);
		ComboBox comboBox52 = (comboBox4 = comboBox51);
		context.PushParent(comboBox4);
		ComboBox comboBox53 = comboBox4;
		Grid.SetRow(comboBox53, 6);
		Grid.SetColumn(comboBox53, 4);
		comboBox53.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty13 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension57 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding33 = compiledBindingExtension57.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox53, itemsSourceProperty13, binding33);
		CompiledBindingExtension compiledBindingExtension58 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EMarkHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension59 = compiledBindingExtension58.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox53, compiledBindingExtension59);
		context.PopParent();
		((ISupportInitialize)comboBox52).EndInit();
		Controls children76 = grid37.Children;
		TextBlock textBlock79;
		TextBlock textBlock78 = (textBlock79 = new TextBlock());
		((ISupportInitialize)textBlock78).BeginInit();
		children76.Add(textBlock78);
		Grid.SetRow(textBlock79, 8);
		Grid.SetColumn(textBlock79, 0);
		textBlock79.Classes.Add("label");
		textBlock79.Text = "I am ready";
		textBlock79.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock79).EndInit();
		Controls children77 = grid37.Children;
		ComboBox comboBox55;
		ComboBox comboBox54 = (comboBox55 = new ComboBox());
		((ISupportInitialize)comboBox54).BeginInit();
		children77.Add(comboBox54);
		ComboBox comboBox56 = (comboBox4 = comboBox55);
		context.PushParent(comboBox4);
		ComboBox comboBox57 = comboBox4;
		Grid.SetRow(comboBox57, 8);
		Grid.SetColumn(comboBox57, 2);
		comboBox57.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty14 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension60 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding34 = compiledBindingExtension60.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox57, itemsSourceProperty14, binding34);
		CompiledBindingExtension compiledBindingExtension61 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EReadyModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension62 = compiledBindingExtension61.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox57, compiledBindingExtension62);
		context.PopParent();
		((ISupportInitialize)comboBox56).EndInit();
		Controls children78 = grid37.Children;
		ComboBox comboBox59;
		ComboBox comboBox58 = (comboBox59 = new ComboBox());
		((ISupportInitialize)comboBox58).BeginInit();
		children78.Add(comboBox58);
		ComboBox comboBox60 = (comboBox4 = comboBox59);
		context.PushParent(comboBox4);
		ComboBox comboBox61 = comboBox4;
		Grid.SetRow(comboBox61, 8);
		Grid.SetColumn(comboBox61, 4);
		comboBox61.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty15 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension63 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding35 = compiledBindingExtension63.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox61, itemsSourceProperty15, binding35);
		CompiledBindingExtension compiledBindingExtension64 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EReadyHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension65 = compiledBindingExtension64.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox61, compiledBindingExtension65);
		context.PopParent();
		((ISupportInitialize)comboBox60).EndInit();
		Controls children79 = grid37.Children;
		TextBlock textBlock81;
		TextBlock textBlock80 = (textBlock81 = new TextBlock());
		((ISupportInitialize)textBlock80).BeginInit();
		children79.Add(textBlock80);
		Grid.SetRow(textBlock81, 10);
		Grid.SetColumn(textBlock81, 0);
		textBlock81.Classes.Add("label");
		textBlock81.Text = "answer the Core";
		textBlock81.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock81).EndInit();
		Controls children80 = grid37.Children;
		ComboBox comboBox63;
		ComboBox comboBox62 = (comboBox63 = new ComboBox());
		((ISupportInitialize)comboBox62).BeginInit();
		children80.Add(comboBox62);
		ComboBox comboBox64 = (comboBox4 = comboBox63);
		context.PushParent(comboBox4);
		ComboBox comboBox65 = comboBox4;
		Grid.SetRow(comboBox65, 10);
		Grid.SetColumn(comboBox65, 2);
		comboBox65.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty16 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension66 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding36 = compiledBindingExtension66.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox65, itemsSourceProperty16, binding36);
		CompiledBindingExtension compiledBindingExtension67 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAnswerModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension68 = compiledBindingExtension67.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox65, compiledBindingExtension68);
		context.PopParent();
		((ISupportInitialize)comboBox64).EndInit();
		Controls children81 = grid37.Children;
		ComboBox comboBox67;
		ComboBox comboBox66 = (comboBox67 = new ComboBox());
		((ISupportInitialize)comboBox66).BeginInit();
		children81.Add(comboBox66);
		ComboBox comboBox68 = (comboBox4 = comboBox67);
		context.PushParent(comboBox4);
		ComboBox comboBox69 = comboBox4;
		Grid.SetRow(comboBox69, 10);
		Grid.SetColumn(comboBox69, 4);
		comboBox69.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty17 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension69 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding37 = compiledBindingExtension69.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox69, itemsSourceProperty17, binding37);
		CompiledBindingExtension compiledBindingExtension70 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAnswerHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension71 = compiledBindingExtension70.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox69, compiledBindingExtension71);
		context.PopParent();
		((ISupportInitialize)comboBox68).EndInit();
		Controls children82 = grid37.Children;
		TextBlock textBlock83;
		TextBlock textBlock82 = (textBlock83 = new TextBlock());
		((ISupportInitialize)textBlock82).BeginInit();
		children82.Add(textBlock82);
		Grid.SetRow(textBlock83, 12);
		Grid.SetColumn(textBlock83, 0);
		textBlock83.Classes.Add("label");
		textBlock83.Text = "report an attack (rally)";
		textBlock83.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock83).EndInit();
		Controls children83 = grid37.Children;
		ComboBox comboBox71;
		ComboBox comboBox70 = (comboBox71 = new ComboBox());
		((ISupportInitialize)comboBox70).BeginInit();
		children83.Add(comboBox70);
		ComboBox comboBox72 = (comboBox4 = comboBox71);
		context.PushParent(comboBox4);
		ComboBox comboBox73 = comboBox4;
		Grid.SetRow(comboBox73, 12);
		Grid.SetColumn(comboBox73, 2);
		comboBox73.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty18 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension72 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding38 = compiledBindingExtension72.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox73, itemsSourceProperty18, binding38);
		CompiledBindingExtension compiledBindingExtension73 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAttackModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension74 = compiledBindingExtension73.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox73, compiledBindingExtension74);
		context.PopParent();
		((ISupportInitialize)comboBox72).EndInit();
		Controls children84 = grid37.Children;
		ComboBox comboBox75;
		ComboBox comboBox74 = (comboBox75 = new ComboBox());
		((ISupportInitialize)comboBox74).BeginInit();
		children84.Add(comboBox74);
		ComboBox comboBox76 = (comboBox4 = comboBox75);
		context.PushParent(comboBox4);
		ComboBox comboBox77 = comboBox4;
		Grid.SetRow(comboBox77, 12);
		Grid.SetColumn(comboBox77, 4);
		comboBox77.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty19 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension75 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding39 = compiledBindingExtension75.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox77, itemsSourceProperty19, binding39);
		CompiledBindingExtension compiledBindingExtension76 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAttackHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension77 = compiledBindingExtension76.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox77, compiledBindingExtension77);
		context.PopParent();
		((ISupportInitialize)comboBox76).EndInit();
		Controls children85 = grid37.Children;
		TextBlock textBlock85;
		TextBlock textBlock84 = (textBlock85 = new TextBlock());
		((ISupportInitialize)textBlock84).BeginInit();
		children85.Add(textBlock84);
		Grid.SetRow(textBlock85, 14);
		Grid.SetColumn(textBlock85, 0);
		textBlock85.Classes.Add("label");
		textBlock85.Text = "radar ping (rally)";
		textBlock85.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock85).EndInit();
		Controls children86 = grid37.Children;
		ComboBox comboBox79;
		ComboBox comboBox78 = (comboBox79 = new ComboBox());
		((ISupportInitialize)comboBox78).BeginInit();
		children86.Add(comboBox78);
		ComboBox comboBox80 = (comboBox4 = comboBox79);
		context.PushParent(comboBox4);
		ComboBox comboBox81 = comboBox4;
		Grid.SetRow(comboBox81, 14);
		Grid.SetColumn(comboBox81, 2);
		comboBox81.Width = 120.0;
		StyledProperty<IEnumerable?> itemsSourceProperty20 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension78 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding40 = compiledBindingExtension78.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox81, itemsSourceProperty20, binding40);
		CompiledBindingExtension compiledBindingExtension79 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ERadarModifiers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension80 = compiledBindingExtension79.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox81, compiledBindingExtension80);
		context.PopParent();
		((ISupportInitialize)comboBox80).EndInit();
		Controls children87 = grid37.Children;
		ComboBox comboBox83;
		ComboBox comboBox82 = (comboBox83 = new ComboBox());
		((ISupportInitialize)comboBox82).BeginInit();
		children87.Add(comboBox82);
		ComboBox comboBox84 = (comboBox4 = comboBox83);
		context.PushParent(comboBox4);
		ComboBox comboBox85 = comboBox4;
		Grid.SetRow(comboBox85, 14);
		Grid.SetColumn(comboBox85, 4);
		comboBox85.Width = 90.0;
		StyledProperty<IEnumerable?> itemsSourceProperty21 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension81 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAvailableKeys_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding41 = compiledBindingExtension81.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox85, itemsSourceProperty21, binding41);
		CompiledBindingExtension compiledBindingExtension82 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ERadarHotkey_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension83 = compiledBindingExtension82.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox85, compiledBindingExtension83);
		context.PopParent();
		((ISupportInitialize)comboBox84).EndInit();
		context.PopParent();
		((ISupportInitialize)grid36).EndInit();
		Controls children88 = stackPanel45.Children;
		Grid grid39;
		Grid grid38 = (grid39 = new Grid());
		((ISupportInitialize)grid38).BeginInit();
		children88.Add(grid38);
		Grid grid40 = (grid4 = grid39);
		context.PushParent(grid4);
		Grid grid41 = grid4;
		ColumnDefinitions columnDefinitions10 = new ColumnDefinitions();
		columnDefinitions10.Capacity = 2;
		columnDefinitions10.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions10.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid41.ColumnDefinitions = columnDefinitions10;
		Controls children89 = grid41.Children;
		TextBlock textBlock87;
		TextBlock textBlock86 = (textBlock87 = new TextBlock());
		((ISupportInitialize)textBlock86).BeginInit();
		children89.Add(textBlock86);
		Grid.SetColumn(textBlock87, 0);
		textBlock87.Classes.Add("label");
		textBlock87.Text = "reads as\u00a0\u00a0";
		((ISupportInitialize)textBlock87).EndInit();
		Controls children90 = grid41.Children;
		TextBlock textBlock89;
		TextBlock textBlock88 = (textBlock89 = new TextBlock());
		((ISupportInitialize)textBlock88).BeginInit();
		children90.Add(textBlock88);
		TextBlock textBlock90 = (textBlock16 = textBlock89);
		context.PushParent(textBlock16);
		TextBlock textBlock91 = textBlock16;
		Grid.SetColumn(textBlock91, 1);
		textBlock91.Classes.Add("value");
		textBlock91.FontSize = 11.0;
		StyledProperty<string?> textProperty5 = TextBlock.TextProperty;
		MultiBinding multiBinding;
		MultiBinding binding42 = (multiBinding = new MultiBinding());
		context.PushParent(multiBinding);
		multiBinding.StringFormat = "{0}  ·  {1}  ·  {2}  ·  {3}  ·  {4}  ·  {5}";
		IList<IBinding> bindings = multiBinding.Bindings;
		CompiledBindingExtension compiledBindingExtension84 = new CompiledBindingExtension
		{
			Path = new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EStartStopHotkeyDisplay_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build()
		};
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EData_002EMultiBinding_002CAvalonia_002EMarkup_002EBindings_0021Property();
		CompiledBindingExtension item = compiledBindingExtension84.ProvideValue(context);
		context.ProvideTargetProperty = null;
		bindings.Add(item);
		IList<IBinding> bindings2 = multiBinding.Bindings;
		CompiledBindingExtension compiledBindingExtension85 = new CompiledBindingExtension
		{
			Path = new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EOcrHotkeyDisplay_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build()
		};
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EData_002EMultiBinding_002CAvalonia_002EMarkup_002EBindings_0021Property();
		CompiledBindingExtension item2 = compiledBindingExtension85.ProvideValue(context);
		context.ProvideTargetProperty = null;
		bindings2.Add(item2);
		IList<IBinding> bindings3 = multiBinding.Bindings;
		CompiledBindingExtension compiledBindingExtension86 = new CompiledBindingExtension
		{
			Path = new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EHudToggleHotkeyDisplay_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build()
		};
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EData_002EMultiBinding_002CAvalonia_002EMarkup_002EBindings_0021Property();
		CompiledBindingExtension item3 = compiledBindingExtension86.ProvideValue(context);
		context.ProvideTargetProperty = null;
		bindings3.Add(item3);
		IList<IBinding> bindings4 = multiBinding.Bindings;
		CompiledBindingExtension compiledBindingExtension87 = new CompiledBindingExtension
		{
			Path = new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EMarkHotkeyDisplay_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build()
		};
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EData_002EMultiBinding_002CAvalonia_002EMarkup_002EBindings_0021Property();
		CompiledBindingExtension item4 = compiledBindingExtension87.ProvideValue(context);
		context.ProvideTargetProperty = null;
		bindings4.Add(item4);
		IList<IBinding> bindings5 = multiBinding.Bindings;
		CompiledBindingExtension compiledBindingExtension88 = new CompiledBindingExtension
		{
			Path = new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EReadyHotkeyDisplay_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build()
		};
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EData_002EMultiBinding_002CAvalonia_002EMarkup_002EBindings_0021Property();
		CompiledBindingExtension item5 = compiledBindingExtension88.ProvideValue(context);
		context.ProvideTargetProperty = null;
		bindings5.Add(item5);
		IList<IBinding> bindings6 = multiBinding.Bindings;
		CompiledBindingExtension compiledBindingExtension89 = new CompiledBindingExtension
		{
			Path = new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EAnswerHotkeyDisplay_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build()
		};
		context.ProvideTargetProperty = XamlIlHelpers.Avalonia_002EData_002EMultiBinding_002CAvalonia_002EMarkup_002EBindings_0021Property();
		CompiledBindingExtension item6 = compiledBindingExtension89.ProvideValue(context);
		context.ProvideTargetProperty = null;
		bindings6.Add(item6);
		context.PopParent();
		AvaloniaObjectExtensions.Bind(textBlock91, textProperty5, binding42);
		context.PopParent();
		((ISupportInitialize)textBlock90).EndInit();
		context.PopParent();
		((ISupportInitialize)grid40).EndInit();
		Controls children91 = stackPanel45.Children;
		Button button5;
		Button button4 = (button5 = new Button());
		((ISupportInitialize)button4).BeginInit();
		children91.Add(button4);
		Button button3;
		Button button6 = (button3 = button5);
		context.PushParent(button3);
		Button button7 = button3;
		button7.Classes.Add("ghost");
		button7.HorizontalAlignment = HorizontalAlignment.Right;
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension90 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EResetHotkeysCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding43 = compiledBindingExtension90.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button7, commandProperty, binding43);
		button7.Content = "Reset to defaults";
		context.PopParent();
		((ISupportInitialize)button6).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel44).EndInit();
		context.PopParent();
		((ISupportInitialize)expander20).EndInit();
		Controls children92 = stackPanel5.Children;
		Expander expander23;
		Expander expander22 = (expander23 = new Expander());
		((ISupportInitialize)expander22).BeginInit();
		children92.Add(expander22);
		Expander expander24 = (expander4 = expander23);
		context.PushParent(expander4);
		Expander expander25 = expander4;
		expander25.Classes.Add("card");
		expander25.IsExpanded = true;
		StyledProperty<bool> isVisibleProperty4 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension91 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EPublishesToACore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding44 = compiledBindingExtension91.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(expander25, isVisibleProperty4, binding44);
		TextBlock textBlock93;
		TextBlock textBlock92 = (textBlock93 = new TextBlock());
		((ISupportInitialize)textBlock92).BeginInit();
		expander25.Header = textBlock92;
		textBlock93.Classes.Add("section");
		textBlock93.Text = "Core & Privacy";
		((ISupportInitialize)textBlock93).EndInit();
		StackPanel stackPanel47;
		StackPanel stackPanel46 = (stackPanel47 = new StackPanel());
		((ISupportInitialize)stackPanel46).BeginInit();
		expander25.Content = stackPanel46;
		StackPanel stackPanel48 = (stackPanel4 = stackPanel47);
		context.PushParent(stackPanel4);
		StackPanel stackPanel49 = stackPanel4;
		stackPanel49.Spacing = 6.0;
		Controls children93 = stackPanel49.Children;
		CheckBox checkBox43;
		CheckBox checkBox42 = (checkBox43 = new CheckBox());
		((ISupportInitialize)checkBox42).BeginInit();
		children93.Add(checkBox42);
		CheckBox checkBox44 = (checkBox4 = checkBox43);
		context.PushParent(checkBox4);
		CheckBox checkBox45 = checkBox4;
		StyledProperty<bool?> isCheckedProperty11 = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension compiledBindingExtension92 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ERemoteRecordsLocally_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
		CompiledBindingExtension binding45 = compiledBindingExtension92.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(checkBox45, isCheckedProperty11, binding45);
		checkBox45.Content = "Enabling the connection also writes a private run";
		context.PopParent();
		((ISupportInitialize)checkBox44).EndInit();
		Controls children94 = stackPanel49.Children;
		TextBlock textBlock95;
		TextBlock textBlock94 = (textBlock95 = new TextBlock());
		((ISupportInitialize)textBlock94).BeginInit();
		children94.Add(textBlock94);
		textBlock95.Classes.Add("label");
		textBlock95.TextWrapping = TextWrapping.Wrap;
		textBlock95.Text = "A run in runs\\private, which nothing can reach. A race still records the racers who confirmed ready, whatever this says - and what a Core may ask for is under YOUR RUNS, on SETUP.";
		((ISupportInitialize)textBlock95).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel48).EndInit();
		context.PopParent();
		((ISupportInitialize)expander24).EndInit();
		Controls children95 = stackPanel5.Children;
		Expander expander27;
		Expander expander26 = (expander27 = new Expander());
		((ISupportInitialize)expander26).BeginInit();
		children95.Add(expander26);
		Expander expander28 = (expander4 = expander27);
		context.PushParent(expander4);
		Expander expander29 = expander4;
		expander29.Classes.Add("card");
		expander29.IsExpanded = true;
		TextBlock textBlock97;
		TextBlock textBlock96 = (textBlock97 = new TextBlock());
		((ISupportInitialize)textBlock96).BeginInit();
		expander29.Header = textBlock96;
		textBlock97.Classes.Add("section");
		textBlock97.Text = "Storage";
		((ISupportInitialize)textBlock97).EndInit();
		StackPanel stackPanel51;
		StackPanel stackPanel50 = (stackPanel51 = new StackPanel());
		((ISupportInitialize)stackPanel50).BeginInit();
		expander29.Content = stackPanel50;
		StackPanel stackPanel52 = (stackPanel4 = stackPanel51);
		context.PushParent(stackPanel4);
		StackPanel stackPanel53 = stackPanel4;
		stackPanel53.Spacing = 8.0;
		Controls children96 = stackPanel53.Children;
		TextBlock textBlock99;
		TextBlock textBlock98 = (textBlock99 = new TextBlock());
		((ISupportInitialize)textBlock98).BeginInit();
		children96.Add(textBlock98);
		textBlock99.Classes.Add("label");
		textBlock99.Text = "runs folder";
		((ISupportInitialize)textBlock99).EndInit();
		Controls children97 = stackPanel53.Children;
		Grid grid43;
		Grid grid42 = (grid43 = new Grid());
		((ISupportInitialize)grid42).BeginInit();
		children97.Add(grid42);
		Grid grid44 = (grid4 = grid43);
		context.PushParent(grid4);
		Grid grid45 = grid4;
		ColumnDefinitions columnDefinitions11 = new ColumnDefinitions();
		columnDefinitions11.Capacity = 3;
		columnDefinitions11.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions11.Add(new ColumnDefinition(new GridLength(6.0, GridUnitType.Pixel)));
		columnDefinitions11.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid45.ColumnDefinitions = columnDefinitions11;
		Controls children98 = grid45.Children;
		TextBox textBox2;
		TextBox textBox = (textBox2 = new TextBox());
		((ISupportInitialize)textBox).BeginInit();
		children98.Add(textBox);
		TextBox textBox4;
		TextBox textBox3 = (textBox4 = textBox2);
		context.PushParent(textBox4);
		TextBox textBox5 = textBox4;
		Grid.SetColumn(textBox5, 0);
		StyledProperty<string?> textProperty6 = TextBox.TextProperty;
		CompiledBindingExtension compiledBindingExtension93 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ERunsRoot_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBox.TextProperty;
		CompiledBindingExtension binding46 = compiledBindingExtension93.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBox5, textProperty6, binding46);
		textBox5.Watermark = "leave empty for the folder beside the executable";
		textBox5.FontSize = 11.0;
		context.PopParent();
		((ISupportInitialize)textBox3).EndInit();
		Controls children99 = grid45.Children;
		Button button9;
		Button button8 = (button9 = new Button());
		((ISupportInitialize)button8).BeginInit();
		children99.Add(button8);
		Grid.SetColumn(button9, 2);
		button9.Classes.Add("ghost");
		button9.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.BrowseRuns), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		button9.Content = "Browse…";
		((ISupportInitialize)button9).EndInit();
		context.PopParent();
		((ISupportInitialize)grid44).EndInit();
		Controls children100 = stackPanel53.Children;
		TextBlock textBlock101;
		TextBlock textBlock100 = (textBlock101 = new TextBlock());
		((ISupportInitialize)textBlock100).BeginInit();
		children100.Add(textBlock100);
		TextBlock textBlock102 = (textBlock16 = textBlock101);
		context.PushParent(textBlock16);
		TextBlock textBlock103 = textBlock16;
		textBlock103.Classes.Add("value-dim");
		textBlock103.FontSize = 11.0;
		textBlock103.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty7 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension94 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EEffectiveRunsRoot_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding47 = compiledBindingExtension94.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock103, textProperty7, binding47);
		context.PopParent();
		((ISupportInitialize)textBlock102).EndInit();
		Controls children101 = stackPanel53.Children;
		TextBlock textBlock105;
		TextBlock textBlock104 = (textBlock105 = new TextBlock());
		((ISupportInitialize)textBlock104).BeginInit();
		children101.Add(textBlock104);
		textBlock105.Classes.Add("label");
		textBlock105.TextWrapping = TextWrapping.Wrap;
		textBlock105.Text = "A changed folder applies to the next run, not the one in progress.";
		((ISupportInitialize)textBlock105).EndInit();
		Controls children102 = stackPanel53.Children;
		Button button11;
		Button button10 = (button11 = new Button());
		((ISupportInitialize)button10).BeginInit();
		children102.Add(button10);
		Button button12 = (button3 = button11);
		context.PushParent(button3);
		Button button13 = button3;
		button13.Classes.Add("ghost");
		button13.HorizontalAlignment = HorizontalAlignment.Right;
		button13.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension95 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EOpenRunsFolderCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding48 = compiledBindingExtension95.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button13, commandProperty2, binding48);
		button13.Content = "Open runs folder";
		context.PopParent();
		((ISupportInitialize)button12).EndInit();
		Controls children103 = stackPanel53.Children;
		TextBlock textBlock107;
		TextBlock textBlock106 = (textBlock107 = new TextBlock());
		((ISupportInitialize)textBlock106).BeginInit();
		children103.Add(textBlock106);
		TextBlock textBlock108 = (textBlock16 = textBlock107);
		context.PushParent(textBlock16);
		TextBlock textBlock109 = textBlock16;
		textBlock109.Classes.Add("warn");
		textBlock109.FontSize = 11.0;
		textBlock109.TextWrapping = TextWrapping.Wrap;
		StyledProperty<bool> isVisibleProperty5 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension96 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EStorageStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = ObjectConverters.IsNotNull
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding49 = compiledBindingExtension96.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock109, isVisibleProperty5, binding49);
		StyledProperty<string?> textProperty8 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension97 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EStorageStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding50 = compiledBindingExtension97.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock109, textProperty8, binding50);
		context.PopParent();
		((ISupportInitialize)textBlock108).EndInit();
		Controls children104 = stackPanel53.Children;
		TextBlock textBlock111;
		TextBlock textBlock110 = (textBlock111 = new TextBlock());
		((ISupportInitialize)textBlock110).BeginInit();
		children104.Add(textBlock110);
		textBlock111.Classes.Add("label");
		textBlock111.Text = "settings file";
		textBlock111.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		((ISupportInitialize)textBlock111).EndInit();
		Controls children105 = stackPanel53.Children;
		TextBlock textBlock113;
		TextBlock textBlock112 = (textBlock113 = new TextBlock());
		((ISupportInitialize)textBlock112).BeginInit();
		children105.Add(textBlock112);
		TextBlock textBlock114 = (textBlock16 = textBlock113);
		context.PushParent(textBlock16);
		TextBlock textBlock115 = textBlock16;
		textBlock115.Classes.Add("value-dim");
		textBlock115.FontSize = 11.0;
		textBlock115.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty9 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension98 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ESettingsFilePath_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding51 = compiledBindingExtension98.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock115, textProperty9, binding51);
		context.PopParent();
		((ISupportInitialize)textBlock114).EndInit();
		Controls children106 = stackPanel53.Children;
		TextBlock textBlock117;
		TextBlock textBlock116 = (textBlock117 = new TextBlock());
		((ISupportInitialize)textBlock116).BeginInit();
		children106.Add(textBlock116);
		textBlock117.Classes.Add("label");
		textBlock117.TextWrapping = TextWrapping.Wrap;
		textBlock117.Text = "Written as changes are made, including the container you last chose. Delete it to start from defaults.";
		((ISupportInitialize)textBlock117).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel52).EndInit();
		context.PopParent();
		((ISupportInitialize)expander28).EndInit();
		Controls children107 = stackPanel5.Children;
		Expander expander31;
		Expander expander30 = (expander31 = new Expander());
		((ISupportInitialize)expander30).BeginInit();
		children107.Add(expander30);
		Expander expander32 = (expander4 = expander31);
		context.PushParent(expander4);
		Expander expander33 = expander4;
		expander33.Classes.Add("card");
		expander33.IsExpanded = true;
		TextBlock textBlock119;
		TextBlock textBlock118 = (textBlock119 = new TextBlock());
		((ISupportInitialize)textBlock118).BeginInit();
		expander33.Header = textBlock118;
		textBlock119.Classes.Add("section");
		textBlock119.Text = "Game Data Database";
		((ISupportInitialize)textBlock119).EndInit();
		StackPanel stackPanel55;
		StackPanel stackPanel54 = (stackPanel55 = new StackPanel());
		((ISupportInitialize)stackPanel54).BeginInit();
		expander33.Content = stackPanel54;
		StackPanel stackPanel56 = (stackPanel4 = stackPanel55);
		context.PushParent(stackPanel4);
		StackPanel stackPanel57 = stackPanel4;
		stackPanel57.Spacing = 8.0;
		Controls children108 = stackPanel57.Children;
		TextBlock textBlock121;
		TextBlock textBlock120 = (textBlock121 = new TextBlock());
		((ISupportInitialize)textBlock120).BeginInit();
		children108.Add(textBlock120);
		textBlock121.Classes.Add("label");
		textBlock121.TextWrapping = TextWrapping.Wrap;
		textBlock121.Text = "What the container the HUD names is looked up in. One ships with the panel and is always used - it is the community Object Containers.csv with the game's own classification appended, which is the column the lookup needs.";
		((ISupportInitialize)textBlock121).EndInit();
		Controls children109 = stackPanel57.Children;
		TextBlock textBlock123;
		TextBlock textBlock122 = (textBlock123 = new TextBlock());
		((ISupportInitialize)textBlock122).BeginInit();
		children109.Add(textBlock122);
		textBlock123.Classes.Add("label");
		textBlock123.Text = "in use";
		((ISupportInitialize)textBlock123).EndInit();
		Controls children110 = stackPanel57.Children;
		TextBlock textBlock125;
		TextBlock textBlock124 = (textBlock125 = new TextBlock());
		((ISupportInitialize)textBlock124).BeginInit();
		children110.Add(textBlock124);
		TextBlock textBlock126 = (textBlock16 = textBlock125);
		context.PushParent(textBlock16);
		TextBlock textBlock127 = textBlock16;
		textBlock127.Classes.Add("value-dim");
		textBlock127.FontSize = 11.0;
		textBlock127.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty10 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension99 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EEffectiveContainerList_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding52 = compiledBindingExtension99.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock127, textProperty10, binding52);
		context.PopParent();
		((ISupportInitialize)textBlock126).EndInit();
		Controls children111 = stackPanel57.Children;
		TextBlock textBlock129;
		TextBlock textBlock128 = (textBlock129 = new TextBlock());
		((ISupportInitialize)textBlock128).BeginInit();
		children111.Add(textBlock128);
		TextBlock textBlock130 = (textBlock16 = textBlock129);
		context.PushParent(textBlock16);
		TextBlock textBlock131 = textBlock16;
		textBlock131.Classes.Add("value");
		textBlock131.FontSize = 11.0;
		textBlock131.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty11 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension100 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ECatalogStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding53 = compiledBindingExtension100.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock131, textProperty11, binding53);
		context.PopParent();
		((ISupportInitialize)textBlock130).EndInit();
		Controls children112 = stackPanel57.Children;
		TextBlock textBlock133;
		TextBlock textBlock132 = (textBlock133 = new TextBlock());
		((ISupportInitialize)textBlock132).BeginInit();
		children112.Add(textBlock132);
		textBlock133.Classes.Add("label");
		textBlock133.Text = "your own files";
		textBlock133.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		((ISupportInitialize)textBlock133).EndInit();
		stackPanel57.Children.Add(new PlaceListFiles());
		Controls children116 = stackPanel57.Children;
		TextBlock textBlock135;
		TextBlock textBlock134 = (textBlock135 = new TextBlock());
		((ISupportInitialize)textBlock134).BeginInit();
		children116.Add(textBlock134);
		textBlock135.Classes.Add("label");
		textBlock135.TextWrapping = TextWrapping.Wrap;
		textBlock135.Text = "Your files are added on top of the list that ships with the app: a place in one of them updates the same place, or adds a new one. If two files have the same place, the lower one wins. Stop and start position reading afterwards to use a change.";
		((ISupportInitialize)textBlock135).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel56).EndInit();
		context.PopParent();
		((ISupportInitialize)expander32).EndInit();
		Controls children117 = stackPanel5.Children;
		TextBlock textBlock137;
		TextBlock textBlock136 = (textBlock137 = new TextBlock());
		((ISupportInitialize)textBlock136).BeginInit();
		children117.Add(textBlock136);
		TextBlock textBlock138 = (textBlock16 = textBlock137);
		context.PushParent(textBlock16);
		TextBlock textBlock139 = textBlock16;
		textBlock139.Classes.Add("bad");
		textBlock139.FontSize = 11.0;
		textBlock139.TextWrapping = TextWrapping.Wrap;
		StyledProperty<bool> isVisibleProperty6 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension102 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = ObjectConverters.IsNotNull
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding55 = compiledBindingExtension102.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock139, isVisibleProperty6, binding55);
		StyledProperty<string?> textProperty13 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension103 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding56 = compiledBindingExtension103.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock139, textProperty13, binding56);
		context.PopParent();
		((ISupportInitialize)textBlock138).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel3).EndInit();
		context.PopParent();
		((ISupportInitialize)pageScroller3).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(SettingsView P_0)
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
