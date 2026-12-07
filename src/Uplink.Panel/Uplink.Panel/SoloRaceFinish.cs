using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Contracts;

namespace Uplink.Panel;

public sealed class SoloRaceFinish(GateGeometry Gate, string Container, string MapName) : IEquatable<SoloRaceFinish>
{
	[CompilerGenerated]
	private readonly GateGeometry Gate__BackingField = Gate;

	[CompilerGenerated]
	private readonly string Container__BackingField = Container;

	[CompilerGenerated]
	private readonly string MapName__BackingField = MapName;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SoloRaceFinish);
		}
	}

	public GateGeometry Gate
	{
		[CompilerGenerated]
		get
		{
			return Gate__BackingField;
		}
	}

	public string Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
	}

	public string MapName
	{
		[CompilerGenerated]
		get
		{
			return MapName__BackingField;
		}
	}

	public static IReadOnlyList<MapPoint> Gates(MapDefinition? map)
	{
		List<MapPoint> list = new List<MapPoint>();
		list.AddRange((map?.Points ?? Array.Empty<MapPoint>()).Where((MapPoint p) => (object)p.Gate != null && !MapPoints.IsHidden(p)));
		return new _003C_003Ez__ReadOnlyList<MapPoint>(list);
	}

	public static SoloRaceFinish? From(IReadOnlyList<MapDefinition> maps, string mapId, string finishId)
	{
		if (finishId.Length == 0)
		{
			return null;
		}
		MapDefinition map = NavigationMaps.Choose(maps, null, mapId).Map;
		MapPoint mapPoint = map?.Points.FirstOrDefault((MapPoint p) => p.Id == finishId);
		if ((object)mapPoint != null)
		{
			GateGeometry gateGeometry = GateGeometry.From(mapPoint);
			if (gateGeometry != null)
			{
				return new SoloRaceFinish(gateGeometry, map.Frame.Container, map.Name);
			}
		}
		return null;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SoloRaceFinish");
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
		builder.Append("Gate = ");
		builder.Append(Gate);
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", MapName = ");
		builder.Append((object?)MapName);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SoloRaceFinish? left, SoloRaceFinish? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SoloRaceFinish? left, SoloRaceFinish? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<GateGeometry>.Default.GetHashCode(Gate__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MapName__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SoloRaceFinish);
	}

	[CompilerGenerated]
	public bool Equals(SoloRaceFinish? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<GateGeometry>.Default.Equals(Gate__BackingField, other.Gate__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(MapName__BackingField, other.MapName__BackingField);
			}
			return false;
		}
		return true;
	}
}
