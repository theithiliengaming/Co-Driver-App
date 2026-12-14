using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// My Routes: the racer's own layers of points on top of a track. Built in code (no XAML), and redrawn
/// whenever the route store changes.
/// </summary>
public sealed class RoutesWindow : Window
{
	private static readonly IBrush DimBrush = UiTheme.Brush(0xFF908C80u);

	private static readonly IBrush WarnBrush = UiTheme.Brush(0xFFFF7700u);

	private static readonly IBrush EdgeBrush = new SolidColorBrush(Color.FromArgb(230, 4, 10, 16));

	private readonly RoutesViewModel _vm;

	private readonly ListBox _routes = new ListBox();

	private readonly StackPanel _detail = new StackPanel { Spacing = 8.0, Margin = new Thickness(14.0, 10.0, 14.0, 14.0) };

	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.0, Foreground = DimBrush, Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };

	private readonly List<Guid> _routeIds = new List<Guid>();

	private Guid? _selected;

	private bool _building;

	private bool _redrawQueued;

	private bool _confirmDelete;

	public RoutesWindow(RoutesViewModel vm)
	{
		_vm = vm;
		Title = "Uplink · My Routes";
		Width = 1080.0;
		Height = 660.0;
		MinWidth = 760.0;
		MinHeight = 420.0;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		_selected = vm.Store.ActiveId ?? vm.Store.All.FirstOrDefault()?.Id;
		Content = Layout();
		_routes.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (!_building && _routes.SelectedIndex >= 0 && _routes.SelectedIndex < _routeIds.Count)
			{
				_selected = _routeIds[_routes.SelectedIndex];
				_confirmDelete = false;
				Redraw();
			}
		};
		Opened += (object? _, EventArgs _) =>
		{
			vm.Store.Changed += OnStoreChanged;
			Redraw();
		};
		Closed += (object? _, EventArgs _) =>
		{
			vm.Store.Changed -= OnStoreChanged;
		};
		Redraw();
		if (vm.Store.LoadProblems.Count > 0)
		{
			Say("Some route files could not be read: " + string.Join("; ", vm.Store.LoadProblems));
		}
	}

	private Control Layout()
	{
		Grid grid = new Grid
		{
			ColumnDefinitions = new ColumnDefinitions("240,*")
		};
		StackPanel left = new StackPanel
		{
			Spacing = 8.0,
			Margin = new Thickness(14.0, 10.0, 6.0, 14.0)
		};
		left.Children.Add(Heading("MY ROUTES"));
		left.Children.Add(Hint("Your own points on top of a track: your line, hazards, notes. The track itself is never changed."));
		_routes.MinHeight = 200.0;
		_routes.MaxHeight = 380.0;
		left.Children.Add(_routes);
		StackPanel buttons = Row();
		buttons.Children.Add(MakeButton("New route", (object? _, RoutedEventArgs _) =>
		{
			RouteLayer layer = _vm.NewRoute();
			_selected = layer.Id;
			Say("'" + layer.Name + "' made - drive to a spot and press the mark key, or Mark here now.");
			Redraw();
		}));
		buttons.Children.Add(MakeButton("Import…", (object? _, RoutedEventArgs _) =>
		{
			_ = ImportAsync();
		}));
		left.Children.Add(buttons);
		Button fromPlaces = MakeButton("New route from places…", (object? _, RoutedEventArgs _) =>
		{
			OpenFromPlaces(null);
		});
		fromPlaces.HorizontalAlignment = HorizontalAlignment.Stretch;
		ToolTip.SetTip(fromPlaces, "Make a route from your saved places, or from a places file (PathFinder's nav-points.json): pick the track, tick the places, set their order.");
		left.Children.Add(fromPlaces);
		Button record = MakeButton("Record a route…", (object? _, RoutedEventArgs _) =>
		{
			new RouteRecorderWindow(_vm, (RouteLayer made) =>
			{
				_selected = made.Id;
				Say("'" + made.Name + "' recorded - " + made.Points.Count + " points. Set icons, colours and notes below.");
				Redraw();
			}).Show(this);
		});
		record.HorizontalAlignment = HorizontalAlignment.Stretch;
		ToolTip.SetTip(record, "Fly the route and let Uplink keep a point every N metres or seconds, plus wherever you press the mark key.");
		left.Children.Add(record);
		left.Children.Add(_status);
		left.Children.Add(Heading("WHILE DRIVING"));
		left.Children.Add(Hint("Bright points stand out; the rest of the route is drawn faint."));
		left.Children.Add(FocusChoice());
		CheckBox shortLabels = new CheckBox
		{
			Content = "Short marker labels",
			IsChecked = _vm.Store.ShortLabels
		};
		ToolTip.SetTip(shortLabels, "On: each marker shows only its number and distance (2·900m) above the icon, and the top banner shows the next point's name, heading and note. Off: name and details beside each marker.");
		shortLabels.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			_vm.Store.SetShortLabels(shortLabels.IsChecked == true);
		};
		left.Children.Add(shortLabels);
		CheckBox turn = new CheckBox
		{
			Content = "Turn arrow panel",
			IsChecked = _vm.Store.TurnShown
		};
		ToolTip.SetTip(turn, "A small panel over the game that points the rough way to the next point (straight, 30°, 60°, 90° left or right, turn around) with the distance. Drag it to move it; mouse wheel over it to resize it (when the Game HUD is not click-through).");
		turn.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			_vm.Store.SetTurn(turn.IsChecked == true);
		};
		left.Children.Add(turn);
		CheckBox place = new CheckBox
		{
			Content = "Race position",
			IsChecked = _vm.Store.PlaceShown
		};
		ToolTip.SetTip(place, "During a live event: your place in the field (P2 / 9), your gap and who it is to, on the left of the route bar. It comes from the event server about once a second, and shows even without a route.");
		place.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			_vm.Store.SetPlace(place.IsChecked == true);
		};
		left.Children.Add(place);
		Grid turnKeyRow = new Grid
		{
			ColumnDefinitions = new ColumnDefinitions("100,*")
		};
		Place(turnKeyRow, new TextBlock
		{
			Text = "Show/hide key",
			VerticalAlignment = VerticalAlignment.Center,
			FontSize = 12.0
		}, 0);
		TextBox turnKey = new TextBox
		{
			Text = _vm.Store.TurnKey,
			Watermark = "none",
			FontSize = 12.0
		};
		Commit(turnKey, (string text) =>
		{
			if (_vm.Store.SetTurnKey(text, out string problem))
			{
				turnKey.Text = _vm.Store.TurnKey;
				Say("turn arrow key: " + ((turnKey.Text.Length > 0) ? turnKey.Text : "none"));
			}
			else
			{
				Say("turn arrow key not changed: " + problem);
			}
		});
		Place(turnKeyRow, turnKey, 1);
		left.Children.Add(turnKeyRow);
		left.Children.Add(Hint("Step the NEXT point by hand (it also moves on by itself as you pass each point):"));
		left.Children.Add(KeyBox("Next point", _vm.Store.NextKey, next: true));
		left.Children.Add(KeyBox("Previous point", _vm.Store.PreviousKey, next: false));
		left.Children.Add(Hint("A point's note shows at the top of the overlay from 1.5 km out. With full labels, points without a note show no banner; with short labels the banner always shows the next point's details."));
		Grid.SetColumn(left, 0);
		grid.Children.Add(left);
		ScrollViewer right = new ScrollViewer
		{
			Content = _detail,
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled
		};
		Grid.SetColumn(right, 1);
		grid.Children.Add(right);
		return grid;
	}

	private static readonly (string Text, RouteFocus Focus, double Km)[] FocusOptions = new (string, RouteFocus, double)[5]
	{
		("All points bright", RouteFocus.All, 4.0),
		("Next point only", RouteFocus.NextOnly, 4.0),
		("Next + points within 3 km", RouteFocus.NextAndNear, 3.0),
		("Next + points within 4 km", RouteFocus.NextAndNear, 4.0),
		("Next + points within 5 km", RouteFocus.NextAndNear, 5.0)
	};

	private ComboBox FocusChoice()
	{
		ComboBox box = new ComboBox
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		foreach ((string Text, RouteFocus Focus, double Km) option in FocusOptions)
		{
			box.Items.Add(new ComboBoxItem
			{
				Content = option.Text
			});
		}
		int current = 0;
		for (int i = 0; i < FocusOptions.Length; i++)
		{
			if (FocusOptions[i].Focus == _vm.Store.Focus && (FocusOptions[i].Focus != RouteFocus.NextAndNear || Math.Abs(FocusOptions[i].Km - _vm.Store.FocusKm) < 0.01))
			{
				current = i;
				break;
			}
		}
		box.SelectedIndex = current;
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (box.SelectedIndex >= 0 && box.SelectedIndex < FocusOptions.Length)
			{
				(string Text, RouteFocus Focus, double Km) chosen = FocusOptions[box.SelectedIndex];
				_vm.Store.SetFocus(chosen.Focus, chosen.Km);
			}
		};
		return box;
	}

	private Control KeyBox(string label, string value, bool next)
	{
		Grid row = new Grid
		{
			ColumnDefinitions = new ColumnDefinitions("100,*")
		};
		Place(row, new TextBlock
		{
			Text = label,
			VerticalAlignment = VerticalAlignment.Center,
			FontSize = 12.0
		}, 0);
		TextBox box = new TextBox
		{
			Text = value,
			Watermark = "none",
			FontSize = 12.0
		};
		ToolTip.SetTip(box, "Write it like Ctrl+F11 or Ctrl+Shift+F11. Empty: no hotkey.");
		Commit(box, (string text) =>
		{
			string nextKey = next ? text : _vm.Store.NextKey;
			string previousKey = next ? _vm.Store.PreviousKey : text;
			if (_vm.Store.SetKeys(nextKey, previousKey, out string problem))
			{
				box.Text = next ? _vm.Store.NextKey : _vm.Store.PreviousKey;
				Say(label + " key: " + ((box.Text.Length > 0) ? box.Text : "none"));
			}
			else
			{
				Say(label + " key not changed: " + problem);
			}
		});
		Place(row, box, 1);
		return row;
	}

	private void OpenFromPlaces(RouteLayer? into)
	{
		RouteFromPlacesWindow window = new RouteFromPlacesWindow(_vm, into, (RouteLayer made) =>
		{
			_selected = made.Id;
			Say(((into == null) ? "'" + made.Name + "' made from places - " : "places added - ") + made.Points.Count + " points. Set icons, colours and notes below.");
			Redraw();
		});
		window.ShowDialog(this);
	}

	private void OnStoreChanged()
	{
		if (_redrawQueued)
		{
			return;
		}
		_redrawQueued = true;
		Dispatcher.UIThread.Post(() =>
		{
			_redrawQueued = false;
			Redraw();
		});
	}

	private void Redraw()
	{
		_building = true;
		try
		{
			IReadOnlyList<RouteLayer> all = _vm.Store.All;
			if (_selected is Guid id && all.All((RouteLayer l) => l.Id != id))
			{
				_selected = all.FirstOrDefault()?.Id;
			}
			_routeIds.Clear();
			_routes.Items.Clear();
			foreach (RouteLayer layer in all)
			{
				_routeIds.Add(layer.Id);
				bool active = _vm.Store.ActiveId == layer.Id;
				_routes.Items.Add(new TextBlock
				{
					Text = (active ? "● " : "   ") + layer.Name + "  ·  " + layer.Points.Count,
					FontWeight = (active ? FontWeight.DemiBold : FontWeight.Normal),
					TextTrimming = TextTrimming.CharacterEllipsis
				});
			}
			_routes.SelectedIndex = (_selected is Guid sel) ? _routeIds.IndexOf(sel) : (-1);
			_detail.Children.Clear();
			RouteLayer selected = (_selected is Guid s) ? _vm.Store.Find(s) : null;
			if (selected == null)
			{
				_detail.Children.Add(Heading("NO ROUTE YET"));
				_detail.Children.Add(Hint("Choose the track on SETUP, press New route, then drive the stage and press the mark key (Ctrl+F8 unless changed) at every spot worth remembering. Points can be renamed, given an icon and colour, reordered, hidden or deleted here."));
			}
			else
			{
				Detail(selected);
			}
		}
		finally
		{
			_building = false;
		}
	}

	private void Detail(RouteLayer layer)
	{
		bool active = _vm.Store.ActiveId == layer.Id;
		TextBox name = new TextBox
		{
			Text = layer.Name,
			FontSize = 16.0,
			Watermark = "route name",
			MinWidth = 280.0
		};
		Commit(name, (string text) =>
		{
			if (text.Trim().Length > 0 && text.Trim() != layer.Name)
			{
				layer.Name = RouteLayer.Trimmed(text);
				_vm.Save(layer);
			}
		});
		StackPanel top = Row();
		top.Children.Add(name);
		string forText = (layer.ForMapName.Length > 0) ? ("for " + layer.ForMapName) : "for any track on its moon";
		if (layer.Container.Length > 0)
		{
			forText = forText + "  ·  " + layer.Container;
		}
		top.Children.Add(new TextBlock
		{
			Text = forText,
			Foreground = DimBrush,
			VerticalAlignment = VerticalAlignment.Center
		});
		_detail.Children.Add(top);
		string warning = _vm.TrackWarning(layer);
		if (warning.Length > 0)
		{
			_detail.Children.Add(new TextBlock
			{
				Text = warning,
				Foreground = WarnBrush,
				TextWrapping = TextWrapping.Wrap
			});
		}
		StackPanel switches = Row();
		switches.Children.Add(Toggle("Use as my overlay layer", active, (bool on) =>
		{
			_vm.Store.SetActive(on ? new Guid?(layer.Id) : null);
		}));
		switches.Children.Add(Toggle("Show this layer", layer.Shown, (bool on) =>
		{
			layer.Shown = on;
			_vm.Save(layer);
		}));
		CheckBox markInto = Toggle("Mark key adds points to the overlay layer", _vm.Store.MarkIntoActive, (bool on) =>
		{
			_vm.Store.SetMarkIntoActive(on);
		});
		ToolTip.SetTip(markInto, "On: the mark key adds your position to the route in use as your overlay layer. Off: it saves a place as before (Saved places).");
		switches.Children.Add(markInto);
		_detail.Children.Add(switches);
		StackPanel actions = Row();
		TextBox newName = new TextBox
		{
			Watermark = "name for the next point (optional)",
			MinWidth = 220.0
		};
		actions.Children.Add(newName);
		actions.Children.Add(MakeButton("Mark here now", (object? _, RoutedEventArgs _) =>
		{
			Say(_vm.MarkInto(layer, newName.Text));
		}));
		actions.Children.Add(MakeButton("Add places…", (object? _, RoutedEventArgs _) =>
		{
			OpenFromPlaces(layer);
		}));
		actions.Children.Add(MakeButton("Show all", (object? _, RoutedEventArgs _) =>
		{
			SetAllShown(layer, shown: true);
		}));
		actions.Children.Add(MakeButton("Hide all", (object? _, RoutedEventArgs _) =>
		{
			SetAllShown(layer, shown: false);
		}));
		Button restart = MakeButton("Restart from 1", (object? _, RoutedEventArgs _) =>
		{
			_vm.ResetProgress();
			Say("following the route from point 1 again");
		});
		ToolTip.SetTip(restart, "The overlay's NEXT banner follows you along the route; this starts it again at the first point. Driving through point 1 does the same.");
		actions.Children.Add(restart);
		actions.Children.Add(MakeButton("Export…", (object? _, RoutedEventArgs _) =>
		{
			_ = ExportAsync(layer);
		}));
		actions.Children.Add(MakeButton(_confirmDelete ? "Really delete?" : "Delete route", (object? _, RoutedEventArgs _) =>
		{
			if (!_confirmDelete)
			{
				_confirmDelete = true;
				Redraw();
				return;
			}
			_confirmDelete = false;
			Say(_vm.Store.Delete(layer.Id, out string problem) ? ("'" + layer.Name + "' deleted") : problem);
		}));
		_detail.Children.Add(actions);
		_detail.Children.Add(Heading("POINTS · " + layer.Points.Count));
		if (layer.Points.Count == 0)
		{
			_detail.Children.Add(Hint("No points yet. With this route in use as your overlay layer, drive to a spot and press the mark key; each mark is added to the end of the list."));
			return;
		}
		_detail.Children.Add(Hint("Numbered in your order, which is how they are labelled on the overlay. While you drive, the next point is drawn bright with a ring, and its note (if it has one) shows at the top of the overlay from 1.5 km out. Changes save at once; the track's own points stay as they are."));
		for (int i = 0; i < layer.Points.Count; i++)
		{
			_detail.Children.Add(PointRow(layer, layer.Points[i], i));
		}
	}

	private Control PointRow(RouteLayer layer, RoutePoint point, int index)
	{
		Grid row = new Grid
		{
			ColumnDefinitions = new ColumnDefinitions("30,30,30,32,*,210,124,74,36"),
			Margin = new Thickness(0.0, 1.0)
		};
		int col = 0;
		Place(row, new TextBlock
		{
			Text = (index + 1) + ".",
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
			Foreground = (point.Shown ? UiTheme.Brush(0xFFE6E4DEu) : DimBrush)
		}, col++);
		Place(row, SmallButton("▲", "Move up", index > 0, (object? _, RoutedEventArgs _) =>
		{
			if (layer.Move(point.Id, -1))
			{
				_vm.Save(layer);
			}
		}), col++);
		Place(row, SmallButton("▼", "Move down", index < layer.Points.Count - 1, (object? _, RoutedEventArgs _) =>
		{
			if (layer.Move(point.Id, 1))
			{
				_vm.Save(layer);
			}
		}), col++);
		Control preview = RouteIconControl.Create(RouteIcons.Find(point.Icon), Brush(point.Colour), EdgeBrush, 24.0);
		preview.VerticalAlignment = VerticalAlignment.Center;
		preview.HorizontalAlignment = HorizontalAlignment.Center;
		preview.Opacity = (point.Shown ? 1.0 : 0.4);
		Place(row, preview, col++);
		StackPanel texts = new StackPanel
		{
			Spacing = 2.0
		};
		TextBox name = new TextBox
		{
			Text = point.Name,
			Watermark = "name"
		};
		Commit(name, (string text) =>
		{
			string trimmed = RouteLayer.Trimmed(text);
			if (trimmed != point.Name)
			{
				point.Name = trimmed;
				_vm.Save(layer);
			}
		});
		TextBox note = new TextBox
		{
			Text = point.Note,
			Watermark = "note: shown at the top of the overlay as you come up to this point",
			FontSize = 11.0,
			MinHeight = 24.0
		};
		Commit(note, (string text) =>
		{
			string trimmed = text.Trim();
			if (trimmed.Length > 500)
			{
				trimmed = trimmed.Substring(0, 500);
			}
			if (trimmed != point.Note)
			{
				point.Note = trimmed;
				_vm.Save(layer);
			}
		});
		texts.Children.Add(name);
		texts.Children.Add(note);
		Place(row, texts, col++);
		Place(row, IconChoice(layer, point), col++);
		Place(row, ColourChoice(layer, point), col++);
		CheckBox shown = Toggle("show", point.Shown, (bool on) =>
		{
			point.Shown = on;
			_vm.Save(layer);
		});
		shown.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		Place(row, shown, col++);
		Place(row, SmallButton("✕", "Delete this point", enabled: true, (object? _, RoutedEventArgs _) =>
		{
			if (layer.Remove(point.Id))
			{
				_vm.Save(layer);
				Say("deleted " + ((point.Name.Length > 0) ? point.Name : "a point"));
			}
		}), col++);
		return row;
	}

	/// <summary>
	/// The icon menu, grouped (Basic, then the road-book groups). Only the current icon is built until the
	/// menu is opened, so a long route redraws quickly.
	/// </summary>
	private ComboBox IconChoice(RouteLayer layer, RoutePoint point)
	{
		ComboBox box = new ComboBox
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
			MaxDropDownHeight = 520.0
		};
		RouteIcon current = RouteIcons.Find(point.Icon);
		List<RouteIcon?> entries = new List<RouteIcon?> { current };
		bool filling = false;
		box.Items.Add(IconItem(current, point.Colour));
		box.SelectedIndex = 0;
		box.DropDownOpened += (object? _, EventArgs _) =>
		{
			if (entries.Count > 1)
			{
				return;
			}
			filling = true;
			try
			{
				entries.Clear();
				box.Items.Clear();
				foreach (string group in RouteIcons.Groups)
				{
					entries.Add(null);
					box.Items.Add(new ComboBoxItem
					{
						Content = new TextBlock
						{
							Text = group.ToUpperInvariant(),
							FontSize = 11.0,
							FontWeight = FontWeight.Bold,
							Foreground = DimBrush
						},
						IsEnabled = false
					});
					foreach (RouteIcon icon in RouteIcons.InGroup(group))
					{
						entries.Add(icon);
						box.Items.Add(IconItem(icon, (icon.Id == current.Id) ? point.Colour : RouteIcons.ColourAfterChange(point.Colour, current, icon)));
					}
				}
				box.SelectedIndex = entries.FindIndex((RouteIcon? i) => i != null && i.Id == current.Id);
			}
			finally
			{
				filling = false;
			}
		};
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (_building || filling || box.SelectedIndex < 0 || box.SelectedIndex >= entries.Count)
			{
				return;
			}
			RouteIcon chosen = entries[box.SelectedIndex];
			if (chosen == null || chosen.Id == point.Icon)
			{
				return;
			}
			point.Colour = RouteIcons.ColourAfterChange(point.Colour, RouteIcons.Find(point.Icon), chosen);
			point.Icon = chosen.Id;
			_vm.Save(layer);
		};
		return box;
	}

	private static ComboBoxItem IconItem(RouteIcon icon, string colour)
	{
		StackPanel item = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6.0
		};
		item.Children.Add(RouteIconControl.Create(icon, Brush(colour), EdgeBrush, 18.0));
		item.Children.Add(new TextBlock
		{
			Text = icon.Name,
			VerticalAlignment = VerticalAlignment.Center
		});
		return new ComboBoxItem
		{
			Content = item
		};
	}

	private ComboBox ColourChoice(RouteLayer layer, RoutePoint point)
	{
		ComboBox box = new ComboBox
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
		};
		List<RouteColour> colours = RouteColours.Presets.ToList();
		string currentHex = RouteColours.Normalise(point.Colour) ?? RouteColours.Default;
		if (colours.All((RouteColour c) => c.Hex != currentHex))
		{
			colours.Add(new RouteColour(currentHex, currentHex));
		}
		foreach (RouteColour colour in colours)
		{
			StackPanel item = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 6.0
			};
			item.Children.Add(new Border
			{
				Width = 14.0,
				Height = 14.0,
				CornerRadius = new CornerRadius(3.0),
				Background = Brush(colour.Hex),
				VerticalAlignment = VerticalAlignment.Center
			});
			item.Children.Add(new TextBlock
			{
				Text = colour.Name,
				VerticalAlignment = VerticalAlignment.Center
			});
			box.Items.Add(new ComboBoxItem
			{
				Content = item
			});
		}
		box.SelectedIndex = colours.FindIndex((RouteColour c) => c.Hex == currentHex);
		box.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
		{
			if (!_building && box.SelectedIndex >= 0 && box.SelectedIndex < colours.Count && colours[box.SelectedIndex].Hex != point.Colour)
			{
				point.Colour = colours[box.SelectedIndex].Hex;
				_vm.Save(layer);
			}
		};
		return box;
	}

	private void SetAllShown(RouteLayer layer, bool shown)
	{
		foreach (RoutePoint point in layer.Points)
		{
			point.Shown = shown;
		}
		_vm.Save(layer);
	}

	private async Task ImportAsync()
	{
		try
		{
			IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Import a route",
				AllowMultiple = false,
				FileTypeFilter = new FilePickerFileType[1]
				{
					new FilePickerFileType("Uplink route")
					{
						Patterns = new string[2] { "*.route.json", "*.json" }
					}
				}
			});
			if (files.Count == 0)
			{
				return;
			}
			byte[] bytes;
			await using (Stream stream = await files[0].OpenReadAsync())
			{
				if (stream.CanSeek && stream.Length > RouteFile.MaxBytes)
				{
					Say(files[0].Name + " is too big to be a route (1 MB at most)");
					return;
				}
				using MemoryStream buffer = new MemoryStream();
				await stream.CopyToAsync(buffer);
				bytes = buffer.ToArray();
			}
			if (_vm.Store.TryImport(bytes, out RouteLayer layer, out bool replaced, out string problem))
			{
				_selected = layer.Id;
				Say(replaced ? ("'" + layer.Name + "' replaced your copy of the same route") : ("'" + layer.Name + "' imported - " + layer.Points.Count + " points"));
				Redraw();
			}
			else
			{
				Say(files[0].Name + " was not imported: " + problem);
			}
		}
		catch (Exception ex)
		{
			Say("could not import: " + ex.Message);
		}
	}

	private async Task ExportAsync(RouteLayer layer)
	{
		try
		{
			IStorageFile file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = "Export a route",
				SuggestedFileName = RouteFile.FileNameFor(layer),
				DefaultExtension = ".json"
			});
			if (file == null)
			{
				return;
			}
			await using (Stream stream = await file.OpenWriteAsync())
			{
				stream.SetLength(0L);
				await stream.WriteAsync(RouteFile.Write(layer));
			}
			Say("'" + layer.Name + "' exported as " + file.Name);
		}
		catch (Exception ex)
		{
			Say("could not export: " + ex.Message);
		}
	}

	private void Say(string? text)
	{
		_status.Text = text ?? "";
	}

	private static int IndexOf(IReadOnlyList<RouteIcon> icons, RouteIcon icon)
	{
		for (int i = 0; i < icons.Count; i++)
		{
			if (icons[i].Id == icon.Id)
			{
				return i;
			}
		}
		return 0;
	}

	private static IBrush Brush(string colour)
	{
		(byte r, byte g, byte b) = RouteColours.Rgb(colour);
		return new SolidColorBrush(Color.FromRgb(r, g, b));
	}

	private static void Place(Grid grid, Control control, int column)
	{
		Grid.SetColumn(control, column);
		grid.Children.Add(control);
	}

	private static StackPanel Row()
	{
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0
		};
	}

	private static TextBlock Heading(string text)
	{
		return new TextBlock
		{
			Text = text,
			FontSize = 12.0,
			FontWeight = FontWeight.Bold,
			Foreground = DimBrush,
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
		};
	}

	private static TextBlock Hint(string text)
	{
		return new TextBlock
		{
			Text = text,
			FontSize = 12.0,
			Foreground = DimBrush,
			TextWrapping = TextWrapping.Wrap
		};
	}

	private static Button MakeButton(string text, EventHandler<RoutedEventArgs> click)
	{
		Button button = new Button
		{
			Content = text,
			VerticalAlignment = VerticalAlignment.Center
		};
		button.Click += click;
		return button;
	}

	private static Button SmallButton(string text, string tip, bool enabled, EventHandler<RoutedEventArgs> click)
	{
		Button button = new Button
		{
			Content = text,
			Padding = new Thickness(4.0, 2.0),
			IsEnabled = enabled,
			VerticalAlignment = VerticalAlignment.Top,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		ToolTip.SetTip(button, tip);
		button.Click += click;
		return button;
	}

	private CheckBox Toggle(string text, bool on, Action<bool> changed)
	{
		CheckBox box = new CheckBox
		{
			Content = text,
			IsChecked = on,
			VerticalAlignment = VerticalAlignment.Center
		};
		box.IsCheckedChanged += (object? _, RoutedEventArgs _) =>
		{
			if (!_building)
			{
				changed(box.IsChecked == true);
			}
		};
		return box;
	}

	/// <summary>Saves a text box's text when it loses focus or Enter is pressed.</summary>
	private void Commit(TextBox box, Action<string> save)
	{
		box.LostFocus += (object? _, RoutedEventArgs _) =>
		{
			if (!_building)
			{
				save(box.Text ?? "");
			}
		};
		box.KeyDown += (object? _, KeyEventArgs e) =>
		{
			if (e.Key == Key.Enter && !_building)
			{
				e.Handled = true;
				save(box.Text ?? "");
			}
		};
	}
}
