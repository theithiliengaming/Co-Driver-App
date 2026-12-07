using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class EventState : IEquatable<EventState>
{
	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly RacePhase Phase__BackingField;

	[CompilerGenerated]
	private readonly string Text__BackingField;

	private readonly IReadOnlyList<string>? _to;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(EventState);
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

	public required RacePhase Phase
	{
		[CompilerGenerated]
		get
		{
			return Phase__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Phase__BackingField = value;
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

	public IReadOnlyList<string> To
	{
		get
		{
			return _to ?? Array.Empty<string>();
		}
		init
		{
			_to = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EventState");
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
		builder.Append(", Phase = ");
		builder.Append(Phase.ToString());
		builder.Append(", Text = ");
		builder.Append((object?)Text);
		builder.Append(", To = ");
		builder.Append(To);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EventState? left, EventState? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(EventState? left, EventState? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<RacePhase>.Default.GetHashCode(Phase__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_to);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as EventState);
	}

	[CompilerGenerated]
	public bool Equals(EventState? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<RacePhase>.Default.Equals(Phase__BackingField, other.Phase__BackingField) && EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(_to, other._to);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private EventState(EventState original)
	{
		Name__BackingField = original.Name__BackingField;
		Phase__BackingField = original.Phase__BackingField;
		Text__BackingField = original.Text__BackingField;
		_to = original._to;
	}

	public EventState()
	{
		Text__BackingField = "";
	}
}
