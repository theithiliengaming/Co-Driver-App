using System;
using System.Collections.Generic;
using Uplink.Contracts;

namespace Uplink.Navigation;

public sealed class LiveAlignment
{
	private sealed class Body
	{
		private readonly ContainerFrame _stored;

		private readonly ContainerAlignment.Observation[] _window = new ContainerAlignment.Observation[900];

		private int _next;

		private int _held;

		private int _sinceResolve = 30;

		private ContainerFrame? _solved;

		public ContainerFrame? Solved => _solved;

		public Body(ContainerFrame stored)
		{
			_stored = stored;
		}

		public void Add(ContainerAlignment.Observation o)
		{
			_window[_next] = o;
			_next = (_next + 1) % 900;
			if (_held < 900)
			{
				_held++;
			}
			if (++_sinceResolve >= 30)
			{
				_sinceResolve = 0;
				Resolve();
			}
		}

		public DecodeAgreement.Verdict Grade(PositionSample sample, ContainerFrame fallback)
		{
			return DecodeAgreement.Check(sample, _solved ?? fallback);
		}

		public AlignmentReport Report()
		{
			return ContainerAlignment.Measure(Snapshot(), _stored);
		}

		private void Resolve()
		{
			if (_held >= 90)
			{
				AlignmentReport alignmentReport = ContainerAlignment.Measure(Snapshot(), _stored);
				_solved = ((alignmentReport.Samples >= 90 && alignmentReport.CentreSpreadMetres < 40.0) ? _stored.WithCentre(alignmentReport.CentreKm) : null);
			}
		}

		private List<ContainerAlignment.Observation> Snapshot()
		{
			List<ContainerAlignment.Observation> list = new List<ContainerAlignment.Observation>(_held);
			int num = ((_held >= 900) ? _next : 0);
			for (int i = 0; i < _held; i++)
			{
				list.Add(_window[(num + i) % 900]);
			}
			return list;
		}
	}

	private readonly Func<string, ContainerFrame?> _frames;

	private readonly Dictionary<string, Body> _bodies = new Dictionary<string, Body>(StringComparer.Ordinal);

	public int Graded { get; private set; }

	public int Suspect { get; private set; }

	public LiveAlignment(Func<string, ContainerFrame?> frames)
	{
		_frames = frames;
	}

	public LiveAlignment(IReadOnlyDictionary<string, ContainerFrame> frames)
		: this((string c) => (!frames.TryGetValue(c, out ContainerFrame value)) ? null : value)
	{
	}

	public DecodeAgreement.Verdict Observe(PositionSample sample)
	{
		string containerClassification = sample.ContainerClassification;
		if (containerClassification == null || containerClassification.Length <= 0)
		{
			return default;
		}
		ContainerFrame containerFrame = _frames(containerClassification);
		if (containerFrame == null)
		{
			return default;
		}
		if (!ContainerAlignment.CanUse(sample, containerFrame))
		{
			return default;
		}
		Vec3 value = sample.Global.Value;
		Vec3 value2 = sample.Local.Value;
		if (!_bodies.TryGetValue(containerClassification, out Body value3))
		{
			value3 = (_bodies[containerClassification] = new Body(containerFrame));
		}
		DecodeAgreement.Verdict result = value3.Grade(sample, containerFrame);
		if (result.Checked)
		{
			Graded++;
			if (result.Suspect)
			{
				Suspect++;
			}
		}
		value3.Add(new ContainerAlignment.Observation(sample.TimestampUtc, value, value2));
		return result;
	}

	public ContainerFrame Best(ContainerFrame stored)
	{
		if (_bodies.TryGetValue(stored.Classification, out Body value))
		{
			ContainerFrame solved = value.Solved;
			if (solved != null)
			{
				return solved;
			}
		}
		return stored;
	}

	public IEnumerable<KeyValuePair<string, AlignmentReport>> All()
	{
		foreach (var (key, body2) in _bodies)
		{
			yield return new KeyValuePair<string, AlignmentReport>(key, body2.Report());
		}
	}
}
