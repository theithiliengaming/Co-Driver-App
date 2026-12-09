using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Uplink.Ocr;

public sealed class LineDecoder
{
	private readonly SlotScorer _scorer;

	private float[] _normalised = Array.Empty<float>();

	private readonly char[] _bankChars;

	private readonly float _freePenalty;

	private readonly bool _withRootAnchor;

	private readonly Dictionary<int, LineGrammar[]> _grammarsBySlots = new Dictionary<int, LineGrammar[]>();

	public HudLine Line { get; }

	public int Baseline { get; }

	public double X0 { get; set; }

	public int LastVariantsTried { get; private set; }

	public double ScoringMs { get; private set; }

	public double ParsingMs { get; private set; }

	private bool LastWasRootAnchored { get; set; }

	public LineDecoder(GlyphAtlas atlas, HudLine line, int baseline, double x0, float shadowAlpha = 0.9f, float freePenalty = 0.07f, bool withRootAnchor = false)
	{
		Line = line;
		Baseline = baseline;
		X0 = x0;
		_withRootAnchor = withRootAnchor;
		char[] charset = HudLineGrammars.CharsetFor(line);
		TemplateBank templateBank = new TemplateBank(atlas, charset, baseline);
		_scorer = new SlotScorer(atlas, templateBank, shadowAlpha);
		_bankChars = templateBank.Chars;
		_freePenalty = freePenalty;
	}

	private LineGrammar[] GrammarsFor(int slots)
	{
		if (_grammarsBySlots.TryGetValue(slots, out LineGrammar[] value))
		{
			return value;
		}
		LineGrammar[] array = (from v in HudLineGrammars.VariantsFor(Line, _freePenalty, slots, _withRootAnchor)
			select new LineGrammar(v.Tokens, _bankChars, v.Tag)).ToArray();
		_grammarsBySlots[slots] = array;
		return array;
	}

	public LineDecode Decode(LineImage image)
	{
		return Decode(image, X0);
	}

	/// <summary>
	/// How many frames a found sub-pixel offset is trusted before the full sweep runs again. The HUD text does not
	/// move on screen, so once the best offset is known one decode per frame is enough; the sweep (several decodes)
	/// comes back every this many frames, whenever the line's score drops, and whenever X0 changes.
	/// </summary>
	public static int SweepEveryFrames { get; set; } = 30;

	private double? _lockedOffset;

	private float _lockedScore;

	private double _lockedX0 = double.NaN;

	private int _sinceSweep;

	/// <summary>Sweeps run since the decoder was made (for the timing report).</summary>
	public long Sweeps { get; private set; }

	public LineDecode DecodeRefined(LineImage image, double halfWidth, double step = 0.125)
	{
		if (halfWidth <= 0.0)
		{
			return Decode(image, X0);
		}
		if (_lockedOffset is double locked && _lockedX0 == X0 && _sinceSweep < SweepEveryFrames)
		{
			LineDecode quick = Decode(image, X0 + locked);
			if (quick.Fields.Count != 0 && quick.Score >= _lockedScore - (Math.Abs(_lockedScore) * 0.15f + 0.5f))
			{
				_lockedScore = quick.Score;
				_sinceSweep++;
				return quick;
			}
		}
		Sweeps++;
		LineDecode lineDecode = null;
		double bestOffset = 0.0;
		for (double num = 0.0 - halfWidth; num <= halfWidth + 1E-09; num += step)
		{
			LineDecode lineDecode2 = Decode(image, X0 + num);
			if (lineDecode2.Fields.Count != 0 && ((object)lineDecode == null || lineDecode2.Score > lineDecode.Score))
			{
				lineDecode = lineDecode2;
				bestOffset = num;
			}
		}
		if ((object)lineDecode != null)
		{
			_lockedOffset = bestOffset;
			_lockedScore = lineDecode.Score;
			_lockedX0 = X0;
		}
		else
		{
			_lockedOffset = null;
		}
		_sinceSweep = 0;
		return lineDecode ?? Decode(image, X0);
	}

	public LineDecode Decode(LineImage image, double x0)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Stopwatch stopwatch2 = Stopwatch.StartNew();
		_scorer.Compute(image, x0);
		ScoringMs += stopwatch2.Elapsed.TotalMilliseconds;
		stopwatch2.Restart();
		int slotCount = _scorer.SlotCount;
		int charCount = _scorer.CharCount;
		if (slotCount == 0)
		{
			return new LineDecode(Line, "", new Dictionary<string, string>(), "", -1f / 0f, 0, x0, Baseline, stopwatch.Elapsed.TotalMilliseconds);
		}
		if (_normalised.Length < slotCount * charCount)
		{
			_normalised = new float[slotCount * charCount];
		}
		Array.Copy(_scorer.Scores, _normalised, slotCount * charCount);
		LineGrammar.Normalise(_normalised, slotCount, charCount);
		LastVariantsTried = 0;
		ParseResult parseResult = BestOf(GrammarsFor(slotCount), slotCount, charCount);
		LastWasRootAnchored = (object)parseResult != null && HudLineGrammars.IsRootAnchored(parseResult.Tag);
		if ((object)parseResult == null)
		{
			return new LineDecode(Line, _scorer.DecodeGreedy(), new Dictionary<string, string>(), "unparsed", -1f / 0f, slotCount, x0, Baseline, stopwatch.Elapsed.TotalMilliseconds);
		}
		ParsingMs += stopwatch2.Elapsed.TotalMilliseconds;
		float score = parseResult.RawScore(_scorer.Scores, charCount);
		return new LineDecode(Line, Render(parseResult.Fields), parseResult.Fields, parseResult.Tag, score, slotCount, x0, Baseline, stopwatch.Elapsed.TotalMilliseconds);
	}

	private ParseResult? BestOf(LineGrammar[] grammars, int slots, int nc)
	{
		ParseResult parseResult = null;
		foreach (LineGrammar obj in grammars)
		{
			LastVariantsTried++;
			if (obj.TryDecode(_normalised, slots, nc, out ParseResult result) && ((object)parseResult == null || result.NormalisedScore > parseResult.NormalisedScore))
			{
				parseResult = result;
			}
		}
		return parseResult;
	}

	public static string Render(Dictionary<string, string> f)
	{
		string[] array = (from k in new string[3] { "f0", "f1", "f2" }.Where(f.ContainsKey)
			select f[k]).ToArray();
		if (array.Length != 0)
		{
			return string.Join(" ", array);
		}
		List<string> list = new List<string>();
		if (f.TryGetValue("camdir", out string value))
		{
			list.Add(value);
		}
		string[] array2 = new string[3] { "pitch", "yaw", "roll" };
		foreach (string key in array2)
		{
			if (f.TryGetValue(key, out string value2))
			{
				list.Add(value2);
			}
		}
		if (f.TryGetValue("fov", out string value3))
		{
			list.Add("FOV: " + value3);
		}
		if (f.TryGetValue("focal", out string value4))
		{
			list.Add("Focal: " + value4);
		}
		if (f.TryGetValue("fstop", out string value5))
		{
			list.Add("FStop: " + value5);
		}
		return string.Join(" ", list);
	}
}
