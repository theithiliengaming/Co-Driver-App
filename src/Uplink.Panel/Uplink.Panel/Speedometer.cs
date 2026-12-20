using System;
using System.IO;
using System.Text.Json;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel;

/// <summary>The speedometer panel (v1.4.2): where it sits, its size, units and dial, kept in speedometer.json.</summary>
public sealed record SpeedometerSettings
{
	public bool Shown { get; init; }
	public int? WindowX { get; init; }
	public int? WindowY { get; init; }
	/// <summary>Size against the base 220 × 220 px.</summary>
	public double Scale { get; init; } = 1.0;
	public double Opacity { get; init; } = 0.95;
	/// <summary>kmh, mph or ms (metres a second).</summary>
	public string Units { get; init; } = "kmh";
	/// <summary>The dial's top speed in km/h; 0 = it grows with your speed.</summary>
	public double TopKmh { get; init; }

	public const double BaseSize = 220.0;

	private static string FilePath => Path.Combine(UserData.Folder, "speedometer.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
	public static SpeedometerSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static SpeedometerSettings Load()
	{
		try { if (File.Exists(FilePath) && JsonSerializer.Deserialize<SpeedometerSettings>(File.ReadAllText(FilePath), Json) is { } s) return Fix(s); }
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new SpeedometerSettings();
	}

	private static SpeedometerSettings Fix(SpeedometerSettings s) => s with
	{
		Scale = double.IsFinite(s.Scale) ? Math.Clamp(s.Scale, 0.5, 3.0) : 1.0,
		Opacity = double.IsFinite(s.Opacity) ? Math.Clamp(s.Opacity, 0.3, 1.0) : 0.95,
		Units = s.Units is "kmh" or "mph" or "ms" ? s.Units : "kmh",
		TopKmh = double.IsFinite(s.TopKmh) ? Math.Max(0, s.TopKmh) : 0
	};

	public static void Set(SpeedometerSettings s)
	{
		Current = Fix(s);
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}

/// <summary>
/// The speed the speedometer shows: the game's own (telemetry, when it sends it), otherwise worked out from your
/// position (r_DisplayInfo) over the last half second or so, smoothed so the needle doesn't jitter.
/// </summary>
public sealed class SpeedReading
{
	private Vec3? _lastAt;
	private DateTime _lastUtc;
	private double _shownMs;
	private double _peakKmh;

	/// <summary>Metres a second, smoothed; null when there's no speed to show yet.</summary>
	public double? SpeedMs { get; private set; }
	/// <summary>Where the speed came from: "game" or "position".</summary>
	public string Source { get; private set; } = "";
	/// <summary>The highest speed seen lately (km/h), for a dial that grows with you.</summary>
	public double PeakKmh => _peakKmh;

	public void Feed(double? gameSpeedMs, Vec3? hereKm, DateTime utc)
	{
		double? raw = null;
		if (gameSpeedMs is double g && double.IsFinite(g)) { raw = Math.Abs(g); Source = "game"; }
		else if (hereKm is Vec3 here)
		{
			if (_lastAt is Vec3 prev)
			{
				double dt = (utc - _lastUtc).TotalSeconds;
				if (dt >= 0.4)
				{
					double d = Vec.Length(Vec.Sub(here, prev)) * 1000.0;
					// A jump of tens of km (quantum, a new zone) isn't speed.
					raw = dt < 5 && d / dt < 3000 ? d / dt : null;
					_lastAt = here;
					_lastUtc = utc;
					Source = "position";
				}
			}
			else { _lastAt = here; _lastUtc = utc; }
		}
		if (raw is double v)
		{
			_shownMs = SpeedMs == null ? v : _shownMs + (v - _shownMs) * 0.35;
			SpeedMs = _shownMs;
			_peakKmh = Math.Max(_peakKmh * 0.9995, _shownMs * 3.6);
		}
		else if (gameSpeedMs == null && hereKm == null) SpeedMs = null;
	}

	/// <summary>The dial's top in km/h: the chosen one, or a round number above the speeds seen lately (100 at least).</summary>
	public static double DialTop(double chosenKmh, double peakKmh)
	{
		if (chosenKmh > 0) return chosenKmh;
		foreach (double top in new[] { 100.0, 150, 200, 300, 500, 800, 1000, 1500, 2000, 3000, 5000, 8000, 10000 })
			if (peakKmh <= top * 0.85) return top;
		return 10000;
	}

	public static (double Value, string Unit) InUnits(double ms, string units) => units switch
	{
		"mph" => (ms * 2.236936, "MPH"),
		"ms" => (ms, "M/S"),
		_ => (ms * 3.6, "KM/H")
	};
}
