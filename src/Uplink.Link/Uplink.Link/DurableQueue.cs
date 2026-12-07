using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Uplink.Protocol;

namespace Uplink.Link;

public class DurableQueue<T> where T : class
{
	private readonly string? _path;

	private readonly JsonTypeInfo<T[]> _info;

	private readonly Func<T, string> _idOf;

	private readonly ILogger _log;

	private readonly object _gate = new object();

	private readonly List<T> _pending = new List<T>();

	public IReadOnlyList<T> Pending
	{
		get
		{
			lock (_gate)
			{
				return new _003C_003Ez__ReadOnlyArray<T>(_pending.ToArray());
			}
		}
	}

	protected DurableQueue(string? path, JsonTypeInfo<T[]> info, Func<T, string> idOf, ILogger? logger)
	{
		_path = path;
		_info = info;
		_idOf = idOf;
		_log = logger ?? NullLogger.Instance;
		Load();
	}

	public bool Add(T item)
	{
		lock (_gate)
		{
			string id = _idOf(item);
			if (_pending.Any((T a) => _idOf(a) == id))
			{
				return false;
			}
			_pending.Add(item);
			Save();
			return true;
		}
	}

	public bool Remove(string id)
	{
		lock (_gate)
		{
			if (_pending.RemoveAll((T a) => _idOf(a) == id) == 0)
			{
				return false;
			}
			Save();
			return true;
		}
	}

	private void Load()
	{
		if (_path == null || !File.Exists(_path))
		{
			return;
		}
		try
		{
			T[] array = JsonSerializer.Deserialize(File.ReadAllBytes(_path), _info) ?? Array.Empty<T>();
			foreach (T item in array)
			{
				if (Topics.IsValidScopeId(_idOf(item)) && _pending.All((T a) => _idOf(a) != _idOf(item)))
				{
					_pending.Add(item);
				}
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? true : false)
		{
			_log.LogError("could not read {Path}: {Message}", _path, ex.Message);
		}
	}

	private void Save()
	{
		if (_path == null)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_path));
			string text = _path + ".tmp";
			File.WriteAllBytes(text, JsonSerializer.SerializeToUtf8Bytes(_pending.ToArray(), _info));
			File.Move(text, _path, overwrite: true);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			_log.LogError("could not write {Path}: {Message}", _path, ex.Message);
		}
	}
}
