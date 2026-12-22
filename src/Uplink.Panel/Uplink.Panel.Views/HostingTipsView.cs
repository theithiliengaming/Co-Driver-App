using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;

namespace Uplink.Panel.Views;

/// <summary>Race Control ▸ Hosting Tips: how to run an event well, and keep it light on the event server.</summary>
public sealed class HostingTipsView : UserControl
{
	public HostingTipsView(Action openOverlays)
	{
		StackPanel page = new StackPanel { Spacing = Ui.S12, Margin = new Thickness(Ui.PageInset), MaxWidth = 900.0, HorizontalAlignment = HorizontalAlignment.Left };

		CheckBox local = new CheckBox { IsChecked = OverlaysOnThisPc.On, MinWidth = 0.0, VerticalAlignment = VerticalAlignment.Top };
		local.IsCheckedChanged += (_, _) => { if (local.IsChecked == true != OverlaysOnThisPc.On) OverlaysOnThisPc.Set(local.IsChecked == true); };
		void Follow() => Dispatcher.UIThread.Post(() => local.IsChecked = OverlaysOnThisPc.On);
		AttachedToVisualTree += (_, _) => { OverlaysOnThisPc.Changed += Follow; Follow(); };
		DetachedFromVisualTree += (_, _) => OverlaysOnThisPc.Changed -= Follow;
		Button open = Ui.Little(new Button { Content = "Open Overlays" });
		open.Click += (_, _) => openOverlays();

		page.Children.Add(Card("Keep The Server Light",
			Tip("Make Overlays On This PC", "Your PC takes one feed from the server and runs every OBS overlay itself, however many scenes you have. Turn it on when OBS runs on this PC, then copy the links again.", local, open),
			Tip("Use Slow Embeds On Your Website", "Everyone with the page open gets every update. The website codes under Overlays ask for one every 15 seconds; clocks still run every second. Never put an OBS link on a public page."),
			Tip("Show Final Results From The Google Sheet", "Once an event is over, use the sheet's results and standings on your website. They cost the server almost nothing. The page to paste is website/embeds/sheet-standings.html."),
			Tip("The Delayed Feed Is Shared", "Nothing to do: the server prepares the delayed picture once and sends the same copy to every viewer.")));
		page.Children.Add(Card("Before Race Day",
			Tip("Lay Out Scenes With Sample Drivers", "Add &demo=1 to an overlay link to fill it with made-up drivers. Take it off for the event."),
			Tip("Set A Stream Delay", "Set it on the event, so nobody can follow a driver from the stream. Use real time in OBS only if OBS delays the stream by at least as much."),
			Tip("Check Every Feed", "Use Feed Check before the start. A driver whose feed isn't live can still race: you get a flag.")));
		page.Children.Add(Card("On Race Day",
			Tip("Keep Event Links Private", "Links with a stream key show real time. Share only the ones without it."),
			Tip("Save The Event Files", "Under Checks & Files, download the event's files once results are final, then remove them from the server.")));
		Content = new ScrollViewer { Content = page };
	}

	private static Control Card(string title, params Control[] tips)
	{
		Border card = RouteBarLook.Panel();
		StackPanel list = new StackPanel { Spacing = Ui.S12, Children = { new TextBlock { Text = title, Classes = { "section" } } } };
		list.Children.AddRange(tips);
		card.Child = list;
		return card;
	}

	/// <summary>A tip, with its switch on the left (the app's usual place) and a button on the right, if it has them.</summary>
	private static Control Tip(string title, string text, CheckBox? onOff = null, Button? button = null)
	{
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
		StackPanel words = SettingRow.Words(title, text);
		row.Children.Add(onOff != null ? SettingRow.Make(words, null, onOff) : words);
		if (button != null)
		{
			button.Margin = new Thickness(Ui.S16, 0.0, 0.0, 0.0);
			button.VerticalAlignment = VerticalAlignment.Top;
			Grid.SetColumn(button, 1);
			row.Children.Add(button);
		}
		return row;
	}
}
