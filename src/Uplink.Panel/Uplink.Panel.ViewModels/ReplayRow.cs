using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class ReplayRow
{
	[CompilerGenerated]
	private readonly MatchRecord Match__BackingField;

	public string Name { get; }

	public string When { get; }

	public string Detail { get; }

	public IAsyncRelayCommand Watch { get; }

	public ReplayRow(MatchRecord match, Func<MatchRecord, Task> watch)
	{
		Match__BackingField = match;
		int? round = match.Round;
		Name = ((round.HasValue && round.GetValueOrDefault() > 1) ? $"{match.Name} · round {match.Round}" : match.Name);
		When = ProtocolTime.FromMicros(match.StartsAtUtcMicros).ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
		int value = Enumerable.Count(match.Field, (MatchParticipant p) => p.StoredSamples > 0);
		Detail = $"{match.Field.Count} racer(s), {value} with a recording here" + ((!match.EndedUtcMicros.HasValue) ? " · still running" : "");
		Watch = new AsyncRelayCommand(() => watch(match));
	}
}
