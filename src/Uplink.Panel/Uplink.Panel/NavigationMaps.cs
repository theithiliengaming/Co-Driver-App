using System;
using System.Collections.Generic;
using System.Linq;
using Uplink.Contracts;

namespace Uplink.Panel;

public static class NavigationMaps
{
	public readonly record struct Choice(MapDefinition? Map, string Source);

	public static Choice Choose(IReadOnlyList<MapDefinition> maps, Guid? raceMapId, string chosenId)
	{
		MapDefinition mapDefinition = (Guid.TryParse(chosenId, out var id) ? maps.FirstOrDefault((MapDefinition m) => m.Id == id) : null);
		if (raceMapId.HasValue)
		{
			Guid race = raceMapId.GetValueOrDefault();
			if (race != Guid.Empty)
			{
				MapDefinition mapDefinition2 = maps.FirstOrDefault((MapDefinition m) => m.Id == race);
				if ((object)mapDefinition2 != null)
				{
					return new Choice(mapDefinition2, "the race's track");
				}
				if ((object)mapDefinition == null)
				{
					return new Choice(null, "the race's track is not installed here, and none is chosen on SETUP");
				}
				return new Choice(mapDefinition, "the race's track is not installed here - chosen on SETUP instead");
			}
		}
		if ((object)mapDefinition == null)
		{
			return new Choice(null, "no track - choose one on SETUP");
		}
		return new Choice(mapDefinition, "chosen on SETUP");
	}
}
