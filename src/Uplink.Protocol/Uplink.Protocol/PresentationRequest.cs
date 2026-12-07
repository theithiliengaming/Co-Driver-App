using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PresentationRequest : IEquatable<PresentationRequest>
{
	[CompilerGenerated]
	private readonly string RequestId__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PresentationRequest);
		}
	}

	public required string RequestId
	{
		[CompilerGenerated]
		get
		{
			return RequestId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RequestId__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PresentationRequest");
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
		builder.Append("RequestId = ");
		builder.Append((object?)RequestId);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PresentationRequest? left, PresentationRequest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PresentationRequest? left, PresentationRequest? right)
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
		return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestId__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PresentationRequest);
	}

	[CompilerGenerated]
	public bool Equals(PresentationRequest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract)
			{
				return EqualityComparer<string>.Default.Equals(RequestId__BackingField, other.RequestId__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private PresentationRequest(PresentationRequest original)
	{
		RequestId__BackingField = original.RequestId__BackingField;
	}

	public PresentationRequest()
	{
	}
}
