using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Protocol;

namespace Uplink.Panel;

/// <summary>One track in Race Control's Track Library: the server's summary, and whether this PC has it yet.</summary>
public sealed record RaceControlTrack(MapSummary Summary, bool OnThisPc, bool SentByMe)
{
	public string SentBy => Summary.SharedBy == "core" || string.IsNullOrEmpty(Summary.SharedByName) ? "On the server" : "Sent by " + Summary.SharedByName;
}

/// <summary>
/// v2.1 (owner, 27 Dec 2026): Race Control's Track Library. Event staff send a route and it becomes an official track on
/// the server; every racer's Uplink lists and downloads the official tracks. Refresh asks the server to read its tracks
/// again (tracks the owner put on the droplet too) and brings this PC's copies up to date; a change on the server comes
/// to every open library by itself.
/// </summary>
public interface ITrackLibrarySource
{
	/// <summary>The server's official tracks, as last listed to this PC.</summary>
	IReadOnlyList<RaceControlTrack> OfficialTracks { get; }

	/// <summary>True when this account has a staff key (it may send and take out tracks).</summary>
	bool IsStaff { get; }

	event Action? TracksChanged;

	/// <summary>Sends a route to the library as a track (sending it again replaces it). Null when done, else the problem.</summary>
	Task<string?> SendRouteAsync(RouteLayer route);

	/// <summary>Takes a track out of the library (whoever sent it, or a moderator). Null when done, else the problem.</summary>
	Task<string?> RemoveAsync(Guid trackId);

	/// <summary>The server reads its tracks again and this PC downloads what changed. A line to show.</summary>
	Task<string> RefreshAsync();

	/// <summary>v2.1: where you are now (body-local km), for setting a step's spot or a zone; null when unknown.</summary>
	Vec3? HereKm();
}

/// <summary>A route as a track package (.pfmap bytes), on the body and frame of a track already on that moon or planet.</summary>
public static class RouteTrackPackage
{
	/// <summary>The package, or null with why it can't be a track yet.</summary>
	public static byte[]? Make(RouteLayer route, IReadOnlyList<MapDefinition> tracks, out MapDefinition? track, out string? problem)
	{
		track = null;
		if (TrackRoutes.CantBeATrack(route) is { } why) { problem = "it can't be a track yet: " + why; return null; }
		MapDefinition? on = tracks.FirstOrDefault(t => t.Id == route.ForMapId) ?? tracks.FirstOrDefault(t => t.Frame.Container == route.Container);
		if (on == null) { problem = "there's no track on " + route.Container + " to take its frame from - build the route on a track first (Tracks ▸ Build a route on it)"; return null; }
		track = TrackRoutes.ToTrack(route, on.Location, on.Kind == MapKind.Body, on.Frame.ContainerId);
		if (!MapEditing.TryPack(track, new Dictionary<string, byte[]>(), null, out byte[] package, out string? packProblem))
		{
			problem = "it couldn't be made into a track: " + packProblem;
			return null;
		}
		problem = null;
		return package;
	}

	/// <summary>The line for a failed upload: the server's reason, said plainly.</summary>
	public static string? Problem(MapUploadAnswer answer) => answer.Done ? null : string.IsNullOrEmpty(answer.Error) ? "the server didn't take it" : answer.Error;
}
