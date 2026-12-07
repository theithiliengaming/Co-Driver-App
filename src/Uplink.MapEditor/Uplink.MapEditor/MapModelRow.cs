using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;

namespace Uplink.MapEditor;

public sealed class MapModelRow : ObservableObject
{
	private readonly Action<MapModelRow> _remove;

	[ObservableProperty]
	private string _meshes;

	[ObservableProperty]
	private string _x;

	[ObservableProperty]
	private string _y;

	[ObservableProperty]
	private string _z;

	[ObservableProperty]
	private string _scaleKmPerUnit;

	[ObservableProperty]
	private string _upX;

	[ObservableProperty]
	private string _upY;

	[ObservableProperty]
	private string _upZ;

	[ObservableProperty]
	private string _spinDeg;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? removeCommand;

	public string File { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Meshes
	{
		get
		{
			return _meshes;
		}
		[MemberNotNull("_meshes")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_meshes, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Meshes);
				_meshes = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Meshes);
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
	public string ScaleKmPerUnit
	{
		get
		{
			return _scaleKmPerUnit;
		}
		[MemberNotNull("_scaleKmPerUnit")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_scaleKmPerUnit, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ScaleKmPerUnit);
				_scaleKmPerUnit = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ScaleKmPerUnit);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UpX
	{
		get
		{
			return _upX;
		}
		[MemberNotNull("_upX")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_upX, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UpX);
				_upX = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UpX);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UpY
	{
		get
		{
			return _upY;
		}
		[MemberNotNull("_upY")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_upY, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UpY);
				_upY = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UpY);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UpZ
	{
		get
		{
			return _upZ;
		}
		[MemberNotNull("_upZ")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_upZ, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UpZ);
				_upZ = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UpZ);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SpinDeg
	{
		get
		{
			return _spinDeg;
		}
		[MemberNotNull("_spinDeg")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_spinDeg, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpinDeg);
				_spinDeg = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpinDeg);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RemoveCommand => removeCommand ?? (removeCommand = new RelayCommand(Remove));

	public MapModelRow(MapModel model, Action<MapModelRow> remove)
	{
		_remove = remove;
		File = model.File;
		_meshes = string.Join(", ", model.Meshes);
		string x = MapEditorViewModel.Text(model.PositionKm[0]);
		string y = MapEditorViewModel.Text(model.PositionKm[1]);
		string z = MapEditorViewModel.Text(model.PositionKm[2]);
		_x = x;
		_y = y;
		_z = z;
		_scaleKmPerUnit = MapEditorViewModel.Text(model.ScaleKmPerUnit);
		z = MapEditorViewModel.Text(model.ModelUpToLocal[0]);
		y = MapEditorViewModel.Text(model.ModelUpToLocal[1]);
		x = MapEditorViewModel.Text(model.ModelUpToLocal[2]);
		_upX = z;
		_upY = y;
		_upZ = x;
		_spinDeg = MapEditorViewModel.Text(model.SpinDeg);
	}

	[RelayCommand]
	private void Remove()
	{
		_remove(this);
	}

	internal bool TryBuild(out MapModel? model, out string? problem)
	{
		model = null;
		if (!MapEditorViewModel.TryTriple(X, Y, Z, out double[] triple))
		{
			return Fail("where '" + File + "' sits is three numbers, in km", out problem);
		}
		if (!MapEditorViewModel.TryNumber(ScaleKmPerUnit, out var value))
		{
			return Fail("the scale of '" + File + "' is a number of km per model unit", out problem);
		}
		if (!MapEditorViewModel.TryTriple(UpX, UpY, UpZ, out double[] triple2))
		{
			return Fail("which way is up for '" + File + "' is three numbers", out problem);
		}
		if (!MapEditorViewModel.TryNumber(SpinDeg, out var value2))
		{
			return Fail("the spin of '" + File + "' is a number of degrees", out problem);
		}
		string[] meshes = Meshes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToArray();
		model = new MapModel(File, meshes, triple, value, triple2, value2);
		problem = null;
		return true;
	}

	private static bool Fail(string why, out string? problem)
	{
		problem = why;
		return false;
	}
}
