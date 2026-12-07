using System;
using Uplink.Protocol;

namespace Uplink.Panel;

public static class NoticePrompts
{
	public static readonly TimeSpan Lingers = TimeSpan.FromSeconds(15L);

	public static NoticeReadout For(RacerNotice? notice, DateTime arrivedUtc, DateTime nowUtc, string answerKey)
	{
		if ((object)notice != null)
		{
			string text = notice.Text;
			if (text != null && text.Length > 0)
			{
				if (notice.RequiresAcknowledgement)
				{
					string text2 = ((answerKey != null && answerKey.Length > 0) ? ("   [" + answerKey + "]") : "");
					return new NoticeReadout(Showing: true, Label(notice.Kind) + notice.Text + text2, notice.Kind, NeedsAnswer: true);
				}
				if (nowUtc - arrivedUtc >= Lingers)
				{
					return default;
				}
				return new NoticeReadout(Showing: true, Label(notice.Kind) + notice.Text, notice.Kind, NeedsAnswer: false);
			}
		}
		return default;
	}

	private static string Label(NoticeKind kind)
	{
		return kind switch
		{
			NoticeKind.Warning => "WARNING  ", 
			NoticeKind.Penalty => "PENALTY  ", 
			NoticeKind.Instruction => "", 
			NoticeKind.TeamMessage => "TEAM  ", 
			NoticeKind.RequestUpdate => "REQUEST  ", 
			_ => "", 
		};
	}
}
