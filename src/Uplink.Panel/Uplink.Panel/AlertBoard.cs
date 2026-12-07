using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Uplink.Panel;

public sealed class AlertBoard
{
	private sealed class Entry(AlertKind kind, string text, AlertTone tone, DateTime now, bool isEvent)
	{
		[CompilerGenerated]
		private readonly DateTime Since__BackingField = now;

		public AlertKind Kind { get; } = kind;

		public string Text { get; set; } = text;

		public AlertTone Tone { get; set; } = tone;

		public DateTime LastSeen { get; set; } = now;

		public bool IsEvent { get; } = isEvent;

		public bool Dismissed { get; set; }
	}

	public static readonly TimeSpan EventLinger = TimeSpan.FromSeconds(20L);

	private readonly Dictionary<AlertKind, Entry> _entries = new Dictionary<AlertKind, Entry>();

	public IReadOnlyList<Alert> Shown => (from e in (from e in _entries.Values
			where !e.Dismissed
			orderby e.Kind
			select e).DistinctBy((Entry e) => e.Text)
		select new Alert(e.Kind, e.Text, e.Tone)).ToList();

	public Alert? Hold(AlertKind kind, string? text, AlertTone tone, DateTime now, bool sameEpisodeIfTextChanges = true)
	{
		if (text == null)
		{
			_entries.Remove(kind);
			return null;
		}
		if (_entries.TryGetValue(kind, out Entry value) && !value.IsEvent && (sameEpisodeIfTextChanges || value.Text == text))
		{
			value.Text = text;
			value.Tone = tone;
			value.LastSeen = now;
			return null;
		}
		_entries[kind] = new Entry(kind, text, tone, now, isEvent: false);
		return new Alert(kind, text, tone);
	}

	public Alert? Raise(AlertKind kind, string text, AlertTone tone, DateTime now, bool again = false)
	{
		if (_entries.TryGetValue(kind, out Entry value) && value.IsEvent)
		{
			value.Text = text;
			value.Tone = tone;
			value.LastSeen = now;
			if (again)
			{
				value.Dismissed = false;
			}
			return null;
		}
		_entries[kind] = new Entry(kind, text, tone, now, isEvent: true);
		return new Alert(kind, text, tone);
	}

	public void Withdraw(AlertKind kind)
	{
		_entries.Remove(kind);
	}

	public void Expire(DateTime now)
	{
		foreach (Entry item in _entries.Values.Where((Entry e) => e.IsEvent && now - e.LastSeen > EventLinger).ToList())
		{
			_entries.Remove(item.Kind);
		}
	}

	public void Dismiss()
	{
		foreach (Entry value in _entries.Values)
		{
			value.Dismissed = true;
		}
	}

	public static string? DescribeDrops(SessionCounters window, string? frameCost)
	{
		long num = window.Late + window.Behind;
		if (num == 0L)
		{
			return null;
		}
		double num2 = ((window.Seen + window.Dropped == 0L) ? 0.0 : (100.0 * (double)num / (double)(window.Seen + window.Dropped)));
		if (num2 < 1.0)
		{
			return null;
		}
		List<string> list = new List<string>(2);
		IFormatProvider invariantCulture;
		if (window.Late > 0)
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 1, invariantCulture);
			handler.AppendFormatted(window.Late, "N0");
			handler.AppendLiteral(" late");
			list.Add(string.Create(provider, ref handler));
		}
		if (window.Behind > 0)
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider2 = invariantCulture;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(14, 1, invariantCulture);
			handler2.AppendFormatted(window.Behind, "N0");
			handler2.AppendLiteral(" decode behind");
			list.Add(string.Create(provider2, ref handler2));
		}
		string text;
		if (frameCost != null && frameCost.Length > 0)
		{
			text = "\nFrame cost now (p50 / p95): " + frameCost;
		}
		else
		{
			text = "";
		}
		string value = text;
		invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider3 = invariantCulture;
		DefaultInterpolatedStringHandler handler3 = new DefaultInterpolatedStringHandler(65, 3, invariantCulture);
		handler3.AppendLiteral("Frames dropped: ");
		handler3.AppendFormatted(num2, "0");
		handler3.AppendLiteral(" % in the last 10 s (");
		handler3.AppendFormatted(string.Join(", ", list));
		handler3.AppendLiteral(") - the PC is not keeping up");
		handler3.AppendFormatted(value);
		return string.Create(provider3, ref handler3);
	}

	public static string? DescribeHudMissing(SessionCounters window, bool recording)
	{
		if (window.Seen < 30 || window.UnresolvedPercent < 90.0)
		{
			return null;
		}
		string text = (recording ? "Stop the mode and the engine re-calibrates as soon as it sees the HUD." : "The engine re-calibrates by itself as soon as it sees the HUD.");
		return "No HUD in the capture box - turn on r_DisplayInfo in the game, or press Find the HUD in the capture-area window if the game window changed. " + text;
	}

	public static string? DescribeUnreadable(SessionCounters window)
	{
		if (window.NoPosition <= 0 || !(window.NoPositionPercent >= 5.0))
		{
			return null;
		}
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(91, 1, invariantCulture);
		handler.AppendLiteral("HUD unreadable on ");
		handler.AppendFormatted(window.NoPositionPercent, "0");
		handler.AppendLiteral(" % of frames in the last 10 s - covered, washed out, or the box has moved");
		return string.Create(invariantCulture, ref handler);
	}
}
