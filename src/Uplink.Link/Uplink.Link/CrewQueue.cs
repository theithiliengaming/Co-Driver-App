using System;
using Microsoft.Extensions.Logging;
using Uplink.Protocol;

namespace Uplink.Link;

public sealed class CrewQueue : DurableQueue<CrewEvent>
{
	public CrewQueue(string? path, ILogger? logger = null)
		: base(path, ProtocolJsonContext.Default.CrewEventArray, (Func<CrewEvent, string>)((CrewEvent e) => e.Id), logger)
	{
	}
}
