namespace Uplink.Panel;

public readonly record struct KeyVerdict(bool WantEngine, bool WantOutputs, string? Refusal);
