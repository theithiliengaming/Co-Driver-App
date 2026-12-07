using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.ViewHost;

public static class MapBodies
{
	public static IReadOnlyList<MapBody> From(IEnumerable<ContainerEntry> entries)
	{
		List<MapBody> list = new List<MapBody>();
		list.AddRange(from e in entries
			where e.BodyRadius > 0.0
			select new MapBody
			{
				InternalName = e.InternalName,
				Name = e.Name,
				Type = e.Type,
				System = e.System,
				CentreKmX = e.CentreKmX,
				CentreKmY = e.CentreKmY,
				CentreKmZ = e.CentreKmZ,
				RadiusKm = e.RadiusKm
			});
		return new _003C_003Ez__ReadOnlyList<MapBody>(list);
	}
}
