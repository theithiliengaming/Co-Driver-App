using System;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Capture;

public sealed record SessionRequest
{
	public required string RunsRoot { get; init; }

	public MissDecodePolicy MissDecodes { get; init; }

	public ContainerIndex? Containers { get; init; }

	public ICoordinateCrossCheck? CrossCheck { get; init; }

	public CapturePlayRequest? PlayBoxes { get; init; }

	public int RateHz { get; init; } = 30;

	public Action<StartStep>? Progress { get; init; }

	public ITimeSource Time { get; init; } = SystemTimeSource.Instance;
}
