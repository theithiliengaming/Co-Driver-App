using System;
using System.CodeDom.Compiler;
using System.Collections;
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
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.Templates;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using CompiledAvaloniaXaml;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public class SetupView : UserControl
{
	[CompilerGenerated]
	private class XamlClosure_11
	{
		public static object Build_1(IServiceProvider P_0)
		{
			XamlIlContext.Context<SetupView> context = CreateContext(P_0);
			context.IntermediateRoot = new Grid();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			Grid grid = (Grid)obj;
			context.PushParent(grid);
			ColumnDefinitions columnDefinitions = new ColumnDefinitions();
			columnDefinitions.Capacity = 2;
			columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
			columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
			grid.ColumnDefinitions = columnDefinitions;
			grid.Margin = new Thickness(0.0, 1.0, 0.0, 1.0);
			Controls children = grid.Children;
			RadioButton radioButton2;
			RadioButton radioButton = (radioButton2 = new RadioButton());
			((ISupportInitialize)radioButton).BeginInit();
			children.Add(radioButton);
			RadioButton radioButton4;
			RadioButton radioButton3 = (radioButton4 = radioButton2);
			context.PushParent(radioButton4);
			Grid.SetColumn(radioButton4, 0);
			radioButton4.IsHitTestVisible = false;
			radioButton4.Margin = new Thickness(0.0, 0.0, 4.0, 0.0);
			radioButton4.VerticalAlignment = VerticalAlignment.Top;
			StyledProperty<bool?> isCheckedProperty = ToggleButton.IsCheckedProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(ListBoxItem), 0).Property(ListBoxItem.IsSelectedProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).Build())
			{
				Mode = BindingMode.OneWay
			};
			context.ProvideTargetProperty = ToggleButton.IsCheckedProperty;
			CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(radioButton4, isCheckedProperty, binding);
			context.PopParent();
			((ISupportInitialize)radioButton3).EndInit();
			Controls children2 = grid.Children;
			StackPanel stackPanel2;
			StackPanel stackPanel = (stackPanel2 = new StackPanel());
			((ISupportInitialize)stackPanel).BeginInit();
			children2.Add(stackPanel);
			StackPanel stackPanel4;
			StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
			context.PushParent(stackPanel4);
			Grid.SetColumn(stackPanel4, 1);
			stackPanel4.Spacing = 1.0;
			Controls children3 = stackPanel4.Children;
			TextBlock textBlock2;
			TextBlock textBlock = (textBlock2 = new TextBlock());
			((ISupportInitialize)textBlock).BeginInit();
			children3.Add(textBlock);
			TextBlock textBlock4;
			TextBlock textBlock3 = (textBlock4 = textBlock2);
			context.PushParent(textBlock4);
			TextBlock textBlock5 = textBlock4;
			textBlock5.Classes.Add("value");
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EModeChoice_002CUplink_002EPanel_002EName_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock5, textProperty, binding2);
			context.PopParent();
			((ISupportInitialize)textBlock3).EndInit();
			Controls children4 = stackPanel4.Children;
			TextBlock textBlock7;
			TextBlock textBlock6 = (textBlock7 = new TextBlock());
			((ISupportInitialize)textBlock6).BeginInit();
			children4.Add(textBlock6);
			TextBlock textBlock8 = (textBlock4 = textBlock7);
			context.PushParent(textBlock4);
			TextBlock textBlock9 = textBlock4;
			textBlock9.Classes.Add("label");
			textBlock9.FontSize = 11.0;
			textBlock9.TextWrapping = TextWrapping.Wrap;
			StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EModeChoice_002CUplink_002EPanel_002EDescription_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock9, textProperty2, binding3);
			context.PopParent();
			((ISupportInitialize)textBlock8).EndInit();
			context.PopParent();
			((ISupportInitialize)stackPanel3).EndInit();
			context.PopParent();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static XamlIlContext.Context<SetupView> CreateContext(IServiceProvider P_0)
		{
			XamlIlContext.Context<SetupView> context = new XamlIlContext.Context<SetupView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FSetupView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/SetupView.axaml");
			if (P_0 != null)
			{
				object service = P_0.GetService(typeof(IRootObjectProvider));
				if (service != null)
				{
					service = ((IRootObjectProvider)service).RootObject;
					context.RootObject = (SetupView)service;
				}
			}
			return context;
		}

		public static object Build_2(IServiceProvider P_0)
		{
			XamlIlContext.Context<SetupView> context = CreateContext(P_0);
			context.IntermediateRoot = new TextBlock();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			TextBlock textBlock = (TextBlock)obj;
			context.PushParent(textBlock);
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ENavigationMapChoice_002CUplink_002EPanel_002EName_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock, textProperty, binding);
			context.PopParent();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}
	}

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public SetupView()
	{
		InitializeComponent();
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
	private unsafe static void _0021XamlIlPopulate(IServiceProvider P_0, SetupView P_1)
	{
		XamlIlContext.Context<SetupView> context = new XamlIlContext.Context<SetupView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FSetupView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/SetupView.axaml")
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
		stackPanel5.Margin = new Thickness(14.0, 14.0, 14.0, 14.0);
		stackPanel5.Spacing = 10.0;
		Controls children = stackPanel5.Children;
		Border border2;
		Border border = (border2 = new Border());
		((ISupportInitialize)border).BeginInit();
		children.Add(border);
		Border border4;
		Border border3 = (border4 = border2);
		context.PushParent(border4);
		Border border5 = border4;
		border5.Classes.Add("card");
		StackPanel stackPanel7;
		StackPanel stackPanel6 = (stackPanel7 = new StackPanel());
		((ISupportInitialize)stackPanel6).BeginInit();
		border5.Child = stackPanel6;
		StackPanel stackPanel8 = (stackPanel4 = stackPanel7);
		context.PushParent(stackPanel4);
		StackPanel stackPanel9 = stackPanel4;
		stackPanel9.Spacing = 0.0;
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
		columnDefinitions.Capacity = 2;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid5.ColumnDefinitions = columnDefinitions;
		grid5.Margin = new Thickness(0.0, 0.0, 0.0, 2.0);
		Controls children3 = grid5.Children;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		children3.Add(textBlock);
		textBlock2.Classes.Add("section");
		textBlock2.Text = "SETUP";
		((ISupportInitialize)textBlock2).EndInit();
		Controls children4 = grid5.Children;
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = new TextBlock());
		((ISupportInitialize)textBlock3).BeginInit();
		children4.Add(textBlock3);
		TextBlock textBlock6;
		TextBlock textBlock5 = (textBlock6 = textBlock4);
		context.PushParent(textBlock6);
		TextBlock textBlock7 = textBlock6;
		Grid.SetColumn(textBlock7, 1);
		textBlock7.Classes.Add("label");
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESetupSummary_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock7, textProperty, binding);
		context.PopParent();
		((ISupportInitialize)textBlock5).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		Controls children5 = stackPanel9.Children;
		Grid grid7;
		Grid grid6 = (grid7 = new Grid());
		((ISupportInitialize)grid6).BeginInit();
		children5.Add(grid6);
		Grid grid8 = (grid4 = grid7);
		context.PushParent(grid4);
		Grid grid9 = grid4;
		grid9.Classes.Add("check");
		ColumnDefinitions columnDefinitions2 = new ColumnDefinitions();
		columnDefinitions2.Capacity = 3;
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(24.0, GridUnitType.Pixel)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid9.ColumnDefinitions = columnDefinitions2;
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 2;
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid9.RowDefinitions = rowDefinitions;
		Controls children6 = grid9.Children;
		Border border7;
		Border border6 = (border7 = new Border());
		((ISupportInitialize)border6).BeginInit();
		children6.Add(border6);
		border7.Classes.Add("checkdot");
		border7.Classes.Add("ok");
		((ISupportInitialize)border7).EndInit();
		Controls children7 = grid9.Children;
		StackPanel stackPanel11;
		StackPanel stackPanel10 = (stackPanel11 = new StackPanel());
		((ISupportInitialize)stackPanel10).BeginInit();
		children7.Add(stackPanel10);
		StackPanel stackPanel12 = (stackPanel4 = stackPanel11);
		context.PushParent(stackPanel4);
		StackPanel stackPanel13 = stackPanel4;
		Grid.SetColumn(stackPanel13, 1);
		stackPanel13.Spacing = 1.0;
		Controls children8 = stackPanel13.Children;
		TextBlock textBlock9;
		TextBlock textBlock8 = (textBlock9 = new TextBlock());
		((ISupportInitialize)textBlock8).BeginInit();
		children8.Add(textBlock8);
		TextBlock textBlock10 = (textBlock6 = textBlock9);
		context.PushParent(textBlock6);
		TextBlock textBlock11 = textBlock6;
		textBlock11.Classes.Add("checktitle");
		StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ESelectedMode_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EModeChoice_002CUplink_002EPanel_002EName_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "Mode: {0}"
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock11, textProperty2, binding2);
		context.PopParent();
		((ISupportInitialize)textBlock10).EndInit();
		Controls children9 = stackPanel13.Children;
		TextBlock textBlock13;
		TextBlock textBlock12 = (textBlock13 = new TextBlock());
		((ISupportInitialize)textBlock12).BeginInit();
		children9.Add(textBlock12);
		TextBlock textBlock14 = (textBlock6 = textBlock13);
		context.PushParent(textBlock6);
		TextBlock textBlock15 = textBlock6;
		textBlock15.Classes.Add("label");
		textBlock15.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty3 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModeDescription_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock15, textProperty3, binding3);
		context.PopParent();
		((ISupportInitialize)textBlock14).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel12).EndInit();
		Controls children10 = grid9.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children10.Add(button);
		Button button4;
		Button button3 = (button4 = button2);
		context.PushParent(button4);
		Button button5 = button4;
		Grid.SetColumn(button5, 2);
		button5.Classes.Add("primary");
		button5.Content = "Change mode…";
		button5.VerticalAlignment = VerticalAlignment.Top;
		button5.Margin = new Thickness(8.0, 6.0, 0.0, 0.0);
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Not().Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModePickerOpen_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button5, isVisibleProperty, binding4);
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EOpenModePickerCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button5, commandProperty, binding5);
		context.PopParent();
		((ISupportInitialize)button3).EndInit();
		Controls children11 = grid9.Children;
		StackPanel stackPanel15;
		StackPanel stackPanel14 = (stackPanel15 = new StackPanel());
		((ISupportInitialize)stackPanel14).BeginInit();
		children11.Add(stackPanel14);
		StackPanel stackPanel16 = (stackPanel4 = stackPanel15);
		context.PushParent(stackPanel4);
		StackPanel stackPanel17 = stackPanel4;
		Grid.SetRow(stackPanel17, 1);
		Grid.SetColumn(stackPanel17, 1);
		Grid.SetColumnSpan(stackPanel17, 2);
		stackPanel17.Spacing = 8.0;
		stackPanel17.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModePickerOpen_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding6 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(stackPanel17, isVisibleProperty2, binding6);
		Controls children12 = stackPanel17.Children;
		ListBox listBox2;
		ListBox listBox = (listBox2 = new ListBox());
		((ISupportInitialize)listBox).BeginInit();
		children12.Add(listBox);
		ListBox listBox4;
		ListBox listBox3 = (listBox4 = listBox2);
		context.PushParent(listBox4);
		StyledProperty<IEnumerable?> itemsSourceProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModes_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding7 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(listBox4, itemsSourceProperty, binding7);
		CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EPendingMode_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension9 = compiledBindingExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(listBox4, compiledBindingExtension9);
		listBox4.Background = new ImmutableSolidColorBrush(16777215u);
		listBox4.BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0);
		listBox4.Padding = new Thickness(0.0, 0.0, 0.0, 0.0);
		DataTemplate dataTemplate;
		DataTemplate itemTemplate = (dataTemplate = new DataTemplate());
		context.PushParent(dataTemplate);
		DataTemplate dataTemplate2 = dataTemplate;
		dataTemplate2.DataType = typeof(ModeChoice);
		dataTemplate2.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_11.Build_1), context);
		context.PopParent();
		listBox4.ItemTemplate = itemTemplate;
		context.PopParent();
		((ISupportInitialize)listBox3).EndInit();
		Controls children13 = stackPanel17.Children;
		TextBlock textBlock17;
		TextBlock textBlock16 = (textBlock17 = new TextBlock());
		((ISupportInitialize)textBlock16).BeginInit();
		children13.Add(textBlock16);
		TextBlock textBlock18 = (textBlock6 = textBlock17);
		context.PushParent(textBlock6);
		TextBlock textBlock19 = textBlock6;
		textBlock19.Classes.Add("warn");
		textBlock19.FontSize = 11.5;
		textBlock19.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty4 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension10 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModeWarning_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding8 = compiledBindingExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock19, textProperty4, binding8);
		StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModeWarning_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = StringConverters.IsNotNullOrEmpty
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding9 = compiledBindingExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock19, isVisibleProperty3, binding9);
		context.PopParent();
		((ISupportInitialize)textBlock18).EndInit();
		Controls children14 = stackPanel17.Children;
		TextBlock textBlock21;
		TextBlock textBlock20 = (textBlock21 = new TextBlock());
		((ISupportInitialize)textBlock20).BeginInit();
		children14.Add(textBlock20);
		TextBlock textBlock22 = (textBlock6 = textBlock21);
		context.PushParent(textBlock6);
		TextBlock textBlock23 = textBlock6;
		textBlock23.Classes.Add("warn");
		textBlock23.FontSize = 11.5;
		StyledProperty<string?> textProperty5 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension12 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModeRefusal_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding10 = compiledBindingExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock23, textProperty5, binding10);
		StyledProperty<bool> isVisibleProperty4 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension13 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EModeRefusal_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = StringConverters.IsNotNullOrEmpty
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding11 = compiledBindingExtension13.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock23, isVisibleProperty4, binding11);
		context.PopParent();
		((ISupportInitialize)textBlock22).EndInit();
		Controls children15 = stackPanel17.Children;
		StackPanel stackPanel19;
		StackPanel stackPanel18 = (stackPanel19 = new StackPanel());
		((ISupportInitialize)stackPanel18).BeginInit();
		children15.Add(stackPanel18);
		StackPanel stackPanel20 = (stackPanel4 = stackPanel19);
		context.PushParent(stackPanel4);
		StackPanel stackPanel21 = stackPanel4;
		stackPanel21.Orientation = Orientation.Horizontal;
		stackPanel21.Spacing = 8.0;
		Controls children16 = stackPanel21.Children;
		Button button7;
		Button button6 = (button7 = new Button());
		((ISupportInitialize)button6).BeginInit();
		children16.Add(button6);
		Button button8 = (button4 = button7);
		context.PushParent(button4);
		Button button9 = button4;
		button9.Classes.Add("primary");
		button9.Content = "Use this mode";
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension14 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002EUseModeCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding12 = compiledBindingExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button9, commandProperty2, binding12);
		context.PopParent();
		((ISupportInitialize)button8).EndInit();
		Controls children17 = stackPanel21.Children;
		Button button11;
		Button button10 = (button11 = new Button());
		((ISupportInitialize)button10).BeginInit();
		children17.Add(button10);
		Button button12 = (button4 = button11);
		context.PushParent(button4);
		Button button13 = button4;
		button13.Classes.Add("ghost");
		button13.Content = "Cancel";
		StyledProperty<ICommand?> commandProperty3 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension15 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ECloseModePickerCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding13 = compiledBindingExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button13, commandProperty3, binding13);
		context.PopParent();
		((ISupportInitialize)button12).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel20).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel16).EndInit();
		context.PopParent();
		((ISupportInitialize)grid8).EndInit();
		Controls children18 = stackPanel9.Children;
		Grid grid11;
		Grid grid10 = (grid11 = new Grid());
		((ISupportInitialize)grid10).BeginInit();
		children18.Add(grid10);
		Grid grid12 = (grid4 = grid11);
		context.PushParent(grid4);
		Grid grid13 = grid4;
		grid13.Classes.Add("check");
		ColumnDefinitions columnDefinitions3 = new ColumnDefinitions();
		columnDefinitions3.Capacity = 3;
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(24.0, GridUnitType.Pixel)));
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid13.ColumnDefinitions = columnDefinitions3;
		Controls children19 = grid13.Children;
		Avalonia.Controls.Panel panel2;
		Avalonia.Controls.Panel panel = (panel2 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel).BeginInit();
		children19.Add(panel);
		Avalonia.Controls.Panel panel4;
		Avalonia.Controls.Panel panel3 = (panel4 = panel2);
		context.PushParent(panel4);
		Avalonia.Controls.Panel panel5 = panel4;
		Controls children20 = panel5.Children;
		Border border9;
		Border border8 = (border9 = new Border());
		((ISupportInitialize)border8).BeginInit();
		children20.Add(border8);
		border9.Classes.Add("checkdot");
		border9.Classes.Add("bad");
		((ISupportInitialize)border9).EndInit();
		Controls children21 = panel5.Children;
		Border border11;
		Border border10 = (border11 = new Border());
		((ISupportInitialize)border10).BeginInit();
		children21.Add(border10);
		Border border12 = (border4 = border11);
		context.PushParent(border4);
		Border border13 = border4;
		border13.Classes.Add("checkdot");
		border13.Classes.Add("ok");
		StyledProperty<bool> isVisibleProperty5 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension16 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EGamePresent_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding14 = compiledBindingExtension16.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border13, isVisibleProperty5, binding14);
		context.PopParent();
		((ISupportInitialize)border12).EndInit();
		context.PopParent();
		((ISupportInitialize)panel3).EndInit();
		Controls children22 = grid13.Children;
		StackPanel stackPanel23;
		StackPanel stackPanel22 = (stackPanel23 = new StackPanel());
		((ISupportInitialize)stackPanel22).BeginInit();
		children22.Add(stackPanel22);
		StackPanel stackPanel24 = (stackPanel4 = stackPanel23);
		context.PushParent(stackPanel4);
		StackPanel stackPanel25 = stackPanel4;
		Grid.SetColumn(stackPanel25, 1);
		stackPanel25.Spacing = 1.0;
		Controls children23 = stackPanel25.Children;
		TextBlock textBlock25;
		TextBlock textBlock24 = (textBlock25 = new TextBlock());
		((ISupportInitialize)textBlock24).BeginInit();
		children23.Add(textBlock24);
		textBlock25.Classes.Add("checktitle");
		textBlock25.Text = "Star Citizen is running";
		((ISupportInitialize)textBlock25).EndInit();
		Controls children24 = stackPanel25.Children;
		TextBlock textBlock27;
		TextBlock textBlock26 = (textBlock27 = new TextBlock());
		((ISupportInitialize)textBlock26).BeginInit();
		children24.Add(textBlock26);
		TextBlock textBlock28 = (textBlock6 = textBlock27);
		context.PushParent(textBlock6);
		TextBlock textBlock29 = textBlock6;
		textBlock29.Classes.Add("label");
		textBlock29.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty6 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension17 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EGameStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding15 = compiledBindingExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock29, textProperty6, binding15);
		context.PopParent();
		((ISupportInitialize)textBlock28).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel24).EndInit();
		context.PopParent();
		((ISupportInitialize)grid12).EndInit();
		Controls children25 = stackPanel9.Children;
		Grid grid15;
		Grid grid14 = (grid15 = new Grid());
		((ISupportInitialize)grid14).BeginInit();
		children25.Add(grid14);
		Grid grid16 = (grid4 = grid15);
		context.PushParent(grid4);
		Grid grid17 = grid4;
		grid17.Classes.Add("check");
		ColumnDefinitions columnDefinitions4 = new ColumnDefinitions();
		columnDefinitions4.Capacity = 3;
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(24.0, GridUnitType.Pixel)));
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid17.ColumnDefinitions = columnDefinitions4;
		Controls children26 = grid17.Children;
		Avalonia.Controls.Panel panel7;
		Avalonia.Controls.Panel panel6 = (panel7 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel6).BeginInit();
		children26.Add(panel6);
		Avalonia.Controls.Panel panel8 = (panel4 = panel7);
		context.PushParent(panel4);
		Avalonia.Controls.Panel panel9 = panel4;
		Controls children27 = panel9.Children;
		Border border15;
		Border border14 = (border15 = new Border());
		((ISupportInitialize)border14).BeginInit();
		children27.Add(border14);
		border15.Classes.Add("checkdot");
		((ISupportInitialize)border15).EndInit();
		Controls children28 = panel9.Children;
		Border border17;
		Border border16 = (border17 = new Border());
		((ISupportInitialize)border16).BeginInit();
		children28.Add(border16);
		Border border18 = (border4 = border17);
		context.PushParent(border4);
		Border border19 = border4;
		border19.Classes.Add("checkdot");
		border19.Classes.Add("ok");
		StyledProperty<bool> isVisibleProperty6 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension18 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EIsEngineRunning_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding16 = compiledBindingExtension18.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border19, isVisibleProperty6, binding16);
		context.PopParent();
		((ISupportInitialize)border18).EndInit();
		Controls children29 = panel9.Children;
		Border border21;
		Border border20 = (border21 = new Border());
		((ISupportInitialize)border20).BeginInit();
		children29.Add(border20);
		Border border22 = (border4 = border21);
		context.PushParent(border4);
		Border border23 = border4;
		border23.Classes.Add("checkdot");
		border23.Classes.Add("bad");
		StyledProperty<bool> isVisibleProperty7 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension19 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EEngineFailed_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding17 = compiledBindingExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border23, isVisibleProperty7, binding17);
		context.PopParent();
		((ISupportInitialize)border22).EndInit();
		context.PopParent();
		((ISupportInitialize)panel8).EndInit();
		Controls children30 = grid17.Children;
		StackPanel stackPanel27;
		StackPanel stackPanel26 = (stackPanel27 = new StackPanel());
		((ISupportInitialize)stackPanel26).BeginInit();
		children30.Add(stackPanel26);
		Grid.SetColumn(stackPanel27, 1);
		stackPanel27.Spacing = 1.0;
		Controls children31 = stackPanel27.Children;
		TextBlock textBlock31;
		TextBlock textBlock30 = (textBlock31 = new TextBlock());
		((ISupportInitialize)textBlock30).BeginInit();
		children31.Add(textBlock30);
		textBlock31.Classes.Add("checktitle");
		textBlock31.Text = "The debug text is on, and the panel knows where it is";
		((ISupportInitialize)textBlock31).EndInit();
		Controls children32 = stackPanel27.Children;
		TextBlock textBlock33;
		TextBlock textBlock32 = (textBlock33 = new TextBlock());
		((ISupportInitialize)textBlock32).BeginInit();
		children32.Add(textBlock32);
		textBlock33.Classes.Add("label");
		textBlock33.TextWrapping = TextWrapping.Wrap;
		textBlock33.Text = "Type r_DisplayInfo 3 in the game console, windowed or borderless. The panel looks for the text on the first start and keeps the box; look again after changing the resolution.";
		((ISupportInitialize)textBlock33).EndInit();
		((ISupportInitialize)stackPanel27).EndInit();
		Controls children33 = grid17.Children;
		Button button15;
		Button button14 = (button15 = new Button());
		((ISupportInitialize)button14).BeginInit();
		children33.Add(button14);
		Grid.SetColumn(button15, 2);
		button15.Classes.Add("ghost");
		button15.Content = "Find it…";
		button15.VerticalAlignment = VerticalAlignment.Top;
		button15.Margin = new Thickness(8.0, 6.0, 0.0, 0.0);
		button15.AddHandler((RoutedEvent)Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.OpenCaptureArea), RoutingStrategies.Direct | RoutingStrategies.Bubble, false);
		ToolTip.SetTip(button15, "Find the debug text, or fine-tune its box");
		((ISupportInitialize)button15).EndInit();
		context.PopParent();
		((ISupportInitialize)grid16).EndInit();
		Controls children34 = stackPanel9.Children;
		Grid grid19;
		Grid grid18 = (grid19 = new Grid());
		((ISupportInitialize)grid18).BeginInit();
		children34.Add(grid18);
		Grid grid20 = (grid4 = grid19);
		context.PushParent(grid4);
		Grid grid21 = grid4;
		grid21.Classes.Add("check");
		ColumnDefinitions columnDefinitions5 = new ColumnDefinitions();
		columnDefinitions5.Capacity = 3;
		columnDefinitions5.Add(new ColumnDefinition(new GridLength(24.0, GridUnitType.Pixel)));
		columnDefinitions5.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions5.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid21.ColumnDefinitions = columnDefinitions5;
		Controls children35 = grid21.Children;
		Avalonia.Controls.Panel panel11;
		Avalonia.Controls.Panel panel10 = (panel11 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel10).BeginInit();
		children35.Add(panel10);
		Avalonia.Controls.Panel panel12 = (panel4 = panel11);
		context.PushParent(panel4);
		Avalonia.Controls.Panel panel13 = panel4;
		Controls children36 = panel13.Children;
		Border border25;
		Border border24 = (border25 = new Border());
		((ISupportInitialize)border24).BeginInit();
		children36.Add(border24);
		border25.Classes.Add("checkdot");
		((ISupportInitialize)border25).EndInit();
		Controls children37 = panel13.Children;
		Border border27;
		Border border26 = (border27 = new Border());
		((ISupportInitialize)border26).BeginInit();
		children37.Add(border26);
		Border border28 = (border4 = border27);
		context.PushParent(border4);
		Border border29 = border4;
		border29.Classes.Add("checkdot");
		border29.Classes.Add("ok");
		StyledProperty<bool> isVisibleProperty8 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension20 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ENavigationOn_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding18 = compiledBindingExtension20.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border29, isVisibleProperty8, binding18);
		context.PopParent();
		((ISupportInitialize)border28).EndInit();
		context.PopParent();
		((ISupportInitialize)panel12).EndInit();
		Controls children38 = grid21.Children;
		StackPanel stackPanel29;
		StackPanel stackPanel28 = (stackPanel29 = new StackPanel());
		((ISupportInitialize)stackPanel28).BeginInit();
		children38.Add(stackPanel28);
		Grid.SetColumn(stackPanel29, 1);
		stackPanel29.Spacing = 1.0;
		Controls children39 = stackPanel29.Children;
		TextBlock textBlock35;
		TextBlock textBlock34 = (textBlock35 = new TextBlock());
		((ISupportInitialize)textBlock34).BeginInit();
		children39.Add(textBlock34);
		textBlock35.Classes.Add("checktitle");
		textBlock35.Text = "Map";
		((ISupportInitialize)textBlock35).EndInit();
		Controls children40 = stackPanel29.Children;
		TextBlock textBlock37;
		TextBlock textBlock36 = (textBlock37 = new TextBlock());
		((ISupportInitialize)textBlock36).BeginInit();
		children40.Add(textBlock36);
		textBlock37.Classes.Add("label");
		textBlock37.TextWrapping = TextWrapping.Wrap;
		textBlock37.Text = "Navigation steers to its places. A Core's race brings its own map, which wins.";
		((ISupportInitialize)textBlock37).EndInit();
		((ISupportInitialize)stackPanel29).EndInit();
		Controls children41 = grid21.Children;
		ComboBox comboBox2;
		ComboBox comboBox = (comboBox2 = new ComboBox());
		((ISupportInitialize)comboBox).BeginInit();
		children41.Add(comboBox);
		ComboBox comboBox4;
		ComboBox comboBox3 = (comboBox4 = comboBox2);
		context.PushParent(comboBox4);
		Grid.SetColumn(comboBox4, 2);
		comboBox4.MinWidth = 200.0;
		comboBox4.VerticalAlignment = VerticalAlignment.Top;
		comboBox4.Margin = new Thickness(8.0, 6.0, 0.0, 0.0);
		StyledProperty<IEnumerable?> itemsSourceProperty2 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension21 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ENavigationMaps_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding19 = compiledBindingExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox4, itemsSourceProperty2, binding19);
		CompiledBindingExtension compiledBindingExtension22 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ESettingsViewModel_002CUplink_002EPanel_002ESelectedNavigationMap_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension23 = compiledBindingExtension22.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox4, compiledBindingExtension23);
		comboBox4.PlaceholderText = "choose a map";
		DataTemplate itemTemplate2 = (dataTemplate = new DataTemplate());
		context.PushParent(dataTemplate);
		DataTemplate dataTemplate3 = dataTemplate;
		dataTemplate3.DataType = typeof(NavigationMapChoice);
		dataTemplate3.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_11.Build_2), context);
		context.PopParent();
		comboBox4.ItemTemplate = itemTemplate2;
		context.PopParent();
		((ISupportInitialize)comboBox3).EndInit();
		context.PopParent();
		((ISupportInitialize)grid20).EndInit();
		Controls children42 = stackPanel9.Children;
		Grid grid23;
		Grid grid22 = (grid23 = new Grid());
		((ISupportInitialize)grid22).BeginInit();
		children42.Add(grid22);
		Grid grid24 = (grid4 = grid23);
		context.PushParent(grid4);
		Grid grid25 = grid4;
		grid25.Classes.Add("check");
		ColumnDefinitions columnDefinitions6 = new ColumnDefinitions();
		columnDefinitions6.Capacity = 3;
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(24.0, GridUnitType.Pixel)));
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions6.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid25.ColumnDefinitions = columnDefinitions6;
		StyledProperty<bool> isVisibleProperty9 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension24 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECoreVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding20 = compiledBindingExtension24.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(grid25, isVisibleProperty9, binding20);
		Controls children43 = grid25.Children;
		Avalonia.Controls.Panel panel15;
		Avalonia.Controls.Panel panel14 = (panel15 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel14).BeginInit();
		children43.Add(panel14);
		Avalonia.Controls.Panel panel16 = (panel4 = panel15);
		context.PushParent(panel4);
		Avalonia.Controls.Panel panel17 = panel4;
		Controls children44 = panel17.Children;
		Border border31;
		Border border30 = (border31 = new Border());
		((ISupportInitialize)border30).BeginInit();
		children44.Add(border30);
		border31.Classes.Add("checkdot");
		border31.Classes.Add("wait");
		((ISupportInitialize)border31).EndInit();
		Controls children45 = panel17.Children;
		Border border33;
		Border border32 = (border33 = new Border());
		((ISupportInitialize)border32).BeginInit();
		children45.Add(border32);
		Border border34 = (border4 = border33);
		context.PushParent(border4);
		Border border35 = border4;
		border35.Classes.Add("checkdot");
		border35.Classes.Add("ok");
		StyledProperty<bool> isVisibleProperty10 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension25 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002EIsConnected_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding21 = compiledBindingExtension25.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border35, isVisibleProperty10, binding21);
		context.PopParent();
		((ISupportInitialize)border34).EndInit();
		Controls children46 = panel17.Children;
		Border border37;
		Border border36 = (border37 = new Border());
		((ISupportInitialize)border36).BeginInit();
		children46.Add(border36);
		Border border38 = (border4 = border37);
		context.PushParent(border4);
		Border border39 = border4;
		border39.Classes.Add("checkdot");
		border39.Classes.Add("bad");
		StyledProperty<bool> isVisibleProperty11 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension26 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002EIsRejected_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding22 = compiledBindingExtension26.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border39, isVisibleProperty11, binding22);
		context.PopParent();
		((ISupportInitialize)border38).EndInit();
		context.PopParent();
		((ISupportInitialize)panel16).EndInit();
		Controls children47 = grid25.Children;
		StackPanel stackPanel31;
		StackPanel stackPanel30 = (stackPanel31 = new StackPanel());
		((ISupportInitialize)stackPanel30).BeginInit();
		children47.Add(stackPanel30);
		StackPanel stackPanel32 = (stackPanel4 = stackPanel31);
		context.PushParent(stackPanel4);
		StackPanel stackPanel33 = stackPanel4;
		Grid.SetColumn(stackPanel33, 1);
		stackPanel33.Spacing = 1.0;
		Controls children48 = stackPanel33.Children;
		TextBlock textBlock39;
		TextBlock textBlock38 = (textBlock39 = new TextBlock());
		((ISupportInitialize)textBlock38).BeginInit();
		children48.Add(textBlock38);
		textBlock39.Classes.Add("checktitle");
		textBlock39.Text = "Connection to the Core";
		((ISupportInitialize)textBlock39).EndInit();
		Controls children49 = stackPanel33.Children;
		TextBlock textBlock41;
		TextBlock textBlock40 = (textBlock41 = new TextBlock());
		((ISupportInitialize)textBlock40).BeginInit();
		children49.Add(textBlock40);
		TextBlock textBlock42 = (textBlock6 = textBlock41);
		context.PushParent(textBlock6);
		TextBlock textBlock43 = textBlock6;
		textBlock43.Classes.Add("label");
		textBlock43.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty7 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension27 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECoreLinkViewModel_002CUplink_002EPanel_002ELinkText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding23 = compiledBindingExtension27.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock43, textProperty7, binding23);
		context.PopParent();
		((ISupportInitialize)textBlock42).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel32).EndInit();
		context.PopParent();
		((ISupportInitialize)grid24).EndInit();
		Controls children50 = stackPanel9.Children;
		Grid grid27;
		Grid grid26 = (grid27 = new Grid());
		((ISupportInitialize)grid26).BeginInit();
		children50.Add(grid26);
		Grid grid28 = (grid4 = grid27);
		context.PushParent(grid4);
		Grid grid29 = grid4;
		grid29.Classes.Add("check");
		ColumnDefinitions columnDefinitions7 = new ColumnDefinitions();
		columnDefinitions7.Capacity = 3;
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(24.0, GridUnitType.Pixel)));
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions7.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid29.ColumnDefinitions = columnDefinitions7;
		Controls children51 = grid29.Children;
		Avalonia.Controls.Panel panel19;
		Avalonia.Controls.Panel panel18 = (panel19 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel18).BeginInit();
		children51.Add(panel18);
		Avalonia.Controls.Panel panel20 = (panel4 = panel19);
		context.PushParent(panel4);
		Avalonia.Controls.Panel panel21 = panel4;
		Controls children52 = panel21.Children;
		Border border41;
		Border border40 = (border41 = new Border());
		((ISupportInitialize)border40).BeginInit();
		children52.Add(border40);
		border41.Classes.Add("checkdot");
		((ISupportInitialize)border41).EndInit();
		Controls children53 = panel21.Children;
		Border border43;
		Border border42 = (border43 = new Border());
		((ISupportInitialize)border42).BeginInit();
		children53.Add(border42);
		Border border44 = (border4 = border43);
		context.PushParent(border4);
		Border border45 = border4;
		border45.Classes.Add("checkdot");
		border45.Classes.Add("ok");
		StyledProperty<bool> isVisibleProperty12 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension28 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EControl_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EControlViewModel_002CUplink_002EPanel_002EIsEngineRunning_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding24 = compiledBindingExtension28.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border45, isVisibleProperty12, binding24);
		context.PopParent();
		((ISupportInitialize)border44).EndInit();
		context.PopParent();
		((ISupportInitialize)panel20).EndInit();
		Controls children54 = grid29.Children;
		StackPanel stackPanel35;
		StackPanel stackPanel34 = (stackPanel35 = new StackPanel());
		((ISupportInitialize)stackPanel34).BeginInit();
		children54.Add(stackPanel34);
		StackPanel stackPanel36 = (stackPanel4 = stackPanel35);
		context.PushParent(stackPanel4);
		StackPanel stackPanel37 = stackPanel4;
		Grid.SetColumn(stackPanel37, 1);
		stackPanel37.Spacing = 1.0;
		Controls children55 = stackPanel37.Children;
		TextBlock textBlock45;
		TextBlock textBlock44 = (textBlock45 = new TextBlock());
		((ISupportInitialize)textBlock44).BeginInit();
		children55.Add(textBlock44);
		textBlock45.Classes.Add("checktitle");
		textBlock45.Text = "Test it";
		((ISupportInitialize)textBlock45).EndInit();
		Controls children56 = stackPanel37.Children;
		TextBlock textBlock47;
		TextBlock textBlock46 = (textBlock47 = new TextBlock());
		((ISupportInitialize)textBlock46).BeginInit();
		children56.Add(textBlock46);
		TextBlock textBlock48 = (textBlock6 = textBlock47);
		context.PushParent(textBlock6);
		TextBlock textBlock49 = textBlock6;
		textBlock49.Classes.Add("label");
		textBlock49.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty8 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension29 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ESetupTestHint_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding25 = compiledBindingExtension29.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock49, textProperty8, binding25);
		context.PopParent();
		((ISupportInitialize)textBlock48).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel36).EndInit();
		Controls children57 = grid29.Children;
		Button button17;
		Button button16 = (button17 = new Button());
		((ISupportInitialize)button16).BeginInit();
		children57.Add(button16);
		Button button18 = (button4 = button17);
		context.PushParent(button4);
		Button button19 = button4;
		Grid.SetColumn(button19, 2);
		button19.Classes.Add("ghost");
		button19.Content = "Start / stop OCR";
		button19.VerticalAlignment = VerticalAlignment.Top;
		button19.Margin = new Thickness(8.0, 6.0, 0.0, 0.0);
		StyledProperty<ICommand?> commandProperty4 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension30 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ETestOcrCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding26 = compiledBindingExtension30.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button19, commandProperty4, binding26);
		context.PopParent();
		((ISupportInitialize)button18).EndInit();
		context.PopParent();
		((ISupportInitialize)grid28).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel8).EndInit();
		context.PopParent();
		((ISupportInitialize)border3).EndInit();
		Controls children58 = stackPanel5.Children;
		CoreSettingsView coreSettingsView2;
		CoreSettingsView coreSettingsView = (coreSettingsView2 = new CoreSettingsView());
		((ISupportInitialize)coreSettingsView).BeginInit();
		children58.Add(coreSettingsView);
		CoreSettingsView coreSettingsView4;
		CoreSettingsView coreSettingsView3 = (coreSettingsView4 = coreSettingsView2);
		context.PushParent(coreSettingsView4);
		CompiledBindingExtension compiledBindingExtension31 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension32 = compiledBindingExtension31.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(coreSettingsView4, compiledBindingExtension32);
		StyledProperty<bool> isVisibleProperty13 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension33 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Window), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
			.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECoreVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
			.Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding27 = compiledBindingExtension33.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(coreSettingsView4, isVisibleProperty13, binding27);
		context.PopParent();
		((ISupportInitialize)coreSettingsView3).EndInit();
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
	private static void _0021XamlIlPopulateTrampoline(SetupView P_0)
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
