using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Media;

namespace Uplink.Panel.ViewModels;

public sealed record MessageRow(string Time, string Text, IBrush Brush)
{
	public string? Group { get; init; }

	public int Count { get; init; } = 1;

	public DateTime LastAt { get; init; }

	public string Repeats
	{
		get
		{
			if (Count <= 1)
			{
				return "";
			}
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 1, invariantCulture);
			handler.AppendLiteral("x");
			handler.AppendFormatted(Count);
			return string.Create(invariantCulture, ref handler);
		}
	}
}
