using System;
using System.Runtime.InteropServices;

namespace Uplink.Capture;

internal static class WgcNative
{
	[DllImport("combase.dll", ExactSpelling = true)]
	internal static extern int RoInitialize(int type);

	[DllImport("combase.dll", ExactSpelling = true)]
	internal unsafe static extern int RoGetActivationFactory(nint classId, Guid* iid, nint* factory);

	[DllImport("combase.dll", ExactSpelling = true)]
	internal unsafe static extern int WindowsCreateString(char* source, uint length, nint* hstring);

	[DllImport("combase.dll", ExactSpelling = true)]
	internal static extern int WindowsDeleteString(nint hstring);

	[DllImport("d3d11.dll", ExactSpelling = true)]
	internal unsafe static extern int D3D11CreateDevice(nint adapter, int driverType, nint software, uint flags, int* levels, uint levelCount, uint sdkVersion, nint* device, int* level, nint* context);

	[DllImport("d3d11.dll", ExactSpelling = true)]
	internal unsafe static extern int CreateDirect3D11DeviceFromDXGIDevice(nint dxgiDevice, nint* graphicsDevice);
}
