using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Uplink.Plugins;

namespace Uplink.Panel;

/// <summary>
/// The plugins that come inside Uplink, run through the same plugin kit as plugin files: they add their panels with
/// IPluginHost.AddPanel like any other plugin. Dashes first (v2.0 step 2); Co-Driver and Co-Pilot follow in step 3.
/// </summary>
public static class BuiltInPlugins
{
	public static IEnumerable<(PluginInfo Info, IUplinkPlugin Plugin)> All()
	{
		yield return (Plugins.Find(Plugins.Dashes)!, new DashesPlugin());
	}

	/// <summary>
	/// Dashes: one dashboard panel, the Dash. Its id stays tele-dash (racers' places and scales are kept under it, and event
	/// rules that switch telemetry panels off cover it).
	/// </summary>
	private sealed class DashesPlugin : IUplinkPlugin
	{
		private bool _added;

		public void Start(IPluginHost host)
		{
			if (_added) return;
			_added = true;
			host.AddPanel(new PluginPanel
			{
				Id = Plugins.DashPanel,
				Name = "Dash",
				What = "A car or truck dashboard showing your vehicle: speed, revs, fuel, hull, shields and warning lamps",
				Width = DashHost.Width,
				Height = DashHost.Height,
				MinScale = 0.4,
				MaxScale = 5.0,
				Anchor = "BottomCentre",
				Use = "Ground",
				View = () => new global::Uplink.Dashes.Views.DashView(DashHost.Session),
				Settings = () => new global::Uplink.Dashes.Views.DashSettingsView(DashHost.Session)
			});
		}

		public void Stop() { }
	}
}
