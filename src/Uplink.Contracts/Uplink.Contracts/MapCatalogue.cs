using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Uplink.Contracts;

public sealed class MapCatalogue
{
	[CompilerGenerated]
	private readonly string Root__BackingField;

	public IReadOnlyList<MapDefinition> Maps { get; }

	public IReadOnlyList<MapProblem> Problems { get; }

	private MapCatalogue(string root, IReadOnlyList<MapDefinition> maps, IReadOnlyList<MapProblem> problems)
	{
		Root__BackingField = root;
		Maps = maps;
		Problems = problems;
	}

	public static MapCatalogue Read(string root)
	{
		List<MapDefinition> list = new List<MapDefinition>();
		List<MapProblem> list2 = new List<MapProblem>();
		if (Directory.Exists(root))
		{
			foreach (string item in Directory.GetDirectories(root).Order(StringComparer.Ordinal))
			{
				string path = Path.Combine(item, "map.json");
				if (File.Exists(path))
				{
					if (MapFile.TryRead(path, out MapDefinition map, out string problem) && (object)map != null)
					{
						list.Add(map);
					}
					else
					{
						list2.Add(new MapProblem(Path.GetFileName(item), problem ?? "unreadable"));
					}
				}
			}
		}
		Dictionary<Guid, MapDefinition> dictionary = new Dictionary<Guid, MapDefinition>();
		List<MapDefinition> list3 = new List<MapDefinition>();
		foreach (MapDefinition item2 in list)
		{
			if (dictionary.TryGetValue(item2.Id, out var value))
			{
				list2.Add(new MapProblem(Path.GetFileName(item2.Directory), $"has the same id as '{Path.GetFileName(value.Directory)}' ({item2.Id}); a race names a " + "map by its id, so two of them would put two operators on different places"));
			}
			else
			{
				dictionary[item2.Id] = item2;
				list3.Add(item2);
			}
		}
		list3.Sort((MapDefinition a, MapDefinition b) =>
		{
			int num = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
			return (num == 0) ? a.Id.CompareTo(b.Id) : num;
		});
		return new MapCatalogue(root, list3, list2);
	}

	public MapDefinition? Find(Guid id)
	{
		foreach (MapDefinition map in Maps)
		{
			if (map.Id == id)
			{
				return map;
			}
		}
		return null;
	}
}
