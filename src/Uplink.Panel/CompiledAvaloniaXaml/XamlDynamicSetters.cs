using System;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace CompiledAvaloniaXaml;

[CompilerGenerated]
internal class XamlDynamicSetters
{
	public static void _003C_003EXamlDynamicSetter_1(ContentControl P_0, BindingPriority P_1, IBinding P_2)
	{
		if (P_2 != null)
		{
			IBinding binding = P_2;
			AvaloniaObjectExtensions.Bind(P_0, ContentControl.ContentProperty, binding);
		}
		else
		{
			object value = P_2;
			int priority = (int)P_1;
			P_0.SetValue(ContentControl.ContentProperty, value, (BindingPriority)priority);
		}
	}

	public static void _003C_003EXamlDynamicSetter_2(ContentPresenter P_0, BindingPriority P_1, IBinding P_2)
	{
		if (P_2 != null)
		{
			IBinding binding = P_2;
			AvaloniaObjectExtensions.Bind(P_0, ContentPresenter.ContentProperty, binding);
		}
		else
		{
			object value = P_2;
			int priority = (int)P_1;
			P_0.SetValue(ContentPresenter.ContentProperty, value, (BindingPriority)priority);
		}
	}

	public static void _003C_003EXamlDynamicSetter_3(Control P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, ToolTip.TipProperty, binding);
		}
		else
		{
			ToolTip.SetTip(P_0, P_1);
		}
	}

	public static void _003C_003EXamlDynamicSetter_4(StyledElement P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, StyledElement.DataContextProperty, binding);
		}
		else
		{
			P_0.DataContext = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_5(ContentControl P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, ContentControl.ContentProperty, binding);
		}
		else
		{
			P_0.Content = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_6(SelectingItemsControl P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, SelectingItemsControl.SelectedItemProperty, binding);
		}
		else
		{
			P_0.SelectedItem = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_7(ItemsControl P_0, object P_1)
	{
		if (P_1 is UnsetValueType)
		{
			P_0.SetValue(ItemsControl.ItemTemplateProperty, AvaloniaProperty.UnsetValue);
			return;
		}
		if (P_1 is IBinding)
		{
			IBinding binding = (IBinding)P_1;
			AvaloniaObjectExtensions.Bind(P_0, ItemsControl.ItemTemplateProperty, binding);
			return;
		}
		if (P_1 is IDataTemplate)
		{
			P_0.ItemTemplate = (IDataTemplate?)P_1;
			return;
		}
		if (P_1 == null)
		{
			P_0.ItemTemplate = (IDataTemplate?)P_1;
			return;
		}
		throw new InvalidCastException();
	}

	public static void _003C_003EXamlDynamicSetter_8(Button P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, Button.CommandParameterProperty, binding);
		}
		else
		{
			P_0.CommandParameter = P_1;
		}
	}
}
