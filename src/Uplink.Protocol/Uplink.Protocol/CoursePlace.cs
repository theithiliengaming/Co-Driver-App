using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CoursePlace : IEquatable<CoursePlace>
{
	[CompilerGenerated]
	private readonly string PlaceId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string? Kind__BackingField;

	[CompilerGenerated]
	private readonly int Order__BackingField;

	private readonly IReadOnlyList<string>? _ancestors;

	[CompilerGenerated]
	private readonly CourseLink? Link__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CoursePlace);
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

	public string? Kind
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

	public IReadOnlyList<string> Ancestors
	{
		get
		{
			return _ancestors ?? Array.Empty<string>();
		}
		init
		{
			_ancestors = value;
		}
	}

	public CourseLink? Link
	{
		[CompilerGenerated]
		get
		{
			return Link__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Link__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CoursePlace");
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
		builder.Append(", Ancestors = ");
		builder.Append(Ancestors);
		builder.Append(", Link = ");
		builder.Append(Link);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CoursePlace? left, CoursePlace? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CoursePlace? left, CoursePlace? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PlaceId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Order__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_ancestors)) * -1521134295 + EqualityComparer<CourseLink>.Default.GetHashCode(Link__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CoursePlace);
	}

	[CompilerGenerated]
	public bool Equals(CoursePlace? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(PlaceId__BackingField, other.PlaceId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<int>.Default.Equals(Order__BackingField, other.Order__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_ancestors, other._ancestors))
			{
				return EqualityComparer<CourseLink>.Default.Equals(Link__BackingField, other.Link__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CoursePlace(CoursePlace original)
	{
		PlaceId__BackingField = original.PlaceId__BackingField;
		Name__BackingField = original.Name__BackingField;
		Kind__BackingField = original.Kind__BackingField;
		Order__BackingField = original.Order__BackingField;
		_ancestors = original._ancestors;
		Link__BackingField = original.Link__BackingField;
	}

	public CoursePlace()
	{
		Name__BackingField = "";
	}
}
