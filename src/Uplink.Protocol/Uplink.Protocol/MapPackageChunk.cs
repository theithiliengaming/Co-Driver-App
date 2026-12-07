using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MapPackageChunk : IEquatable<MapPackageChunk>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private readonly Guid MapId__BackingField;

	[CompilerGenerated]
	private readonly string Revision__BackingField;

	[CompilerGenerated]
	private readonly long Offset__BackingField;

	[CompilerGenerated]
	private readonly string Data__BackingField;

	[CompilerGenerated]
	private readonly long TotalBytes__BackingField;

	[CompilerGenerated]
	private readonly string? Error__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapPackageChunk);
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

	public required Guid MapId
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

	public long Offset
	{
		[CompilerGenerated]
		get
		{
			return Offset__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Offset__BackingField = value;
		}
	}

	public string Data
	{
		[CompilerGenerated]
		get
		{
			return Data__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Data__BackingField = value;
		}
	}

	public long TotalBytes
	{
		[CompilerGenerated]
		get
		{
			return TotalBytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TotalBytes__BackingField = value;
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
		stringBuilder.Append("MapPackageChunk");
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
		builder.Append(", MapId = ");
		builder.Append(MapId.ToString());
		builder.Append(", Revision = ");
		builder.Append((object?)Revision);
		builder.Append(", Offset = ");
		builder.Append(Offset.ToString());
		builder.Append(", Data = ");
		builder.Append((object?)Data);
		builder.Append(", TotalBytes = ");
		builder.Append(TotalBytes.ToString());
		builder.Append(", Error = ");
		builder.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapPackageChunk? left, MapPackageChunk? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapPackageChunk? left, MapPackageChunk? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField)) * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(MapId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Offset__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Data__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TotalBytes__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapPackageChunk);
	}

	[CompilerGenerated]
	public bool Equals(MapPackageChunk? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField) && EqualityComparer<Guid>.Default.Equals(MapId__BackingField, other.MapId__BackingField) && EqualityComparer<string>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<long>.Default.Equals(Offset__BackingField, other.Offset__BackingField) && EqualityComparer<string>.Default.Equals(Data__BackingField, other.Data__BackingField) && EqualityComparer<long>.Default.Equals(TotalBytes__BackingField, other.TotalBytes__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MapPackageChunk(MapPackageChunk original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
		MapId__BackingField = original.MapId__BackingField;
		Revision__BackingField = original.Revision__BackingField;
		Offset__BackingField = original.Offset__BackingField;
		Data__BackingField = original.Data__BackingField;
		TotalBytes__BackingField = original.TotalBytes__BackingField;
		Error__BackingField = original.Error__BackingField;
	}

	public MapPackageChunk()
	{
		Revision__BackingField = "";
		Data__BackingField = "";
	}
}
