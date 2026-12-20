using System;
using System.IO;
using System.Text.Json;
using Uplink.Contracts;

namespace Uplink.Panel;

/// <summary>The trip meter's two counters and its window, kept in trip-meter.json beside the app.</summary>
public sealed record TripMeterSettings
{
	public bool Shown { get; init; }
	public int? WindowX { get; init; }
	public int? WindowY { get; init; }
	/// <summary>Size against the base 230 × 104 px.</summary>
	public double Scale { get; init; } = 1.0;
	public double Opacity { get; init; } = 0.95;
	public double TripAKm { get; init; }
	public double TripBKm { get; init; }
	public string ResetAKey { get; init; } = "";
	public string ResetBKey { get; init; } = "";
	/// <summary>Key that resets Trip A and Trip B together.</summary>
	public string ResetBothKey { get; init; } = "";

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "trip-meter.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static TripMeterSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static TripMeterSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<TripMeterSettings>(File.ReadAllText(FilePath), Json) is { } s) return Fix(s);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new TripMeterSettings();
	}

	private static TripMeterSettings Fix(TripMeterSettings s) => s with
	{
		Scale = double.IsFinite(s.Scale) ? Math.Clamp(s.Scale, 0.6, 3.0) : 1.0,
		Opacity = double.IsFinite(s.Opacity) ? Math.Clamp(s.Opacity, 0.3, 1.0) : 0.95,
		TripAKm = double.IsFinite(s.TripAKm) ? Math.Max(0, s.TripAKm) : 0,
		TripBKm = double.IsFinite(s.TripBKm) ? Math.Max(0, s.TripBKm) : 0
	};

	/// <summary>Saves and tells the windows. <paramref name="write"/> false: only in memory (the counters while driving).</summary>
	public static void Set(TripMeterSettings settings, bool write = true)
	{
		Current = Fix(settings);
		if (write)
		{
			try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		}
		Changed?.Invoke();
	}
}

/// <summary>
/// Trip A and Trip B, like a rally car's trip meter: distance driven, worked out from the position Co-Driver reads
/// (r_DisplayInfo has no speed, so it's the sum of the moves between readings). Only counts on the same moon or planet,
/// and ignores jumps no vehicle could make (a misread, quantum travel, a respawn). Reset each to 0 when you like.
/// Shows no route or race data, which is why it may be allowed in blind and transponder events.
/// </summary>
public static class TripMeter
{
	/// <summary>Faster than this between two readings is a misread or a jump, not driving (km/s).</summary>
	private const double MaxKmPerSecond = 1.5;
	/// <summary>Smaller moves are reading noise while standing still (km).</summary>
	private const double NoiseKm = 0.002;

	private static string? _container;
	private static (double X, double Y, double Z)? _last;
	private static DateTime _lastUtc;
	private static DateTime _savedUtc;
	private static readonly object Gate = new();

	private static bool _lastInferred;

	/// <summary>Slower than this (m/s) on a worked-out position counts as standing still (it drifts a little as the body turns).</summary>
	private const double InferredMinMps = 1.0;

	/// <param name="inferred">
	/// The local position was worked out from the global one (the debug text's local line wasn't read). Those can sit
	/// tens of metres from the read ones and drift slowly as the moon turns, so switching between the two never counts,
	/// and slow drift on worked-out positions doesn't add up.
	/// </param>
	public static void Tick(PositionSample? sample, bool inferred = false)
	{
		if (sample?.Local is not { } local || string.IsNullOrEmpty(sample.ContainerClassification)) return;
		double add = 0;
		lock (Gate)
		{
			if (_container != sample.ContainerClassification || _last is not { } last || inferred != _lastInferred)
			{
				_container = sample.ContainerClassification;
				_last = (local.X, local.Y, local.Z);
				_lastUtc = sample.TimestampUtc;
				_lastInferred = inferred;
				return;
			}
			if (sample.TimestampUtc <= _lastUtc) return;
			double dx = local.X - last.X, dy = local.Y - last.Y, dz = local.Z - last.Z;
			double d = Math.Sqrt(dx * dx + dy * dy + dz * dz);
			double seconds = (sample.TimestampUtc - _lastUtc).TotalSeconds;
			if (inferred && d * 1000.0 / Math.Max(seconds, 0.05) < InferredMinMps)
			{
				// Drift, not driving: move the reference along without counting it.
				_last = (local.X, local.Y, local.Z);
				_lastUtc = sample.TimestampUtc;
				return;
			}
			if (d < NoiseKm) return; // keep the old point so slow creeping still adds up
			_last = (local.X, local.Y, local.Z);
			_lastUtc = sample.TimestampUtc;
			if (!double.IsFinite(d) || d / Math.Max(seconds, 0.05) > MaxKmPerSecond) return;
			add = d;
		}
		var s = TripMeterSettings.Current;
		DateTime now = DateTime.UtcNow;
		bool write = (now - _savedUtc).TotalSeconds >= 15;
		if (write) _savedUtc = now;
		TripMeterSettings.Set(s with { TripAKm = s.TripAKm + add, TripBKm = s.TripBKm + add }, write);
	}

	public static void ResetA() => TripMeterSettings.Set(TripMeterSettings.Current with { TripAKm = 0 });

	public static void ResetB() => TripMeterSettings.Set(TripMeterSettings.Current with { TripBKm = 0 });

	public static string Format(double km) => km < 10 ? km.ToString("0.00") + " km" : km < 1000 ? km.ToString("0.0") + " km" : km.ToString("0") + " km";
}
