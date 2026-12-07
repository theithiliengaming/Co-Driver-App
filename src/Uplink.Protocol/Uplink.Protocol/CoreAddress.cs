using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class CoreAddress : IEquatable<CoreAddress>
{
	[CompilerGenerated]
	private readonly string Host__BackingField;

	[CompilerGenerated]
	private readonly int Port__BackingField;

	[CompilerGenerated]
	private readonly string? Fingerprint__BackingField;

	[CompilerGenerated]
	private readonly string? Label__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CoreAddress);
		}
	}

	public required string Host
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

	public required int Port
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

	public string? Fingerprint
	{
		[CompilerGenerated]
		get
		{
			return Fingerprint__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Fingerprint__BackingField = value;
		}
	}

	public string? Label
	{
		[CompilerGenerated]
		get
		{
			return Label__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Label__BackingField = value;
		}
	}

	public string Describe()
	{
		string label = Label;
		if (label == null || label.Length <= 0)
		{
			return Host + ":" + Port.ToString(CultureInfo.InvariantCulture);
		}
		return label;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CoreAddress");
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
		builder.Append("Host = ");
		builder.Append((object?)Host);
		builder.Append(", Port = ");
		builder.Append(Port.ToString());
		builder.Append(", Fingerprint = ");
		builder.Append((object?)Fingerprint);
		builder.Append(", Label = ");
		builder.Append((object?)Label);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CoreAddress? left, CoreAddress? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CoreAddress? left, CoreAddress? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Host__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Port__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Fingerprint__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Label__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CoreAddress);
	}

	[CompilerGenerated]
	public bool Equals(CoreAddress? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Host__BackingField, other.Host__BackingField) && EqualityComparer<int>.Default.Equals(Port__BackingField, other.Port__BackingField) && EqualityComparer<string>.Default.Equals(Fingerprint__BackingField, other.Fingerprint__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Label__BackingField, other.Label__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private CoreAddress(CoreAddress original)
	{
		Host__BackingField = original.Host__BackingField;
		Port__BackingField = original.Port__BackingField;
		Fingerprint__BackingField = original.Fingerprint__BackingField;
		Label__BackingField = original.Label__BackingField;
	}

	public CoreAddress()
	{
	}
}
