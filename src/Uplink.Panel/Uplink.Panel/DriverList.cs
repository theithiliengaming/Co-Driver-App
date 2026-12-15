using System;
using System.Collections.Generic;
using System.Linq;

namespace Uplink.Panel;

/// <summary>Driver names from a file: a .txt with one per line, or a .csv (a column headed Name, Driver or RSI handle; else the first).</summary>
public static class DriverList
{
	private static readonly string[] Headings = { "name", "driver", "driver name", "rsi handle", "rsi", "handle", "racer" };

	public static List<string> Parse(string text)
	{
		var lines = text.Replace("\r", "").Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith('#')).ToList();
		if (lines.Count == 0) return new List<string>();
		char? sep = lines[0].Contains('\t') ? '\t' : lines.Take(5).All(l => l.Contains(',')) ? ',' : lines.Take(5).All(l => l.Contains(';')) ? ';' : null;
		if (sep == null) return lines.Select(Unquote).Where(n => n.Length > 0).ToList();
		var head = Split(lines[0], sep.Value).Select(h => h.ToLowerInvariant()).ToList();
		int column = head.FindIndex(h => Headings.Contains(h));
		bool hasHeader = column >= 0;
		if (column < 0) column = 0;
		return lines.Skip(hasHeader ? 1 : 0).Select(l => Split(l, sep.Value)).Where(f => f.Count > column).Select(f => f[column]).Where(n => n.Length > 0).ToList();
	}

	private static List<string> Split(string line, char sep)
	{
		var fields = new List<string>();
		var cur = new System.Text.StringBuilder();
		bool quoted = false;
		foreach (char c in line)
		{
			if (c == '"') quoted = !quoted;
			else if (c == sep && !quoted) { fields.Add(cur.ToString().Trim()); cur.Clear(); }
			else cur.Append(c);
		}
		fields.Add(cur.ToString().Trim());
		return fields;
	}

	private static string Unquote(string s) => s.Trim().Trim('"').Trim();
}
