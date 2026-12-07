using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace Uplink.ViewHost;

public sealed class ViewerAssets
{
	private sealed class Asset(byte[] Content, string ETag, string ContentType, string Origin) : IEquatable<Asset>
	{
		[CompilerGenerated]
		private readonly byte[] Content__BackingField = Content;

		[CompilerGenerated]
		private readonly string ETag__BackingField = ETag;

		[CompilerGenerated]
		private readonly string ContentType__BackingField = ContentType;

		[CompilerGenerated]
		private readonly string Origin__BackingField = Origin;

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

		public string ETag
		{
			[CompilerGenerated]
			get
			{
				return ETag__BackingField;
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

		public string Origin
		{
			[CompilerGenerated]
			get
			{
				return Origin__BackingField;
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
			builder.Append(", ETag = ");
			builder.Append((object?)ETag);
			builder.Append(", ContentType = ");
			builder.Append((object?)ContentType);
			builder.Append(", Origin = ");
			builder.Append((object?)Origin);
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Content__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ETag__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ContentType__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Origin__BackingField);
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
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<byte[]>.Default.Equals(Content__BackingField, other.Content__BackingField) && EqualityComparer<string>.Default.Equals(ETag__BackingField, other.ETag__BackingField) && EqualityComparer<string>.Default.Equals(ContentType__BackingField, other.ContentType__BackingField))
				{
					return EqualityComparer<string>.Default.Equals(Origin__BackingField, other.Origin__BackingField);
				}
				return false;
			}
			return true;
		}
	}

	private readonly Dictionary<string, Asset> _assets = new Dictionary<string, Asset>(StringComparer.Ordinal);

	private static readonly (string Path, string Resource, string ContentType)[] Known = new (string, string, string)[2]
	{
		("/", "Uplink.OperatorClient.Viewer.index.html", "text/html; charset=utf-8"),
		("/rcv.js", "Uplink.OperatorClient.Viewer.rcv.js", "application/javascript; charset=utf-8")
	};

	private static string FileNameFor(string path)
	{
		if (!(path == "/"))
		{
			return path.TrimStart('/');
		}
		return "index.html";
	}

	public ViewerAssets(string? overrideRoot = null)
	{
		(string, string, string)[] known = Known;
		for (int i = 0; i < known.Length; i++)
		{
			(string, string, string) tuple = known[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			byte[] array = null;
			string origin = "embedded";
			if (!string.IsNullOrWhiteSpace(overrideRoot))
			{
				string text = Path.Combine(overrideRoot, FileNameFor(item));
				if (File.Exists(text))
				{
					array = File.ReadAllBytes(text);
					origin = text;
				}
			}
			if (array == null)
			{
				array = ReadEmbedded(item2);
			}
			string text2 = Convert.ToHexString(SHA256.HashData(array).AsSpan(0, 8));
			_assets[item] = new Asset(array, "\"" + text2 + "\"", item3, origin);
		}
	}

	private static byte[] ReadEmbedded(string resourceName)
	{
		using Stream stream = typeof(ViewerAssets).Assembly.GetManifestResourceStream(resourceName) ?? throw new InvalidOperationException("Embedded resource '" + resourceName + "' is missing. Check the EmbeddedResource items and their LogicalName in Uplink.OperatorClient.csproj.");
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	public bool TryGet(string path, out byte[] content, out string etag, out string contentType)
	{
		if (_assets.TryGetValue(path, out Asset value))
		{
			content = value.Content;
			etag = value.ETag;
			contentType = value.ContentType;
			return true;
		}
		content = Array.Empty<byte>();
		etag = string.Empty;
		contentType = string.Empty;
		return false;
	}
}
