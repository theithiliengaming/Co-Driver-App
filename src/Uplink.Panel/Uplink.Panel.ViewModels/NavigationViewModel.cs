using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel.ViewModels;

public sealed class NavigationViewModel : ObservableObject
{
	private readonly SavedPointStore _points;

	private readonly Func<bool> _on;

	private readonly Func<string> _session;

	private readonly MarkerSmoother _smoother = new MarkerSmoother();

	[ObservableProperty]
	private string _mapText = "";

	[ObservableProperty]
	private string? _fixWarning;

	[ObservableProperty]
	private string _container = "—";

	[ObservableProperty]
	private string _latitude = "—";

	[ObservableProperty]
	private string _longitude = "—";

	[ObservableProperty]
	private string _height = "—";

	[ObservableProperty]
	private string _heading = "—";

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanSave")]
	private bool _hasFix;

	[CompilerGenerated]
	private Action? TargetsChanged;

	[ObservableProperty]
	private string? _status;

	[ObservableProperty]
	private string _newName = "";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? saveHereCommand;

	public Func<IReadOnlyDictionary<string, ContainerFrame>> Frames { get; init; } = () => new Dictionary<string, ContainerFrame>();

	public Func<PositionSample?> Latest { get; init; } = () => (PositionSample?)null;

	public Func<(int Width, int Height)> Viewport { get; init; } = () => (Width: 0, Height: 0);

	public Func<NavigationMaps.Choice> Map { get; init; } = () => new NavigationMaps.Choice(null, "no track");

	public Func<IReadOnlyList<NavPoint>> Others { get; init; } = () => Array.Empty<NavPoint>();

	/// <summary>For a party member's target ("party:&lt;uuid&gt;"): their colour, name and role on this screen.</summary>
	public Func<string, PartyLook?> PartyLookFor { get; init; } = (string _) => null;

	/// <summary>The racer's own route layer for the track being navigated (My Routes), already filtered to the track.</summary>
	public Func<MapDefinition?, IReadOnlyList<RouteTarget>> Route { get; init; } = (MapDefinition? _) => Array.Empty<RouteTarget>();

	/// <summary>Which route points are bright while driving, and the "near" distance in km.</summary>
	public Func<(RouteFocus Focus, double Km)> RouteFocusSetting { get; init; } = () => (RouteFocus.All, 0.0);

	/// <summary>How bright the other route markers are (next N points, distance bands, checkpoints and obstacles).</summary>
	public Func<MarkerBrightness> RouteBrightnessSetting { get; init; } = () => MarkerBrightness.Default;

	/// <summary>Whether route markers carry only their name and distance (details in the top banner).</summary>
	public Func<bool> RouteShortLabelsSetting { get; init; } = () => false;

	/// <summary>Short route marker labels are on (read by the overlay).</summary>
	public bool RouteShortLabels { get; private set; }

	/// <summary>The route layer's name for the navigation card, when one is drawn.</summary>
	public Func<MapDefinition?, string?> RouteLabel { get; init; } = (MapDefinition? _) => null;

	public Func<bool> SurfaceDistance { get; init; } = () => false;

	public LiveAlignment Alignment { get; private set; } = new LiveAlignment((string _) => (ContainerFrame?)null);

	public (int Graded, int Suspect) Agreement => (Graded: Alignment.Graded, Suspect: Alignment.Suspect);

	public bool CanSave
	{
		get
		{
			if (HasFix)
			{
				return _on();
			}
			return false;
		}
	}

	public List<NavTargetViewModel> Targets { get; } = new List<NavTargetViewModel>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MapText
	{
		get
		{
			return _mapText;
		}
		[MemberNotNull("_mapText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_mapText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MapText);
				_mapText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MapText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? FixWarning
	{
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_fixWarning, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FixWarning);
				_fixWarning = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FixWarning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Container
	{
		get
		{
			return _container;
		}
		[MemberNotNull("_container")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_container, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Container);
				_container = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Container);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Latitude
	{
		get
		{
			return _latitude;
		}
		[MemberNotNull("_latitude")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_latitude, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Latitude);
				_latitude = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Latitude);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Longitude
	{
		get
		{
			return _longitude;
		}
		[MemberNotNull("_longitude")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_longitude, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Longitude);
				_longitude = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Longitude);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Height
	{
		get
		{
			return _height;
		}
		[MemberNotNull("_height")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_height, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Height);
				_height = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Height);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Heading
	{
		get
		{
			return _heading;
		}
		[MemberNotNull("_heading")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_heading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Heading);
				_heading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Heading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasFix
	{
		get
		{
			return _hasFix;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasFix, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasFix);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanSave);
				_hasFix = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasFix);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanSave);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Status
	{
		get
		{
			return _status;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_status, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Status);
				_status = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Status);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NewName
	{
		get
		{
			return _newName;
		}
		[MemberNotNull("_newName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_newName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NewName);
				_newName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NewName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SaveHereCommand => saveHereCommand ?? (saveHereCommand = new RelayCommand(SaveHere));

	public NavigationViewModel(SavedPointStore points, Func<bool> on, Func<string> session)
	{
		_points = points;
		_on = on;
		_session = session;
	}

	/// <summary>
	/// The sample with a local position on the body the racer is on. If the HUD's local line was not read, it is
	/// worked out from the global position (see <see cref="LocalFix"/>), so a mark never drifts with the body.
	/// </summary>
	public PositionSample WithLocal(PositionSample sample, out bool inferred)
	{
		return LocalFix.Apply(sample, Frames(), Alignment.Best, out inferred);
	}

	public void UseFrames(IReadOnlyDictionary<string, ContainerFrame> frames)
	{
		Alignment = new LiveAlignment(frames);
	}

	public void Refresh()
	{
		if (!_on())
		{
			// No navigation track chosen: nothing to navigate to, but where you are is still known, so flight
			// courses, terrain recording, the ground map and marks work on any moon or planet without a map.
			PositionSample? bare = Latest();
			_hereSample = (object)bare != null ? LocalFix.Apply(bare, Frames(), Alignment.Best, out _) : null;
			Clear();
			return;
		}
		PositionSample positionSample = Latest();
		IReadOnlyDictionary<string, ContainerFrame> readOnlyDictionary = Frames();
		// The HUD's local line may be unreadable while the global line is fine: navigate from the local position
		// worked out on the body underneath, so distances, headings and the HUD still work on the ground.
		bool inferredHere = false;
		if ((object)positionSample != null)
		{
			positionSample = LocalFix.Apply(positionSample, readOnlyDictionary, Alignment.Best, out inferredHere);
		}
		_hereSample = positionSample;
		ContainerFrame value = null;
		string text = positionSample?.ContainerClassification;
		if (text != null && text.Length > 0)
		{
			readOnlyDictionary.TryGetValue(text, out value);
		}
		if ((object)positionSample != null && value != null && inferredHere)
		{
			// Worked out from the global line, so there is no second row to cross-check or to align from.
			FixWarning = "local worked out from global - the HUD's local line is not being read";
			value = Alignment.Best(value);
		}
		else if ((object)positionSample != null && value != null)
		{
			DecodeAgreement.Verdict verdict = Alignment.Observe(positionSample);
			object fixWarning;
			if (!verdict.Suspect)
			{
				fixWarning = null;
			}
			else
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(99, 1, invariantCulture);
				handler.AppendLiteral("the two coordinate rows disagree by ");
				handler.AppendFormatted(verdict.DisagreementMetres, "N0");
				handler.AppendLiteral(" m - one of them ");
				handler.AppendLiteral("was misread, so this fix is not navigated from");
				fixWarning = string.Create(invariantCulture, ref handler);
			}
			FixWarning = (string?)fixWarning;
			if (verdict.Suspect)
			{
				Clear();
				return;
			}
			value = Alignment.Best(value);
		}
		else
		{
			FixWarning = null;
		}
		UpdatePosition(positionSample, value);
		Rebuild(positionSample, value, readOnlyDictionary);
	}

	private void Clear()
	{
		string text = (Heading = "—");
		string text3 = (Height = text);
		string text5 = (Longitude = text3);
		string container = (Latitude = text5);
		Container = container;
		HasFix = false;
		RouteNext = null;
		RouteTurn = null;
		RouteNextText = "";
		if (Targets.Count > 0)
		{
			Targets.Clear();
			TargetsChanged?.Invoke();
		}
	}

	private void UpdatePosition(PositionSample? sample, ContainerFrame? here)
	{
		HasFix = sample?.HasPosition ?? false;
		string text5;
		string container;
		if ((object)sample == null || !HasFix)
		{
			string text = (Heading = "—");
			string text3 = (Height = text);
			text5 = (Longitude = text3);
			container = (Latitude = text5);
			Container = container;
			return;
		}
		string containerName = sample.ContainerName;
		Container = ((containerName != null && containerName.Length > 0) ? (containerName + "  (" + sample.ContainerClassification + ")") : (sample.ContainerClassification ?? "open space"));
		string heading;
		if (here != null)
		{
			Vec3? local = sample.Local;
			if (local.HasValue)
			{
				Vec3 valueOrDefault = local.GetValueOrDefault();
				Geographic geographic = Geodetic.ToGeographic(valueOrDefault, here.RadiusKm);
				Latitude = Degrees(geographic.LatitudeDegrees);
				Longitude = Degrees(geographic.LongitudeDegrees);
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				IFormatProvider provider = invariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 1, invariantCulture);
				handler.AppendFormatted(geographic.HeightMetres, "N0");
				handler.AppendLiteral(" m");
				Height = string.Create(provider, ref handler);
				double? yaw = sample.Yaw;
				if (yaw.HasValue)
				{
					double valueOrDefault2 = yaw.GetValueOrDefault();
					yaw = sample.Pitch;
					if (yaw.HasValue)
					{
						double valueOrDefault3 = yaw.GetValueOrDefault();
						yaw = sample.Roll;
						if (yaw.HasValue)
						{
							double valueOrDefault4 = yaw.GetValueOrDefault();
							LookDirection? lookDirection = CameraDirection.Over(valueOrDefault, valueOrDefault3, valueOrDefault4, valueOrDefault2, here.AngleAt(sample.TimestampUtc));
							if (lookDirection.HasValue)
							{
								LookDirection valueOrDefault5 = lookDirection.GetValueOrDefault();
								invariantCulture = CultureInfo.InvariantCulture;
								IFormatProvider provider2 = invariantCulture;
								DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(1, 1, invariantCulture);
								handler2.AppendFormatted(valueOrDefault5.HeadingDegrees, "000");
								handler2.AppendLiteral("°");
								heading = string.Create(provider2, ref handler2);
								goto IL_020d;
							}
						}
					}
				}
				heading = "—";
				goto IL_020d;
			}
		}
		text5 = (Height = "—");
		container = (Longitude = text5);
		Latitude = container;
		Heading = "no body";
		return;
		IL_020d:
		Heading = heading;
	}

	private void Rebuild(PositionSample? sample, ContainerFrame? here, IReadOnlyDictionary<string, ContainerFrame> frames)
	{
		Targets.Clear();
		NavigationMaps.Choice choice = Map();
		MapDefinition map = choice.Map;
		string mapText = (((object)map != null) ? (map.Name + "  ·  " + choice.Source) : choice.Source);
		string routeLabel = RouteLabel(map);
		MapText = (routeLabel == null) ? mapText : (mapText + "  +  " + routeLabel);
		List<NavPoint> list = new List<NavPoint>();
		list.AddRange(MapNavPoints.From(choice.Map));
		Dictionary<string, RouteTarget> routeStyles = new Dictionary<string, RouteTarget>(StringComparer.Ordinal);
		foreach (RouteTarget routeTarget in Route(map))
		{
			if (routeStyles.TryAdd(routeTarget.Point.Id, routeTarget))
			{
				list.Add(routeTarget.Point);
			}
		}
		list.AddRange(from p in _points.InSession(_session())
			where p.Shown
			select p);
		list.AddRange(Others());
		(int, int) tuple = Viewport();
		int item = tuple.Item1;
		int item2 = tuple.Item2;
		List<(NavTargetViewModel, double)> list2 = new List<(NavTargetViewModel, double)>();
		using (List<NavPoint>.Enumerator enumerator = list.GetEnumerator())
		{
			NavTargetViewModel navTargetViewModel;
			double num;
			for (; enumerator.MoveNext(); list2.Add((navTargetViewModel, num)))
			{
				NavPoint current = enumerator.Current;
				navTargetViewModel = new NavTargetViewModel
				{
					Point = current,
					Route = routeStyles.GetValueOrDefault(current.Id),
					Party = PartyLookFor(current.Id)
				};
				num = 1.7976931348623157E+308;
				double num2 = 1.7976931348623157E+308;
				frames.TryGetValue(current.Container, out ContainerFrame value);
				if (value != null)
				{
					value = Alignment.Best(value);
				}
				DateTime? dateTime = sample?.TimestampUtc;
				DateTime valueOrDefault;
				Vec3 valueOrDefault2;
				Vec3 valueOrDefault3;
				ContainerFrame containerFrame;
				Vec3 toLocalKm;
				Vec3 fromLocalKm;
				if (dateTime.HasValue)
				{
					valueOrDefault = dateTime.GetValueOrDefault();
					Vec3? global = sample.Global;
					if (global.HasValue)
					{
						valueOrDefault2 = global.GetValueOrDefault();
						global = NavPoints.GlobalAt(current, value, valueOrDefault);
						if (global.HasValue)
						{
							valueOrDefault3 = global.GetValueOrDefault();
							if (value != null && value.RadiusKm > 0.0)
							{
								containerFrame = value;
								toLocalKm = containerFrame.GlobalToLocal(valueOrDefault3, valueOrDefault);
								if (here != null && here.Classification == containerFrame.Classification)
								{
									global = sample.Local;
									if (global.HasValue)
									{
										Vec3 valueOrDefault4 = global.GetValueOrDefault();
										fromLocalKm = valueOrDefault4;
										goto IL_020b;
									}
								}
								fromLocalKm = containerFrame.GlobalToLocal(valueOrDefault2, valueOrDefault);
								goto IL_020b;
							}
							num = (num2 = SurfaceNavigation.OpenSpace(valueOrDefault2, valueOrDefault3));
							navTargetViewModel.Fix = Distance(num) + "  ·  direct";
							goto IL_0301;
						}
					}
				}
				navTargetViewModel.Fix = ((value == null && current.Container.Length > 0) ? "container unknown" : "no position yet");
				continue;
				IL_0301:
				navTargetViewModel.StraightKm = num2;
				navTargetViewModel.Near = num2 * 1000.0 < 15.0;
				if (sample.Pitch.HasValue && sample.Yaw.HasValue)
				{
					Vec3 camera = ScreenProjection.ToCameraAxes(Vec.Sub(valueOrDefault3, valueOrDefault2), sample.Pitch.Value, sample.Roll.GetValueOrDefault(), sample.Yaw.Value);
					navTargetViewModel.ViewAngleDeg = Math.Atan2(camera.X, camera.Y) * 180.0 / Math.PI;
				}
				if (navTargetViewModel.Near || item <= 0 || item2 <= 0)
				{
					continue;
				}
				double? fov = sample.Fov;
				if (!fov.HasValue)
				{
					continue;
				}
				double valueOrDefault5 = fov.GetValueOrDefault();
				fov = sample.Pitch;
				if (fov.HasValue)
				{
					double valueOrDefault6 = fov.GetValueOrDefault();
					fov = sample.Yaw;
					if (fov.HasValue)
					{
						double valueOrDefault7 = fov.GetValueOrDefault();
						navTargetViewModel.Screen = _smoother.Smooth(current.Id, ScreenProjection.Project(valueOrDefault2, valueOrDefault3, valueOrDefault6, sample.Roll.GetValueOrDefault(), valueOrDefault7, valueOrDefault5, item, item2), valueOrDefault, item);
					}
				}
				continue;
				IL_020b:
				SurfaceFix surfaceFix = SurfaceNavigation.Between(fromLocalKm, toLocalKm, containerFrame.RadiusKm);
				num2 = surfaceFix.StraightKm;
				bool flag = SurfaceDistance();
				num = (flag ? surfaceFix.SurfaceKm : surfaceFix.StraightKm);
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(13, 4, invariantCulture);
				handler.AppendFormatted(Distance(num));
				handler.AppendFormatted(flag ? " surface" : "");
				handler.AppendLiteral("  ·  ");
				handler.AppendFormatted(surfaceFix.HeadingDegrees, "000");
				handler.AppendLiteral("°  ·  ");
				handler.AppendFormatted(surfaceFix.ClimbMetres, "+#;-#;0");
				handler.AppendLiteral(" m");
				navTargetViewModel.Fix = string.Create(invariantCulture, ref handler);
				goto IL_0301;
			}
		}
		foreach (var item4 in list2.OrderBy(((NavTargetViewModel Vm, double Sort) t) => t.Sort))
		{
			NavTargetViewModel item3 = item4.Item1;
			Targets.Add(item3);
		}
		_smoother.Keep((from t in Targets
			where t.Screen.HasValue
			select t.Point.Id).ToHashSet(StringComparer.Ordinal));
		UpdateRouteNext();
		UpdateMapHeading();
		TargetsChanged?.Invoke();
	}

	private readonly NavMapHeading _mapHeading = new NavMapHeading();

	/// <summary>Where the racer is, local to the body underneath (km), for the Nav Map. Null off a body or without a fix.</summary>
	public Vec3? HereLocal => _hereSample?.Local;

	/// <summary>The body the racer is on (its container), for the Nav Map.</summary>
	public string? HereContainer => _hereSample?.ContainerClassification;

	/// <summary>Which way is up on the Nav Map: compass degrees of travel, or of the camera when standing still.</summary>
	public double? MapHeadingDeg { get; private set; }

	/// <summary>
	/// The camera's compass heading, worked out straight from this reading's camera angles (as the overlay markers are),
	/// so it turns the moment you do. Null when the reading has no camera angles or the moon or planet isn't known.
	/// </summary>
	public double? CameraHeadingDeg { get; private set; }

	/// <summary>
	/// A flight course's gates (and ceilings and floors) as outlines on the game: sphere gates as circles facing you,
	/// plane gates as their rectangles. Only those within <paramref name="maxKm"/> (and always the next one).
	/// </summary>
	public IReadOnlyList<Uplink.Navigation.Flight.GateOutline> GateOutlines(Uplink.Navigation.Flight.FlightCourse course, Uplink.Navigation.Flight.FlightProgress? progress, bool limits, double maxKm = 8.0)
	{
		var list = new List<Uplink.Navigation.Flight.GateOutline>();
		PositionSample? s = _hereSample;
		if (s?.Global is not Vec3 cam || s.Pitch is not double pitch || s.Yaw is not double yaw || s.Fov is not double fov) return list;
		var (w, h) = Viewport();
		if (w <= 0 || h <= 0) return list;
		double roll = s.Roll.GetValueOrDefault();
		Func<Vec3, Vec3> toGlobal;
		if (course.IsLocal)
		{
			if (!Frames().TryGetValue(course.Container, out ContainerFrame? frame) || !string.Equals(s.ContainerClassification, course.Container, StringComparison.OrdinalIgnoreCase)) return list;
			DateTime at = s.TimestampUtc;
			toGlobal = p => frame.LocalToGlobal(p, at);
		}
		else toGlobal = p => p;
		string? nextId = progress?.NextPass?.GateId;
		var ahead = new HashSet<string>(StringComparer.Ordinal);
		if (progress != null) for (int i = progress.Next; i < progress.Sequence.Count; i++) ahead.Add(progress.Sequence[i].GateId);
		foreach (var gate in course.Gates)
		{
			Vec3 g = toGlobal(gate.At);
			double km = Vec.Distance(cam, g);
			bool next = gate.Id == nextId;
			if (km > maxKm && !next) continue;
			var pts = gate.Shape == Uplink.Navigation.Flight.GateShapes.Plane
				? Uplink.Navigation.Flight.FlightGateOutline.Plane(gate, course.IsLocal, toGlobal, cam, pitch, roll, yaw, fov, w, h)
				: Uplink.Navigation.Flight.FlightGateOutline.Sphere(gate.At, gate.RadiusM, toGlobal, cam, pitch, roll, yaw, fov, w, h);
			var centre = ScreenProjection.Project(cam, g, pitch, roll, yaw, fov, w, h);
			list.Add(new Uplink.Navigation.Flight.GateOutline(gate.Id, gate.Name.Length > 0 ? gate.Name : gate.Id, gate.Shape, pts, centre, km, next, progress != null && !ahead.Contains(gate.Id)));
		}
		if (limits && course.IsLocal)
			foreach (var limit in course.Limits)
			{
				double km = Vec.Distance(cam, toGlobal(limit.At));
				if (km > maxKm + limit.RadiusM / 1000.0) continue;
				var pts = Uplink.Navigation.Flight.FlightGateOutline.Limit(limit, toGlobal, cam, pitch, roll, yaw, fov, w, h);
				list.Add(new Uplink.Navigation.Flight.GateOutline(limit.Id, limit.Name, limit.Kind, pts, new ScreenPoint(double.NaN, double.NaN, 0, false), km, false, false));
			}
		return list;
	}

	/// <summary>The heading tape's heading: the camera's (instant) when chosen and known, else the direction of travel.</summary>
	public double? TapeHeadingDeg(bool camera) => camera && CameraHeadingDeg is double c ? c : MapHeadingDeg;

	private double? DirectCameraHeading(PositionSample here, Vec3 at)
	{
		if (here.Pitch is not double pitch || here.Yaw is not double yaw || here.ContainerClassification is not { } container) return null;
		if (!Frames().TryGetValue(container, out ContainerFrame? frame) || Vec.Length(at) <= 0) return null;
		// A point 1 km north of you, seen through the camera: how far right of the view it is gives the camera's heading.
		Vec3 north = NavMapProjection.Unproject(at, 0.0, 1.0, Vec.Length(at));
		Vec3 delta = Vec.Sub(frame.LocalToGlobal(north, here.TimestampUtc), frame.LocalToGlobal(at, here.TimestampUtc));
		Vec3 cam = ScreenProjection.ToCameraAxes(delta, pitch, here.Roll.GetValueOrDefault(), yaw);
		// Straight up, seen through the camera: the view's real pitch and bank, for the Dashes plugin's artificial horizon.
		Vec3 above = Vec.Sub(frame.LocalToGlobal(new Vec3(at.X + at.X / Vec.Length(at), at.Y + at.Y / Vec.Length(at), at.Z + at.Z / Vec.Length(at)), here.TimestampUtc), frame.LocalToGlobal(at, here.TimestampUtc));
		Vec3 up = ScreenProjection.ToCameraAxes(above, pitch, here.Roll.GetValueOrDefault(), yaw);
		if (here.Roll.HasValue) DashHost.View(up.X, up.Y, up.Z);
		if (Math.Abs(cam.X) + Math.Abs(cam.Y) < 1e-9) return null;
		return NavMapHeading.CameraHeading(at, north, Math.Atan2(cam.X, cam.Y) * 180.0 / Math.PI);
	}

	private void UpdateMapHeading()
	{
		PositionSample here = _hereSample;
		if ((object)here == null || !here.Local.HasValue || string.IsNullOrEmpty(here.ContainerClassification))
		{
			MapHeadingDeg = null;
			CameraHeadingDeg = null;
			return;
		}
		Vec3 at = here.Local.Value;
		DashHost.Moved(at.X, at.Y, at.Z, here.ContainerClassification, here.TimestampUtc);
		PluginRuntime.Moved(here);
		CameraHeadingDeg = DirectCameraHeading(here, at);
		// The camera's heading, from the nearest point on this body whose camera angle is known.
		double? camera = null;
		foreach (NavTargetViewModel t in Targets.Where((NavTargetViewModel t) => t.ViewAngleDeg.HasValue && t.Point.Container == here.ContainerClassification && t.Point.Frame == NavFrame.Local).OrderBy((NavTargetViewModel t) => t.StraightKm ?? double.MaxValue))
		{
			camera = NavMapHeading.CameraHeading(at, new Vec3(t.Point.X, t.Point.Y, t.Point.Z), t.ViewAngleDeg);
			if (camera.HasValue)
			{
				break;
			}
		}
		MapHeadingDeg = _mapHeading.Update(at, here.ContainerClassification, here.TimestampUtc, camera);
	}

	private readonly RouteProgress _routeProgress = new RouteProgress();

	private readonly TurnGuide _turnGuide = new TurnGuide();

	private PositionSample? _hereSample;

	/// <summary>Which way to turn for the next route point (the turn arrow panel), or null.</summary>
	public TurnReading? RouteTurn { get; private set; }

	private void UpdateRouteTurn()
	{
		RouteTurn = null;
		RouteNext next = RouteNext;
		PositionSample here = _hereSample;
		if (next == null || (object)here == null || !here.Local.HasValue || here.ContainerClassification != next.Target.Point.Container)
		{
			return;
		}
		NavPoint target = next.Target.Point;
		double? view = Targets.FirstOrDefault((NavTargetViewModel t) => t.Point.Id == target.Id)?.ViewAngleDeg;
		RouteTurn = _turnGuide.Update(here.Local.Value, target.Container, here.TimestampUtc, new Vec3(target.X, target.Y, target.Z), view);
	}

	private string _routeNextText = "";

	/// <summary>The next point on the racer's route and its note, for the overlay's banner. Null when no route is drawn.</summary>
	public RouteNext? RouteNext { get; private set; }

	/// <summary>Obstacles tied to the next waypoint, in route order, with how far each is (for the Notes panel).</summary>
	public IReadOnlyList<(RouteTarget Target, double? Km)> RouteObstacles { get; private set; } = Array.Empty<(RouteTarget, double?)>();

	/// <summary>True when every point on the route has been passed.</summary>
	public bool RouteFinished { get; private set; }

	/// <summary>One line for the navigation card: the next route point, how far, and its note when close.</summary>
	public string RouteNextText
	{
		get
		{
			return _routeNextText;
		}
		private set
		{
			if (_routeNextText != value)
			{
				_routeNextText = value;
				OnPropertyChanged("RouteNextText");
			}
		}
	}

	public void ResetRouteProgress()
	{
		_routeProgress.Reset();
	}

	/// <summary>Moves the NEXT point on or back by hand (the route hotkeys). Returns what is next now, for the HUD.</summary>
	public string StepRoute(int by)
	{
		if (!_routeProgress.Step(by))
		{
			return (RouteNext == null) ? "no route to step through" : ((by > 0) ? "already at the last point" : "already at the first point");
		}
		Refresh();
		return (RouteNext == null) ? "route: every point passed" : ("route: next is " + RouteNext.Target.Point.Name);
	}

	private void UpdateRouteNext()
	{
		// Only waypoints are driven to in order; obstacles that are not waypoints are just drawn (see RouteTies).
		List<(RouteTarget, double?)> ordered = (from t in Targets
			where t.Route != null && t.Route.Waypoint
			orderby t.Route.Order
			select (t.Route, t.StraightKm)).ToList();
		if (ordered.Count == 0)
		{
			RouteObstacles = Array.Empty<(RouteTarget, double?)>();
			RouteTurn = null;
			RouteNext = null;
			RouteFinished = false;
			RouteNextText = "";
			return;
		}
		RouteNext = _routeProgress.Update(ordered);
		RouteFinished = _routeProgress.Finished;
		UpdateRouteTurn();
		RouteShortLabels = RouteShortLabelsSetting();
		(RouteFocus focus, double focusKm) = RouteFocusSetting();
		MarkerBrightness brightness = RouteBrightnessSetting();
		string nextId = RouteNext?.Target.Point.Id;
		int nextIndex = ordered.FindIndex(((RouteTarget, double?) o) => o.Item1.Point.Id == nextId);
		Dictionary<string, int> indexOf = new Dictionary<string, int>(StringComparer.Ordinal);
		for (int i = 0; i < ordered.Count; i++)
		{
			indexOf[ordered[i].Item1.Point.Id] = i;
		}
		Dictionary<string, double> waypointOpacity = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (NavTargetViewModel target in Targets)
		{
			if (target.Route != null && target.Route.Waypoint)
			{
				target.IsNext = target.Point.Id == nextId;
				int? stepsAhead = (nextIndex >= 0 && indexOf.TryGetValue(target.Point.Id, out int at) && at >= nextIndex) ? (at - nextIndex) : null;
				target.Opacity = brightness.OpacityOf(focus, focusKm, stepsAhead, target.StraightKm, target.Route.Icon);
				waypointOpacity[target.Point.Id] = target.Opacity;
			}
		}
		foreach (NavTargetViewModel target in Targets)
		{
			if (target.Route != null && !target.Route.Waypoint)
			{
				// A tied obstacle is exactly as bright as the brightest waypoint it shows with.
				target.IsNext = false;
				double tied = -1.0;
				foreach (string id in target.Route.ShowsWith)
				{
					if (waypointOpacity.TryGetValue(id, out double o) && o > tied)
					{
						tied = o;
					}
				}
				target.Opacity = (tied >= 0.0) ? tied : brightness.OpacityOf(focus, focusKm, null, target.StraightKm, target.Route.Icon);
			}
		}
		List<RouteTarget> tiedToNext = RouteTies.ObstaclesFor(from t in Targets
			where t.Route != null
			select t.Route, RouteNext?.Target.Point.Id);
		RouteObstacles = tiedToNext.Select((RouteTarget o) => (o, Targets.FirstOrDefault((NavTargetViewModel t) => t.Route == o)?.StraightKm)).ToList();
		RouteNextText = RouteNextLine(RouteNext, RouteFinished, Targets);
	}

	public static string RouteNextLine(RouteNext? next, bool finished, IEnumerable<NavTargetViewModel> targets)
	{
		if (next == null)
		{
			return finished ? "Route: every point passed" : "";
		}
		string fix = targets.FirstOrDefault((NavTargetViewModel t) => t.Point.Id == next.Target.Point.Id)?.Fix ?? "";
		string line = "Next " + next.Target.Point.Name + "  ·  " + fix;
		if (next.Approaching && next.Target.Note.Length > 0)
		{
			line = line + "  —  " + next.Target.Note;
		}
		return line;
	}

	private static string Distance(double km)
	{
		IFormatProvider invariantCulture;
		if (!(km < 1.0))
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 1, invariantCulture);
			handler.AppendFormatted(km, "N1");
			handler.AppendLiteral(" km");
			return string.Create(provider, ref handler);
		}
		invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider2 = invariantCulture;
		DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(2, 1, invariantCulture);
		handler2.AppendFormatted(km * 1000.0, "N0");
		handler2.AppendLiteral(" m");
		return string.Create(provider2, ref handler2);
	}

	private static string Degrees(double value)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 1, invariantCulture);
		handler.AppendFormatted(value, "0.0000");
		handler.AppendLiteral("°");
		return string.Create(invariantCulture, ref handler);
	}

	[RelayCommand]
	private void SaveHere()
	{
		PositionSample positionSample = Latest();
		if ((object)positionSample == null || !positionSample.HasPosition || !_on())
		{
			Status = "no position to save";
			return;
		}
		string text = NewName.Trim();
		if (text.Length == 0)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 1, invariantCulture);
			handler.AppendLiteral("Mark ");
			handler.AppendFormatted(_points.Count + 1);
			text = string.Create(invariantCulture, ref handler);
		}
		positionSample = WithLocal(positionSample, out bool inferred);
		NavPoint navPoint = NavPoints.FromSample(SavedPointStore.NewId(), text, positionSample, _session());
		if (_points.Save(navPoint, out string error))
		{
			NewName = "";
			Status = "saved " + navPoint.Name + (inferred ? " (local worked out from global - the HUD's local line was not readable)" : (navPoint.Frame == NavFrame.Global ? " as global - not on a known planet or moon" : ""));
			Refresh();
		}
		else
		{
			Status = "could not save: " + error;
		}
	}
}
