using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class TlsPolicy : IEquatable<TlsPolicy>
{
	public static readonly TlsPolicy Off = new TlsPolicy();

	public static readonly TlsPolicy Unpinned = new TlsPolicy
	{
		Enabled = true
	};

	[CompilerGenerated]
	private readonly bool Enabled__BackingField;

	[CompilerGenerated]
	private readonly string? Fingerprint__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(TlsPolicy);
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
		private init
		{
			Enabled__BackingField = value;
		}
	}

	public string? Fingerprint
	{
		[CompilerGenerated]
		get
		{
			return Fingerprint__BackingField;
		}
		[CompilerGenerated]
		private init
		{
			Fingerprint__BackingField = value;
		}
	}

	public bool IsPinned
	{
		get
		{
			if (Enabled)
			{
				string fingerprint = Fingerprint;
				if (fingerprint != null)
				{
					return fingerprint.Length > 0;
				}
				return false;
			}
			return false;
		}
	}

	public static TlsPolicy From(bool enabled, string? fingerprint)
	{
		string text = TlsTrust.Normalise(fingerprint);
		if (text != null)
		{
			return new TlsPolicy
			{
				Enabled = true,
				Fingerprint = text
			};
		}
		if (!enabled)
		{
			return Off;
		}
		return Unpinned;
	}

	public string Describe()
	{
		if ((object)this != null)
		{
			if (!Enabled)
			{
				return "plain TCP, no TLS";
			}
			if (IsPinned)
			{
				return "TLS, pinned to " + TlsTrust.ForDisplay(Fingerprint);
			}
		}
		return "TLS, but no fingerprint to pin - encrypted, not authenticated";
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TlsPolicy");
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
		builder.Append("Enabled = ");
		builder.Append(Enabled.ToString());
		builder.Append(", Fingerprint = ");
		builder.Append((object?)Fingerprint);
		builder.Append(", IsPinned = ");
		builder.Append(IsPinned.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TlsPolicy? left, TlsPolicy? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TlsPolicy? left, TlsPolicy? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Enabled__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Fingerprint__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TlsPolicy);
	}

	[CompilerGenerated]
	public bool Equals(TlsPolicy? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(Enabled__BackingField, other.Enabled__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Fingerprint__BackingField, other.Fingerprint__BackingField);
			}
			return false;
		}
		return true;
	}
}
