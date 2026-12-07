using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Protocol;

public sealed class MapSettings : IEquatable<MapSettings>
{
	[CompilerGenerated]
	private readonly double SizeKm__BackingField;

	[CompilerGenerated]
	private readonly bool ShowBodies__BackingField;

	[CompilerGenerated]
	private readonly int WireframeDetail__BackingField;

	[CompilerGenerated]
	private readonly string? ContainersFile__BackingField;

	[CompilerGenerated]
	private readonly string? ContainersStatus__BackingField;

	private readonly IReadOnlyList<string>? _models;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(MapSettings);
		}
	}

	public double SizeKm
	{
		[CompilerGenerated]
		get
		{
			return SizeKm__BackingField;
		}
		[CompilerGenerated]
		init
		{
			SizeKm__BackingField = value;
		}
	}

	public bool ShowBodies
	{
		[CompilerGenerated]
		get
		{
			return ShowBodies__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ShowBodies__BackingField = value;
		}
	}

	public int WireframeDetail
	{
		[CompilerGenerated]
		get
		{
			return WireframeDetail__BackingField;
		}
		[CompilerGenerated]
		init
		{
			WireframeDetail__BackingField = value;
		}
	}

	public string? ContainersFile
	{
		[CompilerGenerated]
		get
		{
			return ContainersFile__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ContainersFile__BackingField = value;
		}
	}

	public string? ContainersStatus
	{
		[CompilerGenerated]
		get
		{
			return ContainersStatus__BackingField;
		}
		[CompilerGenerated]
		init
		{
			ContainersStatus__BackingField = value;
		}
	}

	public IReadOnlyList<string> Models
	{
		get
		{
			return _models ?? Array.Empty<string>();
		}
		init
		{
			_models = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MapSettings");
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
		builder.Append("SizeKm = ");
		builder.Append(SizeKm.ToString());
		builder.Append(", ShowBodies = ");
		builder.Append(ShowBodies.ToString());
		builder.Append(", WireframeDetail = ");
		builder.Append(WireframeDetail.ToString());
		builder.Append(", ContainersFile = ");
		builder.Append((object?)ContainersFile);
		builder.Append(", ContainersStatus = ");
		builder.Append((object?)ContainersStatus);
		builder.Append(", Models = ");
		builder.Append(Models);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MapSettings? left, MapSettings? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MapSettings? left, MapSettings? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(SizeKm__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ShowBodies__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(WireframeDetail__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ContainersFile__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ContainersStatus__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_models);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MapSettings);
	}

	[CompilerGenerated]
	public bool Equals(MapSettings? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<double>.Default.Equals(SizeKm__BackingField, other.SizeKm__BackingField) && EqualityComparer<bool>.Default.Equals(ShowBodies__BackingField, other.ShowBodies__BackingField) && EqualityComparer<int>.Default.Equals(WireframeDetail__BackingField, other.WireframeDetail__BackingField) && EqualityComparer<string>.Default.Equals(ContainersFile__BackingField, other.ContainersFile__BackingField) && EqualityComparer<string>.Default.Equals(ContainersStatus__BackingField, other.ContainersStatus__BackingField))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(_models, other._models);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MapSettings(MapSettings original)
	{
		SizeKm__BackingField = original.SizeKm__BackingField;
		ShowBodies__BackingField = original.ShowBodies__BackingField;
		WireframeDetail__BackingField = original.WireframeDetail__BackingField;
		ContainersFile__BackingField = original.ContainersFile__BackingField;
		ContainersStatus__BackingField = original.ContainersStatus__BackingField;
		_models = original._models;
	}

	public MapSettings()
	{
		SizeKm__BackingField = 400.0;
		ShowBodies__BackingField = true;
		WireframeDetail__BackingField = 16;
	}
}
