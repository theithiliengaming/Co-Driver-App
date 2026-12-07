using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RallyRequests : IEquatable<RallyRequests>
{
	[CompilerGenerated]
	private readonly long Revision__BackingField;

	private readonly IReadOnlyList<RallyRequest>? _requests;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RallyRequests);
		}
	}

	public long Revision
	{
		[CompilerGenerated]
		get
		{
			return Revision__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Revision__BackingField = value;
		}
	}

	public IReadOnlyList<RallyRequest> Requests
	{
		get
		{
			return _requests ?? Array.Empty<RallyRequest>();
		}
		init
		{
			_requests = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RallyRequests");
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
		builder.Append("Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", Requests = ");
		builder.Append(Requests);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RallyRequests? left, RallyRequests? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RallyRequests? left, RallyRequests? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<RallyRequest>>.Default.GetHashCode(_requests);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RallyRequests);
	}

	[CompilerGenerated]
	public bool Equals(RallyRequests? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(Revision__BackingField, other.Revision__BackingField))
			{
				return EqualityComparer<IReadOnlyList<RallyRequest>>.Default.Equals(_requests, other._requests);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RallyRequests(RallyRequests original)
	{
		Revision__BackingField = original.Revision__BackingField;
		_requests = original._requests;
	}

	public RallyRequests()
	{
	}
}
