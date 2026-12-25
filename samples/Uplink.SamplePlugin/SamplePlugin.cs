using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Uplink.Plugins;

namespace Uplink.SamplePlugin;

/// <summary>The smallest useful plugin: a panel (tele-sample-where) that shows the body and position Uplink read.</summary>
public sealed class SamplePlugin : IUplinkPlugin
{
	private IPluginHost? _host;
	private readonly List<TextBlock> _shown = new();

	public void Start(IPluginHost host)
	{
		_host = host;
		host.AddPanel(new PluginPanel
		{
			Id = "tele-sample-where",
			Name = "Where",
			What = "The body you're on and your position, from Uplink's position reading",
			Missing = "Once Uplink reads your position",
			Width = 260,
			Height = 70,
			View = MakeView
		});
		host.Readings.Moved += Show;
		host.Log("started (kit " + host.Api + ", Uplink " + host.AppVersion + ")");
	}

	public void Stop()
	{
		if (_host != null) _host.Readings.Moved -= Show;
		_shown.Clear();
	}

	private Control MakeView()
	{
		var text = new TextBlock { Foreground = Brushes.White, FontSize = 14, Margin = new Avalonia.Thickness(10), Text = Describe(_host?.Readings.Position) };
		_shown.Add(text);
		return new Border { Background = new SolidColorBrush(Color.FromArgb(204, 5, 12, 13)), CornerRadius = new Avalonia.CornerRadius(6), Child = text };
	}

	private void Show(PluginPosition p) => Dispatcher.UIThread.Post(() => { foreach (TextBlock t in _shown) t.Text = Describe(p); });

	private static string Describe(PluginPosition? p) => p == null ? "Waiting for your position" : $"{p.Body} · {p.XKm:0.0} {p.YKm:0.0} {p.ZKm:0.0} km";
}
