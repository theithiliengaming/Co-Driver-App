using System;
using System.Threading;
using System.Threading.Tasks;

namespace Uplink.Time;

public interface INtpQuery
{
	string? LastError { get; }

	Task<NtpSample?> QueryAsync(string server, TimeSpan timeout, CancellationToken token);
}
