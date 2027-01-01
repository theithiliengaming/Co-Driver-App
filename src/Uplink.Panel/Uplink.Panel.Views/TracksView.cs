using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// The Tracks tab (v1.4): the official layouts Interstellar Race Control hands out - from the Core, shipped with
/// Co-Driver, shared into your lobbies, or a track file you were given. Racers build their own routes on them; their
/// own layouts are routes (the old "My maps" were moved there once, see <see cref="MyMapsMove"/>).
/// </summary>
public sealed class TracksView : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static readonly IBrush Bad = UiTheme.Brush(0xFFFF6B6Bu);

	private readonly ShellViewModel _shell;
	private readonly MapsViewModel _vm;
	private readonly StackPanel _body = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 0.0, 16.0, 16.0), MaxWidth = 980.0, HorizontalAlignment = HorizontalAlignment.Left };
	private readonly TextBlock _note = new TextBlock { Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap };

	public TracksView(ShellViewModel shell)
	{
		_shell = shell;
		_vm = shell.MapsPage;
		// v2.1.4 fix: Import / Export open their file windows from this page (they did nothing here before).
		var files = new MapFileDialogs(this);
		_vm.Files = files;
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _vm.Files = files;
		Content = new ScrollViewer { Content = _body, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
		NotifyCollectionChangedEventHandler again = (object? _, NotifyCollectionChangedEventArgs _) => Avalonia.Threading.Dispatcher.UIThread.Post(Build);
		_vm.PropertyChanged += (object? _, System.ComponentModel.PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == nameof(MapsViewModel.Note)) _note.Text = _vm.Note;
		};
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_vm.FromTheCore.CollectionChanged += again;
			_vm.Shipped.CollectionChanged += again;
			_vm.InLobbies.CollectionChanged += again;
			_vm.Mine.CollectionChanged += again;
			_vm.Refresh();
			Build();
		};
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) =>
		{
			_vm.FromTheCore.CollectionChanged -= again;
			_vm.Shipped.CollectionChanged -= again;
			_vm.InLobbies.CollectionChanged -= again;
			_vm.Mine.CollectionChanged -= again;
		};
	}

	private string _built = "";

	private void Build()
	{
		string shape = string.Join(",", new[] { _vm.FromTheCore, _vm.Shipped, _vm.InLobbies, _vm.Mine }.SelectMany(c => c).Select(r => r.Entry.Map.Id + r.Entry.Source.ToString() + r.Entry.Revision)) + "|" + _vm.Lobbies.Count + "|" + HiddenTracks.Count;
		if (shape == _built && _body.Children.Count > 0) return;
		_built = shape;
		_body.Children.Clear();

		_body.Children.Add(new TextBlock
		{
			Text = "Tracks are what Interstellar Race Control gives you to race on and to build your routes from. Your own layouts are routes (Routes ▸ My Routes) - send one to Race Control and it can become a track. Tracks and routes are drawn on the ground in Maps.",
			Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap
		});
		_body.Children.Add(_note);

		_body.Children.Add(Section("From Race Control", "Tracks on the Interstellar Core you're connected to. Every racer on it may race on these; only Race Control changes them.", _vm.FromTheCore, "None yet - connect to the server (Settings ▸ Server) to see them."));
		Control? showHidden = null;
		if (HiddenTracks.Count > 0)
		{
			Button show = new Button { Content = $"Show Hidden Tracks ({HiddenTracks.Count})" };
			show.Click += (object? _, RoutedEventArgs _) => { HiddenTracks.ShowAll(); Build(); };
			showHidden = show;
		}
		_body.Children.Add(Section("Shipped with Uplink", "The tracks that come with the app, kept up to date by updates. Hide any you don't use; routes built on one keep working.", _vm.Shipped.Where(r => !HiddenTracks.IsHidden(r.Entry.Map.Id)), "None shown.", showHidden));
		if (_vm.InLobbies.Count > 0 || _vm.InALobby)
			_body.Children.Add(Section("Shared in Your Lobbies", "Tracks shared into a lobby you're in. Whoever shared one, or the lobby's host, may take it out.", _vm.InLobbies, "None shared yet."));

		// Track files Race Control handed out (imported), and the lobby picker for sharing them.
		Button import = new Button { Content = "Import a track file (.pfmap)…" };
		ToolTip.SetTip(import, "A track file from Race Control or an event's organizers");
		import.Click += async (object? _, RoutedEventArgs _) => await _vm.ImportCommand.ExecuteAsync(null);
		_body.Children.Add(Section("Track Files You Imported", "Track files you were given. Share one into a lobby you're in, or delete it here.", _vm.Mine, "None.",
			new WrapPanel { Children = { Spaced(import), Spaced(LobbyPicker()) } }));

		if (_vm.Problems.Length > 0)
			_body.Children.Add(new TextBlock { Text = "Couldn't read: " + _vm.Problems, Foreground = Bad, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
	}

	private Control LobbyPicker()
	{
		if (_vm.Lobbies.Count == 0) return new TextBlock { Text = "Join a lobby to share a track into it.", Foreground = Muted, FontSize = 12.0, VerticalAlignment = VerticalAlignment.Center };
		ComboBox pick = new ComboBox { MinWidth = 180.0, ItemsSource = _vm.Lobbies.Select(l => l.Name).ToList(), SelectedIndex = Math.Max(0, _vm.Lobbies.IndexOf(_vm.ShareInto!)) };
		pick.SelectionChanged += (object? _, SelectionChangedEventArgs _) => { if (pick.SelectedIndex >= 0) _vm.ShareInto = _vm.Lobbies[pick.SelectedIndex]; };
		return new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6.0, Children = { new TextBlock { Text = "share into", VerticalAlignment = VerticalAlignment.Center, Foreground = Muted }, pick } };
	}

	private Border Section(string title, string note, IEnumerable<PanelMapRow> rows, string none, Control? extra = null)
	{
		Border card = RouteBarLook.Panel();
		StackPanel s = new StackPanel { Spacing = 8.0 };
		s.Children.Add(new TextBlock { Text = title, Classes = { "section" } });
		s.Children.Add(new TextBlock { Text = note, Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap });
		if (extra != null) s.Children.Add(extra);
		List<PanelMapRow> list = rows.ToList();
		if (list.Count == 0) s.Children.Add(new TextBlock { Text = none, Foreground = Muted, FontSize = 12.0 });
		foreach (PanelMapRow row in list) s.Children.Add(Row(row));
		card.Child = s;
		return card;
	}

	/// <summary>One track: buttons first (they stay at the left), then its name and what it holds.</summary>
	private Control Row(PanelMapRow row)
	{
		MapDefinition track = row.Entry.Map;
		Button build = new Button { Content = "Build a route on it" };
		build.Classes.Add("accent");
		ToolTip.SetTip(build, "A new route of your own on this track, opened in Routes ▸ My Routes");
		build.Click += (object? _, RoutedEventArgs _) => BuildRoute(track);
		Button export = new Button { Content = "Export…" };
		ToolTip.SetTip(export, "Save the track file (.pfmap)");
		export.Click += async (object? _, RoutedEventArgs _) => await row.ExportCommand.ExecuteAsync(null);
		List<Control> buttons = new List<Control> { build, export };
		if (row.IsMine)
		{
			Button share = new Button { Content = "Share", IsEnabled = row.CanShare };
			ToolTip.SetTip(share, "Share it into the lobby picked above");
			share.Click += async (object? _, RoutedEventArgs _) => await row.ShareCommand.ExecuteAsync(null);
			Button delete = new Button { Content = row.DeleteText };
			delete.Click += (object? _, RoutedEventArgs _) => { row.DeleteCommand.Execute(null); delete.Content = row.DeleteText; };
			buttons.Add(share);
			buttons.Add(delete);
		}
		if (row.Entry.Source == MapSource.Shipped)
		{
			Button hide = new Button { Content = "Hide" };
			ToolTip.SetTip(hide, "Take it off this list. The file stays with the app, so routes built on it keep working; Show Hidden Tracks brings it back.");
			Guid hideId = track.Id;
			hide.Click += (object? _, RoutedEventArgs _) => { HiddenTracks.Hide(hideId); Build(); };
			buttons.Add(hide);
		}
		if (row.CanUnshare)
		{
			Button unshare = new Button { Content = row.UnshareText };
			unshare.Click += async (object? _, RoutedEventArgs _) => await row.UnshareCommand.ExecuteAsync(null);
			buttons.Add(unshare);
		}
		StackPanel words = SettingRow.Words(row.Title, row.Detail);
		words.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		Grid g = SettingRow.Make(words, null, buttons.ToArray());
		g.Margin = new Thickness(0.0, 2.0);
		return g;
	}

	private void BuildRoute(MapDefinition track)
	{
		string name = RouteLayer.Trimmed("My " + track.Name + " route");
		RouteLayer made = _shell.Routes.Create(name, track.Id, track.Name, track.Frame.Container, save: false);
		_shell.Routes.SetActive(made.Id);
		_note.Text = $"'{made.Name}' made on {track.Name}. Mark points in the game, or add them on the Route Map - then Save route.";
		AppNavigator.Go("routes", "myroutes");
	}

	private static Control Spaced(Control c)
	{
		c.Margin = new Thickness(0.0, 0.0, 8.0, 6.0);
		return c;
	}
}
