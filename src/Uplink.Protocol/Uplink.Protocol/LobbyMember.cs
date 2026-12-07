using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class LobbyMember : IEquatable<LobbyMember>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? RsiHandle__BackingField;

	[CompilerGenerated]
	private readonly string? DisplayName__BackingField;

	[CompilerGenerated]
	private readonly bool MayPublish__BackingField;

	[CompilerGenerated]
	private readonly bool IsLead__BackingField;

	[CompilerGenerated]
	private readonly bool HeldByEvent__BackingField;

	[CompilerGenerated]
	private readonly string? Colour__BackingField;

	[CompilerGenerated]
	private readonly MarkerShape? Shape__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LobbyMember);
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

	public string? RsiHandle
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

	public string? DisplayName
	{
		[CompilerGenerated]
		get
		{
			return DisplayName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DisplayName__BackingField = value;
		}
	}

	public bool MayPublish
	{
		[CompilerGenerated]
		get
		{
			return MayPublish__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MayPublish__BackingField = value;
		}
	}

	public bool IsLead
	{
		[CompilerGenerated]
		get
		{
			return IsLead__BackingField;
		}
		[CompilerGenerated]
		init
		{
			IsLead__BackingField = value;
		}
	}

	public bool HeldByEvent
	{
		[CompilerGenerated]
		get
		{
			return HeldByEvent__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HeldByEvent__BackingField = value;
		}
	}

	public string? Colour
	{
		[CompilerGenerated]
		get
		{
			return Colour__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Colour__BackingField = value;
		}
	}

	public MarkerShape? Shape
	{
		[CompilerGenerated]
		get
		{
			return Shape__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Shape__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LobbyMember");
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
		builder.Append(", DisplayName = ");
		builder.Append((object?)DisplayName);
		builder.Append(", MayPublish = ");
		builder.Append(MayPublish.ToString());
		builder.Append(", IsLead = ");
		builder.Append(IsLead.ToString());
		builder.Append(", HeldByEvent = ");
		builder.Append(HeldByEvent.ToString());
		builder.Append(", Colour = ");
		builder.Append((object?)Colour);
		builder.Append(", Shape = ");
		builder.Append(Shape.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LobbyMember? left, LobbyMember? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LobbyMember? left, LobbyMember? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RsiHandle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DisplayName__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(MayPublish__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(IsLead__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(HeldByEvent__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Colour__BackingField)) * -1521134295 + EqualityComparer<MarkerShape?>.Default.GetHashCode(Shape__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LobbyMember);
	}

	[CompilerGenerated]
	public bool Equals(LobbyMember? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(RsiHandle__BackingField, other.RsiHandle__BackingField) && EqualityComparer<string>.Default.Equals(DisplayName__BackingField, other.DisplayName__BackingField) && EqualityComparer<bool>.Default.Equals(MayPublish__BackingField, other.MayPublish__BackingField) && EqualityComparer<bool>.Default.Equals(IsLead__BackingField, other.IsLead__BackingField) && EqualityComparer<bool>.Default.Equals(HeldByEvent__BackingField, other.HeldByEvent__BackingField) && EqualityComparer<string>.Default.Equals(Colour__BackingField, other.Colour__BackingField))
			{
				return EqualityComparer<MarkerShape?>.Default.Equals(Shape__BackingField, other.Shape__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private LobbyMember(LobbyMember original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		RsiHandle__BackingField = original.RsiHandle__BackingField;
		DisplayName__BackingField = original.DisplayName__BackingField;
		MayPublish__BackingField = original.MayPublish__BackingField;
		IsLead__BackingField = original.IsLead__BackingField;
		HeldByEvent__BackingField = original.HeldByEvent__BackingField;
		Colour__BackingField = original.Colour__BackingField;
		Shape__BackingField = original.Shape__BackingField;
	}

	public LobbyMember()
	{
	}
}
