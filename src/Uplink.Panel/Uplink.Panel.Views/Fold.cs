using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Uplink.Panel.Views;

/// <summary>
/// Sections that fold (v1.4.2): click a section's title (▾ / ▸) to close or open it, so a long page or side panel keeps
/// what you use near the top instead of far down a list. Each section remembers whether it's open (folds.json).
/// </summary>
public static class Fold
{
	private static readonly IBrush Accent = UiTheme.Brush(0xFF03B4C9u);
	private static readonly IBrush Muted = UiTheme.Brush(0xBFCFE9F5u);
	private static Dictionary<string, bool>? _open;
	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "folds.json");

	private static Dictionary<string, bool> States
	{
		get
		{
			if (_open != null) return _open;
			try { if (File.Exists(FilePath) && JsonSerializer.Deserialize<Dictionary<string, bool>>(File.ReadAllText(FilePath)) is { } d) return _open = d; }
			catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
			return _open = new Dictionary<string, bool>();
		}
	}

	private static void Remember(string key, bool open)
	{
		States[key] = open;
		try { File.WriteAllText(FilePath, JsonSerializer.Serialize(States)); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	/// <summary>A titled section whose body folds. <paramref name="small"/>: a small grey title (a part of a card).</summary>
	public static Control Section(string key, string title, bool openByDefault, bool small, params Control[] body)
	{
		StackPanel inner = new StackPanel { Spacing = small ? 6 : 8 };
		foreach (Control c in body) inner.Children.Add(c);
		return Around(key, title, openByDefault, small, inner);
	}

	/// <summary>
	/// Makes an existing card fold: its first child, a section title, becomes the click-to-fold header and the rest the
	/// body. Anything else is left as it is.
	/// </summary>
	public static Control Card(string key, Control card, bool openByDefault = true)
	{
		StackPanel? stack = card as StackPanel ?? (card as Decorator)?.Child as StackPanel;
		if (stack == null || stack.Children.Count < 2 || stack.Children[0] is not TextBlock { Text: { } title } head || !head.Classes.Contains("section")) return card;
		StackPanel inner = new StackPanel { Spacing = stack.Spacing };
		foreach (Control c in stack.Children.Skip(1).ToList())
		{
			stack.Children.Remove(c);
			inner.Children.Add(c);
		}
		stack.Children.Remove(head);
		stack.Children.Add(Around(key, title, openByDefault, small: false, inner));
		return card;
	}

	private static Control Around(string key, string title, bool openByDefault, bool small, Control body)
	{
		bool open = States.TryGetValue(key, out bool o) ? o : openByDefault;
		TextBlock arrow = new TextBlock { Text = open ? "▾" : "▸", Foreground = small ? Muted : Accent, FontSize = small ? 11 : 13, Width = 14, VerticalAlignment = VerticalAlignment.Center };
		TextBlock text = new TextBlock { Text = title, VerticalAlignment = VerticalAlignment.Center };
		if (small) { text.FontSize = 11; text.Foreground = Muted; }
		else text.Classes.Add("section");
		Border header = new Border
		{
			Background = Brushes.Transparent,
			Cursor = new Cursor(StandardCursorType.Hand),
			Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { arrow, text } }
		};
		ToolTip.SetTip(header, "Click to fold or open this section");
		body.IsVisible = open;
		header.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (!e.GetCurrentPoint(header).Properties.IsLeftButtonPressed) return;
			body.IsVisible = !body.IsVisible;
			arrow.Text = body.IsVisible ? "▾" : "▸";
			Remember(key, body.IsVisible);
			e.Handled = true;
		};
		return new StackPanel { Spacing = small ? 6 : 8, Children = { header, body } };
	}
}
