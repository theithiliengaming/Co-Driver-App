using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.ViewHost;

public sealed class MapIndexEntry : IEquatable<MapIndexEntry>
{
	[CompilerGenerated]
	private readonly Guid Id__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string Kind__BackingField;

	[CompilerGenerated]
	private readonly string Container__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapIndexEntry);
		}
	}

	public Guid Id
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

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Kind__BackingField = value;
		}
	}

	public string Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Container__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapIndexEntry");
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
		builder.Append(Id.ToString());
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapIndexEntry? left, MapIndexEntry? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapIndexEntry? left, MapIndexEntry? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapIndexEntry);
	}

	[CompilerGenerated]
	public bool Equals(MapIndexEntry? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Guid>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapIndexEntry(MapIndexEntry original)
	{
		Id__BackingField = original.Id__BackingField;
		Name__BackingField = original.Name__BackingField;
		Kind__BackingField = original.Kind__BackingField;
		Container__BackingField = original.Container__BackingField;
	}

	public MapIndexEntry()
	{
		Name__BackingField = "";
		Kind__BackingField = "";
		Container__BackingField = "";
	}
}
