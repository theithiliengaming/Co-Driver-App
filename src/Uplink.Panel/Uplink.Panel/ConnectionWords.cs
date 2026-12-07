using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Uplink.Panel;

public static class ConnectionWords
{
	public sealed class Words(string Title, IReadOnlyList<string> Points, string Confirm) : IEquatable<Words>
	{
		[CompilerGenerated]
		private readonly string Title__BackingField = Title;

		[CompilerGenerated]
		private readonly IReadOnlyList<string> Points__BackingField = Points;

		[CompilerGenerated]
		private readonly string Confirm__BackingField = Confirm;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Words);
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return Title__BackingField;
			}
		}

		public IReadOnlyList<string> Points
		{
			[CompilerGenerated]
			get
			{
				return Points__BackingField;
			}
		}

		public string Confirm
		{
			[CompilerGenerated]
			get
			{
				return Confirm__BackingField;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Words");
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
			builder.Append("Title = ");
			builder.Append((object?)Title);
			builder.Append(", Points = ");
			builder.Append(Points);
			builder.Append(", Confirm = ");
			builder.Append((object?)Confirm);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Words? left, Words? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Words? left, Words? right)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Title__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Points__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Confirm__BackingField);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Words);
		}

		[CompilerGenerated]
		public bool Equals(Words? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Title__BackingField, other.Title__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Points__BackingField, other.Points__BackingField))
				{
					return EqualityComparer<string>.Default.Equals(Confirm__BackingField, other.Confirm__BackingField);
				}
				return false;
			}
			return true;
		}
	}

	public static Words On(PanelMode mode, string where, string handle, bool rally)
	{
		List<string> list = new List<string>();
		string text = ((handle.Length > 0) ? (" as " + handle) : "");
		if (mode == PanelMode.Lobby)
		{
			list.Add("Your position is sent to your lobby on " + where + text + ". Who sees it live is the host's setting.");
			list.Add("The host runs your race: it is recorded from the start the host declares, once you confirm ready.");
		}
		else
		{
			list.Add("Your position is sent to the organiser at " + where + text + " - about once a second, faster when they ask.");
			list.Add("The organiser runs your race: it is recorded from the start the Core declares, once you confirm ready.");
			list.Add("Officials can read your position and status, ask for the recording of a race you confirmed ready for, and send you notices.");
			if (rally)
			{
				list.Add("Your team sees you live, and your crew changes and requests go to Horizon.");
			}
		}
		list.Add("Nothing in runs\\private is ever sent.");
		if (mode != PanelMode.Lobby)
		{
			return new Words("ENABLE THE CONNECTION?", list, "ENABLE CONNECTION");
		}
		return new Words("GO LIVE IN THE LOBBY?", list, "GO LIVE");
	}

	public static Words Off(PanelMode mode, bool racing)
	{
		if (mode == PanelMode.Lobby)
		{
			List<string> list = new List<string> { "The lobby stops seeing you. Your trail on its view has a gap until you go live again." };
			if (racing)
			{
				list.Add("A race is running: your own recording continues, but the lobby's view loses you.");
			}
			return new Words("GO OFFLINE?", list, "Go offline");
		}
		List<string> points = new List<string>
		{
			"The organiser stops receiving your position. Your tracking has a gap from now until you enable it again.",
			racing ? "A race is running. Officials may treat the gap as leaving the course - a penalty is possible." : "A race that starts meanwhile goes on without you.",
			"Your own recording of a race in progress continues on this machine."
		};
		return new Words("DISABLE THE CONNECTION?", points, "Disable anyway");
	}
}
