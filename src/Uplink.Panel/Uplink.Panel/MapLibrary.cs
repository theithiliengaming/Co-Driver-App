using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using Uplink.Contracts;

namespace Uplink.Panel;

public sealed class MapLibrary
{
	private readonly string _root;

	private readonly object _gate = new object();

	private IReadOnlyList<LibraryMap> _all = Array.Empty<LibraryMap>();

	private IReadOnlyList<string> _problems = Array.Empty<string>();

	public string Shipped { get; }

	public string LocalRoot => Path.Combine(_root, "maps-local");

	public string CoreRoot => Path.Combine(_root, "maps-core");

	public string LobbyRoot => Path.Combine(_root, "maps-lobby");

	public IReadOnlyList<LibraryMap> All
	{
		get
		{
			lock (_gate)
			{
				return _all;
			}
		}
	}

	public IReadOnlyList<string> Problems
	{
		get
		{
			lock (_gate)
			{
				return _problems;
			}
		}
	}

	public IReadOnlyList<MapDefinition> Maps => MapsFor(null);

	public event Action? Changed;

	public MapLibrary(string shipped, string root)
	{
		Shipped = shipped;
		_root = root;
		Reload();
	}

	public IReadOnlyList<MapDefinition> MapsFor(string? lobby)
	{
		List<MapDefinition> list = new List<MapDefinition>();
		list.AddRange((from m in All
			group m by m.Map.Id).Select((IGrouping<Guid, LibraryMap> g) =>
		{
			LibraryMap libraryMap2;
			if (lobby != null && lobby.Length > 0)
			{
				LibraryMap libraryMap = g.FirstOrDefault((LibraryMap m) => m.Source == MapSource.Lobby && m.Lobby == lobby);
				if ((object)libraryMap != null)
				{
					libraryMap2 = libraryMap;
					goto IL_006c;
				}
			}
			libraryMap2 = g.OrderByDescending((LibraryMap m) => m.Source).First();
			goto IL_006c;
			IL_006c:
			return libraryMap2.Map;
		}).OrderBy((MapDefinition m) => m.Name, StringComparer.CurrentCultureIgnoreCase));
		return new _003C_003Ez__ReadOnlyList<MapDefinition>(list);
	}

	public MapDefinition? Find(Guid id, string? lobby = null)
	{
		IReadOnlyList<LibraryMap> all = All;
		if (lobby != null && lobby.Length > 0)
		{
			LibraryMap libraryMap = all.FirstOrDefault((LibraryMap m) => m.Source == MapSource.Lobby && m.Lobby == lobby && m.Map.Id == id);
			if ((object)libraryMap != null)
			{
				return libraryMap.Map;
			}
		}
		return (from m in all
			where m.Map.Id == id
			orderby m.Source descending
			select m).FirstOrDefault()?.Map;
	}

	public string? RevisionOf(Guid id, MapSource source, string lobby = "")
	{
		return All.FirstOrDefault((LibraryMap m) => m.Source == source && m.Lobby == lobby && m.Map.Id == id)?.Revision;
	}

	public void Reload()
	{
		List<LibraryMap> list = new List<LibraryMap>();
		List<string> problems = new List<string>();
		Read(Shipped, MapSource.Shipped, "", list, problems);
		Read(LocalRoot, MapSource.Local, "", list, problems);
		Read(CoreRoot, MapSource.Core, "", list, problems);
		if (Directory.Exists(LobbyRoot))
		{
			foreach (string item in Directory.EnumerateDirectories(LobbyRoot))
			{
				string fileName = Path.GetFileName(item);
				if (IsSafeLobby(fileName))
				{
					Read(item, MapSource.Lobby, fileName, list, problems);
				}
			}
		}
		lock (_gate)
		{
			_all = list;
			_problems = problems;
		}
		Changed?.Invoke();
	}

	private static void Read(string root, MapSource source, string lobby, List<LibraryMap> into, List<string> problems)
	{
		if (!Directory.Exists(root))
		{
			return;
		}
		MapCatalogue mapCatalogue = MapCatalogue.Read(root);
		foreach (MapProblem problem2 in mapCatalogue.Problems)
		{
			problems.Add(Path.GetFileName(problem2.Folder) + ": " + problem2.Why);
		}
		foreach (MapDefinition map in mapCatalogue.Maps)
		{
			if (!MapPackage.TryUnpack(MapPackage.FromFolder(map), out MapPackageContent content, out string problem) || (object)content == null)
			{
				problems.Add(map.Name + ": " + problem);
			}
			else
			{
				into.Add(new LibraryMap(map, source, lobby, content.Revision));
			}
		}
	}

	public bool TryKeep(byte[] package, out MapDefinition? map, out string? problem)
	{
		return TryInstall(package, LocalRoot, out map, out problem);
	}

	public bool TryDelete(Guid id, out string? problem)
	{
		bool flag = MapPackage.TryRemove(id, LocalRoot, out problem);
		if (flag)
		{
			Reload();
		}
		return flag;
	}

	public bool TryCache(byte[] package, MapSource source, string lobby, out MapDefinition? map, out string? problem)
	{
		map = null;
		string text;
		if (source != MapSource.Lobby)
		{
			if (source != MapSource.Core)
			{
				goto IL_002e;
			}
			text = CoreRoot;
		}
		else
		{
			if (!IsSafeLobby(lobby))
			{
				goto IL_002e;
			}
			text = Path.Combine(LobbyRoot, lobby);
		}
		goto IL_0030;
		IL_002e:
		text = null;
		goto IL_0030;
		IL_0030:
		string text2 = text;
		if (text2 == null)
		{
			problem = ((source == MapSource.Lobby) ? ("'" + lobby + "' is not a lobby id") : "only the Core's and a lobby's maps are copies");
			return false;
		}
		return TryInstall(package, text2, out map, out problem);
	}

	public void KeepCoreOnly(IReadOnlySet<Guid> listed)
	{
		bool flag = false;
		foreach (LibraryMap item in All.Where((LibraryMap m) => m.Source == MapSource.Core && !listed.Contains(m.Map.Id)))
		{
			flag |= MapPackage.TryRemove(item.Map.Id, CoreRoot, out string _);
		}
		if (flag)
		{
			Reload();
		}
	}

	public void KeepLobbiesOnly(IReadOnlyDictionary<string, IReadOnlySet<Guid>> lobbies)
	{
		if (!Directory.Exists(LobbyRoot))
		{
			return;
		}
		bool flag = false;
		foreach (string item in Directory.EnumerateDirectories(LobbyRoot))
		{
			string lobby = Path.GetFileName(item);
			if (!lobbies.TryGetValue(lobby, out IReadOnlySet<Guid> ids))
			{
				try
				{
					Directory.Delete(item, recursive: true);
					flag = true;
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
				continue;
			}
			foreach (LibraryMap item2 in All.Where((LibraryMap m) => m.Source == MapSource.Lobby && m.Lobby == lobby && !ids.Contains(m.Map.Id)))
			{
				flag |= MapPackage.TryRemove(item2.Map.Id, item, out string _);
			}
		}
		if (flag)
		{
			Reload();
		}
	}

	public static byte[] PackageOf(MapDefinition map)
	{
		return MapPackage.FromFolder(map);
	}

	private bool TryInstall(byte[] package, string root, out MapDefinition? map, out string? problem)
	{
		map = null;
		if (!MapPackage.TryUnpack(package, out MapPackageContent content, out problem) || (object)content == null)
		{
			return false;
		}
		if (!MapPackage.TryInstall(content, root, out map, out problem))
		{
			return false;
		}
		Reload();
		return true;
	}

	public static bool IsSafeLobby(string lobby)
	{
		int length = lobby.Length;
		if (length > 0 && length <= 64)
		{
			return SafeLobby().IsMatch(lobby);
		}
		return false;
	}

	[GeneratedRegex("^[A-Za-z0-9_-]+$")]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.15.2326")]
	private static Regex SafeLobby()
	{
		return _003CRegexGenerator_g_003EFE2124F17D5792F54F96AC0BA5F25989DF427C2E10A4637B70450402EE7F0A467__SafeLobby_0.Instance;
	}
}
