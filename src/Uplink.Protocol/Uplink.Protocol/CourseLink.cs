using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CourseLink : IEquatable<CourseLink>
{
	[CompilerGenerated]
	private readonly string PlaceId__BackingField;

	[CompilerGenerated]
	private readonly Guid? MapId__BackingField;

	[CompilerGenerated]
	private readonly string? PointId__BackingField;

	[CompilerGenerated]
	private readonly string? Source__BackingField;

	[CompilerGenerated]
	private readonly long SetUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly string? InheritedFrom__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CourseLink);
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

	public Guid? MapId
	{
		[CompilerGenerated]
		get
		{
			return MapId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MapId__BackingField = value;
		}
	}

	public string? PointId
	{
		[CompilerGenerated]
		get
		{
			return PointId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PointId__BackingField = value;
		}
	}

	public string? Source
	{
		[CompilerGenerated]
		get
		{
			return Source__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Source__BackingField = value;
		}
	}

	public long SetUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return SetUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SetUtcMicros__BackingField = value;
		}
	}

	public string? InheritedFrom
	{
		[CompilerGenerated]
		get
		{
			return InheritedFrom__BackingField;
		}
		[CompilerGenerated]
		init
		{
			InheritedFrom__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CourseLink");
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
		builder.Append(", MapId = ");
		builder.Append(MapId.ToString());
		builder.Append(", PointId = ");
		builder.Append((object?)PointId);
		builder.Append(", Source = ");
		builder.Append((object?)Source);
		builder.Append(", SetUtcMicros = ");
		builder.Append(SetUtcMicros.ToString());
		builder.Append(", InheritedFrom = ");
		builder.Append((object?)InheritedFrom);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CourseLink? left, CourseLink? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CourseLink? left, CourseLink? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PlaceId__BackingField)) * -1521134295 + EqualityComparer<Guid?>.Default.GetHashCode(MapId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PointId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Source__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SetUtcMicros__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(InheritedFrom__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CourseLink);
	}

	[CompilerGenerated]
	public bool Equals(CourseLink? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(PlaceId__BackingField, other.PlaceId__BackingField) && EqualityComparer<Guid?>.Default.Equals(MapId__BackingField, other.MapId__BackingField) && EqualityComparer<string>.Default.Equals(PointId__BackingField, other.PointId__BackingField) && EqualityComparer<string>.Default.Equals(Source__BackingField, other.Source__BackingField) && EqualityComparer<long>.Default.Equals(SetUtcMicros__BackingField, other.SetUtcMicros__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(InheritedFrom__BackingField, other.InheritedFrom__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CourseLink(CourseLink original)
	{
		PlaceId__BackingField = original.PlaceId__BackingField;
		MapId__BackingField = original.MapId__BackingField;
		PointId__BackingField = original.PointId__BackingField;
		Source__BackingField = original.Source__BackingField;
		SetUtcMicros__BackingField = original.SetUtcMicros__BackingField;
		InheritedFrom__BackingField = original.InheritedFrom__BackingField;
	}

	public CourseLink()
	{
	}
}
