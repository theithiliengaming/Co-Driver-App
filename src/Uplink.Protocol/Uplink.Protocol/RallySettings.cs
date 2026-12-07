using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallySettings : IEquatable<RallySettings>
{
	[CompilerGenerated]
	private readonly double LiveHz__BackingField;

	[CompilerGenerated]
	private readonly int ProgressEverySec__BackingField;

	[CompilerGenerated]
	private readonly RadarSettings Radar__BackingField;

	[CompilerGenerated]
	private readonly int NearLimit__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallySettings);
		}
	}

	public double LiveHz
	{
		[CompilerGenerated]
		get
		{
			return LiveHz__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LiveHz__BackingField = value;
		}
	}

	public int ProgressEverySec
	{
		[CompilerGenerated]
		get
		{
			return ProgressEverySec__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ProgressEverySec__BackingField = value;
		}
	}

	public RadarSettings Radar
	{
		[CompilerGenerated]
		get
		{
			return Radar__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Radar__BackingField = value;
		}
	}

	public int NearLimit
	{
		[CompilerGenerated]
		get
		{
			return NearLimit__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NearLimit__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallySettings");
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
		builder.Append("LiveHz = ");
		builder.Append(LiveHz.ToString());
		builder.Append(", ProgressEverySec = ");
		builder.Append(ProgressEverySec.ToString());
		builder.Append(", Radar = ");
		builder.Append(Radar);
		builder.Append(", NearLimit = ");
		builder.Append(NearLimit.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallySettings? left, RallySettings? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallySettings? left, RallySettings? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(LiveHz__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ProgressEverySec__BackingField)) * -1521134295 + EqualityComparer<RadarSettings>.Default.GetHashCode(Radar__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(NearLimit__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallySettings);
	}

	[CompilerGenerated]
	public bool Equals(RallySettings? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(LiveHz__BackingField, other.LiveHz__BackingField) && EqualityComparer<int>.Default.Equals(ProgressEverySec__BackingField, other.ProgressEverySec__BackingField) && EqualityComparer<RadarSettings>.Default.Equals(Radar__BackingField, other.Radar__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(NearLimit__BackingField, other.NearLimit__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RallySettings(RallySettings original)
	{
		LiveHz__BackingField = original.LiveHz__BackingField;
		ProgressEverySec__BackingField = original.ProgressEverySec__BackingField;
		Radar__BackingField = original.Radar__BackingField;
		NearLimit__BackingField = original.NearLimit__BackingField;
	}

	public RallySettings()
	{
		LiveHz__BackingField = 1.0;
		ProgressEverySec__BackingField = 10;
		Radar__BackingField = new RadarSettings();
		NearLimit__BackingField = 20;
	}
}
