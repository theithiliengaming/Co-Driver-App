using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RacerInfo : IEquatable<RacerInfo>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly bool Enabled__BackingField;

	[CompilerGenerated]
	private readonly string? RsiHandle__BackingField;

	[CompilerGenerated]
	private readonly IdentityOrigin IdentityOrigin__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RacerInfo);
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

	public required string Name
	{
		[CompilerGenerated]
		get
		{
			return Name__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Name__BackingField = value;
		}
	}

	public required bool Enabled
	{
		[CompilerGenerated]
		get
		{
			return Enabled__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Enabled__BackingField = value;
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

	public IdentityOrigin IdentityOrigin
	{
		[CompilerGenerated]
		get
		{
			return IdentityOrigin__BackingField;
		}
		[CompilerGenerated]
		init
		{
			IdentityOrigin__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RacerInfo");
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
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Enabled = ");
		builder.Append(Enabled.ToString());
		builder.Append(", RsiHandle = ");
		builder.Append((object?)RsiHandle);
		builder.Append(", IdentityOrigin = ");
		builder.Append(IdentityOrigin.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RacerInfo? left, RacerInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RacerInfo? left, RacerInfo? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Enabled__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RsiHandle__BackingField)) * -1521134295 + EqualityComparer<IdentityOrigin>.Default.GetHashCode(IdentityOrigin__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RacerInfo);
	}

	[CompilerGenerated]
	public bool Equals(RacerInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<bool>.Default.Equals(Enabled__BackingField, other.Enabled__BackingField) && EqualityComparer<string>.Default.Equals(RsiHandle__BackingField, other.RsiHandle__BackingField))
			{
				return EqualityComparer<IdentityOrigin>.Default.Equals(IdentityOrigin__BackingField, other.IdentityOrigin__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RacerInfo(RacerInfo original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Name__BackingField = original.Name__BackingField;
		Enabled__BackingField = original.Enabled__BackingField;
		RsiHandle__BackingField = original.RsiHandle__BackingField;
		IdentityOrigin__BackingField = original.IdentityOrigin__BackingField;
	}

	public RacerInfo()
	{
	}
}
