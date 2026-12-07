using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapProblem(string Folder, string Why) : IEquatable<MapProblem>
{
	[CompilerGenerated]
	private readonly string Folder__BackingField = Folder;

	[CompilerGenerated]
	private readonly string Why__BackingField = Why;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapProblem);
		}
	}

	public string Folder
	{
		[CompilerGenerated]
		get
		{
			return Folder__BackingField;
		}
	}

	public string Why
	{
		[CompilerGenerated]
		get
		{
			return Why__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapProblem");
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
		builder.Append("Folder = ");
		builder.Append((object?)Folder);
		builder.Append(", Why = ");
		builder.Append((object?)Why);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapProblem? left, MapProblem? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapProblem? left, MapProblem? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Folder__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Why__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapProblem);
	}

	[CompilerGenerated]
	public bool Equals(MapProblem? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Folder__BackingField, other.Folder__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Why__BackingField, other.Why__BackingField);
			}
			return false;
		}
		return true;
	}
}
