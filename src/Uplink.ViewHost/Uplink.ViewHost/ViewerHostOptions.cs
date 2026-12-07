using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.ViewHost;

public sealed class ViewerHostOptions : IEquatable<ViewerHostOptions>
{
	[CompilerGenerated]
	private readonly int Port__BackingField;

	[CompilerGenerated]
	private readonly string? ViewerRoot__BackingField;

	[CompilerGenerated]
	private readonly string? MapsRoot__BackingField = Path.Combine(AppContext.BaseDirectory, "maps");

	[CompilerGenerated]
	private readonly TimeSpan KeepAlive__BackingField = TimeSpan.FromSeconds(15L);

	[CompilerGenerated]
	private readonly TimeSpan Retry__BackingField = TimeSpan.FromSeconds(2L);

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ViewerHostOptions);
		}
	}

	public int Port
	{
		[CompilerGenerated]
		get
		{
			return Port__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Port__BackingField = value;
		}
	}

	public string BindAddress => "127.0.0.1";

	public string? ViewerRoot
	{
		[CompilerGenerated]
		get
		{
			return ViewerRoot__BackingField;
		}
	}

	public string? MapsRoot
	{
		[CompilerGenerated]
		get
		{
			return MapsRoot__BackingField;
		}
	}

	public TimeSpan KeepAlive
	{
		[CompilerGenerated]
		get
		{
			return KeepAlive__BackingField;
		}
	}

	public TimeSpan Retry
	{
		[CompilerGenerated]
		get
		{
			return Retry__BackingField;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ViewerHostOptions");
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
		builder.Append("Port = ");
		builder.Append(Port.ToString());
		builder.Append(", BindAddress = ");
		builder.Append((object?)"127.0.0.1");
		builder.Append(", ViewerRoot = ");
		builder.Append((object?)ViewerRoot);
		builder.Append(", MapsRoot = ");
		builder.Append((object?)MapsRoot);
		builder.Append(", KeepAlive = ");
		builder.Append(KeepAlive.ToString());
		builder.Append(", Retry = ");
		builder.Append(Retry.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ViewerHostOptions? left, ViewerHostOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ViewerHostOptions? left, ViewerHostOptions? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Port__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ViewerRoot__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MapsRoot__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(KeepAlive__BackingField)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(Retry__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ViewerHostOptions);
	}

	[CompilerGenerated]
	public bool Equals(ViewerHostOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(Port__BackingField, other.Port__BackingField) && EqualityComparer<string>.Default.Equals(ViewerRoot__BackingField, other.ViewerRoot__BackingField) && EqualityComparer<string>.Default.Equals(MapsRoot__BackingField, other.MapsRoot__BackingField) && EqualityComparer<TimeSpan>.Default.Equals(KeepAlive__BackingField, other.KeepAlive__BackingField))
			{
				return EqualityComparer<TimeSpan>.Default.Equals(Retry__BackingField, other.Retry__BackingField);
			}
			return false;
		}
		return true;
	}
}
