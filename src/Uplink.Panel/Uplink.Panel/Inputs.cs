using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Avalonia.Threading;
using Uplink.Navigation.Inputs;
using Uplink.Panel.Interop;

namespace Uplink.Panel;

/// <summary>v2.0.6: Telemetry ▸ Inputs settings (inputs.json).</summary>
public sealed record InputSettings
{
	/// <summary>Read the sticks and bound keys at all (off until the player turns it on).</summary>
	public bool On { get; init; }
	/// <summary>Keep the inputs with each recorded run, for Replay.</summary>
	public bool RecordWithRuns { get; init; } = true;
	/// <summary>The input overlay over the game (OBS can capture it).</summary>
	public bool Overlay { get; init; }
	/// <summary>small, medium or large.</summary>
	public string OverlaySize { get; init; } = "medium";
	/// <summary>The overlay's background, 0 (none) to 1.</summary>
	public double OverlayBack { get; init; } = 0.35;
	public int OverlayX { get; init; } = -1;
	public int OverlayY { get; init; } = -1;
	/// <summary>The player's own actionmaps.xml, when it isn't in the usual place.</summary>
	public string ActionmapsPath { get; init; } = "";
	/// <summary>Each axis's resting point, by "vendor:product:axis" (from Calibrate).</summary>
	public Dictionary<string, double> Centres { get; init; } = new();

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "inputs.json");
	private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
	public static InputSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static InputSettings Load()
	{
		try { if (File.Exists(FilePath) && JsonSerializer.Deserialize<InputSettings>(File.ReadAllText(FilePath), Json) is { } s) return s; }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
		return new InputSettings();
	}

	public static void Set(InputSettings s)
	{
		Current = s;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(s, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}

/// <summary>
/// v2.0.6: the ship controls now, from the player's sticks, throttles, pedals and bound keys (Telemetry ▸ Inputs).
/// Keys are only checked as held or not, only those bound to the shown controls, and only while Star Citizen is in
/// front. Nothing goes anywhere: inputs are shown, and kept with a run on this PC if the player wants.
/// </summary>
public sealed class InputHub
{
	private readonly StickReader _sticks = new();
	private readonly DispatcherTimer _tick;
	private FlightBinds _binds = FlightBinds.Read(null);
	private DateTime _bindsChecked;
	private DateTime _bindsStamp;

	public InputState Now { get; private set; } = InputState.None;
	public IReadOnlyList<StickReader.Device> Devices { get; private set; } = Array.Empty<StickReader.Device>();
	public FlightBinds Binds => _binds;
	/// <summary>The actionmaps.xml in use, or null (the game's usual keys only).</summary>
	public string? BindsFile { get; private set; }
	public bool GameInFront { get; private set; }
	public string? Problem => !OperatingSystem.IsWindows() ? "Inputs need Windows for now." : _sticks.Problem;
	/// <summary>About 30 times a second while on.</summary>
	public event Action? Changed;

	public InputHub()
	{
		_tick = new DispatcherTimer(TimeSpan.FromMilliseconds(33), DispatcherPriority.Background, (_, _) => Step());
		InputSettings.Changed += Apply;
		Apply();
	}

	private void Apply()
	{
		if (InputSettings.Current.On && OperatingSystem.IsWindows())
		{
			_sticks.Start();
			_bindsChecked = default;
			_tick.Start();
		}
		else
		{
			_tick.Stop();
			_sticks.Stop();
			Now = InputState.None;
			Devices = Array.Empty<StickReader.Device>();
			Changed?.Invoke();
		}
	}

	private void Step()
	{
		var s = InputSettings.Current;
		if ((DateTime.UtcNow - _bindsChecked).TotalSeconds > 5) ReloadBinds();
		Devices = _sticks.Read();
		GameInFront = StickReader.GameInFront();
		// Joystick instances as the game numbers them, matched to devices by their USB ids (the same ids in order).
		var byInstance = new Dictionary<int, StickReader.Device>();
		var used = new HashSet<StickReader.Device>();
		foreach (var (inst, product) in _binds.Sticks.OrderBy(k => k.Key))
			if (FlightBinds.UsbIds(product) is { } ids && Devices.FirstOrDefault(d => d.Vendor == ids.Vendor && d.Product == ids.Product && !used.Contains(d)) is { } dev)
			{
				byInstance[inst] = dev;
				used.Add(dev);
			}
		// Sticks the file doesn't name take the numbers left, in order.
		int next = 1;
		foreach (var dev in Devices.Where(d => !used.Contains(d)))
		{
			while (byInstance.ContainsKey(next)) next++;
			byInstance[next++] = dev;
		}
		double? Axis(InputBind b)
		{
			if (b.Device is not ("js" or "gp") || !byInstance.TryGetValue(b.Instance, out var d) || !d.Axes.TryGetValue(b.Input, out double v)) return null;
			return Centred(v, s.Centres.TryGetValue(Key(d, b.Input), out double c) ? c : 0);
		}
		bool Held(InputBind b)
		{
			if (b.Device is "js" or "gp") return byInstance.TryGetValue(b.Instance, out var d) && d.Buttons.Contains(b.Input);
			// Keys and mouse buttons: only the bound ones, only with the game in front.
			return GameInFront && GameKeys.Vk(b) is int vk && StickReader.Held(vk);
		}
		Now = _binds.Mix(Axis, Held);
		Changed?.Invoke();
	}

	private static double Centred(double v, double c)
	{
		if (Math.Abs(c) >= 0.9) return v;
		return v >= c ? (v - c) / (1 - c) : (v - c) / (1 + c);
	}

	private static string Key(StickReader.Device d, string axis) => $"{d.Vendor:X4}:{d.Product:X4}:{axis}";

	/// <summary>Takes every axis resting near its middle now as its middle (let go of the sticks first).</summary>
	public int Calibrate()
	{
		var centres = new Dictionary<string, double>(InputSettings.Current.Centres);
		int n = 0;
		foreach (var d in _sticks.Read())
			foreach (var (axis, v) in d.Axes)
				if (Math.Abs(v) < 0.3) { centres[Key(d, axis)] = v; n++; }
		InputSettings.Set(InputSettings.Current with { Centres = centres });
		return n;
	}

	public void ReloadBinds()
	{
		_bindsChecked = DateTime.UtcNow;
		string? file = FindActionmaps();
		DateTime stamp = default;
		try { if (file != null) stamp = File.GetLastWriteTimeUtc(file); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		if (file == BindsFile && stamp == _bindsStamp) return;
		string? xml = null;
		try { if (file != null) xml = File.ReadAllText(file); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { file = null; }
		_binds = FlightBinds.Read(xml);
		BindsFile = file;
		_bindsStamp = stamp;
	}

	/// <summary>The player's actionmaps.xml: the one picked, else the usual install places (LIVE, then PTU and the others).</summary>
	public static string? FindActionmaps()
	{
		string picked = InputSettings.Current.ActionmapsPath;
		if (picked.Length > 0 && File.Exists(picked)) return picked;
		if (!OperatingSystem.IsWindows()) return null;
		var roots = new List<string>();
		string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		if (pf.Length > 0) roots.Add(Path.Combine(pf, "Roberts Space Industries", "StarCitizen"));
		foreach (char d in "CDEFGH") { roots.Add($"{d}:\\Roberts Space Industries\\StarCitizen"); roots.Add($"{d}:\\StarCitizen"); roots.Add($"{d}:\\Games\\Roberts Space Industries\\StarCitizen"); }
		foreach (string root in roots)
			foreach (string channel in new[] { "LIVE", "PTU", "EPTU", "HOTFIX", "TECH-PREVIEW" })
			{
				string p = Path.Combine(root, channel, "user", "client", "0", "Profiles", "default", "actionmaps.xml");
				try { if (File.Exists(p)) return p; }
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
			}
		return null;
	}
}
