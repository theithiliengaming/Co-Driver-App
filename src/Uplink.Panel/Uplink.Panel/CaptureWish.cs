using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Uplink.Panel;

public readonly struct CaptureWish(bool Publish, bool Record) : IEquatable<CaptureWish>
{
	[CompilerGenerated]
	private readonly bool Publish__BackingField = Publish;

	[CompilerGenerated]
	private readonly bool Record__BackingField = Record;

	public bool Publish
	{
		[CompilerGenerated]
		get
		{
			return Publish__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Publish__BackingField = value;
		}
	}

	public bool Record
	{
		[CompilerGenerated]
		get
		{
			return Record__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Record__BackingField = value;
		}
	}

	public static CaptureWish Nothing => new CaptureWish(Publish: false, Record: false);

	public static CaptureWish Recording => new CaptureWish(Publish: true, Record: true);

	public CaptureWish Or(CaptureWish other)
	{
		return new CaptureWish(Publish || other.Publish, Record || other.Record);
	}

	public override string ToString()
	{
		bool publish = Publish;
		bool record = Record;
		if (publish)
		{
			if (record)
			{
				return "recording and publishing";
			}
			return "publishing";
		}
		if (record)
		{
			return "recording";
		}
		return "idle";
	}

	[CompilerGenerated]
	public static bool operator !=(CaptureWish left, CaptureWish right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CaptureWish left, CaptureWish right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(Publish__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Record__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is CaptureWish)
		{
			return Equals((CaptureWish)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(CaptureWish other)
	{
		if (EqualityComparer<bool>.Default.Equals(Publish__BackingField, other.Publish__BackingField))
		{
			return EqualityComparer<bool>.Default.Equals(Record__BackingField, other.Record__BackingField);
		}
		return false;
	}
}
