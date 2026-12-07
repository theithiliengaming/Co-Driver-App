using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media.Immutable;
using CompiledAvaloniaXaml;
using Uplink.MapEditor.Views;

namespace Uplink.Panel.Views;

public class MapEditorWindow : Window
{
	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public MapEditorWindow()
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
	private static void _0021XamlIlPopulate(IServiceProvider P_0, MapEditorWindow P_1)
	{
		XamlIlContext.Context<MapEditorWindow> context = new XamlIlContext.Context<MapEditorWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FMapEditorWindow_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/MapEditorWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		StyledProperty<string?> titleProperty = Window.TitleProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EMapEditor_002EMapEditorSession_002CUplink_002EMapEditor_002ETitle_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			StringFormat = "Map - {0}"
		};
		context.ProvideTargetProperty = Window.TitleProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, titleProperty, binding);
		P_1.Width = 920.0;
		P_1.MinWidth = 720.0;
		P_1.Height = 760.0;
		P_1.MinHeight = 460.0;
		P_1.Background = new ImmutableSolidColorBrush(4278851611u);
		P_1.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		MapEditorView mapEditorView2;
		MapEditorView mapEditorView = (mapEditorView2 = new MapEditorView());
		((ISupportInitialize)mapEditorView).BeginInit();
		P_1.Content = mapEditorView;
		((ISupportInitialize)mapEditorView2).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(MapEditorWindow P_0)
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
