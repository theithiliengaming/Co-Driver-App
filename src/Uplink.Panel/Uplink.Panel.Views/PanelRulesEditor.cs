using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// Race Control: where drivers' panels may be during an event (v1.4.3) - per plugin and per panel: Allowed Anywhere, In the
/// App Only (not drawn over the game), or Not Allowed. Controls first (left), then the name. The rules go with the event key
/// to every driver or team linked to it and apply from the ready check (or staging) until it is over.
/// </summary>
public sealed class PanelRulesEditor : StackPanel
{
	private readonly Dictionary<string, ComboBox> _panels = new(StringComparer.Ordinal);
	private readonly Dictionary<string, ComboBox> _plugins = new(StringComparer.Ordinal);
	private bool _setting;

	/// <summary>Something was changed by hand (the defaults for the timing mode stop applying).</summary>
	public bool Touched { get; private set; }
	public event Action? Changed;

	private static readonly string[] Choices = { EventPanels.Any, EventPanels.AppOnly, EventPanels.None };

	public PanelRulesEditor(Dictionary<string, string>? rules, List<string>? hidden, string mode, bool enabled, params string[] skip)
	{
		Spacing = 4;
		Touched = rules != null || hidden != null;
		foreach (var (plugin, pluginName) in EventPanels.Plugins)
		{
			var mine = EventPanels.All.Where(p => EventPanels.PluginOf(p.Id) == plugin && !skip.Contains(p.Id)).ToList();
			if (mine.Count == 0) continue;
			ComboBox all = Combo(enabled, "Each panel as set below");
			string key = "plugin:" + plugin;
			all.SelectedIndex = rules != null && rules.TryGetValue(key, out var pr) ? Array.IndexOf(Choices, pr) + 1 : 0;
			all.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
			{
				if (_setting) return;
				Touched = true;
				if (all.SelectedIndex > 0)
				{
					_setting = true;
					foreach (var (id, _) in mine) _panels[id].SelectedIndex = all.SelectedIndex - 1;
					_setting = false;
				}
				Changed?.Invoke();
			};
			_plugins[key] = all;
			Children.Add(Row(all, pluginName, bold: true, indent: 0));
			foreach (var (id, name) in mine)
			{
				ComboBox c = Combo(enabled, null);
				c.SelectedIndex = Array.IndexOf(Choices, EventPanels.RuleFor(rules, hidden, mode, id));
				c.SelectionChanged += (object? _, SelectionChangedEventArgs _) =>
				{
					if (_setting) return;
					Touched = true;
					_setting = true;
					all.SelectedIndex = 0;
					_setting = false;
					Changed?.Invoke();
				};
				_panels[id] = c;
				Children.Add(Row(c, name, bold: false, indent: 18));
			}
		}
	}

	private static ComboBox Combo(bool enabled, string? first)
	{
		ComboBox c = new ComboBox { Width = 190, IsEnabled = enabled, FontSize = 12 };
		if (first != null) c.Items.Add(first);
		foreach (string r in Choices) c.Items.Add(EventPanels.RuleLabel(r));
		return c;
	}

	private static Control Row(ComboBox c, string name, bool bold, double indent)
	{
		StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Margin = new Thickness(indent, bold ? 6 : 0, 0, 0) };
		row.Children.Add(c);
		row.Children.Add(new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center, FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal });
		return row;
	}

	/// <summary>The timing mode changed and nothing was set by hand: show that mode's defaults (transponder: aids off).</summary>
	public void Defaults(string mode)
	{
		if (Touched) return;
		_setting = true;
		foreach (var (id, c) in _panels) c.SelectedIndex = Array.IndexOf(Choices, EventPanels.RuleFor(null, null, mode, id));
		foreach (var (_, c) in _plugins) c.SelectedIndex = 0;
		_setting = false;
	}

	/// <summary>The rules to save: every panel not allowed anywhere, and any plugin-wide choice.</summary>
	public Dictionary<string, string> Rules
	{
		get
		{
			var d = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (var (key, c) in _plugins) if (c.SelectedIndex > 0) d[key] = Choices[c.SelectedIndex - 1];
			foreach (var (id, c) in _panels) if (c.SelectedIndex > 0) d[id] = Choices[c.SelectedIndex];
			return d;
		}
	}

	/// <summary>For older servers: the panels not allowed at all.</summary>
	public List<string> Hidden => _panels.Where(kv => kv.Value.SelectedIndex == 2).Select(kv => kv.Key).ToList();
}
