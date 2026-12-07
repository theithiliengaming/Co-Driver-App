using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Capture;

public sealed class SessionMessage(DateTime At, MessageLevel Level, string Text, RecorderNotice? Kind = null) : IEquatable<SessionMessage>
{
	[CompilerGenerated]
	private readonly DateTime At__BackingField = At;

	[CompilerGenerated]
	private readonly MessageLevel Level__BackingField = Level;

	[CompilerGenerated]
	private readonly string Text__BackingField = Text;

	[CompilerGenerated]
	private readonly RecorderNotice? Kind__BackingField = Kind;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SessionMessage);
		}
	}

	public DateTime At
	{
		[CompilerGenerated]
		get
		{
			return At__BackingField;
		}
	}

	public MessageLevel Level
	{
		[CompilerGenerated]
		get
		{
			return Level__BackingField;
		}
	}

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return Text__BackingField;
		}
	}

	public RecorderNotice? Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SessionMessage");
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
		builder.Append("At = ");
		builder.Append(At.ToString());
		builder.Append(", Level = ");
		builder.Append(Level.ToString());
		builder.Append(", Text = ");
		builder.Append((object?)Text);
		builder.Append(", Kind = ");
		builder.Append(Kind.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SessionMessage? left, SessionMessage? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SessionMessage? left, SessionMessage? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(At__BackingField)) * -1521134295 + EqualityComparer<MessageLevel>.Default.GetHashCode(Level__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField)) * -1521134295 + EqualityComparer<RecorderNotice?>.Default.GetHashCode(Kind__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SessionMessage);
	}

	[CompilerGenerated]
	public bool Equals(SessionMessage? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<DateTime>.Default.Equals(At__BackingField, other.At__BackingField) && EqualityComparer<MessageLevel>.Default.Equals(Level__BackingField, other.Level__BackingField) && EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField))
			{
				return EqualityComparer<RecorderNotice?>.Default.Equals(Kind__BackingField, other.Kind__BackingField);
			}
			return false;
		}
		return true;
	}
}
