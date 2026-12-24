using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Uplink.Telemetry;

namespace Uplink.Panel;

/// <summary>
/// Settings ▸ Telemetry, kept in game-telemetry.json beside the app. The passphrase is stored encrypted for this Windows
/// user (DPAPI), never in plain text.
/// </summary>
public sealed record GameTelemetrySettings
{
	public bool On { get; init; }
	public string Address { get; init; } = TelemetryText.DefaultAddress;
	/// <summary>Encrypted ("dpapi:…"); use <see cref="ProtectedSecret.Reveal"/>.</summary>
	public string Passphrase { get; init; } = "";
	/// <summary>Heading tape and Flight HUD use the vehicle's compass heading from the game when you're at the controls.</summary>
	public bool HeadingFromGame { get; init; } = true;
	/// <summary>Flight HUD altitude and speed from the game's instruments when it sends them.</summary>
	public bool InstrumentsFromGame { get; init; } = true;
	/// <summary>Dying, being downed or leaving the seat during a practice run marks the run as not counting.</summary>
	public bool BreakRuns { get; init; } = true;

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "game-telemetry.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static GameTelemetrySettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static GameTelemetrySettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<GameTelemetrySettings>(File.ReadAllText(FilePath), Json) is { } s) return s;
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new GameTelemetrySettings();
	}

	/// <summary>Saves (the passphrase encrypted) and tells the app.</summary>
	public static void Set(GameTelemetrySettings settings)
	{
		Current = settings with { Passphrase = ProtectedSecret.Protect(settings.Passphrase), Address = TelemetryText.Address(settings.Address, out _) ?? TelemetryText.DefaultAddress };
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	public bool HasPassphrase => ProtectedSecret.Reveal(Passphrase).Length > 0;
}

/// <summary>
/// The game's telemetry inside Co-Driver: one connection, started and stopped by <see cref="GameTelemetrySettings"/>.
/// Read only, and local only - nothing from here is ever sent to the server (CIG Developer Terms, section 5).
/// </summary>
public sealed class GameTelemetryHub : IDisposable
{
	public const int EventLogSize = 50;

	private readonly GameTelemetryClient _client = new();
	private readonly object _gate = new();
	private readonly LinkedList<TelemetryEvent> _log = new();

	/// <summary>The app's one hub, for panels that read it themselves (the Dash).</summary>
	public static GameTelemetryHub? Current { get; private set; }

	public GameTelemetryHub()
	{
		Current = this;
		_client.StatusChanged += () => StatusChanged?.Invoke();
		_client.GameEvent += e =>
		{
			lock (_gate)
			{
				_log.AddFirst(e);
				while (_log.Count > EventLogSize) _log.RemoveLast();
			}
			GameEvent?.Invoke(e);
		};
		GameTelemetrySettings.Changed += Apply;
		Apply();
	}

	public TelemetryStatus Status => _client.Status;
	public string StatusText => TelemetryText.Status(_client.Status, _client.Detail);
	public string? Detail => _client.Detail;
	public long Frames => _client.Frames;
	public TelemetrySnapshot? Latest => _client.Latest;
	public IReadOnlyList<TelemetryField> Fields() => _client.LatestFields();

	/// <summary>Background thread.</summary>
	public event Action? StatusChanged;
	/// <summary>Background thread.</summary>
	public event Action<TelemetryEvent>? GameEvent;

	/// <summary>Newest first.</summary>
	public IReadOnlyList<TelemetryEvent> Events() { lock (_gate) return new List<TelemetryEvent>(_log); }

	/// <summary>A fresh frame (half a second old at most), or null.</summary>
	public TelemetrySnapshot? Fresh(DateTime utc) => _client.Latest is { } s && s.Fresh(utc) ? s : null;

	/// <summary>The vehicle's compass heading for the heading tape, when chosen and fresh.</summary>
	public double? Heading(DateTime utc) => GameTelemetrySettings.Current.HeadingFromGame ? Fresh(utc)?.DrivingHeading(utc) : null;

	private (bool, string, string)? _applied;

	private void Apply()
	{
		GameTelemetrySettings s = GameTelemetrySettings.Current;
		var now = (s.On, s.Address, s.Passphrase);
		if (_applied == now) return;
		Reconnect();
	}

	/// <summary>Connects again (after a new passphrase, or to retry after a refusal).</summary>
	public void Reconnect()
	{
		GameTelemetrySettings s = GameTelemetrySettings.Current;
		_applied = (s.On, s.Address, s.Passphrase);
		if (!s.On) { _client.Stop(); return; }
		string? pass = TelemetryText.Passphrase(ProtectedSecret.Reveal(s.Passphrase), out _);
		if (pass == null) { _client.Stop(TelemetryStatus.NoPassphrase); return; }
		_client.Start(TelemetryText.Address(s.Address, out _) ?? TelemetryText.DefaultAddress, pass);
	}

	/// <summary>Shows a made-up frame so you can see the panels without the game. Reconnect goes back to the game.</summary>
	public void ShowSample() => _client.ShowSample();

	public void Dispose()
	{
		GameTelemetrySettings.Changed -= Apply;
		_client.Dispose();
	}
}
