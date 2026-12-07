using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Uplink.Recording;

public sealed class RunRef : IEquatable<RunRef>
{
	[CompilerGenerated]
	private readonly string? Directory__BackingField;

	[CompilerGenerated]
	private readonly string? RunsRoot__BackingField;

	[CompilerGenerated]
	private readonly RunVisibility Visibility__BackingField;

	[CompilerGenerated]
	private readonly string? RunId__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RunRef);
		}
	}

	public string? Directory
	{
		[CompilerGenerated]
		get
		{
			return Directory__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Directory__BackingField = value;
		}
	}

	public string? RunsRoot
	{
		[CompilerGenerated]
		get
		{
			return RunsRoot__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunsRoot__BackingField = value;
		}
	}

	public RunVisibility Visibility
	{
		[CompilerGenerated]
		get
		{
			return Visibility__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Visibility__BackingField = value;
		}
	}

	public string? RunId
	{
		[CompilerGenerated]
		get
		{
			return RunId__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunId__BackingField = value;
		}
	}

	public static RunRef Folder(string directory)
	{
		return new RunRef
		{
			Directory = directory
		};
	}

	public static RunRef Named(string runsRoot, RunVisibility visibility, string runId)
	{
		return new RunRef
		{
			RunsRoot = runsRoot,
			Visibility = visibility,
			RunId = runId
		};
	}

	public static RunRef Parse(string pathOrRunId, string runsRoot, RunVisibility visibility = RunVisibility.Public)
	{
		if (System.IO.Directory.Exists(pathOrRunId) && System.IO.Directory.EnumerateFiles(pathOrRunId, "*.csv").Any())
		{
			return Folder(pathOrRunId);
		}
		return Named(runsRoot, visibility, pathOrRunId);
	}

	public IReadOnlyList<string> Files()
	{
		string directory = Directory;
		if (directory == null || directory.Length <= 0)
		{
			string runsRoot = RunsRoot;
			if (runsRoot != null && runsRoot.Length > 0)
			{
				string runId = RunId;
				if (runId != null && runId.Length > 0)
				{
					return RunLayout.FilesOf(runsRoot, Visibility, runId);
				}
			}
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		list.AddRange(CsvRunReader.EnumerateHourFiles(directory));
		return new _003C_003Ez__ReadOnlyList<string>(list);
	}

	public string Describe()
	{
		string directory = Directory;
		string? text;
		if (directory == null || directory.Length <= 0)
		{
			text = RunId;
			if (text == null)
			{
				return "(unnamed)";
			}
		}
		else
		{
			text = Path.GetFileName(directory.TrimEnd('\\', '/'));
		}
		return text;
	}

	public override string ToString()
	{
		return Describe();
	}

	[CompilerGenerated]
	public static bool operator !=(RunRef? left, RunRef? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RunRef? left, RunRef? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Directory__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunsRoot__BackingField)) * -1521134295 + EqualityComparer<RunVisibility>.Default.GetHashCode(Visibility__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunId__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RunRef);
	}

	[CompilerGenerated]
	public bool Equals(RunRef? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Directory__BackingField, other.Directory__BackingField) && EqualityComparer<string>.Default.Equals(RunsRoot__BackingField, other.RunsRoot__BackingField) && EqualityComparer<RunVisibility>.Default.Equals(Visibility__BackingField, other.Visibility__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(RunId__BackingField, other.RunId__BackingField);
			}
			return false;
		}
		return true;
	}
}
