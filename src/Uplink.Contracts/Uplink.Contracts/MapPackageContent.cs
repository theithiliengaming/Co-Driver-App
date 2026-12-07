using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapPackageContent(MapDefinition Map, byte[] MapJson, IReadOnlyDictionary<string, byte[]> Files) : IEquatable<MapPackageContent>
{
	[CompilerGenerated]
	private readonly MapDefinition Map__BackingField = Map;

	[CompilerGenerated]
	private readonly byte[] MapJson__BackingField = MapJson;

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<string, byte[]> Files__BackingField = Files;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapPackageContent);
		}
	}

	public MapDefinition Map
	{
		[CompilerGenerated]
		get
		{
			return Map__BackingField;
		}
	}

	public byte[] MapJson
	{
		[CompilerGenerated]
		get
		{
			return MapJson__BackingField;
		}
	}

	public IReadOnlyDictionary<string, byte[]> Files
	{
		[CompilerGenerated]
		get
		{
			return Files__BackingField;
		}
	}

	public string Revision => MapPackage.RevisionOf(MapJson, Files);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapPackageContent");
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
		builder.Append("Map = ");
		builder.Append(Map);
		builder.Append(", MapJson = ");
		builder.Append(MapJson);
		builder.Append(", Files = ");
		builder.Append(Files);
		builder.Append(", Revision = ");
		builder.Append((object?)Revision);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapPackageContent? left, MapPackageContent? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapPackageContent? left, MapPackageContent? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<MapDefinition>.Default.GetHashCode(Map__BackingField)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(MapJson__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, byte[]>>.Default.GetHashCode(Files__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapPackageContent);
	}

	[CompilerGenerated]
	public bool Equals(MapPackageContent? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<MapDefinition>.Default.Equals(Map__BackingField, other.Map__BackingField) && EqualityComparer<byte[]>.Default.Equals(MapJson__BackingField, other.MapJson__BackingField))
			{
				return EqualityComparer<IReadOnlyDictionary<string, byte[]>>.Default.Equals(Files__BackingField, other.Files__BackingField);
			}
			return false;
		}
		return true;
	}
}
