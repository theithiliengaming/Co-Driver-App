using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Uplink.Navigation;

namespace Uplink.Panel.ViewModels;

public sealed class NavTargetViewModel : ObservableObject
{
	[ObservableProperty]
	private string _fix = "—";

	public required NavPoint Point { get; init; }

	/// <summary>Set when the point is from the racer's route layer: how to draw it.</summary>
	public RouteTarget? Route { get; init; }

	/// <summary>Straight-line distance in km, once there is a position.</summary>
	public double? StraightKm { get; set; }

	/// <summary>Angle from where the camera looks to this point (degrees, positive = right), when the view is known.</summary>
	public double? ViewAngleDeg { get; set; }

	/// <summary>How bright a route marker is drawn (1 = full), from My Routes ▸ Marker brightness.</summary>
	public double Opacity { get; set; } = 1.0;

	/// <summary>A route point drawn fainter than full while driving.</summary>
	public bool Faded => Opacity < 0.999;

	/// <summary>The next point on the racer's route.</summary>
	public bool IsNext { get; set; }

	public string Name => Point.Name;

	public string Where
	{
		get
		{
			NavFrame frame = Point.Frame;
			if (MapNavPoints.IsFromMap(Point))
			{
				return "map · " + Point.Comment;
			}
			if (RouteTargets.IsFromRoute(Point))
			{
				return "route · " + Point.Comment;
			}
			if (PartyMembers.IsParty(Point))
			{
				return "party · " + Point.Comment;
			}
			if (!LobbyRacers.IsRacer(Point))
			{
				return frame switch
				{
					NavFrame.Local => "local · " + Point.Container, 
					NavFrame.LatLon => "lat/long · " + Point.Container, 
					_ => "global", 
				};
			}
			return "racer · " + Point.Comment;
		}
	}

	/// <summary>A Co-Driver party member: how they are drawn (colour, name, role). Null for everything else.</summary>
	public PartyLook? Party { get; set; }

	public ScreenPoint? Screen { get; set; }

	public bool Near { get; set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Fix
	{
		get
		{
			return _fix;
		}
		[MemberNotNull("_fix")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_fix, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Fix);
				_fix = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Fix);
			}
		}
	}
}
