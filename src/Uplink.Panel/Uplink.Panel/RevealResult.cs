using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel;

public sealed class RevealResult(bool Opened, string? Message) : IEquatable<RevealResult>
{
	[CompilerGenerated]
	private readonly bool Opened__BackingField = Opened;

	[CompilerGenerated]
	private readonly string? Message__BackingField = Message;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RevealResult);
		}
	}

	public bool Opened
	{
		[CompilerGenerated]
		get
		{
			return Opened__BackingField;
		}
	}

	public string? Message
	{
		[CompilerGenerated]
		get
		{
			return Message__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RevealResult");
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
		builder.Append("Opened = ");
		builder.Append(Opened.ToString());
		builder.Append(", Message = ");
		builder.Append((object?)Message);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RevealResult? left, RevealResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RevealResult? left, RevealResult? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Opened__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Message__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RevealResult);
	}

	[CompilerGenerated]
	public bool Equals(RevealResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(Opened__BackingField, other.Opened__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Message__BackingField, other.Message__BackingField);
			}
			return false;
		}
		return true;
	}
}
