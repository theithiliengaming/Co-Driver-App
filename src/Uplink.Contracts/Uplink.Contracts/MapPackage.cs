using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Uplink.Contracts;

public static class MapPackage
{
	private static readonly DateTimeOffset Fixed = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

	public static byte[] FromFolder(MapDefinition map)
	{
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>(StringComparer.Ordinal);
		MapModel[] models = map.Models;
		foreach (MapModel mapModel in models)
		{
			dictionary[mapModel.File] = File.ReadAllBytes(Path.Combine(map.Directory, mapModel.File));
		}
		return Pack(File.ReadAllBytes(Path.Combine(map.Directory, "map.json")), dictionary);
	}

	public static byte[] Pack(byte[] mapJson, IReadOnlyDictionary<string, byte[]> files)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (ZipArchive zip = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
		{
			Add(zip, "map.json", mapJson);
			foreach (var (name, content) in files.OrderBy((KeyValuePair<string, byte[]> f) => f.Key, StringComparer.Ordinal))
			{
				Add(zip, name, content);
			}
		}
		return memoryStream.ToArray();
	}

	private static void Add(ZipArchive zip, string name, byte[] content)
	{
		ZipArchiveEntry zipArchiveEntry = zip.CreateEntry(name, CompressionLevel.Optimal);
		zipArchiveEntry.LastWriteTime = Fixed;
		using Stream stream = zipArchiveEntry.Open();
		stream.Write(content);
	}

	public static bool TryUnpack(byte[] package, out MapPackageContent? content, out string? problem)
	{
		content = null;
		Dictionary<string, byte[]> files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
		byte[] array = null;
		long num = 0L;
		try
		{
			using ZipArchive zipArchive = new ZipArchive(new MemoryStream(package, writable: false), ZipArchiveMode.Read);
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string fullName = entry.FullName;
				if (!MapFile.IsSafeFileName(fullName))
				{
					problem = "the package holds '" + fullName + "', which is not a file name a map may have - a package holds map.json and the models it names, at the top, and nothing else";
					return false;
				}
				if (files.ContainsKey(fullName) || (fullName == "map.json" && array != null))
				{
					problem = "the package holds '" + fullName + "' twice";
					return false;
				}
				if (!TryReadBounded(entry, 33554432 - num, out byte[] bytes, out problem))
				{
					return false;
				}
				num += bytes.Length;
				if (fullName == "map.json")
				{
					array = bytes;
				}
				else
				{
					files[fullName] = bytes;
				}
			}
		}
		catch (InvalidDataException ex)
		{
			problem = "that is not a map package: " + ex.Message;
			return false;
		}
		if (array == null)
		{
			problem = "the package has no map.json";
			return false;
		}
		if (!MapFile.TryParse(array, "", out MapDefinition map, out problem) || (object)map == null)
		{
			return false;
		}
		HashSet<string> named = map.Models.Select((MapModel m) => m.File).ToHashSet(StringComparer.Ordinal);
		string text = named.FirstOrDefault((string file) => !files.ContainsKey(file));
		if (text != null)
		{
			problem = "the map names model '" + text + "' and the package does not hold it";
			return false;
		}
		string text2 = files.Keys.FirstOrDefault((string file) => !named.Contains(file));
		if (text2 != null)
		{
			problem = "the package holds '" + text2 + "', which the map does not name - a package holds the map and its models";
			return false;
		}
		content = new MapPackageContent(map, array, files);
		problem = null;
		return true;
	}

	private static bool TryReadBounded(ZipArchiveEntry entry, long left, out byte[] bytes, out string? problem)
	{
		bytes = Array.Empty<byte>();
		long num = Math.Min(16777216L, left);
		using Stream stream = entry.Open();
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[81920];
		int num2;
		while ((num2 = stream.Read(array, 0, array.Length)) > 0)
		{
			if (memoryStream.Length + num2 > num)
			{
				problem = ((memoryStream.Length + num2 > 16777216) ? $"'{entry.FullName}' is over {16} MB unpacked" : $"the package is over {32} MB unpacked");
				return false;
			}
			memoryStream.Write(array, 0, num2);
		}
		bytes = memoryStream.ToArray();
		problem = null;
		return true;
	}

	public static string RevisionOf(byte[] mapJson, IReadOnlyDictionary<string, byte[]> files)
	{
		IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
		try
		{
			Feed("map.json", mapJson);
			foreach (var (name, content) in files.OrderBy((KeyValuePair<string, byte[]> f) => f.Key, StringComparer.Ordinal))
			{
				Feed(name, content);
			}
			return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
		}
		finally
		{
			if (hash != null)
			{
				((IDisposable)hash).Dispose();
			}
		}
		void Feed(string s, byte[] array2)
		{
			hash.AppendData(Encoding.UTF8.GetBytes(s));
			hash.AppendData(BitConverter.GetBytes((long)array2.Length));
			hash.AppendData(array2);
		}
	}

	public static bool TryInstall(MapPackageContent content, string root, out MapDefinition? installed, out string? problem)
	{
		installed = null;
		try
		{
			Directory.CreateDirectory(root);
			string text = MapCatalogue.Read(root).Find(content.Map.Id)?.Directory ?? Path.Combine(root, content.Map.Id.ToString("N", CultureInfo.InvariantCulture));
			string text2 = text + ".incoming";
			string text3 = text + ".old";
			if (Directory.Exists(text2))
			{
				Directory.Delete(text2, recursive: true);
			}
			if (Directory.Exists(text3))
			{
				Directory.Delete(text3, recursive: true);
			}
			Directory.CreateDirectory(text2);
			File.WriteAllBytes(Path.Combine(text2, "map.json"), content.MapJson);
			foreach (var (path, bytes) in content.Files)
			{
				File.WriteAllBytes(Path.Combine(text2, path), bytes);
			}
			if (Directory.Exists(text))
			{
				Directory.Move(text, text3);
			}
			Directory.Move(text2, text);
			if (Directory.Exists(text3))
			{
				Directory.Delete(text3, recursive: true);
			}
			if (!MapFile.TryRead(Path.Combine(text, "map.json"), out installed, out problem))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			problem = "the map could not be written into " + root + ": " + ex.Message;
			return false;
		}
	}

	public static bool TryRemove(Guid id, string root, out string? problem)
	{
		try
		{
			MapDefinition mapDefinition = MapCatalogue.Read(root).Find(id);
			if ((object)mapDefinition == null)
			{
				problem = $"there is no map {id} in {root}";
				return false;
			}
			Directory.Delete(mapDefinition.Directory, recursive: true);
			problem = null;
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			problem = $"map {id} could not be removed: {ex.Message}";
			return false;
		}
	}
}
