using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class TeamReadiness : IEquatable<TeamReadiness>
{
	[CompilerGenerated]
	private readonly bool Value__BackingField;

	[CompilerGenerated]
	private readonly string? By__BackingField;

	[CompilerGenerated]
	private readonly StateSource Source__BackingField;

	[CompilerGenerated]
	private readonly int Session__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(TeamReadiness);
		}
	}

	public bool Value
	{
		[CompilerGenerated]
		get
		{
			return Value__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Value__BackingField = value;
		}
	}

	public string? By
	{
		[CompilerGenerated]
		get
		{
			return By__BackingField;
		}
		[CompilerGenerated]
		init
		{
			By__BackingField = value;
		}
	}

	public StateSource Source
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

	public int Session
	{
		[CompilerGenerated]
		get
		{
			return Session__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Session__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamReadiness");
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
		builder.Append("Value = ");
		builder.Append(Value.ToString());
		builder.Append(", By = ");
		builder.Append((object?)By);
		builder.Append(", Source = ");
		builder.Append(Source.ToString());
		builder.Append(", Session = ");
		builder.Append(Session.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TeamReadiness? left, TeamReadiness? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TeamReadiness? left, TeamReadiness? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Value__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(By__BackingField)) * -1521134295 + EqualityComparer<StateSource>.Default.GetHashCode(Source__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Session__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TeamReadiness);
	}

	[CompilerGenerated]
	public bool Equals(TeamReadiness? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(Value__BackingField, other.Value__BackingField) && EqualityComparer<string>.Default.Equals(By__BackingField, other.By__BackingField) && EqualityComparer<StateSource>.Default.Equals(Source__BackingField, other.Source__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(Session__BackingField, other.Session__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TeamReadiness(TeamReadiness original)
	{
		Value__BackingField = original.Value__BackingField;
		By__BackingField = original.By__BackingField;
		Source__BackingField = original.Source__BackingField;
		Session__BackingField = original.Session__BackingField;
	}

	public TeamReadiness()
	{
	}
}
