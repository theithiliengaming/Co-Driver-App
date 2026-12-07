using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Uplink.Ocr;

public sealed class HudAtlases(GlyphAtlas reference, GlyphAtlasPack? pack)
{
	public GlyphAtlas Reference { get; } = reference;

	public GlyphAtlasPack? Pack { get; } = pack;

	public static HudAtlases LoadFrom(string assetDirectory)
	{
		GlyphAtlas reference = GlyphAtlas.Load(Path.Combine(assetDirectory, "glyph_atlas.bin"), Path.Combine(assetDirectory, "glyph_atlas.json"));
		string path = Path.Combine(assetDirectory, "glyph_atlas_pack.bin");
		return new HudAtlases(reference, File.Exists(path) ? GlyphAtlasPack.Load(path) : null);
	}

	public static bool IsReferencePitch(double pitch)
	{
		return Math.Abs(pitch - 7.5) <= 0.003;
	}

	public GlyphAtlas? For(double scale, double pitch)
	{
		if (!IsReferencePitch(pitch))
		{
			return Pack?.For(scale, pitch);
		}
		return Reference;
	}

	public GlyphAtlas ForLayout(HudLayout layout)
	{
		return For(layout.Scale, layout.CharPitch) ?? throw new InvalidDataException($"the HUD in this box is at scale {layout.Scale.ToString("0.####", CultureInfo.InvariantCulture)} (pitch {layout.CharPitch.ToString("0.####", CultureInfo.InvariantCulture)} px) and no atlas " + ((Pack == null) ? "for it is available - glyph_atlas_pack.bin is missing beside the reference atlas" : "in the pack is within half a pixel of its font size"));
	}

	public IReadOnlyList<GlyphAtlas> Renderings(double scale)
	{
		if (Math.Abs(11.0 * scale - 11.0) <= 0.25)
		{
			return new _003C_003Ez__ReadOnlySingleElementList<GlyphAtlas>(Reference);
		}
		return Pack?.Around(scale, 7.5 * scale) ?? Array.Empty<GlyphAtlas>();
	}
}
