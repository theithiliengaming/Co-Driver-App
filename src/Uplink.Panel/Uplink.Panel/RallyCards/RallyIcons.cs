using System.Collections.Generic;
using System.Linq;

namespace Uplink.Panel.RallyCards;

/// <summary>The built-in Rally Cards icons, drawn as line paths in a 24 × 24 box (the Co-Driver menu-icon style).</summary>
public static class RallyIcons
{
	public sealed record Icon(string Id, string Label, string Path, bool Mirror = false);

	private const string Easy = "M8,21 L8,14 C8,10 12,7 18,5 M14,3 L18,5 L15.5,9";
	private const string Medium = "M8,21 L8,13 C8,9 11,7 18,7 M15,4 L18,7 L15,10";
	private const string Hard = "M8,21 L8,10 L18,10 M15,7 L18,10 L15,13";
	private const string Hairpin = "M8,21 L8,9 C8,3.5 16,3.5 16,9 L16,15 M13,12 L16,15 L19,12";
	private const string Keep = "M9,21 L9,13 L15,8 L15,3 M12,6 L15,3 L18,6";

	public static readonly IReadOnlyList<Icon> All = new[]
	{
		new Icon("left-easy", "Easy left", Easy, Mirror: true),
		new Icon("right-easy", "Easy right", Easy),
		new Icon("left-medium", "Medium left", Medium, Mirror: true),
		new Icon("right-medium", "Medium right", Medium),
		new Icon("left-hard", "Hard left", Hard, Mirror: true),
		new Icon("right-hard", "Hard right", Hard),
		new Icon("left-hairpin", "Hairpin left", Hairpin, Mirror: true),
		new Icon("right-hairpin", "Hairpin right", Hairpin),
		new Icon("keep-left", "Keep left", Keep, Mirror: true),
		new Icon("keep-right", "Keep right", Keep),
		new Icon("straight", "Straight", "M12,21 L12,4 M7,9 L12,4 L17,9"),
		new Icon("crest", "Crest", "M3,17 C8,7 16,7 21,17 M3,20.5 L21,20.5"),
		new Icon("jump", "Jump", "M2,18 L10,18 L14,11 M16,8.5 C17.5,7.5 19,7.5 21,9 M2,21 L22,21"),
		new Icon("dip", "Dip", "M3,8 C8,18 16,18 21,8 M3,4.5 L21,4.5"),
		new Icon("caution", "Caution", "M12,3 L22,20 L2,20 Z M12,9 L12,14 M12,16.5 L12,17.5"),
		new Icon("double-caution", "Double caution", "M8,4 L15,18 L1,18 Z M16,4 L23,18 L19,18 M8,9 L8,13 M8,15 L8,16"),
		new Icon("dont-cut", "Don't cut", "M5,20 C5,11 10,5 20,5 M4,4 L20,20"),
		new Icon("narrow", "Narrow", "M7,3 L10.5,12 L7,21 M17,3 L13.5,12 L17,21"),
		new Icon("checkpoint", "Checkpoint", "M6,21 L6,3 M6,4 L18,4 L15,8 L18,12 L6,12"),
		new Icon("finish", "Finish", "M5,21 L5,3 M5,4 L19,4 L19,13 L5,13 M9.7,4 L9.7,13 M14.3,4 L14.3,13 M5,8.5 L19,8.5"),
		new Icon("service", "Refuel / service", "M6,21 L6,5 L14,5 L14,21 M4,21 L16,21 M6,10 L14,10 M14,8 L18,11 L18,17 A1.5,1.5 0 0,0 21,17 L21,9"),
		new Icon("landmark", "Landmark", "M12,2 L12,6 M8,21 L12,6 L16,21 M9.5,15 L14.5,15 M6,21 L18,21"),
		new Icon("outpost", "Outpost", "M4,20 L4,10 L12,5 L20,10 L20,20 Z M10,20 L10,15 L14,15 L14,20"),
		new Icon("cave", "Cave", "M2,20 C3,10 8,5 12,5 C16,5 21,10 22,20 Z M8,20 C8,15 10,12.5 12,12.5 C14,12.5 16,15 16,20"),
		new Icon("bridge", "Bridge", "M2,10.5 L22,10.5 M2,14 L22,14 M5,14 L5,20 M19,14 L19,20 M2,10.5 C7,4.5 17,4.5 22,10.5"),
		new Icon("quantum", "Quantum point", "M12,8 A4,4 0 1,0 12,16 A4,4 0 1,0 12,8 M12,2 L12,6 M12,18 L12,22 M2,12 L6,12 M18,12 L22,12 M5,5 L7.5,7.5 M16.5,16.5 L19,19 M19,5 L16.5,7.5 M7.5,16.5 L5,19")
	};

	/// <summary>Route marker icons on a card are stored as "marker:" + the marker icon's id.</summary>
	public const string MarkerPrefix = "marker:";

	public static bool IsMarker(string? id) => id != null && id.StartsWith(MarkerPrefix, System.StringComparison.Ordinal);

	public static string? MarkerId(string? id) => IsMarker(id) ? id![MarkerPrefix.Length..] : null;

	public static bool Has(string? id) => id != null && (All.Any(i => i.Id == id) || IsMarker(id) && Uplink.Navigation.RouteIcons.IsKnown(MarkerId(id)));
	public static Icon Get(string? id) => All.FirstOrDefault(i => i.Id == id) ?? All[0];
}
