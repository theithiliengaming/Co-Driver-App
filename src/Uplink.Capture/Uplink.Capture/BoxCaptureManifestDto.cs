using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Capture;

public sealed class BoxCaptureManifestDto : IEquatable<BoxCaptureManifestDto>
{
	[CompilerGenerated]
	private readonly int? Version__BackingField;

	[CompilerGenerated]
	private readonly string? CaptureId__BackingField;

	[CompilerGenerated]
	private readonly DateTime? StartedAtUtc__BackingField;

	[CompilerGenerated]
	private readonly DateTime? EndedAtUtc__BackingField;

	[CompilerGenerated]
	private readonly int? FrameCount__BackingField;

	[CompilerGenerated]
	private readonly int? DroppedFrames__BackingField;

	[CompilerGenerated]
	private readonly int? SessionRateHz__BackingField;

	[CompilerGenerated]
	private readonly double? BoxRateHz__BackingField;

	[CompilerGenerated]
	private readonly int? EveryNth__BackingField;

	[CompilerGenerated]
	private readonly bool? Loose__BackingField;

	[CompilerGenerated]
	private readonly string? PixelFormat__BackingField;

	[CompilerGenerated]
	private readonly string? ClockNote__BackingField;

	[CompilerGenerated]
	private readonly string? DecoderVersion__BackingField;

	[CompilerGenerated]
	private readonly string? CaptureBackend__BackingField;

	[CompilerGenerated]
	private readonly string? Zone__BackingField;

	[CompilerGenerated]
	private readonly int? WindowWidth__BackingField;

	[CompilerGenerated]
	private readonly int? WindowHeight__BackingField;

	[CompilerGenerated]
	private readonly BoxLayoutDto? Layout__BackingField;

	[CompilerGenerated]
	private readonly string? CalibrationReport__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(BoxCaptureManifestDto);
		}
	}

	public int? Version
	{
		[CompilerGenerated]
		get
		{
			return Version__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Version__BackingField = value;
		}
	}

	public string? CaptureId
	{
		[CompilerGenerated]
		get
		{
			return CaptureId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureId__BackingField = value;
		}
	}

	public DateTime? StartedAtUtc
	{
		[CompilerGenerated]
		get
		{
			return StartedAtUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StartedAtUtc__BackingField = value;
		}
	}

	public DateTime? EndedAtUtc
	{
		[CompilerGenerated]
		get
		{
			return EndedAtUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			EndedAtUtc__BackingField = value;
		}
	}

	public int? FrameCount
	{
		[CompilerGenerated]
		get
		{
			return FrameCount__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FrameCount__BackingField = value;
		}
	}

	public int? DroppedFrames
	{
		[CompilerGenerated]
		get
		{
			return DroppedFrames__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DroppedFrames__BackingField = value;
		}
	}

	public int? SessionRateHz
	{
		[CompilerGenerated]
		get
		{
			return SessionRateHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SessionRateHz__BackingField = value;
		}
	}

	public double? BoxRateHz
	{
		[CompilerGenerated]
		get
		{
			return BoxRateHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BoxRateHz__BackingField = value;
		}
	}

	public int? EveryNth
	{
		[CompilerGenerated]
		get
		{
			return EveryNth__BackingField;
		}
		[CompilerGenerated]
		init
		{
			EveryNth__BackingField = value;
		}
	}

	public bool? Loose
	{
		[CompilerGenerated]
		get
		{
			return Loose__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Loose__BackingField = value;
		}
	}

	public string? PixelFormat
	{
		[CompilerGenerated]
		get
		{
			return PixelFormat__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PixelFormat__BackingField = value;
		}
	}

	public string? ClockNote
	{
		[CompilerGenerated]
		get
		{
			return ClockNote__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ClockNote__BackingField = value;
		}
	}

	public string? DecoderVersion
	{
		[CompilerGenerated]
		get
		{
			return DecoderVersion__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DecoderVersion__BackingField = value;
		}
	}

	public string? CaptureBackend
	{
		[CompilerGenerated]
		get
		{
			return CaptureBackend__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CaptureBackend__BackingField = value;
		}
	}

	public string? Zone
	{
		[CompilerGenerated]
		get
		{
			return Zone__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Zone__BackingField = value;
		}
	}

	public int? WindowWidth
	{
		[CompilerGenerated]
		get
		{
			return WindowWidth__BackingField;
		}
		[CompilerGenerated]
		init
		{
			WindowWidth__BackingField = value;
		}
	}

	public int? WindowHeight
	{
		[CompilerGenerated]
		get
		{
			return WindowHeight__BackingField;
		}
		[CompilerGenerated]
		init
		{
			WindowHeight__BackingField = value;
		}
	}

	public BoxLayoutDto? Layout
	{
		[CompilerGenerated]
		get
		{
			return Layout__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Layout__BackingField = value;
		}
	}

	public string? CalibrationReport
	{
		[CompilerGenerated]
		get
		{
			return CalibrationReport__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CalibrationReport__BackingField = value;
		}
	}

	public BoxCaptureManifest ApplyTo(BoxCaptureManifest defaults)
	{
		return defaults with
		{
			Version = (Version ?? defaults.Version),
			CaptureId = (CaptureId ?? defaults.CaptureId),
			StartedAtUtc = (StartedAtUtc ?? defaults.StartedAtUtc),
			EndedAtUtc = (EndedAtUtc ?? defaults.EndedAtUtc),
			FrameCount = (FrameCount ?? defaults.FrameCount),
			DroppedFrames = (DroppedFrames ?? defaults.DroppedFrames),
			SessionRateHz = (SessionRateHz ?? defaults.SessionRateHz),
			BoxRateHz = (BoxRateHz ?? defaults.BoxRateHz),
			EveryNth = (EveryNth ?? defaults.EveryNth),
			Loose = (Loose ?? defaults.Loose),
			PixelFormat = (PixelFormat ?? defaults.PixelFormat),
			ClockNote = (ClockNote ?? defaults.ClockNote),
			DecoderVersion = (DecoderVersion ?? defaults.DecoderVersion),
			CaptureBackend = (CaptureBackend ?? defaults.CaptureBackend),
			Zone = (Zone ?? defaults.Zone),
			WindowWidth = (WindowWidth ?? defaults.WindowWidth),
			WindowHeight = (WindowHeight ?? defaults.WindowHeight),
			Layout = (Layout?.ApplyTo(defaults.Layout) ?? defaults.Layout),
			CalibrationReport = (CalibrationReport ?? defaults.CalibrationReport)
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BoxCaptureManifestDto");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Version = ");
		builder.Append(Version.ToString());
		builder.Append(", CaptureId = ");
		builder.Append((object?)CaptureId);
		builder.Append(", StartedAtUtc = ");
		builder.Append(StartedAtUtc.ToString());
		builder.Append(", EndedAtUtc = ");
		builder.Append(EndedAtUtc.ToString());
		builder.Append(", FrameCount = ");
		builder.Append(FrameCount.ToString());
		builder.Append(", DroppedFrames = ");
		builder.Append(DroppedFrames.ToString());
		builder.Append(", SessionRateHz = ");
		builder.Append(SessionRateHz.ToString());
		builder.Append(", BoxRateHz = ");
		builder.Append(BoxRateHz.ToString());
		builder.Append(", EveryNth = ");
		builder.Append(EveryNth.ToString());
		builder.Append(", Loose = ");
		builder.Append(Loose.ToString());
		builder.Append(", PixelFormat = ");
		builder.Append((object?)PixelFormat);
		builder.Append(", ClockNote = ");
		builder.Append((object?)ClockNote);
		builder.Append(", DecoderVersion = ");
		builder.Append((object?)DecoderVersion);
		builder.Append(", CaptureBackend = ");
		builder.Append((object?)CaptureBackend);
		builder.Append(", Zone = ");
		builder.Append((object?)Zone);
		builder.Append(", WindowWidth = ");
		builder.Append(WindowWidth.ToString());
		builder.Append(", WindowHeight = ");
		builder.Append(WindowHeight.ToString());
		builder.Append(", Layout = ");
		builder.Append(Layout);
		builder.Append(", CalibrationReport = ");
		builder.Append((object?)CalibrationReport);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BoxCaptureManifestDto? left, BoxCaptureManifestDto? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(BoxCaptureManifestDto? left, BoxCaptureManifestDto? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Version__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CaptureId__BackingField)) * -1521134295 + EqualityComparer<DateTime?>.Default.GetHashCode(StartedAtUtc__BackingField)) * -1521134295 + EqualityComparer<DateTime?>.Default.GetHashCode(EndedAtUtc__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(FrameCount__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(DroppedFrames__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(SessionRateHz__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(BoxRateHz__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(EveryNth__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(Loose__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PixelFormat__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ClockNote__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DecoderVersion__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CaptureBackend__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zone__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(WindowWidth__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(WindowHeight__BackingField)) * -1521134295 + EqualityComparer<BoxLayoutDto>.Default.GetHashCode(Layout__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CalibrationReport__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as BoxCaptureManifestDto);
	}

	[CompilerGenerated]
	public bool Equals(BoxCaptureManifestDto? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int?>.Default.Equals(Version__BackingField, other.Version__BackingField) && EqualityComparer<string>.Default.Equals(CaptureId__BackingField, other.CaptureId__BackingField) && EqualityComparer<DateTime?>.Default.Equals(StartedAtUtc__BackingField, other.StartedAtUtc__BackingField) && EqualityComparer<DateTime?>.Default.Equals(EndedAtUtc__BackingField, other.EndedAtUtc__BackingField) && EqualityComparer<int?>.Default.Equals(FrameCount__BackingField, other.FrameCount__BackingField) && EqualityComparer<int?>.Default.Equals(DroppedFrames__BackingField, other.DroppedFrames__BackingField) && EqualityComparer<int?>.Default.Equals(SessionRateHz__BackingField, other.SessionRateHz__BackingField) && EqualityComparer<double?>.Default.Equals(BoxRateHz__BackingField, other.BoxRateHz__BackingField) && EqualityComparer<int?>.Default.Equals(EveryNth__BackingField, other.EveryNth__BackingField) && EqualityComparer<bool?>.Default.Equals(Loose__BackingField, other.Loose__BackingField) && EqualityComparer<string>.Default.Equals(PixelFormat__BackingField, other.PixelFormat__BackingField) && EqualityComparer<string>.Default.Equals(ClockNote__BackingField, other.ClockNote__BackingField) && EqualityComparer<string>.Default.Equals(DecoderVersion__BackingField, other.DecoderVersion__BackingField) && EqualityComparer<string>.Default.Equals(CaptureBackend__BackingField, other.CaptureBackend__BackingField) && EqualityComparer<string>.Default.Equals(Zone__BackingField, other.Zone__BackingField) && EqualityComparer<int?>.Default.Equals(WindowWidth__BackingField, other.WindowWidth__BackingField) && EqualityComparer<int?>.Default.Equals(WindowHeight__BackingField, other.WindowHeight__BackingField) && EqualityComparer<BoxLayoutDto>.Default.Equals(Layout__BackingField, other.Layout__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(CalibrationReport__BackingField, other.CalibrationReport__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private BoxCaptureManifestDto(BoxCaptureManifestDto original)
	{
		Version__BackingField = original.Version__BackingField;
		CaptureId__BackingField = original.CaptureId__BackingField;
		StartedAtUtc__BackingField = original.StartedAtUtc__BackingField;
		EndedAtUtc__BackingField = original.EndedAtUtc__BackingField;
		FrameCount__BackingField = original.FrameCount__BackingField;
		DroppedFrames__BackingField = original.DroppedFrames__BackingField;
		SessionRateHz__BackingField = original.SessionRateHz__BackingField;
		BoxRateHz__BackingField = original.BoxRateHz__BackingField;
		EveryNth__BackingField = original.EveryNth__BackingField;
		Loose__BackingField = original.Loose__BackingField;
		PixelFormat__BackingField = original.PixelFormat__BackingField;
		ClockNote__BackingField = original.ClockNote__BackingField;
		DecoderVersion__BackingField = original.DecoderVersion__BackingField;
		CaptureBackend__BackingField = original.CaptureBackend__BackingField;
		Zone__BackingField = original.Zone__BackingField;
		WindowWidth__BackingField = original.WindowWidth__BackingField;
		WindowHeight__BackingField = original.WindowHeight__BackingField;
		Layout__BackingField = original.Layout__BackingField;
		CalibrationReport__BackingField = original.CalibrationReport__BackingField;
	}

	public BoxCaptureManifestDto()
	{
	}
}
