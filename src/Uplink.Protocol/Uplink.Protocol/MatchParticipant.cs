using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MatchParticipant : IEquatable<MatchParticipant>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? Name__BackingField;

	[CompilerGenerated]
	private readonly long StoredSamples__BackingField;

	[CompilerGenerated]
	private readonly CollectionState? Collection__BackingField;

	[CompilerGenerated]
	private readonly string? CollectionNote__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MatchParticipant);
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

	public string? Name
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

	public long StoredSamples
	{
		[CompilerGenerated]
		get
		{
			return StoredSamples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StoredSamples__BackingField = value;
		}
	}

	public CollectionState? Collection
	{
		[CompilerGenerated]
		get
		{
			return Collection__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Collection__BackingField = value;
		}
	}

	public string? CollectionNote
	{
		[CompilerGenerated]
		get
		{
			return CollectionNote__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CollectionNote__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchParticipant");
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
		builder.Append(", StoredSamples = ");
		builder.Append(StoredSamples.ToString());
		builder.Append(", Collection = ");
		builder.Append(Collection.ToString());
		builder.Append(", CollectionNote = ");
		builder.Append((object?)CollectionNote);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MatchParticipant? left, MatchParticipant? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MatchParticipant? left, MatchParticipant? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(StoredSamples__BackingField)) * -1521134295 + EqualityComparer<CollectionState?>.Default.GetHashCode(Collection__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CollectionNote__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MatchParticipant);
	}

	[CompilerGenerated]
	public bool Equals(MatchParticipant? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<long>.Default.Equals(StoredSamples__BackingField, other.StoredSamples__BackingField) && EqualityComparer<CollectionState?>.Default.Equals(Collection__BackingField, other.Collection__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(CollectionNote__BackingField, other.CollectionNote__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MatchParticipant(MatchParticipant original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Name__BackingField = original.Name__BackingField;
		StoredSamples__BackingField = original.StoredSamples__BackingField;
		Collection__BackingField = original.Collection__BackingField;
		CollectionNote__BackingField = original.CollectionNote__BackingField;
	}

	public MatchParticipant()
	{
	}
}
