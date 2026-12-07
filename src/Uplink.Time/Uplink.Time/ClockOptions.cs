using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Time;

public sealed class ClockOptions : IEquatable<ClockOptions>
{
	[CompilerGenerated]
	private readonly string Server__BackingField = "pool.ntp.org";

	[CompilerGenerated]
	private readonly bool Enabled__BackingField = true;

	[CompilerGenerated]
	private readonly int SamplesPerSync__BackingField = 4;

	[CompilerGenerated]
	private readonly TimeSpan Timeout__BackingField = TimeSpan.FromSeconds(3L);

	[CompilerGenerated]
	private readonly TimeSpan ResyncInterval__BackingField = TimeSpan.FromMinutes(15L);

	[CompilerGenerated]
	private readonly TimeSpan RetryInterval__BackingField = TimeSpan.FromSeconds(20L);

	[CompilerGenerated]
	private readonly TimeSpan MaxAcceptableDelay__BackingField = TimeSpan.FromMilliseconds(400L);

	[CompilerGenerated]
	private readonly TimeSpan MaxCorrectionStep__BackingField = TimeSpan.FromSeconds(1L);

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ClockOptions);
		}
	}

	public string Server
	{
		[CompilerGenerated]
		get
		{
			return Server__BackingField;
		}
	}

	public bool Enabled
	{
		[CompilerGenerated]
		get
		{
			return Enabled__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Enabled__BackingField = value;
		}
	}

	public int SamplesPerSync
	{
		[CompilerGenerated]
		get
		{
			return SamplesPerSync__BackingField;
		}
	}

	public TimeSpan Timeout
	{
		[CompilerGenerated]
		get
		{
			return Timeout__BackingField;
		}
	}

	public TimeSpan ResyncInterval
	{
		[CompilerGenerated]
		get
		{
			return ResyncInterval__BackingField;
		}
	}

	public TimeSpan RetryInterval
	{
		[CompilerGenerated]
		get
		{
			return RetryInterval__BackingField;
		}
	}

	public TimeSpan MaxAcceptableDelay
	{
		[CompilerGenerated]
		get
		{
			return MaxAcceptableDelay__BackingField;
		}
	}

	public TimeSpan MaxCorrectionStep
	{
		[CompilerGenerated]
		get
		{
			return MaxCorrectionStep__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClockOptions");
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
		builder.Append("Server = ");
		builder.Append((object?)Server);
		builder.Append(", Enabled = ");
		builder.Append(Enabled.ToString());
		builder.Append(", SamplesPerSync = ");
		builder.Append(SamplesPerSync.ToString());
		builder.Append(", Timeout = ");
		builder.Append(Timeout.ToString());
		builder.Append(", ResyncInterval = ");
		builder.Append(ResyncInterval.ToString());
		builder.Append(", RetryInterval = ");
		builder.Append(RetryInterval.ToString());
		builder.Append(", MaxAcceptableDelay = ");
		builder.Append(MaxAcceptableDelay.ToString());
		builder.Append(", MaxCorrectionStep = ");
		builder.Append(MaxCorrectionStep.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ClockOptions? left, ClockOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ClockOptions? left, ClockOptions? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Server__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Enabled__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(SamplesPerSync__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(Timeout__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(ResyncInterval__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(RetryInterval__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(MaxAcceptableDelay__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(MaxCorrectionStep__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ClockOptions);
	}

	[CompilerGenerated]
	public bool Equals(ClockOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Server__BackingField, other.Server__BackingField) && EqualityComparer<bool>.Default.Equals(Enabled__BackingField, other.Enabled__BackingField) && EqualityComparer<int>.Default.Equals(SamplesPerSync__BackingField, other.SamplesPerSync__BackingField) && EqualityComparer<TimeSpan>.Default.Equals(Timeout__BackingField, other.Timeout__BackingField) && EqualityComparer<TimeSpan>.Default.Equals(ResyncInterval__BackingField, other.ResyncInterval__BackingField) && EqualityComparer<TimeSpan>.Default.Equals(RetryInterval__BackingField, other.RetryInterval__BackingField) && EqualityComparer<TimeSpan>.Default.Equals(MaxAcceptableDelay__BackingField, other.MaxAcceptableDelay__BackingField))
			{
				return EqualityComparer<TimeSpan>.Default.Equals(MaxCorrectionStep__BackingField, other.MaxCorrectionStep__BackingField);
			}
			return false;
		}
		return true;
	}
}
