using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Uplink.Contracts;
using Uplink.MapEditor;
using Uplink.Navigation;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public sealed class MapsViewModel : ObservableObject
{
	private readonly MapLibrary _library;

	private readonly IMapSharing _sharing;

	private readonly Func<IReadOnlyList<NavPoint>> _places;

	private readonly Func<string, ContainerEntry?> _container;

	private readonly Func<string, ContainerFrame?> _frame;

	private readonly Action<string> _report;

	[ObservableProperty]
	private LobbyChoice? _shareInto;

	[ObservableProperty]
	private PlacesChoice? _placesFrom;

	[ObservableProperty]
	private string _note = "";

	[ObservableProperty]
	private string _problems = "";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? newCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? newFromPlacesCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? importCommand;

	public IMapFiles? Files { get; set; }

	public Action<MapEditorSession>? OpenEditor { get; set; }

	public ObservableCollection<PanelMapRow> Mine { get; } = new ObservableCollection<PanelMapRow>();

	public ObservableCollection<PanelMapRow> FromTheCore { get; } = new ObservableCollection<PanelMapRow>();

	public ObservableCollection<PanelMapRow> InLobbies { get; } = new ObservableCollection<PanelMapRow>();

	public ObservableCollection<PanelMapRow> Shipped { get; } = new ObservableCollection<PanelMapRow>();

	public ObservableCollection<LobbyChoice> Lobbies { get; } = new ObservableCollection<LobbyChoice>();

	public ObservableCollection<PlacesChoice> PlaceContainers { get; } = new ObservableCollection<PlacesChoice>();

	public bool HasMine => Mine.Count > 0;

	public bool HasFromTheCore => FromTheCore.Count > 0;

	public bool HasInLobbies => InLobbies.Count > 0;

	public bool HasShipped => Shipped.Count > 0;

	public bool InALobby => Lobbies.Count > 0;

	public bool HasPlaces => PlaceContainers.Count > 0;

	internal string Self => _sharing.Self;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public LobbyChoice? ShareInto
	{
		get
		{
			return _shareInto;
		}
		set
		{
			if (!EqualityComparer<LobbyChoice>.Default.Equals(_shareInto, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShareInto);
				_shareInto = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShareInto);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PlacesChoice? PlacesFrom
	{
		get
		{
			return _placesFrom;
		}
		set
		{
			if (!EqualityComparer<PlacesChoice>.Default.Equals(_placesFrom, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PlacesFrom);
				_placesFrom = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PlacesFrom);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Note
	{
		get
		{
			return _note;
		}
		[MemberNotNull("_note")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_note, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Note);
				_note = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Note);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Problems
	{
		get
		{
			return _problems;
		}
		[MemberNotNull("_problems")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_problems, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Problems);
				_problems = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Problems);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NewCommand => newCommand ?? (newCommand = new RelayCommand(New));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NewFromPlacesCommand => newFromPlacesCommand ?? (newFromPlacesCommand = new RelayCommand(NewFromPlaces));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ImportCommand => importCommand ?? (importCommand = new AsyncRelayCommand(Import));

	public MapsViewModel(MapLibrary library, IMapSharing sharing, Func<IReadOnlyList<NavPoint>> places, Func<string, ContainerEntry?> container, Func<string, ContainerFrame?> frame, Action<string> report)
	{
		_library = library;
		_sharing = sharing;
		_places = places;
		_container = container;
		_frame = frame;
		_report = report;
		Refresh();
	}

	internal bool Leads(string lobby)
	{
		return _sharing.Membership?.Leads.Contains(lobby) ?? false;
	}

	public void Refresh()
	{
		IReadOnlyList<LibraryMap> all = _library.All;
		PartitionAssignment membership = _sharing.Membership;
		List<LobbyDescriptor> lobbies = (membership?.Lobbies ?? Array.Empty<LobbyDescriptor>()).Concat(membership?.Joined ?? Array.Empty<LobbyDescriptor>()).ToList();
		// v1.4: the old My maps were moved to routes (MyMapsMove); only track files imported since are listed.
		Replace(Mine, all.Where((LibraryMap m) => m.Source == MapSource.Local && !MyMapsMove.Moved.Contains(m.Map.Id)).Select(Row));
		Replace(FromTheCore, all.Where((LibraryMap m) => m.Source == MapSource.Core).Select(Row));
		Replace(InLobbies, all.Where((LibraryMap m) => m.Source == MapSource.Lobby).Select(Row));
		Replace(Shipped, all.Where((LibraryMap m) => m.Source == MapSource.Shipped).Select(Row));
		string wasLobby = ShareInto?.Id;
		Lobbies.Clear();
		foreach (LobbyDescriptor item in lobbies)
		{
			Lobbies.Add(new LobbyChoice(item.PartitionId, item.Name));
		}
		ShareInto = Lobbies.FirstOrDefault((LobbyChoice l) => l.Id == wasLobby) ?? Lobbies.FirstOrDefault();
		RefreshPlaces();
		Problems = string.Join("\n", _library.Problems);
		string[] array = new string[5] { "HasMine", "HasFromTheCore", "HasInLobbies", "HasShipped", "InALobby" };
		foreach (string propertyName in array)
		{
			OnPropertyChanged(propertyName);
		}
		PanelMapRow Row(LibraryMap entry)
		{
			MapSummary summary = ((entry.Source != MapSource.Lobby) ? null : lobbies.FirstOrDefault((LobbyDescriptor l) => l.PartitionId == entry.Lobby)?.Maps.FirstOrDefault((MapSummary m) => m.Id == entry.Map.Id));
			string lobbyName = lobbies.FirstOrDefault((LobbyDescriptor l) => l.PartitionId == entry.Lobby)?.Name ?? entry.Lobby;
			MapDefinition used = _library.Find(entry.Map.Id);
			MapSource? mapSource = (((object)used == null) ? ((MapSource?)null) : all.FirstOrDefault((LibraryMap m) => (object)m.Map == used)?.Source);
			MapsViewModel page = this;
			LibraryMap entry2 = entry;
			MapSource? shadowedBy;
			if (mapSource.HasValue)
			{
				MapSource valueOrDefault = mapSource.GetValueOrDefault();
				if (valueOrDefault != entry.Source && entry.Source != MapSource.Lobby)
				{
					shadowedBy = valueOrDefault;
					goto IL_0143;
				}
			}
			shadowedBy = null;
			goto IL_0143;
			IL_0143:
			return new PanelMapRow(page, entry2, summary, lobbyName, shadowedBy);
		}
	}

	public void RefreshPlaces()
	{
		string was = PlacesFrom?.Container;
		PlaceContainers.Clear();
		foreach (var item3 in MapPlaces.Containers(_places()))
		{
			string item = item3.Container;
			int item2 = item3.Places;
			ObservableCollection<PlacesChoice> placeContainers = PlaceContainers;
			string text = _container(item)?.Name;
			placeContainers.Add(new PlacesChoice(item, (text != null && text.Length > 0) ? text : item, item2));
		}
		PlacesFrom = PlaceContainers.FirstOrDefault((PlacesChoice c) => c.Container == was) ?? PlaceContainers.FirstOrDefault();
		OnPropertyChanged("HasPlaces");
	}

	private static void Replace(ObservableCollection<PanelMapRow> rows, IEnumerable<PanelMapRow> wanted)
	{
		rows.Clear();
		foreach (PanelMapRow item in wanted.OrderBy((PanelMapRow r) => r.Entry.Map.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			rows.Add(item);
		}
	}

	[RelayCommand]
	private void New()
	{
		Open(new MapEditorViewModel(), "new map");
	}

	[RelayCommand]
	private void NewFromPlaces()
	{
		PlacesChoice placesFrom = PlacesFrom;
		if ((object)placesFrom == null)
		{
			Say("no places have been marked in a container yet");
			return;
		}
		ContainerEntry containerEntry = _container(placesFrom.Container);
		(IReadOnlyList<MapEditing.Place> Places, int LeftOut) tuple = MapPlaces.From(_places(), placesFrom.Container, _frame(placesFrom.Container), containerEntry?.RadiusKm);
		IReadOnlyList<MapEditing.Place> item = tuple.Places;
		int item2 = tuple.LeftOut;
		string text = containerEntry?.Type;
		bool flag = ((text == "Planet" || text == "Moon") ? true : false);
		bool flag2 = flag;
		MapDefinition fresh = MapEditing.FromPlaces(placesFrom.Name + " - my places", containerEntry?.System ?? "", flag2 ? MapKind.Body : MapKind.Station, placesFrom.Container, (containerEntry?.Id).GetValueOrDefault(), item);
		Open(new MapEditorViewModel(fresh), $"{item.Count} places in {placesFrom.Name}");
		Say((item2 == 0) ? $"a map of {item.Count} places in {placesFrom.Name} - name it, check it and save it" : $"a map of {item.Count} places in {placesFrom.Name}; {item2} marked elsewhere were left out");
	}

	[RelayCommand]
	private async Task Import()
	{
		if (Files == null)
		{
			Say("the file picker isn't ready - open Tracks and try again");
			return;
		}
		(string, byte[])? tuple;
		try
		{
			tuple = await Files.OpenAsync("Import a track", ".pfmap").ConfigureAwait(continueOnCapturedContext: true);
		}
		catch (Exception ex)
		{
			Say("couldn't open the track file: " + ex.Message);
			return;
		}
		if (tuple.HasValue)
		{
			(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
			bool flag = MapPackage.TryUnpack(valueOrDefault.Item2, out MapPackageContent content, out string _) && _library.All.Any((LibraryMap m) => m.Source == MapSource.Local && m.Map.Id == content.Map.Id);
			MapsViewModel mapsViewModel = this;
			string what;
			if (_library.TryKeep(valueOrDefault.Item2, out MapDefinition map, out string problem2))
			{
				what = (flag ? ("'" + map.Name + "' replaced the track file of the same id") : ("'" + map.Name + "' imported - it's under Tracks ▸ Track files you imported"));
			}
			else
			{
				what = valueOrDefault.Item1 + " is not a track file: " + problem2;
			}
			mapsViewModel.Say(what);
			Refresh();
		}
	}

	internal void Open(MapEditorViewModel editor, string title)
	{
		OpenEditor?.Invoke(new MapEditorSession(editor, title, SaveMineAsync, Files, "Save to my maps"));
	}

	internal Task<string?> SaveMineAsync(MapEditorViewModel editor)
	{
		if (!editor.TryPackage(out byte[] package, out MapDefinition map))
		{
			return Task.FromResult(editor.Problem);
		}
		if (!_library.TryKeep(package, out MapDefinition _, out string problem))
		{
			return Task.FromResult(problem);
		}
		Refresh();
		Say("'" + map.Name + "' saved in your maps");
		return Task.FromResult<string>(null);
	}

	internal void Edit(PanelMapRow row)
	{
		if (Unpacked(row, out MapPackageContent content))
		{
			MapEditorViewModel mapEditorViewModel = new MapEditorViewModel(content);
			if (row.Entry.IsEditable)
			{
				Open(mapEditorViewModel, row.Entry.Map.Name);
				return;
			}
			mapEditorViewModel.BecomeACopy(row.Entry.Map.Name + " (copy)");
			Open(mapEditorViewModel, "a copy of " + row.Entry.Map.Name);
		}
	}

	internal async Task ExportAsync(PanelMapRow row)
	{
		if (Files == null)
		{
			Say("the save window isn't ready - open Tracks and try again");
			return;
		}
		try
		{
			byte[] bytes = MapLibrary.PackageOf(row.Entry.Map);
			if (bytes.Length == 0)
			{
				Say("'" + row.Entry.Map.Name + "' couldn't be packed as a track file");
				return;
			}
			if (await Files.SaveAsync("Export a track", MapEditing.FileNameFor(row.Entry.Map), bytes).ConfigureAwait(continueOnCapturedContext: true))
			{
				Say("'" + row.Entry.Map.Name + "' exported as a track file (.pfmap)");
			}
		}
		catch (Exception ex)
		{
			Say("couldn't save the track file: " + ex.Message);
		}
	}

	internal void Delete(PanelMapRow row)
	{
		Say(_library.TryDelete(row.Entry.Map.Id, out string problem) ? ("'" + row.Entry.Map.Name + "' deleted from your track files") : ("'" + row.Entry.Map.Name + "' was not deleted: " + problem));
		Refresh();
	}

	internal async Task ShareAsync(PanelMapRow row)
	{
		LobbyChoice lobby = ShareInto;
		if ((object)lobby == null)
		{
			Say("you are not in a lobby to share it into");
			return;
		}
		MapUploadAnswer mapUploadAnswer = await _sharing.ShareAsync(MapLibrary.PackageOf(row.Entry.Map), lobby.Id).ConfigureAwait(continueOnCapturedContext: true);
		Say(mapUploadAnswer.Done ? ("'" + row.Entry.Map.Name + "' shared into " + lobby.Name) : ("'" + row.Entry.Map.Name + "' was not shared: " + mapUploadAnswer.Error));
	}

	internal async Task UnshareAsync(PanelMapRow row)
	{
		MapUploadAnswer mapUploadAnswer = await _sharing.UnshareAsync(row.Entry.Map.Id, row.Entry.Lobby).ConfigureAwait(continueOnCapturedContext: true);
		Say(mapUploadAnswer.Done ? ("'" + row.Entry.Map.Name + "' taken out of " + row.LobbyName) : ("'" + row.Entry.Map.Name + "' was not taken out: " + mapUploadAnswer.Error));
	}

	private bool Unpacked(PanelMapRow row, out MapPackageContent? content)
	{
		if (MapPackage.TryUnpack(MapLibrary.PackageOf(row.Entry.Map), out content, out string problem) && (object)content != null)
		{
			return true;
		}
		Say("'" + row.Entry.Map.Name + "' could not be opened: " + problem);
		return false;
	}

	private void Say(string what)
	{
		Note = what;
		_report(what);
	}
}
