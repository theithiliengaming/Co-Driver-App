using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Uplink.Contracts;

public sealed class ContainerCatalog
{
	private readonly List<ContainerEntry> _entries;

	public static ContainerCatalog Empty { get; } = new ContainerCatalog(new List<ContainerEntry>());

	public IReadOnlyList<ContainerEntry> Entries => _entries;

	public static string DefaultPath { get; } = Path.Combine(AppContext.BaseDirectory, "Assets", "sc_containers.csv");

	private ContainerCatalog(List<ContainerEntry> entries)
	{
		_entries = entries;
	}

	public static ContainerCatalog LoadObjectContainers(string path, out CatalogImportReport report)
	{
		using StreamReader reader = new StreamReader(path);
		return Parse(reader, out report);
	}

	/// <summary>
	/// This list with <paramref name="added"/> laid over it. A row for a body already here (same classification, or same
	/// system and internal name) updates it: what the added row fills in wins, what it leaves blank or 0 is kept.
	/// Any other row is added.
	/// </summary>
	public ContainerCatalog With(ContainerCatalog added)
	{
		List<ContainerEntry> list = new List<ContainerEntry>(_entries);
		foreach (ContainerEntry a in added._entries)
		{
			int at = string.IsNullOrEmpty(a.Classification) ? -1 : list.FindIndex(e => string.Equals(e.Classification, a.Classification, StringComparison.OrdinalIgnoreCase));
			if (at < 0)
			{
				at = list.FindIndex(e => string.Equals(e.System, a.System, StringComparison.OrdinalIgnoreCase) && string.Equals(e.InternalName, a.InternalName, StringComparison.OrdinalIgnoreCase)
					&& string.Equals(e.Name, a.Name, StringComparison.OrdinalIgnoreCase));
			}
			if (at < 0)
			{
				list.Add(a);
				continue;
			}
			ContainerEntry old = list[at];
			bool placed = a.CentreX != 0.0 || a.CentreY != 0.0 || a.CentreZ != 0.0;
			// Spin speed and offset only mean something together.
			bool turned = a.RotationSpeedHours != 0.0 || a.RotationAdjustmentDegrees != 0.0;
			list[at] = new ContainerEntry
			{
				System = old.System,
				Type = a.Type.Length > 0 ? a.Type : old.Type,
				Name = a.Name,
				InternalName = a.InternalName,
				CentreX = placed ? a.CentreX : old.CentreX,
				CentreY = placed ? a.CentreY : old.CentreY,
				CentreZ = placed ? a.CentreZ : old.CentreZ,
				BodyRadius = a.BodyRadius > 0.0 ? a.BodyRadius : old.BodyRadius,
				OrbitalMarkerRadius = a.OrbitalMarkerRadius > 0.0 ? a.OrbitalMarkerRadius : old.OrbitalMarkerRadius,
				RotationSpeedHours = turned ? a.RotationSpeedHours : old.RotationSpeedHours,
				RotationAdjustmentDegrees = turned ? a.RotationAdjustmentDegrees : old.RotationAdjustmentDegrees,
				Id = a.Id ?? old.Id,
				Classification = string.IsNullOrEmpty(old.Classification) ? a.Classification : old.Classification,
				RootId = a.RootId ?? old.RootId
			};
		}
		return new ContainerCatalog(list);
	}

	/// <summary>
	/// The list that ships with the app with each of the player's files laid over it, in order. A file that is missing or
	/// can't be read is left out and named in <paramref name="notes"/>; the rest still count.
	/// </summary>
	public static ContainerCatalog LoadAll(string shippedPath, IEnumerable<string> files, out List<string> notes)
	{
		notes = new List<string>();
		ContainerCatalog all = Empty;
		foreach (string path in new[] { shippedPath }.Concat(files))
		{
			string name = Path.GetFileName(path);
			try
			{
				if (!File.Exists(path))
				{
					notes.Add(name + ": not found");
					continue;
				}
				ContainerCatalog one = LoadObjectContainers(path, out CatalogImportReport report);
				notes.Add(name + ": " + (report.Error ?? one.Entries.Count + " places"));
				all = ReferenceEquals(all, Empty) ? one : all.With(one);
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
			{
				notes.Add(name + ": could not be read (" + ex.Message + ")");
			}
		}
		return all;
	}

	/// <summary>The player's own list files, as the one settings value holds them ("|" can't be in a Windows path).</summary>
	public static List<string> SplitPaths(string? setting)
	{
		return (setting ?? "").Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	public static string JoinPaths(IEnumerable<string> paths)
	{
		return string.Join("|", SplitPaths(string.Join("|", paths)));
	}

	public static ContainerCatalog Parse(TextReader reader, out CatalogImportReport report)
	{
		List<ContainerEntry> list = new List<ContainerEntry>();
		int num = 0;
		string text = reader.ReadLine();
		if (text == null)
		{
			report = new CatalogImportReport(0, 0, "the file is empty");
			return Empty;
		}
		char delimiter = DetectDelimiter(text);
		List<string> header = Split(text, delimiter);
		int num2 = Column(new string[1] { "System" });
		int index = Column(new string[1] { "Type" });
		int num3 = Column(new string[1] { "ObjectContainer" });
		int num4 = Column(new string[1] { "InternalName" });
		int index2 = Column(new string[2] { "XCoord", "X-Coord" });
		int index3 = Column(new string[2] { "YCoord", "Y-Coord" });
		int index4 = Column(new string[2] { "ZCoord", "Z-Coord" });
		int index5 = Column(new string[1] { "BodyRadius" });
		int index6 = Column(new string[1] { "OrbitalMarkerRadius" });
		int index7 = Column(new string[1] { "RotationSpeedX" });
		int index8 = Column(new string[1] { "RotationAdjustmentX" });
		int index9 = Column(new string[1] { "ID" });
		int index10 = Column(new string[1] { "Classification" });
		int index11 = Column(new string[1] { "RootId" });
		if (num3 < 0 || num4 < 0 || num2 < 0)
		{
			report = new CatalogImportReport(0, 0, "this does not look like Object Containers.csv - it needs System, ObjectContainer and InternalName columns");
			return Empty;
		}
		string text2;
		while ((text2 = reader.ReadLine()) != null)
		{
			if (text2.Length == 0)
			{
				continue;
			}
			List<string> list2 = Split(text2, delimiter);
			if (list2.Count <= num4)
			{
				num++;
				continue;
			}
			string text3 = list2[num4].Trim();
			string text4 = list2[num3].Trim();
			if (text3.Length == 0 || text4.Length == 0)
			{
				num++;
				continue;
			}
			list.Add(new ContainerEntry
			{
				System = Get(list2, num2),
				Type = Get(list2, index),
				Name = text4,
				InternalName = text3,
				CentreX = Number(list2, index2),
				CentreY = Number(list2, index3),
				CentreZ = Number(list2, index4),
				BodyRadius = Number(list2, index5),
				OrbitalMarkerRadius = Number(list2, index6),
				RotationSpeedHours = Number(list2, index7),
				RotationAdjustmentDegrees = Number(list2, index8),
				Id = Integer(list2, index9),
				Classification = Get(list2, index10),
				RootId = Integer(list2, index11)
			});
		}
		report = new CatalogImportReport(list.Count, num, null);
		return new ContainerCatalog(list);
		int Column(params string[] names)
		{
			foreach (string value in names)
			{
				for (int j = 0; j < header.Count; j++)
				{
					if (header[j].Trim().Equals(value, StringComparison.OrdinalIgnoreCase))
					{
						return j;
					}
				}
			}
			return -1;
		}
	}

	private static char DetectDelimiter(string headerLine)
	{
		if (headerLine.Count((char c) => c == ';') <= headerLine.Count((char c) => c == ','))
		{
			return ',';
		}
		return ';';
	}

	private static List<string> Split(string line, char delimiter)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			if (flag)
			{
				if (c == '"')
				{
					if (i + 1 < line.Length && line[i + 1] == '"')
					{
						stringBuilder.Append('"');
						i++;
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			else if (c == '"')
			{
				flag = true;
			}
			else if (c == delimiter)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		list.Add(stringBuilder.ToString());
		return list;
	}

	private static string Get(List<string> fields, int index)
	{
		if (index < 0 || index >= fields.Count)
		{
			return "";
		}
		return fields[index].Trim();
	}

	private static int? Integer(List<string> fields, int index)
	{
		string text = Get(fields, index);
		if (text.Length <= 0 || !int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	private static double Number(List<string> fields, int index)
	{
		string text = Get(fields, index);
		if (text.Length == 0)
		{
			return 0.0;
		}
		if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		if (double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			return result;
		}
		return 0.0;
	}
}
