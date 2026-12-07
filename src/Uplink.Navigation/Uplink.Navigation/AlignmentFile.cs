using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Navigation;

internal sealed class AlignmentFile : IEquatable<AlignmentFile>
{
	[CompilerGenerated]
	private readonly List<MeasuredAlignment> Containers__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(AlignmentFile);
		}
	}

	public List<MeasuredAlignment> Containers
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
		stringBuilder.Append("AlignmentFile");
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
	public static bool operator !=(AlignmentFile? left, AlignmentFile? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AlignmentFile? left, AlignmentFile? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<List<MeasuredAlignment>>.Default.GetHashCode(Containers__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AlignmentFile);
	}

	[CompilerGenerated]
	public bool Equals(AlignmentFile? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<List<MeasuredAlignment>>.Default.Equals(Containers__BackingField, other.Containers__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AlignmentFile(AlignmentFile original)
	{
		Containers__BackingField = original.Containers__BackingField;
	}

	public AlignmentFile()
	{
		Containers__BackingField = new List<MeasuredAlignment>();
	}
}
