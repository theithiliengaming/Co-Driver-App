using System;

namespace Uplink.Ocr;

public sealed class HudLayout
{
	public static readonly HudLine[] AllLines = new HudLine[3]
	{
		HudLine.Global,
		HudLine.Local,
		HudLine.Orientation
	};

	public int OffsetX { get; set; } = -540;

	public int OffsetY { get; set; }

	public int Width { get; set; } = 535;

	public double Scale { get; set; } = 1.0;

	public double CharPitch { get; set; } = 7.5;

	public int Height { get; set; } = 84;

	public int OrientationY { get; set; } = 4;

	public int LocalY { get; set; } = 31;

	public int GlobalY { get; set; } = 56;

	public int LineHeight { get; set; } = 14;

	public double LinePitch { get; set; } = 13.0;

	public int FirstLineY { get; set; } = 4;

	public int LineCount
	{
		get
		{
			int num = Height - FirstLineY - LineHeight;
			if (LinePitch <= 0.0 || num < 0)
			{
				return 0;
			}
			int i;
			for (i = 1; RowOffset(i) <= num; i++)
			{
			}
			return i;
		}
	}

	public double OrientationX0 { get; set; }

	public double LocalX0 { get; set; }

	public double GlobalX0 { get; set; }

	public int OrientationBaseline { get; set; } = 11;

	public int LocalBaseline { get; set; } = 11;

	public int GlobalBaseline { get; set; } = 11;

	public double GlobalRefine { get; set; } = 1.0;

	public double LocalRefine { get; set; } = 1.0;

	public double OrientationRefine { get; set; } = 1.0;

	public double RefineStep { get; set; } = 0.5;

	public bool IsDefaultBox
	{
		get
		{
			HudLayout hudLayout = new HudLayout();
			if (OffsetX == hudLayout.OffsetX && OffsetY == hudLayout.OffsetY && Width == hudLayout.Width && Height == hudLayout.Height && OrientationY == hudLayout.OrientationY && LocalY == hudLayout.LocalY && GlobalY == hudLayout.GlobalY && LineHeight == hudLayout.LineHeight)
			{
				return HudAtlases.IsReferencePitch(CharPitch);
			}
			return false;
		}
	}

	public int RowY(int index)
	{
		return FirstLineY + RowOffset(index);
	}

	public int RowOffset(int index)
	{
		return (int)Math.Floor((double)index * LinePitch + 0.5);
	}

	public int RowIndexOf(int y)
	{
		if (!(LinePitch <= 0.0))
		{
			return (int)Math.Round((double)(y - FirstLineY) / LinePitch);
		}
		return 0;
	}

	public int BaselineOffsetFrom(HudLine line)
	{
		return YOf(line) + BaselineOf(line) - RowY(RowIndexOf(YOf(line)));
	}

	public int YOf(HudLine line)
	{
		return line switch
		{
			HudLine.Orientation => OrientationY, 
			HudLine.Local => LocalY, 
			_ => GlobalY, 
		};
	}

	public double X0Of(HudLine line)
	{
		return line switch
		{
			HudLine.Orientation => OrientationX0, 
			HudLine.Local => LocalX0, 
			_ => GlobalX0, 
		};
	}

	public int BaselineOf(HudLine line)
	{
		return line switch
		{
			HudLine.Orientation => OrientationBaseline, 
			HudLine.Local => LocalBaseline, 
			_ => GlobalBaseline, 
		};
	}

	public double RefineOf(HudLine line)
	{
		return line switch
		{
			HudLine.Orientation => OrientationRefine, 
			HudLine.Local => LocalRefine, 
			_ => GlobalRefine, 
		};
	}

	public void SetY(HudLine line, int value)
	{
		switch (line)
		{
		case HudLine.Orientation:
			OrientationY = value;
			break;
		case HudLine.Local:
			LocalY = value;
			break;
		default:
			GlobalY = value;
			break;
		}
	}

	public void SetX0(HudLine line, double value)
	{
		switch (line)
		{
		case HudLine.Orientation:
			OrientationX0 = value;
			break;
		case HudLine.Local:
			LocalX0 = value;
			break;
		default:
			GlobalX0 = value;
			break;
		}
	}

	public void SetBaseline(HudLine line, int value)
	{
		switch (line)
		{
		case HudLine.Orientation:
			OrientationBaseline = value;
			break;
		case HudLine.Local:
			LocalBaseline = value;
			break;
		default:
			GlobalBaseline = value;
			break;
		}
	}

	public HudLayout Clone()
	{
		return (HudLayout)MemberwiseClone();
	}

	public static HudLayout FromDetection(HudDetection d, int regionLeft, int regionTop, int clientWidth, int gameHeight = 0)
	{
		double num = SnapScale(d.Scale, gameHeight);
		HudLayout hudLayout = new HudLayout();
		FontGeometry geometry = d.Atlas.Geometry;
		int num2 = regionTop + d.CamDirBandTop;
		int num3 = Math.Max(0, num2 - (int)Math.Round((double)hudLayout.FirstLineY * num, MidpointRounding.AwayFromZero));
		HudLayout hudLayout2 = new HudLayout
		{
			Scale = num,
			CharPitch = d.Pitch,
			OffsetX = regionLeft + d.BoxLeft - clientWidth,
			OffsetY = num3,
			Width = d.BoxRight - d.BoxLeft,
			LinePitch = hudLayout.LinePitch * num,
			FirstLineY = num2 - num3,
			LineHeight = geometry.CellHeight,
			RefineStep = 0.25
		};
		int lineCount = hudLayout.LineCount;
		hudLayout2.Height = hudLayout2.FirstLineY + hudLayout2.RowOffset(lineCount - 1) + hudLayout2.LineHeight + (int)Math.Round(num, MidpointRounding.AwayFromZero);
		hudLayout2.OrientationY = hudLayout2.RowY(0);
		hudLayout2.LocalY = hudLayout2.RowY(2);
		hudLayout2.GlobalY = hudLayout2.RowY(4);
		HudLine[] allLines = AllLines;
		foreach (HudLine line in allLines)
		{
			hudLayout2.SetBaseline(line, d.CamDirBaseline);
			hudLayout2.SetX0(line, d.CamDirX0);
		}
		return hudLayout2;
	}

	public HudLayout WithScale(double scale, double charPitch, int baseline)
	{
		if (HudAtlases.IsReferencePitch(charPitch))
		{
			return this;
		}
		HudLayout hudLayout = new HudLayout();
		Scale = scale;
		CharPitch = charPitch;
		LinePitch = hudLayout.LinePitch * scale;
		FirstLineY = OrientationY;
		RefineStep = 0.25;
		if (baseline > 0)
		{
			HudLine[] allLines = AllLines;
			foreach (HudLine line in allLines)
			{
				SetBaseline(line, baseline);
			}
		}
		return this;
	}

	public static double SnapScale(double measured, int gameHeight)
	{
		if (gameHeight <= 0)
		{
			return measured;
		}
		double num = Math.Max(1.0, (double)gameHeight / 1440.0);
		if (!(Math.Abs(measured - num) <= 0.003))
		{
			return measured;
		}
		return num;
	}
}
