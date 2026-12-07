using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class RunRequest : IEquatable<RunRequest>
{
	[CompilerGenerated]
	private readonly string? Zone__BackingField;

	[CompilerGenerated]
	private readonly bool AllowUnnamedContainer__BackingField;

	[CompilerGenerated]
	private readonly RunVisibility Visibility__BackingField;

	[CompilerGenerated]
	private readonly string? RunId__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunRequest);
		}
	}

	public required string? Zone
	{
		[CompilerGenerated]
		get
		{
			return Zone__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Zone__BackingField = value;
		}
	}

	public bool AllowUnnamedContainer
	{
		[CompilerGenerated]
		get
		{
			return AllowUnnamedContainer__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AllowUnnamedContainer__BackingField = value;
		}
	}

	public RunVisibility Visibility
	{
		[CompilerGenerated]
		get
		{
			return Visibility__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Visibility__BackingField = value;
		}
	}

	public string? RunId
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RunRequest");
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
		builder.Append("Zone = ");
		builder.Append((object?)Zone);
		builder.Append(", AllowUnnamedContainer = ");
		builder.Append(AllowUnnamedContainer.ToString());
		builder.Append(", Visibility = ");
		builder.Append(Visibility.ToString());
		builder.Append(", RunId = ");
		builder.Append((object?)RunId);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RunRequest? left, RunRequest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunRequest? left, RunRequest? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zone__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(AllowUnnamedContainer__BackingField)) * -1521134295 + EqualityComparer<RunVisibility>.Default.GetHashCode(Visibility__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunRequest);
	}

	[CompilerGenerated]
	public bool Equals(RunRequest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Zone__BackingField, other.Zone__BackingField) && EqualityComparer<bool>.Default.Equals(AllowUnnamedContainer__BackingField, other.AllowUnnamedContainer__BackingField) && EqualityComparer<RunVisibility>.Default.Equals(Visibility__BackingField, other.Visibility__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField);
			}
			return false;
		}
		return true;
	}
}
