using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data.Converters;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.Templates;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Platform.Storage;
using CompiledAvaloniaXaml;
using Uplink.MapEditor;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public class MapsView : UserControl, IMapFiles
{
	[CompilerGenerated]
	private class XamlClosure_7
	{
		public unsafe static object Build_1(IServiceProvider P_0)
		{
			XamlIlContext.Context<MapsView> context = CreateContext(P_0);
			DataTemplate dataTemplate;
			DataTemplate result = (dataTemplate = new DataTemplate());
			context.PushParent(dataTemplate);
			dataTemplate.DataType = typeof(PanelMapRow);
			dataTemplate.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&Build_2), context);
			context.PopParent();
			return result;
		}

		public static XamlIlContext.Context<MapsView> CreateContext(IServiceProvider P_0)
		{
			XamlIlContext.Context<MapsView> context = new XamlIlContext.Context<MapsView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FMapsView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/MapsView.axaml");
			if (P_0 != null)
			{
				object service = P_0.GetService(typeof(IRootObjectProvider));
				if (service != null)
				{
					service = ((IRootObjectProvider)service).RootObject;
					context.RootObject = (MapsView)service;
				}
			}
			return context;
		}

		public static object Build_2(IServiceProvider P_0)
		{
			XamlIlContext.Context<MapsView> context = CreateContext(P_0);
			context.IntermediateRoot = new Border();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			Border border = (Border)obj;
			context.PushParent(border);
			border.BorderBrush = new ImmutableSolidColorBrush(4278986026u);
			border.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
			border.Padding = new Thickness(0.0, 6.0, 0.0, 6.0);
			StackPanel stackPanel2;
			StackPanel stackPanel = (stackPanel2 = new StackPanel());
			((ISupportInitialize)stackPanel).BeginInit();
			border.Child = stackPanel;
			StackPanel stackPanel4;
			StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
			context.PushParent(stackPanel4);
			stackPanel4.Spacing = 4.0;
			Controls children = stackPanel4.Children;
			TextBlock textBlock2;
			TextBlock textBlock = (textBlock2 = new TextBlock());
			((ISupportInitialize)textBlock).BeginInit();
			children.Add(textBlock);
			TextBlock textBlock4;
			TextBlock textBlock3 = (textBlock4 = textBlock2);
			context.PushParent(textBlock4);
			TextBlock textBlock5 = textBlock4;
			textBlock5.Classes.Add("value");
			textBlock5.FontSize = 12.5;
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002ETitle_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock5, textProperty, binding);
			textBlock5.TextTrimming = TextTrimming.CharacterEllipsis;
			context.PopParent();
			((ISupportInitialize)textBlock3).EndInit();
			Controls children2 = stackPanel4.Children;
			TextBlock textBlock7;
			TextBlock textBlock6 = (textBlock7 = new TextBlock());
			((ISupportInitialize)textBlock6).BeginInit();
			children2.Add(textBlock6);
			TextBlock textBlock8 = (textBlock4 = textBlock7);
			context.PushParent(textBlock4);
			TextBlock textBlock9 = textBlock4;
			textBlock9.Classes.Add("label");
			textBlock9.FontSize = 11.0;
			StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EDetail_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock9, textProperty2, binding2);
			textBlock9.TextWrapping = TextWrapping.Wrap;
			context.PopParent();
			((ISupportInitialize)textBlock8).EndInit();
			Controls children3 = stackPanel4.Children;
			WrapPanel wrapPanel2;
			WrapPanel wrapPanel = (wrapPanel2 = new WrapPanel());
			((ISupportInitialize)wrapPanel).BeginInit();
			children3.Add(wrapPanel);
			WrapPanel wrapPanel4;
			WrapPanel wrapPanel3 = (wrapPanel4 = wrapPanel2);
			context.PushParent(wrapPanel4);
			wrapPanel4.Orientation = Orientation.Horizontal;
			Controls children4 = wrapPanel4.Children;
			Button button2;
			Button button = (button2 = new Button());
			((ISupportInitialize)button).BeginInit();
			children4.Add(button);
			Button button4;
			Button button3 = (button4 = button2);
			context.PushParent(button4);
			Button button5 = button4;
			button5.Classes.Add("ghost");
			button5.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EEditText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = ContentControl.ContentProperty;
			CompiledBindingExtension compiledBindingExtension4 = compiledBindingExtension3.ProvideValue(context);
			context.ProvideTargetProperty = null;
			XamlDynamicSetters._003C_003EXamlDynamicSetter_5(button5, compiledBindingExtension4);
			StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
			CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EEditCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Button.CommandProperty;
			CompiledBindingExtension binding3 = compiledBindingExtension5.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button5, commandProperty, binding3);
			context.PopParent();
			((ISupportInitialize)button3).EndInit();
			Controls children5 = wrapPanel4.Children;
			Button button7;
			Button button6 = (button7 = new Button());
			((ISupportInitialize)button6).BeginInit();
			children5.Add(button6);
			Button button8 = (button4 = button7);
			context.PushParent(button4);
			Button button9 = button4;
			button9.Classes.Add("ghost");
			button9.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			button9.Content = "Export...";
			StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
			CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EExportCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Button.CommandProperty;
			CompiledBindingExtension binding4 = compiledBindingExtension6.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button9, commandProperty2, binding4);
			context.PopParent();
			((ISupportInitialize)button8).EndInit();
			Controls children6 = wrapPanel4.Children;
			Button button11;
			Button button10 = (button11 = new Button());
			((ISupportInitialize)button10).BeginInit();
			children6.Add(button10);
			Button button12 = (button4 = button11);
			context.PushParent(button4);
			Button button13 = button4;
			button13.Classes.Add("ghost");
			button13.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			button13.Content = "Share into the lobby";
			StyledProperty<ICommand?> commandProperty3 = Button.CommandProperty;
			CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EShareCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Button.CommandProperty;
			CompiledBindingExtension binding5 = compiledBindingExtension7.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button13, commandProperty3, binding5);
			StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
			CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002ECanShare_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Visual.IsVisibleProperty;
			CompiledBindingExtension binding6 = compiledBindingExtension8.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button13, isVisibleProperty, binding6);
			context.PopParent();
			((ISupportInitialize)button12).EndInit();
			Controls children7 = wrapPanel4.Children;
			Button button15;
			Button button14 = (button15 = new Button());
			((ISupportInitialize)button14).BeginInit();
			children7.Add(button14);
			Button button16 = (button4 = button15);
			context.PushParent(button4);
			Button button17 = button4;
			button17.Classes.Add("ghost");
			button17.Classes.Add("stop");
			button17.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			CompiledBindingExtension compiledBindingExtension9 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EDeleteText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = ContentControl.ContentProperty;
			CompiledBindingExtension compiledBindingExtension10 = compiledBindingExtension9.ProvideValue(context);
			context.ProvideTargetProperty = null;
			XamlDynamicSetters._003C_003EXamlDynamicSetter_5(button17, compiledBindingExtension10);
			StyledProperty<ICommand?> commandProperty4 = Button.CommandProperty;
			CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EDeleteCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Button.CommandProperty;
			CompiledBindingExtension binding7 = compiledBindingExtension11.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button17, commandProperty4, binding7);
			StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
			CompiledBindingExtension compiledBindingExtension12 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EIsMine_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Visual.IsVisibleProperty;
			CompiledBindingExtension binding8 = compiledBindingExtension12.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button17, isVisibleProperty2, binding8);
			context.PopParent();
			((ISupportInitialize)button16).EndInit();
			Controls children8 = wrapPanel4.Children;
			Button button19;
			Button button18 = (button19 = new Button());
			((ISupportInitialize)button18).BeginInit();
			children8.Add(button18);
			Button button20 = (button4 = button19);
			context.PushParent(button4);
			Button button21 = button4;
			button21.Classes.Add("ghost");
			button21.Classes.Add("stop");
			button21.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
			CompiledBindingExtension compiledBindingExtension13 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EUnshareText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = ContentControl.ContentProperty;
			CompiledBindingExtension compiledBindingExtension14 = compiledBindingExtension13.ProvideValue(context);
			context.ProvideTargetProperty = null;
			XamlDynamicSetters._003C_003EXamlDynamicSetter_5(button21, compiledBindingExtension14);
			StyledProperty<ICommand?> commandProperty5 = Button.CommandProperty;
			CompiledBindingExtension compiledBindingExtension15 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002EUnshareCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Button.CommandProperty;
			CompiledBindingExtension binding9 = compiledBindingExtension15.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button21, commandProperty5, binding9);
			StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
			CompiledBindingExtension compiledBindingExtension16 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPanelMapRow_002CUplink_002EPanel_002ECanUnshare_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = Visual.IsVisibleProperty;
			CompiledBindingExtension binding10 = compiledBindingExtension16.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(button21, isVisibleProperty3, binding10);
			context.PopParent();
			((ISupportInitialize)button20).EndInit();
			context.PopParent();
			((ISupportInitialize)wrapPanel3).EndInit();
			context.PopParent();
			((ISupportInitialize)stackPanel3).EndInit();
			context.PopParent();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_3(IServiceProvider P_0)
		{
			XamlIlContext.Context<MapsView> context = CreateContext(P_0);
			context.IntermediateRoot = new TextBlock();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			TextBlock textBlock = (TextBlock)obj;
			context.PushParent(textBlock);
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EPlacesChoice_002CUplink_002EPanel_002ELabel_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
			context.ProvideTargetProperty = TextBlock.TextProperty;
			CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
			context.ProvideTargetProperty = null;
			AvaloniaObjectExtensions.Bind(textBlock, textProperty, binding);
			context.PopParent();
			((ISupportInitialize)obj).EndInit();
			return obj;
		}

		public static object Build_4(IServiceProvider P_0)
		{
			XamlIlContext.Context<MapsView> context = CreateContext(P_0);
			context.IntermediateRoot = new TextBlock();
			object obj = context.IntermediateRoot;
			((ISupportInitialize)obj).BeginInit();
			TextBlock textBlock = (TextBlock)obj;
			context.PushParent(textBlock);
			StyledProperty<string?> textProperty = TextBlock.TextProperty;
			CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ELobbyChoice_002CUplink_002EPanel_002EName_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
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

	public MapsView()
	{
		InitializeComponent();
		DataContextChanged += (object? _, EventArgs _) =>
		{
			if (DataContext is MapsViewModel mapsViewModel)
			{
				mapsViewModel.Files = this;
				mapsViewModel.OpenEditor = (MapEditorSession session) =>
				{
					MapEditorWindow mapEditorWindow = new MapEditorWindow
					{
						DataContext = session
					};
					if (TopLevel.GetTopLevel(this) is Window owner)
					{
						mapEditorWindow.Show(owner);
					}
					else
					{
						mapEditorWindow.Show();
					}
				};
			}
		};
	}

	public async Task<(string Name, byte[] Bytes)?> OpenAsync(string title, string extension)
	{
		TopLevel topLevel = TopLevel.GetTopLevel(this);
		if (topLevel == null)
		{
			return null;
		}
		IReadOnlyList<IStorageFile> files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = title,
			AllowMultiple = false,
			FileTypeFilter = new _003C_003Ez__ReadOnlySingleElementList<FilePickerFileType>(new FilePickerFileType(extension)
			{
				Patterns = new _003C_003Ez__ReadOnlySingleElementList<string>("*" + extension)
			})
		});
		if (files.Count == 0)
		{
			return null;
		}
		(string Name, byte[] Bytes)? result;
		await using (Stream stream = await files[0].OpenReadAsync())
		{
			if (stream.CanSeek && stream.Length > 33554432)
			{
				result = (files[0].Name, Array.Empty<byte>());
			}
			else
			{
				using MemoryStream buffer = new MemoryStream();
				await stream.CopyToAsync(buffer);
				result = (files[0].Name, buffer.ToArray());
			}
		}
		return result;
	}

	public async Task<bool> SaveAsync(string title, string suggestedName, byte[] bytes)
	{
		TopLevel topLevel = TopLevel.GetTopLevel(this);
		if (topLevel == null)
		{
			return false;
		}
		IStorageFile storageFile = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
		{
			Title = title,
			SuggestedFileName = suggestedName,
			DefaultExtension = Path.GetExtension(suggestedName)
		});
		if (storageFile == null)
		{
			return false;
		}
		bool result;
		await using (Stream stream = await storageFile.OpenWriteAsync())
		{
			stream.SetLength(0L);
			await stream.WriteAsync(bytes);
			result = true;
		}
		return result;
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
	private unsafe static void _0021XamlIlPopulate(IServiceProvider P_0, MapsView P_1)
	{
		XamlIlContext.Context<MapsView> context = new XamlIlContext.Context<MapsView>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FMapsView_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/MapsView.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		((ResourceDictionary)P_1.Resources).AddDeferred((object)"MapRow", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_7.Build_1), context));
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
		stackPanel9.Spacing = 8.0;
		Controls children2 = stackPanel9.Children;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		children2.Add(textBlock);
		textBlock2.Classes.Add("section");
		textBlock2.Text = "MY MAPS";
		((ISupportInitialize)textBlock2).EndInit();
		Controls children3 = stackPanel9.Children;
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = new TextBlock());
		((ISupportInitialize)textBlock3).BeginInit();
		children3.Add(textBlock3);
		textBlock4.Classes.Add("label");
		textBlock4.TextWrapping = TextWrapping.Wrap;
		textBlock4.Text = "Yours to change. Race on one in Race mode, share one into a lobby, or export it as a .pfmap for an official to import into the Core.";
		((ISupportInitialize)textBlock4).EndInit();
		Controls children4 = stackPanel9.Children;
		WrapPanel wrapPanel2;
		WrapPanel wrapPanel = (wrapPanel2 = new WrapPanel());
		((ISupportInitialize)wrapPanel).BeginInit();
		children4.Add(wrapPanel);
		WrapPanel wrapPanel4;
		WrapPanel wrapPanel3 = (wrapPanel4 = wrapPanel2);
		context.PushParent(wrapPanel4);
		wrapPanel4.Orientation = Orientation.Horizontal;
		Controls children5 = wrapPanel4.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children5.Add(button);
		Button button4;
		Button button3 = (button4 = button2);
		context.PushParent(button4);
		Button button5 = button4;
		button5.Classes.Add("ghost");
		button5.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
		button5.Content = "New map";
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002ENewCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button5, commandProperty, binding);
		context.PopParent();
		((ISupportInitialize)button3).EndInit();
		Controls children6 = wrapPanel4.Children;
		Button button7;
		Button button6 = (button7 = new Button());
		((ISupportInitialize)button6).BeginInit();
		children6.Add(button6);
		Button button8 = (button4 = button7);
		context.PushParent(button4);
		Button button9 = button4;
		button9.Classes.Add("ghost");
		button9.Margin = new Thickness(0.0, 0.0, 6.0, 4.0);
		button9.Content = "Import a map...";
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EImportCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button9, commandProperty2, binding2);
		context.PopParent();
		((ISupportInitialize)button8).EndInit();
		context.PopParent();
		((ISupportInitialize)wrapPanel3).EndInit();
		Controls children7 = stackPanel9.Children;
		Grid grid2;
		Grid grid = (grid2 = new Grid());
		((ISupportInitialize)grid).BeginInit();
		children7.Add(grid);
		Grid grid4;
		Grid grid3 = (grid4 = grid2);
		context.PushParent(grid4);
		Grid grid5 = grid4;
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 2;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid5.ColumnDefinitions = columnDefinitions;
		grid5.ColumnSpacing = 6.0;
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EHasPlaces_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(grid5, isVisibleProperty, binding3);
		Controls children8 = grid5.Children;
		ComboBox comboBox2;
		ComboBox comboBox = (comboBox2 = new ComboBox());
		((ISupportInitialize)comboBox).BeginInit();
		children8.Add(comboBox);
		ComboBox comboBox4;
		ComboBox comboBox3 = (comboBox4 = comboBox2);
		context.PushParent(comboBox4);
		ComboBox comboBox5 = comboBox4;
		Grid.SetColumn(comboBox5, 0);
		StyledProperty<IEnumerable?> itemsSourceProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EPlaceContainers_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox5, itemsSourceProperty, binding4);
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EPlacesFrom_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension6 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox5, compiledBindingExtension6);
		comboBox5.HorizontalAlignment = HorizontalAlignment.Stretch;
		DataTemplate dataTemplate;
		DataTemplate itemTemplate = (dataTemplate = new DataTemplate());
		context.PushParent(dataTemplate);
		DataTemplate dataTemplate2 = dataTemplate;
		dataTemplate2.DataType = typeof(PlacesChoice);
		dataTemplate2.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_7.Build_3), context);
		context.PopParent();
		comboBox5.ItemTemplate = itemTemplate;
		context.PopParent();
		((ISupportInitialize)comboBox3).EndInit();
		Controls children9 = grid5.Children;
		Button button11;
		Button button10 = (button11 = new Button());
		((ISupportInitialize)button10).BeginInit();
		children9.Add(button10);
		Button button12 = (button4 = button11);
		context.PushParent(button4);
		Button button13 = button4;
		Grid.SetColumn(button13, 1);
		button13.Classes.Add("ghost");
		button13.Content = "New map from these places";
		StyledProperty<ICommand?> commandProperty3 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002ENewFromPlacesCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button13, commandProperty3, binding5);
		context.PopParent();
		((ISupportInitialize)button12).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		Controls children10 = stackPanel9.Children;
		TextBlock textBlock6;
		TextBlock textBlock5 = (textBlock6 = new TextBlock());
		((ISupportInitialize)textBlock5).BeginInit();
		children10.Add(textBlock5);
		TextBlock textBlock8;
		TextBlock textBlock7 = (textBlock8 = textBlock6);
		context.PushParent(textBlock8);
		TextBlock textBlock9 = textBlock8;
		textBlock9.Classes.Add("label");
		textBlock9.FontSize = 11.0;
		textBlock9.TextWrapping = TextWrapping.Wrap;
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Not().Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EHasPlaces_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding6 = compiledBindingExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock9, isVisibleProperty2, binding6);
		textBlock9.Text = "Mark places in the game with the mark key, and a map can be made of them here.";
		context.PopParent();
		((ISupportInitialize)textBlock7).EndInit();
		Controls children11 = stackPanel9.Children;
		Grid grid7;
		Grid grid6 = (grid7 = new Grid());
		((ISupportInitialize)grid6).BeginInit();
		children11.Add(grid6);
		Grid grid8 = (grid4 = grid7);
		context.PushParent(grid4);
		Grid grid9 = grid4;
		ColumnDefinitions columnDefinitions2 = new ColumnDefinitions();
		columnDefinitions2.Capacity = 3;
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(8.0, GridUnitType.Pixel)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid9.ColumnDefinitions = columnDefinitions2;
		StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension9 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EInALobby_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding7 = compiledBindingExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(grid9, isVisibleProperty3, binding7);
		Controls children12 = grid9.Children;
		TextBlock textBlock11;
		TextBlock textBlock10 = (textBlock11 = new TextBlock());
		((ISupportInitialize)textBlock10).BeginInit();
		children12.Add(textBlock10);
		Grid.SetColumn(textBlock11, 0);
		textBlock11.Classes.Add("label");
		textBlock11.Text = "share into";
		textBlock11.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock11).EndInit();
		Controls children13 = grid9.Children;
		ComboBox comboBox7;
		ComboBox comboBox6 = (comboBox7 = new ComboBox());
		((ISupportInitialize)comboBox6).BeginInit();
		children13.Add(comboBox6);
		ComboBox comboBox8 = (comboBox4 = comboBox7);
		context.PushParent(comboBox4);
		ComboBox comboBox9 = comboBox4;
		Grid.SetColumn(comboBox9, 2);
		StyledProperty<IEnumerable?> itemsSourceProperty2 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension10 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002ELobbies_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding8 = compiledBindingExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(comboBox9, itemsSourceProperty2, binding8);
		CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EShareInto_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = SelectingItemsControl.SelectedItemProperty;
		CompiledBindingExtension compiledBindingExtension12 = compiledBindingExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_6(comboBox9, compiledBindingExtension12);
		comboBox9.HorizontalAlignment = HorizontalAlignment.Stretch;
		DataTemplate itemTemplate2 = (dataTemplate = new DataTemplate());
		context.PushParent(dataTemplate);
		DataTemplate dataTemplate3 = dataTemplate;
		dataTemplate3.DataType = typeof(LobbyChoice);
		dataTemplate3.Content = XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<Control>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_7.Build_4), context);
		context.PopParent();
		comboBox9.ItemTemplate = itemTemplate2;
		context.PopParent();
		((ISupportInitialize)comboBox8).EndInit();
		context.PopParent();
		((ISupportInitialize)grid8).EndInit();
		Controls children14 = stackPanel9.Children;
		TextBlock textBlock13;
		TextBlock textBlock12 = (textBlock13 = new TextBlock());
		((ISupportInitialize)textBlock12).BeginInit();
		children14.Add(textBlock12);
		TextBlock textBlock14 = (textBlock8 = textBlock13);
		context.PushParent(textBlock8);
		TextBlock textBlock15 = textBlock8;
		textBlock15.Classes.Add("label");
		textBlock15.FontSize = 11.0;
		textBlock15.Text = "None yet.";
		StyledProperty<bool> isVisibleProperty4 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension13 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Not().Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EHasMine_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding9 = compiledBindingExtension13.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock15, isVisibleProperty4, binding9);
		context.PopParent();
		((ISupportInitialize)textBlock14).EndInit();
		Controls children15 = stackPanel9.Children;
		ItemsControl itemsControl2;
		ItemsControl itemsControl = (itemsControl2 = new ItemsControl());
		((ISupportInitialize)itemsControl).BeginInit();
		children15.Add(itemsControl);
		ItemsControl itemsControl4;
		ItemsControl itemsControl3 = (itemsControl4 = itemsControl2);
		context.PushParent(itemsControl4);
		ItemsControl itemsControl5 = itemsControl4;
		StyledProperty<IEnumerable?> itemsSourceProperty3 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension14 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EMine_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding10 = compiledBindingExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(itemsControl5, itemsSourceProperty3, binding10);
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension("MapRow");
		context.ProvideTargetProperty = ItemsControl.ItemTemplateProperty;
		object? obj = staticResourceExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_7(itemsControl5, obj);
		context.PopParent();
		((ISupportInitialize)itemsControl3).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel8).EndInit();
		context.PopParent();
		((ISupportInitialize)border3).EndInit();
		Controls children16 = stackPanel5.Children;
		Border border7;
		Border border6 = (border7 = new Border());
		((ISupportInitialize)border6).BeginInit();
		children16.Add(border6);
		Border border8 = (border4 = border7);
		context.PushParent(border4);
		Border border9 = border4;
		border9.Classes.Add("card");
		StyledProperty<bool> isVisibleProperty5 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension15 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EHasFromTheCore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding11 = compiledBindingExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border9, isVisibleProperty5, binding11);
		StackPanel stackPanel11;
		StackPanel stackPanel10 = (stackPanel11 = new StackPanel());
		((ISupportInitialize)stackPanel10).BeginInit();
		border9.Child = stackPanel10;
		StackPanel stackPanel12 = (stackPanel4 = stackPanel11);
		context.PushParent(stackPanel4);
		StackPanel stackPanel13 = stackPanel4;
		stackPanel13.Spacing = 8.0;
		Controls children17 = stackPanel13.Children;
		TextBlock textBlock17;
		TextBlock textBlock16 = (textBlock17 = new TextBlock());
		((ISupportInitialize)textBlock16).BeginInit();
		children17.Add(textBlock16);
		textBlock17.Classes.Add("section");
		textBlock17.Text = "THE CORE'S MAPS";
		((ISupportInitialize)textBlock17).EndInit();
		Controls children18 = stackPanel13.Children;
		TextBlock textBlock19;
		TextBlock textBlock18 = (textBlock19 = new TextBlock());
		((ISupportInitialize)textBlock18).BeginInit();
		children18.Add(textBlock18);
		textBlock19.Classes.Add("label");
		textBlock19.TextWrapping = TextWrapping.Wrap;
		textBlock19.Text = "Every racer on this Core may race on these. Only an official changes them, through Control - copy one to make a version of your own.";
		((ISupportInitialize)textBlock19).EndInit();
		Controls children19 = stackPanel13.Children;
		ItemsControl itemsControl7;
		ItemsControl itemsControl6 = (itemsControl7 = new ItemsControl());
		((ISupportInitialize)itemsControl6).BeginInit();
		children19.Add(itemsControl6);
		ItemsControl itemsControl8 = (itemsControl4 = itemsControl7);
		context.PushParent(itemsControl4);
		ItemsControl itemsControl9 = itemsControl4;
		StyledProperty<IEnumerable?> itemsSourceProperty4 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension16 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EFromTheCore_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding12 = compiledBindingExtension16.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(itemsControl9, itemsSourceProperty4, binding12);
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension("MapRow");
		context.ProvideTargetProperty = ItemsControl.ItemTemplateProperty;
		object? obj2 = staticResourceExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_7(itemsControl9, obj2);
		context.PopParent();
		((ISupportInitialize)itemsControl8).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel12).EndInit();
		context.PopParent();
		((ISupportInitialize)border8).EndInit();
		Controls children20 = stackPanel5.Children;
		Border border11;
		Border border10 = (border11 = new Border());
		((ISupportInitialize)border10).BeginInit();
		children20.Add(border10);
		Border border12 = (border4 = border11);
		context.PushParent(border4);
		Border border13 = border4;
		border13.Classes.Add("card");
		StyledProperty<bool> isVisibleProperty6 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension17 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EHasInLobbies_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding13 = compiledBindingExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border13, isVisibleProperty6, binding13);
		StackPanel stackPanel15;
		StackPanel stackPanel14 = (stackPanel15 = new StackPanel());
		((ISupportInitialize)stackPanel14).BeginInit();
		border13.Child = stackPanel14;
		StackPanel stackPanel16 = (stackPanel4 = stackPanel15);
		context.PushParent(stackPanel4);
		StackPanel stackPanel17 = stackPanel4;
		stackPanel17.Spacing = 8.0;
		Controls children21 = stackPanel17.Children;
		TextBlock textBlock21;
		TextBlock textBlock20 = (textBlock21 = new TextBlock());
		((ISupportInitialize)textBlock20).BeginInit();
		children21.Add(textBlock20);
		textBlock21.Classes.Add("section");
		textBlock21.Text = "SHARED IN YOUR LOBBIES";
		((ISupportInitialize)textBlock21).EndInit();
		Controls children22 = stackPanel17.Children;
		TextBlock textBlock23;
		TextBlock textBlock22 = (textBlock23 = new TextBlock());
		((ISupportInitialize)textBlock22).BeginInit();
		children22.Add(textBlock22);
		textBlock23.Classes.Add("label");
		textBlock23.TextWrapping = TextWrapping.Wrap;
		textBlock23.Text = "Maps members shared into a lobby you are in. Whoever shared one, or the lobby's host, may take it out; share a new version of your own to change it.";
		((ISupportInitialize)textBlock23).EndInit();
		Controls children23 = stackPanel17.Children;
		ItemsControl itemsControl11;
		ItemsControl itemsControl10 = (itemsControl11 = new ItemsControl());
		((ISupportInitialize)itemsControl10).BeginInit();
		children23.Add(itemsControl10);
		ItemsControl itemsControl12 = (itemsControl4 = itemsControl11);
		context.PushParent(itemsControl4);
		ItemsControl itemsControl13 = itemsControl4;
		StyledProperty<IEnumerable?> itemsSourceProperty5 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension18 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EInLobbies_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding14 = compiledBindingExtension18.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(itemsControl13, itemsSourceProperty5, binding14);
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension("MapRow");
		context.ProvideTargetProperty = ItemsControl.ItemTemplateProperty;
		object? obj3 = staticResourceExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_7(itemsControl13, obj3);
		context.PopParent();
		((ISupportInitialize)itemsControl12).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel16).EndInit();
		context.PopParent();
		((ISupportInitialize)border12).EndInit();
		Controls children24 = stackPanel5.Children;
		Border border15;
		Border border14 = (border15 = new Border());
		((ISupportInitialize)border14).BeginInit();
		children24.Add(border14);
		Border border16 = (border4 = border15);
		context.PushParent(border4);
		Border border17 = border4;
		border17.Classes.Add("card");
		StyledProperty<bool> isVisibleProperty7 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension19 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EHasShipped_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding15 = compiledBindingExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border17, isVisibleProperty7, binding15);
		StackPanel stackPanel19;
		StackPanel stackPanel18 = (stackPanel19 = new StackPanel());
		((ISupportInitialize)stackPanel18).BeginInit();
		border17.Child = stackPanel18;
		StackPanel stackPanel20 = (stackPanel4 = stackPanel19);
		context.PushParent(stackPanel4);
		StackPanel stackPanel21 = stackPanel4;
		stackPanel21.Spacing = 8.0;
		Controls children25 = stackPanel21.Children;
		TextBlock textBlock25;
		TextBlock textBlock24 = (textBlock25 = new TextBlock());
		((ISupportInitialize)textBlock24).BeginInit();
		children25.Add(textBlock24);
		textBlock25.Classes.Add("section");
		textBlock25.Text = "SHIPPED WITH THE PANEL";
		((ISupportInitialize)textBlock25).EndInit();
		Controls children26 = stackPanel21.Children;
		ItemsControl itemsControl15;
		ItemsControl itemsControl14 = (itemsControl15 = new ItemsControl());
		((ISupportInitialize)itemsControl14).BeginInit();
		children26.Add(itemsControl14);
		ItemsControl itemsControl16 = (itemsControl4 = itemsControl15);
		context.PushParent(itemsControl4);
		ItemsControl itemsControl17 = itemsControl4;
		StyledProperty<IEnumerable?> itemsSourceProperty6 = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension compiledBindingExtension20 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EShipped_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ItemsControl.ItemsSourceProperty;
		CompiledBindingExtension binding16 = compiledBindingExtension20.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(itemsControl17, itemsSourceProperty6, binding16);
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension("MapRow");
		context.ProvideTargetProperty = ItemsControl.ItemTemplateProperty;
		object? obj4 = staticResourceExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_7(itemsControl17, obj4);
		context.PopParent();
		((ISupportInitialize)itemsControl16).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel20).EndInit();
		context.PopParent();
		((ISupportInitialize)border16).EndInit();
		Controls children27 = stackPanel5.Children;
		TextBlock textBlock27;
		TextBlock textBlock26 = (textBlock27 = new TextBlock());
		((ISupportInitialize)textBlock26).BeginInit();
		children27.Add(textBlock26);
		TextBlock textBlock28 = (textBlock8 = textBlock27);
		context.PushParent(textBlock8);
		TextBlock textBlock29 = textBlock8;
		textBlock29.Classes.Add("warn");
		textBlock29.FontSize = 11.0;
		textBlock29.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension21 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EProblems_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding17 = compiledBindingExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock29, textProperty, binding17);
		StyledProperty<bool> isVisibleProperty8 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension22 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002EProblems_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Converter = StringConverters.IsNotNullOrEmpty
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding18 = compiledBindingExtension22.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock29, isVisibleProperty8, binding18);
		context.PopParent();
		((ISupportInitialize)textBlock28).EndInit();
		Controls children28 = stackPanel5.Children;
		TextBlock textBlock31;
		TextBlock textBlock30 = (textBlock31 = new TextBlock());
		((ISupportInitialize)textBlock30).BeginInit();
		children28.Add(textBlock30);
		TextBlock textBlock32 = (textBlock8 = textBlock31);
		context.PushParent(textBlock8);
		TextBlock textBlock33 = textBlock8;
		textBlock33.Classes.Add("label");
		textBlock33.FontSize = 11.0;
		textBlock33.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension23 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002EMapsViewModel_002CUplink_002EPanel_002ENote_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding19 = compiledBindingExtension23.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock33, textProperty2, binding19);
		context.PopParent();
		((ISupportInitialize)textBlock32).EndInit();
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
	private static void _0021XamlIlPopulateTrampoline(MapsView P_0)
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
