using System;
using System.IO;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>The heading tape on the game, kept in heading-tape.json beside the app.</summary>
public sealed record HeadingTapeSettings
{
	public bool Shown { get; init; }
	public int? WindowX { get; init; }
	public int? WindowY { get; init; }
	/// <summary>Width of the tape, pixels.</summary>
	public double Width { get; init; } = 640.0;
	/// <summary>Height and type size against the base 64 px.</summary>
	public double Scale { get; init; } = 1.0;
	public double Opacity { get; init; } = 0.9;
	/// <summary>Degrees shown from edge to edge.</summary>
	public double SpanDeg { get; init; } = 120.0;
	/// <summary>Follow the camera (turns the moment you do, like the overlay markers) rather than the direction of travel.</summary>
	public bool FollowCamera { get; init; } = true;

	public const double BaseHeight = 84.0;
	public static readonly double[] Spans = { 60, 90, 120, 180, 240 };

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "heading-tape.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static HeadingTapeSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static HeadingTapeSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<HeadingTapeSettings>(File.ReadAllText(FilePath), Json) is { } s) return Fix(s);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new HeadingTapeSettings();
	}

	private static HeadingTapeSettings Fix(HeadingTapeSettings s) => s with
	{
		Width = double.IsFinite(s.Width) ? Math.Clamp(Math.Round(s.Width), 240, 2400) : 640,
		Scale = double.IsFinite(s.Scale) ? Math.Clamp(s.Scale, 0.6, 3.0) : 1.0,
		Opacity = double.IsFinite(s.Opacity) ? Math.Clamp(s.Opacity, 0.3, 1.0) : 0.9,
		SpanDeg = double.IsFinite(s.SpanDeg) ? Math.Clamp(s.SpanDeg, 30, 360) : 120
	};

	public static void Set(HeadingTapeSettings settings)
	{
		Current = Fix(settings);
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	/// <summary>N, NE, E… for a heading, or null between them.</summary>
	public static string? Cardinal(int deg) => (deg % 360) switch
	{
		0 => "N", 45 => "NE", 90 => "E", 135 => "SE", 180 => "S", 225 => "SW", 270 => "W", 315 => "NW", _ => null
	};
}
