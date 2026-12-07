namespace Uplink.Contracts;

internal sealed class MapModelDto
{
	public string? File { get; set; }

	public string[]? Meshes { get; set; }

	public double[]? PositionKm { get; set; }

	public double? ScaleKmPerUnit { get; set; }

	public MapRotationDto? Rotation { get; set; }
}
