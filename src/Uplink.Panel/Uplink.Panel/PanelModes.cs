using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Uplink.Capture;

namespace Uplink.Panel;

public static class PanelModes
{
	public static IReadOnlyList<PanelMode> All { get; } = new _003C_003Ez__ReadOnlyArray<PanelMode>(new PanelMode[4]
	{
		PanelMode.Nav,
		PanelMode.Race,
		PanelMode.Lobby,
		PanelMode.Remote
	});

	public static string Name(PanelMode mode)
	{
		return mode switch
		{
			PanelMode.Nav => "Nav", 
			PanelMode.Race => "Race", 
			PanelMode.Remote => "Remote", 
			PanelMode.Lobby => "Lobby", 
		};
	}

	public static string Description(PanelMode mode)
	{
		return mode switch
		{
			PanelMode.Nav => "OCR and navigation: distances and headings to the map's places and yours, here, on the Game HUD and on the Game Overlay. Nothing is written to disk and nothing is sent anywhere.", 
			PanelMode.Race => "A race of your own: the key starts a countdown and the run, and crossing the finish gate on the chosen map stops the clock. With no finish the race ends when you stop it.", 
			PanelMode.Remote => "Publish positions to the Core so a race can see you, and let its race start and stop the recording.", 
			PanelMode.Lobby => "The same, plus the controls for a lobby of your own: make one, invite people by their RSI handle, and run its race.", 
		};
	}

	public static string SimpleName(PanelMode mode)
	{
		return mode switch
		{
			PanelMode.Nav => "Navigate", 
			PanelMode.Race => "Race the clock", 
			PanelMode.Lobby => "Race with friends", 
			PanelMode.Remote => "Organised event", 
		};
	}

	public static string SimpleDescription(PanelMode mode)
	{
		return mode switch
		{
			PanelMode.Nav => "Places and distances over the game. Nothing is saved.", 
			PanelMode.Race => "A countdown, a timer and a finish line.", 
			PanelMode.Lobby => "A lobby on a Core: make one or join one.", 
			PanelMode.Remote => "The organiser runs the race.", 
		};
	}

	public static string StartLabel(PanelMode mode, bool active)
	{
		return mode switch
		{
			PanelMode.Nav => active ? "STOP" : "START", 
			PanelMode.Race => active ? "STOP RACE" : "START RACE", 
			PanelMode.Lobby => active ? "GO OFFLINE" : "GO LIVE", 
			PanelMode.Remote => active ? "DISABLE CONNECTION" : "ENABLE CONNECTION", 
		};
	}

	public static ModeOutputs OutputsFor(PanelMode mode, bool remoteRecordsLocally)
	{
		switch (mode)
		{
		case PanelMode.Nav:
			return default;
		case PanelMode.Race:
			return new ModeOutputs(Run: true, Wire: false);
		case PanelMode.Remote:
		case PanelMode.Lobby:
			return new ModeOutputs(remoteRecordsLocally, Wire: true);
		default:
			throw new SwitchExpressionException(mode);
		}
	}

	public static bool WantsBoxes(bool captureOn, bool captureTools, bool playing)
	{
		if (captureOn & captureTools)
		{
			return !playing;
		}
		return false;
	}

	public static bool FollowsTheCore(PanelMode mode)
	{
		if ((uint)(mode - 2) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static PanelMode Effective(PanelMode chosen, bool heldByEvent)
	{
		if (!heldByEvent || chosen != PanelMode.Lobby)
		{
			return chosen;
		}
		return PanelMode.Remote;
	}

	public static IReadOnlyList<PanelMode> OfferedWith(bool locked)
	{
		if (!locked)
		{
			return All;
		}
		List<PanelMode> list = new List<PanelMode>();
		list.AddRange(All.Where(FollowsTheCore));
		return new _003C_003Ez__ReadOnlyList<PanelMode>(list);
	}

	public static PanelMode UsableWith(PanelMode mode, bool locked)
	{
		if (!locked)
		{
			return mode;
		}
		if (!FollowsTheCore(mode))
		{
			return PanelMode.Remote;
		}
		return mode;
	}

	public static bool OffersLobbyControl(PanelMode mode)
	{
		return mode == PanelMode.Lobby;
	}

	public static bool WatchesLive(PanelMode mode)
	{
		return mode == PanelMode.Lobby;
	}

	public static bool OffersMaps(PanelMode mode)
	{
		if ((uint)mode <= 1u || mode == PanelMode.Lobby)
		{
			return true;
		}
		return false;
	}

	public static bool ShowsView(PanelMode mode, bool mayWatchRecords)
	{
		switch (mode)
		{
		case PanelMode.Lobby:
			return true;
		case PanelMode.Remote:
			return mayWatchRecords;
		case PanelMode.Nav:
		case PanelMode.Race:
			return false;
		default:
			throw new SwitchExpressionException(mode);
		}
	}

	public static RaceReadout DescribeRace(PanelMode mode, bool connected, string phase, string countdown, TimeSpan? remaining, bool awaitingYou = false, bool collectsRuns = false)
	{
		if (!FollowsTheCore(mode) || !connected)
		{
			return new RaceReadout("", "", Urgent: false);
		}
		string text = phase + ((awaitingYou & collectsRuns) ? " · your run goes to the server" : "");
		string countdown2 = countdown ?? "";
		int urgent;
		if (remaining.HasValue)
		{
			TimeSpan valueOrDefault = remaining.GetValueOrDefault();
			if (valueOrDefault > TimeSpan.Zero)
			{
				urgent = ((valueOrDefault <= TimeSpan.FromSeconds(10L)) ? 1 : 0);
				goto IL_006f;
			}
		}
		urgent = 0;
		goto IL_006f;
		IL_006f:
		return new RaceReadout(text, countdown2, (byte)urgent != 0, awaitingYou);
	}

	public static ModeOutputs Wanted(PanelMode mode, bool remoteRecordsLocally, bool outputsWanted, CaptureWish core)
	{
		ModeOutputs modeOutputs = (outputsWanted ? OutputsFor(mode, remoteRecordsLocally) : default(ModeOutputs));
		if (!FollowsTheCore(mode))
		{
			core = CaptureWish.Nothing;
		}
		return new ModeOutputs(modeOutputs.Run || core.Record, modeOutputs.Wire || core.Publish);
	}

	public static bool WantsEngine(PanelMode mode, bool engineWanted, ModeOutputs want, bool coreWantsEngine)
	{
		if (!engineWanted && !want.Any)
		{
			return FollowsTheCore(mode) & coreWantsEngine;
		}
		return true;
	}

	public static KeyVerdict ForOcrKey(PanelMode mode, bool engineWanted, bool outputsWanted)
	{
		if (outputsWanted)
		{
			return new KeyVerdict(engineWanted, outputsWanted, "Stop " + Name(mode) + " first - the OCR engine is what it reads from.");
		}
		return new KeyVerdict(!engineWanted, WantOutputs: false, null);
	}

	public static KeyVerdict ForModeKey(PanelMode mode, bool remoteRecordsLocally, bool engineWanted, bool outputsWanted, bool fromTheGame = true)
	{
		if (!OutputsFor(mode, remoteRecordsLocally).Any)
		{
			return new KeyVerdict(!engineWanted, WantOutputs: false, null);
		}
		if ((fromTheGame & outputsWanted) && FollowsTheCore(mode))
		{
			return new KeyVerdict(engineWanted, WantOutputs: true, (mode == PanelMode.Lobby) ? "you are live - go offline on the panel" : "the connection is on - switch it off on the panel");
		}
		bool flag = !outputsWanted;
		return new KeyVerdict(flag | engineWanted, flag, null);
	}

	public static EngineReadout DescribeEngine(SessionState state, bool gamePresent, bool captureFailing, bool playing, StartStep? step = null)
	{
		switch (state)
		{
		case SessionState.Failed:
			return new EngineReadout("FAILED", "", EngineTone.Failed);
		case SessionState.Starting:
			if ((object)step != null)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(10, 2, invariantCulture);
				handler.AppendLiteral("STARTING ");
				handler.AppendFormatted(step.Number);
				handler.AppendLiteral("/");
				handler.AppendFormatted(step.Of);
				return new EngineReadout(string.Create(invariantCulture, ref handler), step.Describe(), EngineTone.Starting);
			}
			return new EngineReadout("STARTING", "preparing the engine", EngineTone.Starting);
		case SessionState.Stopping:
			return new EngineReadout("STOPPING", "", EngineTone.Starting);
		case SessionState.Running:
			if (playing)
			{
				return new EngineReadout("PLAYING", "frames from a stored capture", EngineTone.Running);
			}
			if (captureFailing)
			{
				return new EngineReadout("NO GAME", "the capture box cannot be read - is the game running?", EngineTone.NoGame);
			}
			return new EngineReadout("RUNNING", "", EngineTone.Running);
		default:
			if (!gamePresent)
			{
				return new EngineReadout("OFF", "no game detected", EngineTone.Off);
			}
			return new EngineReadout("OFF", "", EngineTone.Off);
		}
	}

	public static ModeReadout DescribeMode(PanelMode mode, bool active, bool remoteRecordsLocally)
	{
		string text = mode switch
		{
			PanelMode.Nav => "NAV", 
			PanelMode.Race => "RACE", 
			PanelMode.Remote => remoteRecordsLocally ? "REMOTE + REC" : "REMOTE", 
			PanelMode.Lobby => remoteRecordsLocally ? "LOBBY + REC" : "LOBBY", 
		};
		if (!active)
		{
			return new ModeReadout(text, "selected, not running", ModeTone.Inactive);
		}
		return new ModeReadout(text, "", mode switch
		{
			PanelMode.Nav => ModeTone.Nav, 
			PanelMode.Race => ModeTone.Race, 
			PanelMode.Remote => ModeTone.Remote, 
			PanelMode.Lobby => ModeTone.Lobby, 
		});
	}
}
