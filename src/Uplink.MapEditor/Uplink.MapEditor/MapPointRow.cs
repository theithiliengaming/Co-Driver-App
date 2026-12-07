using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;

namespace Uplink.MapEditor;

public sealed class MapPointRow : ObservableObject
{
	private readonly Action<MapPointRow> _remove;

	private readonly string _mode;

	[ObservableProperty]
	private string _id;

	[ObservableProperty]
	private string _name;

	[ObservableProperty]
	private bool _isGate;

	[ObservableProperty]
	private bool _isHidden;

	[ObservableProperty]
	private string _x;

	[ObservableProperty]
	private string _y;

	[ObservableProperty]
	private string _z;

	[ObservableProperty]
	private string _gateWidthM;

	[ObservableProperty]
	private string _gateHeightM;

	[ObservableProperty]
	private string _gateHeadingDeg;

	[ObservableProperty]
	private bool _hasArea;

	[ObservableProperty]
	private string _areaRadiusKm;

	[ObservableProperty]
	private string _areaX;

	[ObservableProperty]
	private string _areaY;

	[ObservableProperty]
	private string _areaZ;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? removeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Id
	{
		get
		{
			return _id;
		}
		[MemberNotNull("_id")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_id, value))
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
	public bool IsGate
	{
		get
		{
			return _isGate;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGate, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGate);
				_isGate = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHidden
	{
		get
		{
			return _isHidden;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHidden, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHidden);
				_isHidden = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHidden);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string X
	{
		get
		{
			return _x;
		}
		[MemberNotNull("_x")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_x, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.X);
				_x = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.X);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Y
	{
		get
		{
			return _y;
		}
		[MemberNotNull("_y")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_y, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Y);
				_y = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Y);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Z
	{
		get
		{
			return _z;
		}
		[MemberNotNull("_z")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_z, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Z);
				_z = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Z);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GateWidthM
	{
		get
		{
			return _gateWidthM;
		}
		[MemberNotNull("_gateWidthM")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gateWidthM, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GateWidthM);
				_gateWidthM = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GateWidthM);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GateHeightM
	{
		get
		{
			return _gateHeightM;
		}
		[MemberNotNull("_gateHeightM")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gateHeightM, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GateHeightM);
				_gateHeightM = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GateHeightM);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GateHeadingDeg
	{
		get
		{
			return _gateHeadingDeg;
		}
		[MemberNotNull("_gateHeadingDeg")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gateHeadingDeg, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GateHeadingDeg);
				_gateHeadingDeg = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GateHeadingDeg);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasArea
	{
		get
		{
			return _hasArea;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasArea, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasArea);
				_hasArea = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasArea);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AreaRadiusKm
	{
		get
		{
			return _areaRadiusKm;
		}
		[MemberNotNull("_areaRadiusKm")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_areaRadiusKm, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreaRadiusKm);
				_areaRadiusKm = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreaRadiusKm);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AreaX
	{
		get
		{
			return _areaX;
		}
		[MemberNotNull("_areaX")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_areaX, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreaX);
				_areaX = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreaX);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AreaY
	{
		get
		{
			return _areaY;
		}
		[MemberNotNull("_areaY")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_areaY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreaY);
				_areaY = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreaY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AreaZ
	{
		get
		{
			return _areaZ;
		}
		[MemberNotNull("_areaZ")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_areaZ, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreaZ);
				_areaZ = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreaZ);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RemoveCommand => removeCommand ?? (removeCommand = new RelayCommand(Remove));

	public MapPointRow(MapPoint point, Action<MapPointRow> remove)
	{
		_remove = remove;
		_mode = point.Mode;
		_id = point.Id;
		_name = point.Name;
		_isGate = (object)point.Gate != null || string.Equals(point.Type, "gate", StringComparison.OrdinalIgnoreCase);
		_isHidden = MapPoints.IsHidden(point);
		string x = MapEditorViewModel.Text(point.LocalKm[0]);
		string y = MapEditorViewModel.Text(point.LocalKm[1]);
		string z = MapEditorViewModel.Text(point.LocalKm[2]);
		_x = x;
		_y = y;
		_z = z;
		_gateWidthM = MapEditorViewModel.Text(point.Gate?.WidthM ?? 20.0);
		_gateHeightM = MapEditorViewModel.Text(point.Gate?.HeightM ?? 20.0);
		_gateHeadingDeg = MapEditorViewModel.Text(point.Gate?.HeadingDeg ?? 0.0);
		_hasArea = (object)point.Area != null;
		_areaRadiusKm = MapEditorViewModel.Text(point.Area?.RadiusKm ?? 1.0);
		double[] obj = point.Area?.CentreKm ?? point.LocalKm;
		z = MapEditorViewModel.Text(obj[0]);
		y = MapEditorViewModel.Text(obj[1]);
		x = MapEditorViewModel.Text(obj[2]);
		_areaX = z;
		_areaY = y;
		_areaZ = x;
	}

	[RelayCommand]
	private void Remove()
	{
		_remove(this);
	}

	internal bool TryBuild(out MapPoint? point, out string? problem)
	{
		point = null;
		string text = ((Name.Length > 0) ? Name : Id);
		if (!MapEditorViewModel.TryTriple(X, Y, Z, out double[] triple))
		{
			return Fail("'" + text + "' is three numbers, in km", out problem);
		}
		MapGate gate = null;
		if (IsGate)
		{
			if (!MapEditorViewModel.TryNumber(GateWidthM, out var value) || !MapEditorViewModel.TryNumber(GateHeightM, out var value2) || !MapEditorViewModel.TryNumber(GateHeadingDeg, out var value3))
			{
				return Fail("the gate '" + text + "' is a width and a height in metres and a heading in degrees", out problem);
			}
			gate = new MapGate(value, value2, value3);
		}
		MapArea area = null;
		if (IsHidden && HasArea)
		{
			if (!MapEditorViewModel.TryNumber(AreaRadiusKm, out var value4) || !MapEditorViewModel.TryTriple(AreaX, AreaY, AreaZ, out double[] triple2))
			{
				return Fail("the area of '" + text + "' is a centre and a radius, in km", out problem);
			}
			area = new MapArea(triple2, value4);
		}
		point = new MapPoint(Id.Trim(), Name.Trim(), IsGate ? "gate" : "anchor", _mode, IsHidden ? "hidden" : "always", triple, gate, area);
		problem = null;
		return true;
	}

	private static bool Fail(string why, out string? problem)
	{
		problem = why;
		return false;
	}
}
