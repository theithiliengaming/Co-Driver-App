using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Ocr;

namespace Uplink.Capture;

public sealed class HudFound(HudLayout Layout, string WindowSize) : IEquatable<HudFound>
{
	[CompilerGenerated]
	private readonly HudLayout Layout__BackingField = Layout;

	[CompilerGenerated]
	private readonly string WindowSize__BackingField = WindowSize;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HudFound);
		}
	}

	public HudLayout Layout
	{
		[CompilerGenerated]
		get
		{
			return Layout__BackingField;
		}
	}

	public string WindowSize
	{
		[CompilerGenerated]
		get
		{
			return WindowSize__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HudFound");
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
		builder.Append("Layout = ");
		builder.Append(Layout);
		builder.Append(", WindowSize = ");
		builder.Append((object?)WindowSize);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HudFound? left, HudFound? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HudFound? left, HudFound? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<HudLayout>.Default.GetHashCode(Layout__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(WindowSize__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HudFound);
	}

	[CompilerGenerated]
	public bool Equals(HudFound? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<HudLayout>.Default.Equals(Layout__BackingField, other.Layout__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(WindowSize__BackingField, other.WindowSize__BackingField);
			}
			return false;
		}
		return true;
	}
}
