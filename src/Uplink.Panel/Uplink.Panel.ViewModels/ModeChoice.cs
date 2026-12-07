using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel.ViewModels;

public sealed class ModeChoice(PanelMode Mode, string Name, string Description) : IEquatable<ModeChoice>
{
	[CompilerGenerated]
	private readonly PanelMode Mode__BackingField = Mode;

	[CompilerGenerated]
	private readonly string Name__BackingField = Name;

	[CompilerGenerated]
	private readonly string Description__BackingField = Description;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ModeChoice);
		}
	}

	public PanelMode Mode
	{
		[CompilerGenerated]
		get
		{
			return Mode__BackingField;
		}
	}

	public string Name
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

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return Description__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Description__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModeChoice");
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
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Description = ");
		builder.Append((object?)Description);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ModeChoice? left, ModeChoice? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ModeChoice? left, ModeChoice? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<PanelMode>.Default.GetHashCode(Mode__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Description__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ModeChoice);
	}

	[CompilerGenerated]
	public bool Equals(ModeChoice? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<PanelMode>.Default.Equals(Mode__BackingField, other.Mode__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Description__BackingField, other.Description__BackingField);
			}
			return false;
		}
		return true;
	}
}
