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

public class RunsView : UserControl
{
	[CompilerGenerated]
	private class XamlClosure_10
	{
		public static object Build_1(IServiceProvider P_0)
		{
			XamlIlContext.Context<RunsView> context = CreateContext(P_0);
			context.IntermediateRoot = new Border();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			Border border = (Border)obj;
			context.PushParent(border);
			border.BorderBrush = new ImmutableSolidColorBrush(4278986026u);
			border.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
			border.Padding = new Thickness(0.0, 5.0, 0.0, 5.0);
			Grid grid2;
			Grid grid = (grid2 = new Grid());
			((ISupportInitialize)grid).BeginInit();
			border.Child = grid;
			Grid grid4;
			Grid grid3 = (grid4 = grid2);
			context.PushParent(grid4);
			ColumnDefinitions columnDefinitions = new ColumnDefinitions();
			columnDefinitions.Capacity = 3;
			columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
			columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
			columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
			grid4.ColumnDefinitions = columnDefinitions;
			grid4.ColumnSpacing = 10.0;
			Controls children = grid4.Children;
			StackPanel stackPanel2;
			StackPanel stackPanel = (stackPanel2 = new StackPanel());
			((ISupportInitialize)stackPanel).BeginInit();
			children.Add(stackPanel);
			StackPanel stackPanel4;
			StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
			context.PushParent(stackPanel4);
			StackPanel stackPanel5 = stackPanel4;
			stackPanel5.Spacing = 1.0;
			Controls children2 = stackPanel5.Children;
			TextBlock textBlock2;
			TextBlock textBlock = (textBlock2 = new TextBlock());
			((ISupportInitialize)textBlock).BeginInit();
			children2.Add(textBlock);
			TextBlock textBlock4;
			TextBlock textBlock3 = (textBlock4 = textBlock2);
			context.PushParent(textBlock4);
			TextBlock textBlock5 = textBlock4;
			textBlock5.Classes.Add("value");
			textBlock5.FontSize = 12.5;
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunRow_002CUplink_002EPanel_002ERunId_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock5, textProperty, binding);
			textBlock5.TextTrimming = TextTrimming.CharacterEllipsis;
			context.PopParent();
			((ISupportInitialize)textBlock3).EndInit();
			Controls children3 = stackPanel5.Children;
			TextBlock textBlock7;
			TextBlock textBlock6 = (textBlock7 = new TextBlock());
			((ISupportInitialize)textBlock6).BeginInit();
			children3.Add(textBlock6);
			TextBlock textBlock8 = (textBlock4 = textBlock7);
			context.PushParent(textBlock4);
			TextBlock textBlock9 = textBlock4;
			textBlock9.Classes.Add("label");
			StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunRow_002CUplink_002EPanel_002EKind_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock9, textProperty2, binding2);
			context.PopParent();
			((ISupportInitialize)textBlock8).EndInit();
			context.PopParent();
			((ISupportInitialize)stackPanel3).EndInit();
			Controls children4 = grid4.Children;
			StackPanel stackPanel7;
			StackPanel stackPanel6 = (stackPanel7 = new StackPanel());
			((ISupportInitialize)stackPanel6).BeginInit();
			children4.Add(stackPanel6);
			StackPanel stackPanel8 = (stackPanel4 = stackPanel7);
			context.PushParent(stackPanel4);
			StackPanel stackPanel9 = stackPanel4;
			Grid.SetColumn(stackPanel9, 1);
			stackPanel9.Spacing = 1.0;
			stackPanel9.HorizontalAlignment = HorizontalAlignment.Right;
			Controls children5 = stackPanel9.Children;
			TextBlock textBlock11;
			TextBlock textBlock10 = (textBlock11 = new TextBlock());
			((ISupportInitialize)textBlock10).BeginInit();
			children5.Add(textBlock10);
			TextBlock textBlock12 = (textBlock4 = textBlock11);
			context.PushParent(textBlock4);
			TextBlock textBlock13 = textBlock4;
			textBlock13.Classes.Add("value-dim");
			textBlock13.FontSize = 11.5;
			StyledProperty<string?> textProperty3 = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunRow_002CUplink_002EPanel_002EWhen_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock13, textProperty3, binding3);
			context.PopParent();
			((ISupportInitialize)textBlock12).EndInit();
			Controls children6 = stackPanel9.Children;
			TextBlock textBlock15;
			TextBlock textBlock14 = (textBlock15 = new TextBlock());
			((ISupportInitialize)textBlock14).BeginInit();
			children6.Add(textBlock14);
			TextBlock textBlock16 = (textBlock4 = textBlock15);
			context.PushParent(textBlock4);
			TextBlock textBlock17 = textBlock4;
			textBlock17.Classes.Add("value-dim");
			textBlock17.FontSize = 11.5;
			StyledProperty<string?> textProperty4 = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunRow_002CUplink_002EPanel_002ESize_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding4 = compiledBindingExtension4.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock17, textProperty4, binding4);
			textBlock17.HorizontalAlignment = HorizontalAlignment.Right;
			context.PopParent();
			((ISupportInitialize)textBlock16).EndInit();
			context.PopParent();
			((ISupportInitialize)stackPanel8).EndInit();
			Controls children7 = grid4.Children;
			Button button2;
			Button button = (button2 = new Button());
			((ISupportInitialize)button).BeginInit();
			children7.Add(button);
			Button button4;
			Button button3 = (button4 = button2);
			context.PushParent(button4);
			Grid.SetColumn(button4, 2);
			button4.Classes.Add("ghost");
			button4.Content = "Show";
			button4.VerticalAlignment = VerticalAlignment.Center;
			StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
			CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(UserControl), 0).Property(StyledElement.DataContextProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).TypeCast<ShellViewModel>()
				.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERuns_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
				.Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunsListViewModel_002CUplink_002EPanel_002EShowCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
				.Build());
			context.ProvideTargetProperty = Button.CommandProperty;
			CompiledBindingExtension binding5 = compiledBindingExtension5.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button4, commandProperty, binding5);
			CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension();
			context.ProvideTargetProperty = Button.CommandParameterProperty;
			CompiledBindingExtension compiledBindingExtension7 = compiledBindingExtension6.ProvideValue(context);
			context.ProvideTargetProperty = null;
			XamlDynamicSetters._003C_003EXamlDynamicSetter_8(button4, compiledBindingExtension7);
			context.PopParent();
			((ISupportInitialize)button3).EndInit();
			context.PopParent();
			((ISupportInitialize)grid3).EndInit();
			context.PopParent();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static XamlIlContext.Context<RunsView> CreateContext(IServiceProvider P_0)
		{
			XamlIlContext.Context<RunsView> context = new XamlIlContext.Context<RunsView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FRunsView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/RunsView.axaml");
			if (P_0 != null)
			{
				object service = P_0.GetService(typeof(IRootObjectProvider));
				if (service != null)
				{
					service = ((IRootObjectProvider)service).RootObject;
					context.RootObject = (RunsView)service;
				}
			}
			return context;
		}
	}

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public RunsView()
	{
		InitializeComponent();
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
	private unsafe static void _0021XamlIlPopulate(IServiceProvider P_0, RunsView P_1)
	{
		XamlIlContext.Context<RunsView> context = new XamlIlContext.Context<RunsView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FRunsView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/RunsView.axaml")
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
		border4.Classes.Add("card");
		StackPanel stackPanel7;
		StackPanel stackPanel6 = (stackPanel7 = new StackPanel());
		((ISupportInitialize)stackPanel6).BeginInit();
		border4.Child = stackPanel6;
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
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 3;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid4.ColumnDefinitions = columnDefinitions;
		grid4.ColumnSpacing = 8.0;
		Controls children3 = grid4.Children;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		children3.Add(textBlock);
		textBlock2.Classes.Add("section");
		textBlock2.Text = "RECORDED RUNS";
		textBlock2.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock2).EndInit();
		Controls children4 = grid4.Children;
		ComboBox comboBox2;
		ComboBox comboBox = (comboBox2 = new ComboBox());
		((ISupportInitialize)comboBox).BeginInit();
		children4.Add(comboBox);
		ComboBox comboBox4;
		ComboBox comboBox3 = (comboBox4 = comboBox2);
		context.PushParent(comboBox4);
		Grid.SetColumn(comboBox4, 1);
		StyledProperty<IEnumerable?> itemsSourceProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERuns_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunsListViewModel_002CUplink_002EPanel_002EFilters_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox4, itemsSourceProperty, binding);
		DirectProperty<SelectingItemsControl, int> selectedIndexProperty = SelectingItemsControl.SelectedIndexProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERuns_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunsListViewModel_002CUplink_002EPanel_002EFilter_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedIndexProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox4, selectedIndexProperty, binding2);
		comboBox4.MinWidth = 140.0;
		context.PopParent();
		((ISupportInitialize)comboBox3).EndInit();
		Controls children5 = grid4.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children5.Add(button);
		Button button4;
		Button button3 = (button4 = button2);
		context.PushParent(button4);
		Grid.SetColumn(button4, 2);
		button4.Classes.Add("ghost");
		button4.Content = "Open runs folder";
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERuns_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunsListViewModel_002CUplink_002EPanel_002EOpenFolderCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button4, commandProperty, binding3);
		context.PopParent();
		((ISupportInitialize)button3).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		Controls children6 = stackPanel9.Children;
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = new TextBlock());
		((ISupportInitialize)textBlock3).BeginInit();
		children6.Add(textBlock3);
		TextBlock textBlock6;
		TextBlock textBlock5 = (textBlock6 = textBlock4);
		context.PushParent(textBlock6);
		textBlock6.Classes.Add("label");
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERuns_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunsListViewModel_002CUplink_002EPanel_002ESummary_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock6, textProperty, binding4);
		context.PopParent();
		((ISupportInitialize)textBlock5).EndInit();
		Controls children7 = stackPanel9.Children;
		ItemsControl itemsControl2;
		ItemsControl itemsControl = (itemsControl2 = new ItemsControl());
		((ISupportInitialize)itemsControl).BeginInit();
		children7.Add(itemsControl);
		ItemsControl itemsControl4;
		ItemsControl itemsControl3 = (itemsControl4 = itemsControl2);
		context.PushParent(itemsControl4);
		StyledProperty<IEnumerable?> itemsSourceProperty2 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ERuns_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ERunsListViewModel_002CUplink_002EPanel_002ERows_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(itemsControl4, itemsSourceProperty2, binding5);
		DataTemplate dataTemplate;
		DataTemplate itemTemplate = (dataTemplate = new DataTemplate());
		context.PushParent(dataTemplate);
		dataTemplate.DataType = typeof(RunRow);
		dataTemplate.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_10.Build_1), context);
		context.PopParent();
		itemsControl4.ItemTemplate = itemTemplate;
		context.PopParent();
		((ISupportInitialize)itemsControl3).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel8).EndInit();
		context.PopParent();
		((ISupportInitialize)border3).EndInit();
		Controls children8 = stackPanel5.Children;
		Expander expander2;
		Expander expander = (expander2 = new Expander());
		((ISupportInitialize)expander).BeginInit();
		children8.Add(expander);
		Expander expander4;
		Expander expander3 = (expander4 = expander2);
		context.PushParent(expander4);
		expander4.Classes.Add("card");
		expander4.IsExpanded = false;
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002ECaptureToolsVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding6 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(expander4, isVisibleProperty, binding6);
		TextBlock textBlock8;
		TextBlock textBlock7 = (textBlock8 = new TextBlock());
		((ISupportInitialize)textBlock7).BeginInit();
		expander4.Header = textBlock7;
		textBlock8.Classes.Add("section");
		textBlock8.Text = "CAPTURE TOOLS";
		((ISupportInitialize)textBlock8).EndInit();
		CaptureView captureView2;
		CaptureView captureView = (captureView2 = new CaptureView());
		((ISupportInitialize)captureView).BeginInit();
		expander4.Content = captureView;
		CaptureView captureView4;
		CaptureView captureView3 = (captureView4 = captureView2);
		context.PushParent(captureView4);
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EShellViewModel_002CUplink_002EPanel_002EBoxes_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension8 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_4(captureView4, compiledBindingExtension8);
		context.PopParent();
		((ISupportInitialize)captureView3).EndInit();
		context.PopParent();
		((ISupportInitialize)expander3).EndInit();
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
	private static void _0021XamlIlPopulateTrampoline(RunsView P_0)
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
