using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>The "Nav to" pick-list: nothing, any point of the route on the game, or a party member nearby.</summary>
public static class NavToChoices
{
	public static ComboBox Combo(ShellViewModel shell, bool compact = false)
	{
		ComboBox box = new ComboBox { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, MaxDropDownHeight = 420, FontSize = compact ? 12 : 13, PlaceholderText = "Nav to…" };
		bool filling = false;
		void Fill()
		{
			filling = true;
			try
			{
				box.Items.Clear();
				box.Items.Add(new ComboBoxItem { Content = "Nav to: nothing", Tag = "" });
				var active = shell.Routes.Active;
				if (active is { } route)
					foreach (var p in route.Points.Where(p => p.Shown))
						box.Items.Add(new ComboBoxItem { Content = "▸ " + (p.Name.Length > 0 ? p.Name : "(no name)"), Tag = "route:" + p.Id });
				// Any other route on this moon or planet (or the one the route on the game is on): its points, under its name.
				string? body = shell.Nav.HereContainer ?? active?.Container;
				foreach (var other in shell.Routes.Store.All.Where(r => r.Id != active?.Id && body != null && string.Equals(r.Container, body, StringComparison.OrdinalIgnoreCase) && r.Points.Count > 0))
				{
					box.Items.Add(new ComboBoxItem { Content = "— " + other.Name + " —", IsEnabled = false, Tag = "-" });
					foreach (var p in other.Points.Where(p => p.Shown))
						box.Items.Add(new ComboBoxItem { Content = "   ▸ " + (p.Name.Length > 0 ? p.Name : "(no name)"), Tag = "route:" + other.Id + "/" + p.Id });
				}
				foreach (PartySpot s in shell.PartySpotsNow())
					box.Items.Add(new ComboBoxItem { Content = "● " + s.Name + " (party)", Tag = "party:" + s.Uuid });
				box.SelectedItem = box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == (NavTo.Target ?? "")) ?? box.Items[0];
			}
			finally { filling = false; }
		}
		Fill();
		box.DropDownOpened += (object? _, EventArgs _) => Fill();
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (filling || box.SelectedItem is not ComboBoxItem { Tag: string tag } || tag == "-") return;
			NavTo.Set(tag);
		};
		Action changed = () => Avalonia.Threading.Dispatcher.UIThread.Post(Fill);
		box.AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => NavTo.Changed += changed;
		box.DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => NavTo.Changed -= changed;
		return box;
	}
}

/// <summary>The Nav to bar on the game: a small strip above the Nav Map with the same pick-list.</summary>
public sealed class NavToBarWindow : Window
{
	public NavToBarWindow(ShellViewModel shell)
	{
		Title = "Co-Driver Nav to";
		SystemDecorations = SystemDecorations.None;
		Topmost = true;
		ShowActivated = false;
		ShowInTaskbar = false;
		CanResize = false;
		Height = 34;
		Background = new SolidColorBrush(Color.FromArgb(220, 5, 12, 13));
		Content = new Border { Padding = new Thickness(3), Child = NavToChoices.Combo(shell, compact: true) };
	}
}
