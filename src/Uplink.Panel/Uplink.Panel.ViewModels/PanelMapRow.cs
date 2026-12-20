using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class PanelMapRow : ObservableObject
{
	private readonly MapsViewModel _page;

	[ObservableProperty]
	private bool _confirming;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? editCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? exportCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? shareCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? unshareCommand;

	public LibraryMap Entry { get; }

	public MapSummary? Summary { get; }

	public string LobbyName { get; }

	public MapSource? ShadowedBy { get; }

	public string Title
	{
		get
		{
			if (Entry.Map.Location.Length <= 0)
			{
				return Entry.Map.Name;
			}
			return Entry.Map.Name + " (" + Entry.Map.Location + ")";
		}
	}

	public string Detail
	{
		get
		{
			string value = ((Entry.Map.Kind == MapKind.Body) ? "planet or moon" : "station");
			string value2 = Entry.Map.Points.Length.ToString(CultureInfo.InvariantCulture) + " points";
			string value3 = ((Entry.Map.Models.Length == 0) ? "" : (", " + Entry.Map.Models.Length.ToString(CultureInfo.InvariantCulture) + " model(s)"));
			string text;
			if (Entry.Source != MapSource.Lobby)
			{
				text = "";
			}
			else
			{
				string lobbyName = LobbyName;
				MapSummary summary = Summary;
				text = " · in " + lobbyName + (((object)summary != null) ? (", shared by " + ((summary.SharedByName.Length > 0) ? summary.SharedByName : summary.SharedBy)) : "");
			}
			string value4 = text;
			string value5 = ShadowedBy switch
			{
				MapSource.Core => " · not used: Race Control's track of this id is", 
				MapSource.Local => " · not used: your imported track of this id is", 
				MapSource.Lobby => " · not used: a lobby's track of this id is", 
				_ => "", 
			};
			return $"{value} · {value2}{value3}{value4}{value5}";
		}
	}

	public bool IsMine => Entry.IsEditable;

	public string EditText
	{
		get
		{
			if (!IsMine)
			{
				return "Copy to mine";
			}
			return "Edit";
		}
	}

	public bool CanShare
	{
		get
		{
			if (IsMine)
			{
				return _page.InALobby;
			}
			return false;
		}
	}

	public bool CanUnshare
	{
		get
		{
			if (Entry.Source == MapSource.Lobby)
			{
				if (!(Summary?.SharedBy == _page.Self) || _page.Self.Length <= 0)
				{
					return _page.Leads(Entry.Lobby);
				}
				return true;
			}
			return false;
		}
	}

	public string DeleteText
	{
		get
		{
			if (!Confirming)
			{
				return "Delete";
			}
			return "Delete?";
		}
	}

	public string UnshareText
	{
		get
		{
			if (!Confirming)
			{
				return "Take out";
			}
			return "Take out?";
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Confirming
	{
		get
		{
			return _confirming;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_confirming, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Confirming);
				_confirming = value;
				OnConfirmingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Confirming);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand EditCommand => editCommand ?? (editCommand = new RelayCommand(Edit));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ExportCommand => exportCommand ?? (exportCommand = new AsyncRelayCommand(Export));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ShareCommand => shareCommand ?? (shareCommand = new AsyncRelayCommand(Share));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DeleteCommand => deleteCommand ?? (deleteCommand = new RelayCommand(Delete));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand UnshareCommand => unshareCommand ?? (unshareCommand = new AsyncRelayCommand(Unshare));

	public PanelMapRow(MapsViewModel page, LibraryMap entry, MapSummary? summary, string lobbyName, MapSource? shadowedBy)
	{
		_page = page;
		Entry = entry;
		Summary = summary;
		LobbyName = lobbyName;
		ShadowedBy = shadowedBy;
	}

	[RelayCommand]
	private void Edit()
	{
		_page.Edit(this);
	}

	[RelayCommand]
	private Task Export()
	{
		return _page.ExportAsync(this);
	}

	[RelayCommand]
	private Task Share()
	{
		return _page.ShareAsync(this);
	}

	[RelayCommand]
	private void Delete()
	{
		if (!Confirming)
		{
			Confirming = true;
			return;
		}
		Confirming = false;
		_page.Delete(this);
	}

	[RelayCommand]
	private async Task Unshare()
	{
		if (!Confirming)
		{
			Confirming = true;
			return;
		}
		Confirming = false;
		await _page.UnshareAsync(this).ConfigureAwait(continueOnCapturedContext: true);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnConfirmingChanged(bool value)
	{
		OnPropertyChanged("DeleteText");
		OnPropertyChanged("UnshareText");
	}
}
