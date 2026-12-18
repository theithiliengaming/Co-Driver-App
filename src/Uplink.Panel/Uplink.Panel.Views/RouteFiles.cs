using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Uplink.Navigation;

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
}
