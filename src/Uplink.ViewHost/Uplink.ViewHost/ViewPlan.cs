using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.ViewHost;

public sealed class ViewPlan(ViewMode Mode, string? Executable, string Arguments, string Explanation) : IEquatable<ViewPlan>
{
	[CompilerGenerated]
	private readonly ViewMode Mode__BackingField = Mode;

	[CompilerGenerated]
	private readonly string? Executable__BackingField = Executable;

	[CompilerGenerated]
	private readonly string Arguments__BackingField = Arguments;

	[CompilerGenerated]
	private readonly string Explanation__BackingField = Explanation;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ViewPlan);
		}
	}

	public ViewMode Mode
	{
		[CompilerGenerated]
		get
		{
			return Mode__BackingField;
		}
	}

	public string? Executable
	{
		[CompilerGenerated]
		get
		{
			return Executable__BackingField;
		}
	}

	public string Arguments
	{
		[CompilerGenerated]
		get
		{
			return Arguments__BackingField;
		}
	}

	public string Explanation
	{
		[CompilerGenerated]
		get
		{
			return Explanation__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ViewPlan");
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
		builder.Append("Mode = ");
		builder.Append(Mode.ToString());
		builder.Append(", Executable = ");
		builder.Append((object?)Executable);
		builder.Append(", Arguments = ");
		builder.Append((object?)Arguments);
		builder.Append(", Explanation = ");
		builder.Append((object?)Explanation);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ViewPlan? left, ViewPlan? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ViewPlan? left, ViewPlan? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<ViewMode>.Default.GetHashCode(Mode__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Executable__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Arguments__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Explanation__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ViewPlan);
	}

	[CompilerGenerated]
	public bool Equals(ViewPlan? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<ViewMode>.Default.Equals(Mode__BackingField, other.Mode__BackingField) && EqualityComparer<string>.Default.Equals(Executable__BackingField, other.Executable__BackingField) && EqualityComparer<string>.Default.Equals(Arguments__BackingField, other.Arguments__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Explanation__BackingField, other.Explanation__BackingField);
			}
			return false;
		}
		return true;
	}
}
