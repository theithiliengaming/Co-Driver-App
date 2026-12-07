using Uplink.Ocr;

namespace Uplink.Capture;

public sealed record BoxLayout
{
	public int OffsetX { get; init; } = -540;

	public int OffsetY { get; init; }

	public int Width { get; init; } = 535;

	public int Height { get; init; } = 84;

	public double Scale { get; init; } = 1.0;

	public double CharPitch { get; init; } = 7.5;

	public int OrientationY { get; init; } = 4;

	public int LocalY { get; init; } = 31;

	public int GlobalY { get; init; } = 56;

	public int LineHeight { get; init; } = 14;

	public double LinePitch { get; init; } = 13.0;

	public int FirstLineY { get; init; } = 4;

	public double OrientationX0 { get; init; }

	public double LocalX0 { get; init; }

	public double GlobalX0 { get; init; }

	public int OrientationBaseline { get; init; } = 11;

	public int LocalBaseline { get; init; } = 11;

	public int GlobalBaseline { get; init; } = 11;

	public double GlobalRefine { get; init; } = 1.0;

	public double LocalRefine { get; init; } = 1.0;

	public double OrientationRefine { get; init; } = 1.0;

	public double RefineStep { get; init; } = 0.5;

	public static BoxLayout From(HudLayout layout)
	{
		return new BoxLayout
		{
			OffsetX = layout.OffsetX,
			OffsetY = layout.OffsetY,
			Width = layout.Width,
			Height = layout.Height,
			Scale = layout.Scale,
			CharPitch = layout.CharPitch,
			OrientationY = layout.OrientationY,
			LocalY = layout.LocalY,
			GlobalY = layout.GlobalY,
			LineHeight = layout.LineHeight,
			LinePitch = layout.LinePitch,
			FirstLineY = layout.FirstLineY,
			OrientationX0 = layout.OrientationX0,
			LocalX0 = layout.LocalX0,
			GlobalX0 = layout.GlobalX0,
			OrientationBaseline = layout.OrientationBaseline,
			LocalBaseline = layout.LocalBaseline,
			GlobalBaseline = layout.GlobalBaseline,
			GlobalRefine = layout.GlobalRefine,
			LocalRefine = layout.LocalRefine,
			OrientationRefine = layout.OrientationRefine,
			RefineStep = layout.RefineStep
		};
	}

	public HudLayout ToLayout()
	{
		return new HudLayout
		{
			OffsetX = OffsetX,
			OffsetY = OffsetY,
			Width = Width,
			Height = Height,
			Scale = Scale,
			CharPitch = CharPitch,
			OrientationY = OrientationY,
			LocalY = LocalY,
			GlobalY = GlobalY,
			LineHeight = LineHeight,
			LinePitch = LinePitch,
			FirstLineY = FirstLineY,
			OrientationX0 = OrientationX0,
			LocalX0 = LocalX0,
			GlobalX0 = GlobalX0,
			OrientationBaseline = OrientationBaseline,
			LocalBaseline = LocalBaseline,
			GlobalBaseline = GlobalBaseline,
			GlobalRefine = GlobalRefine,
			LocalRefine = LocalRefine,
			OrientationRefine = OrientationRefine,
			RefineStep = RefineStep
		};
	}
}
