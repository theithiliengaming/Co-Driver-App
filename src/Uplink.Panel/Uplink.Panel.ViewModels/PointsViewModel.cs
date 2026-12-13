using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;
using Uplink.Navigation;

namespace Uplink.Panel.ViewModels;

public sealed class PointsViewModel : ObservableObject
{
	private readonly SavedPointStore _store;

	private readonly Func<IReadOnlyDictionary<string, ContainerFrame>> _frames;

	private readonly Func<DateTime> _now;

	[ObservableProperty]
	[NotifyPropertyChangedFor("HasSelection", new string[] { "FrameDescription", "AsGlobal", "AsLocal", "AsLatLon" })]
	private NavPoint? _selected;

	[ObservableProperty]
	private string? _status;

	[ObservableProperty]
	private string _editName = "";

	[ObservableProperty]
	private string _editComment = "";

	[ObservableProperty]
	private NavPointKind _editKind;

	[ObservableProperty]
	private NavFrame _editFrame;

	[ObservableProperty]
	private string _editContainer = "";

	[ObservableProperty]
	private string _editX = "";

	[ObservableProperty]
	private string _editY = "";

	[ObservableProperty]
	private string _editZ = "";

	[ObservableProperty]
	private string _editLatitude = "";

	[ObservableProperty]
	private string _editLongitude = "";

	[ObservableProperty]
	private string _editHeight = "";

	[ObservableProperty]
	private bool _editShown = true;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? applyCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<NavFrame?>? convertToCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? reloadCommand;

	public ObservableCollection<NavPoint> Points { get; } = new ObservableCollection<NavPoint>();

	public bool HasSelection => (object)Selected != null;

	public NavPointKind[] Kinds { get; } = Enum.GetValues<NavPointKind>();

	public NavFrame[] Frames { get; } = Enum.GetValues<NavFrame>();

	public string FrameDescription => Selected?.Frame switch
	{
		NavFrame.Global => "system coordinates, kilometres", 
		NavFrame.Local => "relative to the container, kilometres - turns with it", 
		NavFrame.LatLon => "on the container's surface", 
		_ => "", 
	};

	public string AsGlobal => Convert((NavPoint p) =>
	{
		Vec3? vec = NavPoints.GlobalAt(p, FrameFor(p), _now());
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			return $"{Num(valueOrDefault.X)}  {Num(valueOrDefault.Y)}  {Num(valueOrDefault.Z)}   km   (at this instant)";
		}
		return "needs a container this build does not know";
	});

	public string AsLocal => Convert((NavPoint p) =>
	{
		Vec3? vec = NavPoints.LocalAt(p, FrameFor(p), _now());
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			return $"{Num(valueOrDefault.X)}  {Num(valueOrDefault.Y)}  {Num(valueOrDefault.Z)}   km";
		}
		return (p.Frame != NavFrame.Global) ? "container unknown" : "no container to be relative to";
	});

	public string AsLatLon => Convert((NavPoint p) =>
	{
		ContainerFrame containerFrame = FrameFor(p);
		if (containerFrame == null)
		{
			if (p.Frame != NavFrame.Global)
			{
				return "container unknown";
			}
			return "no body";
		}
		Vec3? vec = NavPoints.LocalAt(p, containerFrame, _now());
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			Geographic geographic = Geodetic.ToGeographic(valueOrDefault, containerFrame.RadiusKm);
			return $"{geographic.LatitudeDegrees:0.0000}°  {geographic.LongitudeDegrees:0.0000}°   {geographic.HeightMetres:N0} m";
		}
		return "—";
	});

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public NavPoint? Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			if (!EqualityComparer<NavPoint>.Default.Equals(_selected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Selected);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasSelection);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FrameDescription);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AsGlobal);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AsLocal);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AsLatLon);
				_selected = value;
				OnSelectedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Selected);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasSelection);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FrameDescription);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AsGlobal);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AsLocal);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AsLatLon);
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
	public string EditName
	{
		get
		{
			return _editName;
		}
		[MemberNotNull("_editName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditName);
				_editName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditComment
	{
		get
		{
			return _editComment;
		}
		[MemberNotNull("_editComment")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editComment, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditComment);
				_editComment = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditComment);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public NavPointKind EditKind
	{
		get
		{
			return _editKind;
		}
		set
		{
			if (!EqualityComparer<NavPointKind>.Default.Equals(_editKind, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditKind);
				_editKind = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditKind);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public NavFrame EditFrame
	{
		get
		{
			return _editFrame;
		}
		set
		{
			if (!EqualityComparer<NavFrame>.Default.Equals(_editFrame, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditFrame);
				_editFrame = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditFrame);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditContainer
	{
		get
		{
			return _editContainer;
		}
		[MemberNotNull("_editContainer")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editContainer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditContainer);
				_editContainer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditContainer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditX
	{
		get
		{
			return _editX;
		}
		[MemberNotNull("_editX")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editX, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditX);
				_editX = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditX);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditY
	{
		get
		{
			return _editY;
		}
		[MemberNotNull("_editY")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditY);
				_editY = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditZ
	{
		get
		{
			return _editZ;
		}
		[MemberNotNull("_editZ")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editZ, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditZ);
				_editZ = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditZ);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditLatitude
	{
		get
		{
			return _editLatitude;
		}
		[MemberNotNull("_editLatitude")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editLatitude, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditLatitude);
				_editLatitude = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditLatitude);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditLongitude
	{
		get
		{
			return _editLongitude;
		}
		[MemberNotNull("_editLongitude")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editLongitude, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditLongitude);
				_editLongitude = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditLongitude);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string EditHeight
	{
		get
		{
			return _editHeight;
		}
		[MemberNotNull("_editHeight")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_editHeight, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditHeight);
				_editHeight = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditHeight);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool EditShown
	{
		get
		{
			return _editShown;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_editShown, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EditShown);
				_editShown = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EditShown);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ApplyCommand => applyCommand ?? (applyCommand = new RelayCommand(Apply));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<NavFrame?> ConvertToCommand => convertToCommand ?? (convertToCommand = new RelayCommand<NavFrame?>(ConvertTo));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DeleteCommand => deleteCommand ?? (deleteCommand = new RelayCommand(Delete));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ReloadCommand => reloadCommand ?? (reloadCommand = new RelayCommand(Reload));

	public PointsViewModel(SavedPointStore store, Func<IReadOnlyDictionary<string, ContainerFrame>> frames, Func<DateTime> now)
	{
		_store = store;
		_frames = frames;
		_now = now;
		Reload();
	}

	private string Convert(Func<NavPoint, string> f)
	{
		if ((object)Selected == null)
		{
			return "";
		}
		try
		{
			return f(Selected);
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException) ? true : false)
		{
			return "could not convert";
		}
	}

	private ContainerFrame? FrameFor(NavPoint p)
	{
		string container = p.Container;
		if (container == null || container.Length <= 0 || !_frames().TryGetValue(container, out var value))
		{
			return null;
		}
		return value;
	}

	[RelayCommand]
	private void Apply()
	{
		NavPoint selected = Selected;
		if ((object)selected == null)
		{
			return;
		}
		NavPoint navPoint = selected with { };
		string text = EditName.Trim();
		var __navPoint_Name = ((text != null && text.Length > 0) ? text : selected.Name);
		var __navPoint_Comment = EditComment.Trim();
		var __navPoint_Kind = EditKind;
		var __navPoint_Frame = EditFrame;
		var __navPoint_Container = EditContainer.Trim();
		var __navPoint_X = Parse(EditX);
		var __navPoint_Y = Parse(EditY);
		var __navPoint_Z = Parse(EditZ);
		var __navPoint_Latitude = Parse(EditLatitude);
		var __navPoint_Longitude = Parse(EditLongitude);
		var __navPoint_Height = Parse(EditHeight);
		var __navPoint_Shown = EditShown;
		navPoint = navPoint with { Name = __navPoint_Name, Comment = __navPoint_Comment, Kind = __navPoint_Kind, Frame = __navPoint_Frame, Container = __navPoint_Container, X = __navPoint_X, Y = __navPoint_Y, Z = __navPoint_Z, Latitude = __navPoint_Latitude, Longitude = __navPoint_Longitude, Height = __navPoint_Height, Shown = __navPoint_Shown };
		NavPoint updated = navPoint;
		if (_store.Save(updated, out string error))
		{
			Status = "saved " + updated.Name;
			Reload();
			Selected = Points.FirstOrDefault((NavPoint p) => p.Id == updated.Id);
		}
		else
		{
			Status = "could not save: " + error;
		}
	}

	[RelayCommand]
	private void ConvertTo(NavFrame? target)
	{
		NavPoint selected = Selected;
		if ((object)selected == null || !target.HasValue)
		{
			return;
		}
		NavFrame valueOrDefault = target.GetValueOrDefault();
		if (valueOrDefault == selected.Frame)
		{
			return;
		}
		ContainerFrame containerFrame = FrameFor(selected);
		DateTime utc = _now();
		bool pinned = false;
		// A global point near a planet or moon (usually a mark made while the HUD's local line was unreadable)
		// has been drifting since it was saved. Pin it to the body where it was at the moment it was saved,
		// not where the body has turned away from it since.
		if (selected.Frame == NavFrame.Global && valueOrDefault != NavFrame.Global && containerFrame == null)
		{
			Vec3 marked = new Vec3(selected.X, selected.Y, selected.Z);
			ContainerFrame body = LocalFix.NearestBody(marked, _frames());
			if (body != null)
			{
				Vec3 local = body.GlobalToLocal(marked, selected.SavedUtc);
				selected = selected with
				{
					Frame = NavFrame.Local,
					Container = body.Classification,
					X = local.X,
					Y = local.Y,
					Z = local.Z
				};
				containerFrame = body;
				pinned = true;
			}
		}
		NavPoint navPoint;
		switch (valueOrDefault)
		{
		case NavFrame.Global:
		{
			Vec3? vec = NavPoints.GlobalAt(selected, containerFrame, utc);
			if (vec.HasValue)
			{
				Vec3 valueOrDefault3 = vec.GetValueOrDefault();
				navPoint = selected with
				{
					Frame = NavFrame.Global,
					Container = "",
					X = valueOrDefault3.X,
					Y = valueOrDefault3.Y,
					Z = valueOrDefault3.Z
				};
				break;
			}
			goto default;
		}
		case NavFrame.Local:
			if (containerFrame != null)
			{
				Vec3? vec = NavPoints.LocalAt(selected, containerFrame, utc);
				if (vec.HasValue)
				{
					Vec3 valueOrDefault4 = vec.GetValueOrDefault();
					navPoint = selected with
					{
						Frame = NavFrame.Local,
						X = valueOrDefault4.X,
						Y = valueOrDefault4.Y,
						Z = valueOrDefault4.Z
					};
					break;
				}
			}
			goto default;
		case NavFrame.LatLon:
			if (containerFrame != null)
			{
				Vec3? vec = NavPoints.LocalAt(selected, containerFrame, utc);
				if (vec.HasValue)
				{
					Vec3 valueOrDefault2 = vec.GetValueOrDefault();
					navPoint = Latitudinal(selected, Geodetic.ToGeographic(valueOrDefault2, containerFrame.RadiusKm));
					break;
				}
			}
			goto default;
		default:
			navPoint = null;
			break;
		}
		NavPoint converted = navPoint;
		string error;
		if ((object)converted == null)
		{
			Status = "cannot convert - the container is not known to this build";
		}
		else if (_store.Save(converted, out error))
		{
			Status = $"{converted.Name} is now held as {valueOrDefault}" + (pinned ? $" on {converted.Container}, where it was when saved" : "");
			Reload();
			Selected = Points.FirstOrDefault((NavPoint x) => x.Id == converted.Id);
		}
		else
		{
			Status = "could not save: " + error;
		}
		static NavPoint Latitudinal(NavPoint p, Geographic g)
		{
			return p with
			{
				Frame = NavFrame.LatLon,
				Latitude = g.LatitudeDegrees,
				Longitude = g.LongitudeDegrees,
				Height = g.HeightMetres,
				X = 0.0,
				Y = 0.0,
				Z = 0.0
			};
		}
	}

	[RelayCommand]
	private void Delete()
	{
		NavPoint selected = Selected;
		if ((object)selected != null)
		{
			if (_store.Remove(selected.Id, out string error))
			{
				Status = "deleted " + selected.Name;
				Reload();
				Selected = null;
			}
			else
			{
				Status = "could not delete: " + error;
			}
		}
	}

	[RelayCommand]
	/// <summary>Adds the places from another saved-places file (e.g. PathFinder's nav-points.json).</summary>
	public void Import(string json, string fileName)
	{
		if (!_store.Import(json, out int added, out int updated, out int skipped, out string error))
		{
			Status = fileName + " was not imported: " + error;
			return;
		}
		Reload();
		Status = "from " + fileName + ": " + added + " added, " + updated + " updated" + ((skipped > 0) ? (", " + skipped + " already here") : "");
	}

	private void Reload()
	{
		string keep = Selected?.Id;
		Points.Clear();
		foreach (NavPoint item in _store.All)
		{
			Points.Add(item);
		}
		Selected = ((keep == null) ? null : Points.FirstOrDefault((NavPoint p) => p.Id == keep));
	}

	private static string Num(double v)
	{
		return v.ToString("0.#####", CultureInfo.InvariantCulture);
	}

	private static double Parse(string text)
	{
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0.0;
		}
		return result;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedChanged(NavPoint? value)
	{
		if ((object)value != null)
		{
			EditName = value.Name;
			EditComment = value.Comment;
			EditKind = value.Kind;
			EditFrame = value.Frame;
			EditContainer = value.Container;
			EditX = Num(value.X);
			EditY = Num(value.Y);
			EditZ = Num(value.Z);
			EditLatitude = Num(value.Latitude);
			EditLongitude = Num(value.Longitude);
			EditHeight = Num(value.Height);
			EditShown = value.Shown;
		}
	}
}
