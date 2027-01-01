using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Uplink.Panel;

/// <summary>An Interstellar Uplink build: version.json beside the app, or the one the server offers (download/version.json).</summary>
public sealed record AppVersionInfo
{
	public string Version { get; init; } = "dev";
	/// <summary>The build number: always goes up, so it decides which is newer.</summary>
	public int Build { get; init; }
	public string Commit { get; init; } = "";
	public string? Url { get; init; }
	public string? Sha256 { get; init; }
	public long Size { get; init; }
	/// <summary>Uplink for Linux (v2.0): the tar.gz folder download.</summary>
	public string? LinuxUrl { get; init; }
	public string? LinuxSha256 { get; init; }
	public long LinuxSize { get; init; }
	/// <summary>Uplink for Linux (v2.0): the AppImage download (one file).</summary>
	public string? AppImageUrl { get; init; }
	public string? AppImageSha256 { get; init; }
	public long AppImageSize { get; init; }

	public string Label => (Version == "dev" ? "development build" : "v" + Version) + (Build > 0 ? $" (build {Build})" : "");

	/// <summary>The release line a development build belongs to (shown in the title bar instead of "development build").</summary>
	public const string Line = "2.1";

	/// <summary>Only the version, for the title bar (v2.0 design): "v2.0.1", or the release line for a development build.</summary>
	public string Short => "v" + (Version == "dev" ? Line : Version);

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

	public static AppVersionInfo? Parse(string json)
	{
		try { return JsonSerializer.Deserialize<AppVersionInfo>(json.TrimStart('﻿'), Json); }
		catch (JsonException) { return null; }
	}

	/// <summary>Whether the offered build is newer than this one.</summary>
	public bool IsNewerThan(AppVersionInfo current) => Build > current.Build;
}

/// <summary>
/// Settings ▸ UPDATES: Co-Driver updates itself from its server. It downloads the zip the server offers, checks its
/// SHA-256, unpacks it beside the app, and hands over to a small script that waits for Co-Driver to close, copies the
/// new files in (never the racer's own settings, routes, runs or saved places), and starts the new Co-Driver.
/// </summary>
public static class AppUpdate
{
	/// <summary>Files and folders in the app folder that belong to the racer: an update never touches them.</summary>
	public static readonly string[] KeepFiles =
	{
		"panel-settings.json", "appearance.json", "nav-points.json", "nav-corrections.json", "pending-arrivals.json",
		"pending-crew.json", "offered-to-races.txt", "party-local.json", "race-hud.json", "start-mode.json", "routes-settings.json", "race-control.key", "rally-cards.json",
		"game-telemetry.json", "telemetry-panels.json", "storage-folders.json", "flight-bests.json", "ground-map.json", "my-maps-moved.json",
		"examples-installed.txt", "overlay-layout.json", "overlay-extras.json", "group-panels.json", "app-flavour.txt",
		"inputs.json", "touch-deck.json", "side-bar.json", "player-loadout.json"
	};
	public static readonly string[] KeepFolders = { "routes", "runs", "rally-decks", "flight-courses", "terrain", "maps-local" };

	public static string AppFolder => AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

	/// <summary>This build (version.json beside the app; none: a development build).</summary>
	public static AppVersionInfo Current { get; } = ReadCurrent();

	private static AppVersionInfo ReadCurrent()
	{
		try
		{
			string path = Path.Combine(AppFolder, "version.json");
			if (File.Exists(path) && AppVersionInfo.Parse(File.ReadAllText(path)) is { } v) return v;
		}
		catch (IOException) { }
		return new AppVersionInfo();
	}

	/// <summary>The last check's answer (for the start screen): the newer build on offer, or null.</summary>
	public static AppVersionInfo? Available { get; private set; }

	private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(5) };

	/// <summary>What the server offers; null with a reason when it can't be asked.</summary>
	public static async Task<(AppVersionInfo? Offer, string? Problem)> CheckAsync(string? web, CancellationToken token = default)
	{
		if (web == null) return (null, "this Uplink has no server set up");
		try
		{
			using var response = await Http.GetAsync(web.TrimEnd('/') + "/download/version.json", token);
			if (!response.IsSuccessStatusCode) return (null, response.StatusCode == System.Net.HttpStatusCode.NotFound
				? "the server doesn't offer updates yet (it needs the newer installer)"
				: $"the server answered {(int)response.StatusCode}");
			var offer = AppVersionInfo.Parse(await response.Content.ReadAsStringAsync(token));
			if (offer == null) return (null, "the server's version file could not be read");
			Available = offer.IsNewerThan(Current) ? offer : null;
			return (offer, null);
		}
		catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
		{
			return (null, "the server could not be reached: " + ex.Message);
		}
	}

	/// <summary>
	/// Downloads and checks the offered build, unpacks it, and starts the script that swaps it in once Co-Driver closes.
	/// Returns null when ready (the caller then closes Co-Driver), or the problem.
	/// </summary>
	public static async Task<string?> PrepareAsync(string web, AppVersionInfo offer, IProgress<string>? progress = null, CancellationToken token = default)
	{
		if (!OperatingSystem.IsWindows()) return await PrepareLinuxAsync(web, offer, progress, token);
		string staging = Path.Combine(AppFolder, ".update");
		try
		{
			if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
			Directory.CreateDirectory(staging);
			string zipPath = Path.Combine(staging, "Interstellar-Uplink.zip");
			progress?.Report($"Downloading {offer.Label}…");
			using (var response = await Http.GetAsync(web.TrimEnd('/') + (offer.Url ?? "/download/Interstellar-Uplink-win-x64.zip"), HttpCompletionOption.ResponseHeadersRead, token))
			{
				if (!response.IsSuccessStatusCode) return $"the download failed (the server answered {(int)response.StatusCode})";
				await using var from = await response.Content.ReadAsStreamAsync(token);
				await using var to = File.Create(zipPath);
				var buffer = new byte[81920];
				long done = 0, total = response.Content.Headers.ContentLength ?? offer.Size;
				int read, lastShown = -1;
				while ((read = await from.ReadAsync(buffer, token)) > 0)
				{
					await to.WriteAsync(buffer.AsMemory(0, read), token);
					done += read;
					int pct = total > 0 ? (int)(done * 100 / total) : -1;
					if (pct != lastShown && pct % 5 == 0) { lastShown = pct; progress?.Report($"Downloading {offer.Label}… {pct}%"); }
				}
			}
			progress?.Report("Checking the download…");
			if (!string.IsNullOrEmpty(offer.Sha256))
			{
				await using var check = File.OpenRead(zipPath);
				string sha = Convert.ToHexString(await SHA256.HashDataAsync(check, token));
				if (!string.Equals(sha, offer.Sha256, StringComparison.OrdinalIgnoreCase)) return "the download is damaged (its checksum doesn't match) - try again";
			}
			progress?.Report("Unpacking…");
			string unpacked = Path.Combine(staging, "new");
			ZipFile.ExtractToDirectory(zipPath, unpacked);
			// v2.0: downloads hold their files at the top (so v1.x updaters can read them too); older ones in a folder.
			string source = new[] { "Interstellar-Uplink", "Co-Driver" }.Select(d => Path.Combine(unpacked, d)).FirstOrDefault(Directory.Exists) ?? unpacked;
			string? program = new[] { ProgramFile, LauncherFile }.FirstOrDefault(f => File.Exists(Path.Combine(source, f)));
			if (program == null) return "the download has no " + ProgramFile + " in it";
			// Start the program the download brings: Uplink.exe from v2.0 on (Co-Driver.exe in an older build).
			string exe = Path.Combine(AppFolder, program);
			string script = Path.Combine(staging, "update.cmd");
			File.WriteAllText(script, Script(Environment.ProcessId, source, AppFolder, exe, staging), Encoding.ASCII);
			Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{script}\"") { CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = Path.GetTempPath() });
			progress?.Report("Restarting Interstellar Uplink…");
			return null;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or HttpRequestException or TaskCanceledException)
		{
			return "the update could not be prepared: " + ex.Message + (ex is UnauthorizedAccessException ? " (is Uplink in a folder you can write to?)" : "");
		}
	}

	/// <summary>The Linux program file (v2.0).</summary>
	public const string LinuxProgramFile = "Uplink";

	/// <summary>The AppImage file this Uplink runs from, or null when it runs from a folder (the tar.gz).</summary>
	public static string? AppImage => Environment.GetEnvironmentVariable("APPIMAGE") is { Length: > 0 } a && File.Exists(a) ? a : null;

	/// <summary>
	/// Uplink for Linux (v2.0): an AppImage downloads its new AppImage beside itself; a folder downloads the tar.gz and
	/// unpacks it. Either way a small shell script waits for Uplink to close, swaps the new one in, and starts it again.
	/// </summary>
	private static async Task<string?> PrepareLinuxAsync(string web, AppVersionInfo offer, IProgress<string>? progress, CancellationToken token)
	{
		string? image = AppImage;
		string? url = image != null ? offer.AppImageUrl : offer.LinuxUrl;
		if (url == null) return "the server doesn't offer the Linux version yet (it needs the v2.0 installer)";
		string staging = image != null ? image + ".update" : Path.Combine(AppFolder, ".update");
		try
		{
			if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
			Directory.CreateDirectory(staging);
			string file = Path.Combine(staging, image != null ? "Uplink.AppImage" : "Interstellar-Uplink.tar.gz");
			progress?.Report($"Downloading {offer.Label}…");
			using (var response = await Http.GetAsync(web.TrimEnd('/') + url, HttpCompletionOption.ResponseHeadersRead, token))
			{
				if (!response.IsSuccessStatusCode) return $"the download failed (the server answered {(int)response.StatusCode})";
				await using var from = await response.Content.ReadAsStreamAsync(token);
				await using var to = File.Create(file);
				await from.CopyToAsync(to, token);
			}
			string? sha = image != null ? offer.AppImageSha256 : offer.LinuxSha256;
			if (!string.IsNullOrEmpty(sha))
			{
				progress?.Report("Checking the download…");
				await using var check = File.OpenRead(file);
				if (!string.Equals(Convert.ToHexString(await SHA256.HashDataAsync(check, token)), sha, StringComparison.OrdinalIgnoreCase)) return "the download is damaged (its checksum doesn't match) - try again";
			}
			string script = Path.Combine(staging, "update.sh");
			if (image != null)
			{
				File.SetUnixFileMode(file, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
				File.WriteAllText(script, LinuxImageScript(Environment.ProcessId, file, image, staging));
			}
			else
			{
				progress?.Report("Unpacking…");
				string unpacked = Path.Combine(staging, "new");
				Directory.CreateDirectory(unpacked);
				await using (var raw = File.OpenRead(file))
				await using (var gz = new GZipStream(raw, CompressionMode.Decompress))
					await System.Formats.Tar.TarFile.ExtractToDirectoryAsync(gz, unpacked, overwriteFiles: true, token);
				string source = Directory.Exists(Path.Combine(unpacked, "Interstellar-Uplink")) ? Path.Combine(unpacked, "Interstellar-Uplink") : unpacked;
				if (!File.Exists(Path.Combine(source, LinuxProgramFile))) return "the download has no " + LinuxProgramFile + " in it";
				File.WriteAllText(script, LinuxFolderScript(Environment.ProcessId, source, AppFolder, staging));
			}
			File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
			Process.Start(new ProcessStartInfo("/bin/sh", $"\"{script}\"") { UseShellExecute = false, WorkingDirectory = Path.GetTempPath() });
			progress?.Report("Restarting Interstellar Uplink…");
			return null;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or HttpRequestException or TaskCanceledException)
		{
			return "the update could not be prepared: " + ex.Message + (ex is UnauthorizedAccessException ? " (is Uplink in a folder you can write to?)" : "");
		}
	}

	private static string Quote(string s) => "'" + s.Replace("'", "'\\''") + "'";

	/// <summary>Linux, folder install: wait for Uplink to close, replace the shipped plugins whole, copy the new files in, start it.</summary>
	public static string LinuxFolderScript(int pid, string source, string appFolder, string staging) =>
		"#!/bin/sh\n"
		+ $"i=0; while kill -0 {pid} 2>/dev/null && [ $i -lt 100 ]; do sleep 0.2; i=$((i+1)); done\n"
		+ $"if [ -d {Quote(Path.Combine(source, "plugins"))} ]; then rm -rf {Quote(Path.Combine(appFolder, "plugins"))}; fi\n"
		+ $"cp -a {Quote(source)}/. {Quote(appFolder)}/ || echo \"the new files couldn't be copied in\" > {Quote(Path.Combine(appFolder, "update-failed.txt"))}\n"
		+ $"chmod +x {Quote(Path.Combine(appFolder, LinuxProgramFile))}\n"
		+ $"cd {Quote(appFolder)} && nohup {Quote(Path.Combine(appFolder, LinuxProgramFile))} >/dev/null 2>&1 &\n"
		+ $"rm -rf {Quote(staging)}\n";

	/// <summary>Linux, AppImage: wait for Uplink to close, put the new AppImage in the old one's place, start it.</summary>
	public static string LinuxImageScript(int pid, string newImage, string image, string staging) =>
		"#!/bin/sh\n"
		+ $"i=0; while kill -0 {pid} 2>/dev/null && [ $i -lt 100 ]; do sleep 0.2; i=$((i+1)); done\n"
		+ $"mv -f {Quote(newImage)} {Quote(image)} || echo \"the new AppImage couldn't replace the old one\" > {Quote(image + ".update-failed.txt")}\n"
		+ $"nohup {Quote(image)} >/dev/null 2>&1 &\n"
		+ $"rm -rf {Quote(staging)}\n";

	/// <summary>
	/// The hand-over script: waits for Co-Driver to close (20 s at most), then ends any Co-Driver still running from this
	/// folder - a leftover window from an earlier run holds the program files and stops them being replaced, which left
	/// v1.1.4 installs saying v1.4 on the old program - copies the new files in (twice if a file was still held), writes
	/// update-failed.txt if it still couldn't, refreshes Windows' icon cache so shortcuts show the new icon, and starts
	/// Co-Driver again.
	/// </summary>
	/// <summary>v2.0: the program file, and the launcher kept beside it so old shortcuts and v1.x updaters still work.</summary>
	public const string ProgramFile = "Uplink.exe";
	public const string LauncherFile = "Co-Driver.exe";

	public static string Script(int pid, string source, string appFolder, string exe, string staging)
	{
		string keepFiles = string.Join(" ", KeepFiles.Select(f => "\"" + f + "\""));
		// A Windows script: Windows separators, whatever machine wrote it.
		string folder = appFolder.TrimEnd('\\');
		string In(string name) => folder + "\\" + name;
		string keepDirs = string.Join(" ", KeepFolders.Select(d => "\"" + In(d) + "\""));
		// version.json is left out here and copied last, only once everything else is in: an update that didn't finish
		// keeps the old version number, so the app still offers the update (and never claims a version it isn't).
		string copy = $"robocopy \"{source}\" \"{appFolder}\" /E /R:5 /W:1 /NFL /NDL /NJH /NJS /NP /XF {keepFiles} \"version.json\" /XD {keepDirs} >nul\r\n";
		// Every process whose program is in this folder (only this install's Co-Driver, never one installed elsewhere).
		string ps = folder.Replace("'", "''");
		string endAll = "powershell -NoProfile -ExecutionPolicy Bypass -Command \"Get-Process | Where-Object { $_.Path -and $_.Path.StartsWith('"
			+ ps + "\\', [System.StringComparison]::OrdinalIgnoreCase) } | Stop-Process -Force\" >nul 2>&1\r\n";
		return "@echo off\r\n"
			+ "rem Interstellar Uplink update: wait for Uplink to close, end any copy still running here, copy the new files in, start it again.\r\n"
			+ "set tries=0\r\n"
			+ ":wait\r\n"
			+ $"tasklist /FI \"PID eq {pid}\" 2>nul | find \"{pid}\" >nul || goto closed\r\n"
			+ "set /a tries+=1\r\n"
			+ "if %tries% geq 20 goto closed\r\n"
			+ "ping -n 2 127.0.0.1 >nul\r\n"
			+ "goto wait\r\n"
			+ ":closed\r\n"
			+ endAll
			+ "ping -n 3 127.0.0.1 >nul\r\n"
			// v2.0: the plugins shipped with Uplink are replaced whole, so a file a plugin no longer has can't stay behind and
			// spoil its signature. Only when the download brings its own; plugins the racer added live in their Uplink folder.
			+ $"if exist \"{source}\\plugins\" if exist \"{In("plugins")}\" rmdir /S /Q \"{In("plugins")}\"\r\n"
			+ copy
			+ "if not errorlevel 8 goto copied\r\n"
			+ endAll
			+ "ping -n 4 127.0.0.1 >nul\r\n"
			+ copy
			+ "if not errorlevel 8 goto copied\r\n"
			+ $"echo The update could not replace every file (something still had Uplink open). Close every Uplink window, end Uplink in Task Manager, and press Update again - or download Interstellar Uplink again from your server's page.> \"{In("update-failed.txt")}\"\r\n"
			+ "goto start\r\n"
			+ ":copied\r\n"
			+ $"copy /y \"{source}\\version.json\" \"{In("version.json")}\" >nul 2>&1\r\n"
			+ $"del /q \"{In("update-failed.txt")}\" 2>nul\r\n"
			+ ":start\r\n"
			+ "ie4uinit.exe -show >nul 2>&1\r\n"
			+ $"start \"\" \"{exe}\"\r\n"
			+ $"rmdir /s /q \"{staging}\"\r\n";
	}

	/// <summary>Why the last update didn't finish (update-failed.txt beside the app), or null.</summary>
	public static string? LastFailure()
	{
		try
		{
			string path = Path.Combine(AppFolder, "update-failed.txt");
			return File.Exists(path) ? File.ReadAllText(path).Trim() : null;
		}
		catch (IOException) { return null; }
	}
}
