using System;

namespace Uplink.Navigation;

public sealed record NavPoint
{
	public required string Id { get; init; }

	public required string Name { get; init; }

	public string Comment { get; init; } = "";

	public NavPointKind Kind { get; init; }

	public NavFrame Frame { get; init; }

	public string Container { get; init; } = "";

	public double X { get; init; }

	public double Y { get; init; }

	public double Z { get; init; }

	public double Latitude { get; init; }

	public double Longitude { get; init; }

	public double Height { get; init; }

	public DateTime SavedUtc { get; init; }

	public string Session { get; init; } = "";

	public bool Shown { get; init; } = true;
}
