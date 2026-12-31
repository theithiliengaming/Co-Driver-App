using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Panel;

/// <summary>A weapon in a kit: its slot, name, magazines carried, attachments and crafted bonuses.</summary>
public sealed record KitWeapon
{
	/// <summary>"primary", "secondary", "sidearm" or "melee".</summary>
	public string Slot { get; init; } = "primary";
	public string Name { get; init; } = "";
	public int Magazines { get; init; }
	public string Optic { get; init; } = "";
	public string Barrel { get; init; } = "";
	public string Underbarrel { get; init; } = "";
	/// <summary>Crafted or quality bonuses, as you'd say them: "ADS +10%", "Damage +5%".</summary>
	public List<string> Bonuses { get; init; } = new();
}

/// <summary>Something carried by count: a grenade type, a gadget, a pen.</summary>
public sealed record KitItem(string Name, int Count);

/// <summary>One kit: what you wear and carry on foot.</summary>
public sealed record PlayerKit
{
	public string Name { get; init; } = "My Kit";
	public List<KitWeapon> Weapons { get; init; } = new();
	public List<KitItem> Grenades { get; init; } = new();
	public int MedPens { get; init; }
	public int OxyPens { get; init; }
	public List<KitItem> Gadgets { get; init; } = new();
	public string Helmet { get; init; } = "";
	public string Core { get; init; } = "";
	public string Arms { get; init; } = "";
	public string Legs { get; init; } = "";
	public string Undersuit { get; init; } = "";
	public string Backpack { get; init; } = "";
	/// <summary>The backpack's holding capacity as you'd say it ("96K µSCU").</summary>
	public string BackpackCapacity { get; init; } = "";
}

/// <summary>
/// v2.1.4 player loadout (owner, 31 Dec 2026: "give the option in the settings for loadout to create the player's
/// loadout as well"). The game's telemetry doesn't send what you carry on foot, so you write it here, as several kits;
/// the Loadout panel shows the chosen one while you're on foot. Kept in player-loadout.json beside the app, on this PC.
/// </summary>
public sealed record PlayerLoadoutSettings
{
	public List<PlayerKit> Kits { get; init; } = new() { new PlayerKit() };
	public int Active { get; init; }

	public PlayerKit Kit => Kits.Count == 0 ? new PlayerKit() : Kits[Math.Clamp(Active, 0, Kits.Count - 1)];

	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "player-loadout.json");
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static PlayerLoadoutSettings Current { get; private set; } = Load();
	public static event Action? Changed;

	private static PlayerLoadoutSettings Load()
	{
		try
		{
			if (File.Exists(FilePath) && JsonSerializer.Deserialize<PlayerLoadoutSettings>(File.ReadAllText(FilePath), Json) is { } s)
				return Clean(s);
		}
		catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
		return new PlayerLoadoutSettings();
	}

	private static PlayerLoadoutSettings Clean(PlayerLoadoutSettings s)
	{
		var kits = (s.Kits ?? new()).Where(k => k != null).Select(k => k with
		{
			Name = string.IsNullOrWhiteSpace(k.Name) ? "My Kit" : k.Name.Trim(),
			Weapons = (k.Weapons ?? new()).Where(w => w != null).Select(w => w with { Magazines = Math.Clamp(w.Magazines, 0, 40), Bonuses = (w.Bonuses ?? new()).Where(b => !string.IsNullOrWhiteSpace(b)).ToList() }).ToList(),
			Grenades = (k.Grenades ?? new()).Where(i => i != null).Select(i => i with { Count = Math.Clamp(i.Count, 0, 40) }).ToList(),
			Gadgets = (k.Gadgets ?? new()).Where(i => i != null).Select(i => i with { Count = Math.Clamp(i.Count, 0, 40) }).ToList(),
			MedPens = Math.Clamp(k.MedPens, 0, 40),
			OxyPens = Math.Clamp(k.OxyPens, 0, 40)
		}).ToList();
		if (kits.Count == 0) kits.Add(new PlayerKit());
		return s with { Kits = kits, Active = Math.Clamp(s.Active, 0, kits.Count - 1) };
	}

	public static void Set(PlayerLoadoutSettings s)
	{
		Current = Clean(s);
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Json)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		Changed?.Invoke();
	}

	/// <summary>CI previews: a sample kit for this run only, not saved.</summary>
	public static void Preview(PlayerLoadoutSettings s) { Current = Clean(s); Changed?.Invoke(); }

	public static PlayerKit SampleKit() => new()
	{
		Name = "Bunker Run",
		Weapons = new()
		{
			new KitWeapon { Slot = "primary", Name = "P4-AR Rifle", Magazines = 6, Optic = "Tyrol 2x", Barrel = "Compensator", Underbarrel = "Flashlight", Bonuses = new() { "ADS +10%", "Recoil -8%" } },
			new KitWeapon { Slot = "secondary", Name = "Devastator Shotgun", Magazines = 4, Optic = "", Barrel = "", Underbarrel = "Laser", Bonuses = new() { "Damage +5%" } },
			new KitWeapon { Slot = "sidearm", Name = "Arclight Pistol", Magazines = 3 }
		},
		Grenades = new() { new KitItem("Frag", 3) },
		MedPens = 4,
		OxyPens = 2,
		Gadgets = new() { new KitItem("MedGun", 1), new KitItem("Multi-Tool", 1) },
		Helmet = "Morningstar", Core = "Morningstar Heavy", Arms = "Morningstar", Legs = "Morningstar", Undersuit = "Pembroke",
		Backpack = "Morningstar Heavy", BackpackCapacity = "125K µSCU"
	};
}
