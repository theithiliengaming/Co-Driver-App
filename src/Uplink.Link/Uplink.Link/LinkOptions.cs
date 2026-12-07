using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Protocol;
using Uplink.Time;

namespace Uplink.Link;

public sealed class LinkOptions : IEquatable<LinkOptions>
{
	[CompilerGenerated]
	private readonly RacerCredential Credential__BackingField;

	[CompilerGenerated]
	private readonly string Host__BackingField = "127.0.0.1";

	[CompilerGenerated]
	private readonly int Port__BackingField = 1883;

	[CompilerGenerated]
	private readonly IReadOnlyList<CoreAddress>? Cores__BackingField;

	[CompilerGenerated]
	private readonly TimeSpan ConnectTimeout__BackingField = TimeSpan.FromSeconds(10L);

	[CompilerGenerated]
	private readonly string DisplayName__BackingField = "racer";

	[CompilerGenerated]
	private readonly string Version__BackingField = "1.2.0";

	[CompilerGenerated]
	private readonly int RecordRateHz__BackingField = 30;

	[CompilerGenerated]
	private readonly double LiveHz__BackingField = 1.0;

	[CompilerGenerated]
	private readonly int GapBufferSamples__BackingField = 600;

	[CompilerGenerated]
	private readonly TimeSpan ReconnectDelay__BackingField = TimeSpan.FromSeconds(3L);

	[CompilerGenerated]
	private readonly SynchronisedClock? Clock__BackingField;

	[CompilerGenerated]
	private readonly string? RunsRoot__BackingField;

	[CompilerGenerated]
	private readonly bool OfferAll__BackingField = true;

	[CompilerGenerated]
	private readonly TlsPolicy? Tls__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LinkOptions);
		}
	}

	public required RacerCredential Credential
	{
		[CompilerGenerated]
		get
		{
			return Credential__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Credential__BackingField = value;
		}
	}

	public string Host
	{
		[CompilerGenerated]
		get
		{
			return Host__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Host__BackingField = value;
		}
	}

	public int Port
	{
		[CompilerGenerated]
		get
		{
			return Port__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Port__BackingField = value;
		}
	}

	public IReadOnlyList<CoreAddress>? Cores
	{
		[CompilerGenerated]
		get
		{
			return Cores__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Cores__BackingField = value;
		}
	}

	public TimeSpan ConnectTimeout
	{
		[CompilerGenerated]
		get
		{
			return ConnectTimeout__BackingField;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return DisplayName__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DisplayName__BackingField = value;
		}
	}

	public string Version
	{
		[CompilerGenerated]
		get
		{
			return Version__BackingField;
		}
	}

	public int RecordRateHz
	{
		[CompilerGenerated]
		get
		{
			return RecordRateHz__BackingField;
		}
	}

	public double LiveHz
	{
		[CompilerGenerated]
		get
		{
			return LiveHz__BackingField;
		}
	}

	public int GapBufferSamples
	{
		[CompilerGenerated]
		get
		{
			return GapBufferSamples__BackingField;
		}
	}

	public TimeSpan ReconnectDelay
	{
		[CompilerGenerated]
		get
		{
			return ReconnectDelay__BackingField;
		}
	}

	public SynchronisedClock? Clock
	{
		[CompilerGenerated]
		get
		{
			return Clock__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Clock__BackingField = value;
		}
	}

	public string? RunsRoot
	{
		[CompilerGenerated]
		get
		{
			return RunsRoot__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunsRoot__BackingField = value;
		}
	}

	public bool OfferAll
	{
		[CompilerGenerated]
		get
		{
			return OfferAll__BackingField;
		}
		[CompilerGenerated]
		init
		{
			OfferAll__BackingField = value;
		}
	}

	public TlsPolicy? Tls
	{
		[CompilerGenerated]
		get
		{
			return Tls__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LinkOptions");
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
		builder.Append("Credential = ");
		builder.Append(Credential.ToString());
		builder.Append(", Host = ");
		builder.Append((object?)Host);
		builder.Append(", Port = ");
		builder.Append(Port.ToString());
		builder.Append(", Cores = ");
		builder.Append(Cores);
		builder.Append(", ConnectTimeout = ");
		builder.Append(ConnectTimeout.ToString());
		builder.Append(", DisplayName = ");
		builder.Append((object?)DisplayName);
		builder.Append(", Version = ");
		builder.Append((object?)Version);
		builder.Append(", RecordRateHz = ");
		builder.Append(RecordRateHz.ToString());
		builder.Append(", LiveHz = ");
		builder.Append(LiveHz.ToString());
		builder.Append(", GapBufferSamples = ");
		builder.Append(GapBufferSamples.ToString());
		builder.Append(", ReconnectDelay = ");
		builder.Append(ReconnectDelay.ToString());
		builder.Append(", Clock = ");
		builder.Append(Clock);
		builder.Append(", RunsRoot = ");
		builder.Append((object?)RunsRoot);
		builder.Append(", OfferAll = ");
		builder.Append(OfferAll.ToString());
		builder.Append(", Tls = ");
		builder.Append(Tls);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LinkOptions? left, LinkOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LinkOptions? left, LinkOptions? right)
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
		return ((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<RacerCredential>.Default.GetHashCode(Credential__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Host__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Port__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<CoreAddress>>.Default.GetHashCode(Cores__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(ConnectTimeout__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DisplayName__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Version__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RecordRateHz__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(LiveHz__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(GapBufferSamples__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(ReconnectDelay__BackingField)) * -1521134295 + EqualityComparer<SynchronisedClock>.Default.GetHashCode(Clock__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunsRoot__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(OfferAll__BackingField)) * -1521134295 + EqualityComparer<TlsPolicy>.Default.GetHashCode(Tls__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LinkOptions);
	}

	[CompilerGenerated]
	public bool Equals(LinkOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<RacerCredential>.Default.Equals(Credential__BackingField, other.Credential__BackingField) && EqualityComparer<string>.Default.Equals(Host__BackingField, other.Host__BackingField) && EqualityComparer<int>.Default.Equals(Port__BackingField, other.Port__BackingField) && EqualityComparer<IReadOnlyList<CoreAddress>>.Default.Equals(Cores__BackingField, other.Cores__BackingField) && EqualityComparer<TimeSpan>.Default.Equals(ConnectTimeout__BackingField, other.ConnectTimeout__BackingField) && EqualityComparer<string>.Default.Equals(DisplayName__BackingField, other.DisplayName__BackingField) && EqualityComparer<string>.Default.Equals(Version__BackingField, other.Version__BackingField) && EqualityComparer<int>.Default.Equals(RecordRateHz__BackingField, other.RecordRateHz__BackingField) && EqualityComparer<double>.Default.Equals(LiveHz__BackingField, other.LiveHz__BackingField) && EqualityComparer<int>.Default.Equals(GapBufferSamples__BackingField, other.GapBufferSamples__BackingField) && EqualityComparer<TimeSpan>.Default.Equals(ReconnectDelay__BackingField, other.ReconnectDelay__BackingField) && EqualityComparer<SynchronisedClock>.Default.Equals(Clock__BackingField, other.Clock__BackingField) && EqualityComparer<string>.Default.Equals(RunsRoot__BackingField, other.RunsRoot__BackingField) && EqualityComparer<bool>.Default.Equals(OfferAll__BackingField, other.OfferAll__BackingField))
			{
				return EqualityComparer<TlsPolicy>.Default.Equals(Tls__BackingField, other.Tls__BackingField);
			}
			return false;
		}
		return true;
	}
}
