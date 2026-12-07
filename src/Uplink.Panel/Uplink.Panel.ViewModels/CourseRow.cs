namespace Uplink.Panel.ViewModels;

public sealed record CourseRow(string Name, string Detail, string Right, bool Passed, bool Next, bool Hidden)
{
	public bool Hidden { get; } = Hidden;
}
