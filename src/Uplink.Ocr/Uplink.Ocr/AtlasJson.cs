using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Uplink.Ocr;

internal sealed class AtlasJson
{
	[JsonPropertyName("font_size")]
	public double FontSize { get; set; }

	[JsonPropertyName("letter_spacing")]
	public double LetterSpacing { get; set; }

	[JsonPropertyName("glyphs")]
	public Dictionary<string, GlyphMetrics> Glyphs { get; set; } = new Dictionary<string, GlyphMetrics>();
}
