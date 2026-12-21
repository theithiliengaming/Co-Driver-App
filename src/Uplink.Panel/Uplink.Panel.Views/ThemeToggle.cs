using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace Uplink.Panel.Views;

/// <summary>
/// The Light Mode toggle (title bar and Settings ▸ General ▸ Appearance). The look is set when Co-Driver starts, so
/// flipping it saves the choice and restarts Co-Driver straight away.
/// </summary>
public static class ThemeToggle
{
	public static CheckBox Make(bool compact, TextBlock? note = null)
	{
		CheckBox toggle = new CheckBox { Content = compact ? "☀ Light" : "Light Mode", IsChecked = UiTheme.Light, VerticalAlignment = VerticalAlignment.Center };
		ToolTip.SetTip(toggle, "Light or dark look. Co-Driver restarts to switch (don't use it during a race). The Game HUD and overlay stay dark.");
		TextBlock say = note ?? new TextBlock();
		toggle.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			bool light = toggle.IsChecked == true;
			if (light == UiTheme.Light) return;
			if (!UiTheme.Save(light))
			{
				say.Text = "Could not save the choice (appearance.json isn't writable).";
				toggle.IsChecked = UiTheme.Light;
				return;
			}
			say.Text = (light ? "Light" : "Dark") + " - restarting Co-Driver…";
			SettingsView.RestartUplink(say);
		};
		return toggle;
	}
}
