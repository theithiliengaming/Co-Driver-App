namespace Uplink.Capture;

public readonly record struct WindowAbove(nint Handle, int Left, int Top, int Right, int Bottom, bool Visible, bool Minimised, bool Cloaked, bool ClickThrough);
