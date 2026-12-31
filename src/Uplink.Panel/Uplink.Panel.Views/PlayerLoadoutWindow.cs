using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace Uplink.Panel.Views;

/// <summary>
/// v2.1.4: write your on-foot loadout (owner, 31 Dec 2026) - weapons with magazines, attachments and crafted bonuses,
/// grenades, med and oxy pens, gadgets, armor and backpack - as one or more kits. The Loadout panel shows the chosen kit
/// while you're on foot. The game doesn't send any of this, so it shows what you wrote, not what's left.
/// </summary>
public sealed class PlayerLoadoutWindow : Window
{
	private static PlayerLoadoutWindow? _open;
	private readonly StackPanel _body = new() { Spacing = 14, Margin = new Thickness(20) };
	private PlayerKit _kit;
	private readonly DispatcherTimer _save = new() { Interval = TimeSpan.FromMilliseconds(450) };

	public static void Open(Window? owner)
	{
		if (_open != null) { _open.Activate(); return; }
		_open = new PlayerLoadoutWindow();
		_open.Closed += (_, _) => _open = null;
		if (owner != null) _open.Show(owner); else _open.Show();
	}

	public PlayerLoadoutWindow()
	{
		Title = "Player Loadout";
		Width = 820;
		Height = 760;
		MinWidth = 640;
		MinHeight = 480;
		_kit = PlayerLoadoutSettings.Current.Kit;
		_save.Tick += (_, _) => { _save.Stop(); Save(); };
		Closing += (_, _) => { if (_save.IsEnabled) { _save.Stop(); Save(); } };
		Content = new ScrollViewer { Content = _body, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
		Paint();
	}

	private void Save()
	{
		var s = PlayerLoadoutSettings.Current;
		var kits = s.Kits.ToList();
		int at = Math.Clamp(s.Active, 0, kits.Count - 1);
		kits[at] = _kit;
		PlayerLoadoutSettings.Set(s with { Kits = kits });
	}

	/// <summary>Changes the kit being edited and saves soon (typing doesn't write the file at every key).</summary>
	private void Edit(Func<PlayerKit, PlayerKit> f, bool repaint = false)
	{
		_kit = f(_kit);
		_save.Stop();
		_save.Start();
		if (repaint) { _save.Stop(); Save(); Paint(); }
	}

	private static TextBlock Head(string text) => new() { Text = text, FontSize = 13, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.FromRgb(0, 200, 200)), Margin = new Thickness(0, 6, 0, 0) };
	private static TextBlock Note(string text) => new() { Text = text, FontSize = 11.5, Opacity = 0.7, TextWrapping = TextWrapping.Wrap };

	private static TextBox Field(string value, string hint, double width, Action<string> changed)
	{
		var t = new TextBox { Text = value, Watermark = hint, Width = width, FontSize = 12 };
		t.TextChanged += (_, _) => changed(t.Text ?? "");
		return t;
	}

	private static NumericUpDown Count(int value, Action<int> changed, double width = 96)
	{
		var n = new NumericUpDown { Minimum = 0, Maximum = 40, Increment = 1, Value = value, Width = width, FormatString = "0", FontSize = 12 };
		n.ValueChanged += (_, _) => changed((int)(n.Value ?? 0));
		return n;
	}

	private static Button Remove(Action click)
	{
		var b = new Button { Content = "✕", Padding = new Thickness(8, 2) };
		ToolTip.SetTip(b, "Remove");
		b.Click += (_, _) => click();
		return b;
	}

	private static StackPanel Line(params Control[] items)
	{
		var row = new WrapPanel { Orientation = Orientation.Horizontal };
		foreach (Control c in items) { c.Margin = new Thickness(0, 0, 8, 6); row.Children.Add(c); }
		return new StackPanel { Children = { row } };
	}

	private void Paint()
	{
		_body.Children.Clear();
		var s = PlayerLoadoutSettings.Current;
		_body.Children.Add(new TextBlock { Text = "Player Loadout", FontSize = 22, FontWeight = FontWeight.Bold });
		_body.Children.Add(Note("What you wear and carry on foot. The game's telemetry doesn't send it, so write it here: the Loadout panel shows the chosen kit while you're on foot (on the game, in the Side Bar and on the Touch Deck). It shows what you wrote, not what's left. Kept on this PC only."));

		// Which kit, and the kit menu (new, duplicate, delete).
		var kits = PlaceControls.Choice(s.Kits.Select((k, i) => (i.ToString(), k.Name)), s.Active.ToString(), v =>
		{
			if (_save.IsEnabled) { _save.Stop(); Save(); }
			PlayerLoadoutSettings.Set(PlayerLoadoutSettings.Current with { Active = int.Parse(v) });
			_kit = PlayerLoadoutSettings.Current.Kit;
			Paint();
		}, 220);
		var menu = new MenuFlyout();
		void Add(string name, Action act) { var mi = new MenuItem { Header = name }; mi.Click += (_, _) => act(); menu.Items.Add(mi); }
		Add("New Kit", () => Change(l => { l.Add(new PlayerKit { Name = "Kit " + (l.Count + 1) }); return l.Count - 1; }));
		Add("Duplicate This Kit", () => Change(l => { l.Add(_kit with { Name = _kit.Name + " (copy)" }); return l.Count - 1; }));
		Add("Delete This Kit", () => Change(l => { if (l.Count > 1) l.RemoveAt(PlayerLoadoutSettings.Current.Active); return Math.Max(0, PlayerLoadoutSettings.Current.Active - 1); }));
		var more = new Button { Content = "Kit ▾", Flyout = menu, Padding = new Thickness(10, 3) };
		_body.Children.Add(Line(new TextBlock { Text = "Kit", VerticalAlignment = VerticalAlignment.Center, Width = 40 }, kits, more,
			Field(_kit.Name, "Kit name", 220, v => Edit(k => k with { Name = v }))));

		// Weapons.
		_body.Children.Add(Head("Weapons"));
		string[] slots = { "primary", "secondary", "sidearm", "melee" };
		for (int i = 0; i < _kit.Weapons.Count; i++)
		{
			int at = i;
			KitWeapon w = _kit.Weapons[i];
			void W(Func<KitWeapon, KitWeapon> f) => Edit(k => { var l = k.Weapons.ToList(); l[at] = f(l[at]); return k with { Weapons = l }; });
			var slot = PlaceControls.Choice(slots.Select(x => (x, char.ToUpperInvariant(x[0]) + x[1..])), w.Slot, v => W(x => x with { Slot = v }), 120);
			_body.Children.Add(new Border
			{
				BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(4), Padding = new Thickness(10, 8, 10, 2),
				Child = new StackPanel
				{
					Children =
					{
						Line(slot, Field(w.Name, "Weapon", 230, v => W(x => x with { Name = v })),
							new TextBlock { Text = "Magazines", VerticalAlignment = VerticalAlignment.Center }, Count(w.Magazines, v => W(x => x with { Magazines = v })),
							Remove(() => Edit(k => { var l = k.Weapons.ToList(); l.RemoveAt(at); return k with { Weapons = l }; }, repaint: true))),
						Line(Field(w.Optic, "Optic", 170, v => W(x => x with { Optic = v })), Field(w.Barrel, "Barrel", 170, v => W(x => x with { Barrel = v })),
							Field(w.Underbarrel, "Underbarrel", 170, v => W(x => x with { Underbarrel = v }))),
						Line(Field(string.Join(", ", w.Bonuses), "Crafted bonuses, comma between: ADS +10%, Damage +5%", 530,
							v => W(x => x with { Bonuses = v.Split(',').Select(b => b.Trim()).Where(b => b.Length > 0).ToList() })))
					}
				}
			});
		}
		var addWeapon = new Button { Content = "Add a Weapon", Padding = new Thickness(10, 3), HorizontalAlignment = HorizontalAlignment.Left };
		addWeapon.Click += (_, _) => Edit(k => k with { Weapons = k.Weapons.Append(new KitWeapon { Slot = slots[Math.Min(k.Weapons.Count, 2)] }).ToList() }, repaint: true);
		_body.Children.Add(addWeapon);

		// Grenades, pens, gadgets.
		_body.Children.Add(Head("Grenades, Pens and Gadgets"));
		_body.Children.Add(Line(new TextBlock { Text = "Med pens", VerticalAlignment = VerticalAlignment.Center }, Count(_kit.MedPens, v => Edit(k => k with { MedPens = v })),
			new TextBlock { Text = "Oxy pens", VerticalAlignment = VerticalAlignment.Center }, Count(_kit.OxyPens, v => Edit(k => k with { OxyPens = v }))));
		ItemList("Grenade", _kit.Grenades, l => Edit(k => k with { Grenades = l }), l => Edit(k => k with { Grenades = l }, repaint: true));
		ItemList("Gadget", _kit.Gadgets, l => Edit(k => k with { Gadgets = l }), l => Edit(k => k with { Gadgets = l }, repaint: true));

		// Armor and backpack.
		_body.Children.Add(Head("Armor and Backpack"));
		_body.Children.Add(Line(Field(_kit.Helmet, "Helmet", 190, v => Edit(k => k with { Helmet = v })), Field(_kit.Core, "Core", 190, v => Edit(k => k with { Core = v })),
			Field(_kit.Arms, "Arms", 190, v => Edit(k => k with { Arms = v }))));
		_body.Children.Add(Line(Field(_kit.Legs, "Legs", 190, v => Edit(k => k with { Legs = v })), Field(_kit.Undersuit, "Undersuit", 190, v => Edit(k => k with { Undersuit = v }))));
		_body.Children.Add(Line(Field(_kit.Backpack, "Backpack", 190, v => Edit(k => k with { Backpack = v })),
			Field(_kit.BackpackCapacity, "Capacity (e.g. 96K µSCU)", 190, v => Edit(k => k with { BackpackCapacity = v }))));
		_body.Children.Add(Note("The game doesn't say whether your helmet is on, how full your backpack is, or how worn your armor is: these are the pieces you wear."));
	}

	private void ItemList(string kind, List<KitItem> items, Action<List<KitItem>> typed, Action<List<KitItem>> changed)
	{
		for (int i = 0; i < items.Count; i++)
		{
			int at = i;
			_body.Children.Add(Line(
				Field(items[i].Name, kind, 230, v => { var l = items.ToList(); l[at] = l[at] with { Name = v }; items = l; typed(l); }),
				Count(items[i].Count, v => { var l = items.ToList(); l[at] = l[at] with { Count = v }; items = l; typed(l); }),
				Remove(() => { var l = items.ToList(); l.RemoveAt(at); changed(l); })));
		}
		var add = new Button { Content = "Add a " + kind, Padding = new Thickness(10, 3), HorizontalAlignment = HorizontalAlignment.Left };
		add.Click += (_, _) => changed(items.Append(new KitItem("", 1)).ToList());
		_body.Children.Add(add);
	}

	private void Change(Func<List<PlayerKit>, int> f)
	{
		if (_save.IsEnabled) { _save.Stop(); Save(); }
		var l = PlayerLoadoutSettings.Current.Kits.ToList();
		int active = f(l);
		PlayerLoadoutSettings.Set(PlayerLoadoutSettings.Current with { Kits = l, Active = active });
		_kit = PlayerLoadoutSettings.Current.Kit;
		Paint();
	}
}
