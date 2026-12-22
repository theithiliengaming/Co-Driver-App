using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Record a route: fly it, and Uplink keeps a point every N metres or seconds from the position it already
/// reads (r_DisplayInfo), plus a point wherever the mark key is pressed. Stop, name, save: a normal route.
/// The window must stay open while recording (it can sit behind the game). Built in code.
/// </summary>
public sealed class RouteRecorderWindow : Window
{
	private static readonly IBrush DimBrush = UiTheme.Brush(0xFF908C80u);

	private static readonly IBrush WarnBrush = UiTheme.Brush(0xFFFF7700u);

	private static readonly IBrush RecBrush = UiTheme.Brush(0xFFFF5F6Du);

	private readonly RoutesViewModel _vm;

	private readonly RouteRecorder _rec;

	private readonly Action<RouteLayer> _saved;

	private readonly DispatcherTimer _timer;

	private readonly ComboBox _mode = new ComboBox { MinWidth = 150.0 };

	private readonly TextBox _every = new TextBox { Width = 80.0 };

	private readonly TextBlock _unit = new TextBlock { VerticalAlignment = VerticalAlignment.Center };

	private readonly TextBlock _state = new TextBlock { FontSize = 20.0, FontWeight = FontWeight.Bold };

	private readonly TextBlock _stats = new TextBlock { FontFamily = new FontFamily("Consolas, Cascadia Mono, monospace"), FontSize = 13.0 };

	private readonly TextBlock _problem = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = WarnBrush };

	private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = DimBrush };

	private readonly TextBox _markName = new TextBox { Watermark = "name for the next mark (optional)", MinWidth = 240.0 };

	private readonly TextBox _routeName = new TextBox { Watermark = "route name", MinWidth = 260.0 };

	private readonly Button _record = new Button { Content = "● Record", FontWeight = FontWeight.DemiBold };

	private readonly Button _pause = new Button { Content = "❚❚ Pause" };

	private readonly Button _stop = new Button { Content = "■ Stop" };

	private readonly Button _mark = new Button { Content = "Mark here now" };

	private readonly Button _save = new Button { Content = "Save route", FontWeight = FontWeight.DemiBold };

	private readonly Button _discard = new Button { Content = "Discard" };

	public RouteRecorderWindow(RoutesViewModel vm, Action<RouteLayer> saved)
	{
		_vm = vm;
		_rec = vm.Recorder;
		_saved = saved;
		Title = "Co-Driver · Record a route";
		Width = 640.0;
		Height = 560.0;
		MinWidth = 520.0;
		MinHeight = 440.0;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		_mode.Items.Add(new ComboBoxItem { Content = "By distance" });
		_mode.Items.Add(new ComboBoxItem { Content = "By time" });
		_mode.SelectedIndex = (_rec.Mode == RecordEvery.Time) ? 1 : 0;
		_mode.SelectionChanged += (object? _, SelectionChangedEventArgs _) => ShowSpacing();
		_every.LostFocus += (object? _, RoutedEventArgs _) => ApplySpacing();
		ShowSpacing();
		MapDefinition track = vm.Track;
		_routeName.Text = (track == null) ? "Recorded route" : ("My " + track.Name + " flight");
		_record.Click += (object? _, RoutedEventArgs _) =>
		{
			ApplySpacing();
			_rec.Start();
			_rec.Feed(_vm.Latest());
			_status.Text = "Recording. Fly the route; press the mark key (Ctrl+F8 unless changed) or Mark here now for points that must be kept.";
			Refresh();
		};
		_pause.Click += (object? _, RoutedEventArgs _) =>
		{
			if (_rec.State == RecorderState.Paused)
			{
				_rec.Resume();
			}
			else
			{
				_rec.Pause();
			}
			Refresh();
		};
		_stop.Click += (object? _, RoutedEventArgs _) =>
		{
			_rec.Stop();
			_status.Text = "Stopped. Name the route and save it, or discard it.";
			Refresh();
		};
		_mark.Click += (object? _, RoutedEventArgs _) =>
		{
			_status.Text = _rec.Mark(_vm.Latest(), _markName.Text) ? ("marked " + _rec.Points[_rec.Points.Count - 1].Name) : ("not marked: " + _rec.Problem);
			_markName.Text = "";
			Refresh();
		};
		_save.Click += (object? _, RoutedEventArgs _) =>
		{
			RouteLayer layer = _vm.SaveRecording(_routeName.Text ?? "", out string message);
			_status.Text = message;
			if (layer != null)
			{
				_rec.Start();
				_rec.Stop();
				_saved(layer);
				Close();
			}
		};
		_discard.Click += (object? _, RoutedEventArgs _) =>
		{
			_rec.Start();
			_rec.Stop();
			_status.Text = "Discarded.";
			Refresh();
		};
		Content = Layout();
		_timer = new DispatcherTimer(TimeSpan.FromMilliseconds(250.0), DispatcherPriority.Background, (object? _, EventArgs _) =>
		{
			if (_rec.State == RecorderState.Recording)
			{
				_rec.Feed(_vm.Latest());
			}
			Refresh();
		});
		Opened += (object? _, EventArgs _) => _timer.Start();
		Closed += (object? _, EventArgs _) =>
		{
			_timer.Stop();
			if (_rec.State is RecorderState.Recording or RecorderState.Paused)
			{
				_rec.Stop();
			}
		};
		Refresh();
	}

	private Control Layout()
	{
		StackPanel root = new StackPanel
		{
			Spacing = 12.0,
			Margin = new Thickness(16.0, 12.0)
		};
		MapDefinition track = _vm.Track;
		root.Children.Add(new TextBlock
		{
			Text = "Fly the route and Co-Driver keeps a point every so often from the position it reads (r_DisplayInfo 3 must be on). Keep this window open while recording; it can sit behind the game." + ((track == null) ? "" : ("  Track: " + track.Name + ".")),
			TextWrapping = TextWrapping.Wrap,
			Foreground = DimBrush
		});
		root.Children.Add(Row(Label("A point"), _mode, new TextBlock { Text = "every", VerticalAlignment = VerticalAlignment.Center }, _every, _unit));
		root.Children.Add(Row(_record, _pause, _stop));
		root.Children.Add(_state);
		root.Children.Add(_stats);
		root.Children.Add(_problem);
		root.Children.Add(Row(_markName, _mark));
		root.Children.Add(new TextBlock
		{
			Text = "The mark key (Ctrl+F8 unless changed) does the same from the game, using the name in the navigation card if one is typed. Marks are kept whatever the spacing and become checkpoints.",
			TextWrapping = TextWrapping.Wrap,
			Foreground = DimBrush,
			FontSize = 12.0
		});
		root.Children.Add(Row(Label("Route"), _routeName, _save, _discard));
		root.Children.Add(_status);
		return new ScrollViewer { Content = root };
	}

	private void ShowSpacing()
	{
		bool time = _mode.SelectedIndex == 1;
		_every.Text = (time ? _rec.EverySeconds : _rec.EveryMetres).ToString("0.##", CultureInfo.InvariantCulture);
		_unit.Text = time ? "seconds" : "metres";
		_rec.Mode = time ? RecordEvery.Time : RecordEvery.Distance;
	}

	private void ApplySpacing()
	{
		bool time = _mode.SelectedIndex == 1;
		if (double.TryParse((_every.Text ?? "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value > 0.0)
		{
			if (time)
			{
				_rec.EverySeconds = Math.Clamp(value, 1.0, 3600.0);
			}
			else
			{
				_rec.EveryMetres = Math.Clamp(value, RouteRecorder.MinimumMoveMetres, 100000.0);
			}
		}
		ShowSpacing();
	}

	private void Refresh()
	{
		RecorderState state = _rec.State;
		_state.Text = state switch
		{
			RecorderState.Recording => "● RECORDING",
			RecorderState.Paused => "❚❚ PAUSED",
			RecorderState.Stopped => (_rec.Points.Count > 0) ? "■ STOPPED - ready to save" : "■ STOPPED",
			_ => "Ready",
		};
		_state.Foreground = (state == RecorderState.Recording) ? RecBrush : ((state == RecorderState.Paused) ? WarnBrush : DimBrush);
		bool active = state is RecorderState.Recording or RecorderState.Paused;
		bool hasRecording = state == RecorderState.Stopped && _rec.Points.Count > 0;
		_record.IsEnabled = !active;
		_record.Content = hasRecording ? "● Record again" : "● Record";
		_pause.IsEnabled = active;
		_pause.Content = (state == RecorderState.Paused) ? "▶ Resume" : "❚❚ Pause";
		_stop.IsEnabled = active;
		_mark.IsEnabled = active;
		_mode.IsEnabled = !active;
		_every.IsEnabled = !active;
		_save.IsEnabled = hasRecording;
		_discard.IsEnabled = hasRecording;
		TimeSpan elapsed = _rec.Elapsed;
		_stats.Text = string.Format(CultureInfo.InvariantCulture, "points {0}   marks {1}   flown {2:0.0} km   time {3:00}:{4:00}:{5:00}{6}", _rec.Points.Count, _rec.MarkCount, _rec.FlownKm, (int)elapsed.TotalHours, elapsed.Minutes, elapsed.Seconds, (_rec.Container.Length > 0) ? ("   on " + _rec.Container) : "");
		_problem.Text = active ? (_rec.Problem ?? "") : "";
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
}
