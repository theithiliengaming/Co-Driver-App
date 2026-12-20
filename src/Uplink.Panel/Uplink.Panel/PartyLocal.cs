using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>
/// Party choices that stay on this computer (party-local.json beside the app): whether party markers are shown, the
/// colours you gave other members on your own screen, and the name and colour you go by (so a guest join is quick).
/// </summary>
public sealed class PartyLocal
{
	public const string FileName = "party-local.json";

	/// <summary>Colours for members who have none (yours or theirs): distinct, and readable over the game.</summary>
	public static readonly string[] Palette = { "#FF8A3D", "#5BE37D", "#7FE3FF", "#FFD23F", "#C38BFF", "#FF5FA2", "#4D8BFF", "#E6E4DE" };

	private readonly string _path;

	private readonly object _gate = new object();

	public bool Shown { get; private set; } = true;

	/// <summary>Party markers are drawn this many metres higher (or lower) than the positions say: -10 to +10.</summary>
	public double MarkerLiftM { get; private set; }

	public void SetMarkerLift(double metres)
	{
		lock (_gate)
		{
			MarkerLiftM = double.IsFinite(metres) ? Math.Clamp(Math.Round(metres, 1), -10, 10) : 0;
			Save();
		}
		Changed?.Invoke();
	}

	public string MyName { get; private set; } = "";

	public string? MyColour { get; private set; }

	private Dictionary<string, string> _colours = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public event Action? Changed;

	public PartyLocal(string? folder = null)
	{
		_path = Path.Combine(folder ?? Uplink.Contracts.UserData.Folder, FileName);
		Load();
	}

	/// <summary>The colour you see a member in: yours for them, else theirs, else one from the palette that stays the same for them.</summary>
	public string ColourFor(string uuid, string? theirs)
	{
		lock (_gate)
		{
			if (_colours.TryGetValue(uuid, out string? mine))
			{
				return mine;
			}
		}
		return PartyJson.Colour(theirs) ?? Palette[(int)((uint)StableHash(uuid) % (uint)Palette.Length)];
	}

	public bool HasOverride(string uuid)
	{
		lock (_gate)
		{
			return _colours.ContainsKey(uuid);
		}
	}

	/// <summary>Your colour for a member, on your screen only (null: back to theirs).</summary>
	public void SetColour(string uuid, string? colour)
	{
		lock (_gate)
		{
			string? c = PartyJson.Colour(colour);
			if (c == null)
			{
				_colours.Remove(uuid);
			}
			else
			{
				_colours[uuid] = c;
			}
			Save();
		}
		Changed?.Invoke();
	}

	public void SetShown(bool shown)
	{
		lock (_gate)
		{
			Shown = shown;
			Save();
		}
		Changed?.Invoke();
	}

	public void SetMe(string name, string? colour)
	{
		lock (_gate)
		{
			MyName = (PartyJson.Name(name) ?? MyName);
			MyColour = PartyJson.Colour(colour) ?? MyColour;
			Save();
		}
		Changed?.Invoke();
	}

	private static int StableHash(string text)
	{
		unchecked
		{
			int h = 23;
			foreach (char c in text.ToLowerInvariant())
			{
				h = h * 31 + c;
			}
			return h;
		}
	}

	private sealed class FileShape
	{
		public bool Shown { get; set; } = true;
		public double MarkerLiftM { get; set; }
		public string MyName { get; set; } = "";
		public string? MyColour { get; set; }
		public Dictionary<string, string> Colours { get; set; } = new Dictionary<string, string>();
	}

	private void Load()
	{
		try
		{
			if (!File.Exists(_path))
			{
				return;
			}
			FileShape? f = JsonSerializer.Deserialize<FileShape>(File.ReadAllBytes(_path), PartyJson.Options);
			if (f == null)
			{
				return;
			}
			Shown = f.Shown;
			MarkerLiftM = double.IsFinite(f.MarkerLiftM) ? Math.Clamp(f.MarkerLiftM, -10, 10) : 0;
			MyName = PartyJson.Name(f.MyName) ?? "";
			MyColour = PartyJson.Colour(f.MyColour);
			_colours = f.Colours.Where((KeyValuePair<string, string> kv) => PartyJson.Colour(kv.Value) != null)
				.ToDictionary((KeyValuePair<string, string> kv) => kv.Key, (KeyValuePair<string, string> kv) => PartyJson.Colour(kv.Value)!, StringComparer.OrdinalIgnoreCase);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
		{
		}
	}

	private void Save()
	{
		try
		{
			FileShape f = new FileShape { Shown = Shown, MarkerLiftM = MarkerLiftM, MyName = MyName, MyColour = MyColour, Colours = new Dictionary<string, string>(_colours) };
			string tmp = _path + ".tmp";
			File.WriteAllBytes(tmp, JsonSerializer.SerializeToUtf8Bytes(f, new JsonSerializerOptions(PartyJson.Options) { WriteIndented = true }));
			File.Move(tmp, _path, overwrite: true);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
		}
	}
}
