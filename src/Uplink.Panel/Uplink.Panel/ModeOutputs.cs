namespace Uplink.Panel;

public readonly record struct ModeOutputs(bool Run, bool Wire)
{
	public bool Any
	{
		get
		{
			if (!Run)
			{
				return Wire;
			}
			return true;
		}
	}
}
