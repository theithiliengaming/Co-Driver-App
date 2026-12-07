namespace Uplink.Contracts;

internal sealed class MapPointDto
{
	public string? Id { get; set; }

	public string? Name { get; set; }

	public string? Type { get; set; }

	public string? Mode { get; set; }

	public string? Show { get; set; }

	public double[]? LocalKm { get; set; }

	public MapGateDto? Gate { get; set; }

	public MapAreaDto? Area { get; set; }
}
