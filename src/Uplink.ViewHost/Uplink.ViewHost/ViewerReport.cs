using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.ViewHost;

public sealed class ViewerReport : IEquatable<ViewerReport>
{
	[CompilerGenerated]
	private readonly string? Run__BackingField;

	[CompilerGenerated]
	private readonly string? Zone__BackingField;

	[CompilerGenerated]
	private readonly string? Set__BackingField;

	[CompilerGenerated]
	private readonly int Samples__BackingField;

	[CompilerGenerated]
	private readonly double DurationS__BackingField;

	[CompilerGenerated]
	private readonly double RateHz__BackingField;

	[CompilerGenerated]
	private readonly double LengthKm__BackingField;

	[CompilerGenerated]
	private readonly double GapS__BackingField;

	[CompilerGenerated]
	private readonly double? FitRmsKm__BackingField;

	[CompilerGenerated]
	private readonly double? FitMaxKm__BackingField;

	[CompilerGenerated]
	private readonly int Malformed__BackingField;

	[CompilerGenerated]
	private readonly int MissingSeries__BackingField;

	[CompilerGenerated]
	private readonly int Incomplete__BackingField;

	[CompilerGenerated]
	private readonly int Excluded__BackingField;

	[CompilerGenerated]
	private readonly int Jumps__BackingField;

	[CompilerGenerated]
	private readonly double? RawLengthKm__BackingField;

	[CompilerGenerated]
	private readonly int LiveTracks__BackingField;

	[CompilerGenerated]
	private readonly string? Camera__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ViewerReport);
		}
	}

	public string? Run
	{
		[CompilerGenerated]
		get
		{
			return Run__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Run__BackingField = value;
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

	public string? Set
	{
		[CompilerGenerated]
		get
		{
			return Set__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Set__BackingField = value;
		}
	}

	public int Samples
	{
		[CompilerGenerated]
		get
		{
			return Samples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Samples__BackingField = value;
		}
	}

	public double DurationS
	{
		[CompilerGenerated]
		get
		{
			return DurationS__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DurationS__BackingField = value;
		}
	}

	public double RateHz
	{
		[CompilerGenerated]
		get
		{
			return RateHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RateHz__BackingField = value;
		}
	}

	public double LengthKm
	{
		[CompilerGenerated]
		get
		{
			return LengthKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LengthKm__BackingField = value;
		}
	}

	public double GapS
	{
		[CompilerGenerated]
		get
		{
			return GapS__BackingField;
		}
		[CompilerGenerated]
		init
		{
			GapS__BackingField = value;
		}
	}

	public double? FitRmsKm
	{
		[CompilerGenerated]
		get
		{
			return FitRmsKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FitRmsKm__BackingField = value;
		}
	}

	public double? FitMaxKm
	{
		[CompilerGenerated]
		get
		{
			return FitMaxKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FitMaxKm__BackingField = value;
		}
	}

	public int Malformed
	{
		[CompilerGenerated]
		get
		{
			return Malformed__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Malformed__BackingField = value;
		}
	}

	public int MissingSeries
	{
		[CompilerGenerated]
		get
		{
			return MissingSeries__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MissingSeries__BackingField = value;
		}
	}

	public int Incomplete
	{
		[CompilerGenerated]
		get
		{
			return Incomplete__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Incomplete__BackingField = value;
		}
	}

	public int Excluded
	{
		[CompilerGenerated]
		get
		{
			return Excluded__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Excluded__BackingField = value;
		}
	}

	public int Jumps
	{
		[CompilerGenerated]
		get
		{
			return Jumps__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Jumps__BackingField = value;
		}
	}

	public double? RawLengthKm
	{
		[CompilerGenerated]
		get
		{
			return RawLengthKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RawLengthKm__BackingField = value;
		}
	}

	public int LiveTracks
	{
		[CompilerGenerated]
		get
		{
			return LiveTracks__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LiveTracks__BackingField = value;
		}
	}

	public string? Camera
	{
		[CompilerGenerated]
		get
		{
			return Camera__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Camera__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ViewerReport");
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
		builder.Append("Run = ");
		builder.Append((object?)Run);
		builder.Append(", Zone = ");
		builder.Append((object?)Zone);
		builder.Append(", Set = ");
		builder.Append((object?)Set);
		builder.Append(", Samples = ");
		builder.Append(Samples.ToString());
		builder.Append(", DurationS = ");
		builder.Append(DurationS.ToString());
		builder.Append(", RateHz = ");
		builder.Append(RateHz.ToString());
		builder.Append(", LengthKm = ");
		builder.Append(LengthKm.ToString());
		builder.Append(", GapS = ");
		builder.Append(GapS.ToString());
		builder.Append(", FitRmsKm = ");
		builder.Append(FitRmsKm.ToString());
		builder.Append(", FitMaxKm = ");
		builder.Append(FitMaxKm.ToString());
		builder.Append(", Malformed = ");
		builder.Append(Malformed.ToString());
		builder.Append(", MissingSeries = ");
		builder.Append(MissingSeries.ToString());
		builder.Append(", Incomplete = ");
		builder.Append(Incomplete.ToString());
		builder.Append(", Excluded = ");
		builder.Append(Excluded.ToString());
		builder.Append(", Jumps = ");
		builder.Append(Jumps.ToString());
		builder.Append(", RawLengthKm = ");
		builder.Append(RawLengthKm.ToString());
		builder.Append(", LiveTracks = ");
		builder.Append(LiveTracks.ToString());
		builder.Append(", Camera = ");
		builder.Append((object?)Camera);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ViewerReport? left, ViewerReport? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ViewerReport? left, ViewerReport? right)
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
		return (((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Run__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zone__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Set__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(DurationS__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RateHz__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(LengthKm__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(GapS__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(FitRmsKm__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(FitMaxKm__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Malformed__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(MissingSeries__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Incomplete__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Excluded__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Jumps__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(RawLengthKm__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LiveTracks__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Camera__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ViewerReport);
	}

	[CompilerGenerated]
	public bool Equals(ViewerReport? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Run__BackingField, other.Run__BackingField) && EqualityComparer<string>.Default.Equals(Zone__BackingField, other.Zone__BackingField) && EqualityComparer<string>.Default.Equals(Set__BackingField, other.Set__BackingField) && EqualityComparer<int>.Default.Equals(Samples__BackingField, other.Samples__BackingField) && EqualityComparer<double>.Default.Equals(DurationS__BackingField, other.DurationS__BackingField) && EqualityComparer<double>.Default.Equals(RateHz__BackingField, other.RateHz__BackingField) && EqualityComparer<double>.Default.Equals(LengthKm__BackingField, other.LengthKm__BackingField) && EqualityComparer<double>.Default.Equals(GapS__BackingField, other.GapS__BackingField) && EqualityComparer<double?>.Default.Equals(FitRmsKm__BackingField, other.FitRmsKm__BackingField) && EqualityComparer<double?>.Default.Equals(FitMaxKm__BackingField, other.FitMaxKm__BackingField) && EqualityComparer<int>.Default.Equals(Malformed__BackingField, other.Malformed__BackingField) && EqualityComparer<int>.Default.Equals(MissingSeries__BackingField, other.MissingSeries__BackingField) && EqualityComparer<int>.Default.Equals(Incomplete__BackingField, other.Incomplete__BackingField) && EqualityComparer<int>.Default.Equals(Excluded__BackingField, other.Excluded__BackingField) && EqualityComparer<int>.Default.Equals(Jumps__BackingField, other.Jumps__BackingField) && EqualityComparer<double?>.Default.Equals(RawLengthKm__BackingField, other.RawLengthKm__BackingField) && EqualityComparer<int>.Default.Equals(LiveTracks__BackingField, other.LiveTracks__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Camera__BackingField, other.Camera__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ViewerReport(ViewerReport original)
	{
		Run__BackingField = original.Run__BackingField;
		Zone__BackingField = original.Zone__BackingField;
		Set__BackingField = original.Set__BackingField;
		Samples__BackingField = original.Samples__BackingField;
		DurationS__BackingField = original.DurationS__BackingField;
		RateHz__BackingField = original.RateHz__BackingField;
		LengthKm__BackingField = original.LengthKm__BackingField;
		GapS__BackingField = original.GapS__BackingField;
		FitRmsKm__BackingField = original.FitRmsKm__BackingField;
		FitMaxKm__BackingField = original.FitMaxKm__BackingField;
		Malformed__BackingField = original.Malformed__BackingField;
		MissingSeries__BackingField = original.MissingSeries__BackingField;
		Incomplete__BackingField = original.Incomplete__BackingField;
		Excluded__BackingField = original.Excluded__BackingField;
		Jumps__BackingField = original.Jumps__BackingField;
		RawLengthKm__BackingField = original.RawLengthKm__BackingField;
		LiveTracks__BackingField = original.LiveTracks__BackingField;
		Camera__BackingField = original.Camera__BackingField;
	}

	public ViewerReport()
	{
	}
}
