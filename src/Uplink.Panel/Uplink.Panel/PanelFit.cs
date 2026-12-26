using System;
using System.Collections.Generic;
using Uplink.Telemetry;

namespace Uplink.Panel;

/// <summary>What a panel is for, which decides when it shows when panels switch by vehicle (v2.0).</summary>
public enum PanelUse
{
	/// <summary>Always, whatever you're in (the Race panel, route bar, Nav Map, Vitals...).</summary>
	Any,
	/// <summary>In a ground vehicle (Notes, Turn Arrow, Rally Cards, trip meter, the Dash...).</summary>
	Ground,
	/// <summary>In a ship (Flight HUD, Flight Assists, Quantum Drive...).</summary>
	Flight,
	/// <summary>In any vehicle, not on foot (Vehicle, Shields & Power, Fuel, Weapons).</summary>
	Vehicle
}

/// <summary>
/// v2.0 step 4: ground and flight panels switch by the vehicle you're in. Game telemetry (5.0) says whether you're on foot or
/// seated, and in what kind of vehicle; without it (or before you've sat in anything), Uplink goes by the plugin in front:
/// Co-Driver leads with ground, Co-Pilot with flight. Stepping out on foot keeps the last vehicle's ground or flight panels
/// (a quick repair doesn't flip the HUD) but puts the vehicle-only panels away. A change only counts once it has held for a
/// moment, so climbing between seats doesn't make panels flicker. This only decides when a panel the racer switched on is
/// shown; event rules still decide whether it's allowed at all.
/// </summary>
public sealed class PanelFit
{
	/// <summary>What you're in now, as Uplink judges it.</summary>
	public enum Kind { Ground, Flight }

	/// <summary>How long a change must hold before panels switch.</summary>
	public static readonly TimeSpan Hold = TimeSpan.FromSeconds(1.5);

	/// <summary>Telemetry older than this doesn't count (the game stopped sending, or telemetry is off).</summary>
	public static readonly TimeSpan Stale = TimeSpan.FromSeconds(5);

	/// <summary>The kind of the last vehicle you sat in, or null before telemetry has seen one.</summary>
	public Kind? Seated { get; private set; }

	/// <summary>On foot or in EVA now (telemetry says so).</summary>
	public bool OnFoot { get; private set; }

	private (Kind? Seated, bool OnFoot)? _pending;
	private DateTime _pendingSince;

	/// <summary>What telemetry says this moment (null fields: it doesn't say), before the hold.</summary>
	public static (Kind? Seated, bool? OnFoot) Read(TelemetrySnapshot? s, DateTime utc)
	{
		if (s == null || utc - s.ReceivedUtc > Stale || s.GameState != TelemetryGameState.InGame || !s.HasActor) return (null, null);
		return s.Locomotion switch
		{
			TelemetryLocomotion.OnFoot or TelemetryLocomotion.Eva => (null, true),
			TelemetryLocomotion.Seated => (s.Vehicle?.Type switch
			{
				TelemetryVehicleType.Spaceship => Kind.Flight,
				TelemetryVehicleType.Ground or TelemetryVehicleType.Gravlev or TelemetryVehicleType.Boat => Kind.Ground,
				_ => null
			}, false),
			_ => (null, null)
		};
	}

	/// <summary>Takes in the latest telemetry; true when what shows should change.</summary>
	public bool Observe(TelemetrySnapshot? s, DateTime utc)
	{
		var (seat, foot) = Read(s, utc);
		// Nothing said: keep what we had (the last vehicle still counts), but nobody is known to be on foot.
		(Kind? Seated, bool OnFoot) want = (seat ?? Seated, foot ?? false);
		if (want == (Seated, OnFoot)) { _pending = null; return false; }
		if (_pending != want) { _pending = want; _pendingSince = utc; return false; }
		if (utc - _pendingSince < Hold) return false;
		(Seated, OnFoot) = want;
		_pending = null;
		return true;
	}

	/// <summary>Ground or flight now: the last vehicle you sat in, else the plugin in front.</summary>
	public Kind Now(string flavour) => Seated ?? (flavour == AppFlavour.Pilot ? Kind.Flight : Kind.Ground);

	/// <summary>Whether a panel for this use shows now.</summary>
	public bool Fits(PanelUse use, string flavour) => use switch
	{
		PanelUse.Ground => Now(flavour) == Kind.Ground,
		PanelUse.Flight => Now(flavour) == Kind.Flight,
		PanelUse.Vehicle => !OnFoot,
		_ => true
	};

	/// <summary>What each panel is for, unless the racer chose otherwise. Unknown panels show always.</summary>
	public static PanelUse DefaultUse(string panelId) => panelId switch
	{
		"notes" or "turn" or "rallycards" or "tripmeter" or "tele-dash" => PanelUse.Ground,
		"flighthud" or "tele-flight" or "tele-assists" or "tele-warnings" or "tele-quantum" => PanelUse.Flight,
		"tele-vehicle" or "tele-shields" or "tele-fuel" or "tele-weapons" or "speedo" => PanelUse.Vehicle,
		_ => PanelUse.Any
	};

	/// <summary>The words for a use, for the panel's card.</summary>
	public static string Words(PanelUse use) => use switch
	{
		PanelUse.Ground => "Ground Vehicles",
		PanelUse.Flight => "Ships",
		PanelUse.Vehicle => "Any Vehicle",
		_ => "Always"
	};

	public static readonly IReadOnlyList<PanelUse> Uses = new[] { PanelUse.Any, PanelUse.Ground, PanelUse.Flight, PanelUse.Vehicle };
}
