using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyBriefPlace : IEquatable<RallyBriefPlace>
{
	[CompilerGenerated]
	private readonly string PlaceId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string Kind__BackingField;

	[CompilerGenerated]
	private readonly int Order__BackingField;

	[CompilerGenerated]
	private readonly double DistanceKm__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyBriefPlace);
		}
	}

	public required string PlaceId
	{
		[CompilerGenerated]
		get
		{
			return PlaceId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PlaceId__BackingField = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Name__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Name__BackingField = value;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Kind__BackingField = value;
		}
	}

	public int Order
	{
		[CompilerGenerated]
		get
		{
			return Order__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Order__BackingField = value;
		}
	}

	public double DistanceKm
	{
		[CompilerGenerated]
		get
		{
			return DistanceKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DistanceKm__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyBriefPlace");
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
		builder.Append("PlaceId = ");
		builder.Append((object?)PlaceId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", Order = ");
		builder.Append(Order.ToString());
		builder.Append(", DistanceKm = ");
		builder.Append(DistanceKm.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyBriefPlace? left, RallyBriefPlace? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyBriefPlace? left, RallyBriefPlace? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PlaceId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Order__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(DistanceKm__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyBriefPlace);
	}

	[CompilerGenerated]
	public bool Equals(RallyBriefPlace? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(PlaceId__BackingField, other.PlaceId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<int>.Default.Equals(Order__BackingField, other.Order__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(DistanceKm__BackingField, other.DistanceKm__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyBriefPlace(RallyBriefPlace original)
	{
		PlaceId__BackingField = original.PlaceId__BackingField;
		Name__BackingField = original.Name__BackingField;
		Kind__BackingField = original.Kind__BackingField;
		Order__BackingField = original.Order__BackingField;
		DistanceKm__BackingField = original.DistanceKm__BackingField;
	}

	public RallyBriefPlace()
	{
		Name__BackingField = "";
		Kind__BackingField = "";
	}
}
