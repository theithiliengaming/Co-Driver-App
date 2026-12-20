using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Route from places: pick a track, tick saved places (yours, or from a PathFinder / Uplink places file),
/// put them in order, and make them a route or add them to one. Built in code.
/// </summary>
public sealed class RouteFromPlacesWindow : Window
{
	private static readonly IBrush DimBrush = UiTheme.Brush(0xFF908C80u);

	private static readonly IBrush WarnBrush = UiTheme.Brush(0xFFFF7700u);

	private readonly RoutesViewModel _vm;

	private readonly RouteLayer? _into;

	private readonly Action<RouteLayer> _made;

	private readonly IReadOnlyList<MapDefinition> _tracks;

	private readonly ComboBox _track = new ComboBox { MinWidth = 220.0 };

	private readonly StackPanel _list = new StackPanel { Spacing = 2.0 };

	private readonly TextBlock _source = new TextBlock { VerticalAlignment = VerticalAlignment.Center };

	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = DimBrush };

	private readonly TextBox _name = new TextBox { MinWidth = 260.0, Watermark = "route name" };

	private List<NavPoint> _places = new List<NavPoint>();

	private List<(PlaceOnTrack Place, bool Ticked)> _rows = new List<(PlaceOnTrack, bool)>();

	private string _sourceName = "";

	public RouteFromPlacesWindow(RoutesViewModel vm, RouteLayer? into, Action<RouteLayer> made)
	{
		_vm = vm;
		_into = into;
		_made = made;
		_tracks = vm.Tracks();
		Title = (into == null) ? "Co-Driver · New route from places" : ("Co-Driver · Add places to " + into.Name);
		Width = 760.0;
		Height = 640.0;
		MinWidth = 560.0;
		MinHeight = 380.0;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		UseSavedPlaces();
		foreach (MapDefinition track in _tracks)
		{
			_track.Items.Add(new ComboBoxItem { Content = track.Name + "  ·  " + track.Frame.Container });
		}
		_track.SelectedIndex = DefaultTrack();
		_track.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			Rebuild(keepTicks: false);
			if (_into == null)
			{
				_name.Text = (Track == null) ? "" : ("My " + Track.Name + " line");
			}
		};
		_name.Text = (into != null) ? into.Name : ((Track == null) ? "" : ("My " + Track.Name + " line"));
		_name.IsEnabled = into == null;
		Content = Layout();
		Rebuild(keepTicks: false);
	}

	private MapDefinition? Track => (_track.SelectedIndex >= 0 && _track.SelectedIndex < _tracks.Count) ? _tracks[_track.SelectedIndex] : null;

	private int DefaultTrack()
	{
		Guid? want = _into?.ForMapId ?? _vm.Track?.Id;
		for (int i = 0; i < _tracks.Count; i++)
		{
			if (want.HasValue && _tracks[i].Id == want.Value)
			{
				return i;
			}
		}
		return (_tracks.Count > 0) ? 0 : (-1);
	}

	private Control Layout()
	{
		StackPanel top = new StackPanel
		{
			Spacing = 10.0,
			Margin = new Thickness(14.0, 12.0, 14.0, 6.0)
		};
		top.Children.Add(Row(Label("Track"), _track));
		Button fromFile = new Button { Content = "Load a places file…" };
		ToolTip.SetTip(fromFile, "Use the places in a nav-points.json (PathFinder's or another Co-Driver's) without adding them to your saved places.");
		fromFile.Click += (object? _, RoutedEventArgs _) =>
		{
			_ = LoadFileAsync();
		};
		Button mine = new Button { Content = "Use my saved places" };
		mine.Click += (object? _, RoutedEventArgs _) =>
		{
			UseSavedPlaces();
			Rebuild(keepTicks: false);
		};
		top.Children.Add(Row(Label("Places"), _source, fromFile, mine));
		top.Children.Add(new TextBlock
		{
			Text = "Ticked places on the track's moon become route points in this order (oldest first to start with; ▲▼ to change it). Each keeps its name and note; cautions get the Hazard icon. Icons, colours and notes can be changed afterwards in My Routes.",
			TextWrapping = TextWrapping.Wrap,
			Foreground = DimBrush,
			FontSize = 12.0
		});
		StackPanel bottom = new StackPanel
		{
			Spacing = 8.0,
			Margin = new Thickness(14.0, 6.0, 14.0, 12.0)
		};
		Button all = new Button { Content = "Tick all" };
		all.Click += (object? _, RoutedEventArgs _) => SetAll(true);
		Button none = new Button { Content = "Tick none" };
		none.Click += (object? _, RoutedEventArgs _) => SetAll(false);
		Button make = new Button
		{
			Content = (_into == null) ? "Create route" : "Add to route",
			FontWeight = FontWeight.DemiBold
		};
		make.Click += (object? _, RoutedEventArgs _) => Make();
		Button cancel = new Button { Content = "Cancel" };
		cancel.Click += (object? _, RoutedEventArgs _) => Close();
		bottom.Children.Add(Row(all, none));
		bottom.Children.Add(Row(Label("Route"), _name, make, cancel));
		bottom.Children.Add(_status);
		DockPanel dock = new DockPanel();
		DockPanel.SetDock(top, Dock.Top);
		DockPanel.SetDock(bottom, Dock.Bottom);
		dock.Children.Add(top);
		dock.Children.Add(bottom);
		dock.Children.Add(new ScrollViewer
		{
			Content = _list,
			Margin = new Thickness(14.0, 0.0),
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled
		});
		return dock;
	}

	private void UseSavedPlaces()
	{
		_places = _vm.SavedPlaces().OrderBy((NavPoint p) => p.SavedUtc).ToList();
		_sourceName = "your saved places";
		_source.Text = "Your saved places (" + _places.Count + ")";
	}

	private async Task LoadFileAsync()
	{
		try
		{
			IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Places file (PathFinder or Co-Driver nav-points.json)",
				AllowMultiple = false,
				FileTypeFilter = new FilePickerFileType[1]
				{
					new FilePickerFileType("Saved places") { Patterns = new string[1] { "*.json" } }
				}
			});
			if (files.Count == 0)
			{
				return;
			}
			string json;
			await using (Stream stream = await files[0].OpenReadAsync())
			{
				using StreamReader reader = new StreamReader(stream);
				json = await reader.ReadToEndAsync();
			}
			if (!SavedPointStore.TryRead(json, out List<NavPoint> read, out int _, out string error))
			{
				_status.Text = files[0].Name + ": " + error;
				return;
			}
			_places = read.OrderBy((NavPoint p) => p.SavedUtc).ToList();
			_sourceName = files[0].Name;
			_source.Text = files[0].Name + " (" + _places.Count + ")";
			Rebuild(keepTicks: false);
		}
		catch (Exception ex)
		{
			_status.Text = "could not read the file: " + ex.Message;
		}
	}

	private void Rebuild(bool keepTicks)
	{
		MapDefinition track = Track;
		if (!keepTicks)
		{
			_rows = (track == null) ? new List<(PlaceOnTrack, bool)>() : RouteFromPlaces.Place(_places, track.Frame.Container, _vm.Frames()).Select((PlaceOnTrack p) => (p, p.Usable)).ToList();
		}
		_list.Children.Clear();
		if (track == null)
		{
			_list.Children.Add(new TextBlock { Text = "No track installed - add one on the Tracks page first.", Foreground = WarnBrush });
			return;
		}
		if (_rows.Count == 0)
		{
			_list.Children.Add(new TextBlock { Text = "No places in " + _sourceName + ".", Foreground = DimBrush });
		}
		for (int i = 0; i < _rows.Count; i++)
		{
			_list.Children.Add(PlaceRow(i));
		}
		ShowCounts();
	}

	private void ShowCounts()
	{
		MapDefinition track = Track;
		if (track == null)
		{
			return;
		}
		int usable = _rows.Count(((PlaceOnTrack Place, bool Ticked) r) => r.Place.Usable);
		_status.Text = usable + " of " + _rows.Count + " places are on " + track.Name + "'s moon; " + _rows.Count(((PlaceOnTrack Place, bool Ticked) r) => r.Ticked) + " ticked.";
	}

	private Control PlaceRow(int index)
	{
		(PlaceOnTrack place, bool ticked) = _rows[index];
		Grid row = new Grid { ColumnDefinitions = new ColumnDefinitions("30,30,30,*") };
		CheckBox tick = new CheckBox
		{
			IsChecked = ticked,
			IsEnabled = place.Usable,
			VerticalAlignment = VerticalAlignment.Center
		};
		tick.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			_rows[index] = (place, tick.IsChecked == true);
			ShowCounts();
		};
		Set(row, tick, 0);
		Set(row, Small("▲", index > 0, () => Swap(index, index - 1)), 1);
		Set(row, Small("▼", index < _rows.Count - 1, () => Swap(index, index + 1)), 2);
		StackPanel text = new StackPanel { Spacing = 0.0, Opacity = place.Usable ? 1.0 : 0.5 };
		string name = (place.Place.Name.Length > 0) ? place.Place.Name : "(no name)";
		text.Children.Add(new TextBlock { Text = name, FontWeight = FontWeight.DemiBold });
		string detail = place.Place.SavedUtc.ToLocalTime().ToString("d MMM yyyy HH:mm") + "  ·  " + place.Place.Kind.ToString().ToLowerInvariant();
		if (place.Place.Comment.Length > 0)
		{
			detail = detail + "  ·  " + place.Place.Comment;
		}
		text.Children.Add(new TextBlock { Text = detail, FontSize = 11.0, Foreground = DimBrush, TextTrimming = TextTrimming.CharacterEllipsis });
		if (!place.Usable)
		{
			text.Children.Add(new TextBlock { Text = "not on this track's moon: " + place.Problem, FontSize = 11.0, Foreground = WarnBrush });
		}
		Set(row, text, 3);
		return row;
	}

	private void Swap(int a, int b)
	{
		(_rows[a], _rows[b]) = (_rows[b], _rows[a]);
		Avalonia.Threading.Dispatcher.UIThread.Post(() => Rebuild(keepTicks: true));
	}

	private void SetAll(bool on)
	{
		_rows = _rows.Select(((PlaceOnTrack Place, bool Ticked) r) => (r.Place, on && r.Place.Usable)).ToList();
		Rebuild(keepTicks: true);
	}

	private void Make()
	{
		MapDefinition track = Track;
		if (track == null)
		{
			_status.Text = "choose a track first";
			return;
		}
		List<PlaceOnTrack> chosen = (from r in _rows
			where r.Ticked && r.Place.Usable
			select r.Place).ToList();
		if (chosen.Count == 0)
		{
			_status.Text = "tick at least one place on " + track.Name + "'s moon";
			return;
		}
		RouteLayer layer = _vm.RouteFromPlaces(track, chosen, _name.Text ?? "", _into, out string message);
		if (layer == null)
		{
			_status.Text = message;
			return;
		}
		_made(layer);
		Close();
	}

	private static TextBlock Label(string text)
	{
		return new TextBlock { Text = text, Width = 60.0, VerticalAlignment = VerticalAlignment.Center, Foreground = DimBrush };
	}

	private static StackPanel Row(params Control[] items)
	{
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		foreach (Control item in items)
		{
			row.Children.Add(item);
		}
		return row;
	}

	private static Button Small(string text, bool enabled, Action click)
	{
		Button button = new Button
		{
			Content = text,
			Padding = new Thickness(4.0, 1.0),
			IsEnabled = enabled,
			VerticalAlignment = VerticalAlignment.Center
		};
		button.Click += (object? _, RoutedEventArgs _) => click();
		return button;
	}

	private static void Set(Grid grid, Control control, int column)
	{
		Grid.SetColumn(control, column);
		grid.Children.Add(control);
	}
}
