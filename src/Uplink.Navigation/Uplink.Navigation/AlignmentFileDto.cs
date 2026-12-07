using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Navigation;

internal sealed class AlignmentFileDto : IEquatable<AlignmentFileDto>
{
	[CompilerGenerated]
	private readonly List<MeasuredAlignmentDto>? Containers__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AlignmentFileDto);
		}
	}

	public List<MeasuredAlignmentDto>? Containers
	{
		[CompilerGenerated]
		get
		{
			return Containers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Containers__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AlignmentFileDto");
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
		builder.Append("Containers = ");
		builder.Append(Containers);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AlignmentFileDto? left, AlignmentFileDto? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AlignmentFileDto? left, AlignmentFileDto? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<List<MeasuredAlignmentDto>>.Default.GetHashCode(Containers__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AlignmentFileDto);
	}

	[CompilerGenerated]
	public bool Equals(AlignmentFileDto? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<List<MeasuredAlignmentDto>>.Default.Equals(Containers__BackingField, other.Containers__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AlignmentFileDto(AlignmentFileDto original)
	{
		Containers__BackingField = original.Containers__BackingField;
	}

	public AlignmentFileDto()
	{
	}
}
