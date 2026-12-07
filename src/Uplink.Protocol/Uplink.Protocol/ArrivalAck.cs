using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class ArrivalAck : IEquatable<ArrivalAck>
{
	[CompilerGenerated]
	private readonly string Id__BackingField;

	[CompilerGenerated]
	private readonly EventOutcome Outcome__BackingField;

	[CompilerGenerated]
	private readonly string? Reason__BackingField;

	[CompilerGenerated]
	private readonly int? HiddenOrder__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArrivalAck);
		}
	}

	public required string Id
	{
		[CompilerGenerated]
		get
		{
			return Id__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Id__BackingField = value;
		}
	}

	public EventOutcome Outcome
	{
		[CompilerGenerated]
		get
		{
			return Outcome__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Outcome__BackingField = value;
		}
	}

	public string? Reason
	{
		[CompilerGenerated]
		get
		{
			return Reason__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Reason__BackingField = value;
		}
	}

	public int? HiddenOrder
	{
		[CompilerGenerated]
		get
		{
			return HiddenOrder__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HiddenOrder__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArrivalAck");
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
		builder.Append("Id = ");
		builder.Append((object?)Id);
		builder.Append(", Outcome = ");
		builder.Append(Outcome.ToString());
		builder.Append(", Reason = ");
		builder.Append((object?)Reason);
		builder.Append(", HiddenOrder = ");
		builder.Append(HiddenOrder.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ArrivalAck? left, ArrivalAck? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ArrivalAck? left, ArrivalAck? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<EventOutcome>.Default.GetHashCode(Outcome__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Reason__BackingField)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(HiddenOrder__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ArrivalAck);
	}

	[CompilerGenerated]
	public bool Equals(ArrivalAck? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<EventOutcome>.Default.Equals(Outcome__BackingField, other.Outcome__BackingField) && EqualityComparer<string>.Default.Equals(Reason__BackingField, other.Reason__BackingField))
			{
				return EqualityComparer<int?>.Default.Equals(HiddenOrder__BackingField, other.HiddenOrder__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private ArrivalAck(ArrivalAck original)
	{
		Id__BackingField = original.Id__BackingField;
		Outcome__BackingField = original.Outcome__BackingField;
		Reason__BackingField = original.Reason__BackingField;
		HiddenOrder__BackingField = original.HiddenOrder__BackingField;
	}

	public ArrivalAck()
	{
	}
}
