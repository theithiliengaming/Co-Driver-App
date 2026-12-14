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

	/// <summary>A route point drawn faint while driving (not the next one, not near).</summary>
	public bool Faded { get; set; }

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
