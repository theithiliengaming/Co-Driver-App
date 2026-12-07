using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CoreMapList : IEquatable<CoreMapList>
{
	private readonly IReadOnlyList<MapSummary>? _maps;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CoreMapList);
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CoreMapList");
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
		builder.Append("Maps = ");
		builder.Append(Maps);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CoreMapList? left, CoreMapList? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CoreMapList? left, CoreMapList? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IReadOnlyList<MapSummary>>.Default.GetHashCode(_maps);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CoreMapList);
	}

	[CompilerGenerated]
	public bool Equals(CoreMapList? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<IReadOnlyList<MapSummary>>.Default.Equals(_maps, other._maps);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CoreMapList(CoreMapList original)
	{
		_maps = original._maps;
	}

	public CoreMapList()
	{
	}
}
