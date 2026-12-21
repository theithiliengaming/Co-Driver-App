using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Uplink.Protocol;

// Industry events (Interstellar's Industry Series and Industrial Sprint Series): teams of 1-3 log runs - salvage, hauling
// contracts or mining - with a screenshot each, inside a live window (3 h for a sprint, 24 h or 48 h for a series event).
// Race Control makes and runs the event; Co-Driver's Industry panel is where a team logs runs and follows the clock and standings.
// The scoring here is shared by the server (which counts) and the app (which previews a run before it's sent).

/// <summary>What the teams do.</summary>
public static class IndustryKinds
{
	public const string Salvage = "salvage";
	public const string Cargo = "cargo";
	public const string Mining = "mining";
	public static readonly string[] All = { Salvage, Cargo, Mining };

	public static string Label(string? kind) => kind switch
	{
		Salvage => "Salvage",
		Cargo => "Cargo",
		Mining => "Mining",
		_ => "?"
	};

	public static string Icon(string? kind) => kind switch
	{
		Salvage => "⚒️",
		Cargo => "🚛",
		Mining => "💎",
		_ => "•"
	};
}

/// <summary>How an event is scored.</summary>
public static class IndustryFormats
{
	/// <summary>Industrial Sprint Series: one objective, live 3-hour window, team size multiplier.</summary>
	public const string Sprint = "sprint";
	/// <summary>Industry Series: 24-hour (or 48-hour) event, the full weighted formula; top team 100 points, others scaled.</summary>
	public const string Series = "series";
	/// <summary>A race to a target (Salvation Sprint): first team to log N SCU wins; points by place.</summary>
	public const string Target = "target";
	public static readonly string[] All = { Sprint, Series, Target };

	public static string Label(string? format) => format switch
	{
		Sprint => "Sprint",
		Series => "Series",
		Target => "Race to a Target",
		_ => "?"
	};
}

/// <summary>Where an event is in its day.</summary>
public static class IndustryPhases
{
	/// <summary>Being set up; only staff see it.</summary>
	public const string Setup = "setup";
	/// <summary>Teams can register with the event key.</summary>
	public const string Registration = "registration";
	/// <summary>T-30: sign-ups closed, check-in, brief, screen shares on. Nothing is logged yet.</summary>
	public const string Staging = "staging";
	/// <summary>The clock runs: teams log runs.</summary>
	public const string Running = "running";
	/// <summary>The window closed: no more runs from teams; staff finish reviewing.</summary>
	public const string Closed = "closed";
	/// <summary>Results published; nothing changes any more.</summary>
	public const string Final = "final";

	public static string Label(string? phase) => phase switch
	{
		Setup => "Setup",
		Registration => "Registration Open",
		Staging => "Staging",
		Running => "Live",
		Closed => "Closed",
		Final => "Final Results",
		_ => "?"
	};
}

/// <summary>A logged run's review state.</summary>
public static class IndustryRunStates
{
	public const string Pending = "pending";
	public const string Accepted = "accepted";
	public const string Rejected = "rejected";
}

/// <summary>A choice and its multiplier, e.g. "Large" ×2.2.</summary>
public sealed record IndustryFactor(string Name, double Weight, string Hint = "");

/// <summary>The Industry Series tables (from the event rules).</summary>
public static class IndustryTables
{
	// Salvage
	public static readonly IndustryFactor[] WreckSizes =
	{
		new("Small", 1.0, "Aurora, Avenger, Arrow…"),
		new("Medium", 1.5, "Cutlass, Freelancer, MSR…"),
		new("Large", 2.2, "Carrack, Caterpillar, C2…"),
		new("Capital", 3.5, "890 Jump, Javelin, Idris…")
	};
	public static readonly IndustryFactor[] SalvageTypes =
	{
		new("Hull Scraping", 1.0),
		new("Structural", 1.4),
		new("Component Recovery", 1.6),
		new("Full Process", 2.0, "hull + structural + components")
	};
	public const string Rmc = "RMC";
	public const string ConstructionMaterials = "Construction Materials";
	public static readonly string[] Materials = { Rmc, ConstructionMaterials, "Components" };
	public static readonly string[] SalvageMissions = { "Salvage Rights", "Salvage Job", "Clean Up", "In the Wake of Disaster", "Freelance Wreck" };
	public static readonly string[] SalvageShips = { "Salvation", "Fortune", "Vulture", "Reclaimer", "Multitool + Cambio-Lite SRT", "Cambio SRT" };

	// Cargo
	public static readonly IndustryFactor[] Ranks =
	{
		new("Trainee", 1.0), new("Rookie", 1.2), new("Junior", 1.5), new("Member", 1.8),
		new("Experienced", 2.2), new("Senior", 2.6), new("Master", 3.0)
	};
	public static readonly IndustryFactor[] Distances =
	{
		new("Planetary", 1.0, "same planet or moon"),
		new("Solar", 1.5, "cross-planet, same system"),
		new("Interstellar", 2.5, "cross-system, e.g. Stanton → Pyro")
	};
	public static readonly IndustryFactor[] CargoSizes =
	{
		new("Extra Small", 1.0, "≤10 SCU, 1 SCU boxes"),
		new("Small", 1.4, "≤26 SCU, max 4 SCU boxes"),
		new("Medium", 2.0, "≤600 SCU, 8–16 SCU boxes"),
		new("Large", 3.0, "600+ SCU, 32 SCU containers")
	};
	public static readonly string[] Contractors = { "Covalex Shipping", "Red Wind Linehaul", "Ling Family Hauling", "Citizens for Prosperity", "Other" };
	public static readonly string[] Systems = { "Stanton", "Pyro", "Nyx" };

	/// <summary>The payout multiplier for a contract's value in aUEC.</summary>
	public static double PayoutWeight(long auec) => auec switch
	{
		>= 3_000_000 => 2.5,
		>= 1_000_000 => 2.0,
		>= 500_000 => 1.5,
		>= 100_000 => 1.2,
		_ => 1.0
	};

	public static string PayoutBand(long auec) => auec switch
	{
		>= 3_000_000 => "3M+",
		>= 1_000_000 => "1M–2.99M",
		>= 500_000 => "500k–999k",
		>= 100_000 => "100k–499k",
		_ => "<100k"
	};

	// Mining
	public static readonly IndustryFactor[] OreTiers =
	{
		new("Common", 1.0), new("Mid-Tier", 1.5), new("High Value", 2.2), new("Rare / Exotic", 3.0)
	};
	/// <summary>Ores and their tier (the rules' lists); anything else is picked by tier.</summary>
	public static readonly (string Ore, string Tier)[] Ores =
	{
		("Iron", "Common"), ("Copper", "Common"), ("Titanium", "Common"), ("Aluminum", "Common"), ("Quartz", "Common"),
		("Taranite", "Mid-Tier"), ("Beryl", "Mid-Tier"),
		("Gold", "High Value"), ("Bexalite", "High Value"), ("Lindinium", "High Value"), ("Riccite", "High Value"), ("Stileron", "High Value"),
		("Quantainium", "Rare / Exotic"), ("Savrilium", "Rare / Exotic"), ("Sadaryx", "Rare / Exotic")
	};
	public static readonly IndustryFactor[] Methods =
	{
		new("FPS / Hand", 1.0), new("ROC", 1.0), new("Prospector", 1.3), new("MOLE", 1.8), new("Arrastra", 1.8), new("Orion", 2.5)
	};
	/// <summary>MM_003 Purity Challenge: deposit quality (0-1000) → multiplier.</summary>
	public static double QualityWeight(int quality) => quality switch
	{
		>= 950 => 2.5,
		>= 850 => 2.0,
		>= 700 => 1.6,
		>= 500 => 1.3,
		>= 300 => 1.0,
		_ => 0.8
	};

	public static string? TierOf(string? ore) => Ores.FirstOrDefault(o => string.Equals(o.Ore, ore, StringComparison.OrdinalIgnoreCase)).Tier;

	public static double Weight(IEnumerable<IndustryFactor> table, string? name) =>
		table.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase))?.Weight ?? 0;

	// Teams
	/// <summary>Sprint team size multiplier: Solo ×2.0, Duo ×1.4, Trio ×1.0.</summary>
	public static double TeamWeight(int size) => size switch { 1 => 2.0, 2 => 1.4, _ => 1.0 };
	public static string TeamSize(int size) => size switch { 1 => "Solo", 2 => "Duo", 3 => "Trio", _ => size + " pilots" };

	/// <summary>Race to a target: points by place (1st 100, 2nd 75, 3rd 55, 4th 40, 5th 30, other finishers 15).</summary>
	public static int TargetPoints(int place) => place switch { 1 => 100, 2 => 75, 3 => 55, 4 => 40, 5 => 30, _ => 15 };
	/// <summary>Race to a target: teams that didn't reach it get points for their share of it, at most this many.</summary>
	public const double TargetMissMax = 14;
}

/// <summary>A test on a run, e.g. the wreck is Large or Capital. Fields: see <see cref="IndustryScoring.FieldOf"/>.</summary>
public sealed class IndustryCondition
{
	/// <summary>mission, wreck, type, material, rank, distance, size, contractor, from-system, to-system, either-system, both-systems, ore, tier, method, value-min, quality-min.</summary>
	public string Field { get; set; } = "";
	/// <summary>Any of these (case does not matter); value-min / quality-min take one number.</summary>
	public List<string> Values { get; set; } = new();

	public static IndustryCondition Of(string field, params string[] values) => new() { Field = field, Values = values.ToList() };
}

/// <summary>An event's extra multiplier, e.g. "In the Wake of Disaster" +20%.</summary>
public sealed class IndustryBonus
{
	public string Label { get; set; } = "";
	/// <summary>Added to the run's multiplier: 0.2 makes it ×1.2.</summary>
	public double Add { get; set; }
	/// <summary>All of these must hold.</summary>
	public List<IndustryCondition> When { get; set; } = new();
}

/// <summary>How an event counts: set by Race Control (presets fill it).</summary>
public sealed class IndustryRules
{
	public string Kind { get; set; } = IndustryKinds.Salvage;
	public string Format { get; set; } = IndustryFormats.Sprint;
	/// <summary>Solo ×2.0 / Duo ×1.4 / Trio ×1.0 on the team's total (sprints).</summary>
	public bool TeamMultiplier { get; set; } = true;
	public int MaxTeam { get; set; } = 3;
	/// <summary>No screenshot, no count.</summary>
	public bool ScreenshotRequired { get; set; } = true;
	/// <summary>Race to a target: the SCU to reach.</summary>
	public double TargetScu { get; set; } = 500;
	/// <summary>Mining: the deposit quality multiplier (MM_003).</summary>
	public bool QualityMultiplier { get; set; }
	/// <summary>A run counts only when all of these hold (e.g. Member rank or above).</summary>
	public List<IndustryCondition> Require { get; set; } = new();
	/// <summary>Why runs that fail <see cref="Require"/> don't count, for the team.</summary>
	public string? RequireText { get; set; }
	public List<IndustryBonus> Bonuses { get; set; } = new();
	/// <summary>Ships (or tools) allowed; empty: any.</summary>
	public List<string> Ships { get; set; } = new();

	/// <summary>The formula in words, for the panel.</summary>
	public string Formula()
	{
		string team = TeamMultiplier ? " × Team Size Multiplier" : "";
		string quality = QualityMultiplier ? " × Quality" : "";
		return (Format, Kind) switch
		{
			(IndustryFormats.Target, _) => $"First team to log {TargetScu:0.#} SCU wins",
			(IndustryFormats.Sprint, IndustryKinds.Salvage) => "Final Score = Total SCU of RMC collected" + team,
			(IndustryFormats.Sprint, IndustryKinds.Cargo) => "Final Score = Σ(Rank × Distance × Size × Payout)" + team,
			(IndustryFormats.Sprint, IndustryKinds.Mining) => "Final Score = Σ(SCU mined × Ore Tier)" + team,
			(_, IndustryKinds.Salvage) => "Score = Σ(Wreck Size × Salvage Type × SCU × Sale Value)" + team,
			(_, IndustryKinds.Cargo) => "Score = Σ(Rank × Distance × Size × Payout)" + team,
			(_, IndustryKinds.Mining) => "Score = Σ(Ore Tier × Method × SCU × Sale Value" + quality + ")" + team,
			_ => "?"
		};
	}

	/// <summary>Which run fields the panel asks for.</summary>
	public IReadOnlyList<string> Fields() => (Format, Kind) switch
	{
		(IndustryFormats.Target, IndustryKinds.Salvage) => new[] { "ship", "material", "scu", "value", "location" },
		(IndustryFormats.Sprint, IndustryKinds.Salvage) => new[] { "ship", "material", "scu", "location" },
		(_, IndustryKinds.Salvage) => new[] { "ship", "mission", "wreck", "type", "material", "scu", "value", "location" },
		(IndustryFormats.Sprint, IndustryKinds.Mining) => new[] { "ship", "method", "ore", "tier", "scu", "location" },
		(_, IndustryKinds.Mining) => QualityMultiplier
			? new[] { "ship", "method", "ore", "tier", "quality", "scu", "value", "location" }
			: new[] { "ship", "method", "ore", "tier", "scu", "value", "location" },
		(_, IndustryKinds.Cargo) => new[] { "ship", "contract", "contractor", "rank", "distance", "size", "value", "from", "from-system", "to", "to-system" },
		_ => Array.Empty<string>()
	};

	/// <summary>Cleans rules from the editor; the problem, or null.</summary>
	public string? Problem()
	{
		if (!IndustryKinds.All.Contains(Kind)) return "pick salvage, cargo or mining";
		if (!IndustryFormats.All.Contains(Format)) return "pick sprint, series or race to a target";
		if (MaxTeam is < 1 or > 3) return "teams are 1 to 3 pilots";
		if (Format == IndustryFormats.Target && TargetScu is < 1 or > 1_000_000) return "set the target SCU";
		if (Bonuses.Count > 12 || Require.Count > 12) return "too many bonuses or requirements";
		if (Bonuses.Any(b => b.Add is < -0.9 or > 5 || b.When.Count == 0)) return "a bonus needs a condition and an amount between -90% and +500%";
		return null;
	}
}

/// <summary>One logged run: a salvage sale, a hauling contract or a mining sale/extraction.</summary>
public sealed class IndustryRun
{
	public string Id { get; set; } = "";
	public string TeamId { get; set; } = "";
	/// <summary>1, 2, 3… per team.</summary>
	public int Number { get; set; }
	public string ByUuid { get; set; } = "";
	public string ByName { get; set; } = "";
	/// <summary>When it was logged (server clock).</summary>
	public DateTime LoggedUtc { get; set; }

	public string? Ship { get; set; }
	public string? Location { get; set; }
	public string? Note { get; set; }
	// salvage
	public string? Mission { get; set; }
	public string? Wreck { get; set; }
	public string? SalvageType { get; set; }
	public string? Material { get; set; }
	// cargo
	public string? Contract { get; set; }
	public string? Contractor { get; set; }
	public string? Rank { get; set; }
	public string? Distance { get; set; }
	public string? Size { get; set; }
	public string? From { get; set; }
	public string? FromSystem { get; set; }
	public string? To { get; set; }
	public string? ToSystem { get; set; }
	// mining
	public string? Method { get; set; }
	public string? Ore { get; set; }
	public string? Tier { get; set; }
	public int? Quality { get; set; }
	// amounts
	public double Scu { get; set; }
	/// <summary>Sale value or contract payout, aUEC.</summary>
	public long ValueAuec { get; set; }

	// review
	public string State { get; set; } = IndustryRunStates.Pending;
	public string? ReviewedBy { get; set; }
	public DateTime? ReviewedUtc { get; set; }
	public string? Reason { get; set; }
	/// <summary>The screenshot arrived (the server keeps it).</summary>
	public bool Shot { get; set; }
	public DateTime? ShotUtc { get; set; }

	// worked out by the server
	public double Score { get; set; }
	/// <summary>Why it scores nothing (not eligible), or null.</summary>
	public string? NotCounted { get; set; }

	/// <summary>A one-line summary, like the Discord log format.</summary>
	public string Summary(string kind) => kind switch
	{
		IndustryKinds.Cargo => $"{Contract ?? "Contract"} · {Rank} {Distance} {Size} · {ValueAuec:N0} aUEC · {From} → {To}",
		IndustryKinds.Mining => $"{Ore ?? Tier ?? "Ore"} · {Scu:0.##} SCU" + (ValueAuec > 0 ? $" · {ValueAuec:N0} aUEC" : "") + (Method != null ? " · " + Method : "") + (Quality is { } q ? $" · Q{q}" : ""),
		_ => $"{Material ?? "Salvage"} · {Scu:0.##} SCU" + (ValueAuec > 0 ? $" · {ValueAuec:N0} aUEC" : "") + (Wreck != null ? $" · {Wreck} {SalvageType}" : "") + (Mission != null ? " · " + Mission : "")
	};
}

public sealed class IndustryMember
{
	public string Uuid { get; set; } = "";
	public string Name { get; set; } = "";
}

public sealed class IndustryTeam
{
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	/// <summary>Locked at registration: Solo 1, Duo 2, Trio 3.</summary>
	public int Size { get; set; } = 1;
	public string CaptainUuid { get; set; } = "";
	public List<IndustryMember> Members { get; set; } = new();
	/// <summary>Added by staff (members without Co-Driver; staff log their runs).</summary>
	public bool ByStaff { get; set; }
	public DateTime RegisteredUtc { get; set; }
	public bool CheckedIn { get; set; }
	public string? Disqualified { get; set; }
}

/// <summary>An Industry event: what the server stores and what staff see.</summary>
public sealed class IndustryEvent
{
	public string Id { get; set; } = "";
	/// <summary>The key teams register with (bare; IN-XXXX-XXXX when shown).</summary>
	public string Key { get; set; } = "";
	/// <summary>e.g. SS_001, FF_SPRINT_01.</summary>
	public string Code { get; set; } = "";
	public string Name { get; set; } = "";
	/// <summary>The theme or one-line objective, e.g. "In The Wake".</summary>
	public string? Theme { get; set; }
	/// <summary>The brief / rules for this event (shown in the panel).</summary>
	public string? Brief { get; set; }
	public string? Prize { get; set; }
	public DateTime StartsUtc { get; set; }
	public double Hours { get; set; } = 3;
	public int StagingMinutes { get; set; } = 30;
	public string Phase { get; set; } = IndustryPhases.Setup;
	public DateTime? StartedUtc { get; set; }
	public DateTime? ClosesUtc { get; set; }
	public DateTime? ClosedUtc { get; set; }
	public string? SeriesId { get; set; }
	public IndustryRules Rules { get; set; } = new();
	public string CoordinatorUuid { get; set; } = "";
	public string CoordinatorName { get; set; } = "";
	public List<string> Staff { get; set; } = new();
	/// <summary>Where panels may be while the event is staging or live (<see cref="EventPanels.RuleFor"/>): per panel or per plugin ("plugin:id").</summary>
	public Dictionary<string, string>? PanelRules { get; set; }
	public List<IndustryTeam> Teams { get; set; } = new();
	public List<IndustryRun> Runs { get; set; } = new();
	public DateTime CreatedUtc { get; set; }

	public static string ShowKey(string key) => key.Length == PartyKeys.Length ? $"IN-{key[..4]}-{key[4..]}" : key;

	public static string? NormaliseKey(string? text)
	{
		if (string.IsNullOrWhiteSpace(text)) return null;
		var s = new string(text.Trim().ToUpperInvariant().Where(char.IsAsciiLetterOrDigit).ToArray());
		if (s.StartsWith("IN", StringComparison.Ordinal) && s.Length == PartyKeys.Length + 2) s = s[2..];
		return s.Length == PartyKeys.Length && s.All(c => PartyKeys.Alphabet.Contains(c)) ? s : null;
	}
}

/// <summary>A team's place in the standings.</summary>
public sealed class IndustryStanding
{
	public string TeamId { get; set; } = "";
	public string Team { get; set; } = "";
	public int Size { get; set; }
	public double Multiplier { get; set; } = 1;
	public int Runs { get; set; }
	/// <summary>Runs still waiting for staff review (or a screenshot).</summary>
	public int Waiting { get; set; }
	public double Scu { get; set; }
	public long ValueAuec { get; set; }
	/// <summary>Σ run scores (before the team multiplier).</summary>
	public double Raw { get; set; }
	/// <summary>Raw × team multiplier.</summary>
	public double Final { get; set; }
	/// <summary>Top team 100, the rest scaled (or by place for a race to a target).</summary>
	public double Points { get; set; }
	public int Place { get; set; }
	/// <summary>Race to a target: when the team reached it.</summary>
	public DateTime? ReachedUtc { get; set; }
	public string? Disqualified { get; set; }
}

/// <summary>What one person's Co-Driver gets for an Industry event (on their event desk).</summary>
public sealed class IndustryView
{
	/// <summary>Staff get every team and run; a team gets the event, its own runs, and the standings.</summary>
	public IndustryEvent Event { get; set; } = new();
	public List<IndustryStanding> Standings { get; set; } = new();
	/// <summary>"staff" (coordinator, marshal, lead or owner) or "team".</summary>
	public string Role { get; set; } = "team";
	public string? MyTeamId { get; set; }
}

public static class IndustryScoring
{
	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	/// <summary>A run's value for a condition field.</summary>
	public static string? FieldOf(IndustryRun r, string field) => field switch
	{
		"mission" => r.Mission,
		"wreck" => r.Wreck,
		"type" => r.SalvageType,
		"material" => r.Material,
		"rank" => r.Rank,
		"distance" => r.Distance,
		"size" => r.Size,
		"contractor" => r.Contractor,
		"from-system" => r.FromSystem,
		"to-system" => r.ToSystem,
		"ore" => r.Ore,
		"tier" => TierFor(r),
		"method" => r.Method,
		"ship" => r.Ship,
		_ => null
	};

	public static string? TierFor(IndustryRun r) => IndustryTables.TierOf(r.Ore) ?? r.Tier;

	private static bool In(string? value, List<string> values) => value != null && values.Any(v => string.Equals(v.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase));

	public static bool Holds(IndustryCondition c, IndustryRun r)
	{
		switch (c.Field)
		{
			case "either-system": return In(r.FromSystem, c.Values) || In(r.ToSystem, c.Values);
			case "both-systems": return In(r.FromSystem, c.Values) && In(r.ToSystem, c.Values);
			case "value-min": return c.Values.Count > 0 && double.TryParse(c.Values[0], NumberStyles.Float, Inv, out double v) && r.ValueAuec >= v;
			case "quality-min": return c.Values.Count > 0 && int.TryParse(c.Values[0], NumberStyles.Integer, Inv, out int q) && (r.Quality ?? 0) >= q;
			default: return In(FieldOf(r, c.Field), c.Values);
		}
	}

	/// <summary>What the run is missing for this event's formula, or null when it can be scored.</summary>
	public static string? Missing(IndustryRules rules, IndustryRun r)
	{
		foreach (string f in rules.Fields())
		{
			bool missing = f switch
			{
				"scu" => r.Scu <= 0,
				"value" => r.ValueAuec <= 0,
				"wreck" => IndustryTables.Weight(IndustryTables.WreckSizes, r.Wreck) == 0,
				"type" => IndustryTables.Weight(IndustryTables.SalvageTypes, r.SalvageType) == 0,
				"material" => string.IsNullOrWhiteSpace(r.Material),
				"rank" => IndustryTables.Weight(IndustryTables.Ranks, r.Rank) == 0,
				"distance" => IndustryTables.Weight(IndustryTables.Distances, r.Distance) == 0,
				"size" => IndustryTables.Weight(IndustryTables.CargoSizes, r.Size) == 0,
				"tier" => IndustryTables.Weight(IndustryTables.OreTiers, TierFor(r)) == 0,
				"method" => rules.Format == IndustryFormats.Series && IndustryTables.Weight(IndustryTables.Methods, r.Method) == 0,
				"quality" => r.Quality is null or < 0 or > 1000,
				_ => false
			};
			if (missing) return f switch
			{
				"scu" => "the SCU",
				"value" => rules.Kind == IndustryKinds.Cargo ? "the payout (aUEC)" : "the sale value (aUEC)",
				"wreck" => "the wreck size",
				"type" => "the salvage type",
				"material" => "what was collected",
				"rank" => "the contract rank",
				"distance" => "the distance",
				"size" => "the contract size",
				"tier" => "the ore (or its tier)",
				"method" => "the mining method",
				"quality" => "the deposit quality (0-1000)",
				_ => f
			};
		}
		return null;
	}

	/// <summary>The run's score and, when it scores nothing, why.</summary>
	public static (double Score, string? NotCounted) Score(IndustryRules rules, IndustryRun r)
	{
		if (Missing(rules, r) is { } gap) return (0, "needs " + gap);
		if (rules.Ships.Count > 0 && !In(r.Ship, rules.Ships)) return (0, "ship not eligible for this event");
		if (rules.Require.Any(c => !Holds(c, r))) return (0, rules.RequireText ?? "not eligible for this event");
		double s = (rules.Format, rules.Kind) switch
		{
			(IndustryFormats.Target, _) => r.Scu,
			(IndustryFormats.Sprint, IndustryKinds.Salvage) => string.Equals(r.Material, IndustryTables.Rmc, StringComparison.OrdinalIgnoreCase) ? r.Scu : -1,
			(IndustryFormats.Sprint, IndustryKinds.Mining) => r.Scu * IndustryTables.Weight(IndustryTables.OreTiers, TierFor(r)),
			(_, IndustryKinds.Cargo) => IndustryTables.Weight(IndustryTables.Ranks, r.Rank) * IndustryTables.Weight(IndustryTables.Distances, r.Distance)
				* IndustryTables.Weight(IndustryTables.CargoSizes, r.Size) * IndustryTables.PayoutWeight(r.ValueAuec),
			(_, IndustryKinds.Salvage) => IndustryTables.Weight(IndustryTables.WreckSizes, r.Wreck) * IndustryTables.Weight(IndustryTables.SalvageTypes, r.SalvageType) * r.Scu * r.ValueAuec,
			(_, IndustryKinds.Mining) => IndustryTables.Weight(IndustryTables.OreTiers, TierFor(r)) * IndustryTables.Weight(IndustryTables.Methods, r.Method) * r.Scu * r.ValueAuec
				* (rules.QualityMultiplier ? IndustryTables.QualityWeight(r.Quality ?? 0) : 1),
			_ => 0
		};
		if (s < 0) return (0, "only RMC counts in this sprint");
		if (rules.Format != IndustryFormats.Target)
		{
			double add = rules.Bonuses.Where(b => b.When.All(c => Holds(c, r))).Sum(b => b.Add);
			s *= 1 + add;
		}
		return (Math.Round(s, 4), null);
	}

	/// <summary>Whether a run counts toward the standings now: not rejected, scored, and with its screenshot when one is needed (staff can accept one without).</summary>
	public static bool Counts(IndustryRules rules, IndustryRun r) =>
		r.State != IndustryRunStates.Rejected && r.NotCounted == null && (r.State == IndustryRunStates.Accepted || r.Shot || !rules.ScreenshotRequired);

	/// <summary>The standings: every team, best first.</summary>
	public static List<IndustryStanding> Standings(IndustryEvent ev)
	{
		var rules = ev.Rules;
		var rows = new List<IndustryStanding>();
		foreach (var t in ev.Teams)
		{
			var runs = ev.Runs.Where(x => x.TeamId == t.Id).ToList();
			var counted = runs.Where(x => Counts(rules, x)).OrderBy(x => x.LoggedUtc).ToList();
			double mult = rules.TeamMultiplier ? IndustryTables.TeamWeight(t.Size) : 1;
			double raw = counted.Sum(x => x.Score);
			DateTime? reached = null;
			if (rules.Format == IndustryFormats.Target)
			{
				double sum = 0;
				foreach (var x in counted) { sum += x.Scu; if (sum >= rules.TargetScu - 1e-9) { reached = x.LoggedUtc; break; } }
			}
			rows.Add(new IndustryStanding
			{
				TeamId = t.Id,
				Team = t.Name,
				Size = t.Size,
				Multiplier = mult,
				Runs = runs.Count,
				Waiting = runs.Count(x => x.State == IndustryRunStates.Pending),
				Scu = counted.Sum(x => x.Scu),
				ValueAuec = counted.Sum(x => x.ValueAuec),
				Raw = Math.Round(raw, 4),
				Final = t.Disqualified != null ? 0 : Math.Round(raw * mult, 4),
				ReachedUtc = t.Disqualified != null ? null : reached,
				Disqualified = t.Disqualified
			});
		}
		if (ev.Rules.Format == IndustryFormats.Target)
		{
			var ordered = rows.OrderBy(r => r.Disqualified != null).ThenBy(r => r.ReachedUtc ?? DateTime.MaxValue).ThenByDescending(r => r.Scu).ToList();
			int finisher = 0;
			for (int i = 0; i < ordered.Count; i++)
			{
				var r = ordered[i];
				r.Place = i + 1;
				r.Final = Math.Round(r.Scu, 4);
				r.Points = r.Disqualified != null ? 0 : r.ReachedUtc != null ? IndustryTables.TargetPoints(++finisher)
					: Math.Round(Math.Min(IndustryTables.TargetMissMax, IndustryTables.TargetMissMax * r.Scu / Math.Max(1, ev.Rules.TargetScu)), 2);
			}
			return ordered;
		}
		var best = rows.Where(r => r.Disqualified == null).Select(r => r.Final).DefaultIfEmpty(0).Max();
		var list = rows.OrderBy(r => r.Disqualified != null).ThenByDescending(r => r.Final).ThenBy(r => r.Team, StringComparer.OrdinalIgnoreCase).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			var r = list[i];
			r.Place = i > 0 && r.Disqualified == null && Math.Abs(list[i - 1].Final - r.Final) < 1e-9 ? list[i - 1].Place : i + 1;
			r.Points = best > 0 && r.Disqualified == null ? Math.Round(100 * r.Final / best, 2) : 0;
		}
		return list;
	}

	/// <summary>A score for people: whole numbers for large ones, two decimals for multipliers.</summary>
	public static string Show(double score) => Math.Abs(score) >= 1000 ? score.ToString("N0", Inv) : score.ToString("0.##", Inv);
}

/// <summary>Ready-made events from the Industry Series plans, to start from in Race Control.</summary>
public static class IndustryPresets
{
	public sealed record Preset(string Id, string Label, string Code, string Name, string Theme, double Hours, string Prize, string Brief, Func<IndustryRules> Rules);

	private static IndustryRules R(string kind, string format, bool team, Action<IndustryRules>? more = null)
	{
		var r = new IndustryRules { Kind = kind, Format = format, TeamMultiplier = team };
		more?.Invoke(r);
		return r;
	}

	private const string SprintBrief = "Short, live, single-objective event. Solo, Duo or Trio (team size locked at registration). 30 min staging + 3 h event. Be in voice with your screen shared through VDO.Ninja at Start or you are not prize eligible. Log every run with a screenshot as you go - no screenshot, no count. Max 3 pilots per team. Disputes: tag @SupportStaff in #📒-event-logs; organizer decisions are final.";
	private const string SeriesBrief = "24-hour team event, max 3 pilots per team. Log each run with a screenshot before the event closes - no late submissions. Top team = 100 pts, others scaled. Disputes within 1 hour of results posting: tag @SupportStaff. Exploiting the scoring = disqualification.";

	public static readonly Preset[] All =
	{
		new("ss-sprint", "Salvage Sprint (3 h)", "SS_SPRINT", "Salvage Sprint", "Most RMC in 3 hours", 3, "RSI Salvation (6-Month)",
			SprintBrief + " RMC only - Construction Materials and components don't count. Counted at collection, no sale needed.",
			() => R(IndustryKinds.Salvage, IndustryFormats.Sprint, true, r => r.Ships = IndustryTables.SalvageShips.ToList())),
		new("ff-sprint", "Cargo Sprint (3 h)", "FF_SPRINT", "Cargo Sprint", "Most contracts completed (weighted)", 3, "Drake Starlight (LTI · Mojave Paint)",
			SprintBrief + " Only fully completed contracts count. Contractors: Covalex, Red Wind Linehaul, Ling Family Hauling.",
			() => R(IndustryKinds.Cargo, IndustryFormats.Sprint, true)),
		new("mm-sprint", "Mining Sprint (3 h)", "MM_SPRINT", "Mining Sprint", "Most raw ore (weighted by tier)", 3, "Drake Golem (6-Month)",
			SprintBrief + " Counted at extraction, no sale needed. Ship, FPS and ROC all eligible.",
			() => R(IndustryKinds.Mining, IndustryFormats.Sprint, true)),
		new("ff-standard", "Freight Frenzy · Standard", "FF_001", "Freight Frenzy", "Standard", 24, "",
			SeriesBrief + " Only fully completed contracts count. \"Direct\" contracts are logged but add no multiplier.",
			() => R(IndustryKinds.Cargo, IndustryFormats.Series, false)),
		new("ff-longhaul", "Freight Frenzy · The Long Haul", "FF_002", "Freight Frenzy", "The Long Haul", 24, "",
			SeriesBrief + " Solar and Interstellar contracts; runs that start AND end in Pyro or Nyx get an extra 30%.",
			() => R(IndustryKinds.Cargo, IndustryFormats.Series, false, r => r.Bonuses.Add(new IndustryBonus { Label = "Starts and ends in Pyro/Nyx", Add = 0.3, When = { IndustryCondition.Of("both-systems", "Pyro", "Nyx") } }))),
		new("ff-bulk", "Freight Frenzy · Bulk or Bust", "FF_003", "Freight Frenzy", "Bulk or Bust", 24, "",
			SeriesBrief + " Medium and Large contracts; Extra Small and Small are eligible but not competitive. Payout bonus over 1M.",
			() => R(IndustryKinds.Cargo, IndustryFormats.Series, false)),
		new("ff-pyro", "Freight Frenzy · Pyro Circuit", "FF_004", "Freight Frenzy", "Pyro Circuit", 24, "",
			SeriesBrief + " At least one endpoint in Pyro; Stanton-only runs are not eligible.",
			() => R(IndustryKinds.Cargo, IndustryFormats.Series, false, r => { r.Require.Add(IndustryCondition.Of("either-system", "Pyro")); r.RequireText = "at least one endpoint must be in Pyro"; })),
		new("ff-senior", "Freight Frenzy · Senior Circuit", "FF_005", "Freight Frenzy", "Senior Circuit", 24, "",
			SeriesBrief + " Member rank or above only (Member, Experienced, Senior, Master).",
			() => R(IndustryKinds.Cargo, IndustryFormats.Series, false, r => { r.Require.Add(IndustryCondition.Of("rank", "Member", "Experienced", "Senior", "Master")); r.RequireText = "Member rank or above only"; })),
		new("mm-standard", "Mining Mayhem · Standard", "MM_001", "Mining Mayhem", "Standard", 24, "",
			SeriesBrief + " Ship mining only (Prospector, MOLE, Arrastra, Orion); all ores, all locations. Reselling pre-purchased ore does not count.",
			() => R(IndustryKinds.Mining, IndustryFormats.Series, false, r => { r.Require.Add(IndustryCondition.Of("method", "Prospector", "MOLE", "Arrastra", "Orion")); r.RequireText = "ship mining only"; })),
		new("mm-quant", "Mining Mayhem · Quantanium Rush", "MM_002", "Mining Mayhem", "Quantanium Rush", 24, "",
			SeriesBrief + " High-value and rare ore competes; common is eligible but not competitive.",
			() => R(IndustryKinds.Mining, IndustryFormats.Series, false)),
		new("mm-purity", "Mining Mayhem · Purity Challenge", "MM_003", "Mining Mayhem", "Purity Challenge", 24, "",
			SeriesBrief + " Quality multiplier on top of standard scoring; scan screenshot AND sale screenshot required.",
			() => R(IndustryKinds.Mining, IndustryFormats.Series, false, r => r.QualityMultiplier = true)),
		new("mm-multicrew", "Mining Mayhem · Multi-Crew Only", "MM_004", "Mining Mayhem", "Multi-Crew Only", 24, "",
			SeriesBrief + " MOLE, Arrastra and Orion only; no Prospector, ROC or FPS.",
			() => R(IndustryKinds.Mining, IndustryFormats.Series, false, r => { r.Require.Add(IndustryCondition.Of("method", "MOLE", "Arrastra", "Orion")); r.RequireText = "MOLE, Arrastra or Orion only"; })),
		new("mm-refinery", "Mining Mayhem · Refinery Run (48 h)", "MM_005", "Mining Mayhem", "Refinery Run", 48, "",
			SeriesBrief + " 48-hour season finale; refined product scores highest.",
			() => R(IndustryKinds.Mining, IndustryFormats.Series, false)),
		new("ss-standard", "Salvage Scramble · Standard", "SS_001", "Salvage Scramble", "Standard", 24, "",
			SeriesBrief + " All methods, all locations. Each sale is one run; Construction Materials refinery jobs must be submitted in the window.",
			() => R(IndustryKinds.Salvage, IndustryFormats.Series, false)),
		new("ss-wake", "Salvage Scramble · In The Wake", "SS_002", "Salvage Scramble", "In The Wake", 24, "",
			SeriesBrief + " In the Wake of Disaster missions get an extra 20%.",
			() => R(IndustryKinds.Salvage, IndustryFormats.Series, false, r => r.Bonuses.Add(new IndustryBonus { Label = "In the Wake of Disaster", Add = 0.2, When = { IndustryCondition.Of("mission", "In the Wake of Disaster") } }))),
		new("ss-components", "Salvage Scramble · Component Hunt", "SS_003", "Salvage Scramble", "Component Hunt", 24, "",
			SeriesBrief + " Components dominate; components from Large and Capital wrecks get an extra 30%. Sale-terminal screenshot required.",
			() => R(IndustryKinds.Salvage, IndustryFormats.Series, false, r => r.Bonuses.Add(new IndustryBonus { Label = "Large/Capital components", Add = 0.3, When = { IndustryCondition.Of("wreck", "Large", "Capital"), IndustryCondition.Of("type", "Component Recovery") } }))),
		new("ss-salvation", "Salvage Scramble · Salvation Sprint (race)", "SS_004", "Salvage Scramble", "Salvation Sprint", 24, "",
			SeriesBrief + " RSI Salvation only. First team to sell and log 500 SCU (RMC + Construction Materials) wins; the official finish is the timestamp on the final sale screenshot.",
			() => R(IndustryKinds.Salvage, IndustryFormats.Target, false, r => { r.TargetScu = 500; r.Ships = new() { "Salvation" }; }))
	};
}
