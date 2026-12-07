using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Panel;

public sealed class LibraryMap(MapDefinition Map, MapSource Source, string Lobby, string Revision) : IEquatable<LibraryMap>
{
	[CompilerGenerated]
	private readonly MapDefinition Map__BackingField = Map;

	[CompilerGenerated]
	private readonly MapSource Source__BackingField = Source;

	[CompilerGenerated]
	private readonly string Lobby__BackingField = Lobby;

	[CompilerGenerated]
	private readonly string Revision__BackingField = Revision;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LibraryMap);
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

	public MapSource Source
	{
		[CompilerGenerated]
		get
		{
			return Source__BackingField;
		}
	}

	public string Lobby
	{
		[CompilerGenerated]
		get
		{
			return Lobby__BackingField;
		}
	}

	public string Revision
	{
		[CompilerGenerated]
		get
		{
			return Revision__BackingField;
		}
	}

	public bool IsEditable => Source == MapSource.Local;

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LibraryMap");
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
		builder.Append(", Source = ");
		builder.Append(Source.ToString());
		builder.Append(", Lobby = ");
		builder.Append((object?)Lobby);
		builder.Append(", Revision = ");
		builder.Append((object?)Revision);
		builder.Append(", IsEditable = ");
		builder.Append(IsEditable.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LibraryMap? left, LibraryMap? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LibraryMap? left, LibraryMap? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<MapDefinition>.Default.GetHashCode(Map__BackingField)) * -1521134295 + EqualityComparer<MapSource>.Default.GetHashCode(Source__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lobby__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Revision__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LibraryMap);
	}

	[CompilerGenerated]
	public bool Equals(LibraryMap? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<MapDefinition>.Default.Equals(Map__BackingField, other.Map__BackingField) && EqualityComparer<MapSource>.Default.Equals(Source__BackingField, other.Source__BackingField) && EqualityComparer<string>.Default.Equals(Lobby__BackingField, other.Lobby__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Revision__BackingField, other.Revision__BackingField);
			}
			return false;
		}
		return true;
	}
}
