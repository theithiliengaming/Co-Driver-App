using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race Control ▸ Past Events (v1.5, in place of the Industry tab): the library of every past event, kept on this PC as one
/// comprehensive file per event - a zip with the event as race control saw it (settings, course, entrants, results, penalties,
/// the log) and the server's raw files (each driver's positions and checkpoints). A finished event is saved here by itself the
/// first time Race Control sees it; Save Now saves any event again.
/// </summary>
public sealed class PastEventsPanel : UserControl
{
	private static readonly IBrush Muted = UiTheme.Brush(0xFFB4AFA1u);
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	private readonly IEventDeskSource _desk;
	private readonly StackPanel _list = new StackPanel { Spacing = 6.0 };
	private readonly StackPanel _toSave = new StackPanel { Spacing = 6.0 };
	private readonly TextBlock _status = new TextBlock { FontSize = 12.0, TextWrapping = TextWrapping.Wrap };
	private readonly DispatcherTimer _tick;
	private readonly HashSet<string> _saving = new();
	private string _shape = "-";

	public static string Folder => Path.Combine(Uplink.Contracts.UserData.Folder, "past-events");

	public PastEventsPanel(IEventDeskSource desk)
	{
		_desk = desk;
		Button open = new Button { Content = "Open the Folder" };
		open.Click += (object? _, RoutedEventArgs _) =>
		{
			try
			{
				Directory.CreateDirectory(Folder);
				System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = Folder, UseShellExecute = true });
			}
			catch (Exception ex) { _status.Text = "Couldn't open it: " + ex.Message; }
		};
		Border saveCard = RouteBarLook.Panel();
		saveCard.Child = new StackPanel { Spacing = 6.0, Children =
		{
			new TextBlock { Text = "Your Events", Classes = { "section" } },
			new TextBlock { Text = "Finished events are saved to the library by themselves. Save Now writes any of your events' file again (with the latest results and logs).", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
			_toSave
		} };
		Border libCard = RouteBarLook.Panel();
		libCard.Child = new StackPanel { Spacing = 6.0, Children =
		{
			new TextBlock { Text = "Library", Classes = { "section" } },
			new TextBlock { Text = "One file per event, newest first: event.json (settings, course, entrants, results, penalties and the log) and the server's raw files. It stays on this PC; the server can remove its copy (Checks & Files ▸ Remove from server).", Foreground = Muted, FontSize = 12.0, TextWrapping = TextWrapping.Wrap },
			new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children = { open } },
			_list
		} };
		Content = new ScrollViewer
		{
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
			Content = new StackPanel { Spacing = 12.0, Margin = new Thickness(16.0, 6.0), Children = { _status, saveCard, libCard } }
		};
		_tick = new DispatcherTimer(TimeSpan.FromSeconds(2.0), DispatcherPriority.Background, (object? _, EventArgs _) => Refresh());
		AttachedToVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => { _tick.Start(); _shape = "-"; Refresh(); };
		DetachedFromVisualTree += (object? _, VisualTreeAttachmentEventArgs _) => _tick.Stop();
	}

	private static string FileName(DeskEvent e)
	{
		string safe = new string(e.Name.Select(ch => char.IsLetterOrDigit(ch) || ch is ' ' or '-' or '_' ? ch : '_').ToArray()).Trim();
		return $"{(e.FirstStartUtc ?? DateTime.UtcNow):yyyy-MM-dd} {safe} {e.Id[..Math.Min(6, e.Id.Length)]}.uplink-event.zip";
	}

	private static string PathOf(DeskEvent e) => Path.Combine(Folder, FileName(e));

	private void Refresh()
	{
		var events = _desk.Desk?.Events ?? new List<DeskEvent>();
		// Finished events go into the library by themselves, once.
		foreach (DeskEvent e in events.Where(e => e.Phase == EventPhases.Finished && e.Role != DeskRoles.Marshal && !File.Exists(PathOf(e)) && !_saving.Contains(e.Id)))
			_ = SaveAsync(e, quiet: true);
		string[] files = Directory.Exists(Folder) ? Directory.GetFiles(Folder, "*.uplink-event.zip") : Array.Empty<string>();
		string shape = string.Join(";", events.Select(e => e.Id + e.Phase)) + "|" + string.Join(";", files) + "|" + string.Join(",", _saving);
		if (shape == _shape) return;
		_shape = shape;
		_toSave.Children.Clear();
		foreach (DeskEvent e in events.Where(e => e.Role != DeskRoles.Marshal).OrderByDescending(e => e.FirstStartUtc ?? DateTime.MaxValue))
		{
			bool saved = File.Exists(PathOf(e));
			Button save = new Button { Content = _saving.Contains(e.Id) ? "Saving…" : saved ? "Save Again" : "Save Now", FontSize = 12.0, Padding = new Thickness(8.0, 2.0), IsEnabled = !_saving.Contains(e.Id) };
			save.Click += async (object? _, RoutedEventArgs _) => await SaveAsync(e, quiet: false);
			_toSave.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children =
			{
				save,
				new TextBlock { Text = $"{e.Name} · {EventKinds.Label(e.Kind)} · {e.Phase}" + (saved ? " · in the library" : ""), VerticalAlignment = VerticalAlignment.Center, FontSize = 12.0 }
			} });
		}
		if (_toSave.Children.Count == 0) _toSave.Children.Add(new TextBlock { Text = "No events of yours on the server right now.", Foreground = Muted, FontSize = 12.0 });
		_list.Children.Clear();
		foreach (string path in files.OrderByDescending(Path.GetFileName))
		{
			FileInfo info = new FileInfo(path);
			Button show = new Button { Content = "Show", FontSize = 12.0, Padding = new Thickness(8.0, 2.0) };
			show.Click += (object? _, RoutedEventArgs _) =>
			{
				try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = "explorer.exe", Arguments = $"/select,\"{path}\"", UseShellExecute = true }); }
				catch (Exception ex) { _status.Text = "Couldn't show it: " + ex.Message; }
			};
			Button delete = new Button { Content = "Delete", FontSize = 12.0, Padding = new Thickness(8.0, 2.0) };
			bool sure = false;
			delete.Click += (object? _, RoutedEventArgs _) =>
			{
				if (!sure) { sure = true; delete.Content = "Really delete?"; return; }
				try { File.Delete(path); _shape = "-"; Refresh(); }
				catch (Exception ex) { _status.Text = "Couldn't delete it: " + ex.Message; }
			};
			string name = Path.GetFileName(path).Replace(".uplink-event.zip", "");
			_list.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Children =
			{
				show, delete,
				new TextBlock { Text = $"{name} · {info.Length / 1024.0:0} KB", VerticalAlignment = VerticalAlignment.Center, FontSize = 12.0 }
			} });
		}
		if (_list.Children.Count == 0) _list.Children.Add(new TextBlock { Text = "No past events yet. They appear here when they finish.", Foreground = Muted, FontSize = 12.0 });
	}

	/// <summary>Writes the event's file: event.json (as race control sees it) and the server's raw files, if it still has them.</summary>
	private async Task SaveAsync(DeskEvent e, bool quiet)
	{
		if (!_saving.Add(e.Id)) return;
		_shape = "-";
		try
		{
			byte[]? raw = null;
			EventReply r = await _desk.AskAsync(new EventRequest { Action = EventRequest.Download, EventId = e.Id });
			if (r.Ok && r.Key != null) raw = await _desk.GetAsync("/api/event-files/" + r.Key);
			Directory.CreateDirectory(Folder);
			string path = PathOf(e);
			string temp = path + ".part";
			await using (FileStream fs = File.Create(temp))
			using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
			{
				ZipArchiveEntry ev = zip.CreateEntry("event.json");
				await using (Stream s = ev.Open()) await JsonSerializer.SerializeAsync(s, e, Json);
				ZipArchiveEntry about = zip.CreateEntry("README.txt");
				await using (StreamWriter w = new StreamWriter(about.Open()))
					await w.WriteAsync($"{e.Name}\r\n{EventKinds.Label(e.Kind)} · run by {e.Coordinator}\r\nSaved by Interstellar Uplink {DateTime.Now:yyyy-MM-dd HH:mm}.\r\n\r\nevent.json: the event as race control saw it - settings, course, entrants, results, penalties and the log.\r\nraw/: the server's files for the event (each driver's positions and checkpoints)" + (raw == null ? " - not included: the server no longer had them." : ".") + "\r\n");
				if (raw != null)
				{
					using ZipArchive inner = new ZipArchive(new MemoryStream(raw), ZipArchiveMode.Read);
					foreach (ZipArchiveEntry src in inner.Entries.Where(x => x.Length > 0 || !x.FullName.EndsWith('/')))
					{
						ZipArchiveEntry copy = zip.CreateEntry("raw/" + src.FullName);
						await using Stream from = src.Open();
						await using Stream to = copy.Open();
						await from.CopyToAsync(to);
					}
				}
			}
			File.Move(temp, path, overwrite: true);
			if (!quiet || raw == null) _status.Text = $"Saved {e.Name} to the library" + (raw == null ? " (without the raw files - the server no longer had them)." : ".");
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException) { _status.Text = $"Couldn't save {e.Name}: {ex.Message}"; }
		finally { _saving.Remove(e.Id); _shape = "-"; }
	}
}
