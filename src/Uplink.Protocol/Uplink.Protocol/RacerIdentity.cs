using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RacerIdentity : IEquatable<RacerIdentity>
{
	[CompilerGenerated]
	private readonly string? RsiHandle__BackingField;

	[CompilerGenerated]
	private readonly string? ProfileId__BackingField;

	[CompilerGenerated]
	private readonly IdentityOrigin Origin__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RacerIdentity);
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

	public string? ProfileId
	{
		[CompilerGenerated]
		get
		{
			return ProfileId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ProfileId__BackingField = value;
		}
	}

	public required IdentityOrigin Origin
	{
		[CompilerGenerated]
		get
		{
			return Origin__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Origin__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RacerIdentity");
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
		builder.Append("RsiHandle = ");
		builder.Append((object?)RsiHandle);
		builder.Append(", ProfileId = ");
		builder.Append((object?)ProfileId);
		builder.Append(", Origin = ");
		builder.Append(Origin.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RacerIdentity? left, RacerIdentity? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RacerIdentity? left, RacerIdentity? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RsiHandle__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ProfileId__BackingField)) * -1521134295 + EqualityComparer<IdentityOrigin>.Default.GetHashCode(Origin__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RacerIdentity);
	}

	[CompilerGenerated]
	public bool Equals(RacerIdentity? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RsiHandle__BackingField, other.RsiHandle__BackingField) && EqualityComparer<string>.Default.Equals(ProfileId__BackingField, other.ProfileId__BackingField))
			{
				return EqualityComparer<IdentityOrigin>.Default.Equals(Origin__BackingField, other.Origin__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RacerIdentity(RacerIdentity original)
	{
		RsiHandle__BackingField = original.RsiHandle__BackingField;
		ProfileId__BackingField = original.ProfileId__BackingField;
		Origin__BackingField = original.Origin__BackingField;
	}

	public RacerIdentity()
	{
	}
}
