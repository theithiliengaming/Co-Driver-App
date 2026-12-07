using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class DecodeAgreement
{
	public readonly record struct Verdict(bool Checked, double DisagreementMetres)
	{
		public bool Suspect
		{
			get
			{
				if (Checked)
				{
					return DisagreementMetres > 500.0;
				}
				return false;
			}
		}
	}

	public static Verdict Check(PositionSample sample, ContainerFrame frame)
	{
		Vec3? global = sample.Global;
		if (global.HasValue)
		{
			Vec3 valueOrDefault = global.GetValueOrDefault();
			global = sample.Local;
			if (global.HasValue)
			{
				Vec3 valueOrDefault2 = global.GetValueOrDefault();
				if (sample.Flags.HasFlag(SampleFlags.LayoutUnresolved))
				{
					return default;
				}
				if (sample.Flags.HasFlag(SampleFlags.NoContainer))
				{
					return default;
				}
				string containerClassification = sample.ContainerClassification;
				if (containerClassification != null && containerClassification.Length > 0 && !string.Equals(containerClassification, frame.Classification, StringComparison.Ordinal))
				{
					return default;
				}
				double disagreementMetres = Vec.Distance(frame.GlobalToLocal(valueOrDefault, sample.TimestampUtc), valueOrDefault2) * 1000.0;
				return new Verdict(Checked: true, disagreementMetres);
			}
		}
		return default;
	}
}
