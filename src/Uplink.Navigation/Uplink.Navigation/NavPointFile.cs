using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Navigation;

internal sealed class NavPointFile : IEquatable<NavPointFile>
{
	[CompilerGenerated]
	private readonly List<NavPoint> Points__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(NavPointFile);
		}
	}

	public List<NavPoint> Points
	{
		[CompilerGenerated]
		get
		{
			return Points__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Points__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("NavPointFile");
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
		builder.Append("Points = ");
		builder.Append(Points);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(NavPointFile? left, NavPointFile? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(NavPointFile? left, NavPointFile? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<List<NavPoint>>.Default.GetHashCode(Points__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as NavPointFile);
	}

	[CompilerGenerated]
	public bool Equals(NavPointFile? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<List<NavPoint>>.Default.Equals(Points__BackingField, other.Points__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private NavPointFile(NavPointFile original)
	{
		Points__BackingField = original.Points__BackingField;
	}

	public NavPointFile()
	{
		Points__BackingField = new List<NavPoint>();
	}
}
