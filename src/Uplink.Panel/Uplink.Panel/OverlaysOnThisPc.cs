using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Link;
using Uplink.Panel.Views;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>
/// Race Control's "Make Overlays On This PC": one <see cref="OverlayRelay"/> for the whole app, kept on or off in
/// overlays-on-this-pc.json. It follows the event desk, so it always knows the events this person runs and their stream keys.
/// </summary>
public static class OverlaysOnThisPc
{
	private sealed class Saved { public bool On { get; set; } public int Port { get; set; } = OverlayRelay.DefaultPort; }

	private static readonly OverlayRelay Relay = new OverlayRelay();
	private static IEventDeskSource? _desk;
	private static Saved? _saved;

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "overlays-on-this-pc.json");

	public static bool On => Settings.On;
	/// <summary>Why it isn't running although it is on, or null.</summary>
	public static string? Problem { get; private set; }
	/// <summary>The start of this PC's overlay links, while it runs; else null (use the server's).</summary>
	public static string? Address => Relay.Running ? Relay.Address : null;
	public static event Action? Changed;

	private static Saved Settings
	{
		get
		{
			if (_saved != null) return _saved;
			try { _saved = JsonSerializer.Deserialize<Saved>(File.ReadAllText(FilePath)); }
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
			return _saved ??= new Saved();
		}
	}

	/// <summary>Follows this desk, and starts serving if it was left on.</summary>
	public static void Attach(IEventDeskSource desk)
	{
		if (_desk != null) return;
		_desk = desk;
		desk.Changed += Follow;
		Follow();
		if (On) Start();
	}

	public static void Set(bool on)
	{
		Settings.On = on;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Settings)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		if (on) Start();
		else { Relay.Stop(); Problem = null; Changed?.Invoke(); }
	}

	/// <summary>One line about it, e.g. "Running. 4 overlays open, 1 link to the server."</summary>
	public static string Status()
	{
		if (!On) return "Off: OBS gets each overlay from the server.";
		if (Problem != null) return "Not running: " + Problem + ". The links below use the server.";
		(int overlays, int links) = Relay.Counts;
		return overlays == 0 ? "Running. No overlays open yet." : $"Running. {overlays} overlay{(overlays == 1 ? "" : "s")} open, {(links == 0 ? "waiting for the server" : $"{links} link{(links == 1 ? "" : "s")} to the server")}.";
	}

	private static void Start()
	{
		Problem = Relay.Start(Settings.Port, out string? problem) ? null : problem;
		Follow();
		Changed?.Invoke();
	}

	private static void Follow()
	{
		// Offline for a moment (Desk is null): keep the last events, so overlays carry on when the link returns.
		if (_desk?.Desk is not { } me) return;
		var mine = me.Events.Where(e => e.StreamKey != null).ToList();
		DeskEvent? current = mine.FirstOrDefault(e => e.Phase is not (EventPhases.Setup or EventPhases.Finished)) ?? mine.FirstOrDefault(e => e.Phase == EventPhases.Setup) ?? mine.FirstOrDefault();
		Relay.SetEvents(_desk.ServerAddress, mine.Select(e => new RelayEvent(e.Id, e.StreamKey, e.BroadcastDelaySeconds)), current?.Id);
	}
}
