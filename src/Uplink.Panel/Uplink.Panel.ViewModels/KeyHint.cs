using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class KeyHint(string Key, string Label) : IEquatable<KeyHint>
{
	[CompilerGenerated]
	private readonly string Key__BackingField = Key;

	[CompilerGenerated]
	private readonly string Label__BackingField = Label;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(KeyHint);
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return Key__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Key__BackingField = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return Label__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Label__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyHint");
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
		builder.Append("Key = ");
		builder.Append((object?)Key);
		builder.Append(", Label = ");
		builder.Append((object?)Label);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(KeyHint? left, KeyHint? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(KeyHint? left, KeyHint? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Key__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Label__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as KeyHint);
	}

	[CompilerGenerated]
	public bool Equals(KeyHint? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Key__BackingField, other.Key__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Label__BackingField, other.Label__BackingField);
			}
			return false;
		}
		return true;
	}
}
