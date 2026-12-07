using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CoreMetricsReading : IEquatable<CoreMetricsReading>
{
	[CompilerGenerated]
	private readonly double UptimeSeconds__BackingField;

	[CompilerGenerated]
	private readonly long Positions__BackingField;

	[CompilerGenerated]
	private readonly long BackfilledSamples__BackingField;

	[CompilerGenerated]
	private readonly long Statuses__BackingField;

	[CompilerGenerated]
	private readonly long Hellos__BackingField;

	[CompilerGenerated]
	private readonly long ReadyConfirmations__BackingField;

	[CompilerGenerated]
	private readonly long OperatorCommands__BackingField;

	[CompilerGenerated]
	private readonly long BadPayloads__BackingField;

	[CompilerGenerated]
	private readonly long SamplesQueued__BackingField;

	[CompilerGenerated]
	private readonly long SamplesStored__BackingField;

	[CompilerGenerated]
	private readonly int PendingSamples__BackingField;

	[CompilerGenerated]
	private readonly long Flushes__BackingField;

	[CompilerGenerated]
	private readonly double StoreMillis__BackingField;

	[CompilerGenerated]
	private readonly long BiggestFlush__BackingField;

	[CompilerGenerated]
	private readonly long StoreRetries__BackingField;

	[CompilerGenerated]
	private readonly long SamplesDropped__BackingField;

	[CompilerGenerated]
	private readonly long KeyVerifications__BackingField;

	[CompilerGenerated]
	private readonly long StatePublications__BackingField;

	[CompilerGenerated]
	private readonly long StateBytes__BackingField;

	[CompilerGenerated]
	private readonly long FrameTicks__BackingField;

	[CompilerGenerated]
	private readonly long FramesPublished__BackingField;

	[CompilerGenerated]
	private readonly long FrameBytes__BackingField;

	[CompilerGenerated]
	private readonly double FrameMillis__BackingField;

	[CompilerGenerated]
	private readonly double SlowestFrameMillis__BackingField;

	[CompilerGenerated]
	private readonly double CpuSeconds__BackingField;

	[CompilerGenerated]
	private readonly long WorkingSetBytes__BackingField;

	[CompilerGenerated]
	private readonly long ManagedBytes__BackingField;

	[CompilerGenerated]
	private readonly int Gen0__BackingField;

	[CompilerGenerated]
	private readonly int Gen1__BackingField;

	[CompilerGenerated]
	private readonly int Gen2__BackingField;

	[CompilerGenerated]
	private readonly int ConnectedRacers__BackingField;

	[CompilerGenerated]
	private readonly int WatchedPartitions__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CoreMetricsReading);
		}
	}

	public double UptimeSeconds
	{
		[CompilerGenerated]
		get
		{
			return UptimeSeconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			UptimeSeconds__BackingField = value;
		}
	}

	public long Positions
	{
		[CompilerGenerated]
		get
		{
			return Positions__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Positions__BackingField = value;
		}
	}

	public long BackfilledSamples
	{
		[CompilerGenerated]
		get
		{
			return BackfilledSamples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BackfilledSamples__BackingField = value;
		}
	}

	public long Statuses
	{
		[CompilerGenerated]
		get
		{
			return Statuses__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Statuses__BackingField = value;
		}
	}

	public long Hellos
	{
		[CompilerGenerated]
		get
		{
			return Hellos__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Hellos__BackingField = value;
		}
	}

	public long ReadyConfirmations
	{
		[CompilerGenerated]
		get
		{
			return ReadyConfirmations__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ReadyConfirmations__BackingField = value;
		}
	}

	public long OperatorCommands
	{
		[CompilerGenerated]
		get
		{
			return OperatorCommands__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OperatorCommands__BackingField = value;
		}
	}

	public long BadPayloads
	{
		[CompilerGenerated]
		get
		{
			return BadPayloads__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BadPayloads__BackingField = value;
		}
	}

	public long SamplesQueued
	{
		[CompilerGenerated]
		get
		{
			return SamplesQueued__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SamplesQueued__BackingField = value;
		}
	}

	public long SamplesStored
	{
		[CompilerGenerated]
		get
		{
			return SamplesStored__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SamplesStored__BackingField = value;
		}
	}

	public int PendingSamples
	{
		[CompilerGenerated]
		get
		{
			return PendingSamples__BackingField;
		}
		[CompilerGenerated]
		init
		{
			PendingSamples__BackingField = value;
		}
	}

	public long Flushes
	{
		[CompilerGenerated]
		get
		{
			return Flushes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Flushes__BackingField = value;
		}
	}

	public double StoreMillis
	{
		[CompilerGenerated]
		get
		{
			return StoreMillis__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StoreMillis__BackingField = value;
		}
	}

	public long BiggestFlush
	{
		[CompilerGenerated]
		get
		{
			return BiggestFlush__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BiggestFlush__BackingField = value;
		}
	}

	public long StoreRetries
	{
		[CompilerGenerated]
		get
		{
			return StoreRetries__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StoreRetries__BackingField = value;
		}
	}

	public long SamplesDropped
	{
		[CompilerGenerated]
		get
		{
			return SamplesDropped__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SamplesDropped__BackingField = value;
		}
	}

	public long KeyVerifications
	{
		[CompilerGenerated]
		get
		{
			return KeyVerifications__BackingField;
		}
		[CompilerGenerated]
		init
		{
			KeyVerifications__BackingField = value;
		}
	}

	public long StatePublications
	{
		[CompilerGenerated]
		get
		{
			return StatePublications__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StatePublications__BackingField = value;
		}
	}

	public long StateBytes
	{
		[CompilerGenerated]
		get
		{
			return StateBytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			StateBytes__BackingField = value;
		}
	}

	public long FrameTicks
	{
		[CompilerGenerated]
		get
		{
			return FrameTicks__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FrameTicks__BackingField = value;
		}
	}

	public long FramesPublished
	{
		[CompilerGenerated]
		get
		{
			return FramesPublished__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FramesPublished__BackingField = value;
		}
	}

	public long FrameBytes
	{
		[CompilerGenerated]
		get
		{
			return FrameBytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FrameBytes__BackingField = value;
		}
	}

	public double FrameMillis
	{
		[CompilerGenerated]
		get
		{
			return FrameMillis__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FrameMillis__BackingField = value;
		}
	}

	public double SlowestFrameMillis
	{
		[CompilerGenerated]
		get
		{
			return SlowestFrameMillis__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SlowestFrameMillis__BackingField = value;
		}
	}

	public double CpuSeconds
	{
		[CompilerGenerated]
		get
		{
			return CpuSeconds__BackingField;
		}
		[CompilerGenerated]
		init
		{
			CpuSeconds__BackingField = value;
		}
	}

	public long WorkingSetBytes
	{
		[CompilerGenerated]
		get
		{
			return WorkingSetBytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			WorkingSetBytes__BackingField = value;
		}
	}

	public long ManagedBytes
	{
		[CompilerGenerated]
		get
		{
			return ManagedBytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ManagedBytes__BackingField = value;
		}
	}

	public int Gen0
	{
		[CompilerGenerated]
		get
		{
			return Gen0__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Gen0__BackingField = value;
		}
	}

	public int Gen1
	{
		[CompilerGenerated]
		get
		{
			return Gen1__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Gen1__BackingField = value;
		}
	}

	public int Gen2
	{
		[CompilerGenerated]
		get
		{
			return Gen2__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Gen2__BackingField = value;
		}
	}

	public int ConnectedRacers
	{
		[CompilerGenerated]
		get
		{
			return ConnectedRacers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ConnectedRacers__BackingField = value;
		}
	}

	public int WatchedPartitions
	{
		[CompilerGenerated]
		get
		{
			return WatchedPartitions__BackingField;
		}
		[CompilerGenerated]
		init
		{
			WatchedPartitions__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CoreMetricsReading");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("UptimeSeconds = ");
		builder.Append(UptimeSeconds.ToString());
		builder.Append(", Positions = ");
		builder.Append(Positions.ToString());
		builder.Append(", BackfilledSamples = ");
		builder.Append(BackfilledSamples.ToString());
		builder.Append(", Statuses = ");
		builder.Append(Statuses.ToString());
		builder.Append(", Hellos = ");
		builder.Append(Hellos.ToString());
		builder.Append(", ReadyConfirmations = ");
		builder.Append(ReadyConfirmations.ToString());
		builder.Append(", OperatorCommands = ");
		builder.Append(OperatorCommands.ToString());
		builder.Append(", BadPayloads = ");
		builder.Append(BadPayloads.ToString());
		builder.Append(", SamplesQueued = ");
		builder.Append(SamplesQueued.ToString());
		builder.Append(", SamplesStored = ");
		builder.Append(SamplesStored.ToString());
		builder.Append(", PendingSamples = ");
		builder.Append(PendingSamples.ToString());
		builder.Append(", Flushes = ");
		builder.Append(Flushes.ToString());
		builder.Append(", StoreMillis = ");
		builder.Append(StoreMillis.ToString());
		builder.Append(", BiggestFlush = ");
		builder.Append(BiggestFlush.ToString());
		builder.Append(", StoreRetries = ");
		builder.Append(StoreRetries.ToString());
		builder.Append(", SamplesDropped = ");
		builder.Append(SamplesDropped.ToString());
		builder.Append(", KeyVerifications = ");
		builder.Append(KeyVerifications.ToString());
		builder.Append(", StatePublications = ");
		builder.Append(StatePublications.ToString());
		builder.Append(", StateBytes = ");
		builder.Append(StateBytes.ToString());
		builder.Append(", FrameTicks = ");
		builder.Append(FrameTicks.ToString());
		builder.Append(", FramesPublished = ");
		builder.Append(FramesPublished.ToString());
		builder.Append(", FrameBytes = ");
		builder.Append(FrameBytes.ToString());
		builder.Append(", FrameMillis = ");
		builder.Append(FrameMillis.ToString());
		builder.Append(", SlowestFrameMillis = ");
		builder.Append(SlowestFrameMillis.ToString());
		builder.Append(", CpuSeconds = ");
		builder.Append(CpuSeconds.ToString());
		builder.Append(", WorkingSetBytes = ");
		builder.Append(WorkingSetBytes.ToString());
		builder.Append(", ManagedBytes = ");
		builder.Append(ManagedBytes.ToString());
		builder.Append(", Gen0 = ");
		builder.Append(Gen0.ToString());
		builder.Append(", Gen1 = ");
		builder.Append(Gen1.ToString());
		builder.Append(", Gen2 = ");
		builder.Append(Gen2.ToString());
		builder.Append(", ConnectedRacers = ");
		builder.Append(ConnectedRacers.ToString());
		builder.Append(", WatchedPartitions = ");
		builder.Append(WatchedPartitions.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CoreMetricsReading? left, CoreMetricsReading? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CoreMetricsReading? left, CoreMetricsReading? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((((((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(UptimeSeconds__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Positions__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(BackfilledSamples__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Statuses__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Hellos__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ReadyConfirmations__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(OperatorCommands__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(BadPayloads__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SamplesQueued__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SamplesStored__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(PendingSamples__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Flushes__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(StoreMillis__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(BiggestFlush__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(StoreRetries__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(SamplesDropped__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(KeyVerifications__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(StatePublications__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(StateBytes__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FrameTicks__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FramesPublished__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FrameBytes__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(FrameMillis__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(SlowestFrameMillis__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(CpuSeconds__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(WorkingSetBytes__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ManagedBytes__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Gen0__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Gen1__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Gen2__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ConnectedRacers__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(WatchedPartitions__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CoreMetricsReading);
	}

	[CompilerGenerated]
	public bool Equals(CoreMetricsReading? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(UptimeSeconds__BackingField, other.UptimeSeconds__BackingField) && EqualityComparer<long>.Default.Equals(Positions__BackingField, other.Positions__BackingField) && EqualityComparer<long>.Default.Equals(BackfilledSamples__BackingField, other.BackfilledSamples__BackingField) && EqualityComparer<long>.Default.Equals(Statuses__BackingField, other.Statuses__BackingField) && EqualityComparer<long>.Default.Equals(Hellos__BackingField, other.Hellos__BackingField) && EqualityComparer<long>.Default.Equals(ReadyConfirmations__BackingField, other.ReadyConfirmations__BackingField) && EqualityComparer<long>.Default.Equals(OperatorCommands__BackingField, other.OperatorCommands__BackingField) && EqualityComparer<long>.Default.Equals(BadPayloads__BackingField, other.BadPayloads__BackingField) && EqualityComparer<long>.Default.Equals(SamplesQueued__BackingField, other.SamplesQueued__BackingField) && EqualityComparer<long>.Default.Equals(SamplesStored__BackingField, other.SamplesStored__BackingField) && EqualityComparer<int>.Default.Equals(PendingSamples__BackingField, other.PendingSamples__BackingField) && EqualityComparer<long>.Default.Equals(Flushes__BackingField, other.Flushes__BackingField) && EqualityComparer<double>.Default.Equals(StoreMillis__BackingField, other.StoreMillis__BackingField) && EqualityComparer<long>.Default.Equals(BiggestFlush__BackingField, other.BiggestFlush__BackingField) && EqualityComparer<long>.Default.Equals(StoreRetries__BackingField, other.StoreRetries__BackingField) && EqualityComparer<long>.Default.Equals(SamplesDropped__BackingField, other.SamplesDropped__BackingField) && EqualityComparer<long>.Default.Equals(KeyVerifications__BackingField, other.KeyVerifications__BackingField) && EqualityComparer<long>.Default.Equals(StatePublications__BackingField, other.StatePublications__BackingField) && EqualityComparer<long>.Default.Equals(StateBytes__BackingField, other.StateBytes__BackingField) && EqualityComparer<long>.Default.Equals(FrameTicks__BackingField, other.FrameTicks__BackingField) && EqualityComparer<long>.Default.Equals(FramesPublished__BackingField, other.FramesPublished__BackingField) && EqualityComparer<long>.Default.Equals(FrameBytes__BackingField, other.FrameBytes__BackingField) && EqualityComparer<double>.Default.Equals(FrameMillis__BackingField, other.FrameMillis__BackingField) && EqualityComparer<double>.Default.Equals(SlowestFrameMillis__BackingField, other.SlowestFrameMillis__BackingField) && EqualityComparer<double>.Default.Equals(CpuSeconds__BackingField, other.CpuSeconds__BackingField) && EqualityComparer<long>.Default.Equals(WorkingSetBytes__BackingField, other.WorkingSetBytes__BackingField) && EqualityComparer<long>.Default.Equals(ManagedBytes__BackingField, other.ManagedBytes__BackingField) && EqualityComparer<int>.Default.Equals(Gen0__BackingField, other.Gen0__BackingField) && EqualityComparer<int>.Default.Equals(Gen1__BackingField, other.Gen1__BackingField) && EqualityComparer<int>.Default.Equals(Gen2__BackingField, other.Gen2__BackingField) && EqualityComparer<int>.Default.Equals(ConnectedRacers__BackingField, other.ConnectedRacers__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(WatchedPartitions__BackingField, other.WatchedPartitions__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CoreMetricsReading(CoreMetricsReading original)
	{
		UptimeSeconds__BackingField = original.UptimeSeconds__BackingField;
		Positions__BackingField = original.Positions__BackingField;
		BackfilledSamples__BackingField = original.BackfilledSamples__BackingField;
		Statuses__BackingField = original.Statuses__BackingField;
		Hellos__BackingField = original.Hellos__BackingField;
		ReadyConfirmations__BackingField = original.ReadyConfirmations__BackingField;
		OperatorCommands__BackingField = original.OperatorCommands__BackingField;
		BadPayloads__BackingField = original.BadPayloads__BackingField;
		SamplesQueued__BackingField = original.SamplesQueued__BackingField;
		SamplesStored__BackingField = original.SamplesStored__BackingField;
		PendingSamples__BackingField = original.PendingSamples__BackingField;
		Flushes__BackingField = original.Flushes__BackingField;
		StoreMillis__BackingField = original.StoreMillis__BackingField;
		BiggestFlush__BackingField = original.BiggestFlush__BackingField;
		StoreRetries__BackingField = original.StoreRetries__BackingField;
		SamplesDropped__BackingField = original.SamplesDropped__BackingField;
		KeyVerifications__BackingField = original.KeyVerifications__BackingField;
		StatePublications__BackingField = original.StatePublications__BackingField;
		StateBytes__BackingField = original.StateBytes__BackingField;
		FrameTicks__BackingField = original.FrameTicks__BackingField;
		FramesPublished__BackingField = original.FramesPublished__BackingField;
		FrameBytes__BackingField = original.FrameBytes__BackingField;
		FrameMillis__BackingField = original.FrameMillis__BackingField;
		SlowestFrameMillis__BackingField = original.SlowestFrameMillis__BackingField;
		CpuSeconds__BackingField = original.CpuSeconds__BackingField;
		WorkingSetBytes__BackingField = original.WorkingSetBytes__BackingField;
		ManagedBytes__BackingField = original.ManagedBytes__BackingField;
		Gen0__BackingField = original.Gen0__BackingField;
		Gen1__BackingField = original.Gen1__BackingField;
		Gen2__BackingField = original.Gen2__BackingField;
		ConnectedRacers__BackingField = original.ConnectedRacers__BackingField;
		WatchedPartitions__BackingField = original.WatchedPartitions__BackingField;
	}

	public CoreMetricsReading()
	{
	}
}
