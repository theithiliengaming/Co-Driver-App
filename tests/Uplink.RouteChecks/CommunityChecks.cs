using Uplink.Contracts;
using Uplink.Navigation;
using Uplink.Protocol;

/// <summary>v2.1 Community Tracks: zones, pre-start steps, settings checks, clock and ranks.</summary>
internal static class CommunityChecks
{
	public static void Run(Action<bool, string> Check)
	{
		const double R = 295;
		Vec3 P(double lat, double lon, double h = 0) => Geodetic.ToLocal(new Geographic(lat, lon, h), R);
		Vec3 hab = P(10, 20, 100);
		var zone = new CommunityZone { Name = "Shelter", X = hab.X, Y = hab.Y, Z = hab.Z, RadiusM = 8, HalfHeightM = 3 };
		bool In(Vec3 v) => CommunityRules.Inside(zone, v.X, v.Y, v.Z);
		Check(In(hab) && In(P(10, 20, 102.5)) && !In(P(10, 20, 104)) && !In(P(10, 20, 96.5)), "zone: inside the shelter's height, not above or below it");
		Vec3 beside = MapTools.Destination(hab, 90, 0.006, R), outside = MapTools.Destination(hab, 90, 0.009, R);
		Check(In(beside) && !In(outside), "zone: 6 m across is in, 9 m is out");
		var ball = new CommunityZone { X = hab.X, Y = hab.Y, Z = hab.Z, RadiusM = 5, HalfHeightM = 0 };
		Check(CommunityRules.Inside(ball, hab.X, hab.Y, hab.Z + 0.004) && !CommunityRules.Inside(ball, hab.X, hab.Y, hab.Z + 0.006), "zone: with no height it's a sphere");

		var at = new CommunityStep { Kind = CommunityStepKinds.At, Text = "Start at the pad", X = hab.X, Y = hab.Y, Z = hab.Z, RadiusM = 25 };
		var foot = new CommunityStep { Kind = CommunityStepKinds.OnFootAt, Text = "Leave the vehicle here", X = hab.X, Y = hab.Y, Z = hab.Z, RadiusM = 25 };
		var inZone = new CommunityStep { Kind = CommunityStepKinds.Zone, Text = "Begin inside the shelter", X = hab.X, Y = hab.Y, Z = hab.Z, RadiusM = 8, HalfHeightM = 3 };
		var tick = new CommunityStep { Kind = CommunityStepKinds.Tick, Text = "Backpack shown on camera" };
		(double, double, double) Here(Vec3 v) => (v.X, v.Y, v.Z);
		Vec3 near = MapTools.Destination(hab, 0, 0.02, R), far = MapTools.Destination(hab, 0, 0.05, R);
		Check(CommunityRules.Met(at, Here(near), false) && !CommunityRules.Met(at, Here(far), true) && !CommunityRules.Met(at, null, true), "steps: at the spot by position only (the app can't vouch for it)");
		Check(CommunityRules.Met(foot, Here(near), true) && !CommunityRules.Met(foot, Here(near), false) && !CommunityRules.Met(foot, Here(far), true), "steps: leave the vehicle here needs the spot and on foot");
		Check(CommunityRules.Met(inZone, Here(hab), false) && !CommunityRules.Met(inZone, Here(near), true), "steps: inside the shelter, by position");
		Check(CommunityRules.Met(tick, null, true) && !CommunityRules.Met(tick, Here(hab), false), "steps: a tick box is the racer's word");
		Check(CommunityStepKinds.ServerChecks(CommunityStepKinds.Zone) && !CommunityStepKinds.ServerChecks(CommunityStepKinds.InVehicle), "steps: the server checks spots and zones; the app vouches for the rest");

		var good = new CommunityTrackSettings { TrackId = Guid.NewGuid(), RaceType = CommunityRaceTypes.Ground, Steps = [at, foot, inZone, tick] };
		Check(CommunityRules.Problem(good) == null, "settings: a ground track with four steps is fine");
		Check(CommunityRules.Problem(new CommunityTrackSettings()) == "pick a track", "settings: a track is needed");
		Check(CommunityRules.Problem(new CommunityTrackSettings { TrackId = Guid.NewGuid(), Steps = [new CommunityStep { Kind = CommunityStepKinds.At, Text = "Here" }] }) == "'Here' needs its spot", "settings: a spot step needs its spot");
		Check(CommunityRules.Problem(new CommunityTrackSettings { TrackId = Guid.NewGuid(), CountdownSeconds = 1 }) != null && CommunityRules.Problem(new CommunityTrackSettings { TrackId = Guid.NewGuid(), RaceType = "boat" }) != null, "settings: a 1 s countdown or an unknown race type is refused");
		Check(CommunityRules.Problem(new CommunityTrackSettings { TrackId = Guid.NewGuid(), FinishZone = new CommunityZone { RadiusM = 5 } }) != null, "settings: a finish zone needs its spot");

		Check(CommunityRules.Clock(83_456) == "1:23.456" && CommunityRules.Clock(3_723_004) == "1:02:03.004", "clock: m:ss.fff and h:mm:ss.fff");
		var board = new[] { new CommunityTime { TimeMs = 60_000 }, new CommunityTime { TimeMs = 70_000 } };
		Check(CommunityRules.Rank(board, 50_000) == 1 && CommunityRules.Rank(board, 65_000) == 2 && CommunityRules.Rank(board, 90_000) == 3, "rank: where a time lands on the board");
		Check(CommunityRaceTypes.Words(CommunityRaceTypes.OnFoot) == "On Foot" && CommunityRaceTypes.Words("x") == "Other", "race types in words");
	}
}
