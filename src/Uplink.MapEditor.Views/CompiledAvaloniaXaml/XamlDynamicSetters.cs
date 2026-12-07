using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace CompiledAvaloniaXaml;

[CompilerGenerated]
internal class XamlDynamicSetters
{
	public static void _003C_003EXamlDynamicSetter_1(StyledElement P_0, CompiledBindingExtension P_1)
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

	public static void _003C_003EXamlDynamicSetter_2(ContentControl P_0, CompiledBindingExtension P_1)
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
}
