using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Navigation;

public sealed class SavedPointStore
{
	private readonly string _path;

	private readonly List<NavPoint> _points = new List<NavPoint>();

	private readonly object _gate = new object();

	private string? LastLoadError { get; set; }

	public IReadOnlyList<NavPoint> All
	{
		get
		{
			lock (_gate)
			{
				return _points.OrderByDescending((NavPoint p) => p.SavedUtc).ToArray();
			}
		}
	}

	public int Count
	{
		get
		{
			lock (_gate)
			{
				return _points.Count;
			}
		}
	}

	public SavedPointStore(string? path = null)
	{
		_path = path ?? Path.Combine(AppContext.BaseDirectory, "nav-points.json");
	}

	public IReadOnlyList<NavPoint> InSession(string session)
	{
		lock (_gate)
		{
			return (from p in _points
				where p.Session == session
				orderby p.SavedUtc descending
				select p).ToArray();
		}
	}

	public void Load()
	{
		LastLoadError = null;
		lock (_gate)
		{
			_points.Clear();
			try
			{
				if (!File.Exists(_path))
				{
					return;
				}
				foreach (NavPointDto item in JsonSerializer.Deserialize(File.ReadAllText(_path), NavPointJsonContext.Default.NavPointFileDto)?.Points ?? new List<NavPointDto>())
				{
					NavPoint navPoint = item.ToPoint();
					if ((object)navPoint != null)
					{
						_points.Add(navPoint);
					}
				}
			}
			catch (Exception ex) when ((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
			{
				LastLoadError = "could not read " + Path.GetFileName(_path) + ": " + ex.Message;
			}
		}
	}

	public bool Save(NavPoint point, out string? error)
	{
		lock (_gate)
		{
			int num = _points.FindIndex((NavPoint p) => p.Id == point.Id);
			if (num >= 0)
			{
				_points[num] = point;
			}
			else
			{
				_points.Add(point);
			}
			return Flush(out error);
		}
	}

	public bool Remove(string id, out string? error)
	{
		lock (_gate)
		{
			_points.RemoveAll((NavPoint p) => p.Id == id);
			return Flush(out error);
		}
	}

	private bool Flush(out string? error)
	{
		error = null;
		try
		{
			NavPointFile value = new NavPointFile
			{
				Points = _points.ToList()
			};
			File.WriteAllText(_path, JsonSerializer.Serialize(value, NavPointJsonContext.Default.NavPointFile));
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			error = ex.Message;
			return false;
		}
	}

	public static string NewId()
	{
		return Guid.NewGuid().ToString("N").Substring(0, 12);
	}
}
