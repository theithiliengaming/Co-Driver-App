using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Uplink.MapEditor;

namespace Uplink.Panel.Views;

/// <summary>
/// The open / save windows for track files (.pfmap), for any page: the Tracks page's Import and Export. v2.1.5 fix: they
/// used to be set up only by the old Maps screen, so on the Tracks page the buttons did nothing. Opens over the window
/// the page is in, or the main window when the page isn't shown.
/// </summary>
public sealed class MapFileDialogs : IMapFiles
{
	private const long MaxBytes = 32 * 1024 * 1024;

	private readonly Control _owner;

	public MapFileDialogs(Control owner) => _owner = owner;

	/// <summary>Why the last open or save didn't go through (null when it did, or it was canceled).</summary>
	public string? Problem { get; private set; }

	private TopLevel? Top() =>
		TopLevel.GetTopLevel(_owner) ?? (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

	public async Task<(string Name, byte[] Bytes)?> OpenAsync(string title, string extension)
	{
		Problem = null;
		if (Top() is not { } top) { Problem = "no window to open the file picker over"; return null; }
		IReadOnlyList<IStorageFile> files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = title,
			AllowMultiple = false,
			FileTypeFilter = new[] { new FilePickerFileType("Track file (" + extension + ")") { Patterns = new[] { "*" + extension } }, FilePickerFileTypes.All }
		});
		if (files.Count == 0) return null;
		await using Stream stream = await files[0].OpenReadAsync();
		if (stream.CanSeek && stream.Length > MaxBytes) return (files[0].Name, Array.Empty<byte>());
		using var memory = new MemoryStream();
		await stream.CopyToAsync(memory);
		return (files[0].Name, memory.ToArray());
	}

	public async Task<bool> SaveAsync(string title, string suggestedName, byte[] bytes)
	{
		Problem = null;
		if (Top() is not { } top) { Problem = "no window to open the save window over"; return false; }
		IStorageFile? file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
		{
			Title = title,
			SuggestedFileName = suggestedName,
			DefaultExtension = Path.GetExtension(suggestedName),
			FileTypeChoices = new[] { new FilePickerFileType("Track file (.pfmap)") { Patterns = new[] { "*.pfmap" } } }
		});
		if (file == null) return false;
		await using Stream stream = await file.OpenWriteAsync();
		stream.SetLength(0L);
		await stream.WriteAsync(bytes);
		return true;
	}
}
