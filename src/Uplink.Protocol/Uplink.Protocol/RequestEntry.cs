using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RequestEntry : IEquatable<RequestEntry>
{
	[CompilerGenerated]
	private readonly long AtUtcMicros__BackingField;

	[CompilerGenerated]
	private readonly string? Uuid__BackingField;

	[CompilerGenerated]
	private readonly string Kind__BackingField;

	[CompilerGenerated]
	private readonly string? Text__BackingField;

	[CompilerGenerated]
	private readonly StateSource Source__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RequestEntry);
		}
	}

	public long AtUtcMicros
	{
		[CompilerGenerated]
		get
		{
			return AtUtcMicros__BackingField;
		}
		[CompilerGenerated]
		init
		{
			AtUtcMicros__BackingField = value;
		}
	}

	public string? Uuid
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

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return Kind__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Kind__BackingField = value;
		}
	}

	public string? Text
	{
		[CompilerGenerated]
		get
		{
			return Text__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Text__BackingField = value;
		}
	}

	public StateSource Source
	{
		[CompilerGenerated]
		get
		{
			return Source__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Source__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RequestEntry");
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
		builder.Append("AtUtcMicros = ");
		builder.Append(AtUtcMicros.ToString());
		builder.Append(", Uuid = ");
		builder.Append((object?)Uuid);
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", Text = ");
		builder.Append((object?)Text);
		builder.Append(", Source = ");
		builder.Append(Source.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RequestEntry? left, RequestEntry? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RequestEntry? left, RequestEntry? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(AtUtcMicros__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text__BackingField)) * -1521134295 + EqualityComparer<StateSource>.Default.GetHashCode(Source__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RequestEntry);
	}

	[CompilerGenerated]
	public bool Equals(RequestEntry? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<long>.Default.Equals(AtUtcMicros__BackingField, other.AtUtcMicros__BackingField) && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<string>.Default.Equals(Text__BackingField, other.Text__BackingField))
			{
				return EqualityComparer<StateSource>.Default.Equals(Source__BackingField, other.Source__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private RequestEntry(RequestEntry original)
	{
		AtUtcMicros__BackingField = original.AtUtcMicros__BackingField;
		Uuid__BackingField = original.Uuid__BackingField;
		Kind__BackingField = original.Kind__BackingField;
		Text__BackingField = original.Text__BackingField;
		Source__BackingField = original.Source__BackingField;
	}

	public RequestEntry()
	{
		Kind__BackingField = "";
	}
}
