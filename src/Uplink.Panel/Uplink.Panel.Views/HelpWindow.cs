using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using CompiledAvaloniaXaml;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public class HelpWindow : Window
{
	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public HelpWindow()
	{
		InitializeComponent();
	}

	private async void CopyReport(object? sender, RoutedEventArgs e)
	{
		if (DataContext is HelpViewModel helpViewModel)
		{
			IClipboard clipboard = Clipboard;
			if (clipboard != null)
			{
				helpViewModel.Refresh();
				await clipboard.SetTextAsync(helpViewModel.Report);
			}
		}
	}

	private void CloseHelp(object? sender, RoutedEventArgs e)
	{
		Close();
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
	private static void _0021XamlIlPopulate(IServiceProvider P_0, HelpWindow P_1)
	{
		XamlIlContext.Context<HelpWindow> context = new XamlIlContext.Context<HelpWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FHelpWindow_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/HelpWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		P_1.Title = "Uplink - help";
		P_1.Width = 460.0;
		P_1.SizeToContent = SizeToContent.Height;
		P_1.CanResize = false;
		P_1.Background = new ImmutableSolidColorBrush(4278851611u);
		P_1.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		StackPanel stackPanel2;
		StackPanel stackPanel = (stackPanel2 = new StackPanel());
		((ISupportInitialize)stackPanel).BeginInit();
		P_1.Content = stackPanel;
		StackPanel stackPanel4;
		StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
		context.PushParent(stackPanel4);
		stackPanel4.Margin = new Thickness(16.0, 16.0, 16.0, 16.0);
		stackPanel4.Spacing = 12.0;
		Controls children = stackPanel4.Children;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		children.Add(textBlock);
		textBlock2.Classes.Add("heading");
		textBlock2.Text = "PATHFINDER";
		textBlock2.FontSize = 13.0;
		((ISupportInitialize)textBlock2).EndInit();
		Controls children2 = stackPanel4.Children;
		Border border2;
		Border border = (border2 = new Border());
		((ISupportInitialize)border).BeginInit();
		children2.Add(border);
		Border border4;
		Border border3 = (border4 = border2);
		context.PushParent(border4);
		border4.Classes.Add("card");
		Grid grid2;
		Grid grid = (grid2 = new Grid());
		((ISupportInitialize)grid).BeginInit();
		border4.Child = grid;
		Grid grid4;
		Grid grid3 = (grid4 = grid2);
		context.PushParent(grid4);
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 2;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(110.0, GridUnitType.Pixel)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid4.ColumnDefinitions = columnDefinitions;
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 4;
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid4.RowDefinitions = rowDefinitions;
		grid4.RowSpacing = 6.0;
		Controls children3 = grid4.Children;
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = new TextBlock());
		((ISupportInitialize)textBlock3).BeginInit();
		children3.Add(textBlock3);
		textBlock4.Classes.Add("label");
		textBlock4.Text = "this panel";
		textBlock4.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock4).EndInit();
		Controls children4 = grid4.Children;
		TextBlock textBlock6;
		TextBlock textBlock5 = (textBlock6 = new TextBlock());
		((ISupportInitialize)textBlock5).BeginInit();
		children4.Add(textBlock5);
		TextBlock textBlock8;
		TextBlock textBlock7 = (textBlock8 = textBlock6);
		context.PushParent(textBlock8);
		TextBlock textBlock9 = textBlock8;
		Grid.SetColumn(textBlock9, 1);
		textBlock9.Classes.Add("value");
		textBlock9.FontSize = 14.0;
		textBlock9.FontWeight = FontWeight.Bold;
		textBlock9.Foreground = new ImmutableSolidColorBrush(4293321950u);
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002EVersion_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock9, textProperty, binding);
		context.PopParent();
		((ISupportInitialize)textBlock7).EndInit();
		Controls children5 = grid4.Children;
		TextBlock textBlock11;
		TextBlock textBlock10 = (textBlock11 = new TextBlock());
		((ISupportInitialize)textBlock10).BeginInit();
		children5.Add(textBlock10);
		Grid.SetRow(textBlock11, 1);
		textBlock11.Classes.Add("label");
		textBlock11.Text = "the Core";
		textBlock11.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock11).EndInit();
		Controls children6 = grid4.Children;
		TextBlock textBlock13;
		TextBlock textBlock12 = (textBlock13 = new TextBlock());
		((ISupportInitialize)textBlock12).BeginInit();
		children6.Add(textBlock12);
		TextBlock textBlock14 = (textBlock8 = textBlock13);
		context.PushParent(textBlock8);
		TextBlock textBlock15 = textBlock8;
		Grid.SetRow(textBlock15, 1);
		Grid.SetColumn(textBlock15, 1);
		textBlock15.Classes.Add("value");
		textBlock15.FontSize = 14.0;
		StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002ECoreVersion_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock15, textProperty2, binding2);
		context.PopParent();
		((ISupportInitialize)textBlock14).EndInit();
		Controls children7 = grid4.Children;
		TextBlock textBlock17;
		TextBlock textBlock16 = (textBlock17 = new TextBlock());
		((ISupportInitialize)textBlock16).BeginInit();
		children7.Add(textBlock16);
		Grid.SetRow(textBlock17, 2);
		textBlock17.Classes.Add("label");
		textBlock17.Text = "companion";
		textBlock17.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock17).EndInit();
		Controls children8 = grid4.Children;
		TextBlock textBlock19;
		TextBlock textBlock18 = (textBlock19 = new TextBlock());
		((ISupportInitialize)textBlock18).BeginInit();
		children8.Add(textBlock18);
		TextBlock textBlock20 = (textBlock8 = textBlock19);
		context.PushParent(textBlock8);
		TextBlock textBlock21 = textBlock8;
		Grid.SetRow(textBlock21, 2);
		Grid.SetColumn(textBlock21, 1);
		textBlock21.Classes.Add("value");
		StyledProperty<string?> textProperty3 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002ECompanion_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock21, textProperty3, binding3);
		context.PopParent();
		((ISupportInitialize)textBlock20).EndInit();
		Controls children9 = grid4.Children;
		TextBlock textBlock23;
		TextBlock textBlock22 = (textBlock23 = new TextBlock());
		((ISupportInitialize)textBlock22).BeginInit();
		children9.Add(textBlock22);
		Grid.SetRow(textBlock23, 3);
		textBlock23.Classes.Add("label");
		textBlock23.Text = "decoder";
		textBlock23.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock23).EndInit();
		Controls children10 = grid4.Children;
		TextBlock textBlock25;
		TextBlock textBlock24 = (textBlock25 = new TextBlock());
		((ISupportInitialize)textBlock24).BeginInit();
		children10.Add(textBlock24);
		TextBlock textBlock26 = (textBlock8 = textBlock25);
		context.PushParent(textBlock8);
		TextBlock textBlock27 = textBlock8;
		Grid.SetRow(textBlock27, 3);
		Grid.SetColumn(textBlock27, 1);
		textBlock27.Classes.Add("value");
		StyledProperty<string?> textProperty4 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002EDecoder_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock27, textProperty4, binding4);
		context.PopParent();
		((ISupportInitialize)textBlock26).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		context.PopParent();
		((ISupportInitialize)border3).EndInit();
		Controls children11 = stackPanel4.Children;
		TextBlock textBlock29;
		TextBlock textBlock28 = (textBlock29 = new TextBlock());
		((ISupportInitialize)textBlock28).BeginInit();
		children11.Add(textBlock28);
		TextBlock textBlock30 = (textBlock8 = textBlock29);
		context.PushParent(textBlock8);
		TextBlock textBlock31 = textBlock8;
		textBlock31.Classes.Add("label");
		textBlock31.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty5 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002EComparison_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock31, textProperty5, binding5);
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Not().Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002EReleasesDiffer_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding6 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock31, isVisibleProperty, binding6);
		context.PopParent();
		((ISupportInitialize)textBlock30).EndInit();
		Controls children12 = stackPanel4.Children;
		TextBlock textBlock33;
		TextBlock textBlock32 = (textBlock33 = new TextBlock());
		((ISupportInitialize)textBlock32).BeginInit();
		children12.Add(textBlock32);
		TextBlock textBlock34 = (textBlock8 = textBlock33);
		context.PushParent(textBlock8);
		TextBlock textBlock35 = textBlock8;
		textBlock35.Classes.Add("warn");
		textBlock35.TextWrapping = TextWrapping.Wrap;
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002EReleasesDiffer_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding7 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock35, isVisibleProperty2, binding7);
		InlineCollection? inlines = textBlock35.Inlines;
		Run run = new Run();
		((ISupportInitialize)run).BeginInit();
		Run run2 = run;
		context.PushParent(run2);
		StyledProperty<string?> textProperty6 = Run.TextProperty;
		CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EHelpViewModel_002CUplink_002EPanel_002EComparison_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Run.TextProperty;
		CompiledBindingExtension binding8 = compiledBindingExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(run2, textProperty6, binding8);
		context.PopParent();
		((ISupportInitialize)run).EndInit();
		inlines.Add(run);
		textBlock35.Inlines.Add(" ");
		InlineCollection? inlines2 = textBlock35.Inlines;
		Run run3 = new Run();
		((ISupportInitialize)run3).BeginInit();
		run3.Text = " - something described for one may not be in the other. Ask the organiser which panel to use.";
		((ISupportInitialize)run3).EndInit();
		inlines2.Add(run3);
		context.PopParent();
		((ISupportInitialize)textBlock34).EndInit();
		Controls children13 = stackPanel4.Children;
		TextBlock textBlock37;
		TextBlock textBlock36 = (textBlock37 = new TextBlock());
		((ISupportInitialize)textBlock36).BeginInit();
		children13.Add(textBlock36);
		textBlock37.Classes.Add("label");
		textBlock37.TextWrapping = TextWrapping.Wrap;
		textBlock37.Text = "Reporting a problem: copy this, and say what you pressed, what you expected and what happened instead.";
		((ISupportInitialize)textBlock37).EndInit();
		Controls children14 = stackPanel4.Children;
		StackPanel stackPanel6;
		StackPanel stackPanel5 = (stackPanel6 = new StackPanel());
		((ISupportInitialize)stackPanel5).BeginInit();
		children14.Add(stackPanel5);
		stackPanel6.Orientation = Orientation.Horizontal;
		stackPanel6.Spacing = 8.0;
		stackPanel6.HorizontalAlignment = HorizontalAlignment.Right;
		Controls children15 = stackPanel6.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children15.Add(button);
		button2.Classes.Add("ghost");
		button2.Content = "Copy";
		button2.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.CopyReport), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		ToolTip.SetTip(button2, "The versions above, as text");
		((ISupportInitialize)button2).EndInit();
		Controls children16 = stackPanel6.Children;
		Button button5;
		Button button4 = (button5 = new Button());
		((ISupportInitialize)button4).BeginInit();
		children16.Add(button4);
		button5.Classes.Add("primary");
		button5.Content = "Close";
		button5.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.CloseHelp), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		((ISupportInitialize)button5).EndInit();
		((ISupportInitialize)stackPanel6).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel3).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(HelpWindow P_0)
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
