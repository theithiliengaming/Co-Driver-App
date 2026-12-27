using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

/// <summary>
/// Saving a route to its file. A route's first save (or one whose file has gone) opens Save As so you choose where it
/// lives; after that Save overwrites that same file, wherever it is.
/// </summary>
public static class RouteFiles
{
	public static async Task<(bool Ok, string Message)> SaveAsync(Visual from, RouteStore store, RouteLayer layer, bool saveAs = false)
	{
		string? file = store.FileOf(layer.Id);
		if (file != null && !saveAs && !store.IsMissing(layer.Id))
			return store.Save(layer, out string? problem) ? (true, $"'{layer.Name}' saved to {System.IO.Path.GetFileName(file)}") : (false, problem ?? "could not save the route");
		if (TopLevel.GetTopLevel(from) is not { } top) return (false, "could not open Save As");
		try
		{
			string startIn = file != null ? System.IO.Path.GetDirectoryName(file) ?? store.Folder : store.Folder;
			System.IO.Directory.CreateDirectory(store.Folder);
			IStorageFolder? start = await top.StorageProvider.TryGetFolderFromPathAsync(startIn) ?? await top.StorageProvider.TryGetFolderFromPathAsync(store.Folder);
			IStorageFile? picked = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = $"Save route '{layer.Name}'",
				SuggestedFileName = file != null ? System.IO.Path.GetFileName(file) : RouteFile.FileNameFor(layer),
				DefaultExtension = ".json",
				SuggestedStartLocation = start,
				FileTypeChoices = new[] { new FilePickerFileType("Route") { Patterns = new[] { "*.route.json" } } }
			});
			if (picked == null) return (false, $"'{layer.Name}' not saved");
			string? path = picked.TryGetLocalPath();
			if (path == null) return (false, "that place can't be used for a route file - pick a folder on this PC");
			if (!path.EndsWith(RouteFile.Extension, StringComparison.OrdinalIgnoreCase) && path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
				path = path[..^".json".Length] + RouteFile.Extension;
			return store.SaveAs(layer, path, out string? problem2) ? (true, $"'{layer.Name}' saved as {System.IO.Path.GetFileName(path)}") : (false, problem2 ?? "could not save the route");
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
		{
			return (false, "could not save: " + ex.Message);
		}
	}

	/// <summary>Drops a route's unsaved edits: back to its file, or off My Routes when it was never saved.</summary>
	public static string Discard(RouteStore store, RouteLayer layer)
	{
		if (store.FileOf(layer.Id) == null)
		{
			store.Unlink(layer.Id);
			return $"'{layer.Name}' was never saved - it's gone";
		}
		return store.Revert(layer.Id, out string? problem) ? $"changes to '{layer.Name}' discarded" : problem ?? "could not discard";
	}

	// ================================================================ v2.1 shared toolbar: Import, Export, Export As

	/// <summary>
	/// Export (an Uplink route file) or Export As (also a spreadsheet, GPX or KML for Google Earth, Gaia, onX and CalTopo).
	/// GPX and KML carry latitude and longitude on the route's own moon or planet.
	/// </summary>
	public static async Task<string> ExportAsync(Visual from, RouteLayer layer, double radiusKm, bool anyFormat)
	{
		if (TopLevel.GetTopLevel(from) is not { } top) return "could not open Export";
		try
		{
			var choices = new List<FilePickerFileType> { new("Uplink route (.route.json)") { Patterns = new[] { "*.route.json" } } };
			if (anyFormat)
			{
				choices.Add(new("Spreadsheet (.csv)") { Patterns = new[] { "*.csv" } });
				choices.Add(new("GPX (.gpx)") { Patterns = new[] { "*.gpx" } });
				choices.Add(new("Google Earth (.kml)") { Patterns = new[] { "*.kml" } });
			}
			IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = anyFormat ? $"Export '{layer.Name}' as…" : $"Export '{layer.Name}'",
				SuggestedFileName = RouteFile.FileNameFor(layer),
				DefaultExtension = ".json",
				FileTypeChoices = choices
			});
			if (file == null) return "not exported";
			string name = file.Name.ToLowerInvariant(), body = NavMapNotes.BodyName(layer.Container);
			var points = layer.Points.Select(p => (p.Name, p.Note, new Uplink.Contracts.Vec3(p.X, p.Y, p.Z))).ToList();
			byte[] bytes = name.EndsWith(".csv") ? new System.Text.UTF8Encoding(true).GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(RouteCsv.Write(layer, body))).ToArray()
				: name.EndsWith(".gpx") ? System.Text.Encoding.UTF8.GetBytes(MapFiles.ToGpx(layer.Name, body, radiusKm, points))
				: name.EndsWith(".kml") ? System.Text.Encoding.UTF8.GetBytes(MapFiles.ToKml(layer.Name, body, radiusKm, points))
				: RouteFile.Write(layer);
			await using (var stream = await file.OpenWriteAsync())
			{
				stream.SetLength(0L);
				await stream.WriteAsync(bytes);
			}
			return $"'{layer.Name}' exported as {file.Name}";
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
		{
			return "could not export: " + ex.Message;
		}
	}

	/// <summary>
	/// Import: an Uplink route file (linked where it is), a spreadsheet (a route per moon or planet), or GPX / KML - whose
	/// points go onto <paramref name="into"/> (the route being edited), placed by latitude and longitude on its body.
	/// Returns the message and the route to show, if any.
	/// </summary>
	public static async Task<(string Message, RouteLayer? Shown)> ImportAsync(Visual from, RoutesViewModel vm, Uplink.Navigation.Editing.RouteEditor? into)
	{
		if (TopLevel.GetTopLevel(from) is not { } top) return ("could not open Import", null);
		try
		{
			var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = "Import a route",
				AllowMultiple = false,
				FileTypeFilter = new[]
				{
					new FilePickerFileType("Routes, spreadsheets, GPX and KML") { Patterns = new[] { "*.route.json", "*.json", "*.csv", "*.tsv", "*.txt", "*.gpx", "*.kml" } },
					new FilePickerFileType("Uplink route") { Patterns = new[] { "*.route.json", "*.json" } },
					new FilePickerFileType("Spreadsheet (CSV)") { Patterns = new[] { "*.csv", "*.tsv", "*.txt" } },
					new FilePickerFileType("GPX or KML (onto the route you're editing)") { Patterns = new[] { "*.gpx", "*.kml" } }
				}
			});
			if (files.Count == 0) return ("nothing imported", null);
			var f = files[0];
			byte[] bytes;
			await using (var stream = await f.OpenReadAsync())
			{
				if (stream.CanSeek && stream.Length > 5_000_000) return (f.Name + " is too big (5 MB at most)", null);
				using var buffer = new System.IO.MemoryStream();
				await stream.CopyToAsync(buffer);
				bytes = buffer.ToArray();
			}
			string lower = f.Name.ToLowerInvariant();
			if (lower.EndsWith(".gpx") || lower.EndsWith(".kml"))
			{
				if (into == null) return ("open a route to edit first - GPX and KML points go onto it, on its moon or planet", null);
				var read = MapFiles.Read(System.Text.Encoding.UTF8.GetString(bytes), out string? why);
				if (read == null || read.Count == 0) return (f.Name + " was not imported: " + (why ?? "no points"), null);
				var spots = read.Take(RouteLayer.MaxPoints - into.Route.Points.Count).Select(p => Geodetic.ToLocal(p.At, into.RadiusKm)).ToList();
				int n = into.AddPoints(spots, System.IO.Path.GetFileNameWithoutExtension(f.Name));
				for (int i = 0; i < n; i++) { var made = into.Route.Points[^(n - i)]; made.Name = read[i].Name; made.Note = read[i].Note; made.HeightGuessed = false; }
				return ($"{n} points from {f.Name} added to '{into.Route.Name}'", into.Route);
			}
			if (lower.EndsWith(".csv") || lower.EndsWith(".tsv") || lower.EndsWith(".txt"))
			{
				var (made, message) = vm.ImportCsv(System.Text.Encoding.UTF8.GetString(bytes), f.Name, null);
				return (message, made.FirstOrDefault());
			}
			if (f.TryGetLocalPath() is { } path && vm.Store.Link(path, out RouteLayer? linked, out bool wasThere, out string? problem) && linked != null)
				return (wasThere ? $"'{linked.Name}' now comes from {path}" : $"'{linked.Name}' added to My Routes - {linked.Points.Count} points", linked);
			if (vm.Store.TryImport(bytes, out RouteLayer? layer, out bool replaced, out string? importProblem) && layer != null)
				return (replaced ? $"'{layer.Name}' replaced your copy of the same route" : $"'{layer.Name}' imported - {layer.Points.Count} points", layer);
			return (f.Name + " was not imported: " + importProblem, null);
		}
		catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
		{
			return ("could not import: " + ex.Message, null);
		}
	}
}
