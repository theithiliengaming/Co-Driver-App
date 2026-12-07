using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RunFileInfo : IEquatable<RunFileInfo>
{
	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly long Bytes__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunFileInfo);
		}
	}

	public required string Name
	{
		[CompilerGenerated]
		get
		{
			return Name__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Name__BackingField = value;
		}
	}

	public required long Bytes
	{
		[CompilerGenerated]
		get
		{
			return Bytes__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Bytes__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RunFileInfo");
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
		builder.Append("Name = ");
		builder.Append((object?)Name);
		builder.Append(", Bytes = ");
		builder.Append(Bytes.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunFileInfo? left, RunFileInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunFileInfo? left, RunFileInfo? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Bytes__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunFileInfo);
	}

	[CompilerGenerated]
	public bool Equals(RunFileInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<long>.Default.Equals(Bytes__BackingField, other.Bytes__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RunFileInfo(RunFileInfo original)
	{
		Name__BackingField = original.Name__BackingField;
		Bytes__BackingField = original.Bytes__BackingField;
	}

	public RunFileInfo()
	{
	}
}
