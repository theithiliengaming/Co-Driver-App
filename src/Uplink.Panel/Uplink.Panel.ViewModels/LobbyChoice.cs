using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Uplink.Panel.ViewModels;

public sealed class LobbyChoice(string Id, string Name) : IEquatable<LobbyChoice>
{
	[CompilerGenerated]
	private readonly string Id__BackingField = Id;

	[CompilerGenerated]
	private readonly string Name__BackingField = Name;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(LobbyChoice);
		}
	}

	public string Id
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

	public override string ToString()
	{
		return Name;
	}

	[CompilerGenerated]
	public static bool operator !=(LobbyChoice? left, LobbyChoice? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LobbyChoice? left, LobbyChoice? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Id__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LobbyChoice);
	}

	[CompilerGenerated]
	public bool Equals(LobbyChoice? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Id__BackingField, other.Id__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField);
			}
			return false;
		}
		return true;
	}
}
