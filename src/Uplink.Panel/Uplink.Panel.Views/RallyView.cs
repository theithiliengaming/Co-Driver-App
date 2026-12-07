using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using CompiledAvaloniaXaml;

namespace Uplink.Panel.Views;

public class RallyView : UserControl
{
	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public RallyView()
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
	private static void _0021XamlIlPopulate(IServiceProvider P_0, RallyView P_1)
	{
		XamlIlContext.Context<RallyView> context = new XamlIlContext.Context<RallyView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FRallyView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/RallyView.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		PageScroller pageScroller2;
		PageScroller pageScroller = (pageScroller2 = new PageScroller());
		((ISupportInitialize)pageScroller).BeginInit();
		P_1.Content = pageScroller;
		RallyCardsView rallyCardsView2;
		RallyCardsView rallyCardsView = (rallyCardsView2 = new RallyCardsView());
		((ISupportInitialize)rallyCardsView).BeginInit();
		pageScroller2.Content = rallyCardsView;
		rallyCardsView2.Margin = new Thickness(14.0, 14.0, 14.0, 14.0);
		((ISupportInitialize)rallyCardsView2).EndInit();
		((ISupportInitialize)pageScroller2).EndInit();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(RallyView P_0)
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
