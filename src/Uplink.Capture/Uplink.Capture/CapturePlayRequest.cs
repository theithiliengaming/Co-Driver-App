using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Capture;

public sealed class CapturePlayRequest : IEquatable<CapturePlayRequest>
{
	[CompilerGenerated]
	private readonly string Folder__BackingField;

	[CompilerGenerated]
	private readonly bool Recalibrate__BackingField;

	[CompilerGenerated]
	private readonly bool Loop__BackingField;

	[CompilerGenerated]
	private readonly double Speed__BackingField = 1.0;

	[CompilerGenerated]
	private readonly bool KeepRecordedTimestamps__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CapturePlayRequest);
		}
	}

	public required string Folder
	{
		[CompilerGenerated]
		get
		{
			return Folder__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Folder__BackingField = value;
		}
	}

	public bool Recalibrate
	{
		[CompilerGenerated]
		get
		{
			return Recalibrate__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Recalibrate__BackingField = value;
		}
	}

	public bool Loop
	{
		[CompilerGenerated]
		get
		{
			return Loop__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Loop__BackingField = value;
		}
	}

	public double Speed
	{
		[CompilerGenerated]
		get
		{
			return Speed__BackingField;
		}
	}

	public bool KeepRecordedTimestamps
	{
		[CompilerGenerated]
		get
		{
			return KeepRecordedTimestamps__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CapturePlayRequest");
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
		builder.Append("Folder = ");
		builder.Append((object?)Folder);
		builder.Append(", Recalibrate = ");
		builder.Append(Recalibrate.ToString());
		builder.Append(", Loop = ");
		builder.Append(Loop.ToString());
		builder.Append(", Speed = ");
		builder.Append(Speed.ToString());
		builder.Append(", KeepRecordedTimestamps = ");
		builder.Append(KeepRecordedTimestamps.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CapturePlayRequest? left, CapturePlayRequest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CapturePlayRequest? left, CapturePlayRequest? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Folder__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Recalibrate__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Loop__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Speed__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(KeepRecordedTimestamps__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CapturePlayRequest);
	}

	[CompilerGenerated]
	public bool Equals(CapturePlayRequest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Folder__BackingField, other.Folder__BackingField) && EqualityComparer<bool>.Default.Equals(Recalibrate__BackingField, other.Recalibrate__BackingField) && EqualityComparer<bool>.Default.Equals(Loop__BackingField, other.Loop__BackingField) && EqualityComparer<double>.Default.Equals(Speed__BackingField, other.Speed__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(KeepRecordedTimestamps__BackingField, other.KeepRecordedTimestamps__BackingField);
			}
			return false;
		}
		return true;
	}
}
