using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapFrame : IEquatable<MapFrame>
{
	[CompilerGenerated]
	private readonly string Container__BackingField;

	[CompilerGenerated]
	private readonly int ContainerId__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapFrame);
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

	public int ContainerId
	{
		[CompilerGenerated]
		get
		{
			return ContainerId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ContainerId__BackingField = value;
		}
	}

	public MapFrame(string Container, int ContainerId)
	{
		this.Container__BackingField = Container;
		this.ContainerId__BackingField = ContainerId;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapFrame");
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
		builder.Append("Container = ");
		builder.Append((object?)Container);
		builder.Append(", ContainerId = ");
		builder.Append(ContainerId.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapFrame? left, MapFrame? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapFrame? left, MapFrame? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ContainerId__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapFrame);
	}

	[CompilerGenerated]
	public bool Equals(MapFrame? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(ContainerId__BackingField, other.ContainerId__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapFrame(MapFrame original)
	{
		Container__BackingField = original.Container__BackingField;
		ContainerId__BackingField = original.ContainerId__BackingField;
	}
}
