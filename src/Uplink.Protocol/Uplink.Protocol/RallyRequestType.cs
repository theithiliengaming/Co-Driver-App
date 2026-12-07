using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyRequestType : IEquatable<RallyRequestType>
{
	[CompilerGenerated]
	private readonly string Slug__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	private readonly IReadOnlyList<string>? _asks;

	[CompilerGenerated]
	private readonly bool Quick__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyRequestType);
		}
	}

	public required string Slug
	{
		[CompilerGenerated]
		get
		{
			return Slug__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Slug__BackingField = value;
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

	public IReadOnlyList<string> Asks
	{
		get
		{
			return _asks ?? Array.Empty<string>();
		}
		init
		{
			_asks = value;
		}
	}

	public bool Quick
	{
		[CompilerGenerated]
		get
		{
			return Quick__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Quick__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyRequestType");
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
		builder.Append("Slug = ");
		builder.Append((object?)Slug);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Asks = ");
		builder.Append(Asks);
		builder.Append(", Quick = ");
		builder.Append(Quick.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyRequestType? left, RallyRequestType? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyRequestType? left, RallyRequestType? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Slug__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_asks)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Quick__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyRequestType);
	}

	[CompilerGenerated]
	public bool Equals(RallyRequestType? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Slug__BackingField, other.Slug__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_asks, other._asks))
			{
				return EqualityComparer<bool>.Default.Equals(Quick__BackingField, other.Quick__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyRequestType(RallyRequestType original)
	{
		Slug__BackingField = original.Slug__BackingField;
		Name__BackingField = original.Name__BackingField;
		_asks = original._asks;
		Quick__BackingField = original.Quick__BackingField;
	}

	public RallyRequestType()
	{
		Name__BackingField = "";
	}
}
