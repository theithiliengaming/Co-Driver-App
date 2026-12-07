using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Protocol;

namespace Uplink.ViewHost;

public sealed class ViewSettings : IEquatable<ViewSettings>
{
	[CompilerGenerated]
	private readonly bool ShowTrails__BackingField;

	[CompilerGenerated]
	private readonly bool ShowTrace__BackingField;

	[CompilerGenerated]
	private readonly double TraceSeconds__BackingField;

	[CompilerGenerated]
	private readonly LabelMode Labels__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> Hidden__BackingField;

	[CompilerGenerated]
	private readonly bool ShowMap__BackingField;

	[CompilerGenerated]
	private readonly CoordinateSet Set__BackingField;

	[CompilerGenerated]
	private readonly bool SkipMisdecoded__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ViewSettings);
		}
	}

	public bool ShowTrails
	{
		[CompilerGenerated]
		get
		{
			return ShowTrails__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ShowTrails__BackingField = value;
		}
	}

	public bool ShowTrace
	{
		[CompilerGenerated]
		get
		{
			return ShowTrace__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ShowTrace__BackingField = value;
		}
	}

	public double TraceSeconds
	{
		[CompilerGenerated]
		get
		{
			return TraceSeconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TraceSeconds__BackingField = value;
		}
	}

	public LabelMode Labels
	{
		[CompilerGenerated]
		get
		{
			return Labels__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Labels__BackingField = value;
		}
	}

	public IReadOnlyList<string> Hidden
	{
		[CompilerGenerated]
		get
		{
			return Hidden__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Hidden__BackingField = value;
		}
	}

	public bool ShowMap
	{
		[CompilerGenerated]
		get
		{
			return ShowMap__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ShowMap__BackingField = value;
		}
	}

	public CoordinateSet Set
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

	public bool SkipMisdecoded
	{
		[CompilerGenerated]
		get
		{
			return SkipMisdecoded__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SkipMisdecoded__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ViewSettings");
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
		builder.Append("ShowTrails = ");
		builder.Append(ShowTrails.ToString());
		builder.Append(", ShowTrace = ");
		builder.Append(ShowTrace.ToString());
		builder.Append(", TraceSeconds = ");
		builder.Append(TraceSeconds.ToString());
		builder.Append(", Labels = ");
		builder.Append(Labels.ToString());
		builder.Append(", Hidden = ");
		builder.Append(Hidden);
		builder.Append(", ShowMap = ");
		builder.Append(ShowMap.ToString());
		builder.Append(", Set = ");
		builder.Append(Set.ToString());
		builder.Append(", SkipMisdecoded = ");
		builder.Append(SkipMisdecoded.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ViewSettings? left, ViewSettings? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ViewSettings? left, ViewSettings? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ShowTrails__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ShowTrace__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(TraceSeconds__BackingField)) * -1521134295 + EqualityComparer<LabelMode>.Default.GetHashCode(Labels__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Hidden__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ShowMap__BackingField)) * -1521134295 + EqualityComparer<CoordinateSet>.Default.GetHashCode(Set__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(SkipMisdecoded__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ViewSettings);
	}

	[CompilerGenerated]
	public bool Equals(ViewSettings? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(ShowTrails__BackingField, other.ShowTrails__BackingField) && EqualityComparer<bool>.Default.Equals(ShowTrace__BackingField, other.ShowTrace__BackingField) && EqualityComparer<double>.Default.Equals(TraceSeconds__BackingField, other.TraceSeconds__BackingField) && EqualityComparer<LabelMode>.Default.Equals(Labels__BackingField, other.Labels__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Hidden__BackingField, other.Hidden__BackingField) && EqualityComparer<bool>.Default.Equals(ShowMap__BackingField, other.ShowMap__BackingField) && EqualityComparer<CoordinateSet>.Default.Equals(Set__BackingField, other.Set__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(SkipMisdecoded__BackingField, other.SkipMisdecoded__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ViewSettings(ViewSettings original)
	{
		ShowTrails__BackingField = original.ShowTrails__BackingField;
		ShowTrace__BackingField = original.ShowTrace__BackingField;
		TraceSeconds__BackingField = original.TraceSeconds__BackingField;
		Labels__BackingField = original.Labels__BackingField;
		Hidden__BackingField = original.Hidden__BackingField;
		ShowMap__BackingField = original.ShowMap__BackingField;
		Set__BackingField = original.Set__BackingField;
		SkipMisdecoded__BackingField = original.SkipMisdecoded__BackingField;
	}

	public ViewSettings()
	{
		ShowTrails__BackingField = true;
		ShowTrace__BackingField = true;
		TraceSeconds__BackingField = 8.0;
		Labels__BackingField = LabelMode.NameAndSpeed;
		Hidden__BackingField = Array.Empty<string>();
		ShowMap__BackingField = true;
		SkipMisdecoded__BackingField = true;
	}
}
