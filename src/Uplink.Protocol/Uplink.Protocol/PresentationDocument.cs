using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class PresentationDocument : IEquatable<PresentationDocument>
{
	[CompilerGenerated]
	private readonly int Revision__BackingField;

	[CompilerGenerated]
	private readonly MapSettings Map__BackingField;

	private readonly IReadOnlyList<MapBody>? _bodies;

	private readonly IReadOnlyList<TeamInfo>? _teams;

	private readonly IReadOnlyList<RacerPresentation>? _presented;

	[CompilerGenerated]
	private readonly MarkerShape DefaultShape__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PresentationDocument);
		}
	}

	public int Revision
	{
		[CompilerGenerated]
		get
		{
			return Revision__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Revision__BackingField = value;
		}
	}

	public MapSettings Map
	{
		[CompilerGenerated]
		get
		{
			return Map__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Map__BackingField = value;
		}
	}

	public IReadOnlyList<MapBody> Bodies
	{
		get
		{
			return _bodies ?? Array.Empty<MapBody>();
		}
		init
		{
			_bodies = value;
		}
	}

	public IReadOnlyList<TeamInfo> Teams
	{
		get
		{
			return _teams ?? Array.Empty<TeamInfo>();
		}
		init
		{
			_teams = value;
		}
	}

	public IReadOnlyList<RacerPresentation> Racers
	{
		get
		{
			return _presented ?? Array.Empty<RacerPresentation>();
		}
		init
		{
			_presented = value;
		}
	}

	public MarkerShape DefaultShape
	{
		[CompilerGenerated]
		get
		{
			return DefaultShape__BackingField;
		}
		[CompilerGenerated]
		init
		{
			DefaultShape__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PresentationDocument");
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
		builder.Append("Revision = ");
		builder.Append(Revision.ToString());
		builder.Append(", Map = ");
		builder.Append(Map);
		builder.Append(", Bodies = ");
		builder.Append(Bodies);
		builder.Append(", Teams = ");
		builder.Append(Teams);
		builder.Append(", Racers = ");
		builder.Append(Racers);
		builder.Append(", DefaultShape = ");
		builder.Append(DefaultShape.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PresentationDocument? left, PresentationDocument? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PresentationDocument? left, PresentationDocument? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Revision__BackingField)) * -1521134295 + EqualityComparer<MapSettings>.Default.GetHashCode(Map__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<MapBody>>.Default.GetHashCode(_bodies)) * -1521134295 + EqualityComparer<IReadOnlyList<TeamInfo>>.Default.GetHashCode(_teams)) * -1521134295 + EqualityComparer<IReadOnlyList<RacerPresentation>>.Default.GetHashCode(_presented)) * -1521134295 + EqualityComparer<MarkerShape>.Default.GetHashCode(DefaultShape__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PresentationDocument);
	}

	[CompilerGenerated]
	public bool Equals(PresentationDocument? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(Revision__BackingField, other.Revision__BackingField) && EqualityComparer<MapSettings>.Default.Equals(Map__BackingField, other.Map__BackingField) && EqualityComparer<IReadOnlyList<MapBody>>.Default.Equals(_bodies, other._bodies) && EqualityComparer<IReadOnlyList<TeamInfo>>.Default.Equals(_teams, other._teams) && EqualityComparer<IReadOnlyList<RacerPresentation>>.Default.Equals(_presented, other._presented))
			{
				return EqualityComparer<MarkerShape>.Default.Equals(DefaultShape__BackingField, other.DefaultShape__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PresentationDocument(PresentationDocument original)
	{
		Revision__BackingField = original.Revision__BackingField;
		Map__BackingField = original.Map__BackingField;
		_bodies = original._bodies;
		_teams = original._teams;
		_presented = original._presented;
		DefaultShape__BackingField = original.DefaultShape__BackingField;
	}

	public PresentationDocument()
	{
		Map__BackingField = new MapSettings();
	}
}
