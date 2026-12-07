using System.Collections.Generic;

namespace Uplink.Protocol;

public sealed record RunCatalogue
{
	public required string Uuid { get; init; }

	public required IReadOnlyList<RunSummary> Runs { get; init; }

	public long SentUtcMicros { get; init; }
}
