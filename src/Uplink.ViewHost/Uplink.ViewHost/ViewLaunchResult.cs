using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.ViewHost;

public sealed class ViewLaunchResult(bool Opened, ViewMode Mode, string Message) : IEquatable<ViewLaunchResult>
{
	[CompilerGenerated]
	private readonly bool Opened__BackingField = Opened;

	[CompilerGenerated]
	private readonly ViewMode Mode__BackingField = Mode;

	[CompilerGenerated]
	private readonly string Message__BackingField = Message;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ViewLaunchResult);
		}
	}

	public bool Opened
	{
		[CompilerGenerated]
		get
		{
			return Opened__BackingField;
		}
	}

	public ViewMode Mode
	{
		[CompilerGenerated]
		get
		{
			return Mode__BackingField;
		}
	}

	public string Message
	{
		[CompilerGenerated]
		get
		{
			return Message__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ViewLaunchResult");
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
		builder.Append("Opened = ");
		builder.Append(Opened.ToString());
		builder.Append(", Mode = ");
		builder.Append(Mode.ToString());
		builder.Append(", Message = ");
		builder.Append((object?)Message);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ViewLaunchResult? left, ViewLaunchResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ViewLaunchResult? left, ViewLaunchResult? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Opened__BackingField)) * -1521134295 + EqualityComparer<ViewMode>.Default.GetHashCode(Mode__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Message__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ViewLaunchResult);
	}

	[CompilerGenerated]
	public bool Equals(ViewLaunchResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(Opened__BackingField, other.Opened__BackingField) && EqualityComparer<ViewMode>.Default.Equals(Mode__BackingField, other.Mode__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Message__BackingField, other.Message__BackingField);
			}
			return false;
		}
		return true;
	}
}
