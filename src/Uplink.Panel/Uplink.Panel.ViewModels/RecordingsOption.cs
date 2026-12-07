using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class RecordingsOption(LobbyRecordings Value, string Label) : IEquatable<RecordingsOption>
{
	[CompilerGenerated]
	private readonly LobbyRecordings Value__BackingField = Value;

	[CompilerGenerated]
	private readonly string Label__BackingField = Label;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RecordingsOption);
		}
	}

	public LobbyRecordings Value
	{
		[CompilerGenerated]
		get
		{
			return Value__BackingField;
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
		stringBuilder.Append("RecordingsOption");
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
		builder.Append(", Label = ");
		builder.Append((object?)Label);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RecordingsOption? left, RecordingsOption? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RecordingsOption? left, RecordingsOption? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<LobbyRecordings>.Default.GetHashCode(Value__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Label__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RecordingsOption);
	}

	[CompilerGenerated]
	public bool Equals(RecordingsOption? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<LobbyRecordings>.Default.Equals(Value__BackingField, other.Value__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Label__BackingField, other.Label__BackingField);
			}
			return false;
		}
		return true;
	}
}
