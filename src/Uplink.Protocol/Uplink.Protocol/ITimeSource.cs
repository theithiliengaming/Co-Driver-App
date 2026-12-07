using System;

namespace Uplink.Protocol;

public interface ITimeSource
{
	DateTime UtcNow { get; }

	string Detail { get; }
}
