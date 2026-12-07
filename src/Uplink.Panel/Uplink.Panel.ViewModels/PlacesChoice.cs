using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Uplink.Panel.ViewModels;

public sealed class PlacesChoice(string Container, string Name, int Places) : IEquatable<PlacesChoice>
{
	[CompilerGenerated]
	private readonly string Container__BackingField = Container;

	[CompilerGenerated]
	private readonly string Name__BackingField = Name;

	[CompilerGenerated]
	private readonly int Places__BackingField = Places;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PlacesChoice);
		}
	}

	public string Container
	{
		[CompilerGenerated]
		get
		{
			return Container__BackingField;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Name__BackingField;
		}
	}

	public int Places
	{
		[CompilerGenerated]
		get
		{
			return Places__BackingField;
		}
	}

	public string Label => $"{Name} - {Places.ToString(CultureInfo.InvariantCulture)} place{((Places == 1) ? "" : "s")}";

	public override string ToString()
	{
		return Label;
	}

	[CompilerGenerated]
	public static bool operator !=(PlacesChoice? left, PlacesChoice? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PlacesChoice? left, PlacesChoice? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Container__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Places__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PlacesChoice);
	}

	[CompilerGenerated]
	public bool Equals(PlacesChoice? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Container__BackingField, other.Container__BackingField) && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
			{
				return EqualityComparer<int>.Default.Equals(Places__BackingField, other.Places__BackingField);
			}
			return false;
		}
		return true;
	}
}
