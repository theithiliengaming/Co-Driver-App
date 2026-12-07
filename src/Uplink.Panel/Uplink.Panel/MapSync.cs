using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Panel;

public sealed class MapSync(MapLibrary library, Func<Guid, string, string, CancellationToken, Task<(byte[]? Package, string Revision, string? Error)>> fetch)
{
	private readonly SemaphoreSlim _pass = new SemaphoreSlim(1, 1);

	private readonly object _gate = new object();

	private IReadOnlyList<MapSummary>? _core;

	private IReadOnlyDictionary<string, IReadOnlyList<MapSummary>>? _lobbies;

	private int _wanted;

	public event Action<string>? Report;

	public Task CoreListed(IReadOnlyList<MapSummary> maps)
	{
		lock (_gate)
		{
			_core = maps;
		}
		return RunAsync();
	}

	public Task LobbiesListed(IReadOnlyDictionary<string, IReadOnlyList<MapSummary>> lobbies)
	{
		lock (_gate)
		{
			_lobbies = lobbies;
		}
		return RunAsync();
	}

	private async Task RunAsync()
	{
		Interlocked.Increment(ref _wanted);
		while (Volatile.Read(in _wanted) > 0 && await _pass.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false))
		{
			try
			{
				await PassAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				_pass.Release();
			}
		}
	}

	private async Task PassAsync()
	{
		CancellationToken token = CancellationToken.None;
		Interlocked.Exchange(ref _wanted, 0);
		IReadOnlyList<MapSummary> value;
		IReadOnlyDictionary<string, IReadOnlyList<MapSummary>> lobbies2;
		IReadOnlyList<MapSummary> core;
		lock (_gate)
		{
			value = _core;
			IReadOnlyDictionary<string, IReadOnlyList<MapSummary>> lobbies = _lobbies;
			lobbies2 = lobbies;
			core = value;
		}
		if (core != null)
		{
			foreach (MapSummary item in core)
			{
				await FetchIfStaleAsync(item, MapSource.Core, "", token).ConfigureAwait(continueOnCapturedContext: false);
			}
			library.KeepCoreOnly(core.Select((MapSummary m) => m.Id).ToHashSet());
		}
		if (lobbies2 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, IReadOnlyList<MapSummary>> item2 in lobbies2)
		{
			item2.Deconstruct(out var key, out value);
			string lobby = key;
			IReadOnlyList<MapSummary> readOnlyList = value;
			foreach (MapSummary item3 in readOnlyList)
			{
				await FetchIfStaleAsync(item3, MapSource.Lobby, lobby, token).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		library.KeepLobbiesOnly(((IEnumerable<KeyValuePair<string, IReadOnlyList<MapSummary>>>)lobbies2).ToDictionary((Func<KeyValuePair<string, IReadOnlyList<MapSummary>>, string>)((KeyValuePair<string, IReadOnlyList<MapSummary>> l) => l.Key), (Func<KeyValuePair<string, IReadOnlyList<MapSummary>>, IReadOnlySet<Guid>>)((KeyValuePair<string, IReadOnlyList<MapSummary>> l) => l.Value.Select((MapSummary m) => m.Id).ToHashSet()), (IEqualityComparer<string>?)StringComparer.Ordinal));
	}

	private async Task FetchIfStaleAsync(MapSummary map, MapSource source, string lobby, CancellationToken token)
	{
		if (!(library.RevisionOf(map.Id, source, lobby) == map.Revision))
		{
			(byte[], string, string) tuple = await fetch(map.Id, map.Revision, lobby, token).ConfigureAwait(continueOnCapturedContext: false);
			byte[] item = tuple.Item1;
			string item2 = tuple.Item3;
			string value = ((source == MapSource.Core) ? "the Core's" : "the lobby's");
			MapDefinition map2;
			string problem;
			if (item == null)
			{
				Report?.Invoke($"{value} map '{map.Name}' could not be fetched: {item2}");
			}
			else if (!library.TryCache(item, source, lobby, out map2, out problem))
			{
				Report?.Invoke($"{value} map '{map.Name}' arrived and was not kept: {problem}");
			}
		}
	}
}
