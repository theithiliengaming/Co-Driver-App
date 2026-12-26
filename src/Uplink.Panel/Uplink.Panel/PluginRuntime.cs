using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Avalonia.Controls;
using Uplink.Contracts;
using Uplink.Contracts.Plugins;
using Uplink.Navigation;
using Uplink.Plugins;
using Uplink.Telemetry;

namespace Uplink.Panel;

/// <summary>
/// The plugin kit's host side (v2.0). Plugins come built in (Dashes, from v2.0 step 3 also Co-Driver and Co-Pilot) or as
/// files: a folder with plugin.json, its DLLs and plugin.sig, in the program's plugins folder (shipped with Uplink) or in
/// the racer's Uplink folder (added under Plugins ▸ Add a Plugin…). A plugin file loads only when Interstellar's
/// signature over it is good; each loads in its own AssemblyLoadContext, sharing only the kit, Avalonia and Uplink's
/// contracts. A plugin starts when it's switched on and stops when it's switched off.
/// </summary>
public static class PluginRuntime
{
	/// <summary>One plugin Uplink knows of: built in, loaded from a file, or refused (and why).</summary>
	public sealed class Entry
	{
		public required PluginInfo Info { get; init; }
		/// <summary>Its folder, for a plugin file; null for a built-in one.</summary>
		public string? Folder { get; init; }
		public string Version { get; init; } = "";
		public string? Signer { get; init; }
		/// <summary>Added by the racer (in their Uplink folder), so it can be removed.</summary>
		public bool Added { get; init; }
		/// <summary>Why it isn't loaded, or null when it is.</summary>
		public string? Problem { get; init; }
		internal IUplinkPlugin? Instance { get; init; }
		internal bool Started { get; set; }
		internal Func<Control>? Settings { get; set; }
		/// <summary>Uplink's making tool sets this plugin brings (kit 2).</summary>
		internal HashSet<string> Offers { get; } = new(StringComparer.Ordinal);
	}

	private static readonly List<Entry> _entries = new();
	private static readonly Dictionary<string, (string Plugin, PluginPanel Panel)> _panels = new(StringComparer.Ordinal);
	private static bool _loaded;

	/// <summary>Every plugin Uplink knows of, built in and files (loaded or refused).</summary>
	public static IReadOnlyList<Entry> Entries => _entries;

	/// <summary>Plugin panels, by id.</summary>
	public static IReadOnlyDictionary<string, (string Plugin, PluginPanel Panel)> Panels => _panels;

	/// <summary>Plugins or their panels changed (rebuild Panels / HUD, the Plugins page and the telemetry panel list).</summary>
	public static event Action? Changed;

	/// <summary>Where messages and log lines go (the shell sets these).</summary>
	public static Action<string> SayTo { get; set; } = _ => { };
	public static Action<string> LogTo { get; set; } = m => System.Diagnostics.Trace.WriteLine("[plugins] " + m);

	/// <summary>The program's own plugins folder (shipped with Uplink).</summary>
	public static string ShippedFolder => Path.Combine(AppContext.BaseDirectory, "plugins");
	/// <summary>Plugins the racer added, in their Uplink folder.</summary>
	public static string AddedFolder => Path.Combine(UserData.Folder, "plugins");
	/// <summary>Each plugin's own files (its DataFolder).</summary>
	public static string DataRoot => Path.Combine(UserData.Folder, "plugin-data");

	public static PluginPanel? Panel(string id) => _panels.TryGetValue(id, out var p) ? p.Panel : null;
	public static string? PluginOfPanel(string id) => _panels.TryGetValue(id, out var p) ? p.Plugin : null;
	/// <summary>Uplink's making tool sets (kit 2) and the one plugin each comes from.</summary>
	public static readonly IReadOnlyDictionary<string, string> ToolSets = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		["routes"] = Plugins.CoDriver,
		["flight-courses"] = Plugins.CoPilot,
		["terrain"] = Plugins.Surveyor
	};

	/// <summary>
	/// Whether a plugin's making tools are here: its plugin file is loaded and running and offers them. A development build
	/// with no plugin file for it at all (run from the code) keeps the tools, so working on Uplink doesn't need signed files.
	/// </summary>
	public static bool Brings(string pluginId)
	{
		string? set = ToolSets.FirstOrDefault(kv => kv.Value == pluginId).Key;
		if (set == null) return true;
		Entry? file = _entries.FirstOrDefault(e => e.Info.Id == pluginId && e.Folder != null);
		if (file == null) return !_loaded || AppUpdate.Current.Version == "dev";
		return file.Started && file.Offers.Contains(set);
	}

	/// <summary>Why a plugin's tools aren't here, for its card: not installed, refused, or not running; null when they are.</summary>
	public static string? Missing(string pluginId)
	{
		if (!ToolSets.Values.Contains(pluginId) || !Plugins.On(pluginId) || Brings(pluginId)) return null;
		Entry? file = _entries.FirstOrDefault(e => e.Info.Id == pluginId && e.Folder != null);
		return file == null ? "Its plugin file isn't installed (it comes with Uplink - reinstall or update Uplink)"
			: file.Problem != null ? "Its plugin file wasn't loaded: " + file.Problem
			: "Its plugin file didn't start (see Settings ▸ Support ▸ log)";
	}

	/// <summary>What the kit loaded, one line each: plugin|id|version|state|signer|problem, then panel|id|plugin (--plugins-report).</summary>
	public static IEnumerable<string> Report()
	{
		foreach (Entry e in _entries)
			yield return $"plugin|{e.Info.Id}|{e.Version}|{(e.Problem != null ? "refused" : e.Started ? "started" : "loaded")}|{e.Signer}|{e.Problem}|{string.Join(",", e.Offers.OrderBy(o => o))}";
		foreach (var (id, p) in _panels) yield return $"panel|{id}|{p.Plugin}";
	}

	/// <summary>Makes a plugin's view; if the plugin fails, a line saying so takes its place (Uplink carries on).</summary>
	public static Control Make(Func<Control> make, string panelId, double width = double.NaN)
	{
		try
		{
			Control c = make();
			if (!double.IsNaN(width)) c.Width = width;
			return c;
		}
		catch (Exception ex)
		{
			LogTo($"{PluginOfPanel(panelId) ?? panelId}: its panel '{panelId}' failed - {ex.Message}");
			return new TextBlock { Text = "This plugin's panel couldn't be shown (see Settings ▸ Support ▸ log).", TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Avalonia.Thickness(10), Width = double.IsNaN(width) ? 240 : width };
		}
	}

	public static Func<Control>? SettingsOf(string pluginId) => _entries.FirstOrDefault(e => e.Info.Id == pluginId)?.Settings;

	/// <summary>
	/// Finds and checks every plugin once, at start: built-in ones (always), then plugin files. Plugins switched on start
	/// now; switching one on or off later starts or stops it.
	/// </summary>
	public static void Load(IEnumerable<(PluginInfo Info, IUplinkPlugin Plugin)> builtIn, bool developmentBuild)
	{
		if (_loaded) return;
		_loaded = true;
		Plugins.Migrate();
		foreach (var (info, plugin) in builtIn) _entries.Add(new Entry { Info = info, Instance = plugin, Version = "built in" });
		RemoveMarked();
		IReadOnlyList<string> keys = PluginTrust.Keys(developmentBuild);
		foreach ((string root, bool added) in new[] { (ShippedFolder, false), (AddedFolder, true) })
		{
			if (!Directory.Exists(root)) continue;
			foreach (string folder in Directory.EnumerateDirectories(root).OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
				_entries.Add(LoadFolder(folder, added, keys));
		}
		foreach (Entry e in _entries.Where(e => e.Problem != null)) LogTo($"{Path.GetFileName(e.Folder)}: not loaded - {e.Problem}");
		Plugins.Changed += Apply;
		Apply();
	}

	/// <summary>Checks one plugin folder and, when it's good, loads it (not started yet).</summary>
	private static Entry LoadFolder(string folder, bool added, IReadOnlyList<string> keys)
	{
		string name = Path.GetFileName(folder);
		PluginInfo Placeholder(string id) => new() { Id = id, Name = name, Lead = "", Logo = "", About = "", Ready = false, OptIn = true };
		string manifestPath = Path.Combine(folder, PluginManifest.FileName);
		if (!File.Exists(manifestPath)) return new Entry { Info = Placeholder("file:" + name), Folder = folder, Added = added, Problem = "it has no plugin.json" };
		PluginManifest? m = PluginManifest.Read(File.ReadAllText(manifestPath), out string? problem);
		if (m == null) return new Entry { Info = Placeholder("file:" + name), Folder = folder, Added = added, Problem = problem };
		PluginInfo info = new() { Id = m.Id, Name = m.Name, Lead = m.Lead, Logo = m.Logo.Length > 0 ? Path.Combine(folder, m.Logo) : "", About = m.About, OptIn = m.OptIn };
		if (_entries.Any(e => e.Info.Id == m.Id && e.Problem == null))
			return new Entry { Info = info with { Ready = false }, Folder = folder, Version = m.Version, Added = added, Problem = $"another plugin is already called '{m.Id}'" };
		PluginSignature.Check signed = PluginSignature.Verify(folder, keys);
		if (!signed.Ok) return new Entry { Info = info with { Ready = false }, Folder = folder, Version = m.Version, Added = added, Problem = signed.Problem, Signer = signed.Signer };
		try
		{
			var context = new PluginLoadContext(Path.Combine(folder, m.Assembly));
			Assembly assembly = context.LoadFromAssemblyPath(Path.Combine(folder, m.Assembly));
			Type? type = assembly.GetType(m.Entry, throwOnError: false);
			if (type == null || !typeof(IUplinkPlugin).IsAssignableFrom(type) || type.GetConstructor(Type.EmptyTypes) == null)
				return new Entry { Info = info with { Ready = false }, Folder = folder, Version = m.Version, Added = added, Signer = signed.Signer, Problem = $"{m.Entry} isn't an IUplinkPlugin with a plain constructor" };
			var plugin = (IUplinkPlugin)Activator.CreateInstance(type)!;
			LogTo($"{m.Id} {m.Version}: loaded (signed by {signed.Signer})");
			return new Entry { Info = info, Folder = folder, Version = m.Version, Added = added, Signer = signed.Signer, Instance = plugin };
		}
		catch (Exception ex) when (ex is IOException or BadImageFormatException or TypeLoadException or MissingMethodException or TargetInvocationException or FileLoadException)
		{
			return new Entry { Info = info with { Ready = false }, Folder = folder, Version = m.Version, Added = added, Signer = signed.Signer, Problem = "it couldn't be loaded: " + ex.Message };
		}
	}

	/// <summary>Starts plugins that are switched on and stops those switched off.</summary>
	private static void Apply()
	{
		foreach (Entry e in _entries.Where(e => e.Instance != null))
		{
			bool on = Plugins.On(e.Info.Id);
			if (on && !e.Started)
			{
				try { e.Instance!.Start(new Host(e)); e.Started = true; }
				catch (Exception ex) { LogTo($"{e.Info.Id}: didn't start - {ex.Message}"); }
			}
			else if (!on && e.Started)
			{
				try { e.Instance!.Stop(); }
				catch (Exception ex) { LogTo($"{e.Info.Id}: didn't stop cleanly - {ex.Message}"); }
				e.Started = false;
				e.Offers.Clear();
			}
		}
		Changed?.Invoke();
	}

	// ─────────────────────────── adding and removing plugin files

	/// <summary>
	/// Adds a plugin from a file (a .uplink-plugin or .zip holding plugin.json, its DLLs and plugin.sig): checked first, then
	/// put in the racer's Uplink folder. It loads the next time Uplink starts. Returns what happened.
	/// </summary>
	public static (bool Ok, string Message) Add(string packagePath, bool developmentBuild)
	{
		string staging = Path.Combine(Path.GetTempPath(), "uplink-plugin-" + Guid.NewGuid().ToString("N")[..8]);
		try
		{
			ZipFile.ExtractToDirectory(packagePath, staging);
			// plugin.json at the top, or in the only folder inside.
			string folder = File.Exists(Path.Combine(staging, PluginManifest.FileName)) ? staging
				: Directory.GetDirectories(staging) is { Length: 1 } one && File.Exists(Path.Combine(one[0], PluginManifest.FileName)) ? one[0] : "";
			if (folder.Length == 0) return (false, "That file isn't a plugin (no plugin.json in it).");
			PluginManifest? m = PluginManifest.Read(File.ReadAllText(Path.Combine(folder, PluginManifest.FileName)), out string? problem);
			if (m == null) return (false, "That plugin can't be used: " + problem + ".");
			PluginSignature.Check signed = PluginSignature.Verify(folder, PluginTrust.Keys(developmentBuild));
			if (!signed.Ok) return (false, $"{m.Name} wasn't added: {signed.Problem}. Only plugins signed by Interstellar eSports can be added.");
			if (_entries.Any(e => e.Info.Id == m.Id && !e.Added && e.Folder == null)) return (false, $"{m.Name} is built into Uplink already.");
			string target = Path.Combine(AddedFolder, m.Id);
			Directory.CreateDirectory(AddedFolder);
			// The plugin in use can't be replaced while it's loaded: the new one waits beside it and moves in at the next start.
			bool inUse = _entries.Any(e => e.Info.Id == m.Id && e.Instance != null);
			string into = inUse ? target + ".next" : target;
			if (Directory.Exists(into)) Directory.Delete(into, recursive: true);
			CopyFolder(folder, into);
			return (true, inUse ? $"{m.Name} {m.Version} is ready - restart Uplink to use it." : $"{m.Name} {m.Version} added (signed by {signed.Signer}) - restart Uplink to load it, then switch it on.");
		}
		catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
		{
			return (false, "The plugin couldn't be added: " + ex.Message);
		}
		finally
		{
			try { if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true); } catch (IOException) { }
		}
	}

	/// <summary>Marks an added plugin to be removed at the next start (its DLLs are in use until then).</summary>
	public static string MarkRemove(Entry e)
	{
		if (!e.Added || e.Folder == null) return "Only plugins you added can be removed.";
		try { File.WriteAllText(Path.Combine(e.Folder, "remove.txt"), DateTime.UtcNow.ToString("O")); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return "It couldn't be marked for removal: " + ex.Message; }
		Plugins.Set(e.Info.Id, false);
		return $"{e.Info.Name} is switched off and will be removed when Uplink next starts.";
	}

	/// <summary>At start: removes plugins marked for removal, and moves waiting new versions in.</summary>
	private static void RemoveMarked()
	{
		if (!Directory.Exists(AddedFolder)) return;
		foreach (string folder in Directory.GetDirectories(AddedFolder))
		{
			try
			{
				if (File.Exists(Path.Combine(folder, "remove.txt"))) { Directory.Delete(folder, recursive: true); continue; }
				if (folder.EndsWith(".next", StringComparison.Ordinal))
				{
					string target = folder[..^5];
					if (Directory.Exists(target)) Directory.Delete(target, recursive: true);
					Directory.Move(folder, target);
				}
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { LogTo($"{Path.GetFileName(folder)}: {ex.Message}"); }
		}
	}

	private static void CopyFolder(string from, string to)
	{
		Directory.CreateDirectory(to);
		foreach (string file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
		{
			string dest = Path.Combine(to, Path.GetRelativePath(from, file));
			Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
			File.Copy(file, dest, overwrite: true);
		}
	}

	// ─────────────────────────── what plugins read

	private static PluginPosition? _position;

	/// <summary>Uplink read a position (NavigationViewModel); plugins hear of it.</summary>
	public static void Moved(PositionSample here)
	{
		if (here.Local is not Vec3 at || string.IsNullOrEmpty(here.ContainerClassification)) return;
		_position = new PluginPosition(at.X, at.Y, at.Z, here.ContainerClassification, NavMapNotes.BodyName(here.ContainerClassification), here.TimestampUtc, here.Pitch, here.Yaw, here.Roll);
		Readings.Raise(_position);
	}

	private static readonly ReadingsImpl Readings = new();

	private sealed class ReadingsImpl : IPluginReadings
	{
		public PluginPosition? Position => _position;
		public TelemetrySnapshot? Telemetry => GameTelemetryHub.Current?.Latest;
		public bool TelemetryLive => GameTelemetryHub.Current?.Status is TelemetryStatus.Connected or TelemetryStatus.Sample;
		public event Action<PluginPosition>? Moved;

		public void Raise(PluginPosition p)
		{
			if (Moved == null) return;
			foreach (Action<PluginPosition> handler in Moved.GetInvocationList().Cast<Action<PluginPosition>>())
			{
				try { handler(p); }
				catch (Exception ex) { LogTo("a plugin's position handler failed: " + ex.Message); }
			}
		}
	}

	/// <summary>What one plugin gets: its folders, the readings, and a way to add panels and settings.</summary>
	private sealed class Host : IPluginHost
	{
		private readonly Entry _entry;
		public Host(Entry entry) => _entry = entry;

		public int Api => PluginManifest.CurrentApi;
		public string AppVersion => AppUpdate.Current.Version;
		public string DataFolder { get { string d = Path.Combine(DataRoot, _entry.Info.Id); Directory.CreateDirectory(d); return d; } }
		public string PluginFolder => _entry.Folder ?? AppContext.BaseDirectory;
		public IPluginReadings Readings => PluginRuntime.Readings;

		public void AddPanel(PluginPanel panel)
		{
			// A plugin file's panels must be its own telemetry panels (tele-<id>-...), so events' rules cover them and they can't
			// take over another panel. Built-in plugins keep the ids they always had (tele-dash).
			string prefix = "tele-" + _entry.Info.Id + "-";
			if (_entry.Folder != null && !panel.Id.StartsWith(prefix, StringComparison.Ordinal)) { LogTo($"{_entry.Info.Id}: panel '{panel.Id}' must start with {prefix}"); return; }
			if (!panel.Id.StartsWith("tele-", StringComparison.Ordinal)) { LogTo($"{_entry.Info.Id}: panel '{panel.Id}' must be a telemetry panel (tele-…)"); return; }
			if (_panels.TryGetValue(panel.Id, out var had) && had.Plugin != _entry.Info.Id) { LogTo($"{_entry.Info.Id}: panel '{panel.Id}' belongs to {had.Plugin}"); return; }
			_panels[panel.Id] = (_entry.Info.Id, panel);
			Changed?.Invoke();
		}

		public void AddSettings(Func<Control> settings) { _entry.Settings = settings; Changed?.Invoke(); }

		public void Offer(string toolSet)
		{
			// Each tool set has one plugin: a plugin file can't bring another's tools.
			if (!ToolSets.TryGetValue(toolSet, out string? owner) || owner != _entry.Info.Id) { LogTo($"{_entry.Info.Id}: can't offer '{toolSet}'"); return; }
			_entry.Offers.Add(toolSet);
			Changed?.Invoke();
		}
		public void Say(string message) => SayTo(_entry.Info.Name + ": " + message);
		public void Log(string message) => LogTo(_entry.Info.Id + ": " + message);
	}

	/// <summary>
	/// A plugin's own load context: its DLLs come from its folder, while the kit, Avalonia, Uplink's contracts and .NET come
	/// from Uplink, so both sides use the same types.
	/// </summary>
	private sealed class PluginLoadContext : AssemblyLoadContext
	{
		private static readonly string[] Shared = { "Uplink.Plugins", "Uplink.Contracts", "Uplink.Telemetry", "Avalonia", "Google.Protobuf", "Grpc", "System", "Microsoft", "netstandard", "mscorlib", "SkiaSharp", "HarfBuzzSharp", "MicroCom" };
		private readonly AssemblyDependencyResolver _resolver;
		private readonly string _folder;

		public PluginLoadContext(string mainAssembly) : base(Path.GetFileNameWithoutExtension(mainAssembly), isCollectible: false)
		{
			_resolver = new AssemblyDependencyResolver(mainAssembly);
			_folder = Path.GetDirectoryName(mainAssembly)!;
		}

		protected override Assembly? Load(AssemblyName name)
		{
			string n = name.Name ?? "";
			if (Shared.Any(s => n == s || n.StartsWith(s + ".", StringComparison.Ordinal))) return null;
			string? path = _resolver.ResolveAssemblyToPath(name);
			if (path == null && File.Exists(Path.Combine(_folder, n + ".dll"))) path = Path.Combine(_folder, n + ".dll");
			return path != null ? LoadFromAssemblyPath(path) : null;
		}

		protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
		{
			string? path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
			return path != null ? LoadUnmanagedDllFromPath(path) : IntPtr.Zero;
		}
	}
}
