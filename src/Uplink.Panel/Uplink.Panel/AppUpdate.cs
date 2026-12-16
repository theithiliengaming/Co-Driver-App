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

/// <summary>A Co-Driver build: version.json beside the app, or the one the server offers (download/version.json).</summary>
public sealed record AppVersionInfo
{
	public string Version { get; init; } = "dev";
	/// <summary>The build number: always goes up, so it decides which is newer.</summary>
	public int Build { get; init; }
	public string Commit { get; init; } = "";
	public string? Url { get; init; }
	public string? Sha256 { get; init; }
	public long Size { get; init; }

	public string Label => (Version == "dev" ? "development build" : "v" + Version) + (Build > 0 ? $" (build {Build})" : "");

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
		"pending-crew.json", "offered-to-races.txt", "party-local.json", "race-hud.json", "start-mode.json", "routes-settings.json", "race-control.key", "rally-cards.json"
	};
	public static readonly string[] KeepFolders = { "routes", "runs", "rally-decks" };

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
		if (web == null) return (null, "this Co-Driver has no server set up");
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
		if (!OperatingSystem.IsWindows()) return "updating is for the Windows app";
		string staging = Path.Combine(AppFolder, ".update");
		try
		{
			if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
			Directory.CreateDirectory(staging);
			string zipPath = Path.Combine(staging, "Co-Driver.zip");
			progress?.Report($"Downloading {offer.Label}…");
			using (var response = await Http.GetAsync(web.TrimEnd('/') + (offer.Url ?? "/download/Co-Driver-win-x64.zip"), HttpCompletionOption.ResponseHeadersRead, token))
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
			string source = Directory.Exists(Path.Combine(unpacked, "Co-Driver")) ? Path.Combine(unpacked, "Co-Driver") : unpacked;
			if (!File.Exists(Path.Combine(source, "Co-Driver.exe"))) return "the download has no Co-Driver.exe in it";
			string exe = Environment.ProcessPath ?? Path.Combine(AppFolder, "Co-Driver.exe");
			string script = Path.Combine(staging, "update.cmd");
			File.WriteAllText(script, Script(Environment.ProcessId, source, AppFolder, exe, staging), Encoding.ASCII);
			Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{script}\"") { CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = Path.GetTempPath() });
			progress?.Report("Restarting Co-Driver…");
			return null;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or HttpRequestException or TaskCanceledException)
		{
			return "the update could not be prepared: " + ex.Message + (ex is UnauthorizedAccessException ? " (is Co-Driver in a folder you can write to?)" : "");
		}
	}

	/// <summary>The hand-over script: waits for Co-Driver to close, copies the new files in, starts it again.</summary>
	public static string Script(int pid, string source, string appFolder, string exe, string staging)
	{
		string keepFiles = string.Join(" ", KeepFiles.Select(f => "\"" + f + "\""));
		// A Windows script: Windows separators, whatever machine wrote it.
		string In(string name) => appFolder.TrimEnd('\\') + "\\" + name;
		string keepDirs = string.Join(" ", KeepFolders.Select(d => "\"" + In(d) + "\""));
		return "@echo off\r\n"
			+ "rem Co-Driver update: wait for Co-Driver to close, copy the new files in, start it again.\r\n"
			+ ":wait\r\n"
			+ $"tasklist /FI \"PID eq {pid}\" 2>nul | find \"{pid}\" >nul && (ping -n 2 127.0.0.1 >nul & goto wait)\r\n"
			+ $"robocopy \"{source}\" \"{appFolder}\" /E /R:10 /W:1 /NFL /NDL /NJH /NJS /NP /XF {keepFiles} /XD {keepDirs} >nul\r\n"
			+ $"if errorlevel 8 (echo The update could not copy every file - download Co-Driver again from your server's page.> \"{In("update-failed.txt")}\") else (del /q \"{In("update-failed.txt")}\" 2>nul)\r\n"
			+ $"start \"\" \"{exe}\"\r\n"
			+ $"rmdir /s /q \"{staging}\"\r\n";
	}
}
