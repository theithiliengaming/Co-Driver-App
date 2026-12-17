using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Uplink.Contracts;

namespace Uplink.Panel;

public sealed class SoloRace
{
	public static readonly TimeSpan AfterFinish = TimeSpan.FromSeconds(5L);

	private readonly Action<string> _note;

	private readonly object _gate = new object();

	private DateTime? _startUtc;

	private TimeSpan _countdown;

	private SoloRaceFinish? _finish;

	private PositionSample? _previous;

	private GateCrossing? _crossing;

	private bool _stopped;

	private DateTime _stoppedUtc;

	public DateTime? StartUtc
	{
		get
		{
			lock (_gate)
			{
				return _startUtc;
			}
		}
	}

	public bool IsActive
	{
		get
		{
			lock (_gate)
			{
				DateTime? startUtc = _startUtc;
				return startUtc.HasValue;
			}
		}
	}

	/// <summary>When the finish gate was crossed, or null.</summary>
	public DateTime? FinishUtc
	{
		get { lock (_gate) return _crossing?.Utc; }
	}

	/// <summary>Stopped by hand (or before the finish).</summary>
	public bool Stopped
	{
		get { lock (_gate) return _stopped; }
	}

	public SoloRace(Action<string> note)
	{
		_note = note;
	}

	public void Begin(DateTime nowUtc, TimeSpan countdown, SoloRaceFinish? finish)
	{
		DateTime utc;
		lock (_gate)
		{
			_countdown = ((countdown < TimeSpan.Zero) ? TimeSpan.Zero : countdown);
			_startUtc = (utc = nowUtc + _countdown);
			_finish = finish;
			_previous = null;
			_crossing = null;
			_stopped = false;
		}
		string value = (((object)finish == null) ? "none" : (finish.Gate.Id + " on " + finish.MapName));
		Action<string> note = _note;
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(31, 3, invariantCulture);
		handler.AppendLiteral("race countdown=");
		handler.AppendFormatted(_countdown.TotalSeconds, "0");
		handler.AppendLiteral("s start=");
		handler.AppendFormatted(Stamp(utc));
		handler.AppendLiteral(" finish=");
		handler.AppendFormatted(value);
		note(string.Create(invariantCulture, ref handler));
	}

	public void Stop(DateTime nowUtc)
	{
		string obj = null;
		lock (_gate)
		{
			DateTime? startUtc = _startUtc;
			if (!startUtc.HasValue)
			{
				goto IL_0045;
			}
			DateTime valueOrDefault = startUtc.GetValueOrDefault();
			if (_stopped)
			{
				goto IL_0045;
			}
			GateCrossing? crossing = _crossing;
			if (crossing.HasValue)
			{
				goto IL_0045;
			}
			_stopped = true;
			_stoppedUtc = nowUtc;
			string value = (((object)_finish == null) ? "none" : "not crossed");
			string text;
			if (!(nowUtc < valueOrDefault))
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(28, 3, invariantCulture);
				handler.AppendLiteral("race stopped=");
				handler.AppendFormatted(Stamp(nowUtc));
				handler.AppendLiteral(" time=");
				handler.AppendFormatted((nowUtc - valueOrDefault).TotalSeconds, "0.000");
				handler.AppendLiteral("s finish=");
				handler.AppendFormatted(value);
				text = string.Create(invariantCulture, ref handler);
			}
			else
			{
				text = "race stopped=" + Stamp(nowUtc) + " before the start";
			}
			obj = text;
			goto end_IL_000b;
			IL_0045:
			_stopped = true;
			return;
			end_IL_000b:;
		}
		_note(obj);
	}

	public void Observe(PositionSample sample)
	{
		string text = null;
		lock (_gate)
		{
			DateTime? startUtc = _startUtc;
			if (!startUtc.HasValue)
			{
				return;
			}
			DateTime valueOrDefault = startUtc.GetValueOrDefault();
			if (_stopped)
			{
				return;
			}
			GateCrossing? crossing = _crossing;
			if (crossing.HasValue)
			{
				return;
			}
			SoloRaceFinish finish = _finish;
			if ((object)finish == null)
			{
				return;
			}
			Vec3? local = sample.Local;
			if (!local.HasValue)
			{
				goto IL_0093;
			}
			Vec3 valueOrDefault2 = local.GetValueOrDefault();
			if ((sample.Flags & SampleFlags.CoordinatesDisagree) != 0 || !string.Equals(sample.ContainerClassification, finish.Container, StringComparison.Ordinal))
			{
				goto IL_0093;
			}
			PositionSample previous = _previous;
			if ((object)previous != null)
			{
				local = previous.Local;
				if (local.HasValue)
				{
					Vec3 valueOrDefault3 = local.GetValueOrDefault();
					crossing = finish.Gate.Crossed(valueOrDefault3, previous.TimestampUtc, valueOrDefault2, sample.TimestampUtc);
					if (crossing.HasValue)
					{
						GateCrossing valueOrDefault4 = crossing.GetValueOrDefault();
						if (valueOrDefault4.Utc >= valueOrDefault)
						{
							_crossing = valueOrDefault4;
							IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
							DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(39, 5, invariantCulture);
							handler.AppendLiteral("race finish=");
							handler.AppendFormatted(Stamp(valueOrDefault4.Utc));
							handler.AppendLiteral(" time=");
							handler.AppendFormatted((valueOrDefault4.Utc - valueOrDefault).TotalSeconds, "0.000");
							handler.AppendLiteral("s ");
							handler.AppendLiteral("gate=");
							handler.AppendFormatted(finish.Gate.Id);
							handler.AppendLiteral(" across=");
							handler.AppendFormatted(valueOrDefault4.AcrossM, "0.00");
							handler.AppendLiteral("m up=");
							handler.AppendFormatted(valueOrDefault4.UpM, "0.00");
							handler.AppendLiteral("m");
							text = string.Create(invariantCulture, ref handler);
						}
					}
				}
			}
			_previous = sample;
			goto end_IL_000b;
			IL_0093:
			_previous = null;
			return;
			end_IL_000b:;
		}
		if (text != null)
		{
			_note(text);
		}
	}

	public bool WantsStop(DateTime nowUtc)
	{
		lock (_gate)
		{
			int result;
			if (!_stopped)
			{
				GateCrossing? crossing = _crossing;
				if (crossing.HasValue)
				{
					result = ((nowUtc >= crossing.GetValueOrDefault().Utc + AfterFinish) ? 1 : 0);
					goto IL_004b;
				}
			}
			result = 0;
			goto IL_004b;
			IL_004b:
			return (byte)result != 0;
		}
	}

	public RaceReadout Describe(DateTime nowUtc)
	{
		lock (_gate)
		{
			DateTime? startUtc = _startUtc;
			if (startUtc.HasValue)
			{
				DateTime valueOrDefault = startUtc.GetValueOrDefault();
				GateCrossing? crossing = _crossing;
				if (crossing.HasValue)
				{
					GateCrossing valueOrDefault2 = crossing.GetValueOrDefault();
					return new RaceReadout("FINISHED · " + _finish.Gate.Name, Elapsed(valueOrDefault2.Utc - valueOrDefault, exact: true), Urgent: false);
				}
				if (_stopped)
				{
					if (_stoppedUtc < valueOrDefault)
					{
						return new RaceReadout("RACE · stopped before the start", "", Urgent: false);
					}
					return new RaceReadout(((object)_finish == null) ? "RACE · stopped" : "RACE · stopped before the finish", Elapsed(_stoppedUtc - valueOrDefault, exact: true), Urgent: false);
				}
				if (nowUtc < valueOrDefault)
				{
					TimeSpan timeSpan = valueOrDefault - nowUtc;
					return new RaceReadout("RACE · start in", Countdown(timeSpan), timeSpan <= TimeSpan.FromSeconds(3L));
				}
				SoloRaceFinish finish = _finish;
				return new RaceReadout(((object)finish != null) ? ("RACE · finish " + finish.Gate.Name) : "RACE · no finish - stop it yourself", Elapsed(nowUtc - valueOrDefault, exact: false), Urgent: false);
			}
			return new RaceReadout("", "", Urgent: false);
		}
	}

	public static string Countdown(TimeSpan left)
	{
		if (left < TimeSpan.Zero)
		{
			left = TimeSpan.Zero;
		}
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 1, invariantCulture);
		handler.AppendLiteral("-");
		handler.AppendFormatted(left.TotalSeconds, "0.0");
		handler.AppendLiteral(" s");
		return string.Create(invariantCulture, ref handler);
	}

	public static string Elapsed(TimeSpan t, bool exact)
	{
		int num = (int)t.TotalMinutes;
		double value = t.TotalSeconds - (double)(num * 60);
		IFormatProvider invariantCulture;
		if (!exact)
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
			handler.AppendFormatted(num);
			handler.AppendLiteral(":");
			handler.AppendFormatted(value, "00.0");
			return string.Create(provider, ref handler);
		}
		invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider2 = invariantCulture;
		DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
		handler2.AppendFormatted(num);
		handler2.AppendLiteral(":");
		handler2.AppendFormatted(value, "00.000");
		return string.Create(provider2, ref handler2);
	}

	private static string Stamp(DateTime utc)
	{
		return utc.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
	}
}
