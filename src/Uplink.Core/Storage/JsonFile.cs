using System.Text.Json;
using System.Text.Json.Serialization;

namespace Uplink.Core.Storage;

/// <summary>
/// A small JSON document on disk, written atomically (temp file + rename) so a crash mid-write
/// never leaves half a file. Fine for hundreds of racers and thousands of results; swap for a
/// database when the numbers outgrow that.
/// </summary>
public sealed class JsonFile<T> where T : class, new()
{
	public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
	{
		WriteIndented = true,
		Converters = { new JsonStringEnumConverter() }
	};

	private readonly string _path;
	private readonly object _gate = new();

	public JsonFile(string path)
	{
		_path = path;
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
	}

	public T Load()
	{
		lock (_gate)
		{
			if (!File.Exists(_path)) return new T();
			using var stream = File.OpenRead(_path);
			return JsonSerializer.Deserialize<T>(stream, Options) ?? new T();
		}
	}

	public void Save(T value)
	{
		lock (_gate)
		{
			var temp = _path + ".tmp";
			File.WriteAllBytes(temp, JsonSerializer.SerializeToUtf8Bytes(value, Options));
			File.Move(temp, _path, overwrite: true);
		}
	}
}
