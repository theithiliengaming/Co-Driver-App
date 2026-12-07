using System;

namespace Uplink.Capture;

[Flags]
public enum MissDecodeKind
{
	None = 0,
	Global = 1,
	Local = 2,
	Orientation = 4,
	ImplausibleJump = 8
}
