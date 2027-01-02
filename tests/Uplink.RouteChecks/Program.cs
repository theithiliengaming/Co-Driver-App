using Uplink.Protocol;
// Checks for My Routes: run with `dotnet run --project tests/Uplink.RouteChecks`. Exit code 1 on any failure.
using System.Text;
using Uplink.Contracts;
using Uplink.Navigation;

var failures = 0;
var checks = 0;
void Check(bool ok, string what)
{
	checks++;
	if (!ok) failures++;
	Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what);
}

const string Daymar = "OOC_Stanton_2b_Daymar";
var daymarId = Guid.Parse("63e9c66c-81e9-47fd-9b51-a89e0d4e7d00");

PositionSample At(double x, double y, double z, string container = Daymar) => new()
{
	TimestampUtc = new DateTime(2026, 12, 13, 1, 0, 0, DateTimeKind.Utc),
	Global = new Vec3(1, 2, 3),
	Local = new Vec3(x, y, z),
	ContainerClassification = container,
};

// Marking
var layer = new RouteLayer { Name = "My Daymar line", ForMapId = daymarId, ForMapName = "Daymar" };
Check(layer.TryMark(At(200.5, -104.9, 190.1), "Rock garden", out var p1, out _) && p1!.Name == "Rock garden", "marks a named point");
Check(layer.Container == Daymar, "the first mark sets the route's container");
Check(layer.TryMark(At(201, -105, 190), null, out var p2, out _) && p2!.Name == "Point 2", "an unnamed mark gets a number");
Check(!layer.TryMark(At(1, 2, 3, "OOC_Stanton_2a_Cellin"), null, out _, out var elsewhere) && elsewhere!.Contains("Cellin"), "refuses a mark on another moon");
Check(!layer.TryMark(new PositionSample { TimestampUtc = DateTime.UtcNow, Global = new Vec3(1, 2, 3) }, null, out _, out _), "refuses a mark without a local position");
Check(!layer.TryMark(null, null, out _, out _), "refuses a mark with no position");
layer.TryMark(At(202, -106, 191), "Cliff edge", out var p3, out _);
p3!.Icon = "cliff";
p3.Colour = "#FF4D4D";
Check(layer.Points.Select(p => p.Id).Distinct().Count() == 3, "point ids are unique");

// Order
Check(layer.Move(p3.Id, -1) && layer.IndexOf(p3.Id) == 1, "moves a point up");
Check(!layer.Move(p1!.Id, -1), "the first point cannot move up");
Check(layer.Move(p1.Id, 5) && layer.IndexOf(p1.Id) == 2, "moving past the end stops at the end");
Check(layer.Remove(p2!.Id) && layer.Points.Count == 2, "deletes a point");
var p4Id = layer.NewPointId();
Check(layer.Points.All(p => p.Id != p4Id), "a new id after a delete is not reused");

// File round trip
p1.Note = "stay left of the boulder";
p1.Shown = false;
var bytes = RouteFile.Write(layer);
var text = Encoding.UTF8.GetString(bytes);
Check(text.Contains("\"kind\": \"route-layer\"") && text.Contains("\"localKm\""), "writes a map.json-shaped route file");
Check(RouteFile.TryRead(bytes, out var back, out var problem), "reads its own file back" + (problem is null ? "" : ": " + problem));
Check(back!.Id == layer.Id && back.Name == layer.Name && back.ForMapId == daymarId && back.Container == Daymar, "keeps id, name, track and container");
Check(back.Points.Select(p => p.Id).SequenceEqual(layer.Points.Select(p => p.Id)), "keeps the order");
var b3 = back.Points.First(p => p.Id == p3.Id);
Check(b3.Icon == "cliff" && b3.Colour == "#FF4D4D" && b3.X == 202 && b3.Z == 191, "keeps icon, color and position");
var b1 = back.Points.First(p => p.Id == p1.Id);
Check(!b1.Shown && b1.Note == "stay left of the boulder", "keeps on/off and the note");
Check(back.LapsEnabled && !text.Contains("lapsEnabled"), "lap timing is on for a route by default (and not written)");
layer.LapsEnabled = false;
Check(RouteFile.TryRead(RouteFile.Write(layer), out var lapsOff, out _) && !lapsOff!.LapsEnabled && !layer.Clone().LapsEnabled, "keeps a route's Lap Timing switch off (file and copy)");
layer.LapsEnabled = true;

// Bad files
Check(!RouteFile.TryRead(Encoding.UTF8.GetBytes("{}"), out _, out _), "refuses an empty object");
var mapJson = File.Exists("maps/daymar/map.json") ? File.ReadAllBytes("maps/daymar/map.json") : Encoding.UTF8.GetBytes("{\"formatVersion\":1,\"kind\":\"body\"}");
Check(!RouteFile.TryRead(mapJson, out _, out var notRoute) && notRoute!.Contains("track"), "a track's map.json is refused with a pointer to the Maps page");
Check(!RouteFile.TryRead(Encoding.UTF8.GetBytes(text.Replace("\"localKm\": [", "\"localKm\": [\"x\",")), out _, out _), "refuses a point without three numbers");
var loose = text.Replace("\"icon\": \"cliff\"", "\"icon\": \"spaceship\"").Replace("#FF4D4D", "purple");
Check(RouteFile.TryRead(Encoding.UTF8.GetBytes(loose), out var looseBack, out _) && looseBack!.Points.First(p => p.Id == p3.Id) is { Icon: "waypoint", Colour: RouteColours.Default }, "an unknown icon or color falls back to the default");
Check(RouteColours.Normalise("ffb020") == "#FFB020" && RouteColours.Normalise("#12345") == null, "color checks");
Check(RouteFile.FileNameFor(layer) == "my-daymar-line.route.json", "export file name");

// Overlay targets
var targets = RouteTargets.From(layer);
Check(targets.Count == 1 && targets[0].Order == 1 && targets[0].Point.Name == "Cliff edge", "only shown points are targets, in route order, labeled with their own name");
Check(targets[0].Point.Frame == NavFrame.Local && targets[0].Point.Container == Daymar && RouteTargets.IsFromRoute(targets[0].Point), "targets are local to the route's container");
layer.Shown = false;
Check(RouteTargets.From(layer).Count == 0, "a hidden layer draws nothing");
layer.Shown = true;
MapDefinition Map(Guid id, string name, string container) => new()
{
	Id = id, Name = name, Location = "Stanton", Frame = new MapFrame(container, 2), CentreKm = [0, 0, 0], RangeKm = 320,
	Models = Array.Empty<MapModel>(), Points = Array.Empty<MapPoint>(),
};
var daymarMap = Map(daymarId, "Daymar", Daymar);
var otherMap = Map(Guid.NewGuid(), "Cellin loop", "OOC_Stanton_2a_Cellin");
var sameMoon = Map(Guid.NewGuid(), "Daymar copy", Daymar);
Check(RouteTargets.AppliesTo(layer, daymarMap) && RouteTargets.AppliesTo(layer, sameMoon) && !RouteTargets.AppliesTo(layer, otherMap), "a layer goes with its track or moon only");
Check(RouteTargets.Shows(layer, null, null) && RouteTargets.Shows(layer, daymarMap, null), "a route shows with no track, and with its own track");
Check(!RouteTargets.Shows(layer, otherMap, "OOC_Stanton_2a_Cellin") && RouteTargets.Shows(layer, otherMap, layer.Container), "with another track chosen, a route still shows on its own moon or planet");
Check(!RouteTargets.Shows(null, null, layer.Container), "no route, nothing shows");
Check(RouteBodies.Where(layer) == "Daymar  ·  " && RouteBodies.Where(new RouteLayer()) == "", "route lists name the route's moon or planet");

// Store
var folder = Path.Combine(Path.GetTempPath(), "uplink-routes-" + Guid.NewGuid().ToString("N"));
var store = new RouteStore(folder);
store.Load();
var changes = 0;
store.Changed += () => changes++;
Check(store.All.Count == 0, "a new store is empty");
Check(store.Save(layer, out _) && File.Exists(Path.Combine(folder, RouteFile.FileNameFor(layer))) && store.FileOf(layer.Id) == Path.Combine(folder, RouteFile.FileNameFor(layer)), "saves a route file named like its export");
{
	// Renaming moves the file; an older file named by the route's id moves to the name; same names don't clash.
	var rf = Path.Combine(Path.GetTempPath(), "uplink-routenames-" + Guid.NewGuid().ToString("N"));
	Directory.CreateDirectory(rf);
	var legacy = new RouteLayer { Name = "Old Line", Container = Daymar };
	File.WriteAllBytes(Path.Combine(rf, legacy.Id.ToString("N") + RouteFile.Extension), RouteFile.Write(legacy));
	var rs = new RouteStore(rf);
	rs.Load();
	var got = rs.Find(legacy.Id)!;
	rs.Save(got, out _);
	Check(File.Exists(Path.Combine(rf, "old-line.route.json")) && !File.Exists(Path.Combine(rf, legacy.Id.ToString("N") + RouteFile.Extension)), "an older file named by id is renamed after the route when saved");
	got.Name = "New Line";
	rs.Save(got, out _);
	Check(File.Exists(Path.Combine(rf, "old-line.route.json")) && !File.Exists(Path.Combine(rf, "new-line.route.json")), "once it has a file, renaming a route keeps saving to that same file");
	var twin = new RouteLayer { Name = "Old Line", Container = Daymar };
	rs.Save(twin, out _);
	Check(File.Exists(Path.Combine(rf, "old-line-2.route.json")) && rs.FileOf(twin.Id)!.EndsWith("old-line-2.route.json"), "a never-saved route with a name that's taken gets its own file (-2)");
	var reload = new RouteStore(rf);
	reload.Load();
	Check(reload.All.Count == 2, "both come back after a restart");
	Check(rs.Delete(twin.Id, out _) && !File.Exists(Path.Combine(rf, "old-line-2.route.json")), "deleting removes its file");

	// Files anywhere: a new route has no file until Save As; Import links a file where it is; Unlink keeps the file.
	var lnkDir = Path.Combine(Path.GetTempPath(), "uplink-elsewhere-" + Guid.NewGuid().ToString("N"));
	Directory.CreateDirectory(lnkDir);
	var fresh = new RouteLayer { Name = "Fresh", Container = Daymar };
	rs.AddUnsaved(fresh);
	Check(rs.HasUnsaved(fresh.Id) && rs.FileOf(fresh.Id) == null, "a route made in the app has no file until it's saved");
	string chosen = Path.Combine(lnkDir, "my fresh route.route.json");
	Check(rs.SaveAs(fresh, chosen, out _) && File.Exists(chosen) && rs.FileOf(fresh.Id) == chosen && !rs.HasUnsaved(fresh.Id), "the first save writes where you chose");
	fresh.Points.Add(new RoutePoint { Id = "p1", Name = "P1", X = 1, Y = 2, Z = 3 });
	rs.Edited(fresh, out _);
	rs.Save(fresh, out _);
	Check(RouteFile.TryRead(File.ReadAllBytes(chosen), out var lnkBack, out _) && lnkBack!.Points.Count == 1, "later saves overwrite that same file");
	var afterRestart = new RouteStore(rf);
	afterRestart.Load();
	Check(afterRestart.Find(fresh.Id) != null && afterRestart.FileOf(fresh.Id) == chosen, "My Routes remembers a file outside the routes folder after a restart");
	var shared = new RouteLayer { Name = "Shared", Container = Daymar };
	string sharedPath = Path.Combine(lnkDir, "shared.route.json");
	File.WriteAllBytes(sharedPath, RouteFile.Write(shared));
	Check(afterRestart.Link(sharedPath, out var linked, out bool wasThere, out _) && !wasThere && afterRestart.FileOf(shared.Id) == sharedPath && !File.Exists(Path.Combine(rf, "shared.route.json")), "Import links the file where it is (no copy)");
	shared.Name = "Shared (edited outside)";
	System.Threading.Thread.Sleep(20);
	File.WriteAllBytes(sharedPath, RouteFile.Write(shared));
	File.SetLastWriteTimeUtc(sharedPath, DateTime.UtcNow.AddSeconds(5));
	Check(afterRestart.CheckFiles() && afterRestart.Find(shared.Id)!.Name == "Shared (edited outside)", "a file saved by something else is read again");
	var dropIn = new RouteLayer { Name = "Dropped in", Container = Daymar };
	File.WriteAllBytes(Path.Combine(rf, "dropped-in.route.json"), RouteFile.Write(dropIn));
	Check(afterRestart.CheckFiles() && afterRestart.Find(dropIn.Id) != null, "a new file in the routes folder shows up in My Routes");
	afterRestart.Unlink(shared.Id);
	Check(afterRestart.Find(shared.Id) == null && File.Exists(sharedPath), "Remove from My Routes keeps the file");
	File.Delete(chosen);
	Check(afterRestart.CheckFiles() && afterRestart.IsMissing(fresh.Id), "a file moved or deleted outside the app is marked missing");
}
store.SetActive(layer.Id);
Check(store.Active?.Id == layer.Id && store.ActiveTargets.Count == 1, "sets the active layer and its targets");
store.SetMarkIntoActive(false);
var again = new RouteStore(folder);
again.Load();
Check(again.All.Count == 1 && again.ActiveId == layer.Id && !again.MarkIntoActive, "remembers routes, the active layer and the mark setting");
var made = again.Create("Second line", daymarId, "Daymar", Daymar);
Check(again.All.Count == 2 && again.Find(made.Id) != null, "creates a route");
Check(again.TryImport(bytes, out var imported, out var replaced, out _) && replaced && imported!.Id == layer.Id && again.All.Count == 2, "importing the same route replaces it");
var copy = RouteFile.Write(new RouteLayer { Name = "Friend's line", Container = Daymar });
Check(again.TryImport(copy, out _, out var replaced2, out _) && !replaced2 && again.All.Count == 3, "importing another route adds it");
Check(again.Delete(layer.Id, out _) && again.Active == null && again.All.Count == 2, "deleting the active route clears the overlay");
File.WriteAllText(Path.Combine(folder, "broken" + RouteFile.Extension), "{ nope");
again.Load();
Check(again.All.Count == 2 && again.LoadProblems.Count == 1, "a broken file is reported, the rest load");
Check(changes > 0, "the store reports changes");
Directory.Delete(folder, recursive: true);

// Icons
Check(RouteIcons.All.Select(i => i.Id).Distinct().Count() == RouteIcons.All.Count && RouteIcons.Find("nope").Id == RouteIcons.Default, "icon ids are unique and unknown ones fall back");

Check(RouteIcons.All.All(i => RouteIcons.Groups.Contains(i.Group)) && RouteIcons.Groups.All(g => RouteIcons.InGroup(g).Any()), "every icon is in a listed group, and no group is empty");
Check(RouteIcons.All.All(i => i.Shape != null || i.Line != null), "every icon draws something");
Check(RouteIcons.All.All(i => i.SuggestedColour == null || RouteColours.Normalise(i.SuggestedColour) != null), "suggested colors are colors");
var wp = RouteIcons.Find("waypoint");
var d3 = RouteIcons.Find("caution-3");
var nav = RouteIcons.Find("wp-navigation");
Check(RouteIcons.ColourAfterChange(RouteColours.Default, wp, d3) == "#FF4D4D", "a default-colored point takes the new icon's color");
Check(RouteIcons.ColourAfterChange("#FF4D4D", d3, nav) == "#FF6BD6", "a point still in the old icon's color takes the new one's");
Check(RouteIcons.ColourAfterChange("#5BE37D", d3, nav) == "#5BE37D", "a color the racer chose is kept");
Check(RouteIcons.ColourAfterChange("#FF4D4D", d3, wp) == RouteColours.Default, "back to a plain icon, back to the default color");
Check(RouteIcons.Find("caution-2").Shape!.Split('M').Length - 1 == 4, "caution 2 is two marks (bar and dot each)");
var fiaLayer = new RouteLayer { Name = "FIA", Container = Daymar };
fiaLayer.Points.Add(new RoutePoint { Id = "p1", Icon = "canyon", Colour = "#FFE45C" });
Check(RouteFile.TryRead(RouteFile.Write(fiaLayer), out var fiaBack, out _) && fiaBack!.Points[0].Icon == "canyon", "new icons survive a save");

// Following the route: next point and its note
var run = new RouteLayer { Name = "Run", Container = Daymar };
for (var i = 1; i <= 4; i++) run.Points.Add(new RoutePoint { Id = "p" + i, Name = "P" + i, Note = i == 2 ? "brake before the lip" : "" });
var runTargets = RouteTargets.From(run);
List<(RouteTarget, double?)> At4(params double?[] km) => runTargets.Select((t, i) => (t, km[i])).ToList();
var progress = new RouteProgress();
var n = progress.Update(At4(3.0, 9.0, 15.0, 20.0));
Check(n != null && n.Target.Name == "P1" && n.Position == 1 && n.Count == 4 && !n.Approaching && n.Then?.Name == "P2", "before the start the next point is the first");
n = progress.Update(At4(0.05, 6.0, 12.0, 18.0));
Check(n?.Target.Name == "P2", "passing point 1 moves on to point 2");
n = progress.Update(At4(0.5, 1.2, 8.0, 15.0));
Check(n?.Target.Name == "P2" && n.Approaching && n.Target.Note == "brake before the lip", "coming up to point 2 shows its note");
n = progress.Update(At4(5.0, 4.0, 0.02, 3.0));
Check(n?.Target.Name == "P4" && n.Then == null, "skipping point 2 and passing 3 goes on to 4");
n = progress.Update(At4(20.0, 15.0, 3.0, 0.01));
Check(n == null && progress.Finished, "passing the last point finishes the route");
n = progress.Update(At4(0.03, 9.0, 15.0, 20.0));
Check(n?.Target.Name == "P2", "back at point 1 (a restart) starts over");
run.Points.Insert(1, new RoutePoint { Id = "p9", Name = "New" });
runTargets = RouteTargets.From(run);
n = progress.Update(runTargets.Select(t => (t, (double?)50.0)).ToList());
Check(n?.Target.Name == "New", "a point added after the last passed one becomes the next");
progress.Reset();
n = progress.Update(runTargets.Select(t => (t, (double?)null)).ToList());
Check(n?.Target.Name == "P1" && !n.Approaching, "reset starts from the first; no distance, no note yet");

// v2.1.5: an out and back with a loop at the far end (owner's New Babbage route): the same spots on the way out and
// back under different names, and a start that's also the finish. Drive it and the points must come up in order.
{
	var ob = new RouteLayer { Name = "Out and back", Container = Daymar };
	var spots = new List<(string Name, double X, double Y)> { ("Start", 0, 0), ("CP1", 0.6, 0), ("Mk1", 1.2, 0.1), ("CP2", 1.8, 0), ("J", 2.4, 0) };
	var loopSpots = new List<(string Name, double X, double Y)> { ("L1", 3.0, 0.4), ("L2", 3.4, 0), ("L3", 3.0, -0.4) };
	var seq = new List<(string Name, double X, double Y)>(spots);
	seq.AddRange(loopSpots);
	seq.Add(("J back", 2.4, 0));
	for (int k = spots.Count - 2; k >= 1; k--) seq.Add((spots[k].Name + " back", spots[k].X, spots[k].Y));
	seq.Add(("Finish", 0, 0));
	for (int k = 0; k < seq.Count; k++) ob.Points.Add(new RoutePoint { Id = "ob" + k, Name = seq[k].Name, X = seq[k].X, Y = seq[k].Y, Z = 0 });
	var obTargets = RouteTargets.From(ob);
	var obProgress = new RouteProgress();
	List<(RouteTarget, double?)> From(double x, double y) => obTargets.Select(t => (t, (double?)Math.Sqrt((t.Point.X - x) * (t.Point.X - x) + (t.Point.Y - y) * (t.Point.Y - y)))).ToList();
	var nexts = new List<string>();
	void Drive(double x0, double y0, double x1, double y1)
	{
		int steps = (int)Math.Ceiling(Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) / 0.01);
		for (int k = 1; k <= steps; k++)
		{
			double f = (double)k / steps;
			var nx = obProgress.Update(From(x0 + (x1 - x0) * f, y0 + (y1 - y0) * f));
			string name = nx?.Target.Name ?? "(finished)";
			if (nexts.Count == 0 || nexts[^1] != name) nexts.Add(name);
		}
	}
	obProgress.Update(From(-0.3, 0));
	nexts.Add(obProgress.Update(From(-0.3, 0))!.Target.Name);
	Drive(-0.3, 0, 0, 0);
	for (int k = 1; k < seq.Count; k++) Drive(seq[k - 1].X, seq[k - 1].Y, seq[k].X, seq[k].Y);
	var expected = new List<string> { "Start" };
	expected.AddRange(seq.Skip(1).Select(x => x.Name));
	expected.Add("(finished)");
	Check(nexts.SequenceEqual(expected), "out and back: every point comes up in order, out, round the loop and back (" + string.Join(" > ", nexts) + ")");
	Check(obProgress.Finished, "out and back: the finish (the start's spot) finishes the run");
	nexts.Clear();
	Drive(0, 0, -0.3, 0);
	Drive(-0.3, 0, 0, 0);
	Drive(0, 0, 0.6, 0);
	Check(nexts.SequenceEqual(new[] { "(finished)", "CP1", "Mk1" }), "out and back: back at the start after the finish starts a new run (" + string.Join(" > ", nexts) + ")");
	obProgress.Update(From(0.6, 0));
	var stillOut = obProgress.Update(From(0.6, 0.0));
	Check(stillOut?.Target.Name == "Mk1", "out and back: at CP1 on the way out, the next is Mk1 (not the copy of CP1 on the way back)");
}

// v2.1.5: Add the Way Back from Here, and Add a Finish at the Start.
{
	var wb = new RouteLayer { Name = "Way back", Container = Daymar };
	wb.Points.Add(new RoutePoint { Id = "w1", Name = "Start", Icon = "start", X = 0, Gate = new RouteGate { Kind = RouteGate.Start } });
	wb.Points.Add(new RoutePoint { Id = "w2", Name = "CP1", Icon = "checkpoint", X = 0.5, Gate = new RouteGate { Kind = RouteGate.Checkpoint } });
	wb.Points.Add(new RoutePoint { Id = "w3", Name = "Turn", X = 1.0 });
	wb.Attach("w3", new RoutePoint { Id = "w3h", Name = "Rock", Icon = "caution", X = 1.02 });
	wb.Points.Add(new RoutePoint { Id = "w4", Name = "Loop", X = 1.5, Y = 0.3 });
	int added = wb.AddWayBack("w3", out var wbWhy);
	var names = wb.Points.Select(x => x.Name).ToList();
	Check(added == 4 && names.SequenceEqual(new[] { "Start", "CP1", "Turn", "Rock", "Loop", "Turn (back)", "Rock", "CP1 (back)", "Finish" }), "way back: the marks from here back to the start, in reverse, with their hazards, ending at a Finish (" + string.Join(", ", names) + ")");
	var fin = wb.Points[^1];
	Check(fin.X == 0 && fin.Icon == "finish" && fin.Gate == null && wb.Points[7].Gate?.Kind == RouteGate.Checkpoint && wb.Points.Select(x => x.Id).Distinct().Count() == wb.Points.Count, "way back: the same spots, new ids, checkpoints stay checkpoints, no second start gate");
	Check(wb.AttachedOf(wb.Points[5].Id).Count == 1 && wb.AttachedOf("w3").Count == 1, "way back: the copied hazard goes with the copied mark");
	var fs = new RouteLayer { Name = "Loop", Container = Daymar };
	Check(!fs.FinishAtStart(), "finish at start: nothing to copy on an empty route");
	fs.Points.Add(new RoutePoint { Id = "f1", Name = "Start", X = 2, Y = 3 });
	fs.Points.Add(new RoutePoint { Id = "f2", Name = "Far", X = 4 });
	Check(fs.FinishAtStart() && fs.Points[^1].Name == "Finish" && fs.Points[^1].X == 2 && fs.Points[^1].Y == 3, "finish at start: a Finish at the start's spot");
}

// Stepping by hand (hotkeys)
var stepping = new RouteProgress();
var five = new RouteLayer { Name = "Five", Container = Daymar };
for (var i = 1; i <= 5; i++) five.Points.Add(new RoutePoint { Id = "s" + i, Name = "S" + i });
var fiveTargets = RouteTargets.From(five);
List<(RouteTarget, double?)> At5(params double?[] km) => fiveTargets.Select((t, i) => (t, km[i])).ToList();
stepping.Update(At5(1, 2, 3, 4, 5));
Check(stepping.Step(1) && stepping.Update(At5(1, 2, 3, 4, 5))?.Target.Name == "S2", "the next-point key moves on by one");
Check(stepping.Step(2) && stepping.Update(At5(1, 2, 3, 4, 5))?.Target.Name == "S4", "and again");
Check(stepping.Step(-1) && stepping.Update(At5(1, 2, 3, 4, 5))?.Target.Name == "S3", "the previous-point key moves back");
Check(!stepping.Step(-5) || stepping.Update(At5(1, 2, 3, 4, 5))?.Target.Name == "S1", "stepping back stops at the first point");
stepping.Step(1);
Check(stepping.Update(At5(0.01, 2, 3, 4, 5))?.Target.Name == "S2", "sitting at point 1 after a step does not undo the step");
stepping.Update(At5(0.5, 2, 3, 4, 5));
Check(stepping.Update(At5(0.01, 2, 3, 4, 5))?.Target.Name == "S2", "leaving and coming back to point 1 counts as passing it again");

// Hotkeys
Check(RouteHotkeys.TryNormalise("ctrl + shift + f11", out var hk, out _) && hk == "Ctrl+Shift+F11", "hotkeys are written the standard way");
Check(RouteHotkeys.Split("Ctrl+Shift+F11") == ("F11", "Control,Shift"), "hotkeys split into key and modifiers");
Check(RouteHotkeys.TryNormalise("F11", out var bare, out _) && bare == "F11", "an F-key alone is allowed");
Check(!RouteHotkeys.TryNormalise("N", out _, out _), "a bare letter is refused (typing in chat)");
Check(!RouteHotkeys.TryNormalise("Ctrl+Banana", out _, out _) && !RouteHotkeys.TryNormalise("Hyper+F2", out _, out _), "unknown keys and modifiers are refused");
Check(RouteHotkeys.TryNormalise("", out var none, out _) && none == "", "empty turns a hotkey off");
Check(RouteHotkeys.TryNormalise("mouse4", out var m4, out _) && m4 == "Mouse4" && RouteHotkeys.TryNormalise("XButton2", out var m5, out _) && m5 == "Mouse5", "mouse thumb buttons need no modifier");
Check(RouteHotkeys.TryNormalise("Joy2 Button 14", out var j1, out _) && j1 == "Joy2-B14" && RouteHotkeys.TryNormalise("joy1-b7", out var j2, out _) && j2 == "Joy1-B7", "joystick / HOSAS buttons are written Joy2-B14");
Check(!RouteHotkeys.TryNormalise("Joy17-B1", out _, out _) && !RouteHotkeys.TryNormalise("Joy1-B33", out _, out _), "joysticks 1-16, buttons 1-32");
Check(RouteHotkeys.Split("Joy2-B14") == ("Joy2-B14", "") && RouteHotkeys.Split("Shift+Mouse4") == ("Mouse4", "Shift"), "buttons split for the hotkey reader");
Check(RouteHotkeys.TryNormalise("Alt+VK109", out var vk, out _) && vk == "Alt+VK109" && !RouteHotkeys.TryNormalise("VK109", out _, out _), "other keys by number, with Ctrl or Alt");
var keyFolder = Path.Combine(Path.GetTempPath(), "uplink-routes-" + Guid.NewGuid().ToString("N"));
var keyStore = new RouteStore(keyFolder);
keyStore.Load();
Check(keyStore.NextKey == RouteHotkeys.DefaultNext && keyStore.Focus == RouteFocus.NextAndNear && keyStore.FocusKm == 4.0, "defaults: Ctrl+F11 / Ctrl+Shift+F11, next and within 4 km bright");
Check(!keyStore.SetKeys("Ctrl+F2", "ctrl+f2", out _), "next and previous cannot share a key");
Check(keyStore.SetKeys("Alt+N", "Alt+P", out _), "keys can be changed");
keyStore.SetFocus(RouteFocus.NextOnly, 3);
var keyAgain = new RouteStore(keyFolder);
keyAgain.Load();
Check(keyAgain.NextKey == "Alt+N" && keyAgain.PreviousKey == "Alt+P" && keyAgain.Focus == RouteFocus.NextOnly && keyAgain.FocusKm == 3, "keys and focus are remembered");
Check(!keyAgain.ShortLabels, "full marker labels by default");
keyAgain.SetShortLabels(true);
var keyThird = new RouteStore(keyFolder);
keyThird.Load();
Check(keyThird.ShortLabels, "the short-labels choice is remembered");
Check(keyThird.TurnShown && keyThird.NotesShown && keyThird.PlaceShown && keyThird.BarShown && keyThird.TurnScale == 1.0 && keyThird.BarAnchor == RouteBarAnchor.Centre && keyThird.BarOffsetX == 0 && keyThird.BarPadTop == RouteStore.DefaultBarPadTop && keyThird.TurnKey == "Ctrl+Shift+F8", "route bar defaults: shown, size 1, top center of the game, Ctrl+Shift+F8");
keyThird.SetTurn(false);
keyThird.SetNotes(true);
keyThird.SetPlace(false);
keyThird.SetBarShown(false);
keyThird.SetBarPlacement(RouteBarAnchor.Right, 30, 120);
keyThird.SetBarScale(1.5);
Check(!keyThird.SetTurnKey("Alt+N", out _), "the turn panel key cannot be a route step key");
var keyFourth = new RouteStore(keyFolder);
keyFourth.Load();
Check(!keyFourth.TurnShown && keyFourth.NotesShown && !keyFourth.PlaceShown && !keyFourth.BarShown && keyFourth.BarAnchor == RouteBarAnchor.Right && keyFourth.BarOffsetX == 30 && keyFourth.BarPadTop == 120 && keyFourth.TurnScale == 1.5, "route bar on/off, placement and size are remembered");
Directory.Delete(keyFolder, recursive: true);

// Importing saved places (e.g. PathFinder's nav-points.json)
var placesDir = Path.Combine(Path.GetTempPath(), "uplink-places-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(placesDir);
var pfFile = Path.Combine(placesDir, "pathfinder-nav-points.json");
var pf = new SavedPointStore(pfFile);
pf.Load();
var t0 = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
pf.Save(new NavPoint { Id = "aaa111", Name = "Wreck site", Frame = NavFrame.Local, Container = Daymar, X = 1, Y = 2, Z = 3, SavedUtc = t0 }, out _);
pf.Save(new NavPoint { Id = "bbb222", Name = "Cave", Frame = NavFrame.Local, Container = Daymar, X = 4, Y = 5, Z = 6, SavedUtc = t0 }, out _);
var mine = new SavedPointStore(Path.Combine(placesDir, "uplink-nav-points.json"));
mine.Load();
mine.Save(new NavPoint { Id = "bbb222", Name = "Cave (renamed)", Frame = NavFrame.Local, Container = Daymar, X = 4, Y = 5, Z = 6, SavedUtc = t0.AddDays(1) }, out _);
var pfJson = File.ReadAllText(pfFile);
Check(mine.Import(pfJson, out var pAdded, out var pUpdated, out var pSkipped, out _) && pAdded == 1 && pUpdated == 0 && pSkipped == 1, "importing places adds new ones and keeps a newer copy already here");
Check(mine.All.Any(p => p.Name == "Wreck site") && mine.All.Any(p => p.Name == "Cave (renamed)"), "imported places sit beside your own");
var reread = new SavedPointStore(Path.Combine(placesDir, "uplink-nav-points.json"));
reread.Load();
Check(reread.Count == 2, "imported places are saved");
Check(mine.Import(pfJson, out var again1, out var again2, out _, out _) && again1 == 0 && again2 == 0, "importing the same file twice adds nothing");
Check(!mine.Import("{ nope", out _, out _, out _, out _) && !mine.Import(File.ReadAllText("maps/daymar/map.json"), out _, out _, out _, out var notPlaces) && notPlaces != null, "a broken file or a map.json is refused");
Directory.Delete(placesDir, recursive: true);

// A route from saved places
var noFrames = new Dictionary<string, ContainerFrame>();
var places = new List<NavPoint>
{
	new() { Id = "r1", Name = "Start gate", Frame = NavFrame.Local, Container = Daymar, X = 10, Y = 20, Z = 30, SavedUtc = t0 },
	new() { Id = "r2", Name = "Boulders", Comment = "keep left", Kind = NavPointKind.Caution, Frame = NavFrame.Local, Container = Daymar, X = 11, Y = 21, Z = 31, SavedUtc = t0.AddMinutes(5) },
	new() { Id = "r3", Name = "Cellin rock", Frame = NavFrame.Local, Container = "OOC_Stanton_2a_Cellin", X = 1, Y = 1, Z = 1, SavedUtc = t0 },
	new() { Id = "r4", Name = "Station", Frame = NavFrame.Global, X = 1e6, Y = 2e6, Z = 3e6, SavedUtc = t0 },
};
var placed = RouteFromPlaces.Place(places, Daymar, noFrames);
Check(placed.Count(p => p.Usable) == 2 && placed.First(p => p.Place.Id == "r3").Problem!.Contains("Cellin") && placed.First(p => p.Place.Id == "r4").Problem == "in open space", "places on the track's moon are usable; others say where they are");
var fromPlaces = new RouteLayer { Name = "From places", ForMapId = daymarId, ForMapName = "Daymar" };
Check(RouteFromPlaces.AddTo(fromPlaces, placed, Daymar) == 2 && fromPlaces.Container == Daymar, "usable places become route points");
Check(fromPlaces.Points[0].Name == "Start gate" && fromPlaces.Points[1] is { Name: "Boulders", Icon: "hazard", Note: "keep left" } && fromPlaces.Points[1].X == 11, "names, notes, positions and a hazard icon for cautions carry over, in order");
Check(RouteFromPlaces.AddTo(fromPlaces, placed.Where(p => p.Place.Id == "r1"), Daymar) == 1 && fromPlaces.Points.Select(p => p.Id).Distinct().Count() == 3, "adding more places to an existing route appends them");
Check(SavedPointStore.TryRead(pfJson, out var readOnly, out _, out _) && readOnly.Count == 2, "a places file can be read without importing it");

// Recording a route while flying it
PositionSample Fly(double xKm, double secs, string container = Daymar) => new()
{
	TimestampUtc = t0.AddSeconds(secs), Global = new Vec3(1, 2, 3), Local = new Vec3(xKm, 0, 300), ContainerClassification = container,
};
var rec = new RouteRecorder { Mode = RecordEvery.Distance, EveryMetres = 500 };
rec.Start();
Check(rec.Feed(Fly(0, 0)) && rec.Points.Count == 1, "the first sample starts the route");
for (var i = 1; i <= 40; i++) rec.Feed(Fly(i * 0.1, i)); // 4 km at 100 m a second
Check(rec.Points.Count == 9 && Math.Abs(rec.FlownKm - 4.0) < 1e-6, "distance mode keeps a point every 500 m flown");
Check(rec.Mark(Fly(4.05, 40.5), "Canyon entry") && rec.Points[^1] is { Marked: true, Name: "Canyon entry" }, "the mark key keeps a named point at once");
rec.Pause();
Check(!rec.Feed(Fly(9, 60)) && rec.State == RecorderState.Paused, "paused: samples are ignored");
rec.Resume();
rec.Feed(Fly(9.0, 61));
rec.Feed(Fly(9.3, 64));
Check(Math.Abs(rec.FlownKm - 4.35) < 1e-6, "the path flown while paused is not counted");
Check(!rec.Feed(Fly(9.4, 65, "OOC_Stanton_2a_Cellin")) && rec.Problem!.Contains("Cellin"), "a sample on another moon is refused");
Check(!rec.Feed(new PositionSample { TimestampUtc = t0.AddSeconds(66), Global = new Vec3(1, 2, 3) }) && rec.Problem!.Contains("r_DisplayInfo"), "a sample without a local position is refused");
var before = rec.Points.Count;
rec.Stop();
Check(rec.State == RecorderState.Stopped && rec.Points.Count == before + 1, "stop keeps a last point where the ship is");
var recorded = rec.ToLayer("Daymar flight", daymarId, "Daymar");
Check(recorded.Container == Daymar && recorded.Points[0] is { Icon: "start", Name: "Start" } && recorded.Points[^1] is { Icon: "finish", Name: "Finish" }, "the recording becomes a route: Start ... Finish");
Check(recorded.Points.Count(p => p.Icon == "checkpoint" && p.Name == "Canyon entry") == 1 && recorded.Points.Count(p => p.Icon == RouteIcons.Default) == recorded.Points.Count - 3, "marks are checkpoints, the rest numbered waypoints");
Check(RouteFile.TryRead(RouteFile.Write(recorded), out var recBack, out _) && recBack!.Points.Count == recorded.Points.Count, "the recorded route saves as a normal route file");
var timed = new RouteRecorder { Mode = RecordEvery.Time, EverySeconds = 10 };
timed.Start();
for (var i = 0; i <= 60; i++) timed.Feed(Fly(i * 0.05, i));
Check(timed.Points.Count == 7, "time mode keeps a point every 10 s");
for (var i = 61; i <= 120; i++) timed.Feed(Fly(3.0, i));
Check(timed.Points.Count == 7, "time mode keeps nothing while the ship is parked");
var jump = new RouteRecorder { EveryMetres = 500 };
jump.Start();
jump.Feed(Fly(0, 0));
jump.Feed(Fly(50, 1));
Check(jump.FlownKm == 0 && jump.Points.Count == 1, "a jump of tens of km between samples is not counted as flown");

// Turn arrow
// On top of a body of radius 300 km: up is +Z, driving towards +Y; with the camera's axes (x right, y forward, z up) +X is right.
var top = new Vec3(0, 0, 300);
Check(Math.Abs(TurnGuide.RightAngle(top, new Vec3(0, 1, 0), new Vec3(1, 1, 0))!.Value - 45) < 1e-6, "a point ahead and to the right is +45° (right)");
Check(Math.Abs(TurnGuide.RightAngle(top, new Vec3(0, 1, 0), new Vec3(-1, 0, 0))!.Value + 90) < 1e-6, "a point to the left is -90°");
Check(Math.Abs(Math.Abs(TurnGuide.RightAngle(top, new Vec3(0, 1, 0), new Vec3(0, -1, 0))!.Value) - 180) < 1e-6, "a point behind is 180°");
Check(Math.Abs(TurnGuide.RightAngle(top, new Vec3(0, 1, 0.5), new Vec3(0, 3, -2))!.Value) < 1e-6, "climbing or descending does not count as turning");
Check(TurnGuide.Classify(5) == TurnCall.Straight && TurnGuide.Classify(-30) == TurnCall.Left30 && TurnGuide.Classify(62) == TurnCall.Right60
	&& TurnGuide.Classify(-100) == TurnCall.Left90 && TurnGuide.Classify(150) == TurnCall.TurnAround, "angles sort into straight, 30, 60, 90, turn around");
var guide = new TurnGuide();
var gt = t0;
TurnReading? Step(double x, double y, double tx, double ty, double? view = null) { gt = gt.AddSeconds(0.5); return guide.Update(new Vec3(x, y, 300), Daymar, gt, new Vec3(tx, ty, 300), view); }
Check(Step(0, 0, 1, 1, view: -20) is { FromTravel: false, Call: TurnCall.Left30 }, "standing still, the camera's angle is used");
Step(0, 0.01, 1, 1);
var moving = Step(0, 0.02, 1, 1);
Check(moving is { FromTravel: true, Call: TurnCall.Right30 or TurnCall.Right60 }, "moving, the direction of travel is used (target ahead right)");
var hyst = new TurnGuide();
var ht = t0;
TurnReading? HStep(double rightDeg) { ht = ht.AddSeconds(1); return hyst.Update(new Vec3(0, 0, 300), Daymar, ht, new Vec3(0, 1, 300), rightDeg); }
HStep(10);
Check(HStep(17)?.Call == TurnCall.Straight && HStep(22)?.Call == TurnCall.Right30 && HStep(12)?.Call == TurnCall.Right30 && HStep(8)?.Call == TurnCall.Straight, "a call holds until the angle is 5° past the boundary");
Check(TurnGuide.Describe(TurnCall.Left60) == (-60, "60° L") && TurnGuide.Describe(TurnCall.TurnAround).Text == "TURN AROUND", "arrow angles and texts");

// Short labels
Check(RouteFormat.ShortDistance(0.9) == "900 m" && RouteFormat.ShortDistance(0.0456) == "50 m", "short distance in meters under 1 km");
Check(RouteFormat.ShortDistance(2.14) == "2.1 km" && RouteFormat.ShortDistance(14.4) == "14 km", "short distance in km");
Check(RouteFormat.ShortDistance(null) == "" && RouteFormat.ShortLabel("Shubin", null) == "Shubin", "no distance yet: just the name");
Check(RouteFormat.ShortLabel("1", 0.9) == "1·900m" && RouteFormat.ShortLabel("Shubin", 2.14) == "Shubin·2.1km", "short label is the point's own name and distance, tight");

// Local marks when the HUD's local line is unreadable (LocalFix)
var moon = new ContainerFrame(Daymar, "Daymar", new Vec3(-18930539.540, -2610158.765, 0), 295.0, 432.85, 2.48, 117.48224842); // assets/sc_containers.csv
var frames = new Dictionary<string, ContainerFrame> { [Daymar] = moon };
var markedAt = new DateTime(2026, 12, 13, 15, 0, 0, DateTimeKind.Utc);
var onGround = Vec.Scale(Vec.Normalise(new Vec3(200.5, -104.9, 190.1)), 295.0);
var groundGlobal = moon.LocalToGlobal(onGround, markedAt);
var unread = new PositionSample { TimestampUtc = markedAt, Global = groundGlobal, Flags = SampleFlags.NoContainer };

var fixedSample = LocalFix.Apply(unread, frames, null, out var inferred);
Check(inferred && fixedSample.ContainerClassification == Daymar, "no local line, on Daymar: works out the body");
Check(Vec.Distance(fixedSample.Local!.Value, onGround) * 1000 < 0.01, "the worked-out local position is the spot on the ground");
Check(!fixedSample.Flags.HasFlag(SampleFlags.NoContainer) && LocalFix.HasReadLocal(fixedSample), "the fixed sample counts as local");
var fixedPoint = NavPoints.FromSample("x1", "Mark 1", fixedSample, "s");
Check(fixedPoint.Frame == NavFrame.Local && fixedPoint.Container == Daymar, "Ctrl+F8 then saves a Local mark");
var anHourLater = markedAt.AddHours(1);
var wherePointIsLater = NavPoints.GlobalAt(fixedPoint, moon, anHourLater)!.Value;
Check(Vec.Distance(wherePointIsLater, moon.LocalToGlobal(onGround, anHourLater)) * 1000 < 0.01, "the Local mark turns with the moon (no drift)");
var oldGlobalMark = NavPoints.FromSample("x2", "Mark 2", unread, "s");
Check(oldGlobalMark.Frame == NavFrame.Global && Vec.Distance(NavPoints.GlobalAt(oldGlobalMark, null, anHourLater)!.Value, moon.LocalToGlobal(onGround, anHourLater)) > 10, "without the fix the same mark would be Global and drift kilometers in an hour");
var pinned = moon.GlobalToLocal(new Vec3(oldGlobalMark.X, oldGlobalMark.Y, oldGlobalMark.Z), markedAt);
Check(LocalFix.NearestBody(groundGlobal, frames) == moon && Vec.Distance(pinned, onGround) * 1000 < 0.01, "a drifted Global mark can be pinned back where it was saved");

var readSample = At(10, 20, 30) with { Global = groundGlobal };
Check(ReferenceEquals(LocalFix.Apply(readSample, frames, null, out var notInferred), readSample) && !notInferred, "a local line read from the HUD is used as it is");
var inSpace = new PositionSample { TimestampUtc = markedAt, Global = new Vec3(-18930539.540, -2610158.765, 5000), Flags = SampleFlags.NoContainer };
// A racer's real reading on Daymar (13 Dec 2026): global read, local line not read.
var racer = new PositionSample { TimestampUtc = markedAt, Global = new Vec3(-18930477.25180, -2610347.03650, 218.80720), Flags = SampleFlags.NoContainer };
var racerFixed = LocalFix.Apply(racer, frames, null, out var racerInferred);
Check(racerInferred && racerFixed.ContainerClassification == Daymar && Math.Abs(Vec.Length(racerFixed.Local!.Value) - 295.0) < 1.0, "a real Daymar reading with no local line is placed on Daymar's surface");
Check(ReferenceEquals(LocalFix.Apply(inSpace, frames, null, out var spaceInferred), inSpace) && !spaceInferred, "in open space a mark stays Global");
var routeLayer = new RouteLayer { Name = "fix" };
Check(routeLayer.TryMark(fixedSample, null, out _, out _) && routeLayer.Container == Daymar, "My Routes accepts the worked-out mark");



// Marker brightness and route bar placement.
{
	var b = MarkerBrightness.Default;
	Check(b.OpacityOf(RouteFocus.All, 4, 5, 80, "waypoint") == 1.0, "all points bright: every marker full");
	Check(b.OpacityOf(RouteFocus.NextOnly, 4, 0, 9, "waypoint") == 1.0 && b.OpacityOf(RouteFocus.NextOnly, 4, 1, 1, "waypoint") == 0.3, "next only: the next point full, the rest faint");
	Check(b.OpacityOf(RouteFocus.NextAndNear, 4, 3, 3.5, "waypoint") == 1.0 && b.OpacityOf(RouteFocus.NextAndNear, 4, 3, 4.5, "waypoint") == 0.3, "next + points within 4 km");
	var three = b with { BrightNext = 3 };
	Check(three.OpacityOf(RouteFocus.NextOnly, 4, 2, 20, "waypoint") == 1.0 && three.OpacityOf(RouteFocus.NextOnly, 4, 3, 20, "waypoint") == 0.3, "the next 3 points bright");
	Check(three.OpacityOf(RouteFocus.NextOnly, 4, null, 0.5, "waypoint") == 0.3, "points already passed are not counted as next");
	var bands = b with { FarOn = true, MidOn = true };
	Check(bands.OpacityOf(RouteFocus.NextOnly, 4, 4, 60, "waypoint") == 0.2, "beyond 50 km: 20%");
	Check(bands.OpacityOf(RouteFocus.NextOnly, 4, 4, 25, "waypoint") == 0.6 && bands.OpacityOf(RouteFocus.NextOnly, 4, 4, 8, "waypoint") == 0.3, "10 to 50 km: its own opacity; closer: the general one");
	var kinds = bands with { CheckpointsOn = true, CheckpointOpacity = 0.9, ObstaclesOn = true, ObstacleOpacity = 0.7 };
	Check(kinds.OpacityOf(RouteFocus.NextOnly, 4, 4, 60, "checkpoint") == 0.9 && kinds.OpacityOf(RouteFocus.NextOnly, 4, 4, 60, "finish") == 0.9, "checkpoints have their own opacity, whatever the distance");
	Check(kinds.OpacityOf(RouteFocus.NextOnly, 4, 4, 25, "rocks") == 0.7 && kinds.OpacityOf(RouteFocus.NextOnly, 4, 4, 25, "caution-2") == 0.7, "obstacles (cautions, terrain) have their own opacity");
	Check(kinds.OpacityOf(RouteFocus.NextOnly, 4, 0, 60, "rocks") == 1.0, "the next point is always full");
	var odd = new MarkerBrightness { BrightNext = 0, OtherOpacity = 3, MidFromKm = 50, MidToKm = 10 }.Clamped();
	Check(odd.BrightNext == 1 && odd.OtherOpacity == 1.0 && odd.MidFromKm == 10 && odd.MidToKm == 50, "brightness numbers are kept in range");

	var brightFolder = Path.Combine(Path.GetTempPath(), "uplink-brightness-" + Guid.NewGuid().ToString("N"));
	var brightStore = new RouteStore(brightFolder);
	brightStore.Load();
	brightStore.SetBrightness(kinds with { BrightNext = 2 });
	var brightAgain = new RouteStore(brightFolder);
	brightAgain.Load();
	Check(brightAgain.Brightness == (kinds with { BrightNext = 2 }).Clamped(), "brightness settings are remembered");
	Directory.Delete(brightFolder, true);

	// A 2560-wide game at x=0; bar 700 wide.
	Check(RouteBarPlacement.BarLeft(RouteBarAnchor.Centre, 0, 0, 2560, 700) == 930, "center: the bar's middle is the game's middle");
	Check(RouteBarPlacement.BarLeft(RouteBarAnchor.Centre, -100, 100, 2560, 700) == 930, "center: offset moves it, on a game window not at the screen edge");
	Check(RouteBarPlacement.BarLeft(RouteBarAnchor.Left, 20, 0, 2560, 700) == 20 && RouteBarPlacement.BarLeft(RouteBarAnchor.Right, 20, 0, 2560, 700) == 1840, "left / right: the offset is the gap from that edge");
	foreach (var a in new[] { RouteBarAnchor.Left, RouteBarAnchor.Centre, RouteBarAnchor.Right })
		Check(RouteBarPlacement.BarLeft(a, RouteBarPlacement.OffsetFor(a, 1234, 0, 2560, 700), 0, 2560, 700) == 1234, $"dragging the bar keeps it lined up {a}");
}


Console.WriteLine("== attached points, groups and locks (Routes editor)");
{
	var al = new RouteLayer { Name = "Attach", Container = "pyro3" };
	RoutePoint A(string id) { var p = new RoutePoint { Id = id, Name = id, Icon = "waypoint" }; al.Points.Add(p); return p; }
	A("w1"); A("w2"); A("w3"); A("w4");
	Check(al.Attach("w2", new RoutePoint { Id = "h1", Icon = "caution" }) && al.Attach("w2", new RoutePoint { Id = "h2", Icon = "rocks" }),
		"marks take attached points");
	Check(al.Points.Select(p => p.Id).SequenceEqual(new[] { "w1", "w2", "h1", "h2", "w3", "w4" }), "attached points sit straight after their mark, in the order added");
	Check(!RouteTies.IsWaypoint(al, al.Points[2]) && RouteTies.Waypoints(al).Select(p => p.Id).SequenceEqual(new[] { "w1", "w2", "w3", "w4" }),
		"attached points are never waypoints, even with obstacles as waypoints");
	Check(RouteTies.ShowsWith(al, al.Points[3]).Single().Id == "w2", "an attached point shows with its mark");
	Check(!al.Attach("h1", new RoutePoint { Id = "x", Icon = "caution" }), "an attached point can't take attached points of its own");
	Check(al.MoveBundle("w2", null) && al.Points.Select(p => p.Id).SequenceEqual(new[] { "w1", "w3", "w4", "w2", "h1", "h2" }),
		"dragging a mark moves its attached points with it");
	Check(al.MoveBundle("h2", "w1") && al.Points.Select(p => p.Id).SequenceEqual(new[] { "w2", "h1", "h2", "w1", "w3", "w4" }),
		"dragging an attached point moves its whole mark");
	Check(al.MoveBundle("w3", "h1") && al.Points.Select(p => p.Id).SequenceEqual(new[] { "w3", "w2", "h1", "h2", "w1", "w4" }),
		"dropping before an attached point lands before its mark, never between them");
	var alTargets = RouteTargets.From(al);
	Check(alTargets.Count(t => t.Waypoint) == 4 && alTargets.Where(t => !t.Waypoint).All(t => t.ShowsWith.Single() == alTargets.Single(x => x.Name == "w2").Point.Id),
		"the overlay treats attached points as obstacles of their mark");
	al.Points.Single(p => p.Id == "w4").Locked = true;
	Check(!al.MoveBundle("w4", "w3") && al.RemoveWithAttached("w4") == 0, "a locked mark can't be moved or deleted");
	Check(al.MoveBundle("w1", "w3") && al.Points.Select(p => p.Id).SequenceEqual(new[] { "w1", "w3", "w2", "h1", "h2", "w4" }),
		"other marks still move around a locked one");
	Check(al.GroupWith("w3", "w1") && al.Points.Select(p => p.Id).SequenceEqual(new[] { "w1", "w3", "w2", "h1", "h2", "w4" })
		&& al.Points.Single(p => p.Id == "w1").Group.Length > 0 && al.Points.Single(p => p.Id == "w1").Group == al.Points.Single(p => p.Id == "w3").Group,
		"grouping puts two marks side by side in one group");
	Check(al.MoveBundle("w3", "w4") && al.Points.Select(p => p.Id).SequenceEqual(new[] { "w2", "h1", "h2", "w1", "w3", "w4" }), "a group moves as one bundle");
	Check(al.Ungroup("w3") && al.Points.All(p => p.Group.Length == 0), "ungrouping a group of two dissolves it");
	var round = RouteFile.TryRead(RouteFile.Write(al), out var alBack, out _) ? alBack! : null;
	Check(round != null && round.Points.Single(p => p.Id == "h1").AttachedTo == "w2" && round.Points.Single(p => p.Id == "w4").Locked,
		"attached points and locks are kept in the route file");
	Check(al.RemoveWithAttached("w2") == 3 && al.Points.Select(p => p.Id).SequenceEqual(new[] { "w1", "w3", "w4" }), "deleting a mark deletes its attached points");
	al.Attach("w1", new RoutePoint { Id = "h3", Icon = "caution" });
	Check(al.ClearAttached("w1") == 1 && al.Points.Count == 3, "clear attached points removes them all");
	var orphan = new RoutePoint { Id = "o", Icon = "caution", AttachedTo = "gone" };
	al.Points.Add(orphan);
	Check(!al.IsAttached(orphan) && RouteTies.IsWaypoint(al, orphan), "a point whose mark is gone is a mark of its own again");
}

// Obstacles that are not waypoints, and saving edits by hand.
{
	var tl = new RouteLayer { Name = "Ties", Container = "OOC_Stanton_2b_Daymar" };
	RoutePoint P(string id, string icon) { var p = new RoutePoint { Id = id, Name = id, Icon = icon }; tl.Points.Add(p); return p; }
	P("start", "start");
	var rocks = P("rocks", "rocks");
	P("w1", "waypoint");
	var cliff = P("cliff", "cliff");
	P("w2", "checkpoint");
	P("w3", "waypoint");
	var water = P("water", "water");
	Check(RouteTies.IsWaypoint(tl, rocks), "by default obstacles are waypoints, as before");
	Check(RouteTargets.From(tl).All(t => t.Waypoint), "by default every target is a waypoint");
	tl.ObstaclesAreWaypoints = false;
	Check(!RouteTies.IsWaypoint(tl, rocks) && RouteTies.Waypoints(tl).Select(p => p.Id).SequenceEqual(new[] { "start", "w1", "w2", "w3" }), "obstacles off: only the others are waypoints");
	Check(RouteTies.ShowsWith(tl, rocks).Single().Id == "w1" && RouteTies.ShowsWith(tl, cliff).Single().Id == "w2", "an obstacle shows with the next waypoint after it by default");
	Check(RouteTies.ShowsWith(tl, water).Single().Id == "w3", "an obstacle after the last waypoint shows with the last one");
	cliff.TieFrom = "w3"; cliff.TieTo = "w1";
	Check(RouteTies.ShowsWith(tl, cliff).Select(p => p.Id).SequenceEqual(new[] { "w1", "w2", "w3" }), "an obstacle can show with a series of waypoints (either way round)");
	rocks.TieFrom = "start";
	Check(RouteTies.ShowsWith(tl, rocks).Single().Id == "start", "or with one chosen waypoint");
	water.TieFrom = "gone";
	Check(RouteTies.ShowsWith(tl, water).Single().Id == "w3", "a tie to a deleted point falls back to the default");
	var tt = RouteTargets.From(tl);
	var cliffTarget = tt.Single(t => t.Name == "cliff");
	Check(!cliffTarget.Waypoint && cliffTarget.ShowsWith.Count == 3 && cliffTarget.ShowsWith.All(id => tt.Any(t => t.Point.Id == id && t.Waypoint)), "targets carry which waypoints an obstacle shows with");
	var forW2 = RouteTies.ObstaclesFor(tt, tt.Single(t => t.Name == "w2").Point.Id);
	Check(forW2.Select(t => t.Name).SequenceEqual(new[] { "cliff" }), "the Notes panel lists the obstacles tied to the next waypoint");
	var forW3 = RouteTies.ObstaclesFor(tt, tt.Single(t => t.Name == "w3").Point.Id);
	Check(forW3.Select(t => t.Name).SequenceEqual(new[] { "cliff", "water" }), "in route order, including obstacles tied to a series");
	Check(RouteTies.ObstaclesFor(tt, null).Count == 0, "no next waypoint: no obstacles listed");
	Check(RouteFile.TryRead(RouteFile.Write(tl), out var tback, out _) && tback != null && !tback.ObstaclesAreWaypoints
		&& tback.Points.Single(p => p.Id == "cliff").TieFrom == "w3" && tback.Points.Single(p => p.Id == "cliff").TieTo == "w1", "the route file keeps the obstacle setting and ties");

	var sf = Path.Combine(Path.GetTempPath(), "uplink-save-" + Guid.NewGuid().ToString("N"));
	var ss = new RouteStore(sf);
	ss.Load();
	Check(ss.AutoSave, "edits save at once by default");
	var sl = ss.Create("Saving", null, "", "OOC_Stanton_2b_Daymar");
	ss.SetAutoSave(false);
	sl.Name = "Renamed but not saved";
	ss.Edited(sl, out _);
	Check(ss.HasUnsaved(sl.Id) && ss.Unsaved.Count == 1, "with auto-save off an edit is kept as unsaved");
	var sOther = new RouteStore(sf);
	sOther.Load();
	Check(sOther.All.Single().Name == "Saving" && !sOther.AutoSave, "an unsaved edit is not in the file yet; the auto-save choice is");
	Check(ss.Revert(sl.Id, out _) && !ss.HasUnsaved(sl.Id) && ss.All.Single().Name == "Saving", "Discard changes reads the route back from its file");
	var sAgain = ss.All.Single();
	sAgain.Name = "Saved by hand";
	ss.Edited(sAgain, out _);
	Check(ss.Save(sAgain, out _) && !ss.HasUnsaved(sAgain.Id), "Save route writes it and clears unsaved");
	var sThird = new RouteStore(sf);
	sThird.Load();
	Check(sThird.All.Single().Name == "Saved by hand", "the saved edit is in the file");
	Directory.Delete(sf, true);
}


// Route order: Move to after…, and where new marks go.
{
	var ol = new RouteLayer { Name = "Order", Container = "OOC_Stanton_2b_Daymar" };
	foreach (var id in new[] { "a", "b", "c", "d" }) ol.Points.Add(new RoutePoint { Id = id, Name = id });
	string Order() => string.Concat(ol.Points.Select(p => p.Id));
	Check(ol.MoveAfter("a", "c") && Order() == "bcad", "move a point to after another (down the list)");
	Check(ol.MoveAfter("d", "b") && Order() == "bdca", "move a point to after another (up the list)");
	Check(ol.MoveAfter("a", "") && Order() == "abdc", "move a point to the start");
	Check(!ol.MoveAfter("a", "a") && !ol.MoveAfter("x", "a") && !ol.MoveAfter("a", "x"), "cannot move after itself or with an unknown point");
	var of = Path.Combine(Path.GetTempPath(), "uplink-order-" + Guid.NewGuid().ToString("N"));
	var os = new RouteStore(of);
	os.Load();
	Check(os.InsertAfter(ol.Id) == null, "new marks go at the end by default");
	var e = new RoutePoint { Id = "e", Name = "e" }; ol.Points.Add(e);
	os.PlaceMarked(ol, e);
	Check(Order() == "abdce", "at the end: placing a mark changes nothing");
	os.SetInsertAfter(ol.Id, "b");
	var f = new RoutePoint { Id = "f", Name = "f" }; ol.Points.Add(f);
	os.PlaceMarked(ol, f);
	var g = new RoutePoint { Id = "g", Name = "g" }; ol.Points.Add(g);
	os.PlaceMarked(ol, g);
	Check(Order() == "abfgdce" && os.InsertAfter(ol.Id) == "g", "marks go after the chosen point, in the order made");
	os.SetInsertAfter(ol.Id, "");
	var h = new RoutePoint { Id = "h", Name = "h" }; ol.Points.Add(h);
	os.PlaceMarked(ol, h);
	Check(Order().StartsWith("h") && os.InsertAfter(ol.Id) == "h", "a mark can go at the start");
	os.SetInsertAfter(ol.Id, "gone");
	var i2 = new RoutePoint { Id = "i", Name = "i" }; ol.Points.Add(i2);
	os.PlaceMarked(ol, i2);
	Check(Order().EndsWith("i") && os.InsertAfter(ol.Id) == null, "an insert point that was deleted: back to the end");
	if (Directory.Exists(of)) Directory.Delete(of, true);
}


// Nav Map: projection, heading, zoom and placement.
{
	const double Rd = 295.0;
	var eq = new Vec3(Rd, 0, 0);                               // on the equator, facing +X
	double a = 1.0 / Rd;                                        // 1 km of arc
	var north1 = new Vec3(Rd * Math.Cos(a), 0, Rd * Math.Sin(a));
	var east1 = new Vec3(Rd * Math.Cos(a), Rd * Math.Sin(a), 0);
	var (ne, nn) = NavMapProjection.Project(eq, north1);
	Check(Math.Abs(ne) < 1e-9 && Math.Abs(nn - 1.0) < 1e-9, "a point 1 km north maps 1 km straight up (north)");
	var (ee, en) = NavMapProjection.Project(eq, east1);
	Check(Math.Abs(ee - 1.0) < 1e-9 && Math.Abs(en) < 1e-9, "a point 1 km east maps 1 km to the east");
	Check(Math.Abs(NavMapProjection.BearingDeg(eq, east1) - 90) < 1e-6 && Math.Abs(NavMapProjection.BearingDeg(eq, north1)) < 1e-6, "bearings: east 90, north 0");
	var shubin = new Vec3(126.025172, -149.581469, 221.253344);
	var eager = new Vec3(200.5458, -104.924, 190.0979);
	var (se, sn) = NavMapProjection.Project(shubin, eager);
	Check(Math.Abs(Math.Sqrt(se * se + sn * sn) - 92.5) < 0.3, "Shubin to Eager Flats: the map distance is the true surface distance (92.5 km)");
	var (r1, f1) = NavMapProjection.HeadingUp(1, 0, 90);
	Check(Math.Abs(r1) < 1e-9 && Math.Abs(f1 - 1) < 1e-9, "heading east: a point to the east is straight ahead");
	var (r2, f2) = NavMapProjection.HeadingUp(0, 1, 90);
	Check(Math.Abs(r2 + 1) < 1e-9 && Math.Abs(f2) < 1e-9, "heading east: a point to the north is on the left");

	var hd = new NavMapHeading();
	var mapT0 = new DateTime(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);
	Check(hd.Update(eq, "D", mapT0, 45) == 45 && !hd.FromTravel, "standing still: the map follows the camera");
	var moved = new Vec3(Rd * Math.Cos(0.02 / Rd), Rd * Math.Sin(0.02 / Rd), 0);   // 20 m east
	Check(Math.Abs(hd.Update(moved, "D", mapT0.AddSeconds(1), 300)!.Value - 90) < 0.5 && hd.FromTravel, "moving: the map follows the direction of travel");
	// Slow readings: a position every 3 s still gives a heading from travel.
	var slow = new NavMapHeading();
	var north20 = new Vec3(Rd * Math.Cos(0.02 / Rd), 0, Rd * Math.Sin(0.02 / Rd));
	slow.Update(eq, "D", mapT0, null);
	Check(slow.HeadingDeg == null, "no movement and no camera: no heading yet (the map is drawn north-up)");
	Check(slow.Update(north20, "D", mapT0.AddSeconds(3), null) is double sh && Math.Abs(sh) < 0.5 && slow.FromTravel, "readings 3 s apart still give the direction of travel");
	Check(slow.Update(north20, "D", mapT0.AddSeconds(20), null) is double kept && Math.Abs(kept) < 0.5, "standing still afterwards keeps the last heading");
	double? cam = NavMapHeading.CameraHeading(eq, east1, -90);
	Check(cam is double c1 && Math.Abs(c1 - 180) < 1e-6, "camera heading from a point's bearing and view angle");

	Check(NavMapSettings.Step(5, 1) == 10 && NavMapSettings.Step(5, -1) == 3 && NavMapSettings.Step(0.5, -1) == 0.5 && NavMapSettings.Step(50, 1) == 50, "zoom steps through 0.5 - 50 km");
	Check(NavMapSettings.AutoRange(0.4) == 1 && NavMapSettings.AutoRange(2.0) == 3 && NavMapSettings.AutoRange(9) == 15 && NavMapSettings.AutoRange(400) == 50 && NavMapSettings.AutoRange(null) == 5, "auto zoom keeps the next waypoint on the map");
	Check(NavMapSettings.Nearest(4.2) == 5 && new NavMapSettings { Size = 20, RangeKm = 7 }.Clamped() is { Size: 160, RangeKm: 5 or 10 }, "map settings are kept in range");

	var (bl, bt) = ScreenPlacement.Place(ScreenAnchor.BottomRight, 40, 30, 0, 0, 2560, 1440, 340, 340);
	Check(bl == 2560 - 340 - 40 && bt == 1440 - 340 - 30, "bottom right, padded in from the corner");
	var (tl, tt) = ScreenPlacement.Place(ScreenAnchor.TopLeft, 10, 20, 100, 50, 1920, 1080, 300, 300);
	Check(tl == 110 && tt == 70, "top left of a game window that is not at the screen corner");
	var (cl, ct) = ScreenPlacement.Place(ScreenAnchor.MiddleLeft, 0, 0, 0, 0, 1000, 800, 200, 200);
	Check(cl == 0 && ct == 300, "middle left is centered up and down");

	foreach (var anc in Enum.GetValues<ScreenAnchor>())
	{
		var (pl, pt) = ScreenPlacement.Place(anc, 25, 35, 10, 20, 1920, 1080, 340, 340);
		Check(ScreenPlacement.PadFor(anc, pl, pt, 10, 20, 1920, 1080, 340, 340) == (25, 35), $"dragging the map keeps it anchored {anc}");
	}
	Check(NavMapNotes.BodyName("OOC_Stanton_2b_Daymar") == "Daymar" && NavMapNotes.BodyName("OOC_Stanton_1_Hurston") == "Hurston" && NavMapNotes.BodyName("Daymar") == "Daymar", "body names from containers");
	const string D = "OOC_Stanton_2b_Daymar";
	Check(NavMapNotes.Note(false, "Daymar Dash", D, false, null, 0, true)!.StartsWith("Nothing to show - put a route on the game"), "note: nothing to navigate by");
	Check(NavMapNotes.Note(true, "My Daymar route", D, true, "OOC_Stanton_2a_Cellin", 0, true) == "You are on Cellin - 'My Daymar route' is on Daymar. Fly to Daymar to use the map", "note: no track, names the route's moon");
	Check(NavMapNotes.Note(true, "Daymar Dash", D, false, null, 0, true) == "Fly to Daymar to use the map - 'Daymar Dash' is there", "note: not on a body yet, names the track's moon");
	Check(NavMapNotes.Note(true, "Daymar Dash", D, true, "OOC_Stanton_2a_Cellin", 0, true) == "You are on Cellin - 'Daymar Dash' is on Daymar. Fly to Daymar to use the map", "note: on another moon");
	Check(NavMapNotes.Note(true, "Daymar Dash", D, true, D, 0, true) == "No route or track points on Daymar", "note: on the right moon, nothing to draw");
	Check(NavMapNotes.Note(true, "Daymar Dash", D, true, D, 5, true)!.StartsWith("North up") && NavMapNotes.Note(true, "Daymar Dash", D, true, D, 5, false) == null, "note: north-up until a heading, then none");
	var mf = Path.Combine(Path.GetTempPath(), "uplink-navmap-" + Guid.NewGuid().ToString("N"));
	var ms = new RouteStore(mf);
	ms.Load();
	Check(ms.NavMap == NavMapSettings.Default, "Nav Map defaults: on, rounded square, bottom right");
	var mapMine = new NavMapSettings { Shown = false, Shape = NavMapShape.Round, Anchor = ScreenAnchor.TopLeft, PadX = 12, PadY = 300, Size = 420, RangeKm = 10, AutoZoom = true, TrackPoints = false, ZoomInKey = "Joy1-B5", ZoomOutKey = "Mouse5" };
	ms.SetNavMap(mapMine);
	var ms2 = new RouteStore(mf);
	ms2.Load();
	Check(ms2.NavMap == mapMine, "Nav Map settings are remembered");
	Directory.Delete(mf, true);
}


// Uplink is now Co-Driver: a fresh Co-Driver folder beside an old Uplink one takes its data.
{
	var carryTop = Path.Combine(Path.GetTempPath(), "uplink-carry-" + Guid.NewGuid().ToString("N"));
	var oldDir = Path.Combine(carryTop, "Uplink");
	var newDir = Path.Combine(carryTop, "Co-Driver");
	Directory.CreateDirectory(Path.Combine(oldDir, "routes"));
	Directory.CreateDirectory(Path.Combine(oldDir, "maps", "my-track"));
	Directory.CreateDirectory(Path.Combine(newDir, "maps", "daymar"));
	File.WriteAllText(Path.Combine(oldDir, "panel-settings.json"), "{\"old\":true}");
	File.WriteAllText(Path.Combine(oldDir, "nav-points.json"), "[]");
	File.WriteAllText(Path.Combine(oldDir, "routes", "a.route.json"), "{}");
	File.WriteAllText(Path.Combine(oldDir, "maps", "my-track", "map.json"), "{}");
	File.WriteAllText(Path.Combine(newDir, "maps", "daymar", "map.json"), "NEW");
	Directory.CreateDirectory(Path.Combine(oldDir, "maps", "daymar"));
	File.WriteAllText(Path.Combine(oldDir, "maps", "daymar", "map.json"), "OLD");
	Check(Uplink.Panel.UplinkCarryOver.IsFresh(newDir) && Uplink.Panel.UplinkCarryOver.FindBeside(newDir) == oldDir, "a fresh Co-Driver folder finds the Uplink folder beside it");
	var carryNote = Uplink.Panel.UplinkCarryOver.OnStart(newDir);
	Check(carryNote != null && File.ReadAllText(Path.Combine(newDir, "panel-settings.json")) == "{\"old\":true}" && File.Exists(Path.Combine(newDir, "routes", "a.route.json")) && File.Exists(Path.Combine(newDir, "nav-points.json")), "settings, routes and saved places are brought over");
	Check(File.Exists(Path.Combine(newDir, "maps", "my-track", "map.json")) && File.ReadAllText(Path.Combine(newDir, "maps", "daymar", "map.json")) == "NEW", "own maps come over; the new download's maps are not overwritten");
	Check(File.Exists(Path.Combine(oldDir, "panel-settings.json")), "the old folder is left as it is");
	Check(Uplink.Panel.UplinkCarryOver.OnStart(newDir) == null, "only on the first start (once there are settings, nothing more)");
	Directory.Delete(carryTop, true);
}


// Co-Driver parties: keys, roles, names, colors and the messages.
{
	var k = Uplink.Protocol.PartyKeys.New();
	Check(k.Length == 8 && k.All(c => Uplink.Protocol.PartyKeys.Alphabet.Contains(c)), "party keys are 8 easy-to-read characters");
	Check(Uplink.Protocol.PartyKeys.Format("7KQ4M2XF") == "CD-7KQ4-M2XF", "keys are shown as CD-XXXX-XXXX");
	Check(Uplink.Protocol.PartyKeys.Normalise("cd-7kq4 m2xf") == "7KQ4M2XF" && Uplink.Protocol.PartyKeys.Normalise("7KQ4-M2XF") == "7KQ4M2XF", "keys can be typed loosely");
	Check(Uplink.Protocol.PartyKeys.Normalise("CD-7KQ4-M2X") == null && Uplink.Protocol.PartyKeys.Normalise("CD-7KQ0-M2XF") == null && Uplink.Protocol.PartyKeys.Normalise("") == null, "not-a-key is refused (wrong length, 0/O/1/I/L never used)");
	Check(Uplink.Protocol.PartyRoles.Normalise("co-driver") == "Co-Driver" && Uplink.Protocol.PartyRoles.Normalise("Pilot") == null && Uplink.Protocol.PartyRoles.All.Count == 6, "roles: Driver, Co-Driver, Support, Security, Media, Spectator");
	Check(Uplink.Protocol.PartyJson.Name(" Wren ") == "Wren" && Uplink.Protocol.PartyJson.Name("W") == null && Uplink.Protocol.PartyJson.Name(new string('x', 25)) == null, "names are 2-24 characters");
	Check(Uplink.Protocol.PartyJson.Colour("#33ccff") == "#33CCFF" && Uplink.Protocol.PartyJson.Colour("blue") == null, "colors are #RRGGBB");
	var ps = new Uplink.Protocol.PartyState { PartyId = "p1", Name = "Crew", HostUuid = "h", Key = "CD-7KQ4-M2XF", MaxSize = 4,
		Members = { new Uplink.Protocol.PartyMemberInfo { Uuid = "h", Name = "Host", IsHost = true, Role = "Driver", Colour = "#FF8A3D", Online = true } } };
	var psBack = Uplink.Protocol.PartyState.FromBytes(ps.ToBytes());
	Check(psBack is { InParty: true, Key: "CD-7KQ4-M2XF", MaxSize: 4 } && psBack.Members[0].Role == "Driver" && psBack.Members[0].IsHost, "the party state survives the trip over the wire");
	Check(Uplink.Protocol.PartyState.FromBytes(new Uplink.Protocol.PartyState().ToBytes()) is { InParty: false }, "no party: an empty state");
	var rq = Uplink.Protocol.PartyRequest.FromBytes(new Uplink.Protocol.PartyRequest { RequestId = "r", Action = Uplink.Protocol.PartyRequest.Role, Uuid = "u", RoleName = "Media" }.ToBytes());
	Check(rq is { Action: "role", Uuid: "u", RoleName: "Media" } && Uplink.Protocol.PartyReply.FromBytes("x"u8) == null, "party requests survive; broken messages are ignored");
	Check(Uplink.Protocol.Topics.PartyRequest("u") == "racer/u/party/req" && Uplink.Protocol.Topics.PartyPositions("u") == "racer/u/party/pos", "party topics are the racer's own");
}


// The app's side of a party: members' positions as targets, and the choices kept on this computer.
{
	var pm = new Uplink.Panel.PartyMembers();
	var nowP = new DateTime(2026, 12, 14, 21, 0, 0, DateTimeKind.Utc);
	Uplink.Protocol.PositionUpdate PartyAt(string uuid, double secondsAgo) => new() { Uuid = uuid, TUtcMicros = Uplink.Protocol.ProtocolTime.ToMicros(nowP.AddSeconds(-secondsAgo)), Set = Uplink.Protocol.CoordinateSet.Local, X = 1, Y = 2, Z = 3, Container = "Stanton2b Daymar", Clock = Uplink.Protocol.ClockQuality.Synchronised };
	pm.Observe(new Uplink.Protocol.PositionFrame { TUtcMicros = 1, Set = Uplink.Protocol.CoordinateSet.Local, Racers = new[] { PartyAt("old", 30) } }, nowP.AddSeconds(-30));
	// Wren's PC clock is 20 s slow: her position still counts, because it arrived just now.
	pm.Observe(new Uplink.Protocol.PositionFrame { TUtcMicros = 1, Set = Uplink.Protocol.CoordinateSet.Local, Racers = new[] { PartyAt("w", 20), PartyAt("me", 1), PartyAt("gone", 1) } }, nowP.AddSeconds(-1));
	var party = new Uplink.Protocol.PartyState { PartyId = "p", Members = {
		new Uplink.Protocol.PartyMemberInfo { Uuid = "me", Name = "Me" }, new Uplink.Protocol.PartyMemberInfo { Uuid = "w", Name = "Wren", Role = "Co-Driver" },
		new Uplink.Protocol.PartyMemberInfo { Uuid = "old", Name = "Old" } } };
	var pt = pm.Targets(nowP, "me", party, c => c == "Stanton2b Daymar" ? "OOC_Stanton_2b_Daymar" : c);
	Check(pt.Count == 1 && pt[0].Id == "party:w" && pt[0].Name == "Wren" && pt[0].Comment == "Co-Driver" && pt[0].Container == "OOC_Stanton_2b_Daymar", "party targets: fresh members only, never yourself or someone who left, named, with their role (even with their PC clock off)");
	Check(pm.Targets(nowP, "me", new Uplink.Protocol.PartyState { PartyId = "p", Hidden = true, Members = party.Members }, c => c).Count == 0, "hidden by a live event: no party targets");
	Check(Uplink.Panel.PartyMembers.IsParty(pt[0]) && Uplink.Panel.PartyMembers.UuidOf(pt[0]) == "w", "party targets are recognized");
	var lifted = pm.Targets(nowP, "me", party, c => c, liftM: 3)[0];
	double r0 = Math.Sqrt(1 + 4 + 9), r1 = Math.Sqrt(lifted.X * lifted.X + lifted.Y * lifted.Y + lifted.Z * lifted.Z);
	Check(Math.Abs((r1 - r0) * 1000 - 3) < 0.01 && Math.Abs(lifted.X / lifted.Z - 1.0 / 3) < 1e-9, $"marker height: +3 m moves a party marker 3 m straight up ({(r1 - r0) * 1000:0.00} m)");

	var lf = Path.Combine(Path.GetTempPath(), "uplink-partylocal-" + Guid.NewGuid().ToString("N"));
	Directory.CreateDirectory(lf);
	var pl = new Uplink.Panel.PartyLocal(lf);
	Check(pl.Shown && pl.ColourFor("w", "#33ccff") == "#33CCFF", "by default you see a member in their own color");
	var auto1 = pl.ColourFor("k", null);
	Check(auto1 == pl.ColourFor("k", null) && Uplink.Panel.PartyLocal.Palette.Contains(auto1), "no color of their own: one from the palette, the same every time");
	pl.SetColour("w", "#5be37d");
	pl.SetShown(false);
	pl.SetMe("Ithilien", "#FF8A3D");
	var pl2 = new Uplink.Panel.PartyLocal(lf);
	Check(pl2.ColourFor("w", "#33CCFF") == "#5BE37D" && pl2.HasOverride("w") && !pl2.Shown && pl2.MyName == "Ithilien" && pl2.MyColour == "#FF8A3D", "your color for a member, markers on/off, your name and color are remembered");
	pl2.SetColour("w", null);
	Check(pl2.ColourFor("w", "#33CCFF") == "#33CCFF", "back to their color");
	Directory.Delete(lf, true);
}

// Race position: the place each racer is sent by the server, and how the route bar words it.
{
	static Uplink.Protocol.PlaceRow Row(string key, string state, int? pos, int order, long[] splits, double? rem = null, long? gap = null) =>
		new(key, key, state, pos, order, null, splits, 6, rem, gap);
	// Staggered: Nova and Ash have finished; Kade and Bo are on the stage; Lu has not started; Rex withdrew.
	var staggered = new List<Uplink.Protocol.PlaceRow>
	{
		Row("Nova", "Finished", 1, 1, [60_000, 120_000, 180_000, 240_000, 300_000, 360_000], gap: 0),
		Row("Ash", "Finished", 2, 2, [61_000, 125_000, 186_000, 244_000, 306_000, 370_000], gap: 10_000),
		Row("Kade", "Racing", null, 3, [59_000, 122_000, 183_800]),
		Row("Bo", "Racing", null, 4, []),
		Row("Lu", "Entered", null, 5, []),
		Row("Rex", "Withdrawn", null, 6, [])
	};
	var sp = Uplink.Protocol.PlaceBoard.Build("e1", "Daymar Dash", "Staggered", staggered, 1);
	Check(sp["Kade"].Position == 2 && sp["Kade"].Estimated && sp["Kade"].AtCheckpoint == 3, "staggered: on the stage, placed by time at the latest checkpoint");
	Check(sp["Kade"].GapMs == 3_800 && sp["Kade"].RefName == "Nova" && sp["Kade"].Field == 5, "staggered: gap to the fastest there; withdrawn drivers are not in the field");
	Check(sp["Ash"].Position == 2 && sp["Ash"].GapMs == 10_000 && sp["Ash"].RefName == "Nova", "finished: place and gap to the leader");
	Check(sp["Bo"].Position == null && sp["Lu"].Position == null, "no place before the first checkpoint or before the start");
	var kade = Uplink.Protocol.PlaceText.Describe(sp["Kade"]);
	Check(kade == new Uplink.Protocol.PlaceView("P2", "/ 5", "+3.8 s", 1, "at CP 3 · fastest: Nova"), $"staggered text: {kade}");
	var nova = Uplink.Protocol.PlaceText.Describe(sp["Nova"]);
	Check(nova.Big == "P1" && nova.Gap == "+0.0 s" && nova.Tone == 2 && nova.Detail == "finished · fastest", $"winner text: {nova}");
	Check(Uplink.Protocol.PlaceText.Describe(sp["Bo"]).Detail == "on stage · first checkpoint ahead", "on the stage, no checkpoint yet");
	Check(Uplink.Protocol.PlaceText.Describe(sp["Lu"]).Big == "—" && Uplink.Protocol.PlaceText.Describe(sp["Lu"]).Detail == "start #5", "waiting to start");

	// Point-to-point: everyone started together; places by distance left.
	var p2p = new List<Uplink.Protocol.PlaceRow>
	{
		Row("Nova", "Racing", 1, 1, [1, 2], rem: 3.4),
		Row("Kade", "Racing", 2, 2, [1, 2], rem: 3.7),
		Row("Ash", "Racing", 3, 3, [1], rem: 4.1)
	};
	var pp = Uplink.Protocol.PlaceBoard.Build("e2", "Flats", "PointToPoint", p2p, 1);
	Check(pp["Ash"].Position == 3 && Math.Abs(pp["Ash"].GapKm!.Value - 0.4) < 1e-9 && pp["Ash"].RefName == "Kade", "point-to-point: km behind the car one place up");
	var ash = Uplink.Protocol.PlaceText.Describe(pp["Ash"]);
	Check(ash == new Uplink.Protocol.PlaceView("P3", "/ 3", "−0.4 km", 1, "to P2 · 4.1 km to go"), $"point-to-point text: {ash}");
	var lead = Uplink.Protocol.PlaceText.Describe(pp["Nova"]);
	Check(lead.Gap == "+0.3 km" && lead.Tone == 2 && lead.Detail == "over P2 · 3.4 km to go", $"leader text: {lead}");
	var placeBytes = pp["Ash"].ToBytes();
	var placeBack = Uplink.Protocol.RacerPlace.FromBytes(placeBytes);
	Check(placeBack != null && placeBack.Position == 3 && placeBack.RefName == "Kade" && placeBack.Type == "PointToPoint", "the place survives the trip over the wire");
	Check(Uplink.Protocol.RacerPlace.FromBytes("not json"u8) == null, "a broken message is ignored");
	Check(Uplink.Protocol.Topics.Place("abc") == "racer/abc/place", "the place topic is the racer's own");
}

Console.WriteLine("== event desk: keys, names, courses");
{
	var ek = Uplink.Protocol.EventKeys.New();
	Check(ek.Length == 8 && Uplink.Protocol.EventKeys.Format("7KQ4M2XF") == "EV-7KQ4-M2XF", "event keys are EV-XXXX-XXXX");
	Check(Uplink.Protocol.EventKeys.Normalise("ev 7kq4-m2xf") == "7KQ4M2XF" && Uplink.Protocol.EventKeys.Normalise("CD-7KQ4-M2XF") == null, "event keys typed loosely; a party key is not an event key");
	Check(Uplink.Protocol.CoordinatorKeys.Format("ABCDEFGHJKMN") == "CO-ABCD-EFGH-JKMN" && Uplink.Protocol.CoordinatorKeys.Normalise("co-abcd efgh-jkmn") == "ABCDEFGHJKMN", "coordinator keys are CO-XXXX-XXXX-XXXX, typed loosely");
	Check(Uplink.Protocol.CoordinatorKeys.Normalise("CO-ABCD-EFGH") == null, "a short coordinator key is refused");
	Check(Uplink.Protocol.EventNames.Same("Kade Ryder", " kade  RYDER ") && Uplink.Protocol.EventNames.Same("@KadeR", "kader") && !Uplink.Protocol.EventNames.Same("Kade", "Kad"), "driver names match whatever the case or spacing");
	Check(Uplink.Protocol.EventNames.Clean("  Nova   Prime ") == "Nova Prime" && Uplink.Protocol.EventNames.Clean("x") == null, "names are tidied and need 2 characters");

	// A course on Daymar: start, a checkpoint 2 km on, a guide point, the finish 4 km from the start.
	var up = new Uplink.Contracts.Vec3(126.025172, -149.581469, 221.253344);
	double r = Math.Sqrt(up.X * up.X + up.Y * up.Y + up.Z * up.Z);
	var ux = new Uplink.Contracts.Vec3(up.X / r, up.Y / r, up.Z / r);
	var east = new Uplink.Contracts.Vec3(-ux.Y, ux.X, 0);
	double el = Math.Sqrt(east.X * east.X + east.Y * east.Y);
	east = new Uplink.Contracts.Vec3(east.X / el, east.Y / el, 0);
	Uplink.Protocol.CoursePoint CourseAt(double km, string role, string name) => new() { Name = name, Role = role, X = up.X + east.X * km, Y = up.Y + east.Y * km, Z = up.Z + east.Z * km };
	var course = new Uplink.Protocol.EventCourse
	{
		Container = "OOC_Stanton_2b_Daymar", ContainerId = 2, Location = "Persistent Universe", RangeKm = 320, GateWidthM = 150, GateHeightM = 200, RouteName = "Flats loop",
		Points = { CourseAt(0, "start", "Shubin"), CourseAt(2, "checkpoint", "Dry lake"), CourseAt(3, "pass", "Rocks"), CourseAt(4, "finish", "Eager Flats") }
	};
	Check(course.Problem() == null && course.Checkpoints == 1, "a start, a checkpoint, a guide point and a finish make a course");
	var trackId = Guid.NewGuid();
	var (json, why) = Uplink.Core.Events.EventCourseMap.Build(course, trackId, "Flats Sprint");
	Check(json != null, $"the course becomes a track ({why ?? "ok"})");
	if (json != null && Uplink.Contracts.MapFile.TryParse(json, "", out var deskMap, out _) && deskMap != null)
	{
		var gates = deskMap.Points.Select(Uplink.Contracts.GateGeometry.From).OfType<Uplink.Contracts.GateGeometry>().ToList();
		Check(deskMap.Id == trackId && deskMap.Name == "Flats Sprint" && deskMap.Points.Length == 4 && gates.Count == 2, "the track: four points, two gates (checkpoint and finish)");
		Check(deskMap.Points[0].Name.StartsWith("START") && deskMap.Points[1].Name == "CP1 · Dry lake" && deskMap.Points[3].Name.StartsWith("FINISH"), "points are named START, CP1, FINISH for drivers");
		// Drive the course: every gate is crossed, going the right way.
		var t = DateTime.UtcNow;
		Uplink.Contracts.Vec3 Pos(double km) => new(up.X + east.X * km, up.Y + east.Y * km, up.Z + east.Z * km);
		bool cp = gates[0].Crossed(Pos(1.9), t, Pos(2.1), t.AddSeconds(1)) != null;
		bool fin = gates[1].Crossed(Pos(3.9), t, Pos(4.1), t.AddSeconds(1)) != null;
		bool backwards = gates[0].Crossed(Pos(2.1), t, Pos(1.9), t.AddSeconds(1)) != null;
		bool wide = gates[0].Crossed(Pos(1.9), t, Pos(2.1), t.AddSeconds(1)) is { } c && Math.Abs(c.AcrossM) <= 75;
		Check(cp && fin && !backwards && wide, $"driving the course crosses the checkpoint and the finish the right way, and not backwards (cp {cp}, finish {fin}, backwards {backwards})");
	}
	var noFinish = new Uplink.Protocol.EventCourse { Container = "c", ContainerId = 2, Location = "PU", Points = { CourseAt(0, "start", "a"), CourseAt(1, "checkpoint", "b") } };
	Check(noFinish.Problem() != null, "a course must end at its finish");
	var startLate = new Uplink.Protocol.EventCourse { Container = "c", ContainerId = 2, Location = "PU", Points = { CourseAt(0, "checkpoint", "a"), CourseAt(1, "start", "b"), CourseAt(2, "finish", "c") } };
	Check(startLate.Problem() != null, "the start, if there is one, comes first");
	var narrow = new Uplink.Protocol.EventCourse { Container = "c", ContainerId = 2, Location = "PU", GateWidthM = 2, Points = { CourseAt(0, "start", "a"), CourseAt(1, "finish", "b") } };
	Check(narrow.Problem() != null, "checkpoints at least 10 m wide");
	var req = new Uplink.Protocol.EventRequest { Action = Uplink.Protocol.EventRequest.Save, Name = "Flats Sprint", Names = ["Kade", "Wren"], Course = course };
	var reqBack = Uplink.Protocol.EventRequest.FromBytes(req.ToBytes());
	Check(reqBack?.Course?.Points.Count == 4 && reqBack.Names!.Count == 2 && reqBack.Course.Points[1].Role == "checkpoint", "an event request survives the trip over the wire");
	Check(Uplink.Protocol.Topics.EventRequest("u") == "racer/u/event/req" && Uplink.Protocol.Topics.EventDesk("u") == "racer/u/events", "event desk topics are the person's own");
}

Console.WriteLine("== event desk: a course from a route");
{
	Check(Uplink.Contracts.MapFile.TryRead("maps/daymar/map.json", out var daymarTrack, out var daymarWhy) && daymarTrack != null, $"the Daymar track reads ({daymarWhy ?? "ok"})");
	var courseRoute = new Uplink.Navigation.RouteLayer { Name = "Flats loop", ForMapId = daymarTrack!.Id, ForMapName = "Daymar", Container = "Stanton2b Daymar" };
	string[] icons = ["flag", "pin", "rocks", "pin", "flag"];
	for (int i = 0; i < 5; i++)
		courseRoute.Points.Add(new Uplink.Navigation.RoutePoint { Id = "p" + i, Name = "Mark " + (i + 1), Icon = icons[i], X = 126.0 + i * 0.5, Y = -149.5, Z = 221.2 });
	var roles = Uplink.Panel.EventCourseFromRoute.DefaultRoles(courseRoute);
	Check(roles[0] == "start" && roles[^1] == "finish" && roles[1] == "checkpoint", $"by default: first is the start, last the finish, waypoints between are checkpoints ({string.Join(",", roles)})");
	Check(Uplink.Navigation.MarkerBrightness.IsObstacle("rocks") ? roles[2] == "pass" : roles[2] == "checkpoint", "obstacles are guide points, not checkpoints");
	var track = Uplink.Panel.EventCourseFromRoute.TrackFor(courseRoute, [daymarTrack]);
	Check(track?.Id == daymarTrack.Id, "the course is on the track the route was made on");
	var (fromRoute, routeWhy) = Uplink.Panel.EventCourseFromRoute.Build(courseRoute, roles, track, 120, 200);
	Check(fromRoute != null && fromRoute.Container == daymarTrack.Frame.Container && fromRoute.ContainerId == daymarTrack.Frame.ContainerId && fromRoute.Points.Count == 5 && fromRoute.GateWidthM == 120,
		$"the course carries the body's frame, every point and the gate size ({routeWhy ?? "ok"})");
	Check(Uplink.Panel.EventCourseFromRoute.Describe(fromRoute).StartsWith("Start · "), $"described: {Uplink.Panel.EventCourseFromRoute.Describe(fromRoute)}");
	var (noTrack, noTrackWhy) = Uplink.Panel.EventCourseFromRoute.Build(courseRoute, roles, null, 120, 200);
	Check(noTrack == null && noTrackWhy!.Contains("track"), "without the route's track there is no course, and the coordinator is told why");
	var oneRole = new List<string>(roles) { };
	oneRole[^1] = "checkpoint";
	Check(Uplink.Panel.EventCourseFromRoute.Build(courseRoute, oneRole, track, 120, 200).Course == null, "a course must end at a finish");
}

Console.WriteLine("== event desk: checking a trail against the course");
{
	// A straight 4 km course east from a point on Daymar: start, CP at 2 km, finish at 4 km.
	var vUp = new Uplink.Contracts.Vec3(126.025172, -149.581469, 221.253344);
	double vr = Math.Sqrt(vUp.X * vUp.X + vUp.Y * vUp.Y + vUp.Z * vUp.Z);
	var vE = new Uplink.Contracts.Vec3(vUp.Y / vr * -1, vUp.X / vr, 0);
	double vl = Math.Sqrt(vE.X * vE.X + vE.Y * vE.Y);
	vE = new Uplink.Contracts.Vec3(vE.X / vl, vE.Y / vl, 0);
	Uplink.Contracts.Vec3 VAt(double km, double side = 0) => new(vUp.X + vE.X * km, vUp.Y + vE.Y * km + side, vUp.Z + vE.Z * km);
	Uplink.Protocol.CoursePoint VPoint(double km, string role) { var v = VAt(km); return new() { Name = role, Role = role, X = v.X, Y = v.Y, Z = v.Z }; }
	var vCourse = new Uplink.Protocol.EventCourse { Container = "OOC_Stanton_2b_Daymar", ContainerId = 2, Location = "PU", Points = { VPoint(0, "start"), VPoint(2, "checkpoint"), VPoint(4, "finish") } };
	var (vJson, _) = Uplink.Core.Events.EventCourseMap.Build(vCourse, Guid.NewGuid(), "Verify");
	Uplink.Contracts.MapFile.TryParse(vJson!, "", out var vMap, out _);
	var vGates = vMap!.Points.Select(Uplink.Contracts.GateGeometry.From).OfType<Uplink.Contracts.GateGeometry>().ToList();
	var vLine = vMap.Points.Select(p => new Uplink.Contracts.Vec3(p.LocalKm[0], p.LocalKm[1], p.LocalKm[2])).ToList();
	var vT0 = new DateTime(2957, 1, 1, 12, 0, 0, DateTimeKind.Utc);
	List<Uplink.Core.Events.TrailSample> Drive(Func<int, double> km, int seconds, Func<int, double>? side = null) =>
		Enumerable.Range(0, seconds + 1).Select(i => new Uplink.Core.Events.TrailSample(vT0.AddSeconds(i), VAt(km(i), side?.Invoke(i) ?? 0), 25)).ToList();
	var clean = Drive(i => i * 0.025, 170);                       // 90 km/h, 4.25 km in 170 s
	List<DateTime> splits = [vT0.AddSeconds(80), vT0.AddSeconds(160)];
	var good = Uplink.Core.Events.EventVerify.Check("Kade", "Finished", vGates, vLine, splits, vT0, clean);
	Check(good.Verdict == "clean" && good.Checkpoints.All(c => c.Logged && c.ClosestM < 30) && good.Gaps == 0 && good.Jumps == 0 && good.MaxSpeedKph is > 85 and < 95,
		$"a clean run: both gates timed, trail passes within meters, 90 km/h, no gaps or jumps ({good.Verdict}, {good.MaxSpeedKph} km/h)");
	Check(good.Checkpoints[0].SplitMs == 80_000, "the split comes from the server's timing");
	var jumpy = Drive(i => i < 40 ? i * 0.025 : 4.0 + (i - 40) * 0.001, 60);   // 1 km then a 3 km leap
	var jumped = Uplink.Core.Events.EventVerify.Check("Ash", "Finished", vGates, vLine, [vT0.AddSeconds(41), vT0.AddSeconds(41)], vT0, jumpy);
	Check(jumped.Verdict == "check" && jumped.Jumps == 1 && jumped.Notes.Any(n => n.Contains("teleport")), $"a 3 km leap in a second is flagged ({string.Join(" | ", jumped.Notes)})");
	var holey = clean.Where(x => x.Utc < vT0.AddSeconds(50) || x.Utc > vT0.AddSeconds(75)).ToList();
	var gappy = Uplink.Core.Events.EventVerify.Check("Mia", "Finished", vGates, vLine, splits, vT0, holey);
	Check(gappy.Verdict == "check" && gappy.Gaps == 1 && gappy.MaxGapSeconds >= 25, "25 s with no positions is flagged as a gap");
	var wide = Drive(i => i * 0.025, 170, i => i is > 20 and < 60 ? 0.6 : 0);     // 600 m to the side for a while
	var missed = Uplink.Core.Events.EventVerify.Check("Jax", "Racing", vGates, vLine, null, vT0, wide);
	Check(missed.Verdict == "check" && missed.Checkpoints.All(c => !c.Logged) && missed.Notes.Any(n => n.Contains("not timed")), "checkpoints not timed are listed, with the closest approach");
	var noTrail = Uplink.Core.Events.EventVerify.Check("Rook", "DidNotStart", vGates, vLine, null, null, []);
	Check(noTrail.Verdict == "no data" && noTrail.Checkpoints.All(c => c.ClosestM == null), "no trail: no data, said plainly");
	Check(Math.Abs(Uplink.Core.Events.EventVerify.ToCourse(new Uplink.Contracts.Vec3(3, 0.5, 0), [new(0, 0, 0), new(10, 0, 0)]) - 0.5) < 1e-9 && Math.Abs(Uplink.Core.Events.EventVerify.ToCourse(new Uplink.Contracts.Vec3(12, 0, 0), [new(0, 0, 0), new(10, 0, 0)]) - 2) < 1e-9, "distance to the course is to the line between course points");
	Check(Uplink.Protocol.StreamLinks.Push("cdabc", "pw1", "Kade Ryder") == "https://vdo.ninja/?push=cdabc&screenshare&label=Kade%20Ryder#p=pw1"
		&& Uplink.Protocol.StreamLinks.View("cdabc", "pw1") == "https://vdo.ninja/?view=cdabc&cleanoutput#p=pw1", "VDO.Ninja links: push with screenshare and label, view clean; password after #");
	var runBack = Uplink.Protocol.RacerRun.FromBytes(new Uplink.Protocol.RacerRun { EventName = "E", GateCount = 3, Passed = { new() { Number = 1, Name = "CP1", SplitMs = 61_200 } } }.ToBytes());
	Check(runBack?.Passed[0].SplitMs == 61_200 && Uplink.Protocol.Topics.Run("u") == "racer/u/run", "a racer's run survives the wire, on their own topic");
}

Console.WriteLine("== race panel on the HUD");
{
	var rp0 = new DateTime(2957, 3, 1, 20, 0, 0, DateTimeKind.Utc);
	Uplink.Protocol.RacerRun RRun(string phase, string state, int startIn = 0) => new() { EventName = "Flats Sprint", Phase = phase, State = state, StartUtc = rp0.AddSeconds(startIn), Order = 3, Of = 6, GateCount = 3 };
	var far = Uplink.Panel.RacePanel.For(RRun("Armed", "Ready", 300), rp0, DateTime.MinValue)!;
	Check(far.Top == "START #3 OF 6" && far.Big == "5:00" && far.Tone == Uplink.Panel.RaceTone.Calm, $"waiting: start number and time to the start ({far.Top} {far.Big} {far.Bottom})");
	var stby = Uplink.Panel.RacePanel.For(RRun("Armed", "Entered", 300), rp0, rp0.AddSeconds(-3))!;
	Check(stby.Big == "STANDBY" && stby.Bottom.Contains("not ready"), $"STANDBY when the driver ahead goes, with a ready reminder ({stby.Bottom})");
	Check(Uplink.Panel.RacePanel.For(RRun("Armed", "Ready", 45), rp0, DateTime.MinValue)!.Big == "STANDBY", "STANDBY in the last minute too");
	var three = Uplink.Panel.RacePanel.For(RRun("CountingDown", "Ready", 3), rp0.AddMilliseconds(400), DateTime.MinValue)!;
	var twenty = Uplink.Panel.RacePanel.For(RRun("CountingDown", "Ready", 20), rp0, DateTime.MinValue)!;
	Check(three.Big == "3" && three.Tone == Uplink.Panel.RaceTone.Count && twenty.Big == "0:20", $"the count: 0:20 … then 3, 2, 1 ({twenty.Big}, {three.Big})");
	var go = Uplink.Panel.RacePanel.For(RRun("Running", "Racing", 0), rp0.AddMilliseconds(800), DateTime.MinValue)!;
	Check(go.Big == "GO" && go.Tone == Uplink.Panel.RaceTone.Go, "GO at the start");
	var running = RRun("Running", "Racing", 0);
	var clockOnly = Uplink.Panel.RacePanel.For(running, rp0.AddSeconds(75.3), DateTime.MinValue)!;
	Check(clockOnly.Big == "1:15.3" && clockOnly.Bottom == "next: CP1 of 2", $"then the running time and what is next ({clockOnly.Big} · {clockOnly.Bottom})");
	running.Passed.Add(new() { Number = 1, Name = "Dry lake", AtUtc = rp0.AddSeconds(80), SplitMs = 80_000 });
	var logged = Uplink.Panel.RacePanel.For(running, rp0.AddSeconds(82), DateTime.MinValue)!;
	Check(logged.Top == "CP1/2 ✓ LOGGED · 1:20.0" && logged.Tone == Uplink.Panel.RaceTone.Confirmed && logged.Flash, $"a checkpoint the server logged is confirmed on the HUD ({logged.Top})");
	var later = Uplink.Panel.RacePanel.For(running, rp0.AddSeconds(90), DateTime.MinValue)!;
	Check(later.Bottom == "CP1 ✓ 1:20.0 · next: CP2 of 2", $"and stays as a line under the clock ({later.Bottom})");
	var fin = RRun("Running", "Finished", 0);
	fin.Passed.Add(new() { Number = 3, Name = "Eager Flats", AtUtc = rp0.AddSeconds(312.4), SplitMs = 312_400, Finish = true });
	fin.ElapsedMs = 317_400; fin.PenaltyMs = 5000;
	var done = Uplink.Panel.RacePanel.For(fin, rp0.AddSeconds(314), DateTime.MinValue)!;
	Check(done.Top == "FINISH ✓ LOGGED" && done.Big == "5:17.4" && done.Bottom.Contains("+5 s penalty"), $"the finish: logged, with the time and any penalty ({done.Big} {done.Bottom})");
	Check(Uplink.Panel.RacePanel.For(fin, rp0.AddMinutes(10), DateTime.MinValue) == null, "the panel goes away a few minutes after the finish");
	Check(Uplink.Panel.RacePanel.For(RRun("Running", "DidNotStart", 0), rp0, DateTime.MinValue)!.Big == "DNS", "DNS says why");
	var rc = Uplink.Panel.RacePanel.For(RRun("Preparing", "Entered"), rp0, DateTime.MinValue, "Ctrl+F6")!;
	Check(rc.Big == "GET READY" && rc.Bottom.Contains("Ctrl+F6"), "ready check: get ready, with the ready key");
	var red = RRun("Running", "Racing", 0);
	red.Pause = "freeze"; red.FrozenUtc = rp0.AddSeconds(100);
	var frozen = Uplink.Panel.RacePanel.For(red, rp0.AddSeconds(130), DateTime.MinValue)!;
	Check(frozen.Big == "1:40.0" && frozen.Top.Contains("RED FLAG"), $"red flag: the clock stops where it was ({frozen.Top} {frozen.Big})");
	red.MovingUtc = rp0.AddSeconds(129);
	var stillMoving = Uplink.Panel.RacePanel.For(red, rp0.AddSeconds(130), DateTime.MinValue)!;
	Check(stillMoving.Big == "STOP!" && stillMoving.Flash && stillMoving.Tone == Uplink.Panel.RaceTone.Out, "red flag: a driver still moving gets a flashing STOP!");
	red.MovingUtc = null; red.ResumeUtc = rp0.AddSeconds(137);
	var resuming = Uplink.Panel.RacePanel.For(red, rp0.AddSeconds(130.5), DateTime.MinValue)!;
	Check(resuming.Big == "7" && resuming.Bottom.Contains("1:40.0"), $"Continue: a countdown to the clock running again ({resuming.Big} {resuming.Bottom})");
	var held = RRun("Armed", "Ready", 0); held.StartUtc = null; held.Pause = "hold";
	Check(Uplink.Panel.RacePanel.For(held, rp0, DateTime.MinValue)!.Big == "HOLD", "hold: a driver waiting to start sees HOLD");
}

Console.WriteLine("== Rally Cards decks (v1.1)");
{
	var deck = new Uplink.Panel.RallyCards.RallyDeck { Name = "  Stage 1\u0007 notes  ", Cards =
	{
		new Uplink.Panel.RallyCards.RallyCard { Items =
		{
			new Uplink.Panel.RallyCards.CardItem { Kind = "pen", Color = "red", Points = { 1, 2, 3, double.NaN, 5 }, Width = 900 },
			new Uplink.Panel.RallyCards.CardItem { Kind = "icon", IconId = "rocket-launcher", X = 99999 },
			new Uplink.Panel.RallyCards.CardItem { Kind = "script", Words = "x" },
			new Uplink.Panel.RallyCards.CardItem { Kind = "text", Words = new string('a', 1000), Size = "XXL", Color = "#00ff7f" }
		} }
	} };
	Uplink.Panel.RallyCards.RallyDeckStore.Clean(deck);
	var items = deck.Cards[0].Items;
	Check(deck.Name == "Stage 1 notes", $"deck names are trimmed and cleaned ({deck.Name})");
	Check(items.Count == 3, "unknown item kinds are dropped from shared decks");
	Check(items[0].Color == "#111111" && items[0].Points.Count == 4 && items[0].Points[3] == -200 && items[0].Width == 120, "bad colors, odd or non-numbers and huge widths are fixed");
	Check(items[1].IconId == Uplink.Panel.RallyCards.RallyIcons.All[0].Id && items[1].X == 1200, "unknown icons and positions off the card are fixed");
	Check(items[2].Words!.Length == Uplink.Panel.RallyCards.RallyDeckStore.MaxWords && items[2].Size == "L" && items[2].Color == "#00FF7F", "text is capped; sizes and colors kept sane");
	var (bad, deckProblem) = Uplink.Panel.RallyCards.RallyDeckStore.Import(System.Text.Encoding.UTF8.GetBytes("{\"not\":\"a deck\""));
	Check(bad == null && deckProblem != null, $"a file that isn't a deck is refused ({deckProblem})");
	Check(Uplink.Panel.RallyCards.RallyIcons.All.Select(i => i.Id).Distinct().Count() == Uplink.Panel.RallyCards.RallyIcons.All.Count && Uplink.Panel.RallyCards.RallyIcons.All.Count >= 26, "26 built-in icons with unique ids");
}

Console.WriteLine("== v1.1.2: card icons, event panels, copy-last style");
{
	var deck = new Uplink.Panel.RallyCards.RallyDeck { Cards = { new Uplink.Panel.RallyCards.RallyCard { Items =
	{
		new Uplink.Panel.RallyCards.CardItem { Kind = "icon", IconId = "marker:hazard", Rotate = -90, FlipX = true },
		new Uplink.Panel.RallyCards.CardItem { Kind = "icon", IconId = "marker:not-a-thing", Rotate = double.NaN }
	} } } };
	Uplink.Panel.RallyCards.RallyDeckStore.Clean(deck);
	var it = deck.Cards[0].Items;
	Check(Uplink.Navigation.RouteIcons.IsKnown("hazard") ? it[0].IconId == "marker:hazard" : true, $"route marker icons are kept on cards ({it[0].IconId})");
	Check(it[0].Rotate == 270 && it[0].FlipX, $"turns are kept in 0-359 ({it[0].Rotate}) and flips kept");
	Check(it[1].IconId == Uplink.Panel.RallyCards.RallyIcons.All[0].Id && it[1].Rotate == 0, "unknown marker icons and bad turns are fixed");

	var full = Uplink.Protocol.EventPanels.Hidden(null, Uplink.Protocol.EventModes.Full);
	var tr = Uplink.Protocol.EventPanels.Hidden(null, Uplink.Protocol.EventModes.Transponder);
	Check(full.Count == 0, "a full event hides no panels unless it says so");
	Check(tr.Contains("navmap") && tr.Contains("routebar") && !tr.Contains("tripmeter") && !tr.Contains("heading") && !tr.Contains("racepanel"), "a transponder event keeps the race panel, trip meter and heading tape by default");
	Check(Uplink.Protocol.EventPanels.Hidden(new List<string>(), Uplink.Protocol.EventModes.Transponder).Count == 0, "an event's own list wins over the defaults");
	Check(Uplink.Protocol.EventPanels.Clean(new[] { "navmap", "navmap", "evil" }).SequenceEqual(new[] { "navmap" }), "unknown panel ids are dropped, repeats removed");

	string clFolder = Path.Combine(Path.GetTempPath(), "cd-copylast-" + Guid.NewGuid().ToString("N"));
	var clStore = new Uplink.Navigation.RouteStore(clFolder);
	var clLayer = new Uplink.Navigation.RouteLayer { Name = "t" };
	clLayer.Points.Add(new Uplink.Navigation.RoutePoint { Id = "a", Icon = "hazard", Colour = "#FF8A3D", MarkedUtc = new DateTime(2026, 1, 1) });
	var fresh = new Uplink.Navigation.RoutePoint { Id = "b", MarkedUtc = new DateTime(2026, 1, 2) };
	clLayer.Points.Add(fresh);
	clStore.StyleLikeLast(clLayer, fresh);
	Check(fresh.Icon == "hazard" && fresh.Colour == "#FF8A3D", "a new point copies the last point's icon and color");
	clStore.SetCopyLastStyle(false);
	var third = new Uplink.Navigation.RoutePoint { Id = "c" };
	clLayer.Points.Add(third);
	clStore.StyleLikeLast(clLayer, third);
	Check(third.Icon == Uplink.Navigation.RouteIcons.Default, "with the setting off, new points stay waypoints");
	try { Directory.Delete(clFolder, true); } catch { }
}

Console.WriteLine("== Route Map (v1.1.2)");
{
	var rmC = new Uplink.Contracts.Vec3(200, -105, 190);
	double rmR = Math.Sqrt(200 * 200 + 105 * 105 + 190 * 190);
	var rmBack = Uplink.Navigation.NavMapProjection.Unproject(rmC, 1.2, -0.7, rmR);
	var (rmE, rmN) = Uplink.Navigation.NavMapProjection.Project(rmC, rmBack);
	Check(Math.Abs(rmE - 1.2) < 1e-6 && Math.Abs(rmN + 0.7) < 1e-6, $"a spot placed on the map lands where it was clicked ({rmE:0.000000}, {rmN:0.000000})");
	var rmUp = Uplink.Navigation.NavMapProjection.Unproject(rmC, 0, 0, rmR + 0.5);
	Check(Math.Abs(Uplink.Navigation.Vec.Length(rmUp) - (rmR + 0.5)) < 1e-9, "the height given is kept");
	var rmKnown = new[] { new Uplink.Contracts.Vec3(rmC.X * 1.001, rmC.Y * 1.001, rmC.Z * 1.001), new Uplink.Contracts.Vec3(rmC.X * 0.999, rmC.Y * 0.999, rmC.Z * 0.999) };
	double? rmG = Uplink.Navigation.NavMapProjection.GuessRadius(rmC, rmKnown);
	Check(rmG is double gr && Math.Abs(gr - rmR) < 0.01, $"a height between two points' heights is guessed ({rmG:0.000} vs {rmR:0.000})");
	Check(Uplink.Navigation.NavMapProjection.GuessRadius(rmC, Array.Empty<Uplink.Contracts.Vec3>()) == null, "no points around: no guess");

	string rmFolder = Path.Combine(Path.GetTempPath(), "cd-rm-" + Guid.NewGuid().ToString("N"));
	var rmStore = new Uplink.Navigation.RouteStore(rmFolder);
	var rmLayer = rmStore.Create("Map test", null, "Daymar", "OOC_Stanton_2b_Daymar");
	rmLayer.Points.Add(new Uplink.Navigation.RoutePoint { Id = "p1", Name = "guess", X = 200, Y = -105, Z = 190, HeightGuessed = true });
	rmStore.Save(rmLayer, out string _);
	var rmReread = new Uplink.Navigation.RouteStore(rmFolder);
	rmReread.Load();
	Check(rmReread.Find(rmLayer.Id)?.Points[0].HeightGuessed == true, "a guessed height is remembered in the route file");
	rmStore.SetRelog(rmLayer.Id, "p1");
	Check(rmStore.Relog is { } rl && rl.Point == "p1", "a re-log waits for the mark key");
	rmStore.ClearRelog();
	Check(rmStore.Relog == null, "a re-log can be canceled");
	try { Directory.Delete(rmFolder, true); } catch { }
}

Console.WriteLine("== flight courses (figure-8 with laps, spheres, height limits)");
{
	var fC = new Uplink.Contracts.Vec3(200, -105, 190);
	double fR = Uplink.Navigation.Vec.Length(fC);
	Uplink.Contracts.Vec3 FAt(double eastKm, double northKm, double upM) => Uplink.Navigation.NavMapProjection.Unproject(fC, eastKm, northKm, fR + upM / 1000.0);
	Uplink.Navigation.Flight.FlightGate G(string id, double e, double n) { var p = FAt(e, n, 50); return new Uplink.Navigation.Flight.FlightGate { Id = id, Name = id, X = p.X, Y = p.Y, Z = p.Z, RadiusM = 80 }; }
	var fCourse = new Uplink.Navigation.Flight.FlightCourse
	{
		Name = "Figure 8", Container = "OOC_Stanton_2b_Daymar",
		Gates = { G("S", 0, -3), G("M", 0, 0), G("A", -2, 0), G("B", 2, 0) },
		Steps = { "S", "M", "A", "M", "B", "M", "S" },
		Laps = new Uplink.Navigation.Flight.FlightLaps { From = 2, To = 5, Count = 3 },
		GraceSeconds = 3
	};
	var ceil = FAt(0, 0, 0);
	fCourse.Limits.Add(new Uplink.Navigation.Flight.HeightLimit { Id = "c1", Name = "Ceiling", Kind = "ceiling", X = ceil.X, Y = ceil.Y, Z = ceil.Z, OffsetM = 100, RadiusM = 2500 });
	Check(fCourse.Problem() == null, $"a figure-8 course with laps is valid ({fCourse.Problem()})");
	Check(fCourse.Sequence().Count == 2 + 4 * 3 + 1, $"laps are written out: S, M, 3 x (A M B M), S ({fCourse.Sequence().Count})");

	// v1.5.4: a flight course as a route (flying order) and as a track (each gate once, as real gates).
	{
		var asRoute = Uplink.Navigation.Flight.FlightCourseConvert.ToRoute(fCourse, "Daymar");
		Check(asRoute.Points.Count == 7 && asRoute.Points[0].Icon == "start" && asRoute.Points[6].Icon == "finish" && asRoute.Points[1].Icon == "checkpoint" && asRoute.Container == "OOC_Stanton_2b_Daymar" && asRoute.Points[1].Name == "M" && asRoute.Points[3].Name == "M",
			$"a flight course becomes a route in flying order, start and finish marked ({asRoute.Points.Count} points)");
		var asTrack = Uplink.Navigation.Flight.FlightCourseConvert.ToTrack(fCourse, "Persistent Universe", 2);
		Check(asTrack.Points.Length == 4 && asTrack.Points.All(tp => tp.Type == "gate" && tp.Gate is { WidthM: 160, HeightM: 160 }) && asTrack.Frame.Container == "OOC_Stanton_2b_Daymar" && asTrack.Frame.ContainerId == 2 && asTrack.Kind == MapKind.Body,
			$"a flight course becomes a track with each gate once, as 160 m gates ({asTrack.Points.Length} points)");
		Check(asTrack.Id == Uplink.Navigation.Flight.FlightCourseConvert.TrackId(" figure 8 "), "saving the same course again gives the same track id (it replaces its track)");
		Check(MapEditing.TryPack(asTrack, new Dictionary<string, byte[]>(), null, out byte[] trackPack, out string? packProblem) && MapPackage.TryUnpack(trackPack, out MapPackageContent trackBack, out _) && trackBack.Map.Points.Count(tp => tp.Gate != null) == 4,
			$"the course's track packs as a track file and reads back with its 4 gates ({packProblem})");
		var spaceCourse = new Uplink.Navigation.Flight.FlightCourse { Name = "Ring", Frame = "global", Gates = { G("S", 0, 0), G("F", 1, 0) }, Steps = { "S", "F" } };
		Check(Uplink.Navigation.Flight.FlightCourseConvert.CantConvert(spaceCourse) != null && Uplink.Navigation.Flight.FlightCourseConvert.CantConvert(fCourse) == null, "a course in space can't become a route or track; one on a moon can");
	}

	// Fly it: 150 m/s, a reading every 0.5 s, 50 m up; a 2 s climb to 130 m in lap 1 (under the grace), 5 s at 160 m in lap 2.
	var path = new List<(double E, double N)>();
	void FLine(double e0, double n0, double e1, double n1) { int k = (int)Math.Ceiling(Math.Sqrt((e1 - e0) * (e1 - e0) + (n1 - n0) * (n1 - n0)) / 0.075); for (int i = 0; i < k; i++) path.Add((e0 + (e1 - e0) * i / k, n0 + (n1 - n0) * i / k)); }
	void FLoop(double ce, bool left) { int k = (int)Math.Ceiling(2 * Math.PI / 0.075); for (int i = 0; i < k; i++) { double a = 2 * Math.PI * i / k; path.Add(left ? (ce + Math.Cos(a), Math.Sin(a)) : (ce - Math.Cos(a), Math.Sin(a))); } }
	FLine(0, -4, 0, 0);
	var lapStarts = new List<int>();
	for (int lap = 0; lap < 3; lap++) { lapStarts.Add(path.Count); FLoop(-1, left: true); FLoop(1, left: false); }
	FLine(0, 0, 0, -4);
	var prog = new Uplink.Navigation.Flight.FlightProgress(fCourse);
	var ft0 = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
	for (int i = 0; i < path.Count; i++)
	{
		double up = 50;
		if (i >= lapStarts[0] + 20 && i < lapStarts[0] + 24) up = 130;
		if (i >= lapStarts[1] + 20 && i < lapStarts[1] + 30) up = 160;
		prog.Feed(FAt(path[i].E, path[i].N, up), ft0.AddSeconds(i * 0.5));
	}
	prog.End(ft0.AddSeconds(path.Count * 0.5));
	Check(prog.Finished, $"the whole figure-8 counts: every pass in order ({prog.Next} of {prog.Sequence.Count})");
	Check(prog.Passes.Count(p => p.GateId == "M") == 7, $"the crossover is logged every time through it (7: entry, then mid and end of 3 laps) ({prog.Passes.Count(p => p.GateId == "M")})");
	var laps = prog.LapTimes();
	Check(laps.Count == 3 && laps.All(l => l > 60_000 && l < 120_000), $"three lap times ({string.Join(", ", laps.Select(l => l / 1000.0))} s)");
	Check(prog.Breaches.Count == 1 && prog.Breaches[0].Lap == 2 && prog.Breaches[0].Seconds >= 4.5 && prog.Breaches[0].WorstM > 55, $"a long breach is logged with its lap, length and depth; a brief one isn't ({string.Join("; ", prog.Breaches.Select(b => $"lap {b.Lap} {b.Seconds:0.0}s {b.WorstM:0}m"))})");

	// Passing a gate out of turn does nothing: the next gate is the only one watched.
	var early = new Uplink.Navigation.Flight.FlightProgress(fCourse);
	early.Feed(FAt(-2.5, 0, 50), ft0);
	early.Feed(FAt(-1.5, 0, 50), ft0.AddSeconds(5));
	Check(early.Passes.Count == 0, "flying through A before S and M counts for nothing");

	// Plane gates: either way, or one way only.
	var pg = new Uplink.Navigation.Flight.FlightGate { Shape = "plane", X = fC.X, Y = fC.Y, Z = fC.Z, HeadingDeg = 0, WidthM = 100, HeightM = 100 };
	var south = Uplink.Navigation.NavMapProjection.Unproject(fC, 0, -0.1, fR);
	var north = Uplink.Navigation.NavMapProjection.Unproject(fC, 0, 0.1, fR);
	var wide = Uplink.Navigation.NavMapProjection.Unproject(fC, 0.2, 0.1, fR);
	Check(Uplink.Navigation.Flight.FlightGeometry.PlaneCrossing(pg, south, north, true) is double pt && Math.Abs(pt - 0.5) < 0.01, "a plane gate counts flying through it, at the right moment");
	Check(Uplink.Navigation.Flight.FlightGeometry.PlaneCrossing(pg, north, south, true) != null, "either way, by default");
	pg.EitherWay = false;
	Check(Uplink.Navigation.Flight.FlightGeometry.PlaneCrossing(pg, north, south, true) == null, "one way only when set");
	Check(Uplink.Navigation.Flight.FlightGeometry.PlaneCrossing(pg, south, wide, true) == null, "passing beside a plane gate doesn't count");
	Check(Uplink.Navigation.Flight.FlightGeometry.SphereCrossing(fC, 0.05, south, north) is double st && st > 0.2 && st < 0.3, "a sphere counts where the move first goes into it");
	var bad = new Uplink.Navigation.Flight.FlightCourse { Container = "x", Gates = { G("S", 0, 0), G("M", 1, 0) }, Steps = { "S", "S", "M" } };
	Check(bad.Problem() != null, "the same gate twice in a row is refused");
}

Console.WriteLine("== team relay (figure-8 relay rules)");
{
	var rt = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
	var relay = new Uplink.Navigation.Flight.RelayQueue(new[] { "Ann", "Ben", "Cat" }, sets: 2, lapsPerSet: 6);
	Check(relay.Queue.Count == 6 && relay.Current!.Pilot == "Ann" && relay.Queue[3].Pilot == "Ann" && relay.Queue[3].Set == 2, "turns go set 1 for each pilot in order, then set 2");
	relay.LapDone(rt);
	relay.Died(rt);
	Check(relay.Current!.Pilot == "Ben", "a death sends the next pilot at once");
	Check(relay.Queue[^1] is { Pilot: "Ann", Laps: 5, MakeUp: true }, $"dying during lap 2 of 6 (1 done): the unfinished lap doesn't count, 5 owed at the back ({relay.Queue[^1].Laps})");
	Check(relay.Queue.Count(q => q.Pilot == "Ann") == 2 && relay.Queue.First(q => q.Pilot == "Ann").Set == 2, "Ann's next regular turn is her next set; the make-up comes last");
	Check(!relay.Tag(rt), "tagging out with laps still owed is refused");
	for (int i = 0; i < 6; i++) relay.LapDone(rt);
	relay.LapDone(rt);
	Check(relay.LapsDone == 6, "laps beyond the turn don't count");
	Check(relay.Tag(rt) && relay.Current!.Pilot == "Cat", "after the turn's laps, tagging out sends the next pilot");
	var penalty = new Uplink.Navigation.Flight.RelayQueue(new[] { "Ann", "Ben" }, sets: 1, lapsPerSet: 6, deathPenaltyLaps: 2);
	penalty.LapDone(rt);
	penalty.Died(rt);
	Check(penalty.Queue[^1].Laps == 7, $"with a 2-lap penalty per death she owes 7 ({penalty.Queue[^1].Laps})");
	// Fly the rest out: the team finishes when the queue is empty.
	int guard = 0;
	while (!relay.Finished && guard++ < 100) { while (!relay.TurnLapsDone) relay.LapDone(rt); relay.Tag(rt); }
	Check(relay.Finished && relay.LapsByPilot["Ann"] == 12 && relay.LapsByPilot["Ben"] == 12 && relay.LapsByPilot["Cat"] == 12, $"every pilot ends with all 12 laps ({string.Join(", ", relay.LapsByPilot.Select(k => k.Key + " " + k.Value))})");
	Check(relay.DeathsByPilot["Ann"] == 1 && relay.Log.Count > 0, "deaths and every lap are in the relay log");
}

Console.WriteLine("== example tracks");
{
	var f8 = Uplink.Panel.ExampleContent.Figure8();
	Check(f8.Problem() == null, $"the example figure-8 is a valid course ({f8.Problem()})");
	var exLayer = new Uplink.Navigation.RouteLayer { Name = "x", Container = Uplink.Panel.ExampleContent.Container };
	Uplink.Panel.ExampleContent.AddSprintPoints(exLayer);
	Check(exLayer.Points.Count == 7 && exLayer.Points.Select(p => p.Id).Distinct().Count() == 7, "the example route (dune sprint) has 7 points with their own ids");
	double fromShubin = Uplink.Navigation.Vec.Distance(new Uplink.Contracts.Vec3(exLayer.Points[0].X, exLayer.Points[0].Y, exLayer.Points[0].Z), Uplink.Panel.ExampleContent.Shubin);
	Check(fromShubin > 1.0 && fromShubin < 1.3, $"it starts just east of Shubin SCD-1 ({fromShubin:0.00} km)");
	Check(Uplink.Panel.ExampleContent.ExampleDeck().For == Uplink.Panel.ExampleContent.SprintName && !Uplink.Panel.ExampleContent.OldRouteNames.Contains(Uplink.Panel.ExampleContent.SprintName), "one example of each kind: the deck is for the example route, which isn't one of the old ones taken out");
	// v1.4.2 examples: a Dakar-style deck, example ground under the figure 8.
	var exDeck = Uplink.Panel.ExampleContent.ExampleDeck();
	var iconIds = Uplink.Panel.RallyCards.RallyIcons.All.Select(i => i.Id).ToHashSet();
	Check(exDeck.Name == "Interstellar Rally Deck - Example" && exDeck.Cards.Count is >= 5 and <= 10 && exDeck.Cards.All(c => c.Items.Any(i => i.Kind == "icon" && iconIds.Contains(i.IconId!)) && c.Items.Count(i => i.Kind == "text") == 5),
		$"the example deck has {exDeck.Cards.Count} roadbook cards: box number, distances, heading, a known tulip icon and a note");
	// Auto Generate: a roadbook from a route - a card per point, distances adding up, tulips from the bends.
	var sprint = new Uplink.Navigation.RouteLayer { Name = "sprint", Container = Uplink.Panel.ExampleContent.Container };
	foreach (var (pe, pn, pic) in new[] { (0.0, 0.0, "start"), (0.0, 1.0, "waypoint"), (1.0, 1.0, "waypoint"), (1.0, 2.0, "crest"), (0.95, 3.0, "finish") })
	{
		var at = Uplink.Navigation.NavMapProjection.Unproject(Uplink.Panel.ExampleContent.Shubin, pe, pn, Uplink.Navigation.Vec.Length(Uplink.Panel.ExampleContent.Shubin));
		sprint.Points.Add(new Uplink.Navigation.RoutePoint { Id = sprint.NewPointId(), Name = "p" + sprint.Points.Count, Icon = pic, Note = pic == "crest" ? "blind" : "", X = at.X, Y = at.Y, Z = at.Z });
	}
	var auto = Uplink.Panel.RallyCards.RallyAutoDeck.FromRoute(sprint);
	string Words(Uplink.Panel.RallyCards.RallyCard c, int i) => c.Items.Where(x => x.Kind == "text").ElementAt(i).Words ?? "";
	string Tulip(Uplink.Panel.RallyCards.RallyCard c) => c.Items.First(x => x.Kind == "icon").IconId!;
	Check(auto.Cards.Count == 5 && Words(auto.Cards[4], 1) is var tot && Math.Abs(double.Parse(tot, System.Globalization.CultureInfo.InvariantCulture) - 4.0) < 0.05, $"auto deck: a card per point, total distance adds up ({Words(auto.Cards[4], 1)} km)");
	Check(Words(auto.Cards[0], 3) == "CAP 000°" && Words(auto.Cards[1], 3) == "CAP 090°", $"auto deck: CAP is the heading on to the next point ({Words(auto.Cards[0], 3)}, {Words(auto.Cards[1], 3)})");
	Check(Tulip(auto.Cards[1]) == "right-hard" && Tulip(auto.Cards[2]) == "left-hard" && Tulip(auto.Cards[3]) == "crest" && Tulip(auto.Cards[4]) == "finish" && auto.Cards.All(c => iconIds.Contains(Tulip(c))),
		$"auto deck: tulips from the bends ({Tulip(auto.Cards[1])}, {Tulip(auto.Cards[2])}) or the point's own icon, all real icons");
	Check(Uplink.Panel.RallyCards.RallyAutoDeck.Turn(350, 10) == 20 && Uplink.Panel.RallyCards.RallyAutoDeck.Turn(10, 350) == -20, "auto deck: turns wrap round north the right way");
	var exTerrain = Uplink.Panel.ExampleContent.ShubinTerrain();
	var exGrid = new Uplink.Navigation.Terrain.GroundGrid(exTerrain.Container);
	exGrid.AddLayer(exTerrain);
	var exFrame = exGrid.Frame;
	var exMesh = Uplink.Navigation.Terrain.GroundSurface.Build(exTerrain.Samples.Select(t => new Uplink.Contracts.Vec3(t[0], t[1], t[2])), exFrame.OriginKm, exFrame.East, exFrame.North, exFrame.Up, 15000, 10, fillM: 150, contourM: 1)!;
	double exCover = exMesh.Quads / (double)((exMesh.Columns - 1) * (exMesh.Rows - 1));
	Check(exTerrain.Shareable && exMesh.Quads > 0 && exCover > 0.8 && exMesh.Highest - exMesh.Lowest > 40, $"the example terrain meshes into one surface ({exCover:P0} covered, {exMesh.Highest - exMesh.Lowest:0} m relief, step {exMesh.StepM} m)");
	double f8Mid = Uplink.Navigation.Vec.Distance(f8.Gate("M")!.At, new Uplink.Contracts.Vec3(exTerrain.Samples[exTerrain.Samples.Count / 2][0], exTerrain.Samples[exTerrain.Samples.Count / 2][1], exTerrain.Samples[exTerrain.Samples.Count / 2][2]));
	Check(f8Mid < 3, $"it lies under the figure 8 ({f8Mid:0.0} km from the crossover)");
	// Fly the example figure-8 as drawn: it all counts.
	var exFp = new Uplink.Navigation.Flight.FlightProgress(f8);
	var exGates = f8.Sequence().Select(s => f8.Gate(s.GateId)!.At).ToList();
	var exT = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
	var exBefore = Uplink.Navigation.NavMapProjection.Unproject(exGates[0], 0, -0.5, Uplink.Navigation.Vec.Length(exGates[0]));
	exFp.Feed(exBefore, exT);
	int exMs = 0;
	foreach (var exG in exGates) { exMs += 20000; exFp.Feed(exG, exT.AddMilliseconds(exMs)); }
	Check(exFp.Finished && exFp.Breaches.Count == 0, $"flying gate to gate completes the example with no breaches ({exFp.Next}/{exFp.Sequence.Count}, {exFp.Breaches.Count})");
}

Console.WriteLine("== live flight practice (Co-Pilot)");
{
	var fpCourse = Uplink.Panel.ExampleContent.Figure8();
	var fpGates = fpCourse.Sequence().Select(s => fpCourse.Gate(s.GateId)!.At).ToList();
	var fpT = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
	var fpBefore = Uplink.Navigation.NavMapProjection.Unproject(fpGates[0], 0, -0.5, Uplink.Navigation.Vec.Length(fpGates[0]));
	Uplink.Navigation.Flight.FlightBest? FlyPractice(Uplink.Navigation.Flight.FlightPracticeRun r, int stepMs, int upTo, out long? elapsedMid)
	{
		elapsedMid = null;
		r.Feed(fpBefore, fpCourse.Container, null, fpT);
		int ms = 0;
		for (int i = 0; i < Math.Min(upTo, fpGates.Count); i++)
		{
			ms += stepMs;
			r.Feed(fpGates[i], fpCourse.Container, null, fpT.AddMilliseconds(ms));
			if (i == 2) elapsedMid = r.ElapsedMs(fpT.AddMilliseconds(ms + 500));
		}
		return r.AsBest();
	}
	var fpRun = new Uplink.Navigation.Flight.FlightPracticeRun();
	Check(fpRun.State == Uplink.Navigation.Flight.FlightRunState.Off && fpRun.ElapsedMs(fpT) == null, "nothing armed: no clock");
	fpRun.Arm(fpCourse, null);
	fpRun.Feed(fpBefore, "OOC_Stanton_3a_Lyria", null, fpT);
	Check(fpRun.State == Uplink.Navigation.Flight.FlightRunState.Armed && fpRun.Waiting != null && fpRun.Waiting.Contains("moon or planet"), $"armed on another moon: it says so and waits ({fpRun.Waiting})");
	fpRun.Arm(fpCourse, null);
	fpRun.Feed(fpBefore, fpCourse.Container, null, fpT);
	Check(fpRun.State == Uplink.Navigation.Flight.FlightRunState.Armed && fpRun.Next() is { Number: 1 } fpN && fpN.DistanceM > 300 && fpN.BearingDeg is double, "armed: the next gate is the start, with its distance and bearing");
	var fpBest = FlyPractice(fpRun, 20000, int.MaxValue, out var fpMid);
	Check(fpRun.State == Uplink.Navigation.Flight.FlightRunState.Finished && fpRun.FinishMs is long fpFin && fpFin == (fpGates.Count - 1) * 20000L, $"through the start the clock runs; through the finish it stops ({fpRun.FinishMs} ms)");
	Check(fpMid is long m && m > 40000 && m < 41000, $"the clock counts from the start gate ({fpMid} ms at the third gate)");
	Check(fpRun.NewBest && fpBest != null && fpBest.Splits.Count == fpGates.Count && fpBest.Splits[0] == 0, "the first finish is a best, with a split at every gate");
	Check(fpBest!.BestLapMs is long fpLap && fpLap > 0, $"with laps, the best lap is kept ({fpBest.BestLapMs} ms)");
	var fpRun2 = new Uplink.Navigation.Flight.FlightPracticeRun();
	fpRun2.Arm(fpCourse, fpBest);
	FlyPractice(fpRun2, 19000, 4, out _);
	Check(fpRun2.State == Uplink.Navigation.Flight.FlightRunState.Running && fpRun2.LastDeltaMs() is long fpD && fpD < -2700 && fpD > -3100, $"racing your best: each gate shows the gap (about -3 s at gate 4: {fpRun2.LastDeltaMs()})");
	// A run broken by the game's telemetry (you died, left the seat): it runs to the finish but isn't a best.
	var fpBroken = new Uplink.Navigation.Flight.FlightPracticeRun();
	fpBroken.Arm(fpCourse, fpBest);
	fpBroken.Break("not running yet");
	Check(fpBroken.Broken == null, "breaking an armed run that hasn't started does nothing");
	FlyPractice(fpBroken, 10000, 3, out _);
	fpBroken.Break("you died");
	var fpBrokenBest = FlyPractice(fpBroken, 10000, int.MaxValue, out _);
	Check(fpBroken.Broken == "you died" && fpBrokenBest == null && !fpBroken.NewBest, "a broken run (you died) isn't kept as a best, even when faster");
	fpBroken.Restart(fpBest);
	Check(fpBroken.Broken == null, "restarting clears the break");
	Check(Uplink.Telemetry.TelemetryText.BreaksRun(Uplink.Telemetry.TelemetryEventKind.LeaveSeat) == "you left the seat" && Uplink.Telemetry.TelemetryText.GameWord(null, fpT) == null, "telemetry words");
	// Terrain capture: fly a line over made-up ground on a 295 km moon and find what's there.
	{
		const double R = 295.0;
		double Ground(double d) => 60 * Math.Exp(-Math.Pow((d - 1000) / 120, 2)) - 40 * Math.Exp(-Math.Pow((d - 2500) / 150, 2)) + (d >= 3500 ? 25 : 0);
		Vec3 Along(double dM, double heightM) { double a = dM / 1000 / R; double r = R + heightM / 1000; return new Vec3(r * Math.Cos(a), r * Math.Sin(a), 0); }
		var opts = new Uplink.Navigation.Terrain.TerrainCaptureOptions { Peaks = true, Valleys = true, Edges = true, Perimeter = false };
		var flown = new Uplink.Navigation.Terrain.TerrainRecorder(Uplink.Navigation.Terrain.TerrainSource.Flown, "Daymar", opts);
		for (int i = 0; i <= 1000; i++)
		{
			double d = i * 4.5;
			double ship = 400;
			flown.Add(Along(d, ship), "Daymar", ship - Ground(d), i * 50);
		}
		Check(!flown.Add(Along(4600, 400), "Yela", 300, 60000), "terrain: another body isn't recorded");
		Check(!flown.Add(Along(4700, 400), "Daymar", null, 60050) && flown.Skipped!.Contains("telemetry"), "terrain: flown needs the height above the ground");
		var tl = flown.ToLayer("Test strip");
		var tPeaks = tl.Features.Where(f => f.Kind == Uplink.Navigation.Terrain.TerrainFeatureKinds.Peak).ToList();
		var tValleys = tl.Features.Where(f => f.Kind == Uplink.Navigation.Terrain.TerrainFeatureKinds.Valley).ToList();
		var tEdges = tl.Features.Where(f => f.Kind == Uplink.Navigation.Terrain.TerrainFeatureKinds.Edge).ToList();
		double AlongOf(double[] pt) => Math.Atan2(pt[1], pt[0]) * R * 1000;
		Check(tPeaks.Count == 1 && Math.Abs(AlongOf(tPeaks[0].Points[0]) - 1000) < 30 && tPeaks[0].SizeM > 40, $"terrain: one peak near 1 km ({tPeaks.Count}: {string.Join(", ", tPeaks.Select(p => $"{AlongOf(p.Points[0]):0} m +{p.SizeM}"))})");
		Check(Math.Abs(tPeaks.FirstOrDefault()?.RadiusM - (R * 1000 + 60) ?? 99) < 3, "terrain: the peak's height is the ground's, not the ship's");
		Check(tValleys.Count == 1 && Math.Abs(AlongOf(tValleys[0].Points[0]) - 2500) < 30, $"terrain: one valley near 2.5 km ({tValleys.Count}: {string.Join(", ", tValleys.Select(p => $"{AlongOf(p.Points[0]):0} m -{p.SizeM}"))})");
		Check(tEdges.Count == 1 && Math.Abs(AlongOf(tEdges[0].Points[0]) - 3500) < 15 && tEdges[0].SizeM >= 20, $"terrain: one cliff edge at 3.5 km ({tEdges.Count})");
		Check(!tl.Shareable, "terrain: flown terrain stays on this PC");
		var noisy = new Uplink.Navigation.Terrain.TerrainRecorder(Uplink.Navigation.Terrain.TerrainSource.Flown, "Daymar", opts);
		var rng = new Random(7);
		for (int i = 0; i <= 1000; i++) { double d = i * 4.5; noisy.Add(Along(d, 400), "Daymar", 400 - Ground(d) + (rng.NextDouble() * 4 - 2), i * 50); }
		var nl = noisy.ToLayer("Noisy");
		Check(nl.Features.Count(f => f.Kind == "peak") == 1 && nl.Features.Count(f => f.Kind == "valley") == 1 && nl.Features.Count(f => f.Kind == "edge") == 1,
			$"terrain: ±2 m of noise still gives one peak, one valley, one edge ({nl.Features.Count(f => f.Kind == "peak")}, {nl.Features.Count(f => f.Kind == "valley")}, {nl.Features.Count(f => f.Kind == "edge")})");
		// Driving a loop: driven terrain is shareable, and a loop closes into a perimeter.
		var driven = new Uplink.Navigation.Terrain.TerrainRecorder(Uplink.Navigation.Terrain.TerrainSource.Driven, "Daymar", opts with { Perimeter = true, Peaks = false, Valleys = false, Edges = false });
		for (int i = 0; i <= 360; i++)
		{
			double a = i * Math.PI / 180;
			Vec3 c = new Vec3(R * Math.Cos(0.001) + 0.0015, R * Math.Sin(0.001), 0);
			driven.Add(Vec.Add(Vec.Scale(Vec.Normalise(new Vec3(c.X, c.Y + 0.4 * Math.Cos(a), 0.4 * Math.Sin(a))), R + 0.001), new Vec3(0, 0, 0)), "Daymar", null, i * 100);
		}
		var dl = driven.ToLayer("Loop");
		var per = dl.Features.SingleOrDefault(f => f.Kind == Uplink.Navigation.Terrain.TerrainFeatureKinds.Perimeter);
		Check(dl.Shareable && per != null && per.Closed && Math.Abs(per.LengthM - 2 * Math.PI * 400) < 60, $"terrain: a driven loop is a closed perimeter about 2.5 km long ({per?.LengthM})");
		Check(Math.Abs(Vec.Length(new Vec3(dl.Samples[0][0], dl.Samples[0][1], dl.Samples[0][2])) * 1000 - (R * 1000 + 1 - opts.VehicleHeightM)) < 0.01, "terrain: driven points sit the vehicle's height below you");
	}

	// Ground map: driving fills a 10 m grid per body; driving the same ground again adds to the same cells.
	{
		const double R = 295.0;
		Vec3 GAt(double eastM, double northM, double hM) => Vec.Scale(Vec.Normalise(new Vec3(R, eastM / 1000, northM / 1000)), R + hM / 1000);
		var grid = new Uplink.Navigation.Terrain.GroundGrid("Daymar");
		for (int i = 0; i <= 1000; i++) grid.Add(GAt(i, 0, 0), Uplink.Navigation.Terrain.GroundGrid.Driven);
		int once = grid.Count;
		Check(once >= 95 && once <= 110, $"ground map: 1 km of driving fills about 100 cells of 10 m ({once})");
		for (int i = 0; i <= 1000; i++) grid.Add(GAt(i, 0.3, 0.2), Uplink.Navigation.Terrain.GroundGrid.Driven);
		Check(grid.Count <= once + 2 && grid.Cells.Values.Average(c => c.N) > 15, $"ground map: driving it again fills the same cells ({grid.Count} cells)");
		// Refining: passes keep improving a cell until it's settled, then matching readings are ignored.
		var refine = new Uplink.Navigation.Terrain.GroundGrid("Daymar", 10, R);
		var noise = new Random(3);
		for (int pass = 0; pass < 12; pass++)
			for (int i = 0; i <= 100; i++) refine.Add(GAt(i, 2, noise.NextDouble() - 0.5), Uplink.Navigation.Terrain.GroundGrid.Driven);
		int maxN = refine.Cells.Values.Max(c => c.N);
		Check(refine.SettledCount == refine.Count && maxN <= refine.SettleCount + 12 && refine.Ignored > 500, $"ground map: cells settle and then ignore matching readings (settled {refine.SettledCount}/{refine.Count}, most points {maxN}, ignored {refine.Ignored})");
		// One odd reading doesn't move a settled cell; a run of them that agree (the ground changed) replaces it.
		string probe = refine.Add(GAt(55, 2, 8), Uplink.Navigation.Terrain.GroundGrid.Driven);
		double settledAt = refine.Cells[probe].RadiusM;
		Check(Math.Abs(settledAt - (R * 1000)) < 0.5, "ground map: one odd reading doesn't move a settled cell");
		for (int k = 0; k < 6; k++) refine.Add(GAt(55, 2, 8 + noise.NextDouble() * 0.4), Uplink.Navigation.Terrain.GroundGrid.Driven);
		Check(Math.Abs(refine.Cells[probe].RadiusM - (R * 1000 + 8.2)) < 0.5 && refine.Replaced >= 1, $"ground map: a run of readings 8 m higher replaces the cell ({refine.Cells[probe].RadiusM - R * 1000:0.0} m)");
		var cell = grid.Cells.Values.First();
		Check(Math.Abs(cell.RadiusM - (R * 1000 + 0.1)) < 0.2 && cell.SpreadM < 0.2, "ground map: a cell's height is its points' mean");
		for (int i = 0; i <= 200; i++) grid.Add(GAt(i, 500, 30), Uplink.Navigation.Terrain.GroundGrid.Flown);
		var shared = grid.DrivenOnly();
		Check(shared.Count == once || shared.Count == grid.Count - 21 || shared.Count < grid.Count, "ground map: flown cells aren't in the shareable copy");
		Check(shared.Cells.Values.All(c => (c.From & Uplink.Navigation.Terrain.GroundGrid.Flown) == 0), "ground map: shareable copy is driven only");
		var gBack = Uplink.Navigation.Terrain.GroundGrid.FromFile(grid.ToFile());
		Check(gBack.Count == grid.Count && Math.Abs(gBack.Cells.Values.Sum(c => c.N) - grid.Cells.Values.Sum(c => c.N)) < 1e-9, "ground map: saves and loads");
		var other = new Uplink.Navigation.Terrain.GroundGrid("Daymar", 10, grid.RadiusKm);
		for (int i = 1000; i <= 1500; i++) other.Add(GAt(i, 0, 0), Uplink.Navigation.Terrain.GroundGrid.Driven);
		int gBefore = grid.Count;
		grid.Merge(other);
		Check(grid.Count > gBefore + 40, "ground map: merging another drive adds its new ground");
		var pole = new Uplink.Navigation.Terrain.GroundGrid("Daymar", 10, R);
		Check(pole.Key(new Vec3(0, 0, R)) != pole.Key(new Vec3(0.02, 0, R)) && pole.Key(new Vec3(0, 0, R)) == pole.Key(new Vec3(0.002, 0.002, R)), "ground map: cells are about 10 m at the pole too");
		var gLayer = new Uplink.Navigation.Terrain.TerrainLayer { Container = "Daymar", Source = Uplink.Navigation.Terrain.TerrainSource.Flown, Samples = { new[] { R, 0.0, 0.0, 0 }, new[] { R, 0.05, 0.0, 1 } } };
		var fromLayer = new Uplink.Navigation.Terrain.GroundGrid("Daymar");
		Check(fromLayer.AddLayer(gLayer) == 2 && fromLayer.Cells.Values.All(c => c.From == Uplink.Navigation.Terrain.GroundGrid.Flown), "ground map: a flown capture adds flown cells");
		Check(Uplink.Navigation.Terrain.GroundMapping.IsGround("Ground", false, false, true) && !Uplink.Navigation.Terrain.GroundMapping.IsGround("Spaceship", false, true, true)
			&& !Uplink.Navigation.Terrain.GroundMapping.IsGround(null, true, false, true) && Uplink.Navigation.Terrain.GroundMapping.IsGround(null, true, true, true)
			&& Uplink.Navigation.Terrain.GroundMapping.IsGround(null, false, false, false), "ground map: maps ground vehicles, on foot when asked, and trusts the switch without telemetry");
	}

	// Ground surface: points become a height mesh and topo lines; detail follows the data.
	{
		const double R = 295.0;
		var sO = new Vec3(R, 0, 0); var sE = new Vec3(0, 1, 0); var sN = new Vec3(0, 0, 1); var sU = new Vec3(1, 0, 0);
		double Hill(double he, double hn) => 60 * Math.Exp(-(he * he + hn * hn) / (2 * 300.0 * 300.0));
		var spts = new List<Vec3>();
		for (double se = -1000; se <= 1000; se += 10)
			for (double sn = -1000; sn <= 1000; sn += 10)
				if (!(se > 600 && se < 800)) spts.Add(new Vec3(R + Hill(se, sn) / 1000, se / 1000, sn / 1000));
		var surf = Uplink.Navigation.Terrain.GroundSurface.Build(spts, sO, sE, sN, sU, 5000)!;
		Check(surf != null && surf.StepM >= 25 && (long)surf.Columns * surf.Rows <= 12800, $"surface: a 2 km area is meshed within the budget (step {surf?.StepM} m, {surf?.Columns}x{surf?.Rows})");
		Check(surf!.Interval == 10 && Math.Abs(surf.Highest - 60) < 1, $"surface: topo every 10 m for a 60 m hill ({surf.Interval} m)");
		double r30 = 300 * Math.Sqrt(2 * Math.Log(2));
		var ring = surf.Contours.Where(c => Math.Abs(c.Level - 30) < 1e-6).ToList();
		Check(ring.Count > 20 && ring.All(c => Math.Abs(Math.Sqrt(c.E1 * c.E1 + c.N1 * c.N1) - r30) < surf.StepM), $"surface: the 30 m topo line circles the hill ({ring.Count} pieces, radius {r30:0} m)");
		var oneM = Uplink.Navigation.Terrain.GroundSurface.Build(spts, sO, sE, sN, sU, 5000, contourM: 1)!;
		Check(oneM.Interval == 1 && oneM.Contours.Any(c => c.Major && Math.Abs(c.Level - 50) < 1e-6) && oneM.Contours.Where(c => Math.Abs(c.Level - 45) < 1e-6).All(c => !c.Major) && oneM.Contours.Any(c => Math.Abs(c.Level - 45) < 1e-6),
			"surface: topo every 1 m, with every tenth (each 10 m) a major line");
		int gapCol = (int)Math.Round((700 - surf.East0) / surf.StepM);
		Check(Enumerable.Range(0, surf.Rows).All(r => double.IsNaN(surf.Height[gapCol, r])), "surface: ground never driven stays a hole");
		var flatPts = spts.Select(p => new Vec3(R, p.Y, p.Z)).ToList();
		var flat = Uplink.Navigation.Terrain.GroundSurface.Build(flatPts, sO, sE, sN, sU, 5000)!;
		Check(flat.StepM >= surf.StepM * 3.9 && flat.Contours.Count == 0, $"surface: flat ground gets a coarser mesh and no topo lines (step {flat.StepM} m)");
		// Exports for Rhino and other tools: OBJ mesh, XYZ points, DXF topo, all in one frame.
		var xf = Uplink.Navigation.Terrain.GroundFrame.At(sO);
		string obj = Uplink.Navigation.Terrain.TerrainExport.Obj(surf, "Daymar", xf);
		int vCount = obj.Split('\n').Count(l => l.StartsWith("v ")), fCount = obj.Split('\n').Count(l => l.StartsWith("f "));
		int known = 0; for (int c = 0; c < surf.Columns; c++) for (int r = 0; r < surf.Rows; r++) if (!double.IsNaN(surf.Height[c, r])) known++;
		Check(vCount == known && fCount == surf.Quads && obj.Contains("# Body: Daymar"), $"export: OBJ has a vertex per known node and a face per square ({vCount} v, {fCount} f)");
		int maxIndex = obj.Split('\n').Where(l => l.StartsWith("f ")).SelectMany(l => l[2..].Split(' ')).Select(int.Parse).Max();
		Check(maxIndex == vCount, "export: OBJ faces only use vertices that exist");
		string dxf = Uplink.Navigation.Terrain.TerrainExport.Dxf(oneM, "Daymar", xf);
		Check(dxf.Split('\n').Count(l => l == "LINE") == oneM.Contours.Count && dxf.TrimEnd().EndsWith("EOF") && dxf.Contains("TOPO_MAJOR"), "export: DXF has every topo line, majors on their own layer");
		var (le, ln, lu) = xf.Local(new Vec3(R + 0.05, 0.2, -0.1));
		Check(Math.Abs(le - 200) < 0.01 && Math.Abs(ln + 100) < 0.01 && Math.Abs(lu - 50) < 0.2, $"export: the frame is meters east, north, up ({le:0.0}, {ln:0.0}, {lu:0.0})");
		string xyz = Uplink.Navigation.Terrain.TerrainExport.Xyz(new[] { (1.0, 2.0, 3.0) }, "Daymar", xf, "test");
		Check(xyz.EndsWith("1 2 3\n") && xyz.Split('\n').Count(l => l.StartsWith("#")) == 5, "export: XYZ is a header and one point per line");
		var anchored = new Uplink.Navigation.Terrain.GroundGrid("Daymar");
		anchored.Add(new Vec3(R, 0.1, 0.1), 1);
		anchored.Add(new Vec3(R, 0.5, 0.5), 1);
		var reloaded = Uplink.Navigation.Terrain.GroundGrid.FromFile(anchored.ToFile());
		Check(reloaded.Anchor == anchored.Anchor && reloaded.Anchor == new Vec3(R, 0.1, 0.1), "export: the body's frame is fixed at the first point and saved");
		var small = spts.Where(p => Math.Abs(p.Y) < 0.15 && Math.Abs(p.Z) < 0.15).ToList();
		var fine = Uplink.Navigation.Terrain.GroundSurface.Build(small, sO, sE, sN, sU, 5000)!;
		Check(fine.StepM <= 12, $"surface: a small area keeps 10 m detail (step {fine.StepM} m)");
		// v1.4.1: a few driven lines over a hill become one surface when asked to fill between them.
		var lines = new List<Vec3>();
		for (double ln2 = -400; ln2 <= 400; ln2 += 100)
			for (double le2 = -500; le2 <= 500; le2 += 5)
				lines.Add(new Vec3(R + Hill(le2, ln2) / 1000, le2 / 1000, ln2 / 1000));
		var unfilled = Uplink.Navigation.Terrain.GroundSurface.Build(lines, sO, sE, sN, sU, 5000, stepM: 10)!;
		var meshed = Uplink.Navigation.Terrain.GroundSurface.Build(lines, sO, sE, sN, sU, 5000, stepM: 10, fillM: 150, contourM: 5)!;
		Check(meshed.StepM == 10 && meshed.Quads > unfilled.Quads * 5, $"mesh: filling between driven lines 100 m apart closes the gaps ({unfilled.Quads} → {meshed.Quads} squares at {meshed.StepM} m)");
		int midC = (int)Math.Round((0 - meshed.East0) / meshed.StepM), midR = (int)Math.Round((50 - meshed.North0) / meshed.StepM);
		Check(meshed.Filled[midC, midR] && Math.Abs(meshed.Height[midC, midR] - Hill(0, 50)) < 4, $"mesh: a node between lines is filled near the hill's real height ({meshed.Height[midC, midR]:0.0} vs {Hill(0, 50):0.0} m)");
		Check(meshed.Interval == 5 && meshed.Points == lines.Count, "mesh: a chosen topo interval is used, and it says how many points it came from");
		int outsideR = (int)Math.Round((440 - meshed.North0) / meshed.StepM);
		Check(outsideR >= meshed.Rows || Enumerable.Range(0, meshed.Columns).All(c => double.IsNaN(meshed.Height[c, outsideR])), "mesh: nothing grows past the outermost line");
	}

	// The two looks (Co-Driver, Co-Pilot) are choices in one place, and every choice names real things.
	string[] hudKeys = { "panels", "gears", "screen", "flight", "heading", "route", "navto", "trip", "rally", "lock" };
	string[] practiceKeys = { "flight", "route", "ghost", "control" };
	foreach (var look in Uplink.Panel.AppLook.All)
	{
		Check(look.Menu.All(Uplink.Panel.AppLook.AllPages.Contains), look.Name + ": every menu item is a page");
		Check(hudKeys.All(look.HudSections.Contains) && look.HudSections.Count == hudKeys.Length, look.Name + ": Panels / HUD lists every section once");
		Check(practiceKeys.All(look.PracticeCards.Contains) && look.PracticeCards.Count == practiceKeys.Length, look.Name + ": Practice lists every card once");
	}
	Check(Uplink.Panel.AppLook.InOrder(Uplink.Panel.AppLook.CoPilot.PracticeCards, new[] { ("route", 1), ("ghost", 2), ("control", 3), ("flight", 4), ("extra", 5) }).SequenceEqual(new[] { 4, 1, 2, 3, 5 }), "Co-Pilot puts flight practice first; unnamed pieces go last");
	Check(Uplink.Panel.AppLook.CoPilot.PanelOrder(new[] { "hud", "overlay", "heading", "flighthud" }, x => x).SequenceEqual(new[] { "flighthud", "heading", "hud", "overlay" }), "Co-Pilot lists the Flight HUD and heading tape first");
	Check(Uplink.Panel.AppLook.CoDriver.PanelOrder(new[] { "hud", "flighthud" }, x => x).SequenceEqual(new[] { "hud", "flighthud" }), "Co-Driver keeps the panel order");
	Check(Uplink.Panel.AppLook.CoPilot.Word("route") == "course" && Uplink.Panel.AppLook.CoDriver.Word("route") == "route", "look words");
	Check(Uplink.Navigation.Flight.FlightPracticeRun.Delta(-3000) == "-3.0" && Uplink.Navigation.Flight.FlightPracticeRun.Delta(1200) == "+1.2" && Uplink.Navigation.Flight.FlightPracticeRun.Clock(83400) == "1:23.4", "times read like 1:23.4, splits like -3.0 / +1.2");
	// Height limits: near a ceiling the HUD warns; over it, TOO HIGH with how far and how long.
	var hl = fpCourse.Limits.FirstOrDefault(l => l.Kind == Uplink.Navigation.Flight.LimitKinds.Ceiling);
	if (hl != null)
	{
		var hlRun = new Uplink.Navigation.Flight.FlightPracticeRun();
		hlRun.Arm(fpCourse, null);
		double level = Uplink.Navigation.Vec.Length(hl.At) + hl.OffsetM / 1000.0;
		var near = Uplink.Navigation.NavMapProjection.Unproject(hl.At, 0.01, 0, level - 0.03);
		hlRun.Feed(near, fpCourse.Container, null, fpT);
		Check(hlRun.HeightWarning(fpT) is { Outside: false } w1 && w1.Text.StartsWith("CEILING"), $"30 m under the ceiling: an amber warning ({hlRun.HeightWarning(fpT)?.Text})");
		var over = Uplink.Navigation.NavMapProjection.Unproject(hl.At, 0.01, 0, level + 0.04);
		hlRun.Feed(over, fpCourse.Container, null, fpT.AddSeconds(1));
		Check(hlRun.HeightWarning(fpT.AddSeconds(3)) is { Outside: true, Text: "TOO HIGH" } w2 && Math.Abs(w2.ByM - 40) < 2 && Math.Abs(w2.Seconds - 2) < 0.01, $"40 m over: TOO HIGH, 40 m, for 2 s ({hlRun.HeightWarning(fpT.AddSeconds(3))})");
	}
	else Check(false, "the example figure-8 has a ceiling to test with");
}

Console.WriteLine("== rally card pen: smoothing and line types");
{
	var zig = new List<double>();
	for (int i = 0; i < 20; i++) { zig.Add(i * 10); zig.Add(i % 2 == 0 ? 0 : 20); }
	var sm = Uplink.Panel.RallyCards.CardItem.Smooth(zig, 2);
	double Wobble(List<double> pts) { double w = 0; for (int i = 3; i < pts.Count; i += 2) w += Math.Abs(pts[i] - pts[i - 2]); return w; }
	Check(sm.Count == zig.Count && sm[0] == zig[0] && sm[1] == zig[1] && sm[^2] == zig[^2] && sm[^1] == zig[^1], "smoothing keeps every point and both ends where they were");
	Check(Wobble(sm) < Wobble(zig) * 0.5, $"and evens out a zig-zag ({Wobble(zig):0} -> {Wobble(sm):0})");
	Check(Uplink.Panel.RallyCards.CardItem.Smooth(zig, 0).SequenceEqual(zig), "smoothing off: the line as drawn");
	var lineDeck = new Uplink.Panel.RallyCards.RallyDeck { Name = "d", Cards = { new Uplink.Panel.RallyCards.RallyCard { Items = { new Uplink.Panel.RallyCards.CardItem { Kind = "pen", Line = "dotted", Points = { 1, 2, 3, 4 } }, new Uplink.Panel.RallyCards.CardItem { Kind = "pen", Line = "wavy", Points = { 1, 2, 3, 4 } } } } } };
	Uplink.Panel.RallyCards.RallyDeckStore.Clean(lineDeck);
	Check(lineDeck.Cards[0].Items[0].Line == "dotted" && lineDeck.Cards[0].Items[1].Line == "solid", "dotted lines are kept; unknown line types become solid");
}

Console.WriteLine("== screen area: monitor size, edge buffer, focus box");
{
	var auto = Uplink.Navigation.ScreenArea.Screen(true, 100, 50, 2560, 1440, null, (1920, 1080));
	Check(auto == new Uplink.Navigation.ScreenBox(100, 50, 2560, 1440), "automatic: the game's window");
	var picked = Uplink.Navigation.ScreenArea.Screen(true, 100, 50, 2560, 1440, (3440, 1440), (1920, 1080));
	Check(picked == new Uplink.Navigation.ScreenBox(100, 50, 3440, 1440), "a picked ultrawide wins, from the game window's corner");
	Check(Uplink.Navigation.ScreenArea.Screen(false, 0, 0, 0, 0, null, (1920, 1080)) == new Uplink.Navigation.ScreenBox(0, 0, 1920, 1080), "no game, automatic: the main display");
	var area = Uplink.Navigation.ScreenArea.PanelArea(new Uplink.Navigation.ScreenBox(0, 0, 3440, 1440), 40);
	Check(area == new Uplink.Navigation.ScreenBox(40, 40, 3360, 1360), "the panel area is the screen inside the edge buffer");
	var (pl, pt) = Uplink.Navigation.ScreenArea.KeepInside(area, 3400, -20, 300, 200);
	Check(pl == 3400 - 300 && pt == 40, $"a panel off the edge is brought inside the buffer ({pl}, {pt})");
	var placedBR = Uplink.Navigation.ScreenPlacement.Place(Uplink.Navigation.ScreenAnchor.BottomRight, 10, 10, area.X, area.Y, area.W, area.H, 300, 200);
	Check(placedBR.Left == 40 + 3360 - 10 - 300 && placedBR.Top == 40 + 1360 - 10 - 200, $"bottom right, 10 px padding, measured from the buffer's inner edge ({placedBR.Left}, {placedBR.Top})");
	var focus = Uplink.Navigation.ScreenArea.Focus(new Uplink.Navigation.ScreenBox(0, 0, 2000, 1000), 50, 40);
	Check(focus == new Uplink.Navigation.ScreenBox(500, 300, 1000, 400), "the focus box: 50% × 40%, in the middle");
	var (ex, ey) = Uplink.Navigation.ScreenArea.EdgePoint(focus, 1, 0);
	var (ux, uy) = Uplink.Navigation.ScreenArea.EdgePoint(new Uplink.Navigation.ScreenBox(0, 0, 2000, 1000).Inset(16), 0, -1);
	Check(ex == 1500 && ey == 500 && ux == 1000 && uy == 16, "out-of-view markers ride the focus box's edge, or the edge buffer");
	var dz = Uplink.Navigation.ScreenArea.DefaultDebugText(3440, 1440);
	Check(dz.Right == 3440 && dz.Y == 0 && dz.W > 800 && dz.H > 400, "before the debug text is found, its usual top-right corner is kept clear (scaled to the monitor)");
}

Console.WriteLine("== flight gates on the game (outlines)");
{
	// Camera at the origin looking along +Y (pitch 0, yaw 0): a 100 m sphere 1 km ahead is a circle facing us.
	var cam = new Uplink.Contracts.Vec3(0, 0, 0);
	var ring = Uplink.Navigation.Flight.FlightGateOutline.Sphere(new Uplink.Contracts.Vec3(0, 1, 0), 100, p => p, cam, 0, 0, 0, 60, 1920, 1080);
	var centre = Uplink.Navigation.ScreenProjection.Project(cam, new Uplink.Contracts.Vec3(0, 1, 0), 0, 0, 0, 60, 1920, 1080);
	double f = Uplink.Navigation.ScreenProjection.FocalLength(60, 1920, 1080);
	var radii = ring.Where(q => q.DepthKm > 0).Select(q => Math.Sqrt((q.X - centre.X) * (q.X - centre.X) + (q.Y - centre.Y) * (q.Y - centre.Y))).ToList();
	Check(ring.Count == Uplink.Navigation.Flight.FlightGateOutline.Segments + 1 && radii.All(r => Math.Abs(r - f * 0.1) < f * 0.1 * 0.02), $"a sphere gate is drawn as a circle facing you, the sphere's size on screen ({radii.Min():0.0}-{radii.Max():0.0} px, expected {f * 0.1:0.0})");
	var behind = Uplink.Navigation.Flight.FlightGateOutline.Sphere(new Uplink.Contracts.Vec3(0, -1, 0), 100, p => p, cam, 0, 0, 0, 60, 1920, 1080);
	Check(behind.All(q => !(q.DepthKm > 0)), "a gate behind you isn't drawn");
}

Console.WriteLine("== feed check (v1.1)");
{
	static byte[] Picture(int w, int h, bool text)
	{
		var px = new byte[w * h * 4];
		var rng = new Random(7);
		for (int y = 0; y < h; y++)
			for (int x = 0; x < w; x++)
			{
				int i = (y * w + x) * 4;
				byte v = (byte)(120 + rng.Next(30)); // mid-gray terrain with a little noise
				if (text && y % 6 < 3 && x % 4 < 2 && y < h / 2) v = 240; // white glyph strokes on the dark text block
				else if (text && y < h / 2) v = 30;
				px[i] = px[i + 1] = px[i + 2] = v;
				px[i + 3] = 255;
			}
		return px;
	}
	double off = Uplink.Panel.FeedCheck.FeedDetector.EdgeScore(Picture(200, 80, false), 200, 80);
	double on = Uplink.Panel.FeedCheck.FeedDetector.EdgeScore(Picture(200, 80, true), 200, 80);
	var line = Uplink.Panel.FeedCheck.FeedDetector.Threshold(off, on);
	Check(on > off && line is { } l && off < l && l < on, $"text-like edges score higher than terrain (off {off:0.000}, on {on:0.000})");
	Check(Uplink.Panel.FeedCheck.FeedDetector.Threshold(0.05, 0.055) == null, "a feed where on and off look alike is too poor to check");
	var (showing, streak) = Uplink.Panel.FeedCheck.FeedDetector.Step(false, 0, true);
	Check(!showing && streak == 1, "one sample alone doesn't flag a driver");
	(showing, streak) = Uplink.Panel.FeedCheck.FeedDetector.Step(showing, streak, true);
	Check(showing && streak == 0, "two in a row do");
}

Console.WriteLine("== team rules (v1.1)");
{
	var (bad1, tp1) = Uplink.Protocol.TeamRules.Clean(new Uplink.Protocol.TeamRules { Roles = [new Uplink.Protocol.TeamRole { Name = "Navigator", Count = 1, MayDrive = false }] });
	Check(bad1 == null && tp1!.Contains("drive"), "a team event needs a role that may drive");
	var (bad2, tp2) = Uplink.Protocol.TeamRules.Clean(new Uplink.Protocol.TeamRules { MaxMembers = 2, Roles = [new Uplink.Protocol.TeamRole { Name = "Driver", Count = 2, MayDrive = true }, new Uplink.Protocol.TeamRole { Name = "Engineer", Count = 1 }] });
	Check(bad2 == null && tp2!.Contains("more than"), "roles can't need more people than the largest team");
	var (rules, _) = Uplink.Protocol.TeamRules.Clean(new Uplink.Protocol.TeamRules { MinMembers = 2, MaxMembers = 3, Classes = ["Ground", "ground", " "], Roles = [new Uplink.Protocol.TeamRole { Name = " Driver ", Count = 1, MayDrive = true }, new Uplink.Protocol.TeamRole { Name = "Support", Count = 0 }] });
	Check(rules != null && rules.Classes.Count == 1 && rules.Roles[0].Name == "Driver", "rules are cleaned (names trimmed, classes de-duplicated)");
	var seatA = new Uplink.Protocol.TeamSeat { Uuid = "a", Role = "Driver" };
	var seatB = new Uplink.Protocol.TeamSeat { Uuid = "b", Role = "Support" };
	Check(rules!.Check([seatA, seatB], "Ground") == null, "a seating that meets the rules is accepted");
	Check(rules.Check([seatB, new Uplink.Protocol.TeamSeat { Uuid = "c", Role = "Support" }], "Ground") is { } need && need.Contains("Driver"), "a missing required role is refused");
	Check(rules.Check([seatA, seatB], "Air") != null && rules.Check([seatA], "Ground") != null && rules.Check([seatA, seatA], "Ground") != null, "wrong class, too few members, or someone seated twice are refused");
	Check(Uplink.Protocol.TeamKeys.Normalise("tm-7kq4 m2xf") == "7KQ4M2XF" && Uplink.Protocol.TeamKeys.Normalise("TM-0000-1111") == null, "team keys read like party keys (no 0/1/O/I/L)");
	var teamRun = new Uplink.Protocol.RacerRun { EventName = "Team Trial", TeamName = "Dust Devils", DriverName = "Mate", State = "Racing", StartUtc = DateTime.UtcNow.AddSeconds(-30), Phase = "Running", GateCount = 2 };
	var teamView = Uplink.Panel.RacePanel.For(teamRun, DateTime.UtcNow, DateTime.MinValue);
	Check(teamView?.Top.Contains("Dust Devils") == true && teamView.Top.Contains("Mate driving"), $"the race panel names the team and who is driving ({teamView?.Top})");
}

Console.WriteLine("== connecting to the server (v1.1)");
{
	Check(Uplink.Panel.ConnectPolicy.AtStartup(modeUsesServer: false, hasLogin: true, hasStaffKey: true), "staff with a saved key connect at startup on a Navigate / Race-the-clock install");
	Check(Uplink.Panel.ConnectPolicy.AtStartup(true, true, false), "a racer in Race or Lobby mode connects at startup");
	Check(!Uplink.Panel.ConnectPolicy.AtStartup(false, true, false), "a racer on a solo mode with no staff key stays offline (nothing leaves the PC)");
	Check(Uplink.Panel.ConnectPolicy.AtStartup(false, true, false, inParty: true), "a racer who was in a party connects at startup in Navigate or Practice (the party keeps working)");
	Check(!Uplink.Panel.ConnectPolicy.AtStartup(false, false, false, inParty: true), "but not without a login");
	Check(!Uplink.Panel.ConnectPolicy.AtStartup(true, false, true), "no login: nothing to connect with");
	Check(Uplink.Panel.ConnectPolicy.ForRaceControl(hasLogin: true, connected: false), "Race Control connects by itself whenever the link is down");
	Check(!Uplink.Panel.ConnectPolicy.ForRaceControl(true, true) && !Uplink.Panel.ConnectPolicy.ForRaceControl(false, false), "but not when already connected, or with no login");
	var blocked = Uplink.Panel.ConnectPolicy.LiveLink(8883, portOpen: false, connected: false, rejected: false);
	var refused = Uplink.Panel.ConnectPolicy.LiveLink(8883, true, false, rejected: true);
	var up = Uplink.Panel.ConnectPolicy.LiveLink(8883, true, true, false);
	Check(!blocked.Ok && blocked.Text.Contains("can't reach the port") && !refused.Ok && refused.Text.Contains("refused this login") && up.Ok,
		"Check Server Uplink tells a blocked port from a refused login");
	Check(Uplink.Panel.ConnectPolicy.LinkLine("Interstellar", true, false, false) == "Connected to Interstellar Core", "the app says \"Connected to Interstellar Core\" - no address or port");
	Check(!Uplink.Panel.ConnectPolicy.LinkLine("Interstellar", false, false, true).Contains(":8883") && Uplink.Panel.ConnectPolicy.CoreName("Interstellar Core") == "Interstellar Core"
		&& Uplink.Panel.ConnectPolicy.LinkLine(null, false, true, false) == "Connecting to the server…", "the address stays out of every status line");
}

Console.WriteLine("== driver lists from files");
{
	var txt = Uplink.Panel.DriverList.Parse("Kade Ryder\r\n\r\n  Wren Vale \n# comment\nNova");
	Check(txt.SequenceEqual(new[] { "Kade Ryder", "Wren Vale", "Nova" }), "a .txt: one name per line, blanks and # lines skipped");
	var csv = Uplink.Panel.DriverList.Parse("Team,RSI handle,Discord\nAlpha,KadeR,kade#1\nBeta,\"Wren, V\",wren#2");
	Check(csv.SequenceEqual(new[] { "KadeR", "Wren, V" }), $"a .csv: the RSI handle column, quotes kept together ({string.Join("|", csv)})");
	var plain = Uplink.Panel.DriverList.Parse("Kade,1\nWren,2");
	Check(plain.SequenceEqual(new[] { "Kade", "Wren" }), "a .csv with no header: the first column");
	var tabs = Uplink.Panel.DriverList.Parse("Driver\tCar\nMia\tCyclone");
	Check(tabs.SequenceEqual(new[] { "Mia" }), "tab-separated works too");
}

Console.WriteLine("== updating Co-Driver from the server");
{
	var offered = Uplink.Panel.AppVersionInfo.Parse("\uFEFF{\"version\":\"0.5.2\",\"build\":214,\"commit\":\"abc1234\",\"url\":\"/download/Co-Driver-win-x64.zip\",\"sha256\":\"AB12\",\"size\":5}");
	var myBuild = Uplink.Panel.AppVersionInfo.Parse("{\n  \"version\": \"0.5.1\",\n  \"build\": 209,\n  \"commit\": \"5b5a6a7\",\n  \"builtUtc\": \"2026-12-15T05:10:00Z\"\n}");
	Check(offered?.Build == 214 && offered.Sha256 == "AB12" && myBuild?.Version == "0.5.1", "the server's offer and the app's own version.json both read (even with a BOM or spaces)");
	Check(offered!.IsNewerThan(myBuild!) && !myBuild.IsNewerThan(offered) && !offered.IsNewerThan(offered), "the higher build number is newer");
	Check(offered.IsNewerThan(new Uplink.Panel.AppVersionInfo()), "a development build (no version.json) is offered any release");
	Check(offered.Label == "v0.5.2 (build 214)" && new Uplink.Panel.AppVersionInfo().Label == "development build", "versions read nicely");
	var script = Uplink.Panel.AppUpdate.Script(4242, @"D:\Star Citizen\Co-Driver\.update\new\Co-Driver", @"D:\Star Citizen\Co-Driver", @"D:\Star Citizen\Co-Driver\Co-Driver.exe", @"D:\Star Citizen\Co-Driver\.update");
	Check(script.Contains(@"if exist ""D:\Star Citizen\Co-Driver\.update\new\Co-Driver\plugins"" if exist ""D:\Star Citizen\Co-Driver\plugins"" rmdir /S /Q ""D:\Star Citizen\Co-Driver\plugins""")
		&& script.IndexOf("rmdir /S /Q", StringComparison.Ordinal) < script.IndexOf("robocopy", StringComparison.Ordinal),
		"v2.0: an update replaces the shipped plugins folder whole (only when the download has one), before copying");
	Check(script.Contains("PID eq 4242") && script.Contains(@"robocopy ""D:\Star Citizen\Co-Driver\.update\new\Co-Driver"" ""D:\Star Citizen\Co-Driver"" /E"), "the script waits for Co-Driver to close, then copies the new files in (paths with spaces quoted)");
	Check(new[] { "panel-settings.json", "nav-points.json", "party-local.json", "start-mode.json" }.All(f => script.Contains("\"" + f + "\"")) && script.Contains(@"/XD ""D:\Star Citizen\Co-Driver\routes"" ""D:\Star Citizen\Co-Driver\runs"""),
		"the racer's own settings, places, routes and runs are never overwritten");
	Check(script.Contains(@"start """" ""D:\Star Citizen\Co-Driver\Co-Driver.exe""") && !script.Contains("timeout "), "then starts Co-Driver again (no 'timeout', which fails without a console)");
	Check(script.Contains("if %tries% geq 20 goto closed"), "it waits 20 seconds at most for Co-Driver to close");
	Check(script.Contains(@"StartsWith('D:\Star Citizen\Co-Driver\', ") && script.Contains("Stop-Process -Force"), "then ends any Co-Driver still running from this folder (a leftover window holds the files) - never one installed elsewhere");
	Check(script.Contains(@"/XF ") && script.Contains(@"""version.json"" /XD") && script.IndexOf("copy /y") > script.IndexOf(":copied"), "version.json goes in last, only after every other file - a half-done update keeps the old version number");
	Check(script.Split("robocopy ").Length - 1 == 2 && script.Contains("update-failed.txt"), "a file still held gets a second try; if that fails too, update-failed.txt says so");
	Check(script.Contains("ie4uinit.exe -show"), "Windows' icon cache is refreshed, so shortcuts show the new icon");
	Check(new[] { "game-telemetry.json", "storage-folders.json" }.All(f => script.Contains("\"" + f + "\"")) && script.Contains(@"""D:\Star Citizen\Co-Driver\flight-courses"""), "newer settings files and folders (telemetry, flight courses, terrain) are never overwritten either");
}

Console.WriteLine("== the racer's own Co-Driver folder (v1.4.1)");
{
	string udRoot = Path.Combine(Path.GetTempPath(), "cd-userdata-" + Guid.NewGuid().ToString("N"));
	string appDir = Path.Combine(udRoot, "Co-Driver"), homeDir = Path.Combine(udRoot, "home");
	Directory.CreateDirectory(Path.Combine(appDir, "routes"));
	File.WriteAllText(Path.Combine(appDir, "panel-settings.json"), "{\"login\":\"old\"}");
	File.WriteAllText(Path.Combine(appDir, "game-telemetry.json"), "{}");
	File.WriteAllText(Path.Combine(appDir, "race-control.key"), "k");
	File.WriteAllText(Path.Combine(appDir, "routes", "loop.json"), "{}");
	File.WriteAllText(Path.Combine(appDir, "Co-Driver.dll"), "program");
	string? note = Uplink.Contracts.UserData.MoveIn(appDir, homeDir);
	Check(note != null && File.Exists(Path.Combine(homeDir, "panel-settings.json")) && File.Exists(Path.Combine(homeDir, "game-telemetry.json")) && File.Exists(Path.Combine(homeDir, "race-control.key")) && File.Exists(Path.Combine(homeDir, "routes", "loop.json")),
		"the first start copies settings, login, telemetry passphrase, key and routes from beside the program");
	Check(!File.Exists(Path.Combine(homeDir, "Co-Driver.dll")) && File.Exists(Path.Combine(appDir, "panel-settings.json")), "program files stay where they are, and the originals are left");
	File.WriteAllText(Path.Combine(homeDir, "panel-settings.json"), "{\"login\":\"mine\"}");
	Check(Uplink.Contracts.UserData.MoveIn(appDir, homeDir) == null && File.ReadAllText(Path.Combine(homeDir, "panel-settings.json")).Contains("mine"), "it happens once: a later start (or a fresh install elsewhere) never overwrites the racer's folder");
	string other = Path.Combine(udRoot, "Co-Driver-old");
	Directory.CreateDirectory(Path.Combine(other, "routes"));
	File.WriteAllText(Path.Combine(other, "panel-settings.json"), "{\"login\":\"older\"}");
	File.WriteAllText(Path.Combine(other, "routes", "loop.json"), "older");
	File.WriteAllText(Path.Combine(other, "routes", "stage.json"), "{}");
	var brought = Uplink.Contracts.UserData.Copy(other, homeDir, replaceSettings: true);
	Check(File.ReadAllText(Path.Combine(homeDir, "panel-settings.json")).Contains("older") && File.ReadAllText(Path.Combine(homeDir, "routes", "loop.json")) == "{}" && File.Exists(Path.Combine(homeDir, "routes", "stage.json")),
		"Bring in from another folder: its settings and login replace these; its routes are added, none here replaced");
	try { Directory.Delete(udRoot, true); } catch (IOException) { }
}

Console.WriteLine("== 3D mesh: feature lines and shaping (v1.5.4)");
{
	// A flat frame (east, north, up in km). Valley floors at 0 m along north = -300 m and +300 m; a ridge 100 m high
	// marked only at its two ends (east -500 m and +500 m, north 0). The middle of the ridge is 500 m from either mark.
	var flO = new Uplink.Contracts.Vec3(0, 0, 0);
	var flE = new Uplink.Contracts.Vec3(1, 0, 0); var flN = new Uplink.Contracts.Vec3(0, 1, 0); var flU = new Uplink.Contracts.Vec3(0, 0, 1);
	Uplink.Contracts.Vec3 FlM(double e, double n, double z) => new Uplink.Contracts.Vec3(e / 1000, n / 1000, z / 1000);
	var flValley = new List<Uplink.Contracts.Vec3>();
	for (double e = -500; e <= 500; e += 20) { flValley.Add(FlM(e, -300, 0)); flValley.Add(FlM(e, 300, 0)); }
	var flRidgeEnds = new[] { FlM(-500, 0, 100), FlM(500, 0, 100) };
	var flPts = flValley.Concat(flRidgeEnds).ToList();
	double FlMid(Uplink.Navigation.Terrain.GroundSurface flSf)
	{
		int c = (int)Math.Round((0 - flSf.East0) / flSf.StepM), r = (int)Math.Round((0 - flSf.North0) / flSf.StepM);
		return flSf.Height[c, r];
	}
	var flPlain = Uplink.Navigation.Terrain.GroundSurface.Build(flPts, flO, flE, flN, flU, 5000, 20, stepM: 20, fillM: 600)!;
	var flWithRidge = Uplink.Navigation.Terrain.GroundSurface.Build(flPts, flO, flE, flN, flU, 5000, 20, stepM: 20, fillM: 600, lines: new[] { flRidgeEnds })!;
	double flPlainMid = FlMid(flPlain), flRidgeMid = FlMid(flWithRidge);
	Check(double.IsNaN(flPlainMid) || flPlainMid < 50, $"without a ridge line, the ridge's middle sags toward the valleys ({flPlainMid:0} m)");
	Check(Math.Abs(flRidgeMid - 100) < 1, $"with the ridge as a feature line, its middle stays on the ridge ({flRidgeMid:0.0} m)");
	// Halfway down the slope (north 150 m) is between the ridge (100 m) and the flValley (0 m).
	int flSc = (int)Math.Round((0 - flWithRidge.East0) / flWithRidge.StepM), flSr = (int)Math.Round((150 - flWithRidge.North0) / flWithRidge.StepM);
	Check(flWithRidge.Height[flSc, flSr] is > 20 and < 80, $"the slope between the ridge line and the valley is filled in between ({flWithRidge.Height[flSc, flSr]:0} m)");
	// Measured ground and the line never move with the sliders.
	var flSmooth = Uplink.Navigation.Terrain.GroundSurface.Build(flPts, flO, flE, flN, flU, 5000, 20, stepM: 20, fillM: 600, lines: new[] { flRidgeEnds },
		shaping: new Uplink.Navigation.Terrain.MeshShaping { Power = 1, SmoothPasses = 5, SidesNeeded = 2 })!;
	int flVc = (int)Math.Round((0 - flSmooth.East0) / flSmooth.StepM), flVr = (int)Math.Round((-300 - flSmooth.North0) / flSmooth.StepM);
	Check(Math.Abs(FlMid(flSmooth) - 100) < 1 && Math.Abs(flSmooth.Height[flVc, flVr]) < 0.5, "smoothing and a soft fill leave the ridge line and the measured valley where they are");
	var flLoose = Uplink.Navigation.Terrain.GroundSurface.Build(flPts, flO, flE, flN, flU, 5000, 20, stepM: 20, fillM: 600, lines: new[] { flRidgeEnds }, shaping: new Uplink.Navigation.Terrain.MeshShaping { Follow = 0 })!;
	Check(Math.Abs(FlMid(flLoose) - 100) < 1, "the ridge line still sets its own nodes when the mesh barely follows it");
	Check(new Uplink.Navigation.Terrain.MeshShaping { Follow = 9, Power = 0, SidesNeeded = 7, SmoothPasses = -1 }.Clamped() is { Follow: 1, Power: 1, SidesNeeded: 4, SmoothPasses: 0 }, "slider values are kept in their ranges");
}

Console.WriteLine("== terrain marks: codes and features (v1.5.4)");
{
	string tBody = "test-body-" + Guid.NewGuid().ToString("N")[..6];
	var tm1 = Uplink.Panel.TerrainMarks.Add(new Uplink.Panel.TerrainMark { Body = tBody, Name = "Rock", Kind = Uplink.Panel.TerrainMarkKinds.Point, X = 1, Y = 0, Z = 0 });
	var tm2 = Uplink.Panel.TerrainMarks.Add(new Uplink.Panel.TerrainMark { Body = tBody, Name = "Rock", Kind = Uplink.Panel.TerrainMarkKinds.Point, X = 1.001, Y = 0, Z = 0 });
	var tm3 = Uplink.Panel.TerrainMarks.Add(new Uplink.Panel.TerrainMark { Body = tBody, Name = "", Kind = Uplink.Panel.TerrainMarkKinds.Peak, X = 1.002, Y = 0, Z = 0 });
	Check(tm1.Code.StartsWith("P-") && tm2.Code.StartsWith("P-") && tm1.Code != tm2.Code && tm3.Code.StartsWith("K-"), $"marks with the same name get different codes ({tm1.Code}, {tm2.Code}, peak {tm3.Code})");
	Check(tm1.Label(true, true) == "Rock  " + tm1.Code && tm1.Label(false, true) == tm1.Code && tm1.Label(true, false) == "Rock" && tm1.Label(false, false) == "" && tm3.Label(true, false) == "Peak",
		"a mark's label follows the Names and Codes switches");
	var tf = Uplink.Panel.TerrainFeatures.Create(tBody, Uplink.Panel.TerrainFeatureKinds.Ridge, " North ridge ");
	var tf2 = Uplink.Panel.TerrainFeatures.Create(tBody, Uplink.Panel.TerrainFeatureKinds.Ridge, "");
	Check(tf.Code.StartsWith("R-") && tf2.Code.StartsWith("R-") && tf.Code != tf2.Code && tf.Name == "North ridge", $"features get their own codes ({tf.Code}, {tf2.Code})");
	Uplink.Panel.TerrainFeatures.Append(tf.Id, tm1.Id); Uplink.Panel.TerrainFeatures.Append(tf.Id, tm3.Id); Uplink.Panel.TerrainFeatures.Append(tf.Id, tm1.Id);
	Check(Uplink.Panel.TerrainFeatures.MarksOf(Uplink.Panel.TerrainFeatures.Find(tf.Id)!).Select(k => k.Id).SequenceEqual(new[] { tm1.Id, tm3.Id }), "marks join a feature in order, each once");
	Uplink.Panel.TerrainMarks.Remove(tm3.Id);
	Check(Uplink.Panel.TerrainFeatures.Find(tf.Id)!.Marks.SequenceEqual(new[] { tm1.Id }), "a deleted mark leaves its features");
	Check(Uplink.Panel.TerrainFeatureKinds.GuidesMesh("ridge") && Uplink.Panel.TerrainFeatureKinds.GuidesMesh("draw") && !Uplink.Panel.TerrainFeatureKinds.GuidesMesh("outpost") && !Uplink.Panel.TerrainFeatureKinds.GuidesMesh("peak"),
		"ridges, valleys, draws, spurs and cliffs guide the mesh; outposts and peaks don't");
	Uplink.Panel.TerrainFeatures.Remove(tf.Id); Uplink.Panel.TerrainFeatures.Remove(tf2.Id);
	Uplink.Panel.TerrainMarks.Remove(tm1.Id); Uplink.Panel.TerrainMarks.Remove(tm2.Id);
	Check(!Uplink.Panel.TerrainMarks.On(tBody).Any() && !Uplink.Panel.TerrainFeatures.On(tBody).Any(), "test marks and features cleaned up");
}

Console.WriteLine("== new route from points (v1.5.4)");
{
	RouteLayer npPa = new RouteLayer { Name = "Loop A", Container = "OOC_Stanton_2b_Daymar", ForMapName = "Daymar" };
	RoutePoint npA1 = new RoutePoint { Id = npPa.NewPointId(), Name = "Gate", Icon = "checkpoint", Colour = "#FF7700", Note = "tight left", Group = "g1", Locked = true, X = 1, Y = 2, Z = 3 };
	npPa.Points.Add(npA1);
	RoutePoint npA2 = new RoutePoint { Id = npPa.NewPointId(), Name = "Rocks", Icon = "rocks", AttachedTo = npA1.Id, X = 1.01, Y = 2, Z = 3 };
	npPa.Points.Add(npA2);
	RoutePoint npA3 = new RoutePoint { Id = npPa.NewPointId(), Name = "Far", X = 1.2, Y = 2, Z = 3 };
	npPa.Points.Add(npA3);
	RouteLayer npPb = new RouteLayer { Name = "Loop B", Container = "OOC_Stanton_2b_Daymar" };
	RoutePoint npB1 = new RoutePoint { Id = npPb.NewPointId(), Name = "Crest", Icon = "crest", X = 2, Y = 2, Z = 3 };
	npPb.Points.Add(npB1);
	RouteLayer npPc = new RouteLayer { Name = "Elsewhere", Container = "OOC_Stanton_4a_Calliope" };
	RoutePoint npC1 = new RoutePoint { Id = npPc.NewPointId(), Name = "Nope", X = 9, Y = 9, Z = 9 };
	npPc.Points.Add(npC1);
	var npPicks = new List<RoutePicks.Pick> { new(npPb, npB1), new(npPa, npA1), new(npPa, npA2), new(npPc, npC1), new(npPa, npA1) };
	var npMade = RoutePicks.Build("  Mixed  ", npPicks);
	Check(npMade.Added == 3 && npMade.OtherBody == 1 && npMade.Made.Points.Select(p => p.Name).SequenceEqual(new[] { "Crest", "Gate", "Rocks" }) && npMade.Made.Container == "OOC_Stanton_2b_Daymar" && npMade.Made.Name == "Mixed",
		$"points from two routes on one moon, in the order picked; another moon's point and a repeat left out ({npMade.Added} added, {npMade.OtherBody} elsewhere)");
	RoutePoint npGate = npMade.Made.Points[1], npRocks = npMade.Made.Points[2];
	Check(npGate.Note == "tight left" && npGate.Icon == "checkpoint" && npGate.Colour == "#FF7700" && npGate.Group == "g1" && npGate.Locked && npGate.X == 1 && npMade.Made.Points.Select(p => p.Id).Distinct().Count() == 3,
		"each point keeps its note, icon, color, group, lock and place, with a new id");
	Check(npRocks.AttachedTo == npGate.Id, "an attached hazard stays attached to its copied point");
	var npAlone = RoutePicks.Build("Just rocks", new List<RoutePicks.Pick> { new(npPa, npA2) });
	Check(npAlone.Made.Points[0].AttachedTo == "", "a hazard picked without its point isn't attached to anything");
	Check(ReferenceEquals(npPa.Points[1], npA2) && npA2.AttachedTo == npA1.Id && npPa.Points.Count == 3, "the routes picked from aren't changed");
}

Console.WriteLine("== place icons (v2.0.1)");
{
	string? P(string t) => Uplink.Navigation.RouteIcons.ForPlaceType(t);
	Check(P("Outpost") == "place-outpost" && P("Security Outpost") == "place-security" && P("Derelict Outpost") == "place-derelict" && P("Colonial Outpost") == "place-settlement",
		"outposts get the outpost icon; security, derelict and colonial outposts get their own");
	Check(P("Underground Facility") == "place-facility" && P("Onyx Facility") == "place-facility" && P("Forward Operating Base") == "place-fort" && P("Fort Kirk") == "place-fort" && P("Colonial Bunker") == "place-bunker",
		"facilities, forts and forward operating bases, and bunkers get their icons");
	Check(P("Wreck") == "place-wreck" && P("Cave") == "place-cave" && P("AsteroidBase") == "place-station" && P("Comm Array") == "place-comm" && P("Landing Zone") == "place-landing"
		&& P("RestStop") == "place-reststop" && P("Distribution Center") == "place-depot" && P("Racetrack (Community)") == "place-racetrack" && P("Jump Point") == "place-jump",
		"wrecks, caves, stations, comm arrays, landing zones, rest stops, depots, racetracks and jump points get their icons");
	Check(P("") == null && P("Waypoint") == null && P("Unknown") == null, "no type, a waypoint or an unknown type gets no place icon (the route's own icon stays)");
	Check(Uplink.Navigation.RouteIcons.All.Where(i => i.Group == Uplink.Navigation.RouteIcons.Places).All(i => i.Id.StartsWith("place-")) && Uplink.Navigation.RouteIcons.Groups.Contains(Uplink.Navigation.RouteIcons.Places)
		&& new[] { "place-outpost", "place-facility", "place-fort", "place-security", "place-cave", "place-wreck" }.All(id => Uplink.Navigation.RouteIcons.Find(id).Id == id), "the Places icons are in their own group");
	var placeRoute = Uplink.Navigation.RouteCsv.Read("Name,X,Y,Z,Type\nKirk's Fort,1,2,3,Fort\nOld Hab,4,5,6,Derelict Outpost\nTurn,7,8,9,\n", out _, out _) ?? new();
	Check(placeRoute.Count == 3 && placeRoute[0].Icon == "place-fort" && placeRoute[1].Icon == "place-derelict" && placeRoute[2].Icon == null,
		"a spreadsheet with a Type column gives each place its icon");
}

Console.WriteLine("== Uplink for Linux: the update scripts (v2.0)");
if (OperatingSystem.IsLinux())
{
	string lx = Path.Combine(Path.GetTempPath(), "uplink-linux-update-" + Guid.NewGuid().ToString("N")[..8]);
	string lxApp = Path.Combine(lx, "app with 'quote"), lxNew = Path.Combine(lx, "staging", "new"), lxStage = Path.Combine(lx, "staging");
	Directory.CreateDirectory(Path.Combine(lxApp, "plugins", "old"));
	File.WriteAllText(Path.Combine(lxApp, "plugins", "old", "stale.dll"), "old");
	File.WriteAllText(Path.Combine(lxApp, "keep.txt"), "kept");
	Directory.CreateDirectory(Path.Combine(lxNew, "plugins", "codriver"));
	File.WriteAllText(Path.Combine(lxNew, "plugins", "codriver", "plugin.json"), "{}");
	// The "program" just records that it was started.
	File.WriteAllText(Path.Combine(lxNew, "Uplink"), "#!/bin/sh\necho started > \"$(dirname \"$0\")/started.txt\"\n");
	string lxScript = Uplink.Panel.AppUpdate.LinuxFolderScript(999999, lxNew, lxApp, lxStage);
	var lxRun = System.Diagnostics.Process.Start("/bin/sh", new[] { "-c", lxScript })!;
	lxRun.WaitForExit(20000);
	for (int i = 0; i < 50 && !File.Exists(Path.Combine(lxApp, "started.txt")); i++) Thread.Sleep(100);
	Check(File.Exists(Path.Combine(lxApp, "plugins", "codriver", "plugin.json")) && !File.Exists(Path.Combine(lxApp, "plugins", "old", "stale.dll")), "Linux folder update: the shipped plugins are replaced whole");
	Check(File.ReadAllText(Path.Combine(lxApp, "keep.txt")) == "kept", "Linux folder update: other files in the folder stay");
	Check(File.Exists(Path.Combine(lxApp, "started.txt")) && !Directory.Exists(lxStage), "Linux folder update: Uplink is started again (even from a folder with a quote in its name) and the download is tidied away");
	string lxImage = Path.Combine(lx, "Interstellar Uplink.AppImage"), lxNewImage = Path.Combine(lx, "img.update", "Uplink.AppImage");
	Directory.CreateDirectory(Path.GetDirectoryName(lxNewImage)!);
	File.WriteAllText(lxImage, "#!/bin/sh\necho old\n");
	File.WriteAllText(lxNewImage, "#!/bin/sh\necho started > \"$(dirname \"$0\")/image-started.txt\"\n");
	File.SetUnixFileMode(lxNewImage, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
	var lxRun2 = System.Diagnostics.Process.Start("/bin/sh", new[] { "-c", Uplink.Panel.AppUpdate.LinuxImageScript(999999, lxNewImage, lxImage, Path.GetDirectoryName(lxNewImage)!) })!;
	lxRun2.WaitForExit(20000);
	for (int i = 0; i < 50 && !File.Exists(Path.Combine(lx, "image-started.txt")); i++) Thread.Sleep(100);
	Check(File.ReadAllText(lxImage).Contains("image-started") && File.Exists(Path.Combine(lx, "image-started.txt")), "Linux AppImage update: the new AppImage takes the old one's place and is started");
	Directory.Delete(lx, recursive: true);
}

Console.WriteLine("== panels switch by vehicle (v2.0 step 4)");
{
	DateTime vt0 = new DateTime(2026, 12, 26, 12, 0, 0, DateTimeKind.Utc);
	Uplink.Telemetry.TelemetrySnapshot VSnap(DateTime at, Uplink.Telemetry.TelemetryLocomotion loco, Uplink.Telemetry.TelemetryVehicleType? type) =>
		new(at, 1, 0, Uplink.Telemetry.TelemetryGameState.InGame, false, "", true, loco, loco == Uplink.Telemetry.TelemetryLocomotion.Seated, "", Array.Empty<string>(),
			type is { } t ? new Uplink.Telemetry.TelemetryVehicle("Ursa", "RSI_Ursa", "RSI", t, 0, 0, 0, 0, 0, false, 1) : null);
	var vf = new Uplink.Panel.PanelFit();
	Check(vf.Fits(Uplink.Panel.PanelUse.Ground, Uplink.Panel.AppFlavour.Driver) && !vf.Fits(Uplink.Panel.PanelUse.Flight, Uplink.Panel.AppFlavour.Driver), "no telemetry, Co-Driver in front: ground panels show, flight panels don't");
	Check(vf.Fits(Uplink.Panel.PanelUse.Flight, Uplink.Panel.AppFlavour.Pilot) && !vf.Fits(Uplink.Panel.PanelUse.Ground, Uplink.Panel.AppFlavour.Pilot), "no telemetry, Co-Pilot in front: flight panels show, ground panels don't");
	Check(vf.Fits(Uplink.Panel.PanelUse.Any, Uplink.Panel.AppFlavour.Pilot) && vf.Fits(Uplink.Panel.PanelUse.Vehicle, Uplink.Panel.AppFlavour.Pilot), "Always and Any Vehicle panels show when nothing is known");
	var ship = VSnap(vt0, Uplink.Telemetry.TelemetryLocomotion.Seated, Uplink.Telemetry.TelemetryVehicleType.Spaceship);
	Check(!vf.Observe(ship, vt0) && !vf.Observe(ship with { ReceivedUtc = vt0.AddSeconds(1) }, vt0.AddSeconds(1)), "sitting in a ship doesn't switch at once (it must hold for a moment)");
	Check(vf.Observe(ship with { ReceivedUtc = vt0.AddSeconds(1.6) }, vt0.AddSeconds(1.6)) && vf.Fits(Uplink.Panel.PanelUse.Flight, Uplink.Panel.AppFlavour.Driver) && !vf.Fits(Uplink.Panel.PanelUse.Ground, Uplink.Panel.AppFlavour.Driver),
		"after holding, a ship brings flight panels even with Co-Driver in front");
	var foot = VSnap(vt0.AddSeconds(10), Uplink.Telemetry.TelemetryLocomotion.OnFoot, null);
	vf.Observe(foot, vt0.AddSeconds(10)); vf.Observe(foot with { ReceivedUtc = vt0.AddSeconds(12) }, vt0.AddSeconds(12));
	Check(vf.OnFoot && vf.Fits(Uplink.Panel.PanelUse.Flight, Uplink.Panel.AppFlavour.Driver) && !vf.Fits(Uplink.Panel.PanelUse.Vehicle, Uplink.Panel.AppFlavour.Driver), "on foot: the last ship's flight panels stay, the vehicle-only panels go");
	var rover = VSnap(vt0.AddSeconds(20), Uplink.Telemetry.TelemetryLocomotion.Seated, Uplink.Telemetry.TelemetryVehicleType.Ground);
	vf.Observe(rover, vt0.AddSeconds(20)); vf.Observe(rover with { ReceivedUtc = vt0.AddSeconds(22) }, vt0.AddSeconds(22));
	Check(vf.Seated == Uplink.Panel.PanelFit.Kind.Ground && !vf.OnFoot && vf.Fits(Uplink.Panel.PanelUse.Ground, Uplink.Panel.AppFlavour.Pilot), "a rover brings ground panels back, even with Co-Pilot in front");
	var hover = VSnap(vt0.AddSeconds(30), Uplink.Telemetry.TelemetryLocomotion.Seated, Uplink.Telemetry.TelemetryVehicleType.Gravlev);
	Check(Uplink.Panel.PanelFit.Read(hover, vt0.AddSeconds(30)).Seated == Uplink.Panel.PanelFit.Kind.Ground, "a hover bike (gravlev) counts as ground");
	Check(Uplink.Panel.PanelFit.Read(ship, vt0.AddSeconds(30)) == (null, null), "telemetry older than a few seconds says nothing");
	vf.Observe(ship with { ReceivedUtc = vt0.AddSeconds(40) }, vt0.AddSeconds(40));
	vf.Observe(rover with { ReceivedUtc = vt0.AddSeconds(41) }, vt0.AddSeconds(41));
	Check(!vf.Observe(rover with { ReceivedUtc = vt0.AddSeconds(42) }, vt0.AddSeconds(42)) && vf.Seated == Uplink.Panel.PanelFit.Kind.Ground, "a brief flick to another vehicle doesn't switch the panels");
	Check(Uplink.Panel.PanelFit.DefaultUse("routebar") == Uplink.Panel.PanelUse.Any && Uplink.Panel.PanelFit.DefaultUse("racepanel") == Uplink.Panel.PanelUse.Any && Uplink.Panel.PanelFit.DefaultUse("navmap") == Uplink.Panel.PanelUse.Any,
		"the race panel, route bar and Nav Map show always");
	Check(Uplink.Panel.PanelFit.DefaultUse("rallycards") == Uplink.Panel.PanelUse.Ground && Uplink.Panel.PanelFit.DefaultUse("flighthud") == Uplink.Panel.PanelUse.Flight && Uplink.Panel.PanelFit.DefaultUse("tele-fuel") == Uplink.Panel.PanelUse.Vehicle,
		"Rally Cards are ground, the Flight HUD is flight, Fuel is any vehicle");
}

Console.WriteLine("== plugin kit: manifests and signatures (v2.0)");
{
	string pkDir = Path.Combine(Path.GetTempPath(), "uplink-plugin-check-" + Guid.NewGuid().ToString("N")[..8]);
	Directory.CreateDirectory(Path.Combine(pkDir, "lib"));
	var pkManifest = new Uplink.Contracts.Plugins.PluginManifest { Id = "sample", Name = "Sample", Version = "1.0.0", Api = 1, Assembly = "Uplink.Sample.dll", Entry = "Uplink.Sample.SamplePlugin", Publisher = "Interstellar eSports" };
	File.WriteAllText(Path.Combine(pkDir, "plugin.json"), pkManifest.ToJson());
	File.WriteAllBytes(Path.Combine(pkDir, "Uplink.Sample.dll"), new byte[] { 1, 2, 3 });
	File.WriteAllText(Path.Combine(pkDir, "lib", "data.txt"), "hello");
	Check(Uplink.Contracts.Plugins.PluginManifest.Read(File.ReadAllText(Path.Combine(pkDir, "plugin.json")), out string? pkProblem) is { Id: "sample", PanelPrefix: "tele-sample-" } && pkProblem == null, "a plugin.json reads back, and its panels must start with tele-<id>-");
	Check(Uplink.Contracts.Plugins.PluginManifest.Read((pkManifest with { Api = 99 }).ToJson(), out string? pkNewer) == null && pkNewer!.Contains("newer Uplink"), $"a plugin built for a newer kit is refused ({pkNewer})");
	Check(Uplink.Contracts.Plugins.PluginManifest.Read((pkManifest with { Assembly = "../evil.dll" }).ToJson(), out _) == null && Uplink.Contracts.Plugins.PluginManifest.Read((pkManifest with { Id = "Bad Id" }).ToJson(), out _) == null,
		"a plugin.json pointing outside its folder, or with a bad id, is refused");
	var (pkPrivate, pkPublic) = Uplink.Contracts.Plugins.PluginSignature.NewKey();
	var (_, pkOtherPublic) = Uplink.Contracts.Plugins.PluginSignature.NewKey();
	var pkSigned = Uplink.Contracts.Plugins.PluginSignature.Sign(pkDir, pkPrivate, "Interstellar eSports");
	Check(pkSigned.Files.Keys.SequenceEqual(new[] { "Uplink.Sample.dll", "lib/data.txt", "plugin.json" }), "plugin.sig lists every file but itself, with folders written with /");
	var pkGood = Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, new[] { pkPublic });
	Check(pkGood.Ok && pkGood.Signer == "Interstellar eSports", "a plugin signed with a trusted key passes");
	Check(Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, new[] { pkOtherPublic }) is { Ok: false, Problem: var pkUnknown } && pkUnknown!.Contains("isn't signed by Interstellar"), "a plugin signed with any other key is refused");
	Check(!Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, Array.Empty<string>()).Ok, "with no trusted keys, no plugin file loads");
	File.WriteAllBytes(Path.Combine(pkDir, "Uplink.Sample.dll"), new byte[] { 1, 2, 4 });
	Check(Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, new[] { pkPublic }) is { Ok: false, Problem: var pkChanged } && pkChanged!.Contains("changed after it was signed: Uplink.Sample.dll"), "a DLL changed after signing is refused");
	File.WriteAllBytes(Path.Combine(pkDir, "Uplink.Sample.dll"), new byte[] { 1, 2, 3 });
	File.WriteAllBytes(Path.Combine(pkDir, "extra.dll"), new byte[] { 9 });
	Check(Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, new[] { pkPublic }) is { Ok: false, Problem: var pkExtra } && pkExtra!.Contains("added after it was signed: extra.dll"), "a DLL dropped in beside a signed plugin is refused");
	File.Delete(Path.Combine(pkDir, "extra.dll"));
	File.Delete(Path.Combine(pkDir, "lib", "data.txt"));
	Check(Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, new[] { pkPublic }) is { Ok: false, Problem: var pkGone } && pkGone!.Contains("missing: lib/data.txt"), "a signed file that's missing is refused");
	File.WriteAllText(Path.Combine(pkDir, "lib", "data.txt"), "hello");
	string pkSig = File.ReadAllText(Path.Combine(pkDir, "plugin.sig"));
	File.WriteAllText(Path.Combine(pkDir, "plugin.sig"), pkSig.Replace("Interstellar eSports", "Someone Else"));
	Check(Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, new[] { pkPublic }) is { Ok: false, Problem: var pkForged } && pkForged!.Contains("doesn't match"), "editing plugin.sig breaks its signature");
	File.WriteAllText(Path.Combine(pkDir, "plugin.sig"), pkSig);
	Check(Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, new[] { pkPublic }).Ok, "put back as signed, it passes again");
	Environment.SetEnvironmentVariable(Uplink.Contracts.Plugins.PluginTrust.DevKeysVariable, pkPublic);
	Check(Uplink.Contracts.Plugins.PluginTrust.Keys(developmentBuild: true).Contains(pkPublic) && !Uplink.Contracts.Plugins.PluginTrust.Keys(developmentBuild: false).Contains(pkPublic),
		"a development key is trusted only in a development build, never in a release");
	Environment.SetEnvironmentVariable(Uplink.Contracts.Plugins.PluginTrust.DevKeysVariable, null);
	// The owner's signing key (25 Dec 2026): trusted in every build, a valid P-256 key, and no other key passes in its place.
	var pkTrusted = Uplink.Contracts.Plugins.PluginTrust.Interstellar;
	Check(pkTrusted.Count == 1 && Uplink.Contracts.Plugins.PluginSignature.KeyIdOf(Convert.FromBase64String(pkTrusted[0])) == "748cb167e733ed8d", "Interstellar's plugin signing key is in the code (key id 748cb167e733ed8d)");
	Check(Uplink.Contracts.Plugins.PluginTrust.Keys(developmentBuild: false).SequenceEqual(pkTrusted), "a release trusts Interstellar's key and nothing else");
	using (var pkEc = System.Security.Cryptography.ECDsa.Create()) { pkEc.ImportSubjectPublicKeyInfo(Convert.FromBase64String(pkTrusted[0]), out _); Check(pkEc.KeySize == 256, "Interstellar's key is a valid P-256 public key"); }
	Check(Uplink.Contracts.Plugins.PluginSignature.Verify(pkDir, pkTrusted) is { Ok: false, Problem: var pkStranger } && pkStranger!.Contains("isn't signed by Interstellar eSports"), "a plugin signed with any other key is refused by a release");
	Directory.Delete(pkDir, recursive: true);
}

Console.WriteLine("== tracks and routes, both ways");
{
	var tPlaces = new[] { new Uplink.Contracts.MapEditing.Place("Shubin", new[] { 126.0, -149.0, 221.0 }), new Uplink.Contracts.MapEditing.Place("Rocks", new[] { 127.5, -150.0, 222.0 }), new Uplink.Contracts.MapEditing.Place("Shubin", new[] { 128.0, -151.0, 223.0 }) };
	var ownLayout = Uplink.Contracts.MapEditing.FromPlaces("Daymar - my places", "Stanton", Uplink.Contracts.MapKind.Body, "OOC_Stanton_2b_Daymar", 2, tPlaces);
	var official = ownLayout with { Id = Guid.NewGuid(), Name = "Daymar (Persistent Universe)" };
	var asRoute = Uplink.Navigation.TrackRoutes.FromTrack(ownLayout, official);
	Check(asRoute.Name == "Daymar - my places" && asRoute.Container == "OOC_Stanton_2b_Daymar" && asRoute.Points.Count == 3, "a racer's own layout becomes a route with every point, on the same body");
	Check(asRoute.Points[1].X == 127.5 && asRoute.Points[1].Z == 222.0 && asRoute.Points.Select(p => p.Id).Distinct().Count() == 3, "points keep their place, and each gets its own id");
	Check(asRoute.ForMapId == official.Id && asRoute.ForMapName == "Daymar (Persistent Universe)", "the route sits on the official track for that body");
	Check(Uplink.Navigation.TrackRoutes.FromTrack(ownLayout).ForMapId == null, "with no official track it stands on its own");
	var asTrack = Uplink.Navigation.TrackRoutes.ToTrack(asRoute, "Stanton", true, 2);
	Check(asTrack.Id == asRoute.Id && asTrack.Name == asRoute.Name && asTrack.Frame.Container == "OOC_Stanton_2b_Daymar" && asTrack.Kind == Uplink.Contracts.MapKind.Body, "a route exports as a track on its body, with the route's id (a second export replaces the first)");
	Check(asTrack.Points.Length == 3 && asTrack.Points.Select(p => p.Id).Distinct().Count() == 3 && asTrack.Points[2].LocalKm[1] == -151.0, "every point goes across, names made unique for the track");
	Check(Uplink.Navigation.TrackRoutes.CantBeATrack(new Uplink.Navigation.RouteLayer { Name = "empty" }) != null && Uplink.Navigation.TrackRoutes.CantBeATrack(asRoute) == null, "an empty route can't be a track yet; one with points can");
}

Console.WriteLine("== Industry events: scoring");
{
	IndustryRules Rules(string id) => IndustryPresets.All.First(p => p.Id == id).Rules();
	// FF examples from the rules: Rookie Direct Solar Small Haul 315k = 3.02x; Senior Interstellar Large Haul 2.1M = 39.0x.
	var ff = Rules("ff-standard");
	var rookie = new IndustryRun { Rank = "Rookie", Distance = "Solar", Size = "Small", ValueAuec = 315_000, Contract = "Direct" };
	var senior = new IndustryRun { Rank = "Senior", Distance = "Interstellar", Size = "Large", ValueAuec = 2_100_000 };
	Check(Math.Abs(IndustryScoring.Score(ff, rookie).Score - 3.024) < 0.001 && Math.Abs(IndustryScoring.Score(ff, senior).Score - 39.0) < 0.001,
		$"Freight Frenzy: the rules' two examples score 3.02x and 39.0x ({IndustryScoring.Score(ff, rookie).Score:0.###}, {IndustryScoring.Score(ff, senior).Score:0.###})");
	Check(IndustryScoring.Score(ff, new IndustryRun { Rank = "Rookie", Distance = "Solar", Size = "Small" }).NotCounted == "needs the payout (aUEC)", "a contract without its payout can't be scored");
	var senior5 = Rules("ff-senior");
	Check(IndustryScoring.Score(senior5, rookie).NotCounted == "Member rank or above only" && IndustryScoring.Score(senior5, senior).Score > 0, "FF_005: Rookie contracts don't count, Senior ones do");
	var pyro = Rules("ff-pyro");
	Check(IndustryScoring.Score(pyro, new IndustryRun { Rank = "Junior", Distance = "Interstellar", Size = "Medium", ValueAuec = 600_000, FromSystem = "Stanton", ToSystem = "Pyro" }).Score > 0
		&& IndustryScoring.Score(pyro, new IndustryRun { Rank = "Junior", Distance = "Solar", Size = "Medium", ValueAuec = 600_000, FromSystem = "Stanton", ToSystem = "Stanton" }).NotCounted != null, "FF_004: a Pyro endpoint counts, Stanton-only doesn't");
	var haul = Rules("ff-longhaul");
	var inPyro = new IndustryRun { Rank = "Member", Distance = "Solar", Size = "Medium", ValueAuec = 200_000, FromSystem = "Pyro", ToSystem = "Nyx" };
	Check(Math.Abs(IndustryScoring.Score(haul, inPyro).Score - 1.8 * 1.5 * 2.0 * 1.2 * 1.3) < 1e-6, "FF_002: starting and ending in Pyro/Nyx adds 30%");
	// Sprints: salvage counts RMC SCU only; mining is SCU x tier; team multiplier on the total.
	var ss = Rules("ss-sprint");
	Check(IndustryScoring.Score(ss, new IndustryRun { Ship = "Vulture", Material = "RMC", Scu = 42 }).Score == 42 && IndustryScoring.Score(ss, new IndustryRun { Ship = "Vulture", Material = "Construction Materials", Scu = 42 }).NotCounted != null,
		"Salvage Sprint: RMC SCU counts, Construction Materials don't");
	Check(IndustryScoring.Score(ss, new IndustryRun { Ship = "Carrack", Material = "RMC", Scu = 10 }).NotCounted == "ship not eligible for this event", "Salvage Sprint: only salvage ships");
	var mm = Rules("mm-sprint");
	Check(IndustryScoring.Score(mm, new IndustryRun { Ore = "Quantainium", Scu = 10 }).Score == 30 && IndustryScoring.Score(mm, new IndustryRun { Ore = "Iron", Scu = 10 }).Score == 10, "Mining Sprint: SCU x ore tier (Quantainium x3.0, Iron x1.0)");
	var purity = Rules("mm-purity");
	Check(Math.Abs(IndustryScoring.Score(purity, new IndustryRun { Ore = "Gold", Method = "MOLE", Scu = 2, ValueAuec = 1000, Quality = 870 }).Score - 2.2 * 1.8 * 2 * 1000 * 2.0) < 1e-6, "MM_003: the quality band (850-949 x2.0) multiplies the series score");
	var ev = new IndustryEvent { Rules = ss };
	ev.Teams.Add(new IndustryTeam { Id = "solo", Name = "Solo", Size = 1 });
	ev.Teams.Add(new IndustryTeam { Id = "trio", Name = "Trio", Size = 3 });
	void Log(string team, double scu, bool shot, string state = IndustryRunStates.Pending)
	{
		var r = new IndustryRun { TeamId = team, Ship = "Vulture", Material = "RMC", Scu = scu, Shot = shot, State = state, LoggedUtc = DateTime.UtcNow };
		(r.Score, r.NotCounted) = IndustryScoring.Score(ev.Rules, r);
		ev.Runs.Add(r);
	}
	Log("solo", 50, true); Log("solo", 20, false); Log("trio", 90, true); Log("trio", 40, true, IndustryRunStates.Rejected);
	var st = IndustryScoring.Standings(ev);
	Check(st[0].Team == "Solo" && st[0].Final == 100 && st[0].Points == 100 && st[1].Final == 90 && st[1].Points == 90 && st[0].Waiting == 2,
		$"standings: solo 50 x2.0 = 100 beats trio 90 x1.0; no screenshot or rejected doesn't count; top = 100 points ({st[0].Final}/{st[1].Final})");
	// Race to a target: first to 500 SCU; places 100/75; a team short of it gets its share of 14.
	var race = new IndustryEvent { Rules = Rules("ss-salvation") };
	race.Rules.ScreenshotRequired = false;
	foreach (var (id, scus) in new[] { ("a", new[] { 300.0, 250 }), ("b", new[] { 400.0, 150 }), ("c", new[] { 250.0 }) })
	{
		race.Teams.Add(new IndustryTeam { Id = id, Name = id.ToUpperInvariant(), Size = 3 });
		int k = 0;
		foreach (var scu in scus)
		{
			var r = new IndustryRun { TeamId = id, Ship = "Salvation", Material = "RMC", Scu = scu, ValueAuec = 1000, LoggedUtc = new DateTime(2026, 11, 8, 20, 0, 0, DateTimeKind.Utc).AddMinutes(id == "b" ? 30 + 60 * k : 40 + 60 * k) };
			(r.Score, r.NotCounted) = IndustryScoring.Score(race.Rules, r);
			race.Runs.Add(r);
			k++;
		}
	}
	var rs = IndustryScoring.Standings(race);
	Check(rs[0].Team == "B" && rs[0].Points == 100 && rs[1].Team == "A" && rs[1].Points == 75 && rs[2].Team == "C" && rs[2].Points == 7,
		$"race to 500 SCU: first there wins 100, second 75, a team at 250 gets 7 ({string.Join(", ", rs.Select(x => x.Team + " " + x.Points))})");
	Check(IndustryPresets.All.All(p => p.Rules().Problem() == null && p.Rules().Formula().Length > 0) && IndustryPresets.All.Select(p => p.Id).Distinct().Count() == IndustryPresets.All.Length,
		$"all {IndustryPresets.All.Length} presets are valid rules with a formula");
	Check(IndustryEvent.NormaliseKey("in-abcd-efgh") == null || IndustryEvent.NormaliseKey(IndustryEvent.ShowKey("ABCDEFGH")) is null or "ABCDEFGH", "event keys read back as typed");
}

Console.WriteLine("== overlay groups (docking)");
{
	var sizes = new Dictionary<string, (double W, double H)> { ["A"] = (200, 100), ["B"] = (100, 100), ["C"] = (100, 50), ["D"] = (300, 60) };
	(double W, double H) Base(string id) => sizes[id];
	var row = new Uplink.Panel.OverlayDock { Id = "g", X = 100, Y = 100, Width = 500, Root = Uplink.Panel.DockNode.Box("h", Uplink.Panel.DockNode.Leaf("A"), Uplink.Panel.DockNode.Leaf("B"), Uplink.Panel.DockNode.Leaf("C")) };
	var at = Uplink.Panel.OverlayDocks.Layout(row, Base);
	Check(at.Values.All(r => Math.Abs(r.H - 100) < 1e-6) && Math.Abs(at["A"].W - 200) < 1e-6 && Math.Abs(at["C"].X - 400) < 1e-6,
		$"side by side: every panel in a row has the same height ({string.Join(", ", at.Select(k => $"{k.Key} {k.Value.W:0}x{k.Value.H:0}"))})");
	// The leftmost panel goes above the other two: it spans them.
	Uplink.Panel.OverlayDocks.Remove(row, "A", Base);
	var rowOnly = Uplink.Panel.OverlayDocks.Bounds(row, Base);
	Check(Math.Abs(rowOnly.H - 100) < 1e-6 && Math.Abs(rowOnly.W - 300) < 1e-6, $"taking a panel out of a row keeps the row's height ({rowOnly.W:0}x{rowOnly.H:0})");
	Uplink.Panel.OverlayDocks.Insert(row, null, Uplink.Panel.DockSide.Top, "A", Base);
	at = Uplink.Panel.OverlayDocks.Layout(row, Base);
	Check(row.Root!.Dir == "v" && Math.Abs(at["A"].W - 300) < 1e-6 && Math.Abs(at["A"].X - at["B"].X) < 1e-6 && Math.Abs(at["A"].Y + at["A"].H - at["B"].Y) < 1e-6 && Math.Abs(at["B"].Y - 100) < 1e-6,
		$"moved above the other two, it becomes their full width and they stay put (A {at["A"].W:0} wide at y {at["A"].Y:0}, B at y {at["B"].Y:0})");
	Uplink.Panel.OverlayDocks.LeafOf(row, "A")!.CustomW = 180;
	at = Uplink.Panel.OverlayDocks.Layout(row, Base);
	Check(Math.Abs(at["A"].W - 180) < 1e-6 && Math.Abs(at["A"].H - 90) < 1e-6 && Math.Abs(at["B"].W - 100) < 1e-6, "a custom width keeps its own size; the rest keep the group's");
	// Stacked: every panel has the same width; a panel beside one panel of a column only joins that one.
	var col = new Uplink.Panel.OverlayDock { Id = "c", X = 0, Y = 0, Width = 240, Root = Uplink.Panel.DockNode.Box("v", Uplink.Panel.DockNode.Leaf("C"), Uplink.Panel.DockNode.Leaf("D")) };
	at = Uplink.Panel.OverlayDocks.Layout(col, Base);
	Check(at.Values.All(r => Math.Abs(r.W - 240) < 1e-6) && Math.Abs(at["D"].Y - 120) < 1e-6, "stacked: every panel in a column has the same width");
	Uplink.Panel.OverlayDocks.Insert(col, "D", Uplink.Panel.DockSide.Right, "B", Base);
	at = Uplink.Panel.OverlayDocks.Layout(col, Base);
	Check(Math.Abs(at["B"].H - at["D"].H) < 1e-6 && Math.Abs(at["B"].X - (at["D"].X + at["D"].W)) < 1e-6 && Math.Abs(at["C"].W - 240) < 1e-6, "beside one panel of a column: it shares that panel's height, the column keeps its width");
	Uplink.Panel.OverlayDocks.SetDirection(col, "h", Base);
	at = Uplink.Panel.OverlayDocks.Layout(col, Base);
	Check(col.Root!.Dir == "h" && Math.Abs(at["C"].H - at["B"].H) < 1e-6, "a group can be switched from stacked to side by side");
	// Older joins become a group with the same arrangement.
	var oldJoins = Uplink.Panel.OverlayDocks.Infer(new[] { ("T", 0.0, 0.0, 300.0, 50.0), ("L", 0.0, 50.0, 100.0, 80.0), ("M", 100.0, 50.0, 100.0, 80.0), ("R", 200.0, 50.0, 100.0, 80.0) });
	Check(oldJoins.Dir == "v" && oldJoins.Children!.Count == 2 && oldJoins.Children[0].Panel == "T" && oldJoins.Children[1].Dir == "h" && oldJoins.Children[1].Children!.Count == 3, "joined panels from older versions become a column: the top one over a row of three");
	var cleaned = Uplink.Panel.OverlayDocks.Clean(new[]
	{
		new Uplink.Panel.OverlayDock { Root = Uplink.Panel.DockNode.Box("v", Uplink.Panel.DockNode.Leaf("A"), Uplink.Panel.DockNode.Leaf("B")) },
		new Uplink.Panel.OverlayDock { Root = Uplink.Panel.DockNode.Box("h", Uplink.Panel.DockNode.Leaf("B"), Uplink.Panel.DockNode.Leaf("X")) }
	}, new HashSet<string> { "A", "B", "C" });
	Check(cleaned[0].Panels().SequenceEqual(new[] { "A", "B" }) && !cleaned[1].Panels().Any(), "a panel is in one group only, and unknown panels are dropped");
	var dockMade = Uplink.Panel.OverlayDocks.FromPanels("n", "Telemetry", new[] { ("A", 50.0, 400.0, 200.0, 100.0), ("C", 60.0, 300.0, 100.0, 50.0) }, Base);
	at = Uplink.Panel.OverlayDocks.Layout(dockMade, Base);
	Check(dockMade.Root!.Dir == "v" && dockMade.Panels().First() == "C" && Math.Abs(at["A"].W - at["C"].W) < 1e-6, "grouping panels stacked on screen makes a column in screen order, all one width");
}

Console.WriteLine("== event panel rules (where panels may be)");
{
	// v2.0: the race panels are Uplink's own, so a plugin-wide rule covers only that plugin's extras.
	var rules = new Dictionary<string, string> { ["plugin:codriver"] = EventPanels.AppOnly, ["navmap"] = EventPanels.None };
	Check(EventPanels.RuleFor(rules, null, EventModes.Full, "speedo") == EventPanels.AppOnly && EventPanels.RuleFor(rules, null, EventModes.Full, "navmap") == EventPanels.None
		&& EventPanels.RuleFor(rules, null, EventModes.Full, "flighthud") == EventPanels.Any && EventPanels.RuleFor(rules, null, EventModes.Full, "turn") == EventPanels.AppOnly
		&& EventPanels.RuleFor(rules, null, EventModes.Full, "notes") == EventPanels.AppOnly && EventPanels.RuleFor(rules, null, EventModes.Full, "routebar") == EventPanels.Any,
		"v2.0.1: a Co-Driver rule covers its panels (notes, Turn Arrow, speedometer...), not Uplink's route bar; a panel's own rule wins");
	Check(EventPanels.RuleFor(null, new List<string> { "hud" }, EventModes.Full, "hud") == EventPanels.None && EventPanels.RuleFor(null, null, EventModes.Transponder, "navmap") == EventPanels.None
		&& EventPanels.RuleFor(null, null, EventModes.Transponder, "tripmeter") == EventPanels.Any, "older hidden lists and transponder defaults still switch panels off");
	Check(EventPanels.RuleFor(new() { ["telemetry"] = EventPanels.AppOnly }, null, EventModes.Full, "tele-speed") == EventPanels.AppOnly, "one rule covers every telemetry panel");
	Check(EventPanels.PluginOf("navmap") == "codriver" && EventPanels.PluginOf("heading") == "uplink" && EventPanels.PluginOf("speedo") == "codriver" && EventPanels.PluginOf("rallycards") == "codriver"
		&& EventPanels.PluginOf("routebar") == "uplink" && EventPanels.PluginOf("tripmeter") == "uplink"
		&& EventPanels.PluginOf("flighthud") == "copilot" && EventPanels.PluginOf("tele-dash") == "dashes" && EventPanels.PluginOf("tele-sample-where") == "sample" && EventPanels.PluginOf("tele-speed") == "uplink",
		"v2.0.1: the Nav Map, Rally Cards and speedometer are Co-Driver's; the route bar, trip meter and heading tape stay Uplink's; the Flight HUD is Co-Pilot's, the Dash is Dashes'");
	Check(EventPanels.Plugins.Select(p => p.Id).SequenceEqual(new[] { "uplink", "codriver", "copilot", "surveyor", "dashes" }), "v2.0.1: plugins are listed Uplink, Co-Driver, Co-Pilot, Surveyor, Dashes");
	Check(EventPanels.RuleFor(new() { ["plugin:dashes"] = EventPanels.None }, null, EventModes.Full, "tele-dash") == EventPanels.None
		&& EventPanels.RuleFor(new() { ["plugin:dashes"] = EventPanels.None, ["telemetry"] = EventPanels.Any }, null, EventModes.Full, "tele-dash") == EventPanels.Any
		&& EventPanels.RuleFor(new() { ["plugin:copilot"] = EventPanels.None }, null, EventModes.Full, "heading") == EventPanels.Any,
		"an event can switch the Dashes plugin off; the telemetry rule still counts for it; the heading tape no longer follows Co-Pilot");
	Check(EventPanels.Strictest(EventPanels.Any, EventPanels.AppOnly) == EventPanels.AppOnly && EventPanels.Strictest(EventPanels.AppOnly, EventPanels.None) == EventPanels.None, "the strictest rule in force wins");
	var cleaned = EventPanels.CleanRules(new() { ["speedo"] = "app", ["bogus"] = "none", ["plugin:copilot"] = "none", ["navmap"] = "maybe" });
	Check(cleaned.Count == 2 && cleaned["speedo"] == "app" && cleaned["plugin:copilot"] == "none", "unknown panels and rules are dropped");
	Check(EventPanels.CleanRules(new() { ["plugin:dashes"] = "none", ["plugin:surveyor"] = "app" }).Count == 2, "v2.0: rules for the Dashes and Surveyor plugins are kept");
	Check(UplinkVersions.Meets("2.0.0", "2.0.0") && UplinkVersions.Meets("2.0.3", "2.0") && UplinkVersions.Meets("v2.1", "2.0.0") && !UplinkVersions.Meets("1.5.6", "2.0.0")
		&& !UplinkVersions.Meets("1.5.6.1", "2.0.0"), "v2.0: the minimum Uplink version compares versions however they're written");
	Check(!UplinkVersions.Meets(null, "2.0.0") && !UplinkVersions.Meets("", "2.0.0") && UplinkVersions.Meets(null, null) && UplinkVersions.Meets("1.4.3", ""),
		"no version sent (v1.x) is older than any minimum; no minimum lets every Uplink in");
	Check(UplinkVersions.Meets("dev", "2.0.0") && UplinkVersions.Words("dev") == "a development build" && UplinkVersions.Words(null) == "an older Uplink (v1.x)",
		"development builds (testers, staff) meet any minimum");
	Check(UplinkVersions.Clean("v2.0") == "2.0.0" && UplinkVersions.Clean(" ") == "" && UplinkVersions.Clean("soon") == null && UplinkVersions.Recommended == "2.0.0",
		"staff can type a minimum like v2.0 (kept as 2.0.0) or leave it empty; v2.0.0 is the recommended one");
	Check(UplinkVersions.TooOld("Daymar Rally", "2.0.0", "1.5.6").Contains("needs Interstellar Uplink v2.0.0 or newer - you have v1.5.6") && UplinkVersions.TooOld("X", "2.0.0", "1.5").Contains("Settings ▸ Updates"),
		"a racer whose Uplink is too old is told which version is needed and where to update");
	Check(Uplink.Panel.PanelPlaces.Effective("speedo", EventPanels.AppOnly) is "app" or "window" && Uplink.Panel.PanelPlaces.Effective("speedo", EventPanels.None) == null
		&& Uplink.Panel.PanelPlaces.Effective("overlay", EventPanels.AppOnly) == null, "In the App Only moves a game panel into the app; Not Allowed switches it off; game-only panels can't move");
}

// Routes as spreadsheets (v1.5.4): a Starmap.space sheet in, a route out and back in.
{
	string starmap = "item_id,System,Planet,PoiName,Type,XCoord,YCoord,ZCoord,Latitude,Longitude,Height,Comment\r\n"
		+ "1,Stanton,Daymar,\"Shubin Mining Facility SCD-1\",Outpost,-188.123,201.5,95.25,18.2,133.4,312,\"pads, terminals\"\r\n"
		+ "2,Stanton,Daymar,Wreck Site,Wreck,12.5,-280.75,5.0,,,,\r\n"
		+ "3,Stanton,Yela,Benny Henge,Landmark,100,200,-50,,,,\r\n"
		+ "4,Stanton,Daymar,Broken row,Cave,abc,1,2,,,,\r\n";
	var sm = RouteCsv.Read(starmap, out string? smProblem, out var smNotes);
	Check(sm != null && smProblem == null && sm.Count == 3 && smNotes.Count == 1, "a Starmap location sheet reads: 3 points, the broken row skipped and said");
	Check(sm![0].Name == "Shubin Mining Facility SCD-1" && sm[0].X == -188.123 && sm[0].Z == 95.25 && sm[0].Body == "Daymar" && sm[0].Note.StartsWith("Outpost") && sm[0].Note.Contains("pads, terminals"),
		"Starmap's PoiName, XCoord/YCoord/ZCoord (km), Planet, Type and Comment are taken");
	Check(sm.Select(p => p.Body).Distinct().Count() == 2, "points keep their moon or planet, so they can go to a route each");
	var semi = RouteCsv.Read("Name;X (m);Y (m);Z (m)\n\"A\";1500,5;-2000;250", out _, out _);
	Check(semi != null && semi[0].X == 1.5005 && semi[0].Y == -2.0 && semi[0].Z == 0.25, "semicolon files with decimal commas, and meter columns, are read in km");
	Check(RouteCsv.Read("Name,Latitude,Longitude\nA,1,2", out string? llProblem, out _) == null && llProblem!.Contains("XCoord"), "latitude and longitude alone are refused with a clear reason");
	var csvLayer = new RouteLayer { Name = "Sheet", Container = "OOC_Stanton_2b_Daymar" };
	csvLayer.Points.Add(new RoutePoint { Id = "a", Name = "Start, north gate", X = 1.2346, Y = -2, Z = 3, Icon = "checkpoint", Colour = "#FF7700", Note = "say \"go\"" });
	csvLayer.Points.Add(new RoutePoint { Id = "b", Name = "Rocks", X = 4, Y = 5, Z = 6, Icon = "rocks", AttachedTo = "a", Shown = false });
	string written = RouteCsv.Write(csvLayer, "Daymar");
	var csvBack = RouteCsv.Read(written, out string? backProblem, out _);
	Check(backProblem == null && csvBack!.Count == 2 && csvBack[0].Name == "Start, north gate" && csvBack[0].X == 1.235 && csvBack[0].Icon == "checkpoint" && csvBack[0].Colour == "#FF7700" && csvBack[0].Note == "say \"go\"" && csvBack[1].Shown == false && csvBack[1].Body == "Daymar",
		"a route written as a spreadsheet reads back: names with commas, quotes, icons, colors, hidden points");

	// A rally sheet with a Kind column of short codes (st / cp / fi) and a System column.
	string rally = "name,kind,system,body,x,y,z\r\n" +
		"Starting Line,st,Stanton,Daymar,126.12153275976353,-149.40961301813,221.31391099949371\r\n" +
		"Shortest 1,,Stanton,Daymar,127.9825,-148.892,220.4925\r\n" +
		"\"CP #2 (The Betty, Reclaimer)\",cp,Stanton,Daymar,228.66974404605637,-187.1640168176299,0.1701957725984323\r\n" +
		"Finish Line (Kudre ore),fi,Stanton,Daymar,146.8632783857248,-177.38848239901876,-185.16142625819805\r\n";
	var rallyRows = RouteCsv.Read(rally, out string? rallyProblem, out _);
	Check(rallyProblem == null && rallyRows!.Count == 4 && rallyRows[0].Icon == "start" && rallyRows[1].Icon == null && rallyRows[2].Icon == "checkpoint" && rallyRows[2].Name == "CP #2 (The Betty, Reclaimer)" && rallyRows[3].Icon == "finish" && rallyRows[3].Body == "Daymar" && Math.Abs(rallyRows[0].X - 126.1215) < 0.001,
		"a rally sheet's Kind codes (st / cp / fi) become Start, Checkpoint and Finish markers");
	if (Environment.GetEnvironmentVariable("UPLINK_CSV_FILE") is { Length: > 0 } csvFile)
	{
		var fileRows = RouteCsv.Read(File.ReadAllText(csvFile), out string? fileProblem, out var fileNotes);
		Console.WriteLine($"file: {fileRows?.Count ?? 0} rows, problem={fileProblem ?? "none"}, notes={string.Join("; ", fileNotes)}, bodies={string.Join("/", (fileRows ?? new()).Select(r => r.Body).Distinct())}, icons={string.Join(" ", (fileRows ?? new()).Where(r => r.Icon != null).Select(r => r.Icon + ":" + r.Name))}");
		if (fileRows != null)
		{
			double far = fileRows.Max(r => Math.Sqrt(r.X * r.X + r.Y * r.Y + r.Z * r.Z)), near = fileRows.Min(r => Math.Sqrt(r.X * r.X + r.Y * r.Y + r.Z * r.Z));
			Console.WriteLine($"file: distance from the moon's center {near:0.0}-{far:0.0} km");
		}
	}
}

// The planet and moon list that ships with the app (assets/sc_containers.csv), checked for Alpha 5.0.
{
	string root = AppContext.BaseDirectory;
	while (!File.Exists(Path.Combine(root, "assets", "sc_containers.csv"))) root = Path.GetDirectoryName(root) ?? throw new Exception("assets/sc_containers.csv not found");
	string shipped = Path.Combine(root, "assets", "sc_containers.csv");
	var list = ContainerCatalog.LoadAll(shipped, Array.Empty<string>(), out _);
	var names = new ContainerIndex(list.Entries);
	var bodies = list.Entries.Where(e => e.Type is "Planet" or "Moon" && !string.IsNullOrEmpty(e.Classification)).ToList();
	Check(bodies.Count(e => e.System == "Stanton") == 16 && bodies.Count(e => e.System == "Pyro") == 12 && bodies.Count(e => e.System == "Nyx") == 3, "every planet and moon of Stanton (16), Pyro (12) and Nyx (3) has the game's name");
	foreach (var e in bodies)
	{
		bool found = names.TryFind(e.Classification, out var m, out _) && m.Id == e.Id && names.TryFind(e.Classification.ToLowerInvariant(), out var low, out _) && low.Id == e.Id;
		var here = new Vec3(e.RadiusKm, 1, 2);
		var route = new RouteLayer { Name = "t" };
		bool marked = found && route.TryMark(new PositionSample { TimestampUtc = DateTime.UtcNow, Global = here, Local = here, ContainerClassification = m.Classification }, "a", out _, out _) && route.Container == e.Classification;
		Check(found && marked && e.RadiusKm > 0, $"{e.Name}: the game's name finds it (any capitals) and a route can be marked there");
		bool unmeasured = e.Classification is "Nyx2" or "Nyx3";
		Check(ContainerFrame.From(e).FacingKnown != unmeasured, unmeasured ? $"{e.Name}: not measured yet, so nothing is drawn on it" : $"{e.Name}: marks can be drawn on the game");
	}
	// Read off r_DisplayInfo on Nyx I, 26 Dec 2026 22:42:02 UTC.
	var nyx = ContainerFrame.From(list.Entries.Single(e => e.Classification == "nyx1"));
	var hudGlobal = new Vec3(6468483.5872, -3794940.4973, -72.788);
	var hudLocal = new Vec3(996.7593, 61.9027, -72.788);
	Check(Math.Abs(Vec.Distance(hudGlobal, nyx.CentreKm) - Vec.Length(hudLocal)) < 0.01, "Nyx I: its center fits a real reading within 10 m");
	// The clock on screen shows whole seconds, and the ground turns about 0.7 km in one.
	var seen = Enumerable.Range(-20, 41).Min(i => Vec.Distance(nyx.GlobalToLocal(hudGlobal, new DateTime(2026, 12, 26, 22, 42, 2, DateTimeKind.Utc).AddSeconds(i / 10.0)), hudLocal));
	Check(seen < 0.05, "Nyx I: its turn fits the same reading, within the clock's rounding");

	// Arena Commander (owner, 1 Jan 2027): Hathor Highlands on Crossroads of Crime, read off r_DisplayInfo 3.
	// Zone: planet and Zone: Root both give 766.0645 615.4982 190.7302 km; Radius 1,000,000 m; ground 1,008 m below,
	// altitude 26.86 m.
	{
		var arena = list.Entries.Single(e => e.Classification == "planet");
		var frame = ContainerFrame.From(arena);
		var hud = new Vec3(766.0645, 615.4982, 190.7302);
		Check(names.TryFind("planet", out var am, out _) && am.Id == arena.Id && arena.System == ArenaCommander.System, "Arena Commander: the zone \"planet\" is found");
		Check(frame.FacingKnown && Vec.Distance(frame.GlobalToLocal(hud, DateTime.UtcNow), hud) < 1e-9 && Vec.Distance(frame.GlobalToLocal(hud, DateTime.UtcNow.AddHours(5)), hud) < 1e-9, "Arena Commander: the map doesn't turn, so local is global, now and later");
		double above = (Vec.Length(hud) - frame.RadiusKm) * 1000;
		Check(Math.Abs(above - (1008 + 26.86)) < 5, $"Arena Commander: the reading sits {above:0} m above the 1,000 km ground, as the HUD says (1,035 m)");
		var route = new RouteLayer { Name = "Hathor Highlands" };
		bool marked = route.TryMark(new PositionSample { TimestampUtc = DateTime.UtcNow, Global = hud, Local = hud, ContainerClassification = "planet" }, "Start", out _, out string? why);
		Check(marked && route.Container == "planet", "Arena Commander: a route point can be marked there (" + (why ?? "ok") + ")");
		route.Place = "Hathor Highlands · Crossroads of Crime";
		Check(RouteFile.TryRead(RouteFile.Write(route), out var readBack, out _) && readBack!.Place == route.Place && readBack.Container == "planet", "Arena Commander: a route keeps which map it's on");
	}

	// Arena Commander on Ellis 3, the map Winner's Circle (owner, 1 Jan 2027): Zone ellis3 -582.7026 135.5076 803.1378 km; Root 22461502.5499
	// 37185880.4725 803.1378 km; Radius 1,000,000 m; ground 58.56 m below, altitude 1,407.86 m.
	{
		var ellis = list.Entries.Single(e => e.Classification == "ellis3");
		var frame = ContainerFrame.From(ellis);
		var ellisGlobal = new Vec3(22461502.5499, 37185880.4725, 803.1378);
		var ellisLocal = new Vec3(-582.7026, 135.5076, 803.1378);
		Check(names.TryFind("ellis3", out var em, out _) && em.Id == ellis.Id && ArenaCommander.Is("ellis3"), "Arena Commander: the zone \"ellis3\" is found, as an Arena Commander place");
		Check(frame.FacingKnown && Vec.Distance(frame.GlobalToLocal(ellisGlobal, DateTime.UtcNow), ellisLocal) < 0.001, "Arena Commander, Ellis 3: its center and facing turn the real global reading into the real local one");
		// Two more readings, 1 Jan 2027 18:26:07 and 18:28:12 UTC, another session, the racer moved between them.
		// If Ellis 3 turned (the old list said every 4.12 h), two minutes would move these by kilometers.
		var later = new[]
		{
			(G: new Vec3(22461503.3992, 37185878.5460, 802.2588), L: new Vec3(-581.8533, 133.5812, 802.2588), At: new DateTime(2027, 1, 1, 18, 26, 7, DateTimeKind.Utc)),
			(G: new Vec3(22461502.4553, 37185875.9596, 801.9929), L: new Vec3(-582.7971, 130.9948, 801.9929), At: new DateTime(2027, 1, 1, 18, 28, 12, DateTimeKind.Utc))
		};
		Check(later.All(r => Vec.Distance(frame.GlobalToLocal(r.G, r.At), r.L) < 0.001), "Arena Commander, Ellis 3: two later readings, two minutes apart in another session, fit the same center within 1 m - it doesn't turn");
		double above = (Vec.Length(ellisLocal) - frame.RadiusKm) * 1000;
		Check(Math.Abs(above - (58.56 + 1407.86)) < 5, $"Arena Commander, Ellis 3: the reading sits {above:0} m above the 1,000 km ground, as the HUD says (1,466 m)");
	}

	string dir = Directory.CreateTempSubdirectory("lists").FullName;
	const string Head = "\"ID\";\"System\";\"Type\";\"ObjectContainer\";\"InternalName\";\"XCoord\";\"YCoord\";\"ZCoord\";\"RotationSpeedX\";\"RotationAdjustmentX\";\"BodyRadius\";\"OrbitalMarkerRadius\";\"Classification\";\"RootId\"\n";
	string a = Path.Combine(dir, "a.csv"), b = Path.Combine(dir, "b.csv"), gone = Path.Combine(dir, "gone.csv");
	File.WriteAllText(a, Head + "900;Nyx;Planet;New Moon;Nyx1a;5;6;7;3;10;1000;0;nyx1a;126\n122;Nyx;Planet;Nyx1;Nyx1;0;0;0;0;0;1234000;0;nyx1;126\n");
	File.WriteAllText(b, Head + "900;Nyx;Planet;New Moon;Nyx1a;0;0;0;0;0;2000;0;nyx1a;126\n");
	string setting = ContainerCatalog.JoinPaths(new[] { a, b, a, gone, "" });
	var paths = ContainerCatalog.SplitPaths(setting);
	Check(paths.SequenceEqual(new[] { a, b, gone }), "many list files are kept in one setting, in order, without repeats or blanks");
	Check(ContainerCatalog.SplitPaths(@"C:\My Files\list.csv").Count == 1 && ContainerCatalog.SplitPaths(null).Count == 0, "one file from an older version, or none, still reads");
	var all = ContainerCatalog.LoadAll(shipped, paths, out var notes);
	var added = all.Entries.Single(e => e.Classification == "nyx1a");
	var nyxNow = all.Entries.Single(e => e.Classification == "nyx1");
	Check(all.Entries.Count == list.Entries.Count + 1 && added.BodyRadius == 2000 && added.CentreX == 5 && added.RotationSpeedHours == 3, "files are laid over each other: the lower one wins, blanks keep what was there");
	Check(nyxNow.BodyRadius == 1234000 && nyxNow.RotationSpeedHours == 2.48 && nyxNow.CentreX != 0, "a file can correct one value of a shipped place");
	Check(notes.Count == 4 && notes[3] == "gone.csv: not found", "a missing file is named and the rest still load");
	Directory.Delete(dir, true);
}

// v2.1.4 lap practice (owner, 1 Jan 2027): a route with a start/finish line and checkpoints, driven round and round.
{
	const double R = 1000.0; // Arena Commander's ground, km
	// A loop 400 m across on the ground at 0°N 0°E: a point at angle a (degrees round the loop, counterclockwise from east).
	Vec3 On(double a, double up = 0.0)
	{
		double r = 0.2, x = r * Math.Cos(a * Math.PI / 180), y = r * Math.Sin(a * Math.PI / 180);
		return Vec.Scale(Vec.Normalise(new Vec3(R, x, y)), R + up);
	}
	var loop = new RouteLayer { Name = "Test Loop", Container = "planet" };
	string[] names = { "S/F", "Turn 1", "CP1", "Turn 3", "CP2", "Turn 5" };
	for (int i = 0; i < 6; i++)
	{
		Vec3 v = On(i * 60);
		loop.Points.Add(new RoutePoint { Id = "p" + i, Name = names[i], X = v.X, Y = v.Y, Z = v.Z, Gate = i == 0 ? new RouteGate { Kind = RouteGate.Start, WidthM = 40 } : i is 2 or 4 ? new RouteGate { Kind = RouteGate.Checkpoint, WidthM = 40 } : null });
	}
	var circuit = LapCircuit.From(loop);
	Check(circuit != null && circuit.Checkpoints.Count == 2 && circuit.Checkpoints[0].Name == "CP1", "lap circuit: a route with a start/finish gate is a circuit, its checkpoints in driving order");
	var timer = new LapTimer(circuit!, null);
	var lapT0 = new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
	var clock = lapT0;
	// Drive counterclockwise at 1° per reading, 5 readings a second (a lap of 360 readings = 72 s).
	void Drive(double fromDeg, double toDeg, Func<double, bool>? skip = null)
	{
		for (double a = fromDeg; a <= toDeg; a += 1)
		{
			if (skip?.Invoke(a) == true) continue;
			timer.Feed(On(a), "planet", clock);
			clock = clock.AddMilliseconds(200);
		}
	}
	Drive(-20, 380);                   // up to the line, then one full lap and a bit
	Check(timer.Laps.Count == 1 && Math.Abs(timer.Laps[0].Ms - 72000) <= 250 && timer.Laps[0].Valid, $"lap circuit: once round is one lap of about 72 s ({(timer.Laps.Count > 0 ? LapTimer.Clock(timer.Laps[0].Ms) : "none")})");
	Check(timer.Laps[0].Splits.Count == 2 && timer.Laps[0].Splits.All(x => x is long) && Math.Abs(timer.Laps[0].Splits[0]!.Value - 24000) <= 250, "lap circuit: both checkpoints split the lap (CP1 at a third of it)");
	Check(timer.PersonalBest?.Number == 1 && timer.NewBest, "lap circuit: the first valid lap is the personal best");
	// Lap 2 goes round the outside of CP1 (50 m wide of it: a 40 m gate isn't passed).
	for (double a = 381; a <= 740; a += 1)
	{
		Vec3 p = a is > 470 and < 490 ? On(a, 0) : On(a);
		if (a is > 470 and < 490) { double off = 0.27, x = off * Math.Cos(a * Math.PI / 180), y = off * Math.Sin(a * Math.PI / 180); p = Vec.Scale(Vec.Normalise(new Vec3(R, x, y)), R); }
		timer.Feed(p, "planet", clock);
		clock = clock.AddMilliseconds(200);
	}
	Check(timer.Laps.Count == 2 && !timer.Laps[1].Valid && timer.Laps[1].Why == "missed CP1" && timer.Laps[1].Splits[0] == null, "lap circuit: a lap that misses a checkpoint is timed but doesn't count (missed CP1)");
	Check(timer.PersonalBest?.Number == 1, "lap circuit: a lap that doesn't count never becomes the best");
	// A respawn: a jump of kilometers ends the lap under way without a time.
	timer.Feed(Vec.Scale(Vec.Normalise(new Vec3(R, 5, 5)), R), "planet", clock);
	Check(timer.State == LapState.Waiting && timer.Note != null && timer.Laps.Count == 2, "lap circuit: a jump between readings stops the lap without a time");
	Check(LapTimer.Clock(72345) == "01'12\"345" && LapTimer.Delta(-412) == "-0\"412" && LapTimer.Delta(1005) == "+1\"005", "lap circuit: times read 01'12\"345 and differences -0\"412");
	Check(RouteFile.TryRead(RouteFile.Write(loop), out var loopBack, out _) && loopBack!.Points[0].Gate?.Kind == RouteGate.Start && loopBack.Points[2].Gate?.WidthM == 40 && loopBack.Points[1].Gate == null, "lap circuit: gates are kept in the route file");
	// Driven the wrong way, the start line doesn't count.
	var wrongWay = new LapTimer(circuit!, null);
	clock = lapT0;
	for (double a = 20; a >= -400; a -= 1) { wrongWay.Feed(On(a), "planet", clock); clock = clock.AddMilliseconds(200); }
	Check(wrongWay.Laps.Count == 0 && wrongWay.State == LapState.Waiting, "lap circuit: driving the wrong way through the line starts nothing");

	// The stopwatch on its own keys (no route): start, lap, lap, stop; the best lap; reset.
	var sw = new LapStopwatch();
	var st = lapT0;
	Check(!sw.Active && sw.LapMs(st) == null, "stopwatch: nothing to show until started");
	sw.StartStop(st);
	Check(sw.Running && sw.LapMs(st.AddMilliseconds(1234)) == 1234, "stopwatch: runs from Start");
	sw.Lap(st = st.AddMilliseconds(41207));
	sw.Lap(st = st.AddMilliseconds(39884));
	string stopped = sw.StartStop(st = st.AddMilliseconds(40512));
	Check(!sw.Running && sw.Laps.Select(l => l.Ms).SequenceEqual(new long[] { 41207, 39884, 40512 }) && sw.PersonalBest!.Number == 2 && stopped == "Stopwatch stopped: 00'40\"512", "stopwatch: Lap keeps a lap and carries on, Stop keeps the last one; best is lap 2");
	sw.StartStop(st = st.AddSeconds(30));
	Check(sw.Running && sw.LapMs(st.AddMilliseconds(500)) == 500 && sw.Laps.Count == 3, "stopwatch: Start again begins a new lap (the time stopped isn't counted)");
	sw.Reset();
	Check(!sw.Active && sw.Laps.Count == 0, "stopwatch: Reset clears it");

	// A start/finish ring (a sphere of 25 m around the point): a lap starts on coming into it, not while you sit in it.
	var ringLoop = loop.Clone();
	ringLoop.Points[0].Gate = new RouteGate { Kind = RouteGate.Start, Shape = RouteGate.Ring, RadiusM = 25 };
	ringLoop.Points[2].Gate = new RouteGate { Kind = RouteGate.Checkpoint, Shape = RouteGate.Ring, RadiusM = 25 };
	ringLoop.Points[4].Gate = new RouteGate { Kind = RouteGate.Checkpoint, Shape = RouteGate.Ring, RadiusM = 25 };
	var ringTimer = new LapTimer(LapCircuit.From(ringLoop)!, null);
	clock = lapT0;
	for (int k = 0; k < 30; k++) { ringTimer.Feed(On(0), "planet", clock); clock = clock.AddMilliseconds(200); }
	Check(ringTimer.State == LapState.Waiting && ringTimer.Laps.Count == 0, "start ring: sitting inside it starts nothing");
	for (double a = -20; a <= 740; a += 1) { ringTimer.Feed(On(a), "planet", clock); clock = clock.AddMilliseconds(200); }
	Check(ringTimer.Laps.Count == 2 && ringTimer.Laps.All(l => l.Valid && Math.Abs(l.Ms - 72000) < 400 && l.Splits.All(x => x is long)), "start ring: a lap each time you come into it, checkpoint rings split it (" + string.Join(", ", ringTimer.Laps.Select(l => l.Ms)) + " ms)");
}

// The Route Map as a globe.
{
	Vec3 centre = GlobeProjection.Place(20, 40, 295);
	var mid = GlobeProjection.Project(centre, centre);
	Check(Math.Abs(mid.Right) < 1e-9 && Math.Abs(mid.Up) < 1e-9 && mid.Front, "globe: the center is in the middle, facing you");
	var north = GlobeProjection.Project(centre, GlobeProjection.Place(25, 40, 295));
	var east = GlobeProjection.Project(centre, GlobeProjection.Place(20, 45, 295));
	Check(north.Up > 20 && Math.Abs(north.Right) < 1e-9 && east.Right > 20, "globe: north is up and east is right");
	Check(!GlobeProjection.Project(centre, Vec.Scale(centre, -1)).Front, "globe: the opposite side is behind");
	Vec3 spot = GlobeProjection.Place(-15, 70, 295);
	var seen = GlobeProjection.Project(centre, spot);
	Check(seen.Front && Vec.Distance(GlobeProjection.Unproject(centre, seen.Right, seen.Up, 295)!.Value, spot) < 1e-6, "globe: a click gives back the spot drawn there");
	Check(GlobeProjection.Unproject(centre, 300, 0, 295) == null, "globe: a click beside it is off the ground");
	var arc = GlobeProjection.Arc(GlobeProjection.Place(0, 0, 295), GlobeProjection.Place(0, 90, 297));
	Check(arc.Count == 46 && arc.All(p => Vec.Length(p) > 294.99 && Vec.Length(p) < 297.01) && Math.Abs(arc[23].Z) < 1e-9, "globe: a line follows the ground, not through it");
	Vec3 pole = new Vec3(0, 0, 295);
	Check(double.IsFinite(GlobeProjection.Project(pole, spot).Right) && GlobeProjection.Arc(spot, spot).Count == 2, "globe: the pole, and two marks in one place, are fine");
}

ShapeChecks.Run(Check);
MapToolChecks.Run(Check);
CommunityChecks.Run(Check);
EditingChecks.Run(Check);
PlacementChecks.Run(Check);
BoundaryChecks.Run(Check);
LayerChecks.Run(Check);
ReplayChecks.Run(Check);
ReplayFileChecks.Run(Check);
InputChecks.Run(Check);

Console.WriteLine($"{checks - failures} of {checks} route checks passed");
return failures == 0 ? 0 : 1;
