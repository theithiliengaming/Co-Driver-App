namespace Uplink.Contracts;

internal sealed class MapDefinitionDto
{
	public int? FormatVersion { get; set; }

	public string? Kind { get; set; }

	public string? Id { get; set; }

	public string? Name { get; set; }

	public string? Location { get; set; }

	public MapFrameDto? Frame { get; set; }

	public MapCentreDto? Centre { get; set; }

	public MapRangeDto? Range { get; set; }

	public MapGridDto? Grid { get; set; }

	public MapBoundaryDto? Boundary { get; set; }

	public MapModelDto[]? Models { get; set; }

	public MapPointDto[]? Points { get; set; }
}
