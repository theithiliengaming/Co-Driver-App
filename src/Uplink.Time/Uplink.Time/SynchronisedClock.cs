using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Uplink.Protocol;

namespace Uplink.Time;

public sealed class SynchronisedClock : ITimeSource, IDisposable
{
	private readonly ClockOptions _options;

	private readonly INtpQuery _query;

	private readonly Stopwatch _monotonic = Stopwatch.StartNew();

	private readonly object _gate = new object();

	private CancellationTokenSource? _cts;

	private Task? _loop;

	private DateTime _anchorUtc;

	private TimeSpan _anchorElapsed;

	private bool _anchored;

	private ClockStatus _status;

	public DateTime UtcNow
	{
		get
		{
			lock (_gate)
			{
				if (!_anchored)
				{
					return DateTime.UtcNow;
				}
				return _anchorUtc + (_monotonic.Elapsed - _anchorElapsed);
			}
		}
	}

	public ClockStatus Status
	{
		get
		{
			lock (_gate)
			{
				return _status;
			}
		}
	}

	public ClockQuality Quality => Status.Quality;

	public long UncertaintyMicros => Status.UncertaintyMicros;

	public string Detail => Status.ToString();

	public event Action<ClockStatus>? StatusChanged;

	public SynchronisedClock(ClockOptions options, INtpQuery? query = null)
	{
		_options = options;
		_query = query ?? new UdpNtpQuery();
		_status = ClockStatus.Never(options.Server);
	}

	public async Task<bool> SyncAsync(CancellationToken token = default(CancellationToken))
	{
		if (!_options.Enabled)
		{
			SynchronisedClock synchronisedClock = this;
			ClockStatus clockStatus = _status with { Health = ClockHealth.Unsynchronised, LastError = "disabled in settings" };
			synchronisedClock.Publish(clockStatus);
			return false;
		}
		NtpSample? best = null;
		string lastError = null;
		for (int i = 0; i < Math.Max(1, _options.SamplesPerSync); i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			NtpSample? ntpSample = await _query.QueryAsync(_options.Server, _options.Timeout, token).ConfigureAwait(continueOnCapturedContext: false);
			if (!ntpSample.HasValue)
			{
				lastError = _query.LastError ?? "no response";
				if (best.HasValue)
				{
					break;
				}
			}
			else if (ntpSample.Value.RoundTripDelay > _options.MaxAcceptableDelay)
			{
				lastError = $"round trip {ntpSample.Value.RoundTripDelay.TotalMilliseconds:0} ms exceeds the limit";
			}
			else if (!best.HasValue || ntpSample.Value.RoundTripDelay < best.Value.RoundTripDelay)
			{
				best = ntpSample;
			}
		}
		if (!best.HasValue)
		{
			lock (_gate)
			{
				ClockHealth health = (_anchored ? ClockHealth.Stale : ClockHealth.Unsynchronised);
				SynchronisedClock synchronisedClock2 = this;
				ClockStatus clockStatus2 = _status with { Health = health, LastError = lastError ?? "no usable sample" };
				synchronisedClock2._status = clockStatus2;
			}
			StatusChanged?.Invoke(Status);
			return false;
		}
		return Apply(best.Value);
	}

	private bool Apply(NtpSample sample)
	{
		ClockStatus status;
		bool result;
		lock (_gate)
		{
			TimeSpan offset = sample.Offset;
			if (!_anchored)
			{
				goto IL_00de;
			}
			DateTime dateTime = _anchorUtc + (_monotonic.Elapsed - _anchorElapsed);
			TimeSpan timeSpan = DateTime.UtcNow + offset - dateTime;
			if (!(timeSpan.Duration() > _options.MaxCorrectionStep))
			{
				goto IL_00de;
			}
			ClockStatus clockStatus = _status with { Health = ClockHealth.Stale, LastError = $"rejected a {timeSpan.TotalMilliseconds:0} ms correction as implausible" };
			_status = clockStatus;
			status = _status;
			result = false;
			goto end_IL_0009;
			IL_00de:
			_anchorElapsed = _monotonic.Elapsed;
			_anchorUtc = DateTime.UtcNow + offset;
			_anchored = true;
			_status = new ClockStatus
			{
				Health = ClockHealth.Synchronised,
				Offset = offset,
				RoundTripDelay = sample.RoundTripDelay,
				LastSyncUtc = _anchorUtc,
				Server = _options.Server,
				LastError = null
			};
			status = _status;
			result = true;
			end_IL_0009:;
		}
		StatusChanged?.Invoke(status);
		return result;
	}

	public void Start()
	{
		lock (_gate)
		{
			if (_loop == null)
			{
				_cts = new CancellationTokenSource();
				_loop = Task.Run(() => LoopAsync(_cts.Token));
			}
		}
	}

	public void Stop()
	{
		Task loop;
		lock (_gate)
		{
			if (_loop == null)
			{
				return;
			}
			_cts.Cancel();
			loop = _loop;
			_loop = null;
		}
		try
		{
			loop.Wait(TimeSpan.FromSeconds(2L));
		}
		catch (AggregateException)
		{
		}
		lock (_gate)
		{
			_cts?.Dispose();
			_cts = null;
		}
	}

	private async Task LoopAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				await Task.Delay((await SyncAsync(token).ConfigureAwait(continueOnCapturedContext: false)) ? _options.ResyncInterval : _options.RetryInterval, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
				try
				{
					await Task.Delay(TimeSpan.FromSeconds(30L), token).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					break;
				}
			}
		}
	}

	private void Publish(ClockStatus status)
	{
		lock (_gate)
		{
			_status = status;
		}
		StatusChanged?.Invoke(status);
	}

	public void Dispose()
	{
		Stop();
	}
}
