using System;
using Microsoft.Extensions.Logging;
using Uplink.Protocol;

namespace Uplink.Link;

public sealed class ArrivalQueue : DurableQueue<RallyArrival>
{
	public ArrivalQueue(string? path, ILogger? logger = null)
		: base(path, ProtocolJsonContext.Default.RallyArrivalArray, (Func<RallyArrival, string>)((RallyArrival a) => a.Id), logger)
	{
	}
}
