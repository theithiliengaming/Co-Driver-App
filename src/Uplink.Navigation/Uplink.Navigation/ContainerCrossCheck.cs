using System;
using System.Collections.Generic;
using Uplink.Contracts;

namespace Uplink.Navigation;

public sealed class ContainerCrossCheck : ICoordinateCrossCheck
{
	private readonly Func<string, ContainerFrame?> _frames;

	public ContainerCrossCheck(Func<string, ContainerFrame?> frames)
	{
		_frames = frames;
	}

	public ContainerCrossCheck(IReadOnlyDictionary<string, ContainerFrame> frames)
		: this((string c) => (!frames.TryGetValue(c, out ContainerFrame value)) ? null : value)
	{
	}

	public bool Disagrees(PositionSample sample)
	{
		string containerClassification = sample.ContainerClassification;
		if (containerClassification == null || containerClassification.Length <= 0)
		{
			return false;
		}
		ContainerFrame containerFrame = _frames(containerClassification);
		if (containerFrame == null)
		{
			return false;
		}
		return DecodeAgreement.Check(sample, containerFrame).Suspect;
	}
}
