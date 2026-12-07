using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CrewPerson : IEquatable<CrewPerson>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string RsiHandle__BackingField;

	[CompilerGenerated]
	private readonly string Role__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CrewPerson);
		}
	}

	public required string Uuid
	{
		[CompilerGenerated]
		get
		{
			return Uuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Uuid__BackingField = value;
		}
	}

	public required string RsiHandle
	{
		[CompilerGenerated]
		get
		{
			return RsiHandle__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RsiHandle__BackingField = value;
		}
	}

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return Role__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Role__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CrewPerson");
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
		builder.Append("Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", RsiHandle = ");
		builder.Append((object?)RsiHandle);
		builder.Append(", Role = ");
		builder.Append((object?)Role);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CrewPerson? left, CrewPerson? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CrewPerson? left, CrewPerson? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RsiHandle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Role__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CrewPerson);
	}

	[CompilerGenerated]
	public bool Equals(CrewPerson? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(RsiHandle__BackingField, other.RsiHandle__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Role__BackingField, other.Role__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CrewPerson(CrewPerson original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		RsiHandle__BackingField = original.RsiHandle__BackingField;
		Role__BackingField = original.Role__BackingField;
	}

	public CrewPerson()
	{
		Role__BackingField = "";
	}
}
