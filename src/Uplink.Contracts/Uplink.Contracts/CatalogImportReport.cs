using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Uplink.Contracts;

public sealed class CatalogImportReport(int Imported, int Skipped, string? Error) : IEquatable<CatalogImportReport>
{
	[CompilerGenerated]
	private readonly int Imported__BackingField = Imported;

	[CompilerGenerated]
	private readonly int Skipped__BackingField = Skipped;

	[CompilerGenerated]
	private readonly string? Error__BackingField = Error;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CatalogImportReport);
		}
	}

	public int Imported
	{
		[CompilerGenerated]
		get
		{
			return Imported__BackingField;
		}
	}

	public int Skipped
	{
		[CompilerGenerated]
		get
		{
			return Skipped__BackingField;
		}
	}

	public string? Error
	{
		[CompilerGenerated]
		get
		{
			return Error__BackingField;
		}
	}

	public override string ToString()
	{
		if (Error == null)
		{
			if (Skipped == 0)
			{
				return $"{Imported} containers";
			}
			return $"{Imported} containers, {Skipped} rows skipped";
		}
		return Error;
	}

	[CompilerGenerated]
	public static bool operator !=(CatalogImportReport? left, CatalogImportReport? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CatalogImportReport? left, CatalogImportReport? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Imported__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Skipped__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Error__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CatalogImportReport);
	}

	[CompilerGenerated]
	public bool Equals(CatalogImportReport? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(Imported__BackingField, other.Imported__BackingField) && EqualityComparer<int>.Default.Equals(Skipped__BackingField, other.Skipped__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(Error__BackingField, other.Error__BackingField);
			}
			return false;
		}
		return true;
	}
}
