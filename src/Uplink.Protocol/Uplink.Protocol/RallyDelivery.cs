using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyDelivery : IEquatable<RallyDelivery>
{
	[CompilerGenerated]
	private readonly string DeliveryId__BackingField;

	[CompilerGenerated]
	private readonly string Kind__BackingField;

	[CompilerGenerated]
	private readonly string? Severity__BackingField;

	[CompilerGenerated]
	private readonly string? CompetitorId__BackingField;

	[CompilerGenerated]
	private readonly string? ServerId__BackingField;

	[CompilerGenerated]
	private readonly bool Race__BackingField;

	private readonly IReadOnlyList<string>? _handles;

	[CompilerGenerated]
	private readonly string Text__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyDelivery);
		}
	}

	public required string DeliveryId
	{
		[CompilerGenerated]
		get
		{
			return DeliveryId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DeliveryId__BackingField = value;
		}
	}

	public required string Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Kind__BackingField = value;
		}
	}

	public string? Severity
	{
		[CompilerGenerated]
		get
		{
			return Severity__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Severity__BackingField = value;
		}
	}

	public string? CompetitorId
	{
		[CompilerGenerated]
		get
		{
			return CompetitorId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CompetitorId__BackingField = value;
		}
	}

	public string? ServerId
	{
		[CompilerGenerated]
		get
		{
			return ServerId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ServerId__BackingField = value;
		}
	}

	public bool Race
	{
		[CompilerGenerated]
		get
		{
			return Race__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Race__BackingField = value;
		}
	}

	public IReadOnlyList<string> Handles
	{
		get
		{
			return _handles ?? Array.Empty<string>();
		}
		init
		{
			_handles = value;
		}
	}

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return Text__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Text__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyDelivery");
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
		builder.Append("DeliveryId = ");
		builder.Append((object?)DeliveryId);
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", Severity = ");
		builder.Append((object?)Severity);
		builder.Append(", CompetitorId = ");
		builder.Append((object?)CompetitorId);
		builder.Append(", ServerId = ");
		builder.Append((object?)ServerId);
		builder.Append(", Race = ");
		builder.Append(Race.ToString());
		builder.Append(", Handles = ");
		builder.Append(Handles);
		builder.Append(", Text = ");
		builder.Append((object?)Text);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyDelivery? left, RallyDelivery? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyDelivery? left, RallyDelivery? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DeliveryId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Severity__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CompetitorId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ServerId__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Race__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_handles)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyDelivery);
	}

	[CompilerGenerated]
	public bool Equals(RallyDelivery? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(DeliveryId__BackingField, other.DeliveryId__BackingField) && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<string>.Default.Equals(Severity__BackingField, other.Severity__BackingField) && EqualityComparer<string>.Default.Equals(CompetitorId__BackingField, other.CompetitorId__BackingField) && EqualityComparer<string>.Default.Equals(ServerId__BackingField, other.ServerId__BackingField) && EqualityComparer<bool>.Default.Equals(Race__BackingField, other.Race__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_handles, other._handles))
			{
				return EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RallyDelivery(RallyDelivery original)
	{
		DeliveryId__BackingField = original.DeliveryId__BackingField;
		Kind__BackingField = original.Kind__BackingField;
		Severity__BackingField = original.Severity__BackingField;
		CompetitorId__BackingField = original.CompetitorId__BackingField;
		ServerId__BackingField = original.ServerId__BackingField;
		Race__BackingField = original.Race__BackingField;
		_handles = original._handles;
		Text__BackingField = original.Text__BackingField;
	}

	public RallyDelivery()
	{
		Text__BackingField = "";
	}
}
