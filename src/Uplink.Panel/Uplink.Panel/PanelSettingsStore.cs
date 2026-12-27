using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Capture;
using Uplink.Contracts;

namespace Uplink.Panel;

public sealed class PanelSettingsStore
{
	private readonly string _path;

	public string FilePath => _path;

	public string? LastLoadError { get; private set; }

	public string? LastLoadNote { get; private set; }

	public bool LoadedCredentialWasReadable { get; private set; }

	public string? LastSaveNote { get; private set; }

	public PanelSettingsStore(string? path = null)
	{
		_path = path ?? Path.Combine(Uplink.Contracts.UserData.Folder, "panel-settings.json");
	}

	public PanelSettings Load()
	{
		LastLoadError = null;
		LastLoadNote = null;
		LoadedCredentialWasReadable = false;
		try
		{
			if (!File.Exists(_path))
			{
				return new PanelSettings();
			}
			PanelSettings panelSettings = MigrateBox((JsonSerializer.Deserialize(File.ReadAllText(_path), PanelSettingsJsonContext.Default.PanelSettingsDto)?.ApplyTo(new PanelSettings()) ?? new PanelSettings()).Clamp());
			string corePairing = panelSettings.CorePairing;
			LoadedCredentialWasReadable = corePairing != null && corePairing.Length > 0 && !ProtectedSecret.IsProtected(panelSettings.CorePairing);
			return panelSettings with
			{
				CorePairing = ProtectedSecret.Reveal(panelSettings.CorePairing)
			};
		}
		catch (Exception ex) when ((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			LastLoadError = "could not read " + Path.GetFileName(_path) + ": " + ex.Message;
			return new PanelSettings();
		}
	}

	private PanelSettings MigrateBox(PanelSettings settings)
	{
		PanelSettings panelSettings = new PanelSettings();
		List<string> list = new List<string>();
		if (settings.CaptureOffsetX == -440 && settings.CaptureWidth == 435)
		{
			list.Add($"it was the old default {435} px wide at {-440} and is now {panelSettings.CaptureWidth} at {panelSettings.CaptureOffsetX}, reaching 100 px further left to take " + "in the container label");
			settings = settings with
			{
				CaptureOffsetX = panelSettings.CaptureOffsetX,
				CaptureWidth = panelSettings.CaptureWidth
			};
		}
		if (settings.CaptureHeight == 70)
		{
			list.Add($"it was {70} px tall, which is five HUD lines, and is now {panelSettings.CaptureHeight} - six, so the root line is inside the box instead of just off " + "the bottom of it");
			settings = settings with
			{
				CaptureHeight = panelSettings.CaptureHeight
			};
		}
		if (list.Count == 0)
		{
			return settings;
		}
		LastLoadNote = "The capture box moved: " + string.Join("; ", list) + ". Re-grab it if this machine was tuned.";
		return settings;
	}

	public bool TrySave(PanelSettings settings, out string? error)
	{
		error = null;
		try
		{
			string contents = JsonSerializer.Serialize(settings with
			{
				CorePairing = ProtectedSecret.Protect(settings.CorePairing)
			}, PanelSettingsJsonContext.Default.PanelSettings);
			File.WriteAllText(_path, contents);
			LastSaveNote = ProtectedSecret.LastFailure;
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			error = ex.Message;
			return false;
		}
	}

	public static string ResolveBoxesRoot(PanelSettings settings)
	{
		if (!string.IsNullOrWhiteSpace(settings.BoxesRoot))
		{
			return settings.BoxesRoot;
		}
		return BoxCapture.RootFor(ResolveRunsRoot(settings));
	}

	public static string ResolveContainerList(PanelSettings settings)
	{
		return string.Join(Environment.NewLine, new[] { ContainerCatalog.DefaultPath }.Concat(ContainerCatalog.SplitPaths(settings.ObjectContainersCsvPath)));
	}

	public static string ResolveRunsRoot(PanelSettings settings)
	{
		if (!string.IsNullOrWhiteSpace(settings.RunsRoot))
		{
			return settings.RunsRoot;
		}
		return Path.Combine(Uplink.Contracts.UserData.Folder, "runs");
	}
}
