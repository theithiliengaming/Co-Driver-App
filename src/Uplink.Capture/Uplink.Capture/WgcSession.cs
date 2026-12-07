using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Uplink.Capture;

internal sealed class WgcSession
{
	private struct SizeInt32
	{
		public int Width;

		public int Height;
	}

	private struct D3D11Box
	{
		public uint Left;

		public uint Top;

		public uint Front;

		public uint Right;

		public uint Bottom;

		public uint Back;
	}

	private struct MappedSubresource
	{
		public nint Data;

		public uint RowPitch;

		public uint DepthPitch;
	}

	private struct Texture2DDesc
	{
		public uint Width;

		public uint Height;

		public uint MipLevels;

		public uint ArraySize;

		public int Format;

		public uint SampleCount;

		public uint SampleQuality;

		public uint Usage;

		public uint BindFlags;

		public uint CpuAccessFlags;

		public uint MiscFlags;
	}

	private static readonly Guid IID_IGraphicsCaptureItemInterop = new Guid("3628E81B-3CAC-4C60-B7F4-23CE0E0C3356");

	private static readonly Guid IID_IGraphicsCaptureItem = new Guid("79C3F95B-31F7-4EC2-A464-632EF5D30760");

	private static readonly Guid IID_IDirect3D11CaptureFramePoolStatics2 = new Guid("589B103F-6BBC-5DF5-A991-02E28B3B66D5");

	private static readonly Guid IID_IGraphicsCaptureSession2 = new Guid("2C39AE40-7D2E-5044-804E-8B6799D4CF9E");

	private static readonly Guid IID_IGraphicsCaptureSession3 = new Guid("F2CDD966-22AE-5EA1-9596-3A289344C3BE");

	private static readonly Guid IID_IClosable = new Guid("30D5A829-7FA4-4026-83BB-D75BAE4EA99E");

	private static readonly Guid IID_IDirect3DDxgiInterfaceAccess = new Guid("A9B3D012-3DF2-4EE3-B8D1-8695F457D3C1");

	private static readonly Guid IID_IDXGIDevice = new Guid("54EC77FA-1377-44E6-8C32-88FD5F44C84C");

	private static readonly Guid IID_ID3D11Texture2D = new Guid("6F15AAF2-D208-4E89-9AB4-489535D34F9C");

	private static readonly object Registry = new object();

	private static readonly Dictionary<nint, WgcSession> Open = new Dictionary<nint, WgcSession>();

	private readonly object _gate = new object();

	private nint _device;

	private nint _context;

	private nint _winrtDevice;

	private nint _item;

	private nint _pool;

	private nint _session;

	private nint _staging;

	private nint _lastFrame;

	private int _stagingW;

	private int _stagingH;

	private int _poolW;

	private int _poolH;

	private int _users;

	private readonly Stopwatch _sinceFresh = new Stopwatch();

	private long _framePresentedAt;

	[ThreadStatic]
	private static bool _apartment;

	public nint Hwnd { get; }

	public int ContentWidth { get; private set; }

	public int ContentHeight { get; private set; }

	public TimeSpan SinceFreshFrame
	{
		get
		{
			lock (_gate)
			{
				return _sinceFresh.Elapsed;
			}
		}
	}

	public long FramePresentedAt
	{
		get
		{
			lock (_gate)
			{
				return _framePresentedAt;
			}
		}
	}

	public static WgcSession Acquire(nint hwnd)
	{
		lock (Registry)
		{
			if (!Open.TryGetValue(hwnd, out WgcSession value))
			{
				value = new WgcSession(hwnd);
				Open[hwnd] = value;
			}
			value._users++;
			return value;
		}
	}

	public void ReleaseUse()
	{
		lock (Registry)
		{
			if (--_users > 0)
			{
				return;
			}
			Open.Remove(Hwnd);
		}
		lock (_gate)
		{
			Close();
		}
	}

	private unsafe WgcSession(nint hwnd)
	{
		Hwnd = hwnd;
		EnsureApartment();
		try
		{
			nint device = default;
			int num = default;
			nint context = default;
			Check(WgcNative.D3D11CreateDevice(0, 1, 0, 32u, null, 0u, 7u, &device, &num, &context), "D3D11CreateDevice");
			_device = device;
			_context = context;
			nint num2 = QueryInterface(_device, IID_IDXGIDevice);
			nint winrtDevice = default;
			try
			{
				Check(WgcNative.CreateDirect3D11DeviceFromDXGIDevice(num2, &winrtDevice), "CreateDirect3D11DeviceFromDXGIDevice");
			}
			finally
			{
				Release(num2);
			}
			_winrtDevice = winrtDevice;
			nint num3 = ActivationFactory("Windows.Graphics.Capture.GraphicsCaptureItem", IID_IGraphicsCaptureItemInterop);
			nint item = default;
			try
			{
				fixed (Guid* iID_IGraphicsCaptureItem = &IID_IGraphicsCaptureItem)
				{
					Check(((delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int>)Slot(num3, 3))(num3, hwnd, iID_IGraphicsCaptureItem, &item), "GraphicsCaptureItem.CreateForWindow");
				}
			}
			finally
			{
				Release(num3);
			}
			_item = item;
			SizeInt32 sizeInt = default;
			Check(((delegate* unmanaged[Stdcall]<nint, SizeInt32*, int>)Slot(_item, 7))(_item, &sizeInt), "GraphicsCaptureItem.Size");
			ContentWidth = (_poolW = sizeInt.Width);
			ContentHeight = (_poolH = sizeInt.Height);
			nint num4 = ActivationFactory("Windows.Graphics.Capture.Direct3D11CaptureFramePool", IID_IDirect3D11CaptureFramePoolStatics2);
			nint pool = default;
			try
			{
				Check(((delegate* unmanaged[Stdcall]<nint, nint, int, int, SizeInt32, nint*, int>)Slot(num4, 6))(num4, _winrtDevice, 87, 2, sizeInt, &pool), "Direct3D11CaptureFramePool.CreateFreeThreaded");
			}
			finally
			{
				Release(num4);
			}
			_pool = pool;
			nint session = default;
			Check(((delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)Slot(_pool, 10))(_pool, _item, &session), "CreateCaptureSession");
			_session = session;
			if (TryQueryInterface(_session, IID_IGraphicsCaptureSession2, out var result))
			{
				((delegate* unmanaged[Stdcall]<nint, byte, int>)Slot(result, 7))(result, 0);
				Release(result);
			}
			if (TryQueryInterface(_session, IID_IGraphicsCaptureSession3, out var result2))
			{
				((delegate* unmanaged[Stdcall]<nint, byte, int>)Slot(result2, 7))(result2, 0);
				Release(result2);
			}
			Check(((delegate* unmanaged[Stdcall]<nint, int>)Slot(_session, 6))(_session), "GraphicsCaptureSession.StartCapture");
			_sinceFresh.Start();
		}
		catch
		{
			Close();
			throw;
		}
	}

	public bool Update()
	{
		EnsureApartment();
		lock (_gate)
		{
			if (_pool == 0)
			{
				return false;
			}
			TakeNewest();
			return _lastFrame != 0;
		}
	}

	public unsafe bool TryRead(int x, int y, int w, int h, byte[] bgra)
	{
		EnsureApartment();
		lock (_gate)
		{
			if (_pool == 0)
			{
				return false;
			}
			TakeNewest();
			if (_lastFrame == 0)
			{
				return false;
			}
			nint obj = default;
			Check(((delegate* unmanaged[Stdcall]<nint, nint*, int>)Slot(_lastFrame, 6))(_lastFrame, &obj), "Frame.Surface");
			nint num2 = default;
			try
			{
				nint num = QueryInterface(obj, IID_IDirect3DDxgiInterfaceAccess);
				try
				{
					fixed (Guid* iID_ID3D11Texture2D = &IID_ID3D11Texture2D)
					{
						Check(((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)Slot(num, 3))(num, iID_ID3D11Texture2D, &num2), "IDirect3DDxgiInterfaceAccess.GetInterface");
					}
				}
				finally
				{
					Release(num);
				}
			}
			finally
			{
				Release(obj);
			}
			try
			{
				EnsureStaging(w, h);
				D3D11Box d3D11Box = new D3D11Box
				{
					Left = (uint)x,
					Top = (uint)y,
					Front = 0u,
					Right = (uint)(x + w),
					Bottom = (uint)(y + h),
					Back = 1u
				};
				((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, uint, uint, nint, uint, D3D11Box*, void>)Slot(_context, 46))(_context, _staging, 0u, 0u, 0u, 0u, num2, 0u, &d3D11Box);
			}
			finally
			{
				Release(num2);
			}
			MappedSubresource mappedSubresource = default;
			Check(((delegate* unmanaged[Stdcall]<nint, nint, uint, int, uint, MappedSubresource*, int>)Slot(_context, 14))(_context, _staging, 0u, 1, 0u, &mappedSubresource), "ID3D11DeviceContext.Map");
			try
			{
				for (int i = 0; i < h; i++)
				{
					new ReadOnlySpan<byte>((void*)(mappedSubresource.Data + (nint)(i * mappedSubresource.RowPitch)), w * 4).CopyTo(bgra.AsSpan(i * w * 4));
				}
			}
			finally
			{
				((delegate* unmanaged[Stdcall]<nint, nint, uint, void>)Slot(_context, 15))(_context, _staging, 0u);
			}
			return true;
		}
	}

	private unsafe void TakeNewest()
	{
		nint num = 0;
		nint num2 = default;
		while (true)
		{
			Check(((delegate* unmanaged[Stdcall]<nint, nint*, int>)Slot(_pool, 7))(_pool, &num2), "TryGetNextFrame");
			if (num2 == 0)
			{
				break;
			}
			if (num != 0)
			{
				CloseAndRelease(num);
			}
			num = num2;
		}
		if (num != 0)
		{
			if (_lastFrame != 0)
			{
				CloseAndRelease(_lastFrame);
			}
			_lastFrame = num;
			_sinceFresh.Restart();
			long framePresentedAt = default;
			Check(((delegate* unmanaged[Stdcall]<nint, long*, int>)Slot(_lastFrame, 7))(_lastFrame, &framePresentedAt), "Frame.SystemRelativeTime");
			_framePresentedAt = framePresentedAt;
			SizeInt32 sizeInt = default;
			Check(((delegate* unmanaged[Stdcall]<nint, SizeInt32*, int>)Slot(_lastFrame, 8))(_lastFrame, &sizeInt), "Frame.ContentSize");
			ContentWidth = sizeInt.Width;
			ContentHeight = sizeInt.Height;
			if (sizeInt.Width != _poolW || sizeInt.Height != _poolH)
			{
				Check(((delegate* unmanaged[Stdcall]<nint, nint, int, int, SizeInt32, int>)Slot(_pool, 6))(_pool, _winrtDevice, 87, 2, sizeInt), "Direct3D11CaptureFramePool.Recreate");
				_poolW = sizeInt.Width;
				_poolH = sizeInt.Height;
			}
		}
	}

	private unsafe void EnsureStaging(int w, int h)
	{
		if (_staging == 0 || w != _stagingW || h != _stagingH)
		{
			if (_staging != 0)
			{
				Release(_staging);
				_staging = 0;
			}
			Texture2DDesc texture2DDesc = new Texture2DDesc
			{
				Width = (uint)w,
				Height = (uint)h,
				MipLevels = 1u,
				ArraySize = 1u,
				Format = 87,
				SampleCount = 1u,
				SampleQuality = 0u,
				Usage = 3u,
				BindFlags = 0u,
				CpuAccessFlags = 131072u,
				MiscFlags = 0u
			};
			nint staging = default;
			Check(((delegate* unmanaged[Stdcall]<nint, Texture2DDesc*, void*, nint*, int>)Slot(_device, 5))(_device, &texture2DDesc, null, &staging), "ID3D11Device.CreateTexture2D");
			_staging = staging;
			_stagingW = w;
			_stagingH = h;
		}
	}

	private void Close()
	{
		if (_lastFrame != 0)
		{
			CloseAndRelease(_lastFrame);
			_lastFrame = 0;
		}
		if (_session != 0)
		{
			CloseAndRelease(_session);
			_session = 0;
		}
		if (_pool != 0)
		{
			CloseAndRelease(_pool);
			_pool = 0;
		}
		if (_staging != 0)
		{
			Release(_staging);
			_staging = 0;
		}
		if (_item != 0)
		{
			Release(_item);
			_item = 0;
		}
		if (_winrtDevice != 0)
		{
			Release(_winrtDevice);
			_winrtDevice = 0;
		}
		if (_context != 0)
		{
			Release(_context);
			_context = 0;
		}
		if (_device != 0)
		{
			Release(_device);
			_device = 0;
		}
	}

	private static void EnsureApartment()
	{
		if (!_apartment)
		{
			int num = WgcNative.RoInitialize(1);
			if (num < 0 && num != -2147417850)
			{
				throw new InvalidOperationException($"RoInitialize failed: 0x{num:X8}");
			}
			_apartment = true;
		}
	}

	private unsafe static nint Slot(nint obj, int index)
	{
		return *(nint*)((nint)(*(IntPtr*)obj) + (nint)index * (nint)8);
	}

	private static nint QueryInterface(nint obj, Guid iid)
	{
		if (!TryQueryInterface(obj, iid, out var result))
		{
			throw new InvalidOperationException($"QueryInterface for {iid} failed");
		}
		return result;
	}

	private unsafe static bool TryQueryInterface(nint obj, Guid iid, out nint result)
	{
		nint num2 = default;
		int num = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)Slot(obj, 0))(obj, &iid, &num2);
		result = ((num >= 0) ? num2 : 0);
		return num >= 0;
	}

	private unsafe static void Release(nint obj)
	{
		((delegate* unmanaged[Stdcall]<nint, uint>)Slot(obj, 2))(obj);
	}

	private unsafe static void CloseAndRelease(nint obj)
	{
		if (TryQueryInterface(obj, IID_IClosable, out var result))
		{
			((delegate* unmanaged[Stdcall]<nint, int>)Slot(result, 6))(result);
			Release(result);
		}
		Release(obj);
	}

	private unsafe static nint ActivationFactory(string className, Guid iid)
	{
		nint num = default;
		fixed (char* source = className)
		{
			Check(WgcNative.WindowsCreateString(source, (uint)className.Length, &num), "WindowsCreateString");
		}
		try
		{
			nint result = default;
			Check(WgcNative.RoGetActivationFactory(num, &iid, &result), "RoGetActivationFactory(" + className + ")");
			return result;
		}
		finally
		{
			WgcNative.WindowsDeleteString(num);
		}
	}

	private static void Check(int hr, string what)
	{
		if (hr < 0)
		{
			throw new InvalidOperationException($"{what} failed: 0x{hr:X8}");
		}
	}
}
