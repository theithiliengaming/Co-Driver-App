using System;
using System.Globalization;
using System.IO;

namespace Uplink.Panel;

/// <summary>Routes ▸ My Routes: how wide you dragged the Route List (v1.5), kept between runs.</summary>
public static class RouteListWidth
{
	private static string FilePath => Path.Combine(Uplink.Contracts.UserData.Folder, "route-list-width.txt");

	public static double Load()
	{
		try
		{
			return File.Exists(FilePath) && double.TryParse(File.ReadAllText(FilePath).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double w) && w is >= 260.0 and <= 2000.0 ? w : 260.0;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return 260.0; }
	}

	public static void Save(double width)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
			File.WriteAllText(FilePath, Math.Round(width).ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}
}
