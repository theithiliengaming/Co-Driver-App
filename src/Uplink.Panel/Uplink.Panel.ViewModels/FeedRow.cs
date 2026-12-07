using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class FeedRow(string At, string Text, bool FromOrganisers) : IEquatable<FeedRow>
{
	[CompilerGenerated]
	private readonly string At__BackingField = At;

	[CompilerGenerated]
	private readonly string Text__BackingField = Text;

	[CompilerGenerated]
	private readonly bool FromOrganisers__BackingField = FromOrganisers;

	[CompilerGenerated]
	private readonly DateTime AtUtc__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(FeedRow);
		}
	}

	public string At
	{
		[CompilerGenerated]
		get
		{
			return At__BackingField;
		}
		[CompilerGenerated]
		init
		{
			At__BackingField = value;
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

	public bool FromOrganisers
	{
		[CompilerGenerated]
		get
		{
			return FromOrganisers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FromOrganisers__BackingField = value;
		}
	}

	public DateTime AtUtc
	{
		[CompilerGenerated]
		get
		{
			return AtUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AtUtc__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FeedRow");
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
		builder.Append("At = ");
		builder.Append((object?)At);
		builder.Append(", Text = ");
		builder.Append((object?)Text);
		builder.Append(", FromOrganisers = ");
		builder.Append(FromOrganisers.ToString());
		builder.Append(", AtUtc = ");
		builder.Append(AtUtc.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FeedRow? left, FeedRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(FeedRow? left, FeedRow? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(At__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(FromOrganisers__BackingField)) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(AtUtc__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as FeedRow);
	}

	[CompilerGenerated]
	public bool Equals(FeedRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(At__BackingField, other.At__BackingField) && EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField) && EqualityComparer<bool>.Default.Equals(FromOrganisers__BackingField, other.FromOrganisers__BackingField))
			{
				return EqualityComparer<DateTime>.Default.Equals(AtUtc__BackingField, other.AtUtc__BackingField);
			}
			return false;
		}
		return true;
	}
}
