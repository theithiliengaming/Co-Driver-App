using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class FlowReport : IEquatable<FlowReport>
{
	[CompilerGenerated]
	private readonly bool Usable__BackingField;

	[CompilerGenerated]
	private readonly EventFlow? Flow__BackingField;

	private readonly IReadOnlyList<string>? _horizonStates;

	private readonly IReadOnlyList<string>? _problems;

	private readonly IReadOnlyDictionary<string, string>? _matches;

	private static readonly Dictionary<string, string> Empty = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(FlowReport);
		}
	}

	public required bool Usable
	{
		[CompilerGenerated]
		get
		{
			return Usable__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Usable__BackingField = value;
		}
	}

	public EventFlow? Flow
	{
		[CompilerGenerated]
		get
		{
			return Flow__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Flow__BackingField = value;
		}
	}

	public IReadOnlyList<string> HorizonStates
	{
		get
		{
			return _horizonStates ?? Array.Empty<string>();
		}
		init
		{
			_horizonStates = value;
		}
	}

	public IReadOnlyList<string> Problems
	{
		get
		{
			return _problems ?? Array.Empty<string>();
		}
		init
		{
			_problems = value;
		}
	}

	public IReadOnlyDictionary<string, string> Matches
	{
		get
		{
			return _matches ?? Empty;
		}
		init
		{
			_matches = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FlowReport");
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
		builder.Append("Usable = ");
		builder.Append(Usable.ToString());
		builder.Append(", Flow = ");
		builder.Append(Flow);
		builder.Append(", HorizonStates = ");
		builder.Append(HorizonStates);
		builder.Append(", Problems = ");
		builder.Append(Problems);
		builder.Append(", Matches = ");
		builder.Append(Matches);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FlowReport? left, FlowReport? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(FlowReport? left, FlowReport? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Usable__BackingField)) * -1521134295 + EqualityComparer<EventFlow>.Default.GetHashCode(Flow__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_horizonStates)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_problems)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, string>>.Default.GetHashCode(_matches);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as FlowReport);
	}

	[CompilerGenerated]
	public bool Equals(FlowReport? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(Usable__BackingField, other.Usable__BackingField) && EqualityComparer<EventFlow>.Default.Equals(Flow__BackingField, other.Flow__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_horizonStates, other._horizonStates) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_problems, other._problems))
			{
				return EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(_matches, other._matches);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private FlowReport(FlowReport original)
	{
		Usable__BackingField = original.Usable__BackingField;
		Flow__BackingField = original.Flow__BackingField;
		_horizonStates = original._horizonStates;
		_problems = original._problems;
		_matches = original._matches;
	}

	public FlowReport()
	{
	}
}
