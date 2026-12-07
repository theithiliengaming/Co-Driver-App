using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MapPointSummary : IEquatable<MapPointSummary>
{
	[CompilerGenerated]
	private readonly string Id__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string Type__BackingField;

	[CompilerGenerated]
	private readonly bool IsGate__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapPointSummary);
		}
	}

	public required string Id
	{
		[CompilerGenerated]
		get
		{
			return Id__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Id__BackingField = value;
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

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return Type__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Type__BackingField = value;
		}
	}

	public bool IsGate
	{
		[CompilerGenerated]
		get
		{
			return IsGate__BackingField;
		}
		[CompilerGenerated]
		init
		{
			IsGate__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapPointSummary");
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
		builder.Append("Id = ");
		builder.Append((object?)Id);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Type = ");
		builder.Append((object?)Type);
		builder.Append(", IsGate = ");
		builder.Append(IsGate.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapPointSummary? left, MapPointSummary? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapPointSummary? left, MapPointSummary? right)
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
		return (((EqualityComparer<System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(IsGate__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapPointSummary);
	}

	[CompilerGenerated]
	public bool Equals(MapPointSummary? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Type__BackingField, other.Type__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(IsGate__BackingField, other.IsGate__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MapPointSummary(MapPointSummary original)
	{
		Id__BackingField = original.Id__BackingField;
		Name__BackingField = original.Name__BackingField;
		Type__BackingField = original.Type__BackingField;
		IsGate__BackingField = original.IsGate__BackingField;
	}

	public MapPointSummary()
	{
		Name__BackingField = "";
		Type__BackingField = "";
	}
}
