using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Contracts;

public sealed class MapPoint : IEquatable<MapPoint>
{
	[CompilerGenerated]
	private readonly string Id__BackingField;

	[CompilerGenerated]
	private readonly string Name__BackingField;

	[CompilerGenerated]
	private readonly string Type__BackingField;

	[CompilerGenerated]
	private readonly string Mode__BackingField;

	[CompilerGenerated]
	private readonly string Show__BackingField;

	[CompilerGenerated]
	private readonly double[] LocalKm__BackingField;

	[CompilerGenerated]
	private readonly MapGate? Gate__BackingField;

	[CompilerGenerated]
	private readonly MapArea? Area__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapPoint);
		}
	}

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return Id__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Id__BackingField = value;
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

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return Type__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Type__BackingField = value;
		}
	}

	public string Mode
	{
		[CompilerGenerated]
		get
		{
			return Mode__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Mode__BackingField = value;
		}
	}

	public string Show
	{
		[CompilerGenerated]
		get
		{
			return Show__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Show__BackingField = value;
		}
	}

	public double[] LocalKm
	{
		[CompilerGenerated]
		get
		{
			return LocalKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LocalKm__BackingField = value;
		}
	}

	public MapGate? Gate
	{
		[CompilerGenerated]
		get
		{
			return Gate__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Gate__BackingField = value;
		}
	}

	public MapArea? Area
	{
		[CompilerGenerated]
		get
		{
			return Area__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Area__BackingField = value;
		}
	}

	public MapPoint(string Id, string Name, string Type, string Mode, string Show, double[] LocalKm, MapGate? Gate = null, MapArea? Area = null)
	{
		this.Id__BackingField = Id;
		this.Name__BackingField = Name;
		this.Type__BackingField = Type;
		this.Mode__BackingField = Mode;
		this.Show__BackingField = Show;
		this.LocalKm__BackingField = LocalKm;
		this.Gate__BackingField = Gate;
		this.Area__BackingField = Area;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapPoint");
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
		builder.Append("Id = ");
		builder.Append((object?)Id);
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Type = ");
		builder.Append((object?)Type);
		builder.Append(", Mode = ");
		builder.Append((object?)Mode);
		builder.Append(", Show = ");
		builder.Append((object?)Show);
		builder.Append(", LocalKm = ");
		builder.Append(LocalKm);
		builder.Append(", Gate = ");
		builder.Append(Gate);
		builder.Append(", Area = ");
		builder.Append(Area);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapPoint? left, MapPoint? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapPoint? left, MapPoint? right)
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
		return (((((((EqualityComparer<System.Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Mode__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Show__BackingField)) * -1521134295 + EqualityComparer<double[]>.Default.GetHashCode(LocalKm__BackingField)) * -1521134295 + EqualityComparer<MapGate>.Default.GetHashCode(Gate__BackingField)) * -1521134295 + EqualityComparer<MapArea>.Default.GetHashCode(Area__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapPoint);
	}

	[CompilerGenerated]
	public bool Equals(MapPoint? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Type__BackingField, other.Type__BackingField) && EqualityComparer<string>.Default.Equals(Mode__BackingField, other.Mode__BackingField) && EqualityComparer<string>.Default.Equals(Show__BackingField, other.Show__BackingField) && EqualityComparer<double[]>.Default.Equals(LocalKm__BackingField, other.LocalKm__BackingField) && EqualityComparer<MapGate>.Default.Equals(Gate__BackingField, other.Gate__BackingField))
			{
				return EqualityComparer<MapArea>.Default.Equals(Area__BackingField, other.Area__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapPoint(MapPoint original)
	{
		Id__BackingField = original.Id__BackingField;
		Name__BackingField = original.Name__BackingField;
		Type__BackingField = original.Type__BackingField;
		Mode__BackingField = original.Mode__BackingField;
		Show__BackingField = original.Show__BackingField;
		LocalKm__BackingField = original.LocalKm__BackingField;
		Gate__BackingField = original.Gate__BackingField;
		Area__BackingField = original.Area__BackingField;
	}
}
