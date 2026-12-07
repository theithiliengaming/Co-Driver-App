using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class CrewPersonRow(string Handle, string Role, bool Me) : IEquatable<CrewPersonRow>
{
	[CompilerGenerated]
	private readonly string Handle__BackingField = Handle;

	[CompilerGenerated]
	private readonly string Role__BackingField = Role;

	[CompilerGenerated]
	private readonly bool Me__BackingField = Me;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CrewPersonRow);
		}
	}

	public string Handle
	{
		[CompilerGenerated]
		get
		{
			return Handle__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Handle__BackingField = value;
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

	public bool Me
	{
		[CompilerGenerated]
		get
		{
			return Me__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Me__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CrewPersonRow");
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
		builder.Append("Handle = ");
		builder.Append((object?)Handle);
		builder.Append(", Role = ");
		builder.Append((object?)Role);
		builder.Append(", Me = ");
		builder.Append(Me.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CrewPersonRow? left, CrewPersonRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CrewPersonRow? left, CrewPersonRow? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Handle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Role__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Me__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CrewPersonRow);
	}

	[CompilerGenerated]
	public bool Equals(CrewPersonRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Handle__BackingField, other.Handle__BackingField) && EqualityComparer<string>.Default.Equals(Role__BackingField, other.Role__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(Me__BackingField, other.Me__BackingField);
			}
			return false;
		}
		return true;
	}
}
