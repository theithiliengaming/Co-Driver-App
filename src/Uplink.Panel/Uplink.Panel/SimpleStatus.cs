using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel;

public sealed class SimpleStatus(string Line, string Sub, string FixText, StatusTone Tone, StatusFix Fix) : IEquatable<SimpleStatus>
{
	[CompilerGenerated]
	private readonly string Line__BackingField = Line;

	[CompilerGenerated]
	private readonly string Sub__BackingField = Sub;

	[CompilerGenerated]
	private readonly string FixText__BackingField = FixText;

	[CompilerGenerated]
	private readonly StatusTone Tone__BackingField = Tone;

	[CompilerGenerated]
	private readonly StatusFix Fix__BackingField = Fix;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SimpleStatus);
		}
	}

	public string Line
	{
		[CompilerGenerated]
		get
		{
			return Line__BackingField;
		}
	}

	public string Sub
	{
		[CompilerGenerated]
		get
		{
			return Sub__BackingField;
		}
	}

	public string FixText
	{
		[CompilerGenerated]
		get
		{
			return FixText__BackingField;
		}
	}

	public StatusTone Tone
	{
		[CompilerGenerated]
		get
		{
			return Tone__BackingField;
		}
	}

	public StatusFix Fix
	{
		[CompilerGenerated]
		get
		{
			return Fix__BackingField;
		}
	}

	public static SimpleStatus Describe(bool gamePresent, EngineTone engine, string? notice, PanelMode mode, bool coreConnected, bool coreRejected, bool active, bool racing, bool hasKey, string startKey)
	{
		if (mode == PanelMode.Lobby)
		{
			return new SimpleStatus("Lobby works only in Advanced", "Making a lobby, inviting and running its race are there.", "Open Advanced", StatusTone.Warn, StatusFix.OpenAdvanced);
		}
		if (!gamePresent)
		{
			return new SimpleStatus("Star Citizen is not running", "Start the game - the panel notices by itself.", "", StatusTone.Bad, StatusFix.None);
		}
		if (engine == EngineTone.Failed)
		{
			return new SimpleStatus("Cannot read the game's debug text", "Type r_DisplayInfo 3 in the game console, then find it again.", "Find it again", StatusTone.Bad, StatusFix.FindIt);
		}
		if (notice != null && notice.Length > 0)
		{
			return new SimpleStatus("The organisers sent a message", notice, "OK, got it", StatusTone.Warn, StatusFix.Acknowledge);
		}
		if (PanelModes.FollowsTheCore(mode))
		{
			if (coreRejected)
			{
				return new SimpleStatus("The code was refused", "Ask the organiser for a new code.", "", StatusTone.Bad, StatusFix.None);
			}
			if (!coreConnected)
			{
				if (!hasKey)
				{
					return new SimpleStatus("Not connected to the organiser", "Paste the code they gave you on SETUP.", "Open SETUP", StatusTone.Warn, StatusFix.OpenSetup);
				}
				return new SimpleStatus("Not connected to the organiser", "Press Connect to use the code you have.", "Connect", StatusTone.Warn, StatusFix.Connect);
			}
			if (!active)
			{
				return new SimpleStatus("Connected - connection off", "Press ENABLE CONNECTION when you are in the game and ready to be tracked.", "Enable", StatusTone.Warn, StatusFix.Enable);
			}
		}
		if ((mode == PanelMode.Race) & racing)
		{
			return new SimpleStatus("Racing!", "Through the finish line the way it faces. The timer stops by itself.", "", StatusTone.Ok, StatusFix.None);
		}
		if (active || engine == EngineTone.Running)
		{
			return new SimpleStatus(PanelModes.SimpleName(mode) + " - on", "Everything is working.", "", StatusTone.Ok, StatusFix.None);
		}
		string text = "Press " + PanelModes.StartLabel(mode, active: false) + " here";
		return new SimpleStatus("Ready when you are", (startKey.Length > 0) ? (text + ", or " + startKey + " in the game.") : (text + "."), "", StatusTone.None, StatusFix.None);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SimpleStatus");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Line = ");
		builder.Append((object?)Line);
		builder.Append(", Sub = ");
		builder.Append((object?)Sub);
		builder.Append(", FixText = ");
		builder.Append((object?)FixText);
		builder.Append(", Tone = ");
		builder.Append(Tone.ToString());
		builder.Append(", Fix = ");
		builder.Append(Fix.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SimpleStatus? left, SimpleStatus? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SimpleStatus? left, SimpleStatus? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Line__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Sub__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(FixText__BackingField)) * -1521134295 + EqualityComparer<StatusTone>.Default.GetHashCode(Tone__BackingField)) * -1521134295 + EqualityComparer<StatusFix>.Default.GetHashCode(Fix__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SimpleStatus);
	}

	[CompilerGenerated]
	public bool Equals(SimpleStatus? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Line__BackingField, other.Line__BackingField) && EqualityComparer<string>.Default.Equals(Sub__BackingField, other.Sub__BackingField) && EqualityComparer<string>.Default.Equals(FixText__BackingField, other.FixText__BackingField) && EqualityComparer<StatusTone>.Default.Equals(Tone__BackingField, other.Tone__BackingField))
			{
				return EqualityComparer<StatusFix>.Default.Equals(Fix__BackingField, other.Fix__BackingField);
			}
			return false;
		}
		return true;
	}
}
