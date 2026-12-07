using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class ColourOption(string? Hex, string Label) : IEquatable<ColourOption>
{
	[CompilerGenerated]
	private readonly string? Hex__BackingField = Hex;

	[CompilerGenerated]
	private readonly string Label__BackingField = Label;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ColourOption);
		}
	}

	public string? Hex
	{
		[CompilerGenerated]
		get
		{
			return Hex__BackingField;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return Label__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Label__BackingField = value;
		}
	}

	public string Swatch => Hex ?? "#23818E";

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ColourOption");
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
		builder.Append("Hex = ");
		builder.Append((object?)Hex);
		builder.Append(", Label = ");
		builder.Append((object?)Label);
		builder.Append(", Swatch = ");
		builder.Append((object?)Swatch);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ColourOption? left, ColourOption? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ColourOption? left, ColourOption? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Hex__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Label__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ColourOption);
	}

	[CompilerGenerated]
	public bool Equals(ColourOption? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Hex__BackingField, other.Hex__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Label__BackingField, other.Label__BackingField);
			}
			return false;
		}
		return true;
	}
}
