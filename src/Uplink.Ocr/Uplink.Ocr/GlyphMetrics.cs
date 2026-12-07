using System.Text.Json.Serialization;

namespace Uplink.Ocr;

public sealed class GlyphMetrics
{
	[JsonPropertyName("x")]
	public int X { get; set; }

	[JsonPropertyName("y")]
	public int Y { get; set; }

	[JsonPropertyName("width")]
	public int Width { get; set; }

	[JsonPropertyName("height")]
	public int Height { get; set; }

	[JsonPropertyName("bearing_x")]
	public int BearingX { get; set; }

	[JsonPropertyName("bearing_y")]
	public int BearingY { get; set; }

	[JsonPropertyName("advance")]
	public int Advance { get; set; }
}
