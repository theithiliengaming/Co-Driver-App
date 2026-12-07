using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Capture;

public sealed class StartStep(int Number, int Of, string Title, string? Detail = null) : IEquatable<StartStep>
{
	[CompilerGenerated]
	private readonly int Number__BackingField = Number;

	[CompilerGenerated]
	private readonly int Of__BackingField = Of;

	[CompilerGenerated]
	private readonly string Title__BackingField = Title;

	[CompilerGenerated]
	private readonly string? Detail__BackingField = Detail;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(StartStep);
		}
	}

	public int Number
	{
		[CompilerGenerated]
		get
		{
			return Number__BackingField;
		}
	}

	public int Of
	{
		[CompilerGenerated]
		get
		{
			return Of__BackingField;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return Title__BackingField;
		}
	}

	public string? Detail
	{
		[CompilerGenerated]
		get
		{
			return Detail__BackingField;
		}
	}

	public string Describe()
	{
		string detail = Detail;
		if (detail == null || detail.Length <= 0)
		{
			return Title;
		}
		return Title + " - " + detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StartStep");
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
		builder.Append("Number = ");
		builder.Append(Number.ToString());
		builder.Append(", Of = ");
		builder.Append(Of.ToString());
		builder.Append(", Title = ");
		builder.Append((object?)Title);
		builder.Append(", Detail = ");
		builder.Append((object?)Detail);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(StartStep? left, StartStep? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(StartStep? left, StartStep? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Number__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Of__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Title__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Detail__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as StartStep);
	}

	[CompilerGenerated]
	public bool Equals(StartStep? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(Number__BackingField, other.Number__BackingField) && EqualityComparer<int>.Default.Equals(Of__BackingField, other.Of__BackingField) && EqualityComparer<string>.Default.Equals(Title__BackingField, other.Title__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Detail__BackingField, other.Detail__BackingField);
			}
			return false;
		}
		return true;
	}
}
