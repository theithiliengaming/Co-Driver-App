using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Uplink.Contracts;

namespace Uplink.ViewHost;

public sealed class MapAssets
{
	private sealed class Asset(byte[] Content, string ContentType) : IEquatable<Asset>
	{
		[CompilerGenerated]
		private readonly byte[] Content__BackingField = Content;

		[CompilerGenerated]
		private readonly string ContentType__BackingField = ContentType;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Asset);
			}
		}

		public byte[] Content
		{
			[CompilerGenerated]
			get
			{
				return Content__BackingField;
			}
		}

		public string ContentType
		{
			[CompilerGenerated]
			get
			{
				return ContentType__BackingField;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Asset");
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
			builder.Append("Content = ");
			builder.Append(Content);
			builder.Append(", ContentType = ");
			builder.Append((object?)ContentType);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Asset? left, Asset? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Asset? left, Asset? right)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Content__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ContentType__BackingField);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Asset);
		}

		[CompilerGenerated]
		public bool Equals(Asset? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(Content__BackingField, other.Content__BackingField))
				{
					return EqualityComparer<string>.Default.Equals(ContentType__BackingField, other.ContentType__BackingField);
				}
				return false;
			}
			return true;
		}
	}

	private readonly Dictionary<string, Asset> _assets = new Dictionary<string, Asset>(StringComparer.Ordinal);

	[CompilerGenerated]
	private readonly IReadOnlyList<string> Problems__BackingField;

	[CompilerGenerated]
	private readonly int Count__BackingField;

	public static MapAssets None { get; } = new MapAssets(Array.Empty<MapDefinition>());

	public MapAssets(MapCatalogue? catalogue)
		: this(catalogue?.Maps ?? Array.Empty<MapDefinition>())
	{
	}

	public MapAssets(IReadOnlyList<MapDefinition> maps)
	{
		List<string> list = new List<string>();
		List<MapIndexEntry> list2 = new List<MapIndexEntry>();
		foreach (MapDefinition map in maps)
		{
			_assets[$"/maps/{map.Id}/map.json"] = new Asset(JsonSerializer.SerializeToUtf8Bytes(map, MapWireJsonContext.Default.MapDefinition), "application/json; charset=utf-8");
			list2.Add(new MapIndexEntry
			{
				Id = map.Id,
				Name = map.Name,
				Kind = map.Kind.ToString(),
				Container = map.Frame.Container
			});
			MapModel[] models = map.Models;
			foreach (MapModel mapModel in models)
			{
				string path = Path.Combine(map.Directory, mapModel.File);
				if (!File.Exists(path))
				{
					list.Add($"{map.Name}: {mapModel.File} is not in {map.Directory}");
					continue;
				}
				try
				{
					_assets[$"/maps/{map.Id}/{mapModel.File}"] = new Asset(File.ReadAllBytes(path), "model/gltf-binary");
				}
				catch (IOException ex)
				{
					list.Add($"{map.Name}: {mapModel.File} could not be read - {ex.Message}");
				}
			}
		}
		_assets["/maps/index.json"] = new Asset(JsonSerializer.SerializeToUtf8Bytes(list2, ViewerJsonContext.Default.ListMapIndexEntry), "application/json; charset=utf-8");
		Problems__BackingField = list;
		Count__BackingField = maps.Count;
	}

	public bool TryGet(string path, out byte[] content, out string contentType)
	{
		if (_assets.TryGetValue(path, out Asset value))
		{
			content = value.Content;
			contentType = value.ContentType;
			return true;
		}
		content = Array.Empty<byte>();
		contentType = string.Empty;
		return false;
	}
}
