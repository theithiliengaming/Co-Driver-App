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
		_path = path ?? Path.Combine(Uplink.Contracts.UserData.Folder, "nav-points.json");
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

	/// <summary>
	/// Adds the places from another saved-places file (PathFinder's or another Uplink's nav-points.json).
	/// A place already here (same id) is replaced only when the imported copy was saved later; the rest
	/// are added. Returns false, with the reason, when the file is not a saved-places file.
	/// </summary>
	public bool Import(string json, out int added, out int updated, out int skipped, out string? error)
	{
		added = 0;
		updated = 0;
		if (!TryRead(json, out List<NavPoint> incoming, out skipped, out error))
		{
			return false;
		}
		lock (_gate)
		{
			foreach (NavPoint point in incoming)
			{
				int at = _points.FindIndex((NavPoint p) => p.Id == point.Id);
				if (at < 0)
				{
					_points.Add(point);
					added++;
				}
				else if (point.SavedUtc > _points[at].SavedUtc)
				{
					_points[at] = point;
					updated++;
				}
				else
				{
					skipped++;
				}
			}
			if (added == 0 && updated == 0)
			{
				error = null;
				return true;
			}
			return Flush(out error);
		}
	}

	/// <summary>Reads the places in a saved-places file (PathFinder's or Uplink's nav-points.json) without keeping them.</summary>
	public static bool TryRead(string json, out List<NavPoint> incoming, out int unreadable, out string? error)
	{
		incoming = new List<NavPoint>();
		unreadable = 0;
		error = null;
		int skipped = 0;
		try
		{
			using (JsonDocument doc = JsonDocument.Parse(json))
			{
				if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("kind", out _))
				{
					error = "that is a track or route file, not saved places (tracks go on the Maps page, routes in My Routes)";
					return false;
				}
			}
			NavPointFileDto file = JsonSerializer.Deserialize(json, NavPointJsonContext.Default.NavPointFileDto);
			if (file?.Points == null)
			{
				error = "that file has no saved places in it (expected nav-points.json)";
				return false;
			}
			foreach (NavPointDto item in file.Points)
			{
				NavPoint point = item?.ToPoint();
				if ((object)point != null)
				{
					incoming.Add(point);
				}
				else
				{
					skipped++;
				}
			}
		}
		catch (JsonException ex)
		{
			error = "not a saved-places file: " + ex.Message;
			return false;
		}
		unreadable = skipped;
		if (incoming.Count == 0)
		{
			error = "no readable places in that file";
			return false;
		}
		return true;
	}

	public static string NewId()
	{
		return Guid.NewGuid().ToString("N").Substring(0, 12);
	}
}
