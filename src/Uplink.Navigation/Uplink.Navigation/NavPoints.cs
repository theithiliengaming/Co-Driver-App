using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class NavPoints
{
	public static Vec3? GlobalAt(NavPoint point, ContainerFrame? frame, DateTime utc)
	{
		return point.Frame switch
		{
			NavFrame.Global => new Vec3(point.X, point.Y, point.Z), 
			NavFrame.Local => frame?.LocalToGlobal(new Vec3(point.X, point.Y, point.Z), utc), 
			NavFrame.LatLon => frame?.LocalToGlobal(Geodetic.ToLocal(new Geographic(point.Latitude, point.Longitude, point.Height), frame.RadiusKm), utc), 
			_ => null, 
		};
	}

	public static Vec3? LocalAt(NavPoint point, ContainerFrame? frame, DateTime utc)
	{
		if (frame == null)
		{
			return null;
		}
		Vec3? vec = GlobalAt(point, frame, utc);
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			return frame.GlobalToLocal(valueOrDefault, utc);
		}
		return null;
	}

	public static NavPoint FromSample(string id, string name, PositionSample sample, string session, NavPointKind kind = NavPointKind.Marked)
	{
		int num;
		if (sample.Local.HasValue)
		{
			string containerClassification = sample.ContainerClassification;
			if (containerClassification != null && containerClassification.Length > 0 && !sample.Flags.HasFlag(SampleFlags.NoContainer))
			{
				num = ((!sample.Flags.HasFlag(SampleFlags.LayoutUnresolved)) ? 1 : 0);
				goto IL_0059;
			}
		}
		num = 0;
		goto IL_0059;
		IL_0059:
		bool flag = (byte)num != 0;
		Vec3 vec = (flag ? sample.Local.Value : sample.Global.GetValueOrDefault());
		return new NavPoint
		{
			Id = id,
			Name = name,
			Kind = kind,
			Frame = (flag ? NavFrame.Local : NavFrame.Global),
			Container = (flag ? sample.ContainerClassification : ""),
			X = vec.X,
			Y = vec.Y,
			Z = vec.Z,
			SavedUtc = sample.TimestampUtc,
			Session = session
		};
	}
}
