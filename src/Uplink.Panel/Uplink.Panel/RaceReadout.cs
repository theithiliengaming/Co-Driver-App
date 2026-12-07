namespace Uplink.Panel;

public readonly record struct RaceReadout(string Text, string Countdown, bool Urgent, bool Asking = false)
{
	public bool Any => !string.IsNullOrEmpty(Text);

	public string Line => Text ?? "";

	public string Clock => Countdown ?? "";
}
