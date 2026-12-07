using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class LobbyDescriptor : IEquatable<LobbyDescriptor>
{
	[CompilerGenerated]
	private readonly string PartitionId__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly bool PublishConsent__BackingField;

	private readonly IReadOnlyList<LobbyMember>? _members;

	private readonly IReadOnlyList<MapSummary>? _maps;

	[CompilerGenerated]
	private readonly LobbyLiveView LiveView__BackingField;

	[CompilerGenerated]
	private readonly bool CollectRuns__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LobbyDescriptor);
		}
	}

	public required string PartitionId
	{
		[CompilerGenerated]
		get
		{
			return PartitionId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PartitionId__BackingField = value;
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

	public bool PublishConsent
	{
		[CompilerGenerated]
		get
		{
			return PublishConsent__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PublishConsent__BackingField = value;
		}
	}

	public IReadOnlyList<LobbyMember> Members
	{
		get
		{
			return _members ?? Array.Empty<LobbyMember>();
		}
		init
		{
			_members = value;
		}
	}

	public IReadOnlyList<MapSummary> Maps
	{
		get
		{
			return _maps ?? Array.Empty<MapSummary>();
		}
		init
		{
			_maps = value;
		}
	}

	public LobbyLiveView LiveView
	{
		[CompilerGenerated]
		get
		{
			return LiveView__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LiveView__BackingField = value;
		}
	}

	public bool CollectRuns
	{
		[CompilerGenerated]
		get
		{
			return CollectRuns__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CollectRuns__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LobbyDescriptor");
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
		builder.Append("PartitionId = ");
		builder.Append((object?)PartitionId);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", PublishConsent = ");
		builder.Append(PublishConsent.ToString());
		builder.Append(", Members = ");
		builder.Append(Members);
		builder.Append(", Maps = ");
		builder.Append(Maps);
		builder.Append(", LiveView = ");
		builder.Append(LiveView.ToString());
		builder.Append(", CollectRuns = ");
		builder.Append(CollectRuns.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LobbyDescriptor? left, LobbyDescriptor? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LobbyDescriptor? left, LobbyDescriptor? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(PartitionId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(PublishConsent__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<LobbyMember>>.Default.GetHashCode(_members)) * -1521134295 + EqualityComparer<IReadOnlyList<MapSummary>>.Default.GetHashCode(_maps)) * -1521134295 + EqualityComparer<LobbyLiveView>.Default.GetHashCode(LiveView__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(CollectRuns__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LobbyDescriptor);
	}

	[CompilerGenerated]
	public bool Equals(LobbyDescriptor? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(PartitionId__BackingField, other.PartitionId__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<bool>.Default.Equals(PublishConsent__BackingField, other.PublishConsent__BackingField) && EqualityComparer<IReadOnlyList<LobbyMember>>.Default.Equals(_members, other._members) && EqualityComparer<IReadOnlyList<MapSummary>>.Default.Equals(_maps, other._maps) && EqualityComparer<LobbyLiveView>.Default.Equals(LiveView__BackingField, other.LiveView__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(CollectRuns__BackingField, other.CollectRuns__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private LobbyDescriptor(LobbyDescriptor original)
	{
		PartitionId__BackingField = original.PartitionId__BackingField;
		Name__BackingField = original.Name__BackingField;
		PublishConsent__BackingField = original.PublishConsent__BackingField;
		_members = original._members;
		_maps = original._maps;
		LiveView__BackingField = original.LiveView__BackingField;
		CollectRuns__BackingField = original.CollectRuns__BackingField;
	}

	public LobbyDescriptor()
	{
	}
}
