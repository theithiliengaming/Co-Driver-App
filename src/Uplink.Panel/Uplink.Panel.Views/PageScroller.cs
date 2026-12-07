using System;
using Avalonia.Controls;
using Avalonia.Input;

namespace Uplink.Panel.Views;

public class PageScroller : ScrollViewer
{
	protected override Type StyleKeyOverride => typeof(ScrollViewer);

	public PageScroller()
	{
		BringIntoViewOnFocusChange = false;
	}

	public static bool FollowsFocus(NavigationMethod method)
	{
		if ((uint)(method - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	protected override void OnGotFocus(GotFocusEventArgs e)
	{
		base.OnGotFocus(e);
		if (e.Source != this && e.Source is Control control && FollowsFocus(e.NavigationMethod))
		{
			control.BringIntoView();
		}
	}
}
