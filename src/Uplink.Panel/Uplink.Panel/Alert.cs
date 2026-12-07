using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel;

public sealed class Alert(AlertKind Kind, string Text, AlertTone Tone) : IEquatable<Alert>
{
	[CompilerGenerated]
	private readonly AlertKind Kind__BackingField = Kind;

	[CompilerGenerated]
	private readonly string Text__BackingField = Text;

	[CompilerGenerated]
	private readonly AlertTone Tone__BackingField = Tone;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(Alert);
		}
	}

	public AlertKind Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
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

	public AlertTone Tone
	{
		[CompilerGenerated]
		get
		{
			return Tone__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Alert");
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
		builder.Append("Kind = ");
		builder.Append(Kind.ToString());
		builder.Append(", Text = ");
		builder.Append((object?)Text);
		builder.Append(", Tone = ");
		builder.Append(Tone.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Alert? left, Alert? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(Alert? left, Alert? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<AlertKind>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField)) * -1521134295 + EqualityComparer<AlertTone>.Default.GetHashCode(Tone__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as Alert);
	}

	[CompilerGenerated]
	public bool Equals(Alert? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<AlertKind>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField))
			{
				return EqualityComparer<AlertTone>.Default.Equals(Tone__BackingField, other.Tone__BackingField);
			}
			return false;
		}
		return true;
	}
}
