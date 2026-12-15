using System;

namespace Uplink.Protocol;

public static class Topics
{
	public static string Hello(string uuid)
	{
		return "racer/" + uuid + "/hello";
	}

	public static string Status(string uuid)
	{
		return "racer/" + uuid + "/status";
	}

	public static string Position(string uuid)
	{
		return "racer/" + uuid + "/pos";
	}

	public static string PositionGap(string uuid)
	{
		return "racer/" + uuid + "/posgap";
	}

	/// <summary>The Core to one racer, about once a second during a live event: their place in the field.</summary>
	public static string Place(string uuid)
	{
		return "racer/" + uuid + "/place";
	}

	/// <summary>App to Core: a party request (make, join, leave, roles…).</summary>
	public static string PartyRequest(string uuid)
	{
		return "racer/" + uuid + "/party/req";
	}

	/// <summary>Core to app: the answer to a party request.</summary>
	public static string PartyAck(string uuid)
	{
		return "racer/" + uuid + "/party/ack";
	}

	/// <summary>Core to app, retained: the party this racer is in (members, names, roles, colours).</summary>
	public static string PartyState(string uuid)
	{
		return "racer/" + uuid + "/party";
	}

	/// <summary>Core to app, about once a second: where the rest of the party is (a PositionFrame).</summary>
	public static string PartyPositions(string uuid)
	{
		return "racer/" + uuid + "/party/pos";
	}

	/// <summary>App to Core: an event desk request (link to an event; coordinators make and run events).</summary>
	public static string EventRequest(string uuid) => "racer/" + uuid + "/event/req";

	/// <summary>Core to app: the answer to an event desk request.</summary>
	public static string EventAck(string uuid) => "racer/" + uuid + "/event/ack";

	/// <summary>Core to app, retained: the event desk (events this person runs, with live boards, and events they are linked to).</summary>
	public static string EventDesk(string uuid) => "racer/" + uuid + "/events";

	/// <summary>Core to app, retained: the racer's own run - every checkpoint the server has timed them through.</summary>
	public static string Run(string uuid) => "racer/" + uuid + "/run";

	public static string Ready(string uuid)
	{
		return "racer/" + uuid + "/ready";
	}

	public static string SnapshotResponse(string uuid)
	{
		return "racer/" + uuid + "/snapshot/res";
	}

	public static string FileResponse(string uuid)
	{
		return "racer/" + uuid + "/file/res";
	}

	public static string Runs(string uuid)
	{
		return "racer/" + uuid + "/runs";
	}

	public static string LeadCommand(string uuid)
	{
		return "racer/" + uuid + "/cmd";
	}

	public static string NoticeAck(string uuid)
	{
		return "racer/" + uuid + "/ack";
	}

	public static string ReplayLibraryRequest(string uuid)
	{
		return "racer/" + uuid + "/replays/req";
	}

	public static string ReplayTrackRequest(string uuid)
	{
		return "racer/" + uuid + "/track/req";
	}

	public static string ReplayLibraryResponse(string uuid)
	{
		return "racer/" + uuid + "/replays/res";
	}

	public static string ReplayTrackResponse(string uuid)
	{
		return "racer/" + uuid + "/track/res";
	}

	public static string LeadResult(string uuid)
	{
		return "racer/" + uuid + "/cmdres";
	}

	public static string Notice(string uuid)
	{
		return "racer/" + uuid + "/notice";
	}

	public static string Handoff(string uuid)
	{
		return "racer/" + uuid + "/handoff";
	}

	public static string Control(string uuid)
	{
		return "racer/" + uuid + "/control";
	}

	public static string Membership(string uuid)
	{
		return "racer/" + uuid + "/membership";
	}

	public static string Brief(string uuid)
	{
		return "racer/" + uuid + "/brief";
	}

	public static string Arrival(string uuid)
	{
		return "racer/" + uuid + "/arrival";
	}

	public static string ArrivalAck(string uuid)
	{
		return "racer/" + uuid + "/arrival/ack";
	}

	public static string Crew(string uuid)
	{
		return "racer/" + uuid + "/crew";
	}

	public static string CrewAck(string uuid)
	{
		return "racer/" + uuid + "/crew/ack";
	}

	public static string RadarRequest(string uuid)
	{
		return "racer/" + uuid + "/radar/req";
	}

	public static string RadarResponse(string uuid)
	{
		return "racer/" + uuid + "/radar/res";
	}

	public static string Near(string uuid)
	{
		return "racer/" + uuid + "/near";
	}

	public static string SnapshotRequest(string uuid)
	{
		return "racer/" + uuid + "/snapshot/req";
	}

	public static string FileRequest(string uuid)
	{
		return "racer/" + uuid + "/file/req";
	}

	public static string PartitionPositions(string partitionId)
	{
		return $"{"race"}/{"p"}/{Require(partitionId)}/positions";
	}

	public static string GroupState(string groupId)
	{
		return $"{"race"}/{"g"}/{Require(groupId)}/state";
	}

	public static string TeamCrew(string partitionId)
	{
		return $"{"race"}/{"t"}/{Require(partitionId)}/crew";
	}

	public static bool IsValidScopeId(string? id)
	{
		bool flag = id == null;
		if (!flag)
		{
			int length = id.Length;
			bool flag2 = ((length < 8 || length > 64) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return false;
		}
		foreach (char c in id)
		{
			if (!char.IsAsciiLetterOrDigit(c) && c != '-')
			{
				return false;
			}
		}
		return true;
	}

	private static string Require(string id)
	{
		if (!IsValidScopeId(id))
		{
			throw new ArgumentException("not a usable scope id: '" + id + "'", "id");
		}
		return id;
	}

	public static string MapRequest(string uuid)
	{
		return "racer/" + uuid + "/map/req";
	}

	public static string MapResponse(string uuid)
	{
		return "racer/" + uuid + "/map/res";
	}

	public static string MapUpload(string uuid)
	{
		return "racer/" + uuid + "/map/up";
	}

	public static string MapUploadResponse(string uuid)
	{
		return "racer/" + uuid + "/map/upres";
	}
}
