using System;
using System.Collections.Generic;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Protocol;

namespace Uplink.Panel;

public sealed class RallyGates(Action<RallyArrival> arrived)
{
	private readonly object _gate = new object();

	private RallyCourse? _course;

	private string? _crossedFor;

	private readonly HashSet<string> _crossed = new HashSet<string>(StringComparer.Ordinal);

	private PositionSample? _previous;

	public void Arm(RallyCourse? course)
	{
		lock (_gate)
		{
			if (!(course?.Key == _course?.Key))
			{
				_course = course;
				_previous = null;
				if ((object)course != null && course.Key != _crossedFor)
				{
					_crossed.Clear();
					_crossedFor = course.Key;
				}
			}
		}
	}

	public void Observe(PositionSample sample)
	{
		List<RallyArrival> list = new List<RallyArrival>();
		lock (_gate)
		{
			RallyCourse course = _course;
			if ((object)course == null)
			{
				return;
			}
			Vec3? local = sample.Local;
			if (!local.HasValue)
			{
				goto IL_0062;
			}
			Vec3 valueOrDefault = local.GetValueOrDefault();
			if ((sample.Flags & SampleFlags.CoordinatesDisagree) != 0 || !string.Equals(sample.ContainerClassification, course.Container, StringComparison.Ordinal))
			{
				goto IL_0062;
			}
			PositionSample previous = _previous;
			if ((object)previous != null)
			{
				local = previous.Local;
				if (local.HasValue)
				{
					Vec3 valueOrDefault2 = local.GetValueOrDefault();
					foreach (GateGeometry gate in course.Gates)
					{
						if (_crossed.Contains(gate.Id))
						{
							continue;
						}
						GateCrossing? gateCrossing = gate.Crossed(valueOrDefault2, previous.TimestampUtc, valueOrDefault, sample.TimestampUtc);
						if (gateCrossing.HasValue)
						{
							GateCrossing valueOrDefault3 = gateCrossing.GetValueOrDefault();
							if (!(valueOrDefault3.Utc < course.StartsUtc))
							{
								_crossed.Add(gate.Id);
								list.Add(ArrivalAt(course, gate, valueOrDefault3, valueOrDefault2, previous.TimestampUtc, valueOrDefault, sample.TimestampUtc));
							}
						}
					}
				}
			}
			_previous = sample;
			goto end_IL_000f;
			IL_0062:
			_previous = null;
			return;
			end_IL_000f:;
		}
		foreach (RallyArrival item in list)
		{
			arrived(item);
		}
	}

	private static RallyArrival ArrivalAt(RallyCourse course, GateGeometry gate, GateCrossing crossing, Vec3 before, DateTime beforeUtc, Vec3 here, DateTime hereUtc)
	{
		double totalSeconds = (hereUtc - beforeUtc).TotalSeconds;
		double k = ((totalSeconds > 0.0) ? ((crossing.Utc - beforeUtc).TotalSeconds / totalSeconds) : 0.0);
		Vec3 vec = Vec.Add(before, Vec.Scale(Vec.Sub(here, before), k));
		return new RallyArrival
		{
			Id = "pf-" + Guid.NewGuid().ToString("N"),
			RaceId = course.RaceId,
			PlaceId = gate.Id,
			Session = course.Session,
			TUtcMicros = ProtocolTime.ToMicros(crossing.Utc),
			P = new _003C_003Ez__ReadOnlyArray<double>(new double[3] { vec.X, vec.Y, vec.Z }),
			SpeedMps = ((totalSeconds > 0.0) ? new double?(Vec.Distance(before, here) * 1000.0 / totalSeconds) : ((double?)null))
		};
	}
}
