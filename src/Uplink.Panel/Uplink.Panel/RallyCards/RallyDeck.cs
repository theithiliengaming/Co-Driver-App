using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Uplink.Panel.RallyCards;

/// <summary>
/// A racer's own deck of pace-note cards for a race, like a rally co-driver's notebook. Every card is a white square
/// (1000 × 1000 units) holding text boxes, pen and marker strokes and icons, all as vector data. Decks show no live data,
/// which is why Rally Cards are the one aid allowed in transponder events (when the event allows them).
/// </summary>
public sealed class RallyDeck
{
	public int Version { get; set; } = 1;
	public string Id { get; set; } = NewId();
	public string Name { get; set; } = "New deck";
	/// <summary>Optional: the track, route or event this deck is for (a note only).</summary>
	public string? For { get; set; }
	public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
	public List<RallyCard> Cards { get; set; } = new();
	/// <summary>Holds an event's official cards (imported from the server): the event, and which version of its official deck.</summary>
	public string? OfficialEventId { get; set; }
	public int OfficialVersion { get; set; }

	public static string NewId() => Guid.NewGuid().ToString("N")[..12];

	public RallyDeck Clone() => JsonSerializer.Deserialize<RallyDeck>(JsonSerializer.Serialize(this, RallyDeckStore.Json), RallyDeckStore.Json)!;
}

public sealed class RallyCard
{
	public string Id { get; set; } = RallyDeck.NewId();
	public List<CardItem> Items { get; set; } = new();
	/// <summary>An event's official card (from race control): locked - it can't be edited, moved past other official cards or deleted.</summary>
	public bool Official { get; set; }
	/// <summary>A picture filling the card (PNG or JPEG, base64), e.g. a route-book page race control uploaded. Drawn under the items.</summary>
	public string? Image { get; set; }

	public RallyCard Clone() => new RallyCard { Id = RallyDeck.NewId(), Items = Items.Select(i => i.Clone()).ToList(), Image = Image };
}

/// <summary>One thing on a card. Kinds: text, pen, marker, icon. Positions in card units (0–1000).</summary>
public sealed class CardItem
{
	public const string Text = "text";
	public const string Pen = "pen";
	public const string Marker = "marker";
	public const string Icon = "icon";

	public string Kind { get; set; } = Pen;
	public double X { get; set; }
	public double Y { get; set; }
	/// <summary>Text: box width. Icon: size (square).</summary>
	public double W { get; set; }
	public string Color { get; set; } = "#111111";
	/// <summary>Text: the words.</summary>
	public string? Words { get; set; }
	/// <summary>Text: S, M, L or XL.</summary>
	public string Size { get; set; } = "L";
	public bool Bold { get; set; } = true;
	/// <summary>Pen and marker: line width in card units.</summary>
	public double Width { get; set; } = 8.0;
	/// <summary>Pen and marker: x, y, x, y… in card units.</summary>
	public List<double> Points { get; set; } = new();
	/// <summary>Icon: its id in <see cref="RallyIcons"/>.</summary>
	public string? IconId { get; set; }

	public CardItem Clone()
	{
		CardItem c = (CardItem)MemberwiseClone();
		c.Points = new List<double>(Points);
		return c;
	}

	public static double FontUnits(string size) => size switch { "S" => 42.0, "M" => 62.0, "XL" => 140.0, _ => 92.0 };
}

/// <summary>Where decks live (the rally-decks folder beside the app, kept by updates), and .rallydeck import / export.</summary>
public static class RallyDeckStore
{
	public const string Extension = ".rallydeck";
	public const int MaxCards = 200;
	public const int MaxItems = 400;
	public const int MaxPoints = 6000;
	public const int MaxWords = 300;
	/// <summary>A card picture: at most this many bytes (before base64).</summary>
	public const int MaxImageBytes = 700 * 1024;
	private const long MaxFileBytes = 8L * 1024 * 1024;

	internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = false, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

	public static string Folder => Path.Combine(AppContext.BaseDirectory, "rally-decks");

	public static event Action? Changed;

	public static IReadOnlyList<RallyDeck> List()
	{
		List<RallyDeck> decks = new();
		try
		{
			if (!Directory.Exists(Folder)) return decks;
			foreach (string file in Directory.EnumerateFiles(Folder, "*" + Extension))
				if (Read(file, out RallyDeck? deck, out _) && deck != null) decks.Add(deck);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		return decks.OrderBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	public static RallyDeck? Find(string? id) => id == null ? null : List().FirstOrDefault(d => d.Id == id);

	public static void Save(RallyDeck deck)
	{
		Clean(deck);
		deck.UpdatedUtc = DateTime.UtcNow;
		Directory.CreateDirectory(Folder);
		string path = Path.Combine(Folder, deck.Id + Extension);
		File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(deck, Json));
		File.Move(path + ".tmp", path, overwrite: true);
		Changed?.Invoke();
	}

	public static void Delete(string id)
	{
		try { File.Delete(Path.Combine(Folder, SafeId(id) + Extension)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	public const long MaxBytes = MaxFileBytes;

	/// <summary>Brings a shared .rallydeck in as a new deck of this racer's (a fresh id, so it never overwrites one).</summary>
	public static (RallyDeck? Deck, string? Problem) Import(byte[] bytes)
	{
		if (bytes.Length > MaxFileBytes) return (null, "the file is too big for a deck");
		RallyDeck? deck;
		try { deck = JsonSerializer.Deserialize<RallyDeck>(bytes, Json); }
		catch (JsonException) { return (null, "not a Rally Cards deck"); }
		if (deck == null || deck.Cards == null) return (null, "not a Rally Cards deck");
		Clean(deck);
		// Official cards only ever come from the server, never from a shared file.
		foreach (RallyCard card in deck.Cards) card.Official = false;
		deck.OfficialEventId = null;
		deck.OfficialVersion = 0;
		deck.Id = RallyDeck.NewId();
		if (List().Any(d => string.Equals(d.Name, deck.Name, StringComparison.CurrentCultureIgnoreCase))) deck.Name += " (imported)";
		Save(deck);
		return (deck, null);
	}

	public static byte[] Export(RallyDeck deck) => JsonSerializer.SerializeToUtf8Bytes(deck, Json);

	/// <summary>Reads a deck file, refusing anything too big or not a deck. Shared files are cleaned to the limits.</summary>
	public static bool Read(string path, out RallyDeck? deck, out string? problem)
	{
		deck = null;
		problem = null;
		try
		{
			FileInfo info = new FileInfo(path);
			if (!info.Exists) { problem = "file not found"; return false; }
			if (info.Length > MaxFileBytes) { problem = "the file is too big for a deck"; return false; }
			deck = JsonSerializer.Deserialize<RallyDeck>(File.ReadAllText(path), Json);
			if (deck == null || deck.Cards == null) { problem = "not a Rally Cards deck"; deck = null; return false; }
			deck.Id = SafeId(deck.Id);
			Clean(deck);
			return true;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
		{
			problem = "not a Rally Cards deck (" + ex.GetType().Name + ")";
			return false;
		}
	}

	private static string SafeId(string? id)
	{
		string clean = new string((id ?? "").Where(char.IsAsciiLetterOrDigit).Take(32).ToArray());
		return clean.Length >= 6 ? clean : RallyDeck.NewId();
	}

	/// <summary>Keeps a deck within the limits and its values sane (decks can come from other people).</summary>
	public static void Clean(RallyDeck deck)
	{
		deck.Name = string.IsNullOrWhiteSpace(deck.Name) ? "Deck" : new string(deck.Name.Trim().Where(c => !char.IsControl(c)).Take(60).ToArray());
		deck.For = string.IsNullOrWhiteSpace(deck.For) ? null : new string(deck.For.Trim().Where(c => !char.IsControl(c)).Take(80).ToArray());
		deck.Cards = (deck.Cards ?? new()).Where(c => c != null).Take(MaxCards).ToList();
		foreach (RallyCard card in deck.Cards)
		{
			card.Id = SafeId(card.Id);
			if (card.Image != null && !ImageOk(card.Image)) card.Image = null;
			card.Items = (card.Items ?? new()).Where(i => i != null && i.Kind is CardItem.Text or CardItem.Pen or CardItem.Marker or CardItem.Icon).Take(MaxItems).ToList();
			foreach (CardItem i in card.Items)
			{
				i.X = Clamp(i.X, -200, 1200);
				i.Y = Clamp(i.Y, -200, 1200);
				i.W = Clamp(i.W, 0, 1200);
				i.Width = Clamp(i.Width, 1, 120);
				i.Color = CleanColor(i.Color);
				i.Size = i.Size is "S" or "M" or "L" or "XL" ? i.Size : "L";
				i.Words = i.Words == null ? null : new string(i.Words.Where(c => c == '\n' || !char.IsControl(c)).Take(MaxWords).ToArray());
				i.Points = (i.Points ?? new()).Take(MaxPoints * 2).Select(p => Clamp(p, -200, 1200)).ToList();
				if (i.Points.Count % 2 == 1) i.Points.RemoveAt(i.Points.Count - 1);
				if (i.Kind == CardItem.Icon && !RallyIcons.Has(i.IconId)) i.IconId = RallyIcons.All[0].Id;
			}
		}
	}

	/// <summary>A card picture is a PNG or JPEG of a sensible size.</summary>
	public static bool ImageOk(string base64)
	{
		if (base64.Length > MaxImageBytes * 4 / 3 + 8) return false;
		try
		{
			byte[] b = Convert.FromBase64String(base64);
			bool png = b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47;
			bool jpg = b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF;
			return png || jpg;
		}
		catch (FormatException) { return false; }
	}

	/// <summary>
	/// Brings an event's official deck (JSON from the server) into the racer's deck for that event: its cards come in as official
	/// (locked) cards; the racer's own cards stay where they are. A newer version replaces the official cards in place.
	/// </summary>
	public static (RallyDeck? Deck, string? Problem) MergeOfficial(string json, string eventId, string eventName, int version)
	{
		RallyDeck? official;
		try { official = JsonSerializer.Deserialize<RallyDeck>(json, Json); }
		catch (JsonException) { return (null, "the official deck could not be read"); }
		if (official == null) return (null, "the official deck is empty");
		Clean(official);
		RallyDeck deck = List().FirstOrDefault(d => d.OfficialEventId == eventId) ?? new RallyDeck { Name = $"{eventName} (official)", OfficialEventId = eventId };
		List<RallyCard> incoming = official.Cards.Select(c => { c.Official = true; return c; }).ToList();
		List<RallyCard> merged = new();
		int next = 0;
		foreach (RallyCard card in deck.Cards)
		{
			if (!card.Official) merged.Add(card);
			else if (next < incoming.Count) merged.Add(incoming[next++]);
		}
		merged.AddRange(incoming.Skip(next));
		deck.Cards = merged;
		deck.OfficialVersion = version;
		Save(deck);
		return (deck, null);
	}

	private static double Clamp(double v, double lo, double hi) => double.IsFinite(v) ? Math.Clamp(v, lo, hi) : lo;

	public static string CleanColor(string? color)
	{
		string c = (color ?? "").Trim();
		return c.Length == 7 && c[0] == '#' && c.Skip(1).All(Uri.IsHexDigit) ? c.ToUpperInvariant() : "#111111";
	}
}

/// <summary>The Rally Cards window and keys, kept in rally-cards.json beside the app.</summary>
public sealed record RallyCardsSettings
{
	public string NextKey { get; init; } = "Ctrl+PageDown";
	public string PreviousKey { get; init; } = "Ctrl+PageUp";
	public string FirstKey { get; init; } = "Ctrl+Home";
	/// <summary>The deck the race window shows.</summary>
	public string? DeckId { get; init; }
	public int Card { get; init; }
	public bool WindowShown { get; init; }
	public int? WindowX { get; init; }
	public int? WindowY { get; init; }
	public double WindowSize { get; init; } = 320.0;
	public double Opacity { get; init; } = 0.95;

	private static string FilePath => Path.Combine(AppContext.BaseDirectory, "rally-cards.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static RallyCardsSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static RallyCardsSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<RallyCardsSettings>(File.ReadAllText(FilePath), Json) is { } s) return Fix(s);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new RallyCardsSettings();
	}

	private static RallyCardsSettings Fix(RallyCardsSettings s) => s with { WindowSize = Math.Clamp(s.WindowSize, 160, 1000), Opacity = Math.Clamp(s.Opacity, 0.3, 1.0), Card = Math.Max(0, s.Card) };

	public static void Set(RallyCardsSettings settings)
	{
		Current = Fix(settings);
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}
}
