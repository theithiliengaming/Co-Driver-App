using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class LiveViewOption(LobbyLiveView Value, string Label) : IEquatable<LiveViewOption>
{
	[CompilerGenerated]
	private readonly LobbyLiveView Value__BackingField = Value;

	[CompilerGenerated]
	private readonly string Label__BackingField = Label;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LiveViewOption);
		}
	}

	public LobbyLiveView Value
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
		stringBuilder.Append("LiveViewOption");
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
	public static bool operator !=(LiveViewOption? left, LiveViewOption? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LiveViewOption? left, LiveViewOption? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<LobbyLiveView>.Default.GetHashCode(Value__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Label__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LiveViewOption);
	}

	[CompilerGenerated]
	public bool Equals(LiveViewOption? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<LobbyLiveView>.Default.Equals(Value__BackingField, other.Value__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Label__BackingField, other.Label__BackingField);
			}
			return false;
		}
		return true;
	}
}
