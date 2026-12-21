using System;
using Uplink.Panel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Updating Co-Driver from its server: the UPDATES card in Settings, the line on the start screen, and a small prompt
/// when the start screen is skipped.
/// </summary>
public static class UpdatePanel
{
	private static readonly IBrush Dim = UiTheme.Brush(0xAAE6E4DEu);
	private static readonly IBrush Good = UiTheme.Brush(0xFF5FE0A0u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);
	private static readonly IBrush Accent = UiTheme.Brush(0xFFFF8A3Du);

	/// <summary>The server's web address, from the running panel.</summary>
	public static string? ServerAddress =>
		(Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow?.DataContext is ShellViewModel shell ? shell.Core.ServerWebAddress : null;

	/// <summary>Settings ▸ UPDATES.</summary>
	public static Control Card()
	{
		Expander card = new Expander { IsExpanded = true, Header = new TextBlock { Text = "Updates", Classes = { "section" } } };
		card.Classes.Add("card");
		TextBlock current = new TextBlock { Text = "This Co-Driver: " + AppUpdate.Current.Label + (AppUpdate.Current.Commit.Length > 0 ? " · " + AppUpdate.Current.Commit : "") };
		TextBlock status = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Dim };
		Button check = new Button { Content = "Check for updates" };
		Button update = new Button { Content = "Update now", IsVisible = false };
		update.Classes.Add("accent");
		// Reinstall: the server's build again over this one, every program file replaced - for an update that didn't
		// finish, or files that went wrong. Settings, logins, routes and runs are kept as with any update.
		Button reinstall = new Button { Content = "Reinstall this version", IsVisible = false };
		ToolTip.SetTip(reinstall, "Download the server's Co-Driver again and replace every program file - your settings, logins, routes and runs are kept");
		TextBlock failed = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Bad, IsVisible = AppUpdate.LastFailure() != null, Text = "The last update didn't finish: " + AppUpdate.LastFailure() + " Check for updates, then Reinstall this version." };
		AppVersionInfo? offer = null;
		check.Click += async (object? _, RoutedEventArgs _) =>
		{
			check.IsEnabled = false;
			status.Text = "Asking the server…";
			status.Foreground = Dim;
			(offer, string? problem) = await AppUpdate.CheckAsync(ServerAddress);
			check.IsEnabled = true;
			if (offer == null)
			{
				status.Text = "Couldn't check: " + problem + ".";
				status.Foreground = Bad;
				return;
			}
			bool newer = offer.IsNewerThan(AppUpdate.Current);
			status.Text = newer ? $"{offer.Label} is available. Your settings, routes, runs and saved places are kept." : $"You have the latest Co-Driver (the server offers {offer.Label}).";
			status.Foreground = newer ? Accent : Good;
			update.IsVisible = newer;
			reinstall.IsVisible = !newer;
		};
		reinstall.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (offer == null) return;
			reinstall.IsEnabled = check.IsEnabled = false;
			await Run(offer, text => { status.Text = text; status.Foreground = Dim; }, text => { status.Text = text; status.Foreground = Bad; reinstall.IsEnabled = check.IsEnabled = true; });
		};
		update.Click += async (object? _, RoutedEventArgs _) =>
		{
			if (offer == null) return;
			update.IsEnabled = check.IsEnabled = false;
			await Run(offer, text => { status.Text = text; status.Foreground = Dim; }, text => { status.Text = text; status.Foreground = Bad; update.IsEnabled = check.IsEnabled = true; });
		};
		TextBlock note = new TextBlock
		{
			TextWrapping = TextWrapping.Wrap,
			Text = "Co-Driver updates itself from your server: it downloads the newest version, checks it, closes, swaps the files and starts again. Your own settings, routes, runs, saved places and logins stay as they are. The server offers whatever its last install brought."
		};
		note.Classes.Add("value-dim");
		card.Content = new StackPanel
		{
			Spacing = 8.0,
			Children = { current, failed, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { check, update, reinstall } }, status, note }
		};
		return card;
	}

	/// <summary>Downloads, checks and hands over; closes Co-Driver when ready.</summary>
	public static async Task Run(AppVersionInfo offer, Action<string> say, Action<string> fail)
	{
		string? web = ServerAddress;
		if (web == null)
		{
			fail("This Co-Driver has no server set up.");
			return;
		}
		string? problem = await AppUpdate.PrepareAsync(web, offer, new Progress<string>(say));
		if (problem != null)
		{
			fail("Couldn't update: " + problem + ".");
			return;
		}
		await Task.Delay(600);
		(Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
	}

	/// <summary>A line for the start screen: shown only when the server offers a newer Co-Driver.</summary>
	public static Control StartLine(string? web)
	{
		Border box = new Border
		{
			IsVisible = false,
			Background = UiTheme.Brush(0x28FF8A3Du),
			BorderBrush = Accent,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(12.0, 8.0)
		};
		TextBlock text = new TextBlock { VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, MaxWidth = 560.0 };
		Button now = new Button { Content = "Update now" };
		now.Classes.Add("accent");
		box.Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12.0, Children = { text, now } };
		_ = Task.Run(async () =>
		{
			(AppVersionInfo? offer, _) = await AppUpdate.CheckAsync(web);
			if (offer == null || !offer.IsNewerThan(AppUpdate.Current)) return;
			Dispatcher.UIThread.Post(() =>
			{
				text.Text = $"A new Co-Driver is available: {offer.Label} (you have {AppUpdate.Current.Label}). It takes a moment and keeps your settings and routes.";
				box.IsVisible = true;
				now.Click += async (object? _, RoutedEventArgs _) =>
				{
					now.IsEnabled = false;
					await Run(offer, s => text.Text = s, s => { text.Text = s; now.IsEnabled = true; });
				};
			});
		});
		return box;
	}

	/// <summary>The release notes for a version (its GitHub release), or the latest release.</summary>
	public static string ReleaseNotesUrl(AppVersionInfo offer) =>
		offer.Version is { Length: > 0 } v && v != "dev"
			? "https://github.com/theithiliengaming/Co-Driver-App/releases/tag/v" + v.TrimStart('v')
			: "https://github.com/theithiliengaming/Co-Driver-App/releases/latest";

	/// <summary>
	/// At start-up, before anything else: when the server offers a newer build, a window says so - download it, or
	/// stay on this one (which may not work with the server's settings).
	/// </summary>
	public static void PromptAtStart(Window owner, string? web)
	{
		if (web == null) return;
		_ = Task.Run(async () =>
		{
			(AppVersionInfo? offer, _) = await AppUpdate.CheckAsync(web);
			if (offer == null || !offer.IsNewerThan(AppUpdate.Current)) return;
			Dispatcher.UIThread.Post(async () =>
			{
				string name = AppLook.Current.Name;
				Window w = new Window { Title = name + " update", Width = 540.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
				TextBlock title = new TextBlock { Text = $"A new version of {name} is available!", FontSize = 20.0, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap };
				TextBlock body = new TextBlock { Text = $"Please download the latest version - not downloading may leave {name} incompatible with the server's configuration.", TextWrapping = TextWrapping.Wrap };
				TextBlock versions = new TextBlock { Text = $"New: {offer.Label}   ·   You have: {AppUpdate.Current.Label}", Foreground = Dim, FontSize = 12.0 };
				string notesUrl = ReleaseNotesUrl(offer);
				TextBlock notesLink = new TextBlock { Text = "Release Notes", Foreground = Accent, TextDecorations = TextDecorations.Underline, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
				notesLink.PointerPressed += async (object? _, Avalonia.Input.PointerPressedEventArgs _) =>
				{
					if (TopLevel.GetTopLevel(w) is { } top) await top.Launcher.LaunchUriAsync(new Uri(notesUrl));
				};
				StackPanel notes = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { new TextBlock { Text = "See release notes:" }, notesLink } };
				TextBlock status = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Dim };
				Button download = new Button { Content = "Download", FontSize = 15.0, Padding = new Thickness(18.0, 8.0) };
				download.Classes.Add("accent");
				Button later = new Button { Content = "Not now" };
				ToolTip.SetTip(later, $"Keep using this {name}. It may not work with the server until you update (Settings ▸ Updates).");
				later.Click += (object? _, RoutedEventArgs _) => w.Close();
				download.Click += async (object? _, RoutedEventArgs _) =>
				{
					download.IsEnabled = later.IsEnabled = false;
					await Run(offer, s => status.Text = s, s => { status.Text = s; status.Foreground = Bad; download.IsEnabled = later.IsEnabled = true; });
				};
				w.Content = new StackPanel
				{
					Margin = new Thickness(20.0),
					Spacing = 12.0,
					Children = { title, body, notes, versions, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0, Children = { download, later } }, status }
				};
				await w.ShowDialog(owner);
			});
		});
	}

	/// <summary>When the start screen is skipped: a small window, only if an update is waiting.</summary>
	public static void OfferQuietly(Window owner, string? web)
	{
		_ = Task.Run(async () =>
		{
			(AppVersionInfo? offer, _) = await AppUpdate.CheckAsync(web);
			if (offer == null || !offer.IsNewerThan(AppUpdate.Current)) return;
			Dispatcher.UIThread.Post(() =>
			{
				Window w = new Window { Title = "Co-Driver update", Width = 520.0, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
				TextBlock text = new TextBlock { Text = $"A new Co-Driver is available: {offer.Label}. You have {AppUpdate.Current.Label}. Updating keeps your settings and routes.", TextWrapping = TextWrapping.Wrap };
				Button now = new Button { Content = "Update now" };
				now.Classes.Add("accent");
				Button later = new Button { Content = "Later" };
				later.Click += (object? _, RoutedEventArgs _) => w.Close();
				now.Click += async (object? _, RoutedEventArgs _) =>
				{
					now.IsEnabled = later.IsEnabled = false;
					await Run(offer, s => text.Text = s, s => { text.Text = s; now.IsEnabled = later.IsEnabled = true; });
				};
				w.Content = new StackPanel { Margin = new Thickness(16.0), Spacing = 12.0, Children = { text, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { now, later } } } };
				w.Show(owner);
			});
		});
	}
}
