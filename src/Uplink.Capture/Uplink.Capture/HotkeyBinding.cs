using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Uplink.Capture;

public sealed class HotkeyBinding : IEquatable<HotkeyBinding>
{
	[CompilerGenerated]
	private readonly string Key__BackingField = "F9";

	[CompilerGenerated]
	private readonly HotkeyModifiers Modifiers__BackingField = HotkeyModifiers.Control;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HotkeyBinding);
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return Key__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Key__BackingField = value;
		}
	}

	public HotkeyModifiers Modifiers
	{
		[CompilerGenerated]
		get
		{
			return Modifiers__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Modifiers__BackingField = value;
		}
	}

	public override string ToString()
	{
		return HotkeyService.Format(this);
	}

	[CompilerGenerated]
	public static bool operator !=(HotkeyBinding? left, HotkeyBinding? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HotkeyBinding? left, HotkeyBinding? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Key__BackingField)) * -1521134295 + EqualityComparer<HotkeyModifiers>.Default.GetHashCode(Modifiers__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HotkeyBinding);
	}

	[CompilerGenerated]
	public bool Equals(HotkeyBinding? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Key__BackingField, other.Key__BackingField))
			{
				return EqualityComparer<HotkeyModifiers>.Default.Equals(Modifiers__BackingField, other.Modifiers__BackingField);
			}
			return false;
		}
		return true;
	}
}
