using System;
using Uplink.Capture;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Panel;

public sealed class LivePublisher : IRecorderObserver
{
	private readonly Func<string?> _container;

	private PositionSample? _previous;

	private readonly Func<string> _uuid;

	public Action<PositionUpdate> Sink { get; set; }

	public bool Enabled { get; set; }

	public CoordinateSet Set { get; }

	public Func<ClockQuality> Clock { get; set; } = () => ClockQuality.Unsynchronised;

	/// <summary>Fills in a local position worked out from the global one when the reading had none (and says so).</summary>
	public Func<PositionSample, (PositionSample Sample, bool Inferred)>? Enrich { get; set; }

	public long Published { get; private set; }

	public long Withheld { get; private set; }

	public LivePublisher(Action<PositionUpdate> sink, Func<string?> container, Func<string> uuid)
	{
		Sink = sink;
		_container = container;
		_uuid = uuid;
	}

	public void Sample(PositionSample sample, bool accepted)
	{
		bool inferred = false;
		if (Enrich != null && Set == CoordinateSet.Local && !sample.Local.HasValue)
		{
			try { (sample, inferred) = Enrich(sample); }
			catch (Exception ex) when (ex is InvalidOperationException or ArgumentException) { inferred = false; }
		}
		PositionSample previous = _previous;
		if ((sample.Flags & (SampleFlags.LayoutUnresolved | SampleFlags.CoordinatesDisagree)) == 0)
		{
			_previous = sample;
		}
		if (!Enabled)
		{
			return;
		}
		Vec3? vec = ((Set == CoordinateSet.Local) ? sample.Local : sample.Global);
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			if ((sample.Flags & (SampleFlags.LayoutUnresolved | SampleFlags.CoordinatesDisagree)) != 0)
			{
				Withheld++;
				return;
			}
			Sink(new PositionUpdate
			{
				Uuid = _uuid(),
				TUtcMicros = ProtocolTime.ToMicros(sample.TimestampUtc),
				Set = Set,
				X = valueOrDefault.X,
				Y = valueOrDefault.Y,
				Z = valueOrDefault.Z,
				Pitch = sample.Pitch,
				Yaw = sample.Yaw,
				Roll = sample.Roll,
				SpeedMps = SpeedBetween(previous, sample),
				// A worked-out position is on the body it was worked out for (the zone read may be a ship or nothing).
				Container = inferred && !string.IsNullOrEmpty(sample.ContainerClassification) ? sample.ContainerClassification : _container(),
				Clock = Clock(),
				Replayed = false
			});
			Published++;
		}
	}

	public void Notice(RecorderNotice kind, string message)
	{
	}

	public void Timing(string report)
	{
	}

	private double? SpeedBetween(PositionSample? previous, PositionSample current)
	{
		if ((object)previous == null)
		{
			return null;
		}
		Vec3? vec = ((Set == CoordinateSet.Local) ? previous.Local : previous.Global);
		Vec3? vec2 = ((Set == CoordinateSet.Local) ? current.Local : current.Global);
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			if (vec2.HasValue)
			{
				Vec3 valueOrDefault2 = vec2.GetValueOrDefault();
				double totalSeconds = (current.TimestampUtc - previous.TimestampUtc).TotalSeconds;
				if (totalSeconds <= 0.0)
				{
					return null;
				}
				return Math.Sqrt((valueOrDefault2.X - valueOrDefault.X) * (valueOrDefault2.X - valueOrDefault.X) + (valueOrDefault2.Y - valueOrDefault.Y) * (valueOrDefault2.Y - valueOrDefault.Y) + (valueOrDefault2.Z - valueOrDefault.Z) * (valueOrDefault2.Z - valueOrDefault.Z)) * 1000.0 / totalSeconds;
			}
		}
		return null;
	}
}
