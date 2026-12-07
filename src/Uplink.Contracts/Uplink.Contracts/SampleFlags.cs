using System;

namespace Uplink.Contracts;

[Flags]
public enum SampleFlags
{
	None = 0,
	ZoneChanged = 1,
	ParseIncomplete = 2,
	FrameDropped = 4,
	SourceInMetres = 8,
	GridResearched = 0x10,
	NoContainer = 0x20,
	LayoutUnresolved = 0x40,
	CoordinatesDisagree = 0x80,
	OrientationSignSuspect = 0x100,
	OrientationSignCorrected = 0x200
}
