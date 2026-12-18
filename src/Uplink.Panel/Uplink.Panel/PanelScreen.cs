using Uplink.Capture;
using Uplink.Navigation;

namespace Uplink.Panel;

/// <summary>
/// The screen and the panel area for this PC (Panels / HUD ▸ Monitor size and edge buffer), in screen pixels. Every
/// panel that's anchored (bottom left, bottom right…) is placed against <see cref="Area"/>, the screen inside the edge
/// buffer.
/// </summary>
public static class PanelScreen
{
	/// <summary>The main display's size, as the main window last saw it (used when the game isn't running).</summary>
	public static (double W, double H) MainDisplay { get; set; } = (1920, 1080);

	public static ScreenBox Screen(GameWindowState game) =>
		ScreenArea.Screen(game.Found, game.X, game.Y, game.Width, game.Height, OverlayExtras.Current.PickedSize(), MainDisplay);

	public static ScreenBox Area(GameWindowState game) => ScreenArea.PanelArea(Screen(game), OverlayExtras.Current.Buffer);
}
