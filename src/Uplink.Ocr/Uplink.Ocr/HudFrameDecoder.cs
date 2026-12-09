using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Uplink.Contracts;

namespace Uplink.Ocr;

public sealed class HudFrameDecoder : IFrameDecoder
{
	private readonly GlyphAtlas _atlas;

	private readonly Dictionary<HudLine, LineDecoder> _decoders = new Dictionary<HudLine, LineDecoder>();

	private readonly Dictionary<HudLine, float[]> _lumaBuffers = new Dictionary<HudLine, float[]>();

	private readonly SignFlipGuard _signs = new SignFlipGuard();

	private string? _namedForShape;

	private readonly bool _trackContainerStack;

	private readonly float _shadowAlpha;

	private readonly float _freePenalty;

	private int _sinceRootCheck;

	/// <summary>Frames between checks that the root container is still on the global row (each check is a full line decode).</summary>
	public static int RootCheckEveryFrames { get; set; } = 15;

	/// <summary>The orientation line (camera direction, FOV) is decoded on every this-many-th frame and reused between.</summary>
	public static int OrientationEveryFrames { get; set; } = 3;

	private long _frames;

	private LineDecode? _lastOrientation;

	private byte[] _previousFrame = Array.Empty<byte>();

	private int _previousLength = -1;

	private PositionSample? _previousSample;

	/// <summary>Frames that were pixel-for-pixel the same as the one before, so their decode was skipped.</summary>
	public long UnchangedFrames { get; private set; }

	private bool? _rootStillOnGlobalRow;

	private bool _resolvedThisFrame;

	private LineDecoder? _resolver;

	private float[] _resolverLuma = Array.Empty<float>();

	public HudLayout Layout { get; }

	public string? LastZoneLabel { get; private set; }

	public bool LastFrameResearched { get; private set; }

	public LayoutTracker Tracker { get; } = new LayoutTracker();

	public ContainerIndex? Containers { get; set; }

	public ContainerMatch? Container { get; private set; }

	private string? ContainerProblem { get; set; }

	private string? ContainerLabel { get; set; }

	public bool HasLocalRow
	{
		get
		{
			if (_trackContainerStack)
			{
				return Tracker.Assignment.HasLocal;
			}
			return true;
		}
	}

	public HudFrameDecoder(GlyphAtlas atlas, HudLayout layout, float shadowAlpha = 0.9f, float freePenalty = 0.07f, bool trackContainerStack = true)
	{
		_atlas = atlas;
		Layout = layout;
		_trackContainerStack = trackContainerStack;
		_shadowAlpha = shadowAlpha;
		_freePenalty = freePenalty;
		HudLine[] allLines = HudLayout.AllLines;
		foreach (HudLine hudLine in allLines)
		{
			_decoders[hudLine] = new LineDecoder(atlas, hudLine, layout.BaselineOf(hudLine), layout.X0Of(hudLine), shadowAlpha, freePenalty);
			_lumaBuffers[hudLine] = new float[layout.Width * layout.LineHeight];
		}
	}

	public void Reconfigure(float shadowAlpha = 0.9f, float freePenalty = 0.07f)
	{
		HudLine[] allLines = HudLayout.AllLines;
		foreach (HudLine hudLine in allLines)
		{
			_decoders[hudLine] = new LineDecoder(_atlas, hudLine, Layout.BaselineOf(hudLine), Layout.X0Of(hudLine), shadowAlpha, freePenalty);
			int num = Layout.Width * Layout.LineHeight;
			if (_lumaBuffers[hudLine].Length < num)
			{
				_lumaBuffers[hudLine] = new float[num];
			}
		}
	}

	public PositionSample Decode(ReadOnlySpan<byte> bgra, int stride, DateTime timestampUtc, out FrameStageTimings timings)
	{
		FrameStageTimings t = default;
		// The HUD text only changes when something moves: an identical frame decodes to the same sample.
		if (_previousSample != null && bgra.Length == _previousLength && Tracker.State != LayoutState.Resolving
			&& bgra.SequenceEqual(_previousFrame.AsSpan(0, _previousLength)))
		{
			UnchangedFrames++;
			LastFrameResearched = false;
			timings = t;
			return _previousSample with { TimestampUtc = timestampUtc };
		}
		_frames++;
		LastFrameResearched = false;
		_resolvedThisFrame = false;
		if (_trackContainerStack && Tracker.State == LayoutState.Resolving)
		{
			ResolveRows(bgra, stride, ref t);
			_resolvedThisFrame = true;
		}
		LineDecode lineDecode = DecodeLine(bgra, stride, HudLine.Global, ref t);
		LineDecode l = (HasLocalRow ? DecodeLine(bgra, stride, HudLine.Local, ref t) : null);
		LineDecode o = (_lastOrientation != null && !_resolvedThisFrame && _frames % Math.Max(1, OrientationEveryFrames) != 0)
			? _lastOrientation
			: (_lastOrientation = DecodeLine(bgra, stride, HudLine.Orientation, ref t));
		CheckRootPeriodically(lineDecode.X0, ref t);
		timings = t;
		PositionSample sample = Build(timestampUtc, lineDecode, l, o);
		if (_previousFrame.Length < bgra.Length)
		{
			_previousFrame = new byte[bgra.Length];
		}
		bgra.CopyTo(_previousFrame);
		_previousLength = bgra.Length;
		_previousSample = sample;
		return sample;
	}

	private void ResolveRows(ReadOnlySpan<byte> bgra, int stride, ref FrameStageTimings t)
	{
		LineDecoder resolver = Resolver();
		int lineCount = Layout.LineCount;
		int? rootRow = null;
		float[] array = ResolverBuffer();
		for (int num = lineCount - 1; num > 0; num--)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			LineImage.LumaFromBgraInto(bgra, stride, 0, Layout.RowY(num), Layout.Width, Layout.LineHeight, array);
			t.AddExtract(stopwatch.Elapsed.TotalMilliseconds);
			if (RootOnFilledRow(resolver, array, null, ref t))
			{
				rootRow = num;
				break;
			}
		}
		FinishResolve(rootRow, lineCount);
	}

	private void CheckRootPeriodically(double x0, ref FrameStageTimings t)
	{
		_rootStillOnGlobalRow = null;
		if (_trackContainerStack && Tracker.State != LayoutState.Resolving && !_resolvedThisFrame && Tracker.Assignment.GlobalRow == Tracker.Assignment.RootRow && ++_sinceRootCheck >= RootCheckEveryFrames)
		{
			_sinceRootCheck = 0;
			_rootStillOnGlobalRow = RootOnFilledRow(Resolver(), _lumaBuffers[HudLine.Global], x0, ref t);
		}
	}

	private bool RootOnFilledRow(LineDecoder resolver, float[] buffer, double? x0, ref FrameStageTimings t)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		LineImage image = LineImage.FromLuma(buffer, Layout.Width, Layout.LineHeight, Layout.BaselineOffsetFrom(HudLine.Global), _atlas.Geometry);
		t.AddBackground(stopwatch.Elapsed.TotalMilliseconds);
		stopwatch.Restart();
		LineDecode lineDecode;
		if (x0.HasValue)
		{
			double valueOrDefault = x0.GetValueOrDefault();
			lineDecode = resolver.Decode(image, valueOrDefault);
		}
		else
		{
			lineDecode = resolver.DecodeRefined(image, Layout.RefineOf(HudLine.Global), Layout.RefineStep);
		}
		t.AddDecode(stopwatch.Elapsed.TotalMilliseconds);
		return HudLineGrammars.IsRootAnchored(lineDecode.Variant);
	}

	private void FinishResolve(int? rootRow, int lines)
	{
		if (!rootRow.HasValue)
		{
			ContainerStack.Assignment assignment = ContainerStack.Resolve(lines, lines);
			Assign(assignment);
			Tracker.CouldNotResolve(assignment);
		}
		else
		{
			ContainerStack.Assignment assignment2 = ContainerStack.Resolve(rootRow.Value, lines);
			Assign(assignment2);
			Tracker.Resolved(assignment2);
		}
	}

	private LineDecoder Resolver()
	{
		return _resolver ?? (_resolver = new LineDecoder(_atlas, HudLine.Global, Layout.BaselineOffsetFrom(HudLine.Global), Layout.X0Of(HudLine.Global), _shadowAlpha, _freePenalty, withRootAnchor: true));
	}

	private float[] ResolverBuffer()
	{
		if (_resolverLuma.Length < Layout.Width * Layout.LineHeight)
		{
			return _resolverLuma = new float[Layout.Width * Layout.LineHeight];
		}
		return _resolverLuma;
	}

	private void Assign(ContainerStack.Assignment assignment)
	{
		int globalBaseline = Layout.BaselineOffsetFrom(HudLine.Global);
		int localBaseline = Layout.BaselineOffsetFrom(HudLine.Local);
		Layout.GlobalY = Layout.RowY(assignment.GlobalRow);
		Layout.GlobalBaseline = globalBaseline;
		int? localRow = assignment.LocalRow;
		if (localRow.HasValue)
		{
			int valueOrDefault = localRow.GetValueOrDefault();
			Layout.LocalY = Layout.RowY(valueOrDefault);
			Layout.LocalBaseline = localBaseline;
		}
		Reconfigure(_shadowAlpha, _freePenalty);
	}

	private LineDecode DecodeLine(ReadOnlySpan<byte> bgra, int stride, HudLine line, ref FrameStageTimings t)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		float[] array = _lumaBuffers[line];
		LineImage.LumaFromBgraInto(bgra, stride, 0, Layout.YOf(line), Layout.Width, Layout.LineHeight, array);
		t.AddExtract(stopwatch.Elapsed.TotalMilliseconds);
		return RunDecoder(array, Layout.Width, line, ref t);
	}

	private LineDecode RunDecoder(float[] luma, int width, HudLine line, ref FrameStageTimings t)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		LineImage image = LineImage.FromLuma(luma, width, Layout.LineHeight, Layout.BaselineOf(line), _atlas.Geometry);
		t.AddBackground(stopwatch.Elapsed.TotalMilliseconds);
		stopwatch.Restart();
		LineDecoder lineDecoder = _decoders[line];
		double num = Layout.RefineOf(line);
		LineDecode lineDecode = ((num > 0.0) ? lineDecoder.DecodeRefined(image, num, Layout.RefineStep) : lineDecoder.Decode(image));
		t.AddDecode(stopwatch.Elapsed.TotalMilliseconds);
		if (Math.Abs(lineDecode.X0 - Layout.X0Of(line)) > 1E-09)
		{
			LastFrameResearched = true;
		}
		return lineDecode;
	}

	private PositionSample Build(DateTime utc, LineDecode g, LineDecode? l, LineDecode o)
	{
		SampleFlags sampleFlags = SampleFlags.None;
		bool sawMetres = false;
		Vec3? global = TripleKm(g, ref sawMetres);
		Vec3? local = (((object)l == null) ? ((Vec3?)null) : TripleKm(l, ref sawMetres));
		double? pitch = Num(o, "pitch", -180.0, 180.0);
		double? yaw = Num(o, "yaw", -180.0, 180.0);
		double? roll = Num(o, "roll", -180.0, 180.0);
		double? fov = Num(o, "fov", 1.0, 180.0);
		double? focal = Num(o, "focal", 0.0, 999.0);
		double? fStop = Num(o, "fstop", 0.0, 999.0);
		if (sawMetres)
		{
			sampleFlags |= SampleFlags.SourceInMetres;
		}
		int? containerDepth = null;
		if (_trackContainerStack)
		{
			double? num;
			if (global.HasValue)
			{
				Vec3 valueOrDefault = global.GetValueOrDefault();
				num = Math.Abs(valueOrDefault.X) + Math.Abs(valueOrDefault.Y) + Math.Abs(valueOrDefault.Z);
			}
			else
			{
				num = null;
			}
			double? globalKm = num;
			Tracker.ShouldResolve(globalKm, (object)l == null || local.HasValue, _rootStillOnGlobalRow);
			NameContainer(l, Tracker.Assignment);
			if (!Tracker.Assignment.HasLocal)
			{
				sampleFlags |= SampleFlags.NoContainer;
			}
			if (!Tracker.Trustworthy)
			{
				sampleFlags |= SampleFlags.LayoutUnresolved;
			}
			containerDepth = (Tracker.Trustworthy ? new int?(Tracker.Assignment.Depth) : ((int?)null));
		}
		bool flag = (object)l != null && !local.HasValue;
		if ((!global.HasValue | flag) || !pitch.HasValue || !yaw.HasValue || !roll.HasValue)
		{
			sampleFlags |= SampleFlags.ParseIncomplete;
		}
		if (LastFrameResearched)
		{
			sampleFlags |= SampleFlags.GridResearched;
		}
		if (_signs.Correct(utc, ref pitch, ref yaw, ref roll))
		{
			sampleFlags |= SampleFlags.OrientationSignCorrected;
		}
		string text = (Tracker.Assignment.HasLocal ? $"{Tracker.Assignment.Depth}:{Tracker.Assignment.LocalRow}" : $"{Tracker.Assignment.Depth}:none");
		if (LastZoneLabel != null && text != LastZoneLabel)
		{
			sampleFlags |= SampleFlags.ZoneChanged;
		}
		LastZoneLabel = text;
		return new PositionSample
		{
			TimestampUtc = utc,
			Global = global,
			Local = local,
			ContainerDepth = containerDepth,
			ContainerClassification = Container?.Classification,
			ContainerId = Container?.Id,
			ContainerName = Container?.Name,
			Pitch = pitch,
			Yaw = yaw,
			Roll = roll,
			Fov = fov,
			Focal = focal,
			FStop = fStop,
			Flags = sampleFlags
		};
	}

	private void NameContainer(LineDecode? local, ContainerStack.Assignment assignment)
	{
		if (Containers == null || (object)local == null || !assignment.HasLocal)
		{
			if (!assignment.HasLocal)
			{
				Container = null;
				ContainerProblem = null;
				ContainerLabel = null;
			}
			_namedForShape = null;
			return;
		}
		string text = $"{assignment.Depth}:{assignment.LocalRow}";
		if (!(text == _namedForShape) || !Container.HasValue)
		{
			string label = (ContainerLabel = (local.Fields.TryGetValue("label", out string value) ? value.Trim() : ""));
			if (Containers.TryFind(label, out ContainerMatch match, out string why))
			{
				Container = match;
				ContainerProblem = null;
				_namedForShape = text;
			}
			else
			{
				Container = null;
				ContainerProblem = why;
				_namedForShape = null;
			}
		}
	}

	private static double? Num(LineDecode d, string field, double min, double max)
	{
		if (!d.Fields.TryGetValue(field, out string value))
		{
			return null;
		}
		if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		if (!(result >= min) || !(result <= max))
		{
			return null;
		}
		return result;
	}

	private static Vec3? TripleKm(LineDecode d, ref bool sawMetres)
	{
		double[] array = new double[3];
		for (int i = 0; i < 3; i++)
		{
			if (!d.Fields.TryGetValue($"f{i}", out string value))
			{
				return null;
			}
			if (!TryParseWithUnit(value, out array[i], out var metres))
			{
				return null;
			}
			if (metres)
			{
				sawMetres = true;
			}
		}
		return new Vec3(array[0], array[1], array[2]);
	}

	private static bool TryParseWithUnit(string s, out double km, out bool metres)
	{
		km = 0.0;
		metres = false;
		if (s.EndsWith("km", StringComparison.Ordinal))
		{
			string text = s;
			s = text.Substring(0, text.Length - 2);
		}
		else
		{
			if (!s.EndsWith("m", StringComparison.Ordinal))
			{
				return false;
			}
			metres = true;
			string text = s;
			s = text.Substring(0, text.Length - 1);
		}
		if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		km = (metres ? (result / 1000.0) : result);
		return true;
	}
}
