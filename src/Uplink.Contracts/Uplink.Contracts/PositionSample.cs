using System;

namespace Uplink.Contracts;

public sealed record PositionSample
{
	public required DateTime TimestampUtc { get; init; }

	public Vec3? Global { get; init; }

	public Vec3? Local { get; init; }

	public int? ContainerDepth { get; init; }

	public string? ContainerClassification { get; init; }

	public int? ContainerId { get; init; }

	public string? ContainerName { get; init; }

	public double? Pitch { get; init; }

	public double? Yaw { get; init; }

	public double? Roll { get; init; }

	public double? Fov { get; init; }

	public double? Focal { get; init; }

	public double? FStop { get; init; }

	public SampleFlags Flags { get; init; }

	public bool HasPosition
	{
		get
		{
			if (!Global.HasValue)
			{
				return Local.HasValue;
			}
			return true;
		}
	}
}
