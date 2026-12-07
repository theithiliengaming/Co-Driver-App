using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Navigation;

internal sealed class MeasuredAlignmentDto : IEquatable<MeasuredAlignmentDto>
{
	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly int? Samples__BackingField;

	[CompilerGenerated]
	private readonly double? ResidualMetres__BackingField;

	[CompilerGenerated]
	private readonly double? CentreXKm__BackingField;

	[CompilerGenerated]
	private readonly double? CentreYKm__BackingField;

	[CompilerGenerated]
	private readonly double? CentreZKm__BackingField;

	[CompilerGenerated]
	private readonly double? CentreOffsetMetres__BackingField;

	[CompilerGenerated]
	private readonly double? CentreSpreadMetres__BackingField;

	[CompilerGenerated]
	private readonly double? PhaseOffsetDegrees__BackingField;

	[CompilerGenerated]
	private readonly double? ThirdsAgreeMetres__BackingField;

	[CompilerGenerated]
	private readonly double? DriftDegrees__BackingField;

	[CompilerGenerated]
	private readonly DateTime? MeasuredUtc__BackingField;

	[CompilerGenerated]
	private readonly string? DataVersion__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MeasuredAlignmentDto);
		}
	}

	public string? Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Container__BackingField = value;
		}
	}

	public int? Samples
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

	public double? ResidualMetres
	{
		[CompilerGenerated]
		get
		{
			return ResidualMetres__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ResidualMetres__BackingField = value;
		}
	}

	public double? CentreXKm
	{
		[CompilerGenerated]
		get
		{
			return CentreXKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreXKm__BackingField = value;
		}
	}

	public double? CentreYKm
	{
		[CompilerGenerated]
		get
		{
			return CentreYKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreYKm__BackingField = value;
		}
	}

	public double? CentreZKm
	{
		[CompilerGenerated]
		get
		{
			return CentreZKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreZKm__BackingField = value;
		}
	}

	public double? CentreOffsetMetres
	{
		[CompilerGenerated]
		get
		{
			return CentreOffsetMetres__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreOffsetMetres__BackingField = value;
		}
	}

	public double? CentreSpreadMetres
	{
		[CompilerGenerated]
		get
		{
			return CentreSpreadMetres__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CentreSpreadMetres__BackingField = value;
		}
	}

	public double? PhaseOffsetDegrees
	{
		[CompilerGenerated]
		get
		{
			return PhaseOffsetDegrees__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PhaseOffsetDegrees__BackingField = value;
		}
	}

	public double? ThirdsAgreeMetres
	{
		[CompilerGenerated]
		get
		{
			return ThirdsAgreeMetres__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ThirdsAgreeMetres__BackingField = value;
		}
	}

	public double? DriftDegrees
	{
		[CompilerGenerated]
		get
		{
			return DriftDegrees__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DriftDegrees__BackingField = value;
		}
	}

	public DateTime? MeasuredUtc
	{
		[CompilerGenerated]
		get
		{
			return MeasuredUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MeasuredUtc__BackingField = value;
		}
	}

	public string? DataVersion
	{
		[CompilerGenerated]
		get
		{
			return DataVersion__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DataVersion__BackingField = value;
		}
	}

	public MeasuredAlignment? ToAlignment()
	{
		string container = Container;
		if (container == null || container.Length <= 0)
		{
			return null;
		}
		MeasuredAlignment measuredAlignment = new MeasuredAlignment
		{
			Container = container
		};
		return measuredAlignment with
		{
			Samples = (Samples ?? measuredAlignment.Samples),
			ResidualMetres = (ResidualMetres ?? measuredAlignment.ResidualMetres),
			CentreXKm = (CentreXKm ?? measuredAlignment.CentreXKm),
			CentreYKm = (CentreYKm ?? measuredAlignment.CentreYKm),
			CentreZKm = (CentreZKm ?? measuredAlignment.CentreZKm),
			CentreOffsetMetres = (CentreOffsetMetres ?? measuredAlignment.CentreOffsetMetres),
			CentreSpreadMetres = (CentreSpreadMetres ?? measuredAlignment.CentreSpreadMetres),
			PhaseOffsetDegrees = (PhaseOffsetDegrees ?? measuredAlignment.PhaseOffsetDegrees),
			ThirdsAgreeMetres = (ThirdsAgreeMetres ?? measuredAlignment.ThirdsAgreeMetres),
			DriftDegrees = (DriftDegrees ?? measuredAlignment.DriftDegrees),
			MeasuredUtc = (MeasuredUtc ?? measuredAlignment.MeasuredUtc),
			DataVersion = (DataVersion ?? measuredAlignment.DataVersion)
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MeasuredAlignmentDto");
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
		builder.Append("Container = ");
		builder.Append((object?)Container);
		builder.Append(", Samples = ");
		builder.Append(Samples.ToString());
		builder.Append(", ResidualMetres = ");
		builder.Append(ResidualMetres.ToString());
		builder.Append(", CentreXKm = ");
		builder.Append(CentreXKm.ToString());
		builder.Append(", CentreYKm = ");
		builder.Append(CentreYKm.ToString());
		builder.Append(", CentreZKm = ");
		builder.Append(CentreZKm.ToString());
		builder.Append(", CentreOffsetMetres = ");
		builder.Append(CentreOffsetMetres.ToString());
		builder.Append(", CentreSpreadMetres = ");
		builder.Append(CentreSpreadMetres.ToString());
		builder.Append(", PhaseOffsetDegrees = ");
		builder.Append(PhaseOffsetDegrees.ToString());
		builder.Append(", ThirdsAgreeMetres = ");
		builder.Append(ThirdsAgreeMetres.ToString());
		builder.Append(", DriftDegrees = ");
		builder.Append(DriftDegrees.ToString());
		builder.Append(", MeasuredUtc = ");
		builder.Append(MeasuredUtc.ToString());
		builder.Append(", DataVersion = ");
		builder.Append((object?)DataVersion);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MeasuredAlignmentDto? left, MeasuredAlignmentDto? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MeasuredAlignmentDto? left, MeasuredAlignmentDto? right)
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
		return ((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(Samples__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(ResidualMetres__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CentreXKm__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CentreYKm__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CentreZKm__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CentreOffsetMetres__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CentreSpreadMetres__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(PhaseOffsetDegrees__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(ThirdsAgreeMetres__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(DriftDegrees__BackingField)) * -1521134295 + EqualityComparer<DateTime?>.Default.GetHashCode(MeasuredUtc__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DataVersion__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MeasuredAlignmentDto);
	}

	[CompilerGenerated]
	public bool Equals(MeasuredAlignmentDto? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<int?>.Default.Equals(Samples__BackingField, other.Samples__BackingField) && EqualityComparer<double?>.Default.Equals(ResidualMetres__BackingField, other.ResidualMetres__BackingField) && EqualityComparer<double?>.Default.Equals(CentreXKm__BackingField, other.CentreXKm__BackingField) && EqualityComparer<double?>.Default.Equals(CentreYKm__BackingField, other.CentreYKm__BackingField) && EqualityComparer<double?>.Default.Equals(CentreZKm__BackingField, other.CentreZKm__BackingField) && EqualityComparer<double?>.Default.Equals(CentreOffsetMetres__BackingField, other.CentreOffsetMetres__BackingField) && EqualityComparer<double?>.Default.Equals(CentreSpreadMetres__BackingField, other.CentreSpreadMetres__BackingField) && EqualityComparer<double?>.Default.Equals(PhaseOffsetDegrees__BackingField, other.PhaseOffsetDegrees__BackingField) && EqualityComparer<double?>.Default.Equals(ThirdsAgreeMetres__BackingField, other.ThirdsAgreeMetres__BackingField) && EqualityComparer<double?>.Default.Equals(DriftDegrees__BackingField, other.DriftDegrees__BackingField) && EqualityComparer<DateTime?>.Default.Equals(MeasuredUtc__BackingField, other.MeasuredUtc__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(DataVersion__BackingField, other.DataVersion__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MeasuredAlignmentDto(MeasuredAlignmentDto original)
	{
		Container__BackingField = original.Container__BackingField;
		Samples__BackingField = original.Samples__BackingField;
		ResidualMetres__BackingField = original.ResidualMetres__BackingField;
		CentreXKm__BackingField = original.CentreXKm__BackingField;
		CentreYKm__BackingField = original.CentreYKm__BackingField;
		CentreZKm__BackingField = original.CentreZKm__BackingField;
		CentreOffsetMetres__BackingField = original.CentreOffsetMetres__BackingField;
		CentreSpreadMetres__BackingField = original.CentreSpreadMetres__BackingField;
		PhaseOffsetDegrees__BackingField = original.PhaseOffsetDegrees__BackingField;
		ThirdsAgreeMetres__BackingField = original.ThirdsAgreeMetres__BackingField;
		DriftDegrees__BackingField = original.DriftDegrees__BackingField;
		MeasuredUtc__BackingField = original.MeasuredUtc__BackingField;
		DataVersion__BackingField = original.DataVersion__BackingField;
	}

	public MeasuredAlignmentDto()
	{
	}
}
