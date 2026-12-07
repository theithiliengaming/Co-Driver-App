using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace Uplink.Contracts;

public static class MapEditing
{
	public sealed class Place(string Name, double[] LocalKm) : IEquatable<Place>
	{
		[CompilerGenerated]
		private readonly string Name__BackingField = Name;

		[CompilerGenerated]
		private readonly double[] LocalKm__BackingField = LocalKm;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Place);
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return Name__BackingField;
			}
		}

		public double[] LocalKm
		{
			[CompilerGenerated]
			get
			{
				return LocalKm__BackingField;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Place");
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
			builder.Append("Name = ");
			builder.Append((object?)Name);
			builder.Append(", LocalKm = ");
			builder.Append(LocalKm);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Place? left, Place? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Place? left, Place? right)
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
			return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name__BackingField)) * -1521134295 + EqualityComparer<double[]>.Default.GetHashCode(LocalKm__BackingField);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Place);
		}

		[CompilerGenerated]
		public bool Equals(Place? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
				{
					return EqualityComparer<double[]>.Default.Equals(LocalKm__BackingField, other.LocalKm__BackingField);
				}
				return false;
			}
			return true;
		}
	}

	public static MapDefinition FromPlaces(string name, string location, MapKind kind, string container, int containerId, IReadOnlyList<Place> places)
	{
		double[] centre = new double[3];
		if (kind == MapKind.Station && places.Count > 0)
		{
			int axis;
			for (axis = 0; axis < 3; axis++)
			{
				centre[axis] = places.Average((Place p) => p.LocalKm[axis]);
			}
		}
		double num = ((places.Count == 0) ? 0.0 : places.Max((Place p) => Distance(p.LocalKm, centre)));
		List<MapPoint> list = new List<MapPoint>();
		foreach (Place place in places)
		{
			string id = PointId(place.Name, list.Select((MapPoint p) => p.Id));
			list.Add(new MapPoint(id, place.Name, "anchor", "distance", "always", place.LocalKm.ToArray()));
		}
		return new MapDefinition
		{
			Id = Guid.NewGuid(),
			Name = name,
			Location = location,
			Kind = kind,
			Frame = new MapFrame(container, containerId),
			CentreKm = centre,
			RangeKm = Math.Max(1.0, Math.Round(num * 1.25, 3)),
			Models = Array.Empty<MapModel>(),
			Points = list.ToArray()
		};
	}

	public static string PointId(string name, IEnumerable<string> taken)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = name.ToLowerInvariant();
		foreach (char c in text)
		{
			if (char.IsAsciiLetterOrDigit(c))
			{
				stringBuilder.Append(c);
			}
			else if (stringBuilder.Length > 0)
			{
				if (stringBuilder[stringBuilder.Length - 1] != '-')
				{
					stringBuilder.Append('-');
				}
			}
		}
		string text2 = stringBuilder.ToString().Trim('-');
		if (text2.Length == 0)
		{
			text2 = "point";
		}
		if (text2.Length > 40)
		{
			text2 = text2.Substring(0, 40).TrimEnd('-');
		}
		HashSet<string> hashSet = taken.ToHashSet(StringComparer.Ordinal);
		if (!hashSet.Contains(text2))
		{
			return text2;
		}
		int num = 2;
		string text3;
		while (true)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
			handler.AppendFormatted(text2);
			handler.AppendLiteral("-");
			handler.AppendFormatted(num);
			text3 = string.Create(invariantCulture, ref handler);
			if (!hashSet.Contains(text3))
			{
				break;
			}
			num++;
		}
		return text3;
	}

	public static bool TryPack(MapDefinition edited, IReadOnlyDictionary<string, byte[]> models, MapPackageContent? original, out byte[] package, out string? problem)
	{
		package = Array.Empty<byte>();
		MapDefinition mapDefinition = edited with
		{
			Directory = ""
		};
		byte[] array = (((object)original != null && Same(mapDefinition, original.Map)) ? original.MapJson : MapFile.Serialize(mapDefinition));
		if (!MapFile.TryParse(array, "", out MapDefinition _, out problem))
		{
			return false;
		}
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>(StringComparer.Ordinal);
		MapModel[] models2 = mapDefinition.Models;
		foreach (MapModel mapModel in models2)
		{
			if (!models.TryGetValue(mapModel.File, out byte[] value))
			{
				problem = "the map places '" + mapModel.File + "' and the file is not here - add it again";
				return false;
			}
			dictionary[mapModel.File] = value;
		}
		package = MapPackage.Pack(array, dictionary);
		MapPackageContent content;
		return MapPackage.TryUnpack(package, out content, out problem);
	}

	public static bool Same(MapDefinition a, MapDefinition b)
	{
		return JsonSerializer.Serialize(a with
		{
			Directory = ""
		}, MapWireJsonContext.Default.MapDefinition) == JsonSerializer.Serialize(b with
		{
			Directory = ""
		}, MapWireJsonContext.Default.MapDefinition);
	}

	public static string FileNameFor(MapDefinition map)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string name = map.Name;
		foreach (char c in name)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '_') ? true : false);
				flag = flag2;
			}
			stringBuilder2.Append(flag ? c : '_');
		}
		string text = stringBuilder.ToString().Trim('_');
		return ((text.Length > 0) ? text : map.Id.ToString("N", CultureInfo.InvariantCulture)) + ".pfmap";
	}

	private static double Distance(double[] a, double[] b)
	{
		double num = a[0] - b[0];
		double num2 = a[1] - b[1];
		double num3 = a[2] - b[2];
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}
}
