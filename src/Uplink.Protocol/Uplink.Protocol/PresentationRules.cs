namespace Uplink.Protocol;

public static class PresentationRules
{
	public static RacerPresentation LobbyRacer(LobbyMember member)
	{
		string rsiHandle = member.RsiHandle;
		RacerPresentation racerPresentation = new RacerPresentation
		{
			Uuid = member.Uuid,
			Name = ((rsiHandle != null && rsiHandle.Length > 0) ? rsiHandle : member.DisplayName),
			Colour = member.Colour,
			Shape = member.Shape.GetValueOrDefault()
		};
		return racerPresentation;
	}
}
