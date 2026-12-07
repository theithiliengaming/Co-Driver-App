using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;

namespace Uplink.MapEditor;

public sealed class MapEditorViewModel : ObservableObject
{
	private readonly MapPackageContent? _opened;

	private readonly Dictionary<string, byte[]> _modelFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal);

	private int _formatVersion = 1;

	[ObservableProperty]
	private Guid _id;

	[ObservableProperty]
	private string _name = "";

	[ObservableProperty]
	private string _location = "";

	[ObservableProperty]
	private bool _isBody;

	[ObservableProperty]
	private string _container = "";

	[ObservableProperty]
	private string _containerId = "";

	[ObservableProperty]
	private string _centreX = "";

	[ObservableProperty]
	private string _centreY = "";

	[ObservableProperty]
	private string _centreZ = "";

	[ObservableProperty]
	private string _rangeKm = "";

	[ObservableProperty]
	private bool _hasBoundary;

	[ObservableProperty]
	private string _boundaryKm = "";

	[ObservableProperty]
	private bool _hasGrid;

	[ObservableProperty]
	private string _gridNormalX = "0";

	[ObservableProperty]
	private string _gridNormalY = "0";

	[ObservableProperty]
	private string _gridNormalZ = "1";

	[ObservableProperty]
	private string _gridThroughX = "";

	[ObservableProperty]
	private string _gridThroughY = "";

	[ObservableProperty]
	private string _gridThroughZ = "";

	[ObservableProperty]
	private string _gridStepKm = "1";

	[ObservableProperty]
	private string _problem = "";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? newPointCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? checkCommand;

	public ObservableCollection<MapPointRow> Points { get; } = new ObservableCollection<MapPointRow>();

	public ObservableCollection<MapModelRow> Models { get; } = new ObservableCollection<MapModelRow>();

	public bool CanAddModel => Models.Count < 3;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Guid Id
	{
		get
		{
			return _id;
		}
		set
		{
			if (!EqualityComparer<Guid>.Default.Equals(_id, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Id);
				_id = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Id);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Name
	{
		get
		{
			return _name;
		}
		[MemberNotNull("_name")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_name, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Name);
				_name = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Name);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Location
	{
		get
		{
			return _location;
		}
		[MemberNotNull("_location")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_location, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Location);
				_location = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Location);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBody
	{
		get
		{
			return _isBody;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBody, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBody);
				_isBody = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBody);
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
	public string ContainerId
	{
		get
		{
			return _containerId;
		}
		[MemberNotNull("_containerId")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_containerId, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ContainerId);
				_containerId = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ContainerId);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CentreX
	{
		get
		{
			return _centreX;
		}
		[MemberNotNull("_centreX")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_centreX, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CentreX);
				_centreX = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CentreX);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CentreY
	{
		get
		{
			return _centreY;
		}
		[MemberNotNull("_centreY")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_centreY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CentreY);
				_centreY = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CentreY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CentreZ
	{
		get
		{
			return _centreZ;
		}
		[MemberNotNull("_centreZ")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_centreZ, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CentreZ);
				_centreZ = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CentreZ);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RangeKm
	{
		get
		{
			return _rangeKm;
		}
		[MemberNotNull("_rangeKm")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_rangeKm, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RangeKm);
				_rangeKm = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RangeKm);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasBoundary
	{
		get
		{
			return _hasBoundary;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasBoundary, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasBoundary);
				_hasBoundary = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasBoundary);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string BoundaryKm
	{
		get
		{
			return _boundaryKm;
		}
		[MemberNotNull("_boundaryKm")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_boundaryKm, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BoundaryKm);
				_boundaryKm = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BoundaryKm);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasGrid
	{
		get
		{
			return _hasGrid;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasGrid, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasGrid);
				_hasGrid = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasGrid);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GridNormalX
	{
		get
		{
			return _gridNormalX;
		}
		[MemberNotNull("_gridNormalX")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gridNormalX, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GridNormalX);
				_gridNormalX = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GridNormalX);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GridNormalY
	{
		get
		{
			return _gridNormalY;
		}
		[MemberNotNull("_gridNormalY")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gridNormalY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GridNormalY);
				_gridNormalY = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GridNormalY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GridNormalZ
	{
		get
		{
			return _gridNormalZ;
		}
		[MemberNotNull("_gridNormalZ")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gridNormalZ, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GridNormalZ);
				_gridNormalZ = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GridNormalZ);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GridThroughX
	{
		get
		{
			return _gridThroughX;
		}
		[MemberNotNull("_gridThroughX")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gridThroughX, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GridThroughX);
				_gridThroughX = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GridThroughX);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GridThroughY
	{
		get
		{
			return _gridThroughY;
		}
		[MemberNotNull("_gridThroughY")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gridThroughY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GridThroughY);
				_gridThroughY = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GridThroughY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GridThroughZ
	{
		get
		{
			return _gridThroughZ;
		}
		[MemberNotNull("_gridThroughZ")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gridThroughZ, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GridThroughZ);
				_gridThroughZ = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GridThroughZ);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GridStepKm
	{
		get
		{
			return _gridStepKm;
		}
		[MemberNotNull("_gridStepKm")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gridStepKm, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GridStepKm);
				_gridStepKm = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GridStepKm);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Problem
	{
		get
		{
			return _problem;
		}
		[MemberNotNull("_problem")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_problem, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Problem);
				_problem = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Problem);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NewPointCommand => newPointCommand ?? (newPointCommand = new RelayCommand(NewPoint));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CheckCommand => checkCommand ?? (checkCommand = new RelayCommand(Check));

	public MapEditorViewModel(MapPackageContent opened)
	{
		_opened = opened;
		foreach (var (key, value) in opened.Files)
		{
			_modelFiles[key] = value;
		}
		Load(opened.Map);
	}

	public MapEditorViewModel(MapDefinition fresh)
	{
		Load(fresh);
	}

	public MapEditorViewModel()
		: this(MapEditing.FromPlaces("New map", "", MapKind.Station, "", 0, Array.Empty<MapEditing.Place>()))
	{
	}

	private void Load(MapDefinition map)
	{
		_formatVersion = map.FormatVersion;
		Id = map.Id;
		Name = map.Name;
		Location = map.Location;
		IsBody = map.Kind == MapKind.Body;
		Container = map.Frame.Container;
		ContainerId = Text(map.Frame.ContainerId);
		(string, string, string) tuple = Texts(map.CentreKm);
		CentreX = tuple.Item1;
		CentreY = tuple.Item2;
		CentreZ = tuple.Item3;
		RangeKm = Text(map.RangeKm);
		HasBoundary = (object)map.Boundary != null;
		MapBoundary boundary = map.Boundary;
		BoundaryKm = (((object)boundary != null) ? Text(boundary.RadiusKm) : "");
		HasGrid = (object)map.Grid != null;
		MapGrid grid = map.Grid;
		if ((object)grid == null)
		{
			(GridThroughX, GridThroughY, GridThroughZ) = Texts(map.CentreKm);
		}
		else
		{
			tuple = Texts(grid.NormalLocal);
			GridNormalX = tuple.Item1;
			GridNormalY = tuple.Item2;
			GridNormalZ = tuple.Item3;
			tuple = Texts(grid.ThroughKm);
			GridThroughX = tuple.Item1;
			GridThroughY = tuple.Item2;
			GridThroughZ = tuple.Item3;
			GridStepKm = Text(grid.StepKm);
		}
		Points.Clear();
		MapPoint[] points = map.Points;
		foreach (MapPoint point in points)
		{
			Points.Add(new MapPointRow(point, Remove));
		}
		Models.Clear();
		MapModel[] models = map.Models;
		foreach (MapModel model in models)
		{
			Models.Add(new MapModelRow(model, Remove));
		}
		OnPropertyChanged("CanAddModel");
	}

	public MapPointRow AddPoint(string name, double[] localKm)
	{
		MapPointRow mapPointRow = new MapPointRow(new MapPoint(MapEditing.PointId(name, Points.Select((MapPointRow p) => p.Id)), name, "anchor", "distance", "always", localKm), Remove);
		Points.Add(mapPointRow);
		return mapPointRow;
	}

	[RelayCommand]
	private void NewPoint()
	{
		double[] localKm = (TryTriple(CentreX, CentreY, CentreZ, out double[] triple) ? triple : new double[3]);
		AddPoint("Point " + (Points.Count + 1).ToString(CultureInfo.InvariantCulture), localKm);
	}

	private void Remove(MapPointRow row)
	{
		Points.Remove(row);
	}

	public bool TryAddModel(string fileName, byte[] bytes, out string? problem)
	{
		if (!CanAddModel)
		{
			problem = $"a map places at most {3} models";
			return false;
		}
		string name = Path.GetFileName(fileName);
		if (!MapFile.IsSafeFileName(name) || name == "map.json")
		{
			problem = "'" + name + "' is not a name a model file may have - letters, digits, '_', '-' and '.'";
			return false;
		}
		if (bytes.Length == 0 || bytes.Length > 16777216)
		{
			problem = $"a model is between 1 byte and {16} MB";
			return false;
		}
		_modelFiles[name] = bytes;
		if (Models.All((MapModelRow m) => m.File != name))
		{
			double[] positionKm = (TryTriple(CentreX, CentreY, CentreZ, out double[] triple) ? triple : new double[3]);
			double[] modelUpToLocal = (TryTriple(GridNormalX, GridNormalY, GridNormalZ, out double[] triple2) ? triple2 : new double[3] { 0.0, 0.0, 1.0 });
			Models.Add(new MapModelRow(new MapModel(name, Array.Empty<string>(), positionKm, 0.001, modelUpToLocal, 0.0), Remove));
		}
		OnPropertyChanged("CanAddModel");
		problem = null;
		return true;
	}

	private void Remove(MapModelRow row)
	{
		Models.Remove(row);
		if (Models.All((MapModelRow m) => m.File != row.File))
		{
			_modelFiles.Remove(row.File);
		}
		OnPropertyChanged("CanAddModel");
	}

	public void BecomeACopy(string? name = null)
	{
		Id = Guid.NewGuid();
		if (name != null)
		{
			Name = name;
		}
	}

	public bool TryBuild(out MapDefinition? map, out string? problem)
	{
		map = null;
		if (!int.TryParse(ContainerId.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return Fail("the container id is a whole number - the community container list's", out problem);
		}
		if (!TryTriple(CentreX, CentreY, CentreZ, out double[] triple))
		{
			return Fail("the centre is three numbers, in km", out problem);
		}
		if (!TryNumber(RangeKm, out var value))
		{
			return Fail("the range is a number of km", out problem);
		}
		MapBoundary boundary = null;
		if (HasBoundary)
		{
			if (!TryNumber(BoundaryKm, out var value2))
			{
				return Fail("the boundary's radius is a number of km", out problem);
			}
			boundary = new MapBoundary("sphere", value2);
		}
		MapGrid grid = null;
		if (HasGrid)
		{
			if (!TryTriple(GridNormalX, GridNormalY, GridNormalZ, out double[] triple2))
			{
				return Fail("the grid's normal is three numbers", out problem);
			}
			if (!TryTriple(GridThroughX, GridThroughY, GridThroughZ, out double[] triple3))
			{
				return Fail("the grid's point is three numbers, in km", out problem);
			}
			if (!TryNumber(GridStepKm, out var value3))
			{
				return Fail("the grid's step is a number of km", out problem);
			}
			grid = new MapGrid(triple2, triple3, value3);
		}
		List<MapPoint> list = new List<MapPoint>();
		foreach (MapPointRow point2 in Points)
		{
			if (!point2.TryBuild(out MapPoint point, out problem))
			{
				return false;
			}
			list.Add(point);
		}
		List<MapModel> list2 = new List<MapModel>();
		foreach (MapModelRow model2 in Models)
		{
			if (!model2.TryBuild(out MapModel model, out problem))
			{
				return false;
			}
			list2.Add(model);
		}
		map = new MapDefinition
		{
			FormatVersion = _formatVersion,
			Kind = (IsBody ? MapKind.Body : MapKind.Station),
			Id = Id,
			Name = Name.Trim(),
			Location = Location.Trim(),
			Frame = new MapFrame(Container.Trim(), result),
			CentreKm = triple,
			RangeKm = value,
			Grid = grid,
			Boundary = boundary,
			Models = list2.ToArray(),
			Points = list.ToArray()
		};
		problem = null;
		return true;
	}

	public bool TryPackage(out byte[] package, out MapDefinition? map)
	{
		package = Array.Empty<byte>();
		bool flag = TryBuild(out map, out string problem) && MapEditing.TryPack(map, _modelFiles, _opened, out package, out problem);
		Problem = (flag ? "" : (problem ?? "the map could not be built"));
		return flag;
	}

	[RelayCommand]
	private void Check()
	{
		if (TryPackage(out byte[] _, out MapDefinition _))
		{
			Problem = "";
		}
	}

	internal static string Text(double value)
	{
		return value.ToString("0.#########", CultureInfo.InvariantCulture);
	}

	internal static string Text(int value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	private static (string, string, string) Texts(double[] values)
	{
		return (Text(values[0]), Text(values[1]), Text(values[2]));
	}

	internal static bool TryNumber(string text, out double value)
	{
		string text2 = text.Trim();
		if (!text2.Contains('.'))
		{
			text2 = text2.Replace(',', '.');
		}
		if (double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
		{
			return double.IsFinite(value);
		}
		return false;
	}

	internal static bool TryTriple(string x, string y, string z, out double[] triple)
	{
		triple = new double[3];
		if (!TryNumber(x, out triple[0]) || !TryNumber(y, out triple[1]) || !TryNumber(z, out triple[2]))
		{
			return false;
		}
		return true;
	}

	private static bool Fail(string why, out string? problem)
	{
		problem = why;
		return false;
	}
}
