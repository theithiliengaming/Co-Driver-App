using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Uplink.Protocol;
using Uplink.ViewHost;

namespace Uplink.Panel.ViewModels;

public sealed class LookChoice : ObservableObject
{
	private readonly Func<string?, MarkerShape?, Task>? _set;

	private bool _applying;

	private static readonly ColourOption Auto = new ColourOption(null, "auto");

	private ColourOption _colour = Auto;

	private ShapeOption _shape = ShapeOptions[0];

	public IReadOnlyList<ColourOption> ColourOptions { get; }

	public static IReadOnlyList<ShapeOption> ShapeOptions { get; } = new _003C_003Ez__ReadOnlyArray<ShapeOption>(new ShapeOption[6]
	{
		new ShapeOption(null, "default"),
		new ShapeOption(MarkerShape.Dot, "dot"),
		new ShapeOption(MarkerShape.Square, "square"),
		new ShapeOption(MarkerShape.Triangle, "triangle"),
		new ShapeOption(MarkerShape.Arrow, "arrow"),
		new ShapeOption(MarkerShape.Cross, "cross")
	});

	public IReadOnlyList<ShapeOption> Shapes => ShapeOptions;

	public ColourOption Colour
	{
		get
		{
			return _colour;
		}
		set
		{
			if ((object)value == null)
			{
				OnPropertyChanged("Colour");
			}
			else if (!(value == _colour))
			{
				_colour = value;
				OnPropertyChanged("Colour");
				Send();
			}
		}
	}

	public ShapeOption Shape
	{
		get
		{
			return _shape;
		}
		set
		{
			if ((object)value == null)
			{
				OnPropertyChanged("Shape");
			}
			else if (!(value == _shape))
			{
				_shape = value;
				OnPropertyChanged("Shape");
				Send();
			}
		}
	}

	public LookChoice(string? colour, MarkerShape? shape, Func<string?, MarkerShape?, Task>? set)
	{
		_set = set;
		List<ColourOption> list = ViewerPalette.Colours.Select((string hex) => new ColourOption(hex, hex)).ToList();
		list.Insert(0, Auto);
		if (colour != null && colour.Length > 0 && !list.Any((ColourOption o) => string.Equals(o.Hex, colour, StringComparison.OrdinalIgnoreCase)))
		{
			list.Add(new ColourOption(colour, colour));
		}
		ColourOptions = list;
		_applying = true;
		Colour = list.FirstOrDefault((ColourOption o) => string.Equals(o.Hex, colour, StringComparison.OrdinalIgnoreCase)) ?? Auto;
		Shape = ShapeOptions.FirstOrDefault((ShapeOption o) => o.Shape == shape) ?? ShapeOptions[0];
		_applying = false;
	}

	private void Send()
	{
		if (!_applying && _set != null)
		{
			_set(Colour.Hex, Shape.Shape);
		}
	}
}
