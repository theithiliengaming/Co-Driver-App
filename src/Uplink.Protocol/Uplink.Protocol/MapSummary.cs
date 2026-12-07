using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MapSummary : IEquatable<MapSummary>
{
	[CompilerGenerated]
	private readonly Guid Id__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string Location__BackingField;

	[CompilerGenerated]
	private readonly double RangeKm__BackingField;

	private readonly IReadOnlyList<MapPointSummary>? _points;

	[CompilerGenerated]
	private readonly string Kind__BackingField;

	[CompilerGenerated]
	private readonly string Revision__BackingField;

	[CompilerGenerated]
	private readonly long Bytes__BackingField;

	[CompilerGenerated]
	private readonly string SharedBy__BackingField;

	[CompilerGenerated]
	private readonly string SharedByName__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapSummary);
		}
	}

	public required Guid Id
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

	public required string Location
	{
		[CompilerGenerated]
		get
		{
			return Location__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Location__BackingField = value;
		}
	}

	public double RangeKm
	{
		[CompilerGenerated]
		get
		{
			return RangeKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RangeKm__BackingField = value;
		}
	}

	public IReadOnlyList<MapPointSummary> Points
	{
		get
		{
			return _points ?? Array.Empty<MapPointSummary>();
		}
		init
		{
			_points = value;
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

	public string Revision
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

	public long Bytes
	{
		[CompilerGenerated]
		get
		{
			return Bytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Bytes__BackingField = value;
		}
	}

	public string SharedBy
	{
		[CompilerGenerated]
		get
		{
			return SharedBy__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SharedBy__BackingField = value;
		}
	}

	public string SharedByName
	{
		[CompilerGenerated]
		get
		{
			return SharedByName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SharedByName__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapSummary");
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
		builder.Append(", Location = ");
		builder.Append((object?)Location);
		builder.Append(", RangeKm = ");
		builder.Append(RangeKm.ToString());
		builder.Append(", Points = ");
		builder.Append(Points);
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", Revision = ");
		builder.Append((object?)Revision);
		builder.Append(", Bytes = ");
		builder.Append(Bytes.ToString());
		builder.Append(", SharedBy = ");
		builder.Append((object?)SharedBy);
		builder.Append(", SharedByName = ");
		builder.Append((object?)SharedByName);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapSummary? left, MapSummary? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapSummary? left, MapSummary? right)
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
		return (((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Location__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RangeKm__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<MapPointSummary>>.Default.GetHashCode(_points)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Bytes__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(SharedBy__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(SharedByName__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapSummary);
	}

	[CompilerGenerated]
	public bool Equals(MapSummary? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Guid>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Location__BackingField, other.Location__BackingField) && EqualityComparer<double>.Default.Equals(RangeKm__BackingField, other.RangeKm__BackingField) && EqualityComparer<IReadOnlyList<MapPointSummary>>.Default.Equals(_points, other._points) && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<string>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<long>.Default.Equals(Bytes__BackingField, other.Bytes__BackingField) && EqualityComparer<string>.Default.Equals(SharedBy__BackingField, other.SharedBy__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(SharedByName__BackingField, other.SharedByName__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MapSummary(MapSummary original)
	{
		Id__BackingField = original.Id__BackingField;
		Name__BackingField = original.Name__BackingField;
		Location__BackingField = original.Location__BackingField;
		RangeKm__BackingField = original.RangeKm__BackingField;
		_points = original._points;
		Kind__BackingField = original.Kind__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		Bytes__BackingField = original.Bytes__BackingField;
		SharedBy__BackingField = original.SharedBy__BackingField;
		SharedByName__BackingField = original.SharedByName__BackingField;
	}

	public MapSummary()
	{
		Kind__BackingField = "";
		Revision__BackingField = "";
		SharedBy__BackingField = "";
		SharedByName__BackingField = "";
	}
}
