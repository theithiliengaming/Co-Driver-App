using System;
using Uplink.Panel;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Uplink.Navigation;
using Uplink.Panel.ViewModels;
using Uplink.Protocol;

namespace Uplink.Panel.Views;

/// <summary>
/// The Party window: host a party (size, key), join one with a key (no account needed), and - in a party - everyone's
/// name, role (set by the host), colour (theirs, or yours for them on this screen), whether they are online, and how far.
/// </summary>
public sealed class PartyWindow : Window
{
	private static PartyWindow? _open;

	/// <summary>Opens the Party window (or brings it forward) for the panel's window.</summary>
	public static void Open(Control from)
	{
		if (TopLevel.GetTopLevel(from) is not Window { DataContext: ShellViewModel shell } owner)
		{
			return;
		}
		if (_open != null && _open.IsVisible)
		{
			_open.Activate();
			return;
		}
		_open = new PartyWindow(new ShellPartySource(shell));
		_open.Closed += (object? _, EventArgs _) => _open = null;
		_open.Show(owner);
	}

	public PartyWindow(IPartySource source)
	{
		Title = "Co-Driver · Party";
		Width = 640.0;
		Height = 720.0;
		MinWidth = 520.0;
		Content = new ScrollViewer { Content = new Border { Padding = new Thickness(16.0), Child = new PartyPanel(source) }, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
	}
}

/// <summary>What the Party window needs (the real panel, or made-up data for the preview).</summary>
public interface IPartySource
{
	PartyState? Party { get; }

	bool Connected { get; }

	bool IsGuest { get; }

	string SelfUuid { get; }

	PartyLocal Local { get; }

	event Action? Changed;

	Task<PartyReply> AskAsync(PartyRequest request);

	Task<(bool Ok, string Message)> JoinAsGuestAsync(string key, string name);

	double? DistanceKm(string uuid);
}

/// <summary>The real panel behind the Party window.</summary>
public sealed class ShellPartySource : IPartySource
{
	private readonly ShellViewModel _shell;

	public ShellPartySource(ShellViewModel shell)
	{
		_shell = shell;
		_shell.PartyChanged += () => Changed?.Invoke();
	}

	public PartyState? Party => _shell.Core.Party;

	public bool Connected => _shell.Core.IsConnected;

	public bool IsGuest => _shell.Core.Party?.Members.FirstOrDefault((PartyMemberInfo m) => m.Uuid == _shell.Core.Uuid)?.Guest == true;

	public string SelfUuid => _shell.Core.Uuid;

	public PartyLocal Local => _shell.PartyLocal;

	public event Action? Changed;

	public Task<PartyReply> AskAsync(PartyRequest request) => _shell.Core.PartyAsync(request);

	public Task<(bool Ok, string Message)> JoinAsGuestAsync(string key, string name) => _shell.Core.JoinPartyAsGuestAsync(key, name);

	public double? DistanceKm(string uuid) => _shell.Nav.Targets.FirstOrDefault((NavTargetViewModel t) => t.Point.Id == PartyMembers.Prefix + uuid)?.StraightKm;
}
