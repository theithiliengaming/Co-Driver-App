using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class RacerPresentation : IEquatable<RacerPresentation>
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	[CompilerGenerated]
	private readonly string? Name__BackingField;

	[CompilerGenerated]
	private readonly string? TeamUuid__BackingField;

	[CompilerGenerated]
	private readonly MarkerShape? Shape__BackingField;

	[CompilerGenerated]
	private readonly string? Colour__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RacerPresentation);
		}
	}

	public required string Uuid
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

	public string? Name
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

	public string? TeamUuid
	{
		[CompilerGenerated]
		get
		{
			return TeamUuid__BackingField;
		}
		[CompilerGenerated]
		init
		{
			TeamUuid__BackingField = value;
		}
	}

	public MarkerShape? Shape
	{
		[CompilerGenerated]
		get
		{
			return Shape__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Shape__BackingField = value;
		}
	}

	public string? Colour
	{
		[CompilerGenerated]
		get
		{
			return Colour__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Colour__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RacerPresentation");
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
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", TeamUuid = ");
		builder.Append((object?)TeamUuid);
		builder.Append(", Shape = ");
		builder.Append(Shape.ToString());
		builder.Append(", Colour = ");
		builder.Append((object?)Colour);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RacerPresentation? left, RacerPresentation? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RacerPresentation? left, RacerPresentation? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uuid__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(TeamUuid__BackingField)) * -1521134295 + EqualityComparer<MarkerShape?>.Default.GetHashCode(Shape__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Colour__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RacerPresentation);
	}

	[CompilerGenerated]
	public bool Equals(RacerPresentation? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uuid__BackingField, other.Uuid__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(TeamUuid__BackingField, other.TeamUuid__BackingField) && EqualityComparer<MarkerShape?>.Default.Equals(Shape__BackingField, other.Shape__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Colour__BackingField, other.Colour__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	[SetsRequiredMembers]
	private RacerPresentation(RacerPresentation original)
	{
		Uuid__BackingField = original.Uuid__BackingField;
		Name__BackingField = original.Name__BackingField;
		TeamUuid__BackingField = original.TeamUuid__BackingField;
		Shape__BackingField = original.Shape__BackingField;
		Colour__BackingField = original.Colour__BackingField;
	}

	public RacerPresentation()
	{
	}
}
