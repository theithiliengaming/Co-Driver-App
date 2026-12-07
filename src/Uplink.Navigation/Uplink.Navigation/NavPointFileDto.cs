using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Navigation;

internal sealed class NavPointFileDto : IEquatable<NavPointFileDto>
{
	[CompilerGenerated]
	private readonly List<NavPointDto>? Points__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(NavPointFileDto);
		}
	}

	public List<NavPointDto>? Points
	{
		[CompilerGenerated]
		get
		{
			return Points__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Points__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("NavPointFileDto");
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
		builder.Append("Points = ");
		builder.Append(Points);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(NavPointFileDto? left, NavPointFileDto? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(NavPointFileDto? left, NavPointFileDto? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<List<NavPointDto>>.Default.GetHashCode(Points__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as NavPointFileDto);
	}

	[CompilerGenerated]
	public bool Equals(NavPointFileDto? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<List<NavPointDto>>.Default.Equals(Points__BackingField, other.Points__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private NavPointFileDto(NavPointFileDto original)
	{
		Points__BackingField = original.Points__BackingField;
	}

	public NavPointFileDto()
	{
	}
}
