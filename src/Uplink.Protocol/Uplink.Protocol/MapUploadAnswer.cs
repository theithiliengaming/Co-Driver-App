using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MapUploadAnswer : IEquatable<MapUploadAnswer>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly string UploadId__BackingField;

	[CompilerGenerated]
	private readonly long Received__BackingField;

	[CompilerGenerated]
	private readonly bool Done__BackingField;

	[CompilerGenerated]
	private readonly Guid? MapId__BackingField;

	[CompilerGenerated]
	private readonly string Revision__BackingField;

	[CompilerGenerated]
	private readonly string? Error__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapUploadAnswer);
		}
	}

	public required string RequestId
	{
		[CompilerGenerated]
		get
		{
			return RequestId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RequestId__BackingField = value;
		}
	}

	public required string UploadId
	{
		[CompilerGenerated]
		get
		{
			return UploadId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			UploadId__BackingField = value;
		}
	}

	public long Received
	{
		[CompilerGenerated]
		get
		{
			return Received__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Received__BackingField = value;
		}
	}

	public bool Done
	{
		[CompilerGenerated]
		get
		{
			return Done__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Done__BackingField = value;
		}
	}

	public Guid? MapId
	{
		[CompilerGenerated]
		get
		{
			return MapId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			MapId__BackingField = value;
		}
	}

	public string Revision
	{
		[CompilerGenerated]
		get
		{
			return Revision__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Revision__BackingField = value;
		}
	}

	public string? Error
	{
		[CompilerGenerated]
		get
		{
			return Error__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Error__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapUploadAnswer");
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
		builder.Append("RequestId = ");
		builder.Append((object?)RequestId);
		builder.Append(", UploadId = ");
		builder.Append((object?)UploadId);
		builder.Append(", Received = ");
		builder.Append(Received.ToString());
		builder.Append(", Done = ");
		builder.Append(Done.ToString());
		builder.Append(", MapId = ");
		builder.Append(MapId.ToString());
		builder.Append(", Revision = ");
		builder.Append((object?)Revision);
		builder.Append(", Error = ");
		builder.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapUploadAnswer? left, MapUploadAnswer? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapUploadAnswer? left, MapUploadAnswer? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(UploadId__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Received__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Done__BackingField)) * -1521134295 + EqualityComparer<Guid?>.Default.GetHashCode(MapId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapUploadAnswer);
	}

	[CompilerGenerated]
	public bool Equals(MapUploadAnswer? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<string>.Default.Equals(UploadId__BackingField, other.UploadId__BackingField) && EqualityComparer<long>.Default.Equals(Received__BackingField, other.Received__BackingField) && EqualityComparer<bool>.Default.Equals(Done__BackingField, other.Done__BackingField) && EqualityComparer<Guid?>.Default.Equals(MapId__BackingField, other.MapId__BackingField) && EqualityComparer<string>.Default.Equals(Revision__BackingField, other.Revision__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MapUploadAnswer(MapUploadAnswer original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		UploadId__BackingField = original.UploadId__BackingField;
		Received__BackingField = original.Received__BackingField;
		Done__BackingField = original.Done__BackingField;
		MapId__BackingField = original.MapId__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		Error__BackingField = original.Error__BackingField;
	}

	public MapUploadAnswer()
	{
		Revision__BackingField = "";
	}
}
