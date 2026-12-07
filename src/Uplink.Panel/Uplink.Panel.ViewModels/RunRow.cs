using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class RunRow(string RunId, string Kind, string When, string Size, string Path, bool IsPublic) : IEquatable<RunRow>
{
	[CompilerGenerated]
	private readonly string RunId__BackingField = RunId;

	[CompilerGenerated]
	private readonly string Kind__BackingField = Kind;

	[CompilerGenerated]
	private readonly string When__BackingField = When;

	[CompilerGenerated]
	private readonly string Size__BackingField = Size;

	[CompilerGenerated]
	private readonly string Path__BackingField = Path;

	[CompilerGenerated]
	private readonly bool IsPublic__BackingField = IsPublic;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunRow);
		}
	}

	public string RunId
	{
		[CompilerGenerated]
		get
		{
			return RunId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunId__BackingField = value;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Kind__BackingField = value;
		}
	}

	public string When
	{
		[CompilerGenerated]
		get
		{
			return When__BackingField;
		}
		[CompilerGenerated]
		init
		{
			When__BackingField = value;
		}
	}

	public string Size
	{
		[CompilerGenerated]
		get
		{
			return Size__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Size__BackingField = value;
		}
	}

	public string Path
	{
		[CompilerGenerated]
		get
		{
			return Path__BackingField;
		}
	}

	public bool IsPublic
	{
		[CompilerGenerated]
		get
		{
			return IsPublic__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RunRow");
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
		builder.Append("RunId = ");
		builder.Append((object?)RunId);
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", When = ");
		builder.Append((object?)When);
		builder.Append(", Size = ");
		builder.Append((object?)Size);
		builder.Append(", Path = ");
		builder.Append((object?)Path);
		builder.Append(", IsPublic = ");
		builder.Append(IsPublic.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunRow? left, RunRow? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunRow? left, RunRow? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(When__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Size__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Path__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(IsPublic__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunRow);
	}

	[CompilerGenerated]
	public bool Equals(RunRow? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField) && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<string>.Default.Equals(When__BackingField, other.When__BackingField) && EqualityComparer<string>.Default.Equals(Size__BackingField, other.Size__BackingField) && EqualityComparer<string>.Default.Equals(Path__BackingField, other.Path__BackingField))
			{
				return EqualityComparer<bool>.Default.Equals(IsPublic__BackingField, other.IsPublic__BackingField);
			}
			return false;
		}
		return true;
	}
}
