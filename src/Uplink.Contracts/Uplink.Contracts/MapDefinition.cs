using System;
using System.Text.Json.Serialization;

namespace Uplink.Contracts;

public sealed record MapDefinition
{
	public int FormatVersion { get; init; } = 1;

	public MapKind Kind { get; init; }

	public required Guid Id { get; init; }

	public required string Name { get; init; }

	public required string Location { get; init; }

	public required MapFrame Frame { get; init; }

	public required double[] CentreKm { get; init; }

	public required double RangeKm { get; init; }

	public MapGrid? Grid { get; init; }

	public MapBoundary? Boundary { get; init; }

	public required MapModel[] Models { get; init; }

	public MapPoint[] Points { get; init; } = Array.Empty<MapPoint>();

	[JsonIgnore]
	public string Directory { get; init; } = "";
}
