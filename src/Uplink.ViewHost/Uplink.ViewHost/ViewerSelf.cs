using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.ViewHost;

public sealed class ViewerSelf : IEquatable<ViewerSelf>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ViewerSelf);
		}
	}

	public string Uuid
	{
		[CompilerGenerated]
		get
		{
			return Uuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Uuid__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ViewerSelf");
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
		builder.Append("Uuid = ");
		builder.Append((object?)Uuid);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ViewerSelf? left, ViewerSelf? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ViewerSelf? left, ViewerSelf? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ViewerSelf);
	}

	[CompilerGenerated]
	public bool Equals(ViewerSelf? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ViewerSelf(ViewerSelf original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
	}

	public ViewerSelf()
	{
		Uuid__BackingField = "";
	}
}
