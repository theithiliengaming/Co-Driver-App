using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Core.Maps;

/// <summary>One map the Core can hand out: its definition, its packed bytes, and who shared it.</summary>
public sealed record HeldMap(MapDefinition Map, byte[] Package, string Revision, string SharedBy, string SharedByName, string? Lobby)
{
	public MapSummary Summary() => new()
	{
		Id = Map.Id,
		Name = Map.Name,
		Location = Map.Location,
		RangeKm = Map.RangeKm,
		Kind = Map.Kind == MapKind.Body ? "body" : "station",
		Revision = Revision,
		Bytes = Package.LongLength,
		SharedBy = SharedBy,
		SharedByName = SharedByName,
		Points = Map.Points.Select(p => new MapPointSummary { Id = p.Id, Name = p.Name, Type = p.Type, IsGate = p.Gate != null }).ToList()
	};

	/// <summary>The gates of this map, in file order. The last one is the finish line.</summary>
	public IReadOnlyList<GateGeometry> Gates() => Map.Points.Select(GateGeometry.From).OfType<GateGeometry>().ToList();
}

/// <summary>
/// The Core's maps. "Core maps" live in data/maps/&lt;folder&gt;/map.json and are offered to every
/// racer - these are the official Interstellar tracks, old and new. "Lobby maps" are uploaded by a
/// lobby's members from their own Uplink and live in data/lobby-maps/&lt;lobby&gt;/.
/// </summary>
public sealed class MapLibrary
{
	public const int MaxPackageBytes = 32 * 1024 * 1024;
	private readonly CoreOptions _options;
	private readonly object _gate = new();
	private Dictionary<Guid, HeldMap> _core = new();
	private readonly Dictionary<string, Dictionary<Guid, HeldMap>> _lobbies = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Upload> _uploads = new(StringComparer.Ordinal);
	private readonly ILogger _log;

	private sealed class Upload
	{
		public required string Owner;
		public required string Lobby;
		public required MemoryStream Bytes;
		public long Total;
		public DateTime Touched = DateTime.UtcNow;
	}

	public MapLibrary(CoreOptions options, ILogger<MapLibrary> log)
	{
		_options = options;
		_log = log;
		Directory.CreateDirectory(CoreRoot);
		Directory.CreateDirectory(LobbyRoot);
		ReloadCore();
	}

	public string CoreRoot => _options.PathIn("maps");
	private string LobbyRoot => _options.PathIn("lobby-maps");

	public event Action? CoreMapsChanged;

	public void ReloadCore()
	{
		var catalogue = MapCatalogue.Read(CoreRoot);
		foreach (var problem in catalogue.Problems) _log.LogWarning("map {Folder} skipped: {Why}", problem.Folder, problem.Why);
		var next = new Dictionary<Guid, HeldMap>();
		foreach (var map in catalogue.Maps)
		{
			try
			{
				var package = MapPackage.FromFolder(map);
				MapPackage.TryUnpack(package, out var content, out _);
				var (by, byName) = SharedBy(map.Directory);
				next[map.Id] = new HeldMap(map, package, content?.Revision ?? "", by ?? "core", byName ?? _options.Label, null);
			}
			catch (Exception ex)
			{
				_log.LogWarning("map {Name} could not be packed: {Message}", map.Name, ex.Message);
			}
		}
		lock (_gate) _core = next;
		_log.LogInformation("{Count} core maps loaded from {Root}", next.Count, CoreRoot);
		CoreMapsChanged?.Invoke();
	}

	/// <summary>Who sent a track (the .shared-by file next to its map.json), or nulls for one put there by hand.</summary>
	private static (string? Uuid, string? Name) SharedBy(string directory)
	{
		try
		{
			string file = Path.Combine(directory, ".shared-by");
			if (!File.Exists(file)) return (null, null);
			string[] lines = File.ReadAllLines(file);
			return (lines.ElementAtOrDefault(0), lines.ElementAtOrDefault(1));
		}
		catch (IOException) { return (null, null); }
	}

	public IReadOnlyList<HeldMap> CoreMaps { get { lock (_gate) return _core.Values.OrderBy(m => m.Map.Name).ToList(); } }

	public IReadOnlyList<HeldMap> LobbyMaps(string lobby)
	{
		lock (_gate) return LoadLobbyLocked(lobby).Values.OrderBy(m => m.Map.Name).ToList();
	}

	public HeldMap? Find(Guid id, string? lobby = null)
	{
		lock (_gate)
		{
			if (!string.IsNullOrEmpty(lobby) && LoadLobbyLocked(lobby).TryGetValue(id, out var shared)) return shared;
			return _core.GetValueOrDefault(id);
		}
	}

	public MapPackageChunk Serve(MapPackageRequest request)
	{
		var held = Find(request.MapId, request.Lobby);
		if (held == null)
			return new MapPackageChunk { RequestId = request.RequestId, MapId = request.MapId, Error = "the Core has no such map" };
		if (!string.IsNullOrEmpty(request.Revision) && request.Offset > 0 && request.Revision != held.Revision)
			return new MapPackageChunk { RequestId = request.RequestId, MapId = request.MapId, Revision = held.Revision, Error = "the map changed" };
		var offset = Math.Clamp(request.Offset, 0, held.Package.LongLength);
		var length = (int)Math.Min(Math.Clamp(request.MaxBytes, 1024, 196608), held.Package.LongLength - offset);
		return new MapPackageChunk
		{
			RequestId = request.RequestId,
			MapId = request.MapId,
			Revision = held.Revision,
			Offset = offset,
			TotalBytes = held.Package.LongLength,
			Data = Convert.ToBase64String(held.Package, (int)offset, length)
		};
	}

	/// <summary>A chunk of a map a racer is sharing into a lobby, or a request to take one out.</summary>
	public (MapUploadAnswer Answer, bool LobbyChanged) Receive(MapUpload upload, string uploader, string uploaderName, Func<string, bool> mayShareInto, Func<string, Guid, bool> mayRemove)
	{
		MapUploadAnswer Fail(string why) => new() { RequestId = upload.RequestId, UploadId = upload.UploadId, Error = why };
		var lobby = upload.Lobby;
		bool library = lobby == MapUpload.RaceControlLibrary;
		if (!library && (string.IsNullOrEmpty(lobby) || !Topics.IsValidScopeId(lobby))) return (Fail("maps are shared into a lobby, or sent to Race Control's Track Library"), false);
		if (!mayShareInto(lobby)) return (Fail(library ? "only event staff (with a staff key) can send routes to Race Control" : "you are not in that lobby"), false);
		string dir = library ? CoreRoot : LobbyDir(lobby);

		if (upload.Remove is { } removeId)
		{
			if (!mayRemove(lobby, removeId)) return (Fail(library ? "only whoever sent a track, or a moderator, may take it out" : "only whoever shared a map, or the lobby's host, may take it out"), false);
			lock (_gate)
			{
				if (!MapPackage.TryRemove(removeId, dir, out var problem)) return (Fail(problem ?? "could not remove it"), false);
				_lobbies.Remove(lobby);
			}
			return (new MapUploadAnswer { RequestId = upload.RequestId, UploadId = upload.UploadId, Done = true, MapId = removeId }, true);
		}

		if (upload.TotalBytes <= 0 || upload.TotalBytes > MaxPackageBytes) return (Fail("a map package is at most 32 MB"), false);
		byte[] data;
		try { data = Convert.FromBase64String(upload.Data); } catch { return (Fail("the chunk is not base64"), false); }

		lock (_gate)
		{
			foreach (var stale in _uploads.Where(u => DateTime.UtcNow - u.Value.Touched > TimeSpan.FromMinutes(10)).Select(u => u.Key).ToList())
				_uploads.Remove(stale);
			var key = uploader + "/" + upload.UploadId;
			if (!_uploads.TryGetValue(key, out var held))
			{
				if (upload.Offset != 0) return (Fail("an upload starts at 0"), false);
				held = _uploads[key] = new Upload { Owner = uploader, Lobby = lobby, Bytes = new MemoryStream(), Total = upload.TotalBytes };
			}
			if (upload.Offset != held.Bytes.Length) return (new MapUploadAnswer { RequestId = upload.RequestId, UploadId = upload.UploadId, Received = held.Bytes.Length }, false);
			if (held.Bytes.Length + data.Length > held.Total) return (Fail("more bytes than the package said"), false);
			held.Bytes.Write(data);
			held.Touched = DateTime.UtcNow;
			if (held.Bytes.Length < held.Total)
				return (new MapUploadAnswer { RequestId = upload.RequestId, UploadId = upload.UploadId, Received = held.Bytes.Length }, false);

			_uploads.Remove(key);
			var package = held.Bytes.ToArray();
			if (!MapPackage.TryUnpack(package, out var content, out var problem) || content == null)
				return (Fail(problem ?? "not a map package"), false);
			var existing = library ? _core.GetValueOrDefault(content.Map.Id) : LoadLobbyLocked(lobby).GetValueOrDefault(content.Map.Id);
			if (existing != null && existing.SharedBy != uploader && !mayRemove(lobby, content.Map.Id))
				return (Fail(library ? "someone else sent that track; a moderator can replace it" : "someone else shared that map; share it as a copy"), false);
			if (!MapPackage.TryInstall(content, dir, out var installed, out problem) || installed == null)
				return (Fail(problem ?? "could not install it"), false);
			File.WriteAllText(Path.Combine(installed.Directory, ".shared-by"), uploader + "\n" + uploaderName);
			_lobbies.Remove(lobby);
			_log.LogInformation(library ? "{Who} sent track {Name} to {Lobby}" : "{Who} shared map {Name} into lobby {Lobby}", uploaderName, installed.Name, lobby);
			return (new MapUploadAnswer { RequestId = upload.RequestId, UploadId = upload.UploadId, Received = package.LongLength, Done = true, MapId = installed.Id, Revision = content.Revision }, true);
		}
	}

	public void DropLobby(string lobby)
	{
		lock (_gate)
		{
			_lobbies.Remove(lobby);
			var dir = LobbyDir(lobby);
			if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
		}
	}

	private string LobbyDir(string lobby) => Path.Combine(LobbyRoot, lobby);

	private Dictionary<Guid, HeldMap> LoadLobbyLocked(string lobby)
	{
		if (_lobbies.TryGetValue(lobby, out var cached)) return cached;
		var maps = new Dictionary<Guid, HeldMap>();
		var dir = LobbyDir(lobby);
		if (Directory.Exists(dir))
		{
			foreach (var map in MapCatalogue.Read(dir).Maps)
			{
				var sharedFile = Path.Combine(map.Directory, ".shared-by");
				var shared = File.Exists(sharedFile) ? File.ReadAllLines(sharedFile) : [];
				var package = MapPackage.FromFolder(map);
				MapPackage.TryUnpack(package, out var content, out _);
				maps[map.Id] = new HeldMap(map, package, content?.Revision ?? "", shared.ElementAtOrDefault(0) ?? "", shared.ElementAtOrDefault(1) ?? "", lobby);
			}
		}
		return _lobbies[lobby] = maps;
	}
}
