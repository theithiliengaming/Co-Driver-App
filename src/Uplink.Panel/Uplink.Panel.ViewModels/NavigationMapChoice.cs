using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Uplink.Panel.ViewModels;

public sealed class NavigationMapChoice(Guid Id, string Name, string Location) : IEquatable<NavigationMapChoice>
{
	[CompilerGenerated]
	private readonly Guid Id__BackingField = Id;

	[CompilerGenerated]
	private readonly string Name__BackingField = Name;

	[CompilerGenerated]
	private readonly string Location__BackingField = Location;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(NavigationMapChoice);
		}
	}

	public Guid Id
	{
		[CompilerGenerated]
		get
		{
			return Id__BackingField;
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

	public string Location
	{
		[CompilerGenerated]
		get
		{
			return Location__BackingField;
		}
	}

	public override string ToString()
	{
		if (Location.Length <= 0)
		{
			return Name;
		}
		return Name + "  ·  " + Location;
	}

	[CompilerGenerated]
	public static bool operator !=(NavigationMapChoice? left, NavigationMapChoice? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(NavigationMapChoice? left, NavigationMapChoice? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Location__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as NavigationMapChoice);
	}

	[CompilerGenerated]
	public bool Equals(NavigationMapChoice? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Guid>.Default.Equals(Id__BackingField, other.Id__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Location__BackingField, other.Location__BackingField);
			}
			return false;
		}
		return true;
	}
}
