using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class MemberRow
{
	[CompilerGenerated]
	private readonly string Uuid__BackingField;

	public string Who { get; }

	public string Role { get; }

	public LookChoice Look { get; }

	public bool Removable { get; }

	public IRelayCommand Remove { get; }

	private MemberRow(string uuid, string who, string role, bool removable, IRelayCommand remove, LookChoice look)
	{
		Uuid__BackingField = uuid;
		Who = who;
		Role = role;
		Removable = removable;
		Remove = remove;
		Look = look;
	}

	public static MemberRow From(LobbyMember member, Func<string, Task>? remove, Func<string?, MarkerShape?, Task>? setLook = null)
	{
		string rsiHandle = member.RsiHandle;
		object obj;
		if (rsiHandle == null || rsiHandle.Length <= 0)
		{
			string displayName = member.DisplayName;
			obj = ((displayName != null && displayName.Length > 0) ? displayName : member.Uuid);
		}
		else
		{
			obj = rsiHandle;
		}
		string who = (string)obj;
		if ((object)member == null)
		{
			goto IL_00d2;
		}
		string text;
		if (member.HeldByEvent)
		{
			text = ((!member.IsLead) ? "in an event match" : "host · in an event match");
		}
		else if (member.IsLead)
		{
			text = (member.MayPublish ? "host" : "host · observer");
		}
		else
		{
			if (member.MayPublish)
			{
				goto IL_00d2;
			}
			text = "observer";
		}
		goto IL_00d9;
		IL_00d2:
		text = "";
		goto IL_00d9;
		IL_00d9:
		string role = text;
		int num;
		if (remove != null && !member.IsLead)
		{
			text = member.RsiHandle;
			num = ((text != null && text.Length > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool removable = (byte)num != 0;
		AsyncRelayCommand remove2 = new AsyncRelayCommand(() => remove?.Invoke(member.RsiHandle ?? "") ?? Task.CompletedTask, () => removable);
		return new MemberRow(member.Uuid, who, role, removable, remove2, new LookChoice(member.Colour, member.Shape, setLook));
	}
}
