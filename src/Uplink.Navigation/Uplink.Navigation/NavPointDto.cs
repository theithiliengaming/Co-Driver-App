using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Navigation;

internal sealed class NavPointDto : IEquatable<NavPointDto>
{
	[CompilerGenerated]
	private readonly string? Id__BackingField;

	[CompilerGenerated]
	private readonly string? Name__BackingField;

	[CompilerGenerated]
	private readonly string? Comment__BackingField;

	[CompilerGenerated]
	private readonly NavPointKind? Kind__BackingField;

	[CompilerGenerated]
	private readonly NavFrame? Frame__BackingField;

	[CompilerGenerated]
	private readonly string? Container__BackingField;

	[CompilerGenerated]
	private readonly double? X__BackingField;

	[CompilerGenerated]
	private readonly double? Y__BackingField;

	[CompilerGenerated]
	private readonly double? Z__BackingField;

	[CompilerGenerated]
	private readonly double? Latitude__BackingField;

	[CompilerGenerated]
	private readonly double? Longitude__BackingField;

	[CompilerGenerated]
	private readonly double? Height__BackingField;

	[CompilerGenerated]
	private readonly DateTime? SavedUtc__BackingField;

	[CompilerGenerated]
	private readonly string? Session__BackingField;

	[CompilerGenerated]
	private readonly bool? Shown__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(NavPointDto);
		}
	}

	public string? Id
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

	public string? Comment
	{
		[CompilerGenerated]
		get
		{
			return Comment__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Comment__BackingField = value;
		}
	}

	public NavPointKind? Kind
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

	public NavFrame? Frame
	{
		[CompilerGenerated]
		get
		{
			return Frame__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Frame__BackingField = value;
		}
	}

	public string? Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Container__BackingField = value;
		}
	}

	public double? X
	{
		[CompilerGenerated]
		get
		{
			return X__BackingField;
		}
		[CompilerGenerated]
		init
		{
			X__BackingField = value;
		}
	}

	public double? Y
	{
		[CompilerGenerated]
		get
		{
			return Y__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Y__BackingField = value;
		}
	}

	public double? Z
	{
		[CompilerGenerated]
		get
		{
			return Z__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Z__BackingField = value;
		}
	}

	public double? Latitude
	{
		[CompilerGenerated]
		get
		{
			return Latitude__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Latitude__BackingField = value;
		}
	}

	public double? Longitude
	{
		[CompilerGenerated]
		get
		{
			return Longitude__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Longitude__BackingField = value;
		}
	}

	public double? Height
	{
		[CompilerGenerated]
		get
		{
			return Height__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Height__BackingField = value;
		}
	}

	public DateTime? SavedUtc
	{
		[CompilerGenerated]
		get
		{
			return SavedUtc__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SavedUtc__BackingField = value;
		}
	}

	public string? Session
	{
		[CompilerGenerated]
		get
		{
			return Session__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Session__BackingField = value;
		}
	}

	public bool? Shown
	{
		[CompilerGenerated]
		get
		{
			return Shown__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Shown__BackingField = value;
		}
	}

	public NavPoint? ToPoint()
	{
		string id = Id;
		if (id == null || id.Length <= 0)
		{
			return null;
		}
		NavPoint navPoint = new NavPoint
		{
			Id = id,
			Name = (Name ?? "")
		};
		return navPoint with
		{
			Name = (Name ?? navPoint.Name),
			Comment = (Comment ?? navPoint.Comment),
			Kind = (Kind ?? navPoint.Kind),
			Frame = (Frame ?? navPoint.Frame),
			Container = (Container ?? navPoint.Container),
			X = (X ?? navPoint.X),
			Y = (Y ?? navPoint.Y),
			Z = (Z ?? navPoint.Z),
			Latitude = (Latitude ?? navPoint.Latitude),
			Longitude = (Longitude ?? navPoint.Longitude),
			Height = (Height ?? navPoint.Height),
			SavedUtc = (SavedUtc ?? navPoint.SavedUtc),
			Session = (Session ?? navPoint.Session),
			Shown = (Shown ?? navPoint.Shown)
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("NavPointDto");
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
		builder.Append(", Comment = ");
		builder.Append((object?)Comment);
		builder.Append(", Kind = ");
		builder.Append(Kind.ToString());
		builder.Append(", Frame = ");
		builder.Append(Frame.ToString());
		builder.Append(", Container = ");
		builder.Append((object?)Container);
		builder.Append(", X = ");
		builder.Append(X.ToString());
		builder.Append(", Y = ");
		builder.Append(Y.ToString());
		builder.Append(", Z = ");
		builder.Append(Z.ToString());
		builder.Append(", Latitude = ");
		builder.Append(Latitude.ToString());
		builder.Append(", Longitude = ");
		builder.Append(Longitude.ToString());
		builder.Append(", Height = ");
		builder.Append(Height.ToString());
		builder.Append(", SavedUtc = ");
		builder.Append(SavedUtc.ToString());
		builder.Append(", Session = ");
		builder.Append((object?)Session);
		builder.Append(", Shown = ");
		builder.Append(Shown.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(NavPointDto? left, NavPointDto? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(NavPointDto? left, NavPointDto? right)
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
		return ((((((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Comment__BackingField)) * -1521134295 + EqualityComparer<NavPointKind?>.Default.GetHashCode(Kind__BackingField)) * -1521134295 + EqualityComparer<NavFrame?>.Default.GetHashCode(Frame__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(X__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Y__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Z__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Latitude__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Longitude__BackingField)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(Height__BackingField)) * -1521134295 + EqualityComparer<DateTime?>.Default.GetHashCode(SavedUtc__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Session__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(Shown__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as NavPointDto);
	}

	[CompilerGenerated]
	public bool Equals(NavPointDto? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField) && EqualityComparer<string>.Default.Equals(Comment__BackingField, other.Comment__BackingField) && EqualityComparer<NavPointKind?>.Default.Equals(Kind__BackingField, other.Kind__BackingField) && EqualityComparer<NavFrame?>.Default.Equals(Frame__BackingField, other.Frame__BackingField) && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<double?>.Default.Equals(X__BackingField, other.X__BackingField) && EqualityComparer<double?>.Default.Equals(Y__BackingField, other.Y__BackingField) && EqualityComparer<double?>.Default.Equals(Z__BackingField, other.Z__BackingField) && EqualityComparer<double?>.Default.Equals(Latitude__BackingField, other.Latitude__BackingField) && EqualityComparer<double?>.Default.Equals(Longitude__BackingField, other.Longitude__BackingField) && EqualityComparer<double?>.Default.Equals(Height__BackingField, other.Height__BackingField) && EqualityComparer<DateTime?>.Default.Equals(SavedUtc__BackingField, other.SavedUtc__BackingField) && EqualityComparer<string>.Default.Equals(Session__BackingField, other.Session__BackingField))
			{
				return EqualityComparer<bool?>.Default.Equals(Shown__BackingField, other.Shown__BackingField);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private NavPointDto(NavPointDto original)
	{
		Id__BackingField = original.Id__BackingField;
		Name__BackingField = original.Name__BackingField;
		Comment__BackingField = original.Comment__BackingField;
		Kind__BackingField = original.Kind__BackingField;
		Frame__BackingField = original.Frame__BackingField;
		Container__BackingField = original.Container__BackingField;
		X__BackingField = original.X__BackingField;
		Y__BackingField = original.Y__BackingField;
		Z__BackingField = original.Z__BackingField;
		Latitude__BackingField = original.Latitude__BackingField;
		Longitude__BackingField = original.Longitude__BackingField;
		Height__BackingField = original.Height__BackingField;
		SavedUtc__BackingField = original.SavedUtc__BackingField;
		Session__BackingField = original.Session__BackingField;
		Shown__BackingField = original.Shown__BackingField;
	}

	public NavPointDto()
	{
	}
}
