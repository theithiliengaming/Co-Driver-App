using System;

namespace Uplink.Panel.FeedCheck;

/// <summary>
/// Is r_DisplayInfo on screen in a driver's VDO.Ninja feed? It looks for the text block's sharp light-on-dark edges in the
/// corner where it draws, without reading it. Calibrated per driver at the ready check: a sample with r_DisplayInfo off,
/// one with it on; the line sits between them. A feed where "on" isn't clearly sharper than "off" is too poor to check (grey).
/// </summary>
public static class FeedDetector
{
	/// <summary>How "texty" a BGRA picture is: the share of side-by-side pixel pairs with a sharp brightness step next to a bright pixel.</summary>
	public static double EdgeScore(ReadOnlySpan<byte> bgra, int width, int height)
	{
		if (width < 2 || height < 1 || bgra.Length < width * height * 4) return 0;
		long edges = 0, pairs = 0;
		for (int y = 0; y < height; y++)
		{
			int row = y * width * 4;
			int previous = Luma(bgra, row);
			for (int x = 1; x < width; x++)
			{
				int luma = Luma(bgra, row + x * 4);
				int step = Math.Abs(luma - previous);
				if (step >= 70 && Math.Max(luma, previous) >= 170) edges++;
				previous = luma;
				pairs++;
			}
		}
		return pairs == 0 ? 0 : (double)edges / pairs;
	}

	private static int Luma(ReadOnlySpan<byte> p, int i) => (p[i + 2] * 299 + p[i + 1] * 587 + p[i] * 114) / 1000;

	/// <summary>The line between off and on, or null when the feed can't tell them apart (too blurry, cropped or wrong corner).</summary>
	public static double? Threshold(double off, double on)
	{
		if (!double.IsFinite(off) || !double.IsFinite(on)) return null;
		if (on < 0.01 || on < off * 1.6 + 0.004) return null;
		return off + (on - off) * 0.45;
	}

	/// <summary>
	/// Folds one sample into the running verdict: it takes <paramref name="needed"/> samples in a row to change it, so one blurry
	/// or bright frame doesn't flag anyone.
	/// </summary>
	public static (bool Showing, int Streak) Step(bool showing, int streak, bool sampleShows, int needed = 2)
	{
		if (sampleShows == showing) return (showing, 0);
		streak++;
		return streak >= needed ? (sampleShows, 0) : (showing, streak);
	}
}
