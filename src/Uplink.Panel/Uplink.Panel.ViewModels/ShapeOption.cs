using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class ShapeOption(MarkerShape? Shape, string Label) : IEquatable<ShapeOption>
{
	[CompilerGenerated]
	private readonly MarkerShape? Shape__BackingField = Shape;

	[CompilerGenerated]
	private readonly string Label__BackingField = Label;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ShapeOption);
		}
	}

	public MarkerShape? Shape
	{
		[CompilerGenerated]
		get
		{
			return Shape__BackingField;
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShapeOption");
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
		builder.Append("Shape = ");
		builder.Append(Shape.ToString());
		builder.Append(", Label = ");
		builder.Append((object?)Label);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ShapeOption? left, ShapeOption? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ShapeOption? left, ShapeOption? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<MarkerShape?>.Default.GetHashCode(Shape__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Label__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ShapeOption);
	}

	[CompilerGenerated]
	public bool Equals(ShapeOption? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<MarkerShape?>.Default.Equals(Shape__BackingField, other.Shape__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Label__BackingField, other.Label__BackingField);
			}
			return false;
		}
		return true;
	}
}
