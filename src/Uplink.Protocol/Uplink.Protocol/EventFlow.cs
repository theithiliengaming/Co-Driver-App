using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class EventFlow : IEquatable<EventFlow>
{
	[CompilerGenerated]
	private readonly string Name__BackingField;

	private readonly IReadOnlyList<EventState>? _states;

	[CompilerGenerated]
	private Dictionary<string, EventState> ByName__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(EventFlow);
		}
	}

	public string Name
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

	public IReadOnlyList<EventState> States
	{
		get
		{
			return _states ?? Array.Empty<EventState>();
		}
		init
		{
			_states = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EventFlow");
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
		builder.Append("Name = ");
		builder.Append((object?)Name);
		builder.Append(", States = ");
		builder.Append(States);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EventFlow? left, EventFlow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(EventFlow? left, EventFlow? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<EventState>>.Default.GetHashCode(_states)) * -1521134295 + EqualityComparer<Dictionary<string, EventState>>.Default.GetHashCode(ByName__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as EventFlow);
	}

	[CompilerGenerated]
	public bool Equals(EventFlow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<IReadOnlyList<EventState>>.Default.Equals(_states, other._states))
			{
				return EqualityComparer<Dictionary<string, EventState>>.Default.Equals(ByName__BackingField, other.ByName__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private EventFlow(EventFlow original)
	{
		Name__BackingField = original.Name__BackingField;
		_states = original._states;
		ByName__BackingField = original.ByName__BackingField;
	}

	public EventFlow()
	{
		Name__BackingField = "";
	}
}
