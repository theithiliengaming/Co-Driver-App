using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Uplink.Time;

public sealed class UdpNtpQuery : INtpQuery
{
	public string? LastError { get; private set; }

	public async Task<NtpSample?> QueryAsync(string server, TimeSpan timeout, CancellationToken token)
	{
		LastError = null;
		try
		{
			IPAddress[] array = await Dns.GetHostAddressesAsync(server, token).ConfigureAwait(continueOnCapturedContext: false);
			if (array.Length == 0)
			{
				LastError = server + " did not resolve";
				return null;
			}
			using Socket socket = new Socket(array[0].AddressFamily, SocketType.Dgram, ProtocolType.Udp);
			IPEndPoint remoteEP = new IPEndPoint(array[0], 123);
			byte[] request = new byte[48];
			byte[] response = new byte[48];
			using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(token);
			linked.CancelAfter(timeout);
			await socket.ConnectAsync(remoteEP, linked.Token).ConfigureAwait(continueOnCapturedContext: false);
			DateTime utcNow = DateTime.UtcNow;
			NtpPacket.WriteRequest(request, utcNow);
			await socket.SendAsync(request, SocketFlags.None, linked.Token).ConfigureAwait(continueOnCapturedContext: false);
			int length = await socket.ReceiveAsync(response, SocketFlags.None, linked.Token).ConfigureAwait(continueOnCapturedContext: false);
			DateTime utcNow2 = DateTime.UtcNow;
			if (!NtpPacket.TryRead(response.AsSpan(0, length), request, utcNow2, out NtpSample sample, out string error))
			{
				LastError = error;
				return null;
			}
			return sample;
		}
		catch (OperationCanceledException) when (!token.IsCancellationRequested)
		{
			LastError = $"no reply within {timeout.TotalMilliseconds:0} ms";
			return null;
		}
		catch (SocketException ex2)
		{
			LastError = ex2.Message;
			return null;
		}
	}
}
