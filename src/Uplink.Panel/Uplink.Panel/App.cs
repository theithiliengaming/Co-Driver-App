using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Templates;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using CompiledAvaloniaXaml;
using Uplink.Capture;
using Uplink.MapEditor;
using Uplink.Panel.ViewModels;
using Uplink.Panel.Views;
using Uplink.Recording;

namespace Uplink.Panel;

public class App : Application
{
	[CompilerGenerated]
	private class XamlClosure_1
	{
		public static object Build_1(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static XamlIlContext.Context<App> CreateContext(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = new XamlIlContext.Context<App>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FApp_002Eaxaml.Singleton }, "avares://Uplink.Panel/App.axaml");
			if (P_0 != null)
			{
				object service = P_0.GetService(typeof(IRootObjectProvider));
				if (service != null)
				{
					service = ((IRootObjectProvider)service).RootObject;
					context.RootObject = (App)service;
				}
			}
			return context;
		}

		public static object Build_2(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4291216313u)
			};
		}

		public static object Build_3(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4287663232u)
			};
		}

		public static object Build_4(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4280517006u)
			};
		}

		public static object Build_5(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279980636u)
			};
		}

		public static object Build_6(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_7(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_8(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_9(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278720282u)
			};
		}

		public static object Build_10(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278852896u)
			};
		}

		public static object Build_11(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278720282u)
			};
		}

		public static object Build_12(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279980636u)
			};
		}

		public static object Build_13(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4280517006u)
			};
		}

		public static object Build_14(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4284277222u)
			};
		}

		public static object Build_15(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4284899928u)
			};
		}

		public static object Build_16(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4284899928u)
			};
		}

		public static object Build_17(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4284899928u)
			};
		}

		public static object Build_18(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_19(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_20(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_21(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4284899928u)
			};
		}

		public static object Build_22(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278720282u)
			};
		}

		public static object Build_23(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278852896u)
			};
		}

		public static object Build_24(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278852896u)
			};
		}

		public static object Build_25(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278720282u)
			};
		}

		public static object Build_26(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279980636u)
			};
		}

		public static object Build_27(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4280517006u)
			};
		}

		public static object Build_28(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4280517006u)
			};
		}

		public static object Build_29(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4287663232u)
			};
		}

		public static object Build_30(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279980636u)
			};
		}

		public static object Build_31(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_32(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4294967295u)
			};
		}

		public static object Build_33(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_34(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279050532u)
			};
		}

		public static object Build_35(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279380783u)
			};
		}

		public static object Build_36(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279380783u)
			};
		}

		public static object Build_37(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4280517006u)
			};
		}

		public static object Build_38(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_39(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_40(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4287663232u)
			};
		}

		public static object Build_41(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4291216313u)
			};
		}

		public static object Build_42(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4291216313u)
			};
		}

		public static object Build_43(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278886837u)
			};
		}

		public static object Build_44(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_45(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_46(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_47(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_48(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_49(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4294967295u)
			};
		}

		public static object Build_50(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4294967295u)
			};
		}

		public static object Build_51(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4294967295u)
			};
		}

		public static object Build_52(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_53(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_54(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_55(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_56(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_57(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_58(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4280517006u)
			};
		}

		public static object Build_59(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_60(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_61(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279050532u)
			};
		}

		public static object Build_62(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279380783u)
			};
		}

		public static object Build_63(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4279380783u)
			};
		}

		public static object Build_64(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278886837u)
			};
		}

		public static object Build_65(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_66(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4278432969u)
			};
		}

		public static object Build_67(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4294967295u)
			};
		}

		public static object Build_68(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_69(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_70(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_71(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SolidColorBrush
			{
				Color = UiTheme.ColorOf(4293321950u)
			};
		}

		public static object Build_72(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			context.IntermediateRoot = new Track();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			((StyledElement)obj).Name = "track";
			object element = obj;
			context.AvaloniaNameScope.Register("track", element);
			((AvaloniaObject)obj).SetValue(Track.OrientationProperty, Orientation.Vertical, BindingPriority.Template);
			((AvaloniaObject)obj).SetValue(Track.IsDirectionReversedProperty, true, BindingPriority.Template);
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.MinimumProperty, new TemplateBinding(RangeBase.MinimumProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.MaximumProperty, new TemplateBinding(RangeBase.MaximumProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.ValueProperty, new TemplateBinding(RangeBase.ValueProperty)
			{
				Mode = BindingMode.TwoWay
			}.ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.ViewportSizeProperty, new TemplateBinding(ScrollBar.ViewportSizeProperty).ProvideValue());
			Thumb thumb2;
			Thumb thumb = (thumb2 = new Thumb());
			((ISupportInitialize)thumb).BeginInit();
			((Track)obj).Thumb = thumb;
			thumb2.Classes.Add("pfthumb");
			((ISupportInitialize)thumb2).EndInit();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_73(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			context.IntermediateRoot = new Track();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			((StyledElement)obj).Name = "track";
			object element = obj;
			context.AvaloniaNameScope.Register("track", element);
			((AvaloniaObject)obj).SetValue(Track.OrientationProperty, Orientation.Horizontal, BindingPriority.Template);
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.MinimumProperty, new TemplateBinding(RangeBase.MinimumProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.MaximumProperty, new TemplateBinding(RangeBase.MaximumProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.ValueProperty, new TemplateBinding(RangeBase.ValueProperty)
			{
				Mode = BindingMode.TwoWay
			}.ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Track.ViewportSizeProperty, new TemplateBinding(ScrollBar.ViewportSizeProperty).ProvideValue());
			Thumb thumb2;
			Thumb thumb = (thumb2 = new Thumb());
			((ISupportInitialize)thumb).BeginInit();
			((Track)obj).Thumb = thumb;
			thumb2.Classes.Add("pfthumb");
			((ISupportInitialize)thumb2).EndInit();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_74(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			context.IntermediateRoot = new Border();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Border.BackgroundProperty, new TemplateBinding(TemplatedControl.BackgroundProperty).ProvideValue());
			((AvaloniaObject)obj).SetValue(Border.CornerRadiusProperty, new CornerRadius(4.0, 4.0, 4.0, 4.0), BindingPriority.Template);
			((AvaloniaObject)obj).SetValue(Layoutable.MarginProperty, new Thickness(2.0, 2.0, 2.0, 2.0), BindingPriority.Template);
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_75(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			context.IntermediateRoot = new Border();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Border.BackgroundProperty, new TemplateBinding(TemplatedControl.BackgroundProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Border.BorderBrushProperty, new TemplateBinding(TemplatedControl.BorderBrushProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Border.BorderThicknessProperty, new TemplateBinding(TemplatedControl.BorderThicknessProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Border.CornerRadiusProperty, new TemplateBinding(TemplatedControl.CornerRadiusProperty).ProvideValue());
			DockPanel dockPanel2;
			DockPanel dockPanel = (dockPanel2 = new DockPanel());
			((ISupportInitialize)dockPanel).BeginInit();
			((Decorator)obj).Child = dockPanel;
			Controls children = dockPanel2.Children;
			ToggleButton toggleButton2;
			ToggleButton toggleButton = (toggleButton2 = new ToggleButton());
			((ISupportInitialize)toggleButton).BeginInit();
			children.Add(toggleButton);
			toggleButton2.Name = "ExpanderHeader";
			object element = toggleButton2;
			context.AvaloniaNameScope.Register("ExpanderHeader", element);
			toggleButton2.Classes.Add("cardhead");
			toggleButton2.SetValue(DockPanel.DockProperty, Dock.Top, BindingPriority.Template);
			AvaloniaObjectExtensions.Bind(toggleButton2, ToggleButton.IsCheckedProperty, new TemplateBinding(Expander.IsExpandedProperty)
			{
				Mode = BindingMode.TwoWay
			}.ProvideValue());
			XamlDynamicSetters._003C_003EXamlDynamicSetter_1(toggleButton2, BindingPriority.Template, new TemplateBinding(HeaderedContentControl.HeaderProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind(toggleButton2, ContentControl.ContentTemplateProperty, new TemplateBinding(HeaderedContentControl.HeaderTemplateProperty).ProvideValue());
			((ISupportInitialize)toggleButton2).EndInit();
			Controls children2 = dockPanel2.Children;
			ContentPresenter contentPresenter2;
			ContentPresenter contentPresenter = (contentPresenter2 = new ContentPresenter());
			((ISupportInitialize)contentPresenter).BeginInit();
			children2.Add(contentPresenter);
			contentPresenter2.Name = "PART_ContentPresenter";
			element = contentPresenter2;
			context.AvaloniaNameScope.Register("PART_ContentPresenter", element);
			AvaloniaObjectExtensions.Bind(contentPresenter2, Visual.IsVisibleProperty, new TemplateBinding(Expander.IsExpandedProperty).ProvideValue());
			XamlDynamicSetters._003C_003EXamlDynamicSetter_2(contentPresenter2, BindingPriority.Template, new TemplateBinding(ContentControl.ContentProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind(contentPresenter2, ContentPresenter.ContentTemplateProperty, new TemplateBinding(ContentControl.ContentTemplateProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind(contentPresenter2, ContentPresenter.PaddingProperty, new TemplateBinding(TemplatedControl.PaddingProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind(contentPresenter2, ContentPresenter.HorizontalContentAlignmentProperty, new TemplateBinding(ContentControl.HorizontalContentAlignmentProperty).ProvideValue());
			((ISupportInitialize)contentPresenter2).EndInit();
			((ISupportInitialize)dockPanel2).EndInit();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_76(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			context.IntermediateRoot = new Border();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			((StyledElement)obj).Name = "Root";
			object element = obj;
			context.AvaloniaNameScope.Register("Root", element);
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Border.BackgroundProperty, new TemplateBinding(TemplatedControl.BackgroundProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Decorator.PaddingProperty, new TemplateBinding(TemplatedControl.PaddingProperty).ProvideValue());
			((AvaloniaObject)obj).SetValue(Border.CornerRadiusProperty, new CornerRadius(3.0, 3.0, 3.0, 3.0), BindingPriority.Template);
			Grid grid2;
			Grid grid = (grid2 = new Grid());
			((ISupportInitialize)grid).BeginInit();
			((Decorator)obj).Child = grid;
			ColumnDefinitions columnDefinitions = new ColumnDefinitions();
			columnDefinitions.Capacity = 2;
			columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
			columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
			grid2.ColumnDefinitions = columnDefinitions;
			Controls children = grid2.Children;
			ContentPresenter contentPresenter2;
			ContentPresenter contentPresenter = (contentPresenter2 = new ContentPresenter());
			((ISupportInitialize)contentPresenter).BeginInit();
			children.Add(contentPresenter);
			XamlDynamicSetters._003C_003EXamlDynamicSetter_2(contentPresenter2, BindingPriority.Template, new TemplateBinding(ContentControl.ContentProperty).ProvideValue());
			AvaloniaObjectExtensions.Bind(contentPresenter2, ContentPresenter.ContentTemplateProperty, new TemplateBinding(ContentControl.ContentTemplateProperty).ProvideValue());
			contentPresenter2.SetValue(Layoutable.VerticalAlignmentProperty, VerticalAlignment.Center, BindingPriority.Template);
			((ISupportInitialize)contentPresenter2).EndInit();
			Controls children2 = grid2.Children;
			TextBlock textBlock2;
			TextBlock textBlock = (textBlock2 = new TextBlock());
			((ISupportInitialize)textBlock).BeginInit();
			children2.Add(textBlock);
			textBlock2.Name = "Chevron";
			element = textBlock2;
			context.AvaloniaNameScope.Register("Chevron", element);
			textBlock2.SetValue(Grid.ColumnProperty, 1, BindingPriority.Template);
			textBlock2.SetValue(Layoutable.VerticalAlignmentProperty, VerticalAlignment.Center, BindingPriority.Template);
			textBlock2.SetValue(Layoutable.MarginProperty, new Thickness(8.0, 0.0, 0.0, 0.0), BindingPriority.Template);
			((ISupportInitialize)textBlock2).EndInit();
			((ISupportInitialize)grid2).EndInit();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_77(IServiceProvider P_0)
		{
			XamlIlContext.Context<App> context = CreateContext(P_0);
			context.IntermediateRoot = new Border();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			((StyledElement)obj).Name = "Root";
			object element = obj;
			context.AvaloniaNameScope.Register("Root", element);
			((AvaloniaObject)obj).SetValue(Border.BackgroundProperty, (IBrush)UiTheme.Brush(16777215u), BindingPriority.Template);
			((AvaloniaObject)obj).SetValue(Border.BorderThicknessProperty, new Thickness(0.0, 0.0, 0.0, 2.0), BindingPriority.Template);
			((AvaloniaObject)obj).SetValue(Border.BorderBrushProperty, (IBrush)UiTheme.Brush(16777215u), BindingPriority.Template);
			AvaloniaObjectExtensions.Bind((AvaloniaObject)obj, Decorator.PaddingProperty, new TemplateBinding(TemplatedControl.PaddingProperty).ProvideValue());
			ContentPresenter contentPresenter2;
			ContentPresenter contentPresenter = (contentPresenter2 = new ContentPresenter());
			((ISupportInitialize)contentPresenter).BeginInit();
			((Decorator)obj).Child = contentPresenter;
			XamlDynamicSetters._003C_003EXamlDynamicSetter_2(contentPresenter2, BindingPriority.Template, new TemplateBinding(ContentControl.ContentProperty).ProvideValue());
			contentPresenter2.SetValue(Layoutable.HorizontalAlignmentProperty, HorizontalAlignment.Center, BindingPriority.Template);
			contentPresenter2.SetValue(Layoutable.VerticalAlignmentProperty, VerticalAlignment.Center, BindingPriority.Template);
			((ISupportInitialize)contentPresenter2).EndInit();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}
	}

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public override void Initialize()
	{
		_0021XamlIlPopulateTrampoline(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		// A fault in a window's code is written to crash.log and the app carries on, rather than closing mid-race.
		Dispatcher.UIThread.UnhandledException += (object? _, DispatcherUnhandledExceptionEventArgs e) =>
		{
			CrashLog.Write("ui", e.Exception);
			e.Handled = true;
		};
		Action<HudFound> whenFound;
		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime classicDesktopStyleApplicationLifetime)
		{
			PanelSettingsStore panelSettingsStore = new PanelSettingsStore();
			string[] array = classicDesktopStyleApplicationLifetime.Args ?? Array.Empty<string>();
			bool captureTools = PanelLaunch.CaptureTools(array, locked: false, dev: false, (object)Corpus(array) != null);
			whenFound = null;
			ISessionEnvironment sessionEnvironment2;
			if ((object)Corpus(array) == null)
			{
				RunRef runRef = SimulateRun(array, panelSettingsStore.Load());
				if ((object)runRef == null)
				{
					ISessionEnvironment sessionEnvironment = new SwitchingSessionEnvironment(LiveEnvironment(panelSettingsStore, Found), new CapturePlayEnvironment());
					sessionEnvironment2 = sessionEnvironment;
				}
				else
				{
					ISessionEnvironment sessionEnvironment = new RunSimulationEnvironment(runRef, !array.Contains("--no-loop"));
					sessionEnvironment2 = sessionEnvironment;
				}
			}
			else
			{
				ISessionEnvironment sessionEnvironment = new SwitchingSessionEnvironment(LiveEnvironment(panelSettingsStore, Found), new CapturePlayEnvironment());
				sessionEnvironment2 = sessionEnvironment;
			}
			ISessionEnvironment environment = sessionEnvironment2;
			CapturePlayRequest forcedCapturePlay = Corpus(array);
			// The plugins (v2.0 plugin kit): built in, then signed plugin files. Before the shell, so their panels are listed from the start.
			PluginRuntime.Load(BuiltInPlugins.All(), developmentBuild: AppUpdate.Current.Version == "dev");
			// --plugins-report <file> [--plugins-on <id>...]: writes what the plugin kit loaded, and why anything wasn't, then exits (CI).
			int reportAt = Array.IndexOf(array, "--plugins-report");
			if (reportAt >= 0 && reportAt + 1 < array.Length)
			{
				for (int on = Array.IndexOf(array, "--plugins-on") + 1; on > 0 && on < array.Length && !array[on].StartsWith("--", StringComparison.Ordinal); on++) Plugins.Set(array[on], true);
				File.WriteAllLines(array[reportAt + 1], PluginRuntime.Report());
				Environment.Exit(0);
			}
			ShellViewModel shell = new ShellViewModel(environment, panelSettingsStore, captureTools, !array.Contains("--no-ntp"))
			{
				ForcedCapturePlay = forcedCapturePlay
			};
			SessionLogFile sessionLogFile = SessionLogFile.TryOpen(Path.Combine(Uplink.Contracts.UserData.Folder, "uplink.log"), overwrite: true, out string error);
			if (sessionLogFile != null)
			{
				shell.AttachApplicationLog(sessionLogFile);
			}
			else
			{
				Console.Error.WriteLine("the application log could not be opened: " + error);
			}
			// --page <name> [tab]: open the main window on a page (previews; also handy for testing). --page-demo: a made-up event desk.
			int pageAt = Array.IndexOf(array, "--page");
			if (pageAt >= 0 && pageAt + 1 < array.Length)
			{
				AppShell.StartPage = array[pageAt + 1];
				if (pageAt + 2 < array.Length && !array[pageAt + 2].StartsWith("--", StringComparison.Ordinal)) AppShell.StartTab = array[pageAt + 2];
			}
			if (array.Contains("--copilot")) AppFlavour.Set(AppFlavour.Pilot);
			if (array.Contains("--page-demo")) AppShell.PreviewDesk = RoutesPreview.DemoDeskSource(staff: true);
			if (array.Contains("--page-demo")) AppShell.PreviewTelemetrySample = true;
			// CI: the v2.0.8 Glass look for telemetry panels.
			if (array.Contains("--tele-glass")) TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current with { Look = "glass" });
			// CI (v2.1): a look, an Instruments theme, and one level of detail for every Instruments panel.
			int lookAt = Array.IndexOf(array, "--tele-look");
			if (lookAt >= 0 && lookAt + 1 < array.Length) TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current with { Look = array[lookAt + 1] });
			int themeAt = Array.IndexOf(array, "--tele-theme");
			if (themeAt >= 0 && themeAt + 1 < array.Length) TelemetryPanelsSettings.Set(TelemetryPanelsSettings.Current with { Theme = TelemetryTheme.Named(array[themeAt + 1]).Name });
			// CI (v2.1): the Touch Deck on the main screen - the whole screen, or a bar along the bottom with panels above it.
			if (array.Contains("--deck-preview"))
				TouchDeckSettings.Preview(TouchDeckSettings.Current with { Shown = true, Screen = 0, Shape = "full", Panels = new() { "tele-i-flight", "tele-i-fuel" } });
			if (array.Contains("--deck-bar-preview"))
				TouchDeckSettings.Preview(TouchDeckSettings.Current with { Shown = true, Screen = 0, Shape = "bar", Edge = "bottom", Labels = false, Panels = new() { "tele-i-flight", "tele-i-ship", "tele-i-fuel" } });
			// CI (v2.1.2): the Side Bar upright on the left of the main screen - the vehicle list, or the on-foot list.
			if (array.Contains("--sidebar-preview") || array.Contains("--sidebar-foot"))
			{
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = "left", LengthPct = 100 });
				SideBarSettings.ForceOnFoot = array.Contains("--sidebar-foot");
				MainWindow.SideBarPreview = true;
			}
			// CI: a joined shared column (Gap 0) in the middle of the left edge, and the new Flight Compact and Loadout panels.
			if (array.Contains("--sidebar-join"))
			{
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = "left", LengthPct = 100, Gap = 0, Match = true, Align = "center", Margin = 120,
					Vehicle = new() { new("tele-i-flight", 1.0), new("tele-i-fuel", 0.75), new("tele-i-ship", 0.75) } });
				MainWindow.SideBarPreview = true;
			}
			if (array.Contains("--sidebar-compact"))
			{
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = "left", LengthPct = 100, Gap = 0, Match = true, Margin = 120,
					Vehicle = new() { new("tele-i-compact", 1.0), new("tele-i-loadout", 1.0), new("tele-i-mission", 0.75) } });
				MainWindow.SideBarPreview = true;
			}
			// CI: the Loadout with a heavy fighter's weapons, in a column and in a bar across the bottom.
			if (array.Contains("--sample-heavy")) Uplink.Telemetry.GameTelemetryClient.HeavySample = true;
			if (array.Contains("--sidebar-loadout") || array.Contains("--sidebar-loadout-across"))
			{
				bool acrossBar = array.Contains("--sidebar-loadout-across");
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = acrossBar ? "bottom" : "left", LengthPct = acrossBar ? 96 : 100, Gap = 0, Match = true, Margin = acrossBar ? 40 : 120,
					Vehicle = acrossBar ? new() { new("tele-i-compact", 1.0), new("tele-i-loadout", 1.0) } : new() { new("tele-i-loadout", 1.0), new("tele-i-compact", 0.75) } });
				MainWindow.SideBarPreview = true;
			}
			// CI (v2.1.3): the Side Bar editor at full size, on foot, with the new On Foot panel.
			if (array.Contains("--sidebar-edit"))
			{
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = "left", LengthPct = 100, Gap = 0, Match = true, Margin = 40,
					OnFoot = new() { new("tele-i-pilot", 1.0), new("tele-i-mission", 0.75), new("tele-game", 0.75) } });
				SideBarSettings.SetEditing(true, false);
				MainWindow.SideBarPreview = true;
			}
			if (array.Contains("--sidebar-foot-panel"))
			{
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = "left", LengthPct = 100, Gap = 8, Margin = 40,
					OnFoot = new() { new("tele-i-pilot", 1.0), new("tele-i-mission", 1.0) } });
				SideBarSettings.ForceOnFoot = true;
				MainWindow.SideBarPreview = true;
			}
			// CI (v2.1.3): the Touch Deck with its race pages (no event linked on CI).
			if (array.Contains("--deck-race"))
				TouchDeckSettings.Preview(TouchDeckSettings.Current with { Shown = true, Screen = 0, Shape = "full", Race = new() { "racer", "control" }, RacePanels = new() { "turn", "rallycards" } });
			// CI (v2.1.4): a sample kit in the Loadout on foot, and the Player Loadout window.
			if (array.Contains("--sidebar-kit"))
			{
				PlayerLoadoutSettings.Preview(new PlayerLoadoutSettings { Kits = new() { PlayerLoadoutSettings.SampleKit() } });
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = "left", LengthPct = 100, Gap = 8, Margin = 40, Match = true,
					OnFoot = new() { new("tele-i-pilot", 0.75), new("tele-i-loadout", 1.0) } });
				SideBarSettings.ForceOnFoot = true;
				Uplink.Telemetry.GameTelemetryClient.SampleOnFoot = true;
				MainWindow.SideBarPreview = true;
			}
			if (array.Contains("--player-loadout"))
			{
				PlayerLoadoutSettings.Preview(new PlayerLoadoutSettings { Kits = new() { PlayerLoadoutSettings.SampleKit() } });
				Avalonia.Threading.DispatcherTimer.RunOnce(() => Views.PlayerLoadoutWindow.Open(null), TimeSpan.FromSeconds(3));
			}
			// CI (v2.1.4): the Race HUD's lap board with made-up laps.
			if (array.Contains("--lap-board")) MainWindow.LapPreview = MainWindow.SampleLaps();
			if (array.Contains("--stopwatch")) MainWindow.StopwatchPreview = MainWindow.SampleStopwatch();
			// CI: each lap board shot sets its own size (the setting is saved, so one shot's size would carry into the next).
			if (array.Contains("--lap-board") || array.Contains("--stopwatch"))
				RaceHudSettings.Set(RaceHudSettings.Current with { LapSize = array.Contains("--lap-large") ? "large" : array.Contains("--lap-small") ? "small" : "normal", RecentLaps = 5 });
			if (array.Contains("--sidebar-across"))
			{
				SideBarSettings.Preview(SideBarSettings.Current with { Shown = true, Screen = 0, Edge = "bottom", LengthPct = 90 });
				MainWindow.SideBarPreview = true;
			}
			int fromAt = Array.IndexOf(array, "--tele-from");
			if (fromAt >= 0 && fromAt + 1 < array.Length) Uplink.Panel.Views.TelemetryDashboard.PreviewFrom = array[fromAt + 1];
			int levelAt = Array.IndexOf(array, "--tele-level");
			if (levelAt >= 0 && levelAt + 1 < array.Length && int.TryParse(array[levelAt + 1], out int teleLevel))
			{
				TelemetryPanelsSettings teleSettings = TelemetryPanelsSettings.Current;
				foreach (TelemetryPanelInfo teleInfo in TelemetryPanelsSettings.InstrumentPanels) teleSettings = teleSettings.WithLevel(teleInfo.Id, teleLevel);
				TelemetryPanelsSettings.Set(teleSettings);
			}
			if (array.Contains("--page-demo-restricted")) AppShell.PreviewDesk = RoutesPreview.DemoDeskSource(staff: false);
			// v1.5 previews: Race Control's kind-of-event picker, and Race ▸ Race's registration form for a made-up event.
			if (array.Contains("--kinds-preview")) Uplink.Panel.Views.EventDeskView.PreviewKindPicker = true;
			if (array.Contains("--customtab-preview")) CustomTabs.Preview();
			if (array.Contains("--register-preview")) Uplink.Panel.Views.EventDeskView.PendingRegistrationKey = "EV-Q9RT-4HXC";
			// Closing the main window ends Co-Driver: no HUD, panel, gear or settings window may keep it running (v1.4).
			classicDesktopStyleApplicationLifetime.ShutdownMode = ShutdownMode.OnMainWindowClose;
			classicDesktopStyleApplicationLifetime.MainWindow = new MainWindow
			{
				DataContext = shell
			};
			if (pageAt >= 0) classicDesktopStyleApplicationLifetime.MainWindow.WindowState = WindowState.Maximized;
			// Home ▸ News (v1.5.3): Interstellar eSports posts from the server, at launch and every 10 minutes. Previews show samples.
			if (array.Contains("--page-demo")) NewsFeed.Set(Uplink.Panel.Views.RoutesPreview.DemoNews());
			else
			{
				NewsFeed.Server = () => shell.Core.ServerWebAddress;
				NewsFeed.Start();
			}
			whenFound = (HudFound found) =>
			{
				Dispatcher.UIThread.Post(() =>
				{
					shell.Settings.RememberHudFound(found);
				});
			};
			if (array.Contains("--connect"))
			{
				shell.Core.ConnectCommand.ExecuteAsync(null);
			}
			try
			{
				new CaptureAreaWindow().DataContext = shell.Settings.CreateCaptureAreaViewModel();
			}
			catch (Exception value)
			{
				Console.Error.WriteLine($"the capture-area window could not be constructed: {value}");
			}
			try
			{
				new MapEditorWindow().DataContext = new MapEditorSession(new MapEditorViewModel(), "startup check", (MapEditorViewModel _) => Task.FromResult<string>(null), null);
			}
			catch (Exception value2)
			{
				Console.Error.WriteLine($"the map editor window could not be constructed: {value2}");
			}
			try
			{
				new RoutesWindow(shell.CreateRoutesViewModel());
			}
			catch (Exception value3)
			{
				Console.Error.WriteLine($"the routes window could not be constructed: {value3}");
			}
			if (array.Contains("--cycle-modes"))
			{
				// CI: race panel on, then switch modes every 2 s as a racer would with "Race this mode" (v1.1.1 crash report).
				RaceHudSettings.Set(RaceHudSettings.Current with { Shown = true });
				PanelMode[] order = { PanelMode.Race, PanelMode.Lobby, PanelMode.Nav, PanelMode.Remote, PanelMode.Race, PanelMode.Nav, PanelMode.Lobby, PanelMode.Race };
				int step = 0;
				DispatcherTimer cycle = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.0) };
				cycle.Tick += (object? _, EventArgs _) =>
				{
					ModeChoice? choice = shell.Settings.Modes.FirstOrDefault(c => c.Mode == order[step % order.Length]);
					if (choice != null) shell.Settings.SelectedMode = choice;
					foreach (string tab in new[] { "navigate", "practice", "lobby", "event" }) AppNavigator.Go("race", tab);
					AppNavigator.Go("race", RaceModesPage.TabOf(shell.CurrentMode));
					if (++step >= order.Length * 2) cycle.Stop();
				};
				cycle.Start();
			}
			if (array.Contains("--inapp-preview"))
			{
				// CI: the speedometer in the In-App Panels sheet, the trip meter in a window of its own.
				SpeedometerSettings.Set(SpeedometerSettings.Current with { Shown = true });
				PanelPlaces.Set("speedo", PanelPlaces.App);
			}
			if (array.Contains("--layout-preview"))
			{
				OverlayLayoutWindow.PreviewGroup = true;
				// Configure Screen Overlay over the main window (CI screenshot).
				MainWindow main = (MainWindow)classicDesktopStyleApplicationLifetime.MainWindow;
				main.Opened += (object? _, EventArgs _) => Dispatcher.UIThread.Post(() => OverlayLayoutWindow.Open(main, shell), DispatcherPriority.Background);
			}
			if (array.Contains("--owner-preview"))
			{
				Dispatcher.UIThread.Post(() => RoutesPreview.ShowOwnerDashboard(classicDesktopStyleApplicationLifetime.MainWindow), DispatcherPriority.Background);
			}
			if (array.Contains("--industry-hud-preview"))
				Dispatcher.UIThread.Post(() => IndustryHudWindow.Open(classicDesktopStyleApplicationLifetime.MainWindow, RoutesPreview.DemoDeskSource(staff: true), "in2"), DispatcherPriority.Background);
			if (array.Contains("--racecontrol-preview") || array.Contains("--racehud-preview") || array.Contains("--racecontrol-kit-preview"))
			{
				bool control = array.Contains("--racecontrol-preview");
				bool kit = array.Contains("--racecontrol-kit-preview");
				Dispatcher.UIThread.Post(() =>
				{
					if (control) RoutesPreview.ShowRaceControl(classicDesktopStyleApplicationLifetime.MainWindow);
					else if (kit) RoutesPreview.ShowRaceControl(classicDesktopStyleApplicationLifetime.MainWindow, 2);
					else RoutesPreview.ShowRaceHud();
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--party-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowParty(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--events-preview") || array.Contains("--events-driver-preview") || array.Contains("--events-editor-preview")
				|| array.Contains("--events-voice-preview") || array.Contains("--events-lineup-preview"))
			{
				bool driverView = array.Contains("--events-driver-preview");
				bool editorView = array.Contains("--events-editor-preview");
				bool voiceView = array.Contains("--events-voice-preview");
				bool lineupView = array.Contains("--events-lineup-preview");
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowEvents(classicDesktopStyleApplicationLifetime.MainWindow, driverView, editorView, voiceView, lineupView);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--navmap-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowNavMap(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--route-settings-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowRouteSettings(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--turn-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowTurns(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--recorder-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowRecorder(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--from-places-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowFromPlaces(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--overlay-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowOverlay(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if (array.Contains("--icons-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.ShowIcons(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
			if ((array.Contains("--flight-preview") || array.Contains("--ground-preview")) && classicDesktopStyleApplicationLifetime.MainWindow?.DataContext is Uplink.Panel.ViewModels.ShellViewModel flightShell)
			{
				bool groundOnly = array.Contains("--ground-preview");
				Dispatcher.UIThread.Post(() => RoutesPreview.ShowFlight(classicDesktopStyleApplicationLifetime.MainWindow, flightShell, groundOnly, array.Contains("--replay") || array.Contains("--replay-stream"), array.Contains("--replay-stream")), DispatcherPriority.Background);
			}
			if (array.Contains("--flight-practice-preview") && classicDesktopStyleApplicationLifetime.MainWindow?.DataContext is Uplink.Panel.ViewModels.ShellViewModel practiceShell)
			{
				Dispatcher.UIThread.Post(() => RoutesPreview.ShowFlightPractice(classicDesktopStyleApplicationLifetime.MainWindow, practiceShell), DispatcherPriority.Background);
			}
			if (array.Contains("--library-preview")) Dispatcher.UIThread.Post(() => RoutesPreview.SeedLibrary(classicDesktopStyleApplicationLifetime.MainWindow?.DataContext as Uplink.Panel.ViewModels.ShellViewModel), DispatcherPriority.Background);
			if (array.Contains("--routemap-preview"))
			{
				Dispatcher.UIThread.Post(() => RoutesPreview.ShowRouteMap(classicDesktopStyleApplicationLifetime.MainWindow, array.Contains("--globe")), DispatcherPriority.Background);
			}
			if (array.Contains("--routes-preview"))
			{
				Dispatcher.UIThread.Post(() =>
				{
					RoutesPreview.Show(classicDesktopStyleApplicationLifetime.MainWindow);
				}, DispatcherPriority.Background);
			}
		}
		base.OnFrameworkInitializationCompleted();
		void Found(HudFound found)
		{
			whenFound?.Invoke(found);
		}
	}

	private static GameSessionEnvironment LiveEnvironment(PanelSettingsStore store, Action<HudFound> found)
	{
		return new GameSessionEnvironment(() => store.Load().ToLayout())
		{
			HudFoundOn = () => store.Load().CaptureHudFoundOn,
			Found = found,
			Method = () => store.Load().CaptureMethod
		};
	}

	private static CapturePlayRequest? Corpus(string[] args)
	{
		int num = Array.FindIndex(args, (string a) => string.Equals(a, "--play-boxes", StringComparison.OrdinalIgnoreCase));
		if (num < 0 || num + 1 >= args.Length)
		{
			return null;
		}
		string text = args[num + 1];
		if (!Directory.Exists(text))
		{
			Console.Error.WriteLine("--play-boxes: no corpus at '" + text + "', so this panel is starting as an ordinary one");
			return null;
		}
		return new CapturePlayRequest
		{
			Folder = text,
			Loop = !args.Contains("--no-loop"),
			Recalibrate = args.Contains("--recalibrate")
		};
	}

	private static RunRef? SimulateRun(string[] args, PanelSettings settings)
	{
		int num = Array.FindIndex(args, (string a) => string.Equals(a, "--simulate-run", StringComparison.OrdinalIgnoreCase));
		if (num < 0 || num + 1 >= args.Length)
		{
			return null;
		}
		string text = args[num + 1];
		RunRef runRef = RunRef.Parse(text, PanelSettingsStore.ResolveRunsRoot(settings), (!args.Contains("--private")) ? RunVisibility.Public : RunVisibility.Private);
		if (runRef.Files().Count > 0)
		{
			return runRef;
		}
		Console.Error.WriteLine("--replay: no run at '" + text + "', so this panel is starting as an ordinary one");
		return null;
	}

	[CompilerGenerated]
	private unsafe static void _0021XamlIlPopulate(IServiceProvider P_0, App P_1)
	{
		XamlIlContext.Context<App> context = new XamlIlContext.Context<App>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FApp_002Eaxaml.Singleton }, "avares://Uplink.Panel/App.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		App app2;
		App app = (app2 = P_1);
		context.PushParent(app2);
		if (app2.Resources is ResourceDictionary resourceDictionary)
		{
			resourceDictionary.EnsureCapacity(resourceDictionary.Count + 71);
		}
		app2.RequestedThemeVariant = UiTheme.Variant;
		((ResourceDictionary)app2.Resources).AddDeferred((object)"SystemControlForegroundBaseHighBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_1), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"SystemControlForegroundBaseMediumHighBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_2), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"SystemControlForegroundBaseMediumBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_3), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"SystemControlForegroundBaseMediumLowBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_4), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"SystemControlForegroundBaseLowBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_5), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_6), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlForegroundPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_7), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlForegroundFocused", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_8), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlBackground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_9), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlBackgroundPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_10), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlBackgroundFocused", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_11), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlBorderBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_12), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlBorderBrushPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_13), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlBorderBrushFocused", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_14), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlPlaceholderForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_15), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlPlaceholderForegroundPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_16), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"TextControlPlaceholderForegroundFocused", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_17), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_18), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxForegroundFocused", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_19), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxForegroundFocusedPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_20), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxPlaceHolderForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_21), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxBackground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_22), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxBackgroundPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_23), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxBackgroundPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_24), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxBackgroundUnfocused", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_25), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxBorderBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_26), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxBorderBrushPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_27), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxBorderBrushPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_28), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxDropDownGlyphForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_29), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxDropDownBorderBrush", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_30), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxItemForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_31), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ComboBoxItemForegroundSelected", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_32), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchContentForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_33), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchFillOff", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_34), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchFillOffPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_35), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchFillOffPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_36), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchStrokeOff", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_37), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchStrokeOffPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_38), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchStrokeOffPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_39), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchKnobFillOff", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_40), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchKnobFillOffPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_41), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchKnobFillOffPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_42), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchFillOn", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_43), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchFillOnPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_44), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchFillOnPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_45), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchStrokeOn", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_46), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchStrokeOnPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_47), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchStrokeOnPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_48), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchKnobFillOn", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_49), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchKnobFillOnPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_50), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ToggleSwitchKnobFillOnPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_51), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxForegroundUnchecked", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_52), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxForegroundUncheckedPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_53), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxForegroundUncheckedPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_54), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxForegroundChecked", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_55), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxForegroundCheckedPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_56), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxForegroundCheckedPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_57), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundStrokeUnchecked", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_58), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundStrokeUncheckedPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_59), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundStrokeUncheckedPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_60), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundFillUnchecked", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_61), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundFillUncheckedPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_62), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundFillUncheckedPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_63), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundFillChecked", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_64), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundFillCheckedPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_65), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckBackgroundFillCheckedPressed", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_66), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"CheckBoxCheckGlyphForegroundChecked", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_67), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ButtonForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_68), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"ButtonForegroundPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_69), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"RadioButtonForeground", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_70), context));
		((ResourceDictionary)app2.Resources).AddDeferred((object)"RadioButtonForegroundPointerOver", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_71), context));
		app2.Styles.Add(new FluentTheme(context));
		Styles styles = app2.Styles;
		Style style = new Style();
		style.Selector = ((Selector?)null).OfType(typeof(Window));
		Setter setter = new Setter();
		setter.Property = TemplatedControl.ForegroundProperty;
		setter.Value = UiTheme.Brush(4293321950u);
		style.Add(setter);
		styles.Add(style);
		Styles styles2 = app2.Styles;
		Style style2 = new Style();
		style2.Selector = Selectors.Or(new List<Selector>
		{
			((Selector?)null).OfType(typeof(ToggleSwitch)),
			((Selector?)null).OfType(typeof(CheckBox))
		});
		Setter setter2 = new Setter();
		setter2.Property = TemplatedControl.FontSizeProperty;
		setter2.Value = 12.5;
		style2.Add(setter2);
		styles2.Add(style2);
		Styles styles3 = app2.Styles;
		Style style3 = new Style();
		style3.Selector = ((Selector?)null).OfType(typeof(ScrollViewer));
		Setter setter3 = new Setter();
		setter3.Property = ScrollViewer.AllowAutoHideProperty;
		setter3.Value = false;
		style3.Add(setter3);
		styles3.Add(style3);
		Styles styles4 = app2.Styles;
		Style style4 = new Style();
		style4.Selector = ((Selector?)null).OfType(typeof(ScrollBar));
		Setter setter4 = new Setter();
		setter4.Property = TemplatedControl.BackgroundProperty;
		setter4.Value = UiTheme.Brush(16777215u);
		style4.Add(setter4);
		styles4.Add(style4);
		Styles styles5 = app2.Styles;
		Style style5 = new Style();
		style5.Selector = ((Selector?)null).OfType(typeof(ScrollBar)).Class(":vertical");
		Setter setter5 = new Setter();
		setter5.Property = Layoutable.WidthProperty;
		setter5.Value = 8.0;
		style5.Add(setter5);
		Setter setter6 = new Setter();
		setter6.Property = Layoutable.MinWidthProperty;
		setter6.Value = 8.0;
		style5.Add(setter6);
		Setter setter7 = new Setter();
		setter7.Property = TemplatedControl.TemplateProperty;
		setter7.Value = new ControlTemplate
		{
			Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_72), context)
		};
		style5.Add(setter7);
		styles5.Add(style5);
		Styles styles6 = app2.Styles;
		Style style6 = new Style();
		style6.Selector = ((Selector?)null).OfType(typeof(ScrollBar)).Class(":horizontal");
		Setter setter8 = new Setter();
		setter8.Property = Layoutable.HeightProperty;
		setter8.Value = 8.0;
		style6.Add(setter8);
		Setter setter9 = new Setter();
		setter9.Property = Layoutable.MinHeightProperty;
		setter9.Value = 8.0;
		style6.Add(setter9);
		Setter setter10 = new Setter();
		setter10.Property = TemplatedControl.TemplateProperty;
		setter10.Value = new ControlTemplate
		{
			Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_73), context)
		};
		style6.Add(setter10);
		styles6.Add(style6);
		Styles styles7 = app2.Styles;
		Style style7 = new Style();
		style7.Selector = ((Selector?)null).OfType(typeof(Thumb)).Class("pfthumb");
		Setter setter11 = new Setter();
		setter11.Property = TemplatedControl.BackgroundProperty;
		setter11.Value = UiTheme.Brush(4279980636u);
		style7.Add(setter11);
		Setter setter12 = new Setter();
		setter12.Property = TemplatedControl.TemplateProperty;
		setter12.Value = new ControlTemplate
		{
			Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_74), context)
		};
		style7.Add(setter12);
		styles7.Add(style7);
		Styles styles8 = app2.Styles;
		Style style8 = new Style();
		style8.Selector = ((Selector?)null).OfType(typeof(Thumb)).Class("pfthumb").Class(":pointerover");
		Setter setter13 = new Setter();
		setter13.Property = TemplatedControl.BackgroundProperty;
		setter13.Value = UiTheme.Brush(4280517006u);
		style8.Add(setter13);
		styles8.Add(style8);
		Styles styles9 = app2.Styles;
		Style style9 = new Style();
		style9.Selector = ((Selector?)null).OfType(typeof(Thumb)).Class("pfthumb").Class(":pressed");
		Setter setter14 = new Setter();
		setter14.Property = TemplatedControl.BackgroundProperty;
		setter14.Value = UiTheme.Brush(4278432969u);
		style9.Add(setter14);
		styles9.Add(style9);
		Styles styles10 = app2.Styles;
		Style style10 = new Style();
		style10.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("label");
		Setter setter15 = new Setter();
		setter15.Property = TextBlock.ForegroundProperty;
		setter15.Value = UiTheme.Brush(4287663232u);
		style10.Add(setter15);
		Setter setter16 = new Setter();
		setter16.Property = TextBlock.FontSizeProperty;
		setter16.Value = 11.5;
		style10.Add(setter16);
		styles10.Add(style10);
		Styles styles11 = app2.Styles;
		Style style11 = new Style();
		style11.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("section");
		Setter setter17 = new Setter();
		setter17.Property = TextBlock.ForegroundProperty;
		setter17.Value = UiTheme.Brush(4287663232u);
		style11.Add(setter17);
		Setter setter18 = new Setter();
		setter18.Property = TextBlock.FontSizeProperty;
		setter18.Value = 13.0;
		style11.Add(setter18);
		Setter setter19 = new Setter();
		setter19.Property = TextBlock.FontWeightProperty;
		setter19.Value = FontWeight.Bold;
		style11.Add(setter19);
		Setter setter20 = new Setter();
		setter20.Property = TextBlock.LetterSpacingProperty;
		setter20.Value = 1.4;
		style11.Add(setter20);
		styles11.Add(style11);
		Styles styles12 = app2.Styles;
		Style style12 = new Style();
		style12.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("heading");
		Setter setter21 = new Setter();
		setter21.Property = TextBlock.ForegroundProperty;
		setter21.Value = UiTheme.Brush(4284277222u);
		style12.Add(setter21);
		Setter setter22 = new Setter();
		setter22.Property = TextBlock.FontSizeProperty;
		setter22.Value = 13.0;
		style12.Add(setter22);
		Setter setter23 = new Setter();
		setter23.Property = TextBlock.FontWeightProperty;
		setter23.Value = FontWeight.DemiBold;
		style12.Add(setter23);
		Setter setter24 = new Setter();
		setter24.Property = TextBlock.LetterSpacingProperty;
		setter24.Value = 1.6;
		style12.Add(setter24);
		styles12.Add(style12);
		Styles styles13 = app2.Styles;
		Style style13 = new Style();
		style13.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("value");
		Setter setter25 = new Setter();
		setter25.Property = TextBlock.FontFamilyProperty;
		setter25.Value = new FontFamily(((IUriContext)context).BaseUri, "Consolas, Cascadia Mono, monospace");
		style13.Add(setter25);
		Setter setter26 = new Setter();
		setter26.Property = TextBlock.ForegroundProperty;
		setter26.Value = UiTheme.Brush(4293321950u);
		style13.Add(setter26);
		Setter setter27 = new Setter();
		setter27.Property = TextBlock.FontSizeProperty;
		setter27.Value = 13.0;
		style13.Add(setter27);
		styles13.Add(style13);
		Styles styles14 = app2.Styles;
		Style style14 = new Style();
		style14.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("value-dim");
		Setter setter28 = new Setter();
		setter28.Property = TextBlock.FontFamilyProperty;
		setter28.Value = new FontFamily(((IUriContext)context).BaseUri, "Consolas, Cascadia Mono, monospace");
		style14.Add(setter28);
		Setter setter29 = new Setter();
		setter29.Property = TextBlock.ForegroundProperty;
		setter29.Value = UiTheme.Brush(4285294942u);
		style14.Add(setter29);
		Setter setter30 = new Setter();
		setter30.Property = TextBlock.FontSizeProperty;
		setter30.Value = 13.0;
		style14.Add(setter30);
		styles14.Add(style14);
		Styles styles15 = app2.Styles;
		Style style15 = new Style();
		style15.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("ok");
		Setter setter31 = new Setter();
		setter31.Property = TextBlock.ForegroundProperty;
		setter31.Value = UiTheme.Brush(4284473504u);
		style15.Add(setter31);
		styles15.Add(style15);
		Styles styles16 = app2.Styles;
		Style style16 = new Style();
		style16.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("warn");
		Setter setter32 = new Setter();
		setter32.Property = TextBlock.ForegroundProperty;
		setter32.Value = UiTheme.Brush(4294932224u);
		style16.Add(setter32);
		styles16.Add(style16);
		Styles styles17 = app2.Styles;
		Style style17 = new Style();
		style17.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("bad");
		Setter setter33 = new Setter();
		setter33.Property = TextBlock.ForegroundProperty;
		setter33.Value = UiTheme.Brush(4294926189u);
		style17.Add(setter33);
		styles17.Add(style17);
		Styles styles18 = app2.Styles;
		Style style18 = new Style();
		style18.Selector = ((Selector?)null).OfType(typeof(Border)).Class("card");
		Setter setter34 = new Setter();
		setter34.Property = Border.BackgroundProperty;
		setter34.Value = UiTheme.Brush(4278652946u);
		style18.Add(setter34);
		Setter setter35 = new Setter();
		setter35.Property = Border.BorderBrushProperty;
		setter35.Value = UiTheme.Brush(4279385927u);
		style18.Add(setter35);
		Setter setter36 = new Setter();
		setter36.Property = Border.BorderThicknessProperty;
		setter36.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style18.Add(setter36);
		Setter setter37 = new Setter();
		setter37.Property = Border.CornerRadiusProperty;
		setter37.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style18.Add(setter37);
		Setter setter38 = new Setter();
		setter38.Property = Decorator.PaddingProperty;
		setter38.Value = new Thickness(12.0, 12.0, 12.0, 12.0);
		style18.Add(setter38);
		styles18.Add(style18);
		Styles styles19 = app2.Styles;
		Style style19 = new Style();
		style19.Selector = ((Selector?)null).OfType(typeof(Button)).Class("primary");
		Setter setter39 = new Setter();
		setter39.Property = TemplatedControl.BackgroundProperty;
		setter39.Value = UiTheme.Brush(4280110422u);
		style19.Add(setter39);
		Setter setter40 = new Setter();
		setter40.Property = TemplatedControl.BorderBrushProperty;
		setter40.Value = UiTheme.Brush(4278432969u);
		style19.Add(setter40);
		Setter setter41 = new Setter();
		setter41.Property = TemplatedControl.BorderThicknessProperty;
		setter41.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style19.Add(setter41);
		Setter setter42 = new Setter();
		setter42.Property = TemplatedControl.ForegroundProperty;
		setter42.Value = UiTheme.Brush(4294637550u);
		style19.Add(setter42);
		Setter setter43 = new Setter();
		setter43.Property = TemplatedControl.CornerRadiusProperty;
		setter43.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style19.Add(setter43);
		Setter setter44 = new Setter();
		setter44.Property = TemplatedControl.PaddingProperty;
		setter44.Value = new Thickness(16.0, 8.0, 16.0, 8.0);
		style19.Add(setter44);
		Setter setter45 = new Setter();
		setter45.Property = TemplatedControl.FontWeightProperty;
		setter45.Value = FontWeight.DemiBold;
		style19.Add(setter45);
		styles19.Add(style19);
		Styles styles20 = app2.Styles;
		Style style20 = new Style();
		style20.Selector = ((Selector?)null).OfType(typeof(Button)).Class("primary").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter46 = new Setter();
		setter46.Property = ContentPresenter.BackgroundProperty;
		setter46.Value = UiTheme.Brush(4280706159u);
		style20.Add(setter46);
		Setter setter47 = new Setter();
		setter47.Property = ContentPresenter.BorderBrushProperty;
		setter47.Value = UiTheme.Brush(4278432969u);
		style20.Add(setter47);
		styles20.Add(style20);
		Styles styles21 = app2.Styles;
		Style style21 = new Style();
		style21.Selector = ((Selector?)null).OfType(typeof(Button)).Class("stop");
		Setter setter48 = new Setter();
		setter48.Property = TemplatedControl.BackgroundProperty;
		setter48.Value = UiTheme.Brush(4284097584u);
		style21.Add(setter48);
		Setter setter49 = new Setter();
		setter49.Property = TemplatedControl.BorderBrushProperty;
		setter49.Value = UiTheme.Brush(4292896358u);
		style21.Add(setter49);
		Setter setter50 = new Setter();
		setter50.Property = TemplatedControl.ForegroundProperty;
		setter50.Value = UiTheme.Brush(4294957529u);
		style21.Add(setter50);
		styles21.Add(style21);
		Styles styles22 = app2.Styles;
		Style style22 = new Style();
		style22.Selector = ((Selector?)null).OfType(typeof(Button)).Class("stop").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter51 = new Setter();
		setter51.Property = ContentPresenter.BackgroundProperty;
		setter51.Value = UiTheme.Brush(4285607998u);
		style22.Add(setter51);
		styles22.Add(style22);
		Styles styles23 = app2.Styles;
		Style style23 = new Style();
		style23.Selector = ((Selector?)null).OfType(typeof(Button)).Class("ghost");
		Setter setter52 = new Setter();
		setter52.Property = TemplatedControl.BackgroundProperty;
		setter52.Value = UiTheme.Brush(4279050532u);
		style23.Add(setter52);
		Setter setter53 = new Setter();
		setter53.Property = TemplatedControl.BorderBrushProperty;
		setter53.Value = UiTheme.Brush(4280517006u);
		style23.Add(setter53);
		Setter setter54 = new Setter();
		setter54.Property = TemplatedControl.BorderThicknessProperty;
		setter54.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style23.Add(setter54);
		Setter setter55 = new Setter();
		setter55.Property = TemplatedControl.ForegroundProperty;
		setter55.Value = UiTheme.Brush(4293321950u);
		style23.Add(setter55);
		Setter setter56 = new Setter();
		setter56.Property = TemplatedControl.CornerRadiusProperty;
		setter56.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style23.Add(setter56);
		Setter setter57 = new Setter();
		setter57.Property = TemplatedControl.PaddingProperty;
		setter57.Value = new Thickness(12.0, 6.0, 12.0, 6.0);
		style23.Add(setter57);
		Setter setter58 = new Setter();
		setter58.Property = TemplatedControl.FontSizeProperty;
		setter58.Value = 12.0;
		style23.Add(setter58);
		styles23.Add(style23);
		Styles styles24 = app2.Styles;
		Style style24 = new Style();
		style24.Selector = ((Selector?)null).OfType(typeof(Button)).Class("ghost").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter59 = new Setter();
		setter59.Property = ContentPresenter.BackgroundProperty;
		setter59.Value = UiTheme.Brush(4279579706u);
		style24.Add(setter59);
		Setter setter60 = new Setter();
		setter60.Property = ContentPresenter.BorderBrushProperty;
		setter60.Value = UiTheme.Brush(4284277222u);
		style24.Add(setter60);
		styles24.Add(style24);
		Styles styles25 = app2.Styles;
		Style style25 = new Style();
		style25.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("arm");
		Setter setter61 = new Setter();
		setter61.Property = TemplatedControl.BackgroundProperty;
		setter61.Value = UiTheme.Brush(4279050532u);
		style25.Add(setter61);
		Setter setter62 = new Setter();
		setter62.Property = TemplatedControl.BorderBrushProperty;
		setter62.Value = UiTheme.Brush(4280517006u);
		style25.Add(setter62);
		Setter setter63 = new Setter();
		setter63.Property = TemplatedControl.BorderThicknessProperty;
		setter63.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style25.Add(setter63);
		Setter setter64 = new Setter();
		setter64.Property = TemplatedControl.ForegroundProperty;
		setter64.Value = UiTheme.Brush(4293321950u);
		style25.Add(setter64);
		Setter setter65 = new Setter();
		setter65.Property = TemplatedControl.CornerRadiusProperty;
		setter65.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style25.Add(setter65);
		Setter setter66 = new Setter();
		setter66.Property = TemplatedControl.PaddingProperty;
		setter66.Value = new Thickness(16.0, 8.0, 16.0, 8.0);
		style25.Add(setter66);
		Setter setter67 = new Setter();
		setter67.Property = TemplatedControl.FontWeightProperty;
		setter67.Value = FontWeight.DemiBold;
		style25.Add(setter67);
		styles25.Add(style25);
		Styles styles26 = app2.Styles;
		Style style26 = new Style();
		style26.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("arm").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter68 = new Setter();
		setter68.Property = ContentPresenter.BackgroundProperty;
		setter68.Value = UiTheme.Brush(4279579706u);
		style26.Add(setter68);
		Setter setter69 = new Setter();
		setter69.Property = ContentPresenter.BorderBrushProperty;
		setter69.Value = UiTheme.Brush(4284277222u);
		style26.Add(setter69);
		styles26.Add(style26);
		Styles styles27 = app2.Styles;
		Style style27 = new Style();
		style27.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("arm").Class(":checked")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter70 = new Setter();
		setter70.Property = ContentPresenter.BackgroundProperty;
		setter70.Value = UiTheme.Brush(4283050256u);
		style27.Add(setter70);
		Setter setter71 = new Setter();
		setter71.Property = ContentPresenter.BorderBrushProperty;
		setter71.Value = UiTheme.Brush(4294932224u);
		style27.Add(setter71);
		Setter setter72 = new Setter();
		setter72.Property = ContentPresenter.ForegroundProperty;
		setter72.Value = UiTheme.Brush(4294953376u);
		style27.Add(setter72);
		styles27.Add(style27);
		Styles styles28 = app2.Styles;
		Style style28 = new Style();
		style28.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("arm").Class(":checked")
			.Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter73 = new Setter();
		setter73.Property = ContentPresenter.BackgroundProperty;
		setter73.Value = UiTheme.Brush(4284364053u);
		style28.Add(setter73);
		Setter setter74 = new Setter();
		setter74.Property = ContentPresenter.BorderBrushProperty;
		setter74.Value = UiTheme.Brush(4294938957u);
		style28.Add(setter74);
		styles28.Add(style28);
		Styles styles29 = app2.Styles;
		Style style29 = new Style();
		style29.Selector = ((Selector?)null).OfType(typeof(Expander)).Class("card");
		Setter setter75 = new Setter();
		setter75.Property = TemplatedControl.BackgroundProperty;
		setter75.Value = UiTheme.Brush(4278652946u);
		style29.Add(setter75);
		Setter setter76 = new Setter();
		setter76.Property = TemplatedControl.BorderBrushProperty;
		setter76.Value = UiTheme.Brush(4279385927u);
		style29.Add(setter76);
		Setter setter77 = new Setter();
		setter77.Property = TemplatedControl.BorderThicknessProperty;
		setter77.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style29.Add(setter77);
		Setter setter78 = new Setter();
		setter78.Property = TemplatedControl.CornerRadiusProperty;
		setter78.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style29.Add(setter78);
		Setter setter79 = new Setter();
		setter79.Property = TemplatedControl.PaddingProperty;
		setter79.Value = new Thickness(12.0, 0.0, 12.0, 12.0);
		style29.Add(setter79);
		Setter setter80 = new Setter();
		setter80.Property = Layoutable.HorizontalAlignmentProperty;
		setter80.Value = HorizontalAlignment.Stretch;
		style29.Add(setter80);
		Setter setter81 = new Setter();
		setter81.Property = ContentControl.HorizontalContentAlignmentProperty;
		setter81.Value = HorizontalAlignment.Stretch;
		style29.Add(setter81);
		Setter setter82 = new Setter();
		setter82.Property = TemplatedControl.TemplateProperty;
		setter82.Value = new ControlTemplate
		{
			Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_75), context)
		};
		style29.Add(setter82);
		styles29.Add(style29);
		Styles styles30 = app2.Styles;
		Style style30 = new Style();
		style30.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("cardhead");
		Setter setter83 = new Setter();
		setter83.Property = Layoutable.HorizontalAlignmentProperty;
		setter83.Value = HorizontalAlignment.Stretch;
		style30.Add(setter83);
		Setter setter84 = new Setter();
		setter84.Property = ContentControl.HorizontalContentAlignmentProperty;
		setter84.Value = HorizontalAlignment.Stretch;
		style30.Add(setter84);
		Setter setter85 = new Setter();
		setter85.Property = TemplatedControl.BackgroundProperty;
		setter85.Value = UiTheme.Brush(16777215u);
		style30.Add(setter85);
		Setter setter86 = new Setter();
		setter86.Property = TemplatedControl.PaddingProperty;
		setter86.Value = new Thickness(12.0, 12.0, 12.0, 12.0);
		style30.Add(setter86);
		Setter setter87 = new Setter();
		setter87.Property = TemplatedControl.TemplateProperty;
		setter87.Value = new ControlTemplate
		{
			Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_76), context)
		};
		style30.Add(setter87);
		styles30.Add(style30);
		Styles styles31 = app2.Styles;
		Style style31 = new Style();
		style31.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("cardhead").Template()
			.OfType(typeof(TextBlock))
			.Name("Chevron");
		Setter setter88 = new Setter();
		setter88.Property = TextBlock.TextProperty;
		setter88.Value = "▾";
		style31.Add(setter88);
		Setter setter89 = new Setter();
		setter89.Property = TextBlock.ForegroundProperty;
		setter89.Value = UiTheme.Brush(4284899928u);
		style31.Add(setter89);
		Setter setter90 = new Setter();
		setter90.Property = TextBlock.FontSizeProperty;
		setter90.Value = 12.0;
		style31.Add(setter90);
		styles31.Add(style31);
		Styles styles32 = app2.Styles;
		Style style32 = new Style();
		style32.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("cardhead").Class(":checked")
			.Template()
			.OfType(typeof(TextBlock))
			.Name("Chevron");
		Setter setter91 = new Setter();
		setter91.Property = TextBlock.TextProperty;
		setter91.Value = "▴";
		style32.Add(setter91);
		styles32.Add(style32);
		Styles styles33 = app2.Styles;
		Style style33 = new Style();
		style33.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("cardhead").Class(":pointerover");
		Setter setter92 = new Setter();
		setter92.Property = TemplatedControl.BackgroundProperty;
		setter92.Value = UiTheme.Brush(4278851611u);
		style33.Add(setter92);
		styles33.Add(style33);
		Styles styles34 = app2.Styles;
		Style style34 = new Style();
		style34.Selector = ((Selector?)null).OfType(typeof(ToggleButton)).Class("cardhead").Class(":pointerover")
			.Template()
			.OfType(typeof(TextBlock))
			.Name("Chevron");
		Setter setter93 = new Setter();
		setter93.Property = TextBlock.ForegroundProperty;
		setter93.Value = UiTheme.Brush(4287663232u);
		style34.Add(setter93);
		styles34.Add(style34);
		Styles styles35 = app2.Styles;
		Style style35 = new Style();
		style35.Selector = ((Selector?)null).OfType(typeof(Border)).Class("subhead");
		Setter setter94 = new Setter();
		setter94.Property = Border.BorderBrushProperty;
		setter94.Value = UiTheme.Brush(4278986026u);
		style35.Add(setter94);
		Setter setter95 = new Setter();
		setter95.Property = Border.BorderThicknessProperty;
		setter95.Value = new Thickness(0.0, 2.0, 0.0, 0.0);
		style35.Add(setter95);
		Setter setter96 = new Setter();
		setter96.Property = Decorator.PaddingProperty;
		setter96.Value = new Thickness(0.0, 12.0, 0.0, 0.0);
		style35.Add(setter96);
		Setter setter97 = new Setter();
		setter97.Property = Layoutable.MarginProperty;
		setter97.Value = new Thickness(0.0, 6.0, 0.0, 0.0);
		style35.Add(setter97);
		styles35.Add(style35);
		Styles styles36 = app2.Styles;
		Style style36 = new Style();
		style36.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("subhead");
		Setter setter98 = new Setter();
		setter98.Property = TextBlock.ForegroundProperty;
		setter98.Value = UiTheme.Brush(4287663232u);
		style36.Add(setter98);
		Setter setter99 = new Setter();
		setter99.Property = TextBlock.FontSizeProperty;
		setter99.Value = 10.5;
		style36.Add(setter99);
		Setter setter100 = new Setter();
		setter100.Property = TextBlock.FontWeightProperty;
		setter100.Value = FontWeight.Bold;
		style36.Add(setter100);
		Setter setter101 = new Setter();
		setter101.Property = TextBlock.LetterSpacingProperty;
		setter101.Value = 1.2;
		style36.Add(setter101);
		styles36.Add(style36);
		Styles styles37 = app2.Styles;
		Style style37 = new Style();
		style37.Selector = ((Selector?)null).OfType(typeof(Expander)).Class("card").Descendant()
			.OfType(typeof(TextBlock))
			.Class("section");
		Setter setter102 = new Setter();
		setter102.Property = TextBlock.ForegroundProperty;
		setter102.Value = UiTheme.Brush(4287663232u);
		style37.Add(setter102);
		styles37.Add(style37);
		Styles styles38 = app2.Styles;
		Style style38 = new Style();
		style38.Selector = ((Selector?)null).OfType(typeof(Button)).Class("chrome");
		Setter setter103 = new Setter();
		setter103.Property = Layoutable.WidthProperty;
		setter103.Value = 42.0;
		style38.Add(setter103);
		Setter setter104 = new Setter();
		setter104.Property = Layoutable.HeightProperty;
		setter104.Value = 32.0;
		style38.Add(setter104);
		Setter setter105 = new Setter();
		setter105.Property = TemplatedControl.PaddingProperty;
		setter105.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style38.Add(setter105);
		Setter setter106 = new Setter();
		setter106.Property = TemplatedControl.BackgroundProperty;
		setter106.Value = UiTheme.Brush(16777215u);
		style38.Add(setter106);
		Setter setter107 = new Setter();
		setter107.Property = TemplatedControl.BorderThicknessProperty;
		setter107.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style38.Add(setter107);
		Setter setter108 = new Setter();
		setter108.Property = TemplatedControl.CornerRadiusProperty;
		setter108.Value = new CornerRadius(0.0, 0.0, 0.0, 0.0);
		style38.Add(setter108);
		Setter setter109 = new Setter();
		setter109.Property = TemplatedControl.ForegroundProperty;
		setter109.Value = UiTheme.Brush(4287663232u);
		style38.Add(setter109);
		Setter setter110 = new Setter();
		setter110.Property = ContentControl.HorizontalContentAlignmentProperty;
		setter110.Value = HorizontalAlignment.Center;
		style38.Add(setter110);
		Setter setter111 = new Setter();
		setter111.Property = ContentControl.VerticalContentAlignmentProperty;
		setter111.Value = VerticalAlignment.Center;
		style38.Add(setter111);
		Setter setter112 = new Setter();
		setter112.Property = TemplatedControl.FontSizeProperty;
		setter112.Value = 13.0;
		style38.Add(setter112);
		styles38.Add(style38);
		Styles styles39 = app2.Styles;
		Style style39 = new Style();
		style39.Selector = ((Selector?)null).OfType(typeof(Button)).Class("chrome").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter113 = new Setter();
		setter113.Property = ContentPresenter.BackgroundProperty;
		setter113.Value = UiTheme.Brush(4279579706u);
		style39.Add(setter113);
		Setter setter114 = new Setter();
		setter114.Property = TextElement.ForegroundProperty;
		setter114.Value = UiTheme.Brush(4293321950u);
		style39.Add(setter114);
		styles39.Add(style39);
		Styles styles40 = app2.Styles;
		Style style40 = new Style();
		style40.Selector = ((Selector?)null).OfType(typeof(Button)).Class("close").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter115 = new Setter();
		setter115.Property = ContentPresenter.BackgroundProperty;
		setter115.Value = UiTheme.Brush(4290787627u);
		style40.Add(setter115);
		Setter setter116 = new Setter();
		setter116.Property = TextElement.ForegroundProperty;
		setter116.Value = UiTheme.Brush(4294967295u);
		style40.Add(setter116);
		styles40.Add(style40);
		Styles styles41 = app2.Styles;
		Style style41 = new Style();
		style41.Selector = ((Selector?)null).OfType(typeof(RadioButton)).Class("nav");
		Setter setter117 = new Setter();
		setter117.Property = TemplatedControl.ForegroundProperty;
		setter117.Value = UiTheme.Brush(4287663232u);
		style41.Add(setter117);
		Setter setter118 = new Setter();
		setter118.Property = TemplatedControl.FontSizeProperty;
		setter118.Value = 11.0;
		style41.Add(setter118);
		Setter setter119 = new Setter();
		setter119.Property = TemplatedControl.FontWeightProperty;
		setter119.Value = FontWeight.Bold;
		style41.Add(setter119);
		Setter setter120 = new Setter();
		setter120.Property = TemplatedControl.PaddingProperty;
		setter120.Value = new Thickness(2.0, 0.0, 2.0, 0.0);
		style41.Add(setter120);
		Setter setter121 = new Setter();
		setter121.Property = Layoutable.MinWidthProperty;
		setter121.Value = 0.0;
		style41.Add(setter121);
		Setter setter122 = new Setter();
		setter122.Property = Layoutable.HorizontalAlignmentProperty;
		setter122.Value = HorizontalAlignment.Stretch;
		style41.Add(setter122);
		Setter setter123 = new Setter();
		setter123.Property = Layoutable.VerticalAlignmentProperty;
		setter123.Value = VerticalAlignment.Stretch;
		style41.Add(setter123);
		Setter setter124 = new Setter();
		setter124.Property = ContentControl.HorizontalContentAlignmentProperty;
		setter124.Value = HorizontalAlignment.Center;
		style41.Add(setter124);
		Setter setter125 = new Setter();
		setter125.Property = ContentControl.VerticalContentAlignmentProperty;
		setter125.Value = VerticalAlignment.Center;
		style41.Add(setter125);
		Setter setter126 = new Setter();
		setter126.Property = TemplatedControl.TemplateProperty;
		setter126.Value = new ControlTemplate
		{
			Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_77), context)
		};
		style41.Add(setter126);
		styles41.Add(style41);
		Styles styles42 = app2.Styles;
		Style style42 = new Style();
		style42.Selector = ((Selector?)null).OfType(typeof(RadioButton)).Class("nav").Class(":pointerover");
		Setter setter127 = new Setter();
		setter127.Property = TemplatedControl.ForegroundProperty;
		setter127.Value = UiTheme.Brush(4293321950u);
		style42.Add(setter127);
		styles42.Add(style42);
		Styles styles43 = app2.Styles;
		Style style43 = new Style();
		style43.Selector = ((Selector?)null).OfType(typeof(RadioButton)).Class("nav").Class(":pointerover")
			.Template()
			.OfType(typeof(Border))
			.Name("Root");
		Setter setter128 = new Setter();
		setter128.Property = Border.BackgroundProperty;
		setter128.Value = UiTheme.Brush(4278985254u);
		style43.Add(setter128);
		styles43.Add(style43);
		Styles styles44 = app2.Styles;
		Style style44 = new Style();
		style44.Selector = ((Selector?)null).OfType(typeof(RadioButton)).Class("nav").Class(":checked");
		Setter setter129 = new Setter();
		setter129.Property = TemplatedControl.ForegroundProperty;
		setter129.Value = UiTheme.Brush(4284277222u);
		style44.Add(setter129);
		styles44.Add(style44);
		Styles styles45 = app2.Styles;
		Style style45 = new Style();
		style45.Selector = ((Selector?)null).OfType(typeof(RadioButton)).Class("nav").Class(":checked")
			.Template()
			.OfType(typeof(Border))
			.Name("Root");
		Setter setter130 = new Setter();
		setter130.Property = Border.BorderBrushProperty;
		setter130.Value = UiTheme.Brush(4284277222u);
		style45.Add(setter130);
		styles45.Add(style45);
		Styles styles46 = app2.Styles;
		Style style46 = new Style();
		style46.Selector = ((Selector?)null).OfType(typeof(Border)).Class("badge");
		Setter setter131 = new Setter();
		setter131.Property = Border.BackgroundProperty;
		setter131.Value = UiTheme.Brush(4278652946u);
		style46.Add(setter131);
		Setter setter132 = new Setter();
		setter132.Property = Border.BorderThicknessProperty;
		setter132.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style46.Add(setter132);
		Setter setter133 = new Setter();
		setter133.Property = Border.CornerRadiusProperty;
		setter133.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style46.Add(setter133);
		Setter setter134 = new Setter();
		setter134.Property = Decorator.PaddingProperty;
		setter134.Value = new Thickness(12.0, 4.0, 12.0, 4.0);
		style46.Add(setter134);
		styles46.Add(style46);
		Styles styles47 = app2.Styles;
		Style style47 = new Style();
		style47.Selector = ((Selector?)null).OfType(typeof(Border)).Class("chip");
		Setter setter135 = new Setter();
		setter135.Property = Border.BackgroundProperty;
		setter135.Value = UiTheme.Brush(4278652946u);
		style47.Add(setter135);
		Setter setter136 = new Setter();
		setter136.Property = Border.BorderBrushProperty;
		setter136.Value = UiTheme.Brush(4279385927u);
		style47.Add(setter136);
		Setter setter137 = new Setter();
		setter137.Property = Border.BorderThicknessProperty;
		setter137.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style47.Add(setter137);
		Setter setter138 = new Setter();
		setter138.Property = Border.CornerRadiusProperty;
		setter138.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style47.Add(setter138);
		Setter setter139 = new Setter();
		setter139.Property = Decorator.PaddingProperty;
		setter139.Value = new Thickness(8.0, 4.0, 8.0, 4.0);
		style47.Add(setter139);
		Setter setter140 = new Setter();
		setter140.Property = Layoutable.MinHeightProperty;
		setter140.Value = 26.0;
		style47.Add(setter140);
		styles47.Add(style47);
		Styles styles48 = app2.Styles;
		Style style48 = new Style();
		style48.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("chipkey");
		Setter setter141 = new Setter();
		setter141.Property = TextBlock.ForegroundProperty;
		setter141.Value = UiTheme.Brush(4287663232u);
		style48.Add(setter141);
		Setter setter142 = new Setter();
		setter142.Property = TextBlock.FontSizeProperty;
		setter142.Value = 10.0;
		style48.Add(setter142);
		Setter setter143 = new Setter();
		setter143.Property = TextBlock.FontWeightProperty;
		setter143.Value = FontWeight.Bold;
		style48.Add(setter143);
		Setter setter144 = new Setter();
		setter144.Property = TextBlock.LetterSpacingProperty;
		setter144.Value = 1.0;
		style48.Add(setter144);
		Setter setter145 = new Setter();
		setter145.Property = Layoutable.VerticalAlignmentProperty;
		setter145.Value = VerticalAlignment.Center;
		style48.Add(setter145);
		styles48.Add(style48);
		Styles styles49 = app2.Styles;
		Style style49 = new Style();
		style49.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("chipvalue");
		Setter setter146 = new Setter();
		setter146.Property = TextBlock.FontFamilyProperty;
		setter146.Value = new FontFamily(((IUriContext)context).BaseUri, "Consolas, Cascadia Mono, monospace");
		style49.Add(setter146);
		Setter setter147 = new Setter();
		setter147.Property = TextBlock.FontSizeProperty;
		setter147.Value = 12.0;
		style49.Add(setter147);
		Setter setter148 = new Setter();
		setter148.Property = TextBlock.ForegroundProperty;
		setter148.Value = UiTheme.Brush(4293321950u);
		style49.Add(setter148);
		Setter setter149 = new Setter();
		setter149.Property = Layoutable.VerticalAlignmentProperty;
		setter149.Value = VerticalAlignment.Center;
		style49.Add(setter149);
		Setter setter150 = new Setter();
		setter150.Property = TextBlock.TextTrimmingProperty;
		setter150.Value = TextTrimming.CharacterEllipsis;
		style49.Add(setter150);
		styles49.Add(style49);
		Styles styles50 = app2.Styles;
		Style style50 = new Style();
		style50.Selector = ((Selector?)null).OfType(typeof(Button)).Class("link");
		Setter setter151 = new Setter();
		setter151.Property = TemplatedControl.BackgroundProperty;
		setter151.Value = UiTheme.Brush(16777215u);
		style50.Add(setter151);
		Setter setter152 = new Setter();
		setter152.Property = TemplatedControl.BorderThicknessProperty;
		setter152.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style50.Add(setter152);
		Setter setter153 = new Setter();
		setter153.Property = TemplatedControl.PaddingProperty;
		setter153.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style50.Add(setter153);
		Setter setter154 = new Setter();
		setter154.Property = TemplatedControl.ForegroundProperty;
		setter154.Value = UiTheme.Brush(4284277222u);
		style50.Add(setter154);
		Setter setter155 = new Setter();
		setter155.Property = TemplatedControl.FontSizeProperty;
		setter155.Value = 11.5;
		style50.Add(setter155);
		styles50.Add(style50);
		Styles styles51 = app2.Styles;
		Style style51 = new Style();
		style51.Selector = ((Selector?)null).OfType(typeof(Button)).Class("link").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter156 = new Setter();
		setter156.Property = ContentPresenter.BackgroundProperty;
		setter156.Value = UiTheme.Brush(16777215u);
		style51.Add(setter156);
		Setter setter157 = new Setter();
		setter157.Property = TextElement.ForegroundProperty;
		setter157.Value = UiTheme.Brush(4293321950u);
		style51.Add(setter157);
		styles51.Add(style51);
		Styles styles52 = app2.Styles;
		Style style52 = new Style();
		style52.Selector = ((Selector?)null).OfType(typeof(Button)).Class("dismiss");
		Setter setter158 = new Setter();
		setter158.Property = TemplatedControl.BackgroundProperty;
		setter158.Value = UiTheme.Brush(16777215u);
		style52.Add(setter158);
		Setter setter159 = new Setter();
		setter159.Property = TemplatedControl.BorderThicknessProperty;
		setter159.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style52.Add(setter159);
		Setter setter160 = new Setter();
		setter160.Property = TemplatedControl.PaddingProperty;
		setter160.Value = new Thickness(4.0, 0.0, 4.0, 0.0);
		style52.Add(setter160);
		Setter setter161 = new Setter();
		setter161.Property = Layoutable.MinHeightProperty;
		setter161.Value = 0.0;
		style52.Add(setter161);
		Setter setter162 = new Setter();
		setter162.Property = TemplatedControl.ForegroundProperty;
		setter162.Value = UiTheme.Brush(4287663232u);
		style52.Add(setter162);
		Setter setter163 = new Setter();
		setter163.Property = TemplatedControl.FontSizeProperty;
		setter163.Value = 11.0;
		style52.Add(setter163);
		styles52.Add(style52);
		Styles styles53 = app2.Styles;
		Style style53 = new Style();
		style53.Selector = ((Selector?)null).OfType(typeof(Button)).Class("dismiss").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter164 = new Setter();
		setter164.Property = ContentPresenter.BackgroundProperty;
		setter164.Value = UiTheme.Brush(16777215u);
		style53.Add(setter164);
		Setter setter165 = new Setter();
		setter165.Property = TextElement.ForegroundProperty;
		setter165.Value = UiTheme.Brush(4293321950u);
		style53.Add(setter165);
		styles53.Add(style53);
		Styles styles54 = app2.Styles;
		Style style54 = new Style();
		style54.Selector = ((Selector?)null).OfType(typeof(Button)).Class("start");
		Setter setter166 = new Setter();
		setter166.Property = TemplatedControl.BackgroundProperty;
		setter166.Value = UiTheme.Brush(4280110422u);
		style54.Add(setter166);
		Setter setter167 = new Setter();
		setter167.Property = TemplatedControl.BorderBrushProperty;
		setter167.Value = UiTheme.Brush(4278432969u);
		style54.Add(setter167);
		Setter setter168 = new Setter();
		setter168.Property = TemplatedControl.BorderThicknessProperty;
		setter168.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style54.Add(setter168);
		Setter setter169 = new Setter();
		setter169.Property = TemplatedControl.ForegroundProperty;
		setter169.Value = UiTheme.Brush(4294637550u);
		style54.Add(setter169);
		Setter setter170 = new Setter();
		setter170.Property = TemplatedControl.CornerRadiusProperty;
		setter170.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style54.Add(setter170);
		Setter setter171 = new Setter();
		setter171.Property = ContentControl.HorizontalContentAlignmentProperty;
		setter171.Value = HorizontalAlignment.Center;
		style54.Add(setter171);
		Setter setter172 = new Setter();
		setter172.Property = ContentControl.VerticalContentAlignmentProperty;
		setter172.Value = VerticalAlignment.Center;
		style54.Add(setter172);
		styles54.Add(style54);
		Styles styles55 = app2.Styles;
		Style style55 = new Style();
		style55.Selector = ((Selector?)null).OfType(typeof(Button)).Class("start").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter173 = new Setter();
		setter173.Property = ContentPresenter.BackgroundProperty;
		setter173.Value = UiTheme.Brush(4280250491u);
		style55.Add(setter173);
		Setter setter174 = new Setter();
		setter174.Property = ContentPresenter.BorderBrushProperty;
		setter174.Value = UiTheme.Brush(4278432969u);
		style55.Add(setter174);
		styles55.Add(style55);
		Styles styles56 = app2.Styles;
		Style style56 = new Style();
		style56.Selector = ((Selector?)null).OfType(typeof(Button)).Class("start").Class("stop");
		Setter setter175 = new Setter();
		setter175.Property = TemplatedControl.BackgroundProperty;
		setter175.Value = UiTheme.Brush(4284096296u);
		style56.Add(setter175);
		Setter setter176 = new Setter();
		setter176.Property = TemplatedControl.BorderBrushProperty;
		setter176.Value = UiTheme.Brush(4292371054u);
		style56.Add(setter176);
		Setter setter177 = new Setter();
		setter177.Property = TemplatedControl.ForegroundProperty;
		setter177.Value = UiTheme.Brush(4294957532u);
		style56.Add(setter177);
		styles56.Add(style56);
		Styles styles57 = app2.Styles;
		Style style57 = new Style();
		style57.Selector = ((Selector?)null).OfType(typeof(Button)).Class("start").Class("stop")
			.Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter178 = new Setter();
		setter178.Property = ContentPresenter.BackgroundProperty;
		setter178.Value = UiTheme.Brush(4285607998u);
		style57.Add(setter178);
		styles57.Add(style57);
		Styles styles58 = app2.Styles;
		Style style58 = new Style();
		style58.Selector = Selectors.Or(new List<Selector>
		{
			((Selector?)null).OfType(typeof(Button)).Class("start").Class("connect"),
			((Selector?)null).OfType(typeof(Button)).Class("connect")
		});
		Setter setter179 = new Setter();
		setter179.Property = TemplatedControl.BackgroundProperty;
		setter179.Value = UiTheme.Brush(4279385388u);
		style58.Add(setter179);
		Setter setter180 = new Setter();
		setter180.Property = TemplatedControl.BorderBrushProperty;
		setter180.Value = UiTheme.Brush(4282363514u);
		style58.Add(setter180);
		Setter setter181 = new Setter();
		setter181.Property = TemplatedControl.BorderThicknessProperty;
		setter181.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style58.Add(setter181);
		Setter setter182 = new Setter();
		setter182.Property = TemplatedControl.ForegroundProperty;
		setter182.Value = UiTheme.Brush(4291425757u);
		style58.Add(setter182);
		Setter setter183 = new Setter();
		setter183.Property = TemplatedControl.CornerRadiusProperty;
		setter183.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style58.Add(setter183);
		Setter setter184 = new Setter();
		setter184.Property = TemplatedControl.FontWeightProperty;
		setter184.Value = FontWeight.DemiBold;
		style58.Add(setter184);
		styles58.Add(style58);
		Styles styles59 = app2.Styles;
		Style style59 = new Style();
		style59.Selector = ((Selector?)null).OfType(typeof(Button)).Class("connect");
		Setter setter185 = new Setter();
		setter185.Property = TemplatedControl.PaddingProperty;
		setter185.Value = new Thickness(16.0, 8.0, 16.0, 8.0);
		style59.Add(setter185);
		styles59.Add(style59);
		Styles styles60 = app2.Styles;
		Style style60 = new Style();
		style60.Selector = Selectors.Or(new List<Selector>
		{
			((Selector?)null).OfType(typeof(Button)).Class("start").Class("connect")
				.Class(":pointerover")
				.Template()
				.OfType(typeof(ContentPresenter)),
			((Selector?)null).OfType(typeof(Button)).Class("connect").Class(":pointerover")
				.Template()
				.OfType(typeof(ContentPresenter))
		});
		Setter setter186 = new Setter();
		setter186.Property = ContentPresenter.BackgroundProperty;
		setter186.Value = UiTheme.Brush(4279783482u);
		style60.Add(setter186);
		Setter setter187 = new Setter();
		setter187.Property = ContentPresenter.BorderBrushProperty;
		setter187.Value = UiTheme.Brush(4284473504u);
		style60.Add(setter187);
		styles60.Add(style60);
		Styles styles61 = app2.Styles;
		Style style61 = new Style();
		style61.Selector = ((Selector?)null).OfType(typeof(Button)).Class("start").Class("busy");
		Setter setter188 = new Setter();
		setter188.Property = TemplatedControl.BackgroundProperty;
		setter188.Value = UiTheme.Brush(4282000404u);
		style61.Add(setter188);
		Setter setter189 = new Setter();
		setter189.Property = TemplatedControl.BorderBrushProperty;
		setter189.Value = UiTheme.Brush(4294932224u);
		style61.Add(setter189);
		Setter setter190 = new Setter();
		setter190.Property = TemplatedControl.ForegroundProperty;
		setter190.Value = UiTheme.Brush(4294955696u);
		style61.Add(setter190);
		styles61.Add(style61);
		Styles styles62 = app2.Styles;
		Style style62 = new Style();
		style62.Selector = ((Selector?)null).OfType(typeof(Grid)).Class("check");
		Setter setter191 = new Setter();
		setter191.Property = Layoutable.MarginProperty;
		setter191.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style62.Add(setter191);
		styles62.Add(style62);
		Styles styles63 = app2.Styles;
		Style style63 = new Style();
		style63.Selector = ((Selector?)null).OfType(typeof(Grid)).Class("check").Child()
			.OfType(typeof(StackPanel));
		Setter setter192 = new Setter();
		setter192.Property = Layoutable.MarginProperty;
		setter192.Value = new Thickness(0.0, 8.0, 0.0, 8.0);
		style63.Add(setter192);
		styles63.Add(style63);
		Styles styles64 = app2.Styles;
		Style style64 = new Style();
		style64.Selector = ((Selector?)null).OfType(typeof(Border)).Class("checkdot");
		Setter setter193 = new Setter();
		setter193.Property = Layoutable.WidthProperty;
		setter193.Value = 14.0;
		style64.Add(setter193);
		Setter setter194 = new Setter();
		setter194.Property = Layoutable.HeightProperty;
		setter194.Value = 14.0;
		style64.Add(setter194);
		Setter setter195 = new Setter();
		setter195.Property = Border.CornerRadiusProperty;
		setter195.Value = new CornerRadius(7.0, 7.0, 7.0, 7.0);
		style64.Add(setter195);
		Setter setter196 = new Setter();
		setter196.Property = Border.BorderThicknessProperty;
		setter196.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style64.Add(setter196);
		Setter setter197 = new Setter();
		setter197.Property = Border.BorderBrushProperty;
		setter197.Value = UiTheme.Brush(4284899928u);
		style64.Add(setter197);
		Setter setter198 = new Setter();
		setter198.Property = Layoutable.VerticalAlignmentProperty;
		setter198.Value = VerticalAlignment.Top;
		style64.Add(setter198);
		Setter setter199 = new Setter();
		setter199.Property = Layoutable.HorizontalAlignmentProperty;
		setter199.Value = HorizontalAlignment.Left;
		style64.Add(setter199);
		Setter setter200 = new Setter();
		setter200.Property = Layoutable.MarginProperty;
		setter200.Value = new Thickness(0.0, 12.0, 0.0, 0.0);
		style64.Add(setter200);
		styles64.Add(style64);
		Styles styles65 = app2.Styles;
		Style style65 = new Style();
		style65.Selector = ((Selector?)null).OfType(typeof(Border)).Class("checkdot").Class("ok");
		Setter setter201 = new Setter();
		setter201.Property = Border.BorderBrushProperty;
		setter201.Value = UiTheme.Brush(4284473504u);
		style65.Add(setter201);
		Setter setter202 = new Setter();
		setter202.Property = Border.BackgroundProperty;
		setter202.Value = UiTheme.Brush(4279909678u);
		style65.Add(setter202);
		styles65.Add(style65);
		Styles styles66 = app2.Styles;
		Style style66 = new Style();
		style66.Selector = ((Selector?)null).OfType(typeof(Border)).Class("checkdot").Class("bad");
		Setter setter203 = new Setter();
		setter203.Property = Border.BorderBrushProperty;
		setter203.Value = UiTheme.Brush(4294926189u);
		style66.Add(setter203);
		Setter setter204 = new Setter();
		setter204.Property = Border.BackgroundProperty;
		setter204.Value = UiTheme.Brush(4282194464u);
		style66.Add(setter204);
		styles66.Add(style66);
		Styles styles67 = app2.Styles;
		Style style67 = new Style();
		style67.Selector = ((Selector?)null).OfType(typeof(Border)).Class("checkdot").Class("wait");
		Setter setter205 = new Setter();
		setter205.Property = Border.BorderBrushProperty;
		setter205.Value = UiTheme.Brush(4294932224u);
		style67.Add(setter205);
		styles67.Add(style67);
		Styles styles68 = app2.Styles;
		Style style68 = new Style();
		style68.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("checktitle");
		Setter setter206 = new Setter();
		setter206.Property = TextBlock.ForegroundProperty;
		setter206.Value = UiTheme.Brush(4293321950u);
		style68.Add(setter206);
		Setter setter207 = new Setter();
		setter207.Property = TextBlock.FontSizeProperty;
		setter207.Value = 13.0;
		style68.Add(setter207);
		Setter setter208 = new Setter();
		setter208.Property = TextBlock.FontWeightProperty;
		setter208.Value = FontWeight.DemiBold;
		style68.Add(setter208);
		styles68.Add(style68);
		Styles styles69 = app2.Styles;
		Style style69 = new Style();
		style69.Selector = ((Selector?)null).OfType(typeof(Border)).Class("seg");
		Setter setter209 = new Setter();
		setter209.Property = Border.BorderBrushProperty;
		setter209.Value = UiTheme.Brush(4279980636u);
		style69.Add(setter209);
		Setter setter210 = new Setter();
		setter210.Property = Border.BorderThicknessProperty;
		setter210.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style69.Add(setter210);
		Setter setter211 = new Setter();
		setter211.Property = Border.CornerRadiusProperty;
		setter211.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style69.Add(setter211);
		Setter setter212 = new Setter();
		setter212.Property = Visual.ClipToBoundsProperty;
		setter212.Value = true;
		style69.Add(setter212);
		styles69.Add(style69);
		Styles styles70 = app2.Styles;
		Style style70 = new Style();
		style70.Selector = ((Selector?)null).OfType(typeof(Button)).Class("seg");
		Setter setter213 = new Setter();
		setter213.Property = TemplatedControl.BackgroundProperty;
		setter213.Value = UiTheme.Brush(4279050532u);
		style70.Add(setter213);
		Setter setter214 = new Setter();
		setter214.Property = TemplatedControl.BorderThicknessProperty;
		setter214.Value = new Thickness(0.0, 0.0, 0.0, 0.0);
		style70.Add(setter214);
		Setter setter215 = new Setter();
		setter215.Property = TemplatedControl.CornerRadiusProperty;
		setter215.Value = new CornerRadius(0.0, 0.0, 0.0, 0.0);
		style70.Add(setter215);
		Setter setter216 = new Setter();
		setter216.Property = TemplatedControl.PaddingProperty;
		setter216.Value = new Thickness(8.0, 4.0, 8.0, 4.0);
		style70.Add(setter216);
		Setter setter217 = new Setter();
		setter217.Property = TemplatedControl.FontSizeProperty;
		setter217.Value = 11.0;
		style70.Add(setter217);
		Setter setter218 = new Setter();
		setter218.Property = TemplatedControl.FontWeightProperty;
		setter218.Value = FontWeight.DemiBold;
		style70.Add(setter218);
		Setter setter219 = new Setter();
		setter219.Property = TemplatedControl.ForegroundProperty;
		setter219.Value = UiTheme.Brush(4287663232u);
		style70.Add(setter219);
		styles70.Add(style70);
		Styles styles71 = app2.Styles;
		Style style71 = new Style();
		style71.Selector = ((Selector?)null).OfType(typeof(Button)).Class("seg").Class("on");
		Setter setter220 = new Setter();
		setter220.Property = TemplatedControl.BackgroundProperty;
		setter220.Value = UiTheme.Brush(4278940806u);
		style71.Add(setter220);
		Setter setter221 = new Setter();
		setter221.Property = TemplatedControl.ForegroundProperty;
		setter221.Value = UiTheme.Brush(4294967295u);
		style71.Add(setter221);
		styles71.Add(style71);
		Styles styles72 = app2.Styles;
		Style style72 = new Style();
		style72.Selector = ((Selector?)null).OfType(typeof(Button)).Class("seg").Class(":pointerover")
			.Template()
			.OfType(typeof(ContentPresenter));
		Setter setter222 = new Setter();
		setter222.Property = TextElement.ForegroundProperty;
		setter222.Value = UiTheme.Brush(4293321950u);
		style72.Add(setter222);
		styles72.Add(style72);
		Styles styles73 = app2.Styles;
		Style style73 = new Style();
		style73.Selector = ((Selector?)null).OfType(typeof(Border)).Class("status");
		Setter setter223 = new Setter();
		setter223.Property = Border.BackgroundProperty;
		setter223.Value = UiTheme.Brush(4278652946u);
		style73.Add(setter223);
		Setter setter224 = new Setter();
		setter224.Property = Border.BorderBrushProperty;
		setter224.Value = UiTheme.Brush(4284899928u);
		style73.Add(setter224);
		Setter setter225 = new Setter();
		setter225.Property = Border.BorderThicknessProperty;
		setter225.Value = new Thickness(6.0, 2.0, 2.0, 2.0);
		style73.Add(setter225);
		Setter setter226 = new Setter();
		setter226.Property = Border.CornerRadiusProperty;
		setter226.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style73.Add(setter226);
		Setter setter227 = new Setter();
		setter227.Property = Decorator.PaddingProperty;
		setter227.Value = new Thickness(12.0, 8.0, 12.0, 8.0);
		style73.Add(setter227);
		Setter setter228 = new Setter();
		setter228.Property = Layoutable.MinHeightProperty;
		setter228.Value = 84.0;
		style73.Add(setter228);
		styles73.Add(style73);
		Styles styles74 = app2.Styles;
		Style style74 = new Style();
		style74.Selector = ((Selector?)null).OfType(typeof(Border)).Class("status").Class("ok");
		Setter setter229 = new Setter();
		setter229.Property = Border.BorderBrushProperty;
		setter229.Value = UiTheme.Brush(4284473504u);
		style74.Add(setter229);
		styles74.Add(style74);
		Styles styles75 = app2.Styles;
		Style style75 = new Style();
		style75.Selector = ((Selector?)null).OfType(typeof(Border)).Class("status").Class("warn");
		Setter setter230 = new Setter();
		setter230.Property = Border.BorderBrushProperty;
		setter230.Value = UiTheme.Brush(4294932224u);
		style75.Add(setter230);
		styles75.Add(style75);
		Styles styles76 = app2.Styles;
		Style style76 = new Style();
		style76.Selector = ((Selector?)null).OfType(typeof(Border)).Class("status").Class("bad");
		Setter setter231 = new Setter();
		setter231.Property = Border.BorderBrushProperty;
		setter231.Value = UiTheme.Brush(4294926189u);
		style76.Add(setter231);
		styles76.Add(style76);
		Styles styles77 = app2.Styles;
		Style style77 = new Style();
		style77.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("statusline");
		Setter setter232 = new Setter();
		setter232.Property = TextBlock.FontSizeProperty;
		setter232.Value = 17.0;
		style77.Add(setter232);
		Setter setter233 = new Setter();
		setter233.Property = TextBlock.FontWeightProperty;
		setter233.Value = FontWeight.DemiBold;
		style77.Add(setter233);
		Setter setter234 = new Setter();
		setter234.Property = TextBlock.ForegroundProperty;
		setter234.Value = UiTheme.Brush(4293321950u);
		style77.Add(setter234);
		styles77.Add(style77);
		Styles styles78 = app2.Styles;
		Style style78 = new Style();
		style78.Selector = ((Selector?)null).OfType(typeof(Border)).Class("status").Class("ok")
			.Descendant()
			.OfType(typeof(TextBlock))
			.Class("statusline");
		Setter setter235 = new Setter();
		setter235.Property = TextBlock.ForegroundProperty;
		setter235.Value = UiTheme.Brush(4284473504u);
		style78.Add(setter235);
		styles78.Add(style78);
		Styles styles79 = app2.Styles;
		Style style79 = new Style();
		style79.Selector = ((Selector?)null).OfType(typeof(Border)).Class("status").Class("warn")
			.Descendant()
			.OfType(typeof(TextBlock))
			.Class("statusline");
		Setter setter236 = new Setter();
		setter236.Property = TextBlock.ForegroundProperty;
		setter236.Value = UiTheme.Brush(4294932224u);
		style79.Add(setter236);
		styles79.Add(style79);
		Styles styles80 = app2.Styles;
		Style style80 = new Style();
		style80.Selector = ((Selector?)null).OfType(typeof(Border)).Class("status").Class("bad")
			.Descendant()
			.OfType(typeof(TextBlock))
			.Class("statusline");
		Setter setter237 = new Setter();
		setter237.Property = TextBlock.ForegroundProperty;
		setter237.Value = UiTheme.Brush(4294926189u);
		style80.Add(setter237);
		styles80.Add(style80);
		Styles styles81 = app2.Styles;
		Style style81 = new Style();
		style81.Selector = ((Selector?)null).OfType(typeof(Border)).Class("courserow");
		Setter setter238 = new Setter();
		setter238.Property = Border.BorderBrushProperty;
		setter238.Value = UiTheme.Brush(4278986026u);
		style81.Add(setter238);
		Setter setter239 = new Setter();
		setter239.Property = Border.BorderThicknessProperty;
		setter239.Value = new Thickness(0.0, 0.0, 0.0, 2.0);
		style81.Add(setter239);
		Setter setter240 = new Setter();
		setter240.Property = Decorator.PaddingProperty;
		setter240.Value = new Thickness(4.0, 6.0, 4.0, 6.0);
		style81.Add(setter240);
		styles81.Add(style81);
		Styles styles82 = app2.Styles;
		Style style82 = new Style();
		style82.Selector = ((Selector?)null).OfType(typeof(Border)).Class("courserow").Class("next");
		Setter setter241 = new Setter();
		setter241.Property = Border.BackgroundProperty;
		setter241.Value = UiTheme.Brush(4278854182u);
		style82.Add(setter241);
		styles82.Add(style82);
		Styles styles83 = app2.Styles;
		Style style83 = new Style();
		style83.Selector = ((Selector?)null).OfType(typeof(Border)).Class("courserow").Class("passed");
		Setter setter242 = new Setter();
		setter242.Property = Visual.OpacityProperty;
		setter242.Value = 0.6;
		style83.Add(setter242);
		styles83.Add(style83);
		Styles styles84 = app2.Styles;
		Style style84 = new Style();
		style84.Selector = ((Selector?)null).OfType(typeof(Border)).Class("person");
		Setter setter243 = new Setter();
		setter243.Property = Border.BorderBrushProperty;
		setter243.Value = UiTheme.Brush(4279980636u);
		style84.Add(setter243);
		Setter setter244 = new Setter();
		setter244.Property = Border.BorderThicknessProperty;
		setter244.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style84.Add(setter244);
		Setter setter245 = new Setter();
		setter245.Property = Border.CornerRadiusProperty;
		setter245.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style84.Add(setter245);
		Setter setter246 = new Setter();
		setter246.Property = Decorator.PaddingProperty;
		setter246.Value = new Thickness(6.0, 2.0, 6.0, 2.0);
		style84.Add(setter246);
		styles84.Add(style84);
		Styles styles85 = app2.Styles;
		Style style85 = new Style();
		style85.Selector = ((Selector?)null).OfType(typeof(Border)).Class("person").Class("me");
		Setter setter247 = new Setter();
		setter247.Property = Border.BorderBrushProperty;
		setter247.Value = UiTheme.Brush(4284277222u);
		style85.Add(setter247);
		styles85.Add(style85);
		Styles styles86 = app2.Styles;
		Style style86 = new Style();
		style86.Selector = ((Selector?)null).OfType(typeof(Border)).Class("divider");
		Setter setter248 = new Setter();
		setter248.Property = Layoutable.HeightProperty;
		setter248.Value = 1.0;
		style86.Add(setter248);
		Setter setter249 = new Setter();
		setter249.Property = Border.BackgroundProperty;
		setter249.Value = UiTheme.Brush(4279385927u);
		style86.Add(setter249);
		Setter setter250 = new Setter();
		setter250.Property = Layoutable.MarginProperty;
		setter250.Value = new Thickness(0.0, 2.0, 0.0, 2.0);
		style86.Add(setter250);
		styles86.Add(style86);
		Styles styles87 = app2.Styles;
		Style style87 = new Style();
		style87.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("feed");
		Setter setter251 = new Setter();
		setter251.Property = TextBlock.ForegroundProperty;
		setter251.Value = UiTheme.Brush(4293321950u);
		style87.Add(setter251);
		styles87.Add(style87);
		Styles styles88 = app2.Styles;
		Style style88 = new Style();
		style88.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("feed").Class("gold");
		Setter setter252 = new Setter();
		setter252.Property = TextBlock.ForegroundProperty;
		setter252.Value = UiTheme.Brush(4294938957u);
		style88.Add(setter252);
		styles88.Add(style88);
		Styles styles89 = app2.Styles;
		Style style89 = new Style();
		style89.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("section").Class("bad");
		Setter setter253 = new Setter();
		setter253.Property = TextBlock.ForegroundProperty;
		setter253.Value = UiTheme.Brush(4294926189u);
		style89.Add(setter253);
		styles89.Add(style89);
		Styles styles90 = app2.Styles;
		Style style90 = new Style();
		style90.Selector = ((Selector?)null).OfType(typeof(Border)).Class("kbd");
		Setter setter254 = new Setter();
		setter254.Property = Border.BackgroundProperty;
		setter254.Value = UiTheme.Brush(4278720282u);
		style90.Add(setter254);
		Setter setter255 = new Setter();
		setter255.Property = Border.BorderBrushProperty;
		setter255.Value = UiTheme.Brush(4279980636u);
		style90.Add(setter255);
		Setter setter256 = new Setter();
		setter256.Property = Border.BorderThicknessProperty;
		setter256.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style90.Add(setter256);
		Setter setter257 = new Setter();
		setter257.Property = Border.CornerRadiusProperty;
		setter257.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style90.Add(setter257);
		Setter setter258 = new Setter();
		setter258.Property = Decorator.PaddingProperty;
		setter258.Value = new Thickness(4.0, 0.0, 4.0, 0.0);
		style90.Add(setter258);
		styles90.Add(style90);
		Styles styles91 = app2.Styles;
		Style style91 = new Style();
		style91.Selector = ((Selector?)null).OfType(typeof(Border)).Class("sheet");
		Setter setter259 = new Setter();
		setter259.Property = Border.BackgroundProperty;
		setter259.Value = UiTheme.Brush(4278720025u);
		style91.Add(setter259);
		Setter setter260 = new Setter();
		setter260.Property = Border.BorderBrushProperty;
		setter260.Value = UiTheme.Brush(4279980636u);
		style91.Add(setter260);
		Setter setter261 = new Setter();
		setter261.Property = Border.BorderThicknessProperty;
		setter261.Value = new Thickness(2.0, 2.0, 2.0, 2.0);
		style91.Add(setter261);
		Setter setter262 = new Setter();
		setter262.Property = Border.CornerRadiusProperty;
		setter262.Value = new CornerRadius(6.0, 6.0, 6.0, 6.0);
		style91.Add(setter262);
		Setter setter263 = new Setter();
		setter263.Property = Decorator.PaddingProperty;
		setter263.Value = new Thickness(16.0, 16.0, 16.0, 16.0);
		style91.Add(setter263);
		styles91.Add(style91);
		Styles styles92 = app2.Styles;
		Style style92 = new Style();
		style92.Selector = ((Selector?)null).OfType(typeof(Border)).Class("sheet").Class("warn");
		Setter setter264 = new Setter();
		setter264.Property = Border.BorderBrushProperty;
		setter264.Value = UiTheme.Brush(4294932224u);
		style92.Add(setter264);
		styles92.Add(style92);
		Styles styles93 = app2.Styles;
		Style style93 = new Style();
		style93.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("sheettitle");
		Setter setter265 = new Setter();
		setter265.Property = TextBlock.ForegroundProperty;
		setter265.Value = UiTheme.Brush(4284277222u);
		style93.Add(setter265);
		Setter setter266 = new Setter();
		setter266.Property = TextBlock.FontSizeProperty;
		setter266.Value = 12.0;
		style93.Add(setter266);
		Setter setter267 = new Setter();
		setter267.Property = TextBlock.FontWeightProperty;
		setter267.Value = FontWeight.Bold;
		style93.Add(setter267);
		Setter setter268 = new Setter();
		setter268.Property = TextBlock.LetterSpacingProperty;
		setter268.Value = 1.6;
		style93.Add(setter268);
		styles93.Add(style93);
		Styles styles94 = app2.Styles;
		Style style94 = new Style();
		style94.Selector = ((Selector?)null).OfType(typeof(Border)).Class("sheet").Class("warn")
			.Descendant()
			.OfType(typeof(TextBlock))
			.Class("sheettitle");
		Setter setter269 = new Setter();
		setter269.Property = TextBlock.ForegroundProperty;
		setter269.Value = UiTheme.Brush(4294932224u);
		style94.Add(setter269);
		styles94.Add(style94);
		RouteBarLook.AddTo(app2.Styles);
		RouteBarLook.AddResources(app2.Resources);
		context.PopParent();
		if ((object)app is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(App P_0)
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
