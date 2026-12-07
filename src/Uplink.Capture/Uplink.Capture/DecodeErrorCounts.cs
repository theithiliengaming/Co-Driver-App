using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Capture;

public sealed class DecodeErrorCounts : IEquatable<DecodeErrorCounts>
{
	[CompilerGenerated]
	private readonly int Global__BackingField;

	[CompilerGenerated]
	private readonly int Local__BackingField;

	[CompilerGenerated]
	private readonly int Orientation__BackingField;

	[CompilerGenerated]
	private readonly int ImplausibleJumps__BackingField;

	[CompilerGenerated]
	private readonly int Dropped__BackingField;

	[CompilerGenerated]
	private readonly DateTime? LastUtc__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(DecodeErrorCounts);
		}
	}

	public int Global
	{
		[CompilerGenerated]
		get
		{
			return Global__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Global__BackingField = value;
		}
	}

	public int Local
	{
		[CompilerGenerated]
		get
		{
			return Local__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Local__BackingField = value;
		}
	}

	public int Orientation
	{
		[CompilerGenerated]
		get
		{
			return Orientation__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Orientation__BackingField = value;
		}
	}

	public int ImplausibleJumps
	{
		[CompilerGenerated]
		get
		{
			return ImplausibleJumps__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ImplausibleJumps__BackingField = value;
		}
	}

	public int Dropped
	{
		[CompilerGenerated]
		get
		{
			return Dropped__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Dropped__BackingField = value;
		}
	}

	public DateTime? LastUtc
	{
		[CompilerGenerated]
		get
		{
			return LastUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LastUtc__BackingField = value;
		}
	}

	public int Total => Global + Local + Orientation + ImplausibleJumps;

	public string Describe()
	{
		if (Total == 0)
		{
			return "";
		}
		List<string> list = new List<string>();
		if (Global > 0)
		{
			list.Add($"{Global} global");
		}
		if (Local > 0)
		{
			list.Add($"{Local} local");
		}
		if (Orientation > 0)
		{
			list.Add($"{Orientation} camera");
		}
		if (ImplausibleJumps > 0)
		{
			list.Add($"{ImplausibleJumps} jump(s)");
		}
		string text = string.Join(", ", list);
		if (Dropped <= 0)
		{
			return text + " - all kept";
		}
		return $"{text} - {Dropped} frame(s) dropped";
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DecodeErrorCounts");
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
		builder.Append("Global = ");
		builder.Append(Global.ToString());
		builder.Append(", Local = ");
		builder.Append(Local.ToString());
		builder.Append(", Orientation = ");
		builder.Append(Orientation.ToString());
		builder.Append(", ImplausibleJumps = ");
		builder.Append(ImplausibleJumps.ToString());
		builder.Append(", Dropped = ");
		builder.Append(Dropped.ToString());
		builder.Append(", LastUtc = ");
		builder.Append(LastUtc.ToString());
		builder.Append(", Total = ");
		builder.Append(Total.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(DecodeErrorCounts? left, DecodeErrorCounts? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(DecodeErrorCounts? left, DecodeErrorCounts? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Global__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Local__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Orientation__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ImplausibleJumps__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Dropped__BackingField)) * -1521134295 + EqualityComparer<DateTime?>.Default.GetHashCode(LastUtc__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as DecodeErrorCounts);
	}

	[CompilerGenerated]
	public bool Equals(DecodeErrorCounts? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(Global__BackingField, other.Global__BackingField) && EqualityComparer<int>.Default.Equals(Local__BackingField, other.Local__BackingField) && EqualityComparer<int>.Default.Equals(Orientation__BackingField, other.Orientation__BackingField) && EqualityComparer<int>.Default.Equals(ImplausibleJumps__BackingField, other.ImplausibleJumps__BackingField) && EqualityComparer<int>.Default.Equals(Dropped__BackingField, other.Dropped__BackingField))
			{
				return EqualityComparer<DateTime?>.Default.Equals(LastUtc__BackingField, other.LastUtc__BackingField);
			}
			return false;
		}
		return true;
	}
}
