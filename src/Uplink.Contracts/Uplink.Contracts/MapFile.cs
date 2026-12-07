using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Uplink.Contracts;

public static class MapFile
{
	private static readonly string[] KnownKinds = new string[2] { "station", "body" };

	private static readonly string[] KnownTypes = new string[2] { "anchor", "gate" };

	private static readonly string[] KnownModes = new string[1] { "distance" };

	private static readonly string[] KnownShow = new string[2] { "always", "hidden" };

	private static readonly string[] KnownBoundaries = new string[1] { "sphere" };

	public static bool IsSafeFileName(string? name)
	{
		if (string.IsNullOrEmpty(name) || name.Length > 120)
		{
			return false;
		}
		foreach (char c in name)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				return false;
			}
		}
		return name.Trim('.').Length > 0;
	}

	public static bool TryRead(string path, out MapDefinition? map, out string? problem)
	{
		map = null;
		problem = null;
		MapDefinitionDto mapDefinitionDto;
		try
		{
			using FileStream utf8Json = File.OpenRead(path);
			mapDefinitionDto = JsonSerializer.Deserialize(utf8Json, MapJsonContext.Default.MapDefinitionDto);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? true : false)
		{
			problem = path + " could not be read: " + ex.Message;
			return false;
		}
		if (mapDefinitionDto == null)
		{
			problem = path + " is empty";
			return false;
		}
		string directory = Path.GetDirectoryName(path) ?? "";
		return TryBuild(mapDefinitionDto, directory, out map, out problem);
	}

	public static bool TryParse(ReadOnlySpan<byte> json, string directory, out MapDefinition? map, out string? problem)
	{
		map = null;
		MapDefinitionDto mapDefinitionDto;
		try
		{
			mapDefinitionDto = JsonSerializer.Deserialize(json, MapJsonContext.Default.MapDefinitionDto);
		}
		catch (JsonException ex)
		{
			problem = "map.json is not readable JSON: " + ex.Message;
			return false;
		}
		if (mapDefinitionDto == null)
		{
			problem = "map.json is empty";
			return false;
		}
		return TryBuild(mapDefinitionDto, directory, out map, out problem);
	}

	public static byte[] Serialize(MapDefinition map)
	{
		MapDefinitionDto mapDefinitionDto = new MapDefinitionDto
		{
			FormatVersion = map.FormatVersion,
			Kind = ((map.Kind == MapKind.Body) ? "body" : "station"),
			Id = map.Id.ToString(),
			Name = map.Name,
			Location = map.Location,
			Frame = new MapFrameDto
			{
				Container = map.Frame.Container,
				ContainerId = map.Frame.ContainerId
			},
			Centre = new MapCentreDto
			{
				LocalKm = map.CentreKm
			},
			Range = new MapRangeDto
			{
				SphereRadiusKm = map.RangeKm
			}
		};
		MapGrid grid = map.Grid;
		mapDefinitionDto.Grid = (((object)grid != null) ? new MapGridDto
		{
			NormalLocal = grid.NormalLocal,
			ThroughKm = grid.ThroughKm,
			StepKm = grid.StepKm
		} : null);
		MapBoundary boundary = map.Boundary;
		mapDefinitionDto.Boundary = (((object)boundary != null) ? new MapBoundaryDto
		{
			Type = boundary.Type,
			RadiusKm = boundary.RadiusKm
		} : null);
		mapDefinitionDto.Models = map.Models.Select((MapModel m) => new MapModelDto
		{
			File = m.File,
			Meshes = m.Meshes,
			PositionKm = m.PositionKm,
			ScaleKmPerUnit = m.ScaleKmPerUnit,
			Rotation = new MapRotationDto
			{
				ModelUpToLocal = m.ModelUpToLocal,
				SpinDeg = m.SpinDeg
			}
		}).ToArray();
		mapDefinitionDto.Points = map.Points.Select((MapPoint p) =>
		{
			MapPointDto mapPointDto = new MapPointDto
			{
				Id = p.Id,
				Name = p.Name,
				Type = p.Type,
				Mode = p.Mode,
				Show = p.Show,
				LocalKm = p.LocalKm
			};
			MapGate gate = p.Gate;
			mapPointDto.Gate = (((object)gate != null) ? new MapGateDto
			{
				WidthM = gate.WidthM,
				HeightM = gate.HeightM,
				HeadingDeg = gate.HeadingDeg
			} : null);
			MapArea area = p.Area;
			mapPointDto.Area = (((object)area != null) ? new MapAreaDto
			{
				CentreKm = area.CentreKm,
				RadiusKm = area.RadiusKm
			} : null);
			return mapPointDto;
		}).ToArray();
		return JsonSerializer.SerializeToUtf8Bytes(mapDefinitionDto, MapWriteJsonContext.Default.MapDefinitionDto);
	}

	private static bool TryBuild(MapDefinitionDto dto, string directory, out MapDefinition? map, out string? problem)
	{
		map = null;
		int num = dto.FormatVersion ?? 1;
		if (num < 1 || num > 1)
		{
			problem = $"it is written in map format {num}, and this build reads up to {1} - a newer " + "Uplink made it, and reading it as far as this one understands could draw the wrong place";
			return false;
		}
		MapKind mapKind = MapKind.Station;
		string kind = dto.Kind;
		if (kind != null)
		{
			if (string.Equals(kind, "station", StringComparison.OrdinalIgnoreCase))
			{
				mapKind = MapKind.Station;
			}
			else
			{
				if (!string.Equals(kind, "body", StringComparison.OrdinalIgnoreCase))
				{
					problem = "the kind is '" + kind + "'; this understands " + string.Join(", ", KnownKinds);
					return false;
				}
				mapKind = MapKind.Body;
			}
		}
		if (!Guid.TryParse(dto.Id, out var result) || result == Guid.Empty)
		{
			problem = "'id' is '" + dto.Id + "', which is not a uuid - a map is named on the wire by this";
			return false;
		}
		string name = dto.Name;
		if (name == null || name.Length <= 0)
		{
			problem = "'name' is missing";
			return false;
		}
		string location = dto.Location;
		if (location == null || location.Length <= 0)
		{
			problem = "'location' is missing - the same container is reused by places that are not the same place, so it cannot be derived from the frame";
			return false;
		}
		string text = dto.Frame?.Container;
		int valueOrDefault;
		double[] triple;
		double valueOrDefault2;
		MapGrid grid;
		List<MapModel> list;
		MapBoundary boundary;
		if (text != null && text.Length > 0)
		{
			int? containerId = dto.Frame.ContainerId;
			if (containerId.HasValue)
			{
				valueOrDefault = containerId.GetValueOrDefault();
				if (!TryTriple(dto.Centre?.LocalKm, "centre.localKm", out triple, out problem))
				{
					return false;
				}
				double? num2 = dto.Range?.SphereRadiusKm;
				if (num2.HasValue)
				{
					valueOrDefault2 = num2.GetValueOrDefault();
					if (!(valueOrDefault2 <= 0.0) && double.IsFinite(valueOrDefault2))
					{
						grid = null;
						MapGridDto grid2 = dto.Grid;
						if (grid2 != null)
						{
							if (!TryTriple(grid2.NormalLocal, "grid.normalLocal", out double[] triple2, out problem))
							{
								return false;
							}
							if (!TryTriple(grid2.ThroughKm, "grid.throughKm", out double[] triple3, out problem))
							{
								return false;
							}
							double valueOrDefault3 = grid2.StepKm.GetValueOrDefault();
							if (valueOrDefault3 <= 0.0 || !double.IsFinite(valueOrDefault3))
							{
								problem = "'grid.stepKm' must be a positive number";
								return false;
							}
							grid = new MapGrid(triple2, triple3, valueOrDefault3);
						}
						list = new List<MapModel>();
						MapModelDto[] array = dto.Models ?? Array.Empty<MapModelDto>();
						int num3 = 0;
						while (num3 < array.Length)
						{
							MapModelDto mapModelDto = array[num3];
							if (!IsSafeFileName(mapModelDto.File))
							{
								problem = "a model's 'file' is '" + mapModelDto.File + "', which is not a plain file name beside the map";
								return false;
							}
							if (!TryTriple(mapModelDto.PositionKm, "a model's positionKm", out double[] triple4, out problem))
							{
								return false;
							}
							num2 = mapModelDto.ScaleKmPerUnit;
							if (num2.HasValue)
							{
								double valueOrDefault4 = num2.GetValueOrDefault();
								if (!(valueOrDefault4 <= 0.0) && double.IsFinite(valueOrDefault4))
								{
									double[] triple5 = new double[3] { 0.0, 0.0, 1.0 };
									double num4 = 0.0;
									MapRotationDto rotation = mapModelDto.Rotation;
									if (rotation != null)
									{
										if (rotation.ModelUpToLocal != null && !TryTriple(rotation.ModelUpToLocal, "model '" + mapModelDto.File + "' rotation.modelUpToLocal", out triple5, out problem))
										{
											return false;
										}
										num4 = rotation.SpinDeg.GetValueOrDefault();
										if (!double.IsFinite(num4))
										{
											problem = "model '" + mapModelDto.File + "' has a spinDeg that is not a number";
											return false;
										}
									}
									list.Add(new MapModel(mapModelDto.File, mapModelDto.Meshes ?? Array.Empty<string>(), triple4, valueOrDefault4, triple5, num4));
									num3++;
									continue;
								}
							}
							problem = "model '" + mapModelDto.File + "' has no usable 'scaleKmPerUnit'. It cannot be defaulted: a model's declared unit is whatever its exporter wrote, and this one would be three centimetres across";
							return false;
						}
						if (list.Count > 3)
						{
							problem = $"there are {list.Count} models and a map may place {3}";
							return false;
						}
						boundary = null;
						MapBoundaryDto boundary2 = dto.Boundary;
						if (boundary2 != null)
						{
							bool flag = false;
							string[] knownBoundaries = KnownBoundaries;
							foreach (string b in knownBoundaries)
							{
								if (string.Equals(boundary2.Type, b, StringComparison.OrdinalIgnoreCase))
								{
									flag = true;
								}
							}
							if (!flag)
							{
								problem = "the boundary is '" + boundary2.Type + "'; this understands " + string.Join(", ", KnownBoundaries);
								return false;
							}
							num2 = boundary2.RadiusKm;
							if (num2.HasValue)
							{
								double valueOrDefault5 = num2.GetValueOrDefault();
								if (!(valueOrDefault5 <= 0.0) && double.IsFinite(valueOrDefault5))
								{
									boundary = new MapBoundary(boundary2.Type, valueOrDefault5);
									goto IL_04fe;
								}
							}
							problem = "the boundary has no usable 'radiusKm'. It cannot be defaulted from the range: the range is how much the view frames and this is a limit somebody can cross";
							return false;
						}
						goto IL_04fe;
					}
				}
				problem = "'range.sphereRadiusKm' must be a positive number - it is what the view frames on, and without it the scale is whatever anybody happened to fly";
				return false;
			}
		}
		problem = "'frame' needs a container and a containerId: without them a recording's local coordinates cannot be known to be in the same frame as the map";
		return false;
		IL_04fe:
		List<MapPoint> list2 = new List<MapPoint>();
		MapPointDto[] array2 = dto.Points ?? Array.Empty<MapPointDto>();
		foreach (MapPointDto mapPointDto in array2)
		{
			string pointId = mapPointDto.Id;
			if (pointId == null || pointId.Length <= 0)
			{
				problem = "a point has no 'id', and a point that cannot be named cannot be referred to";
				return false;
			}
			if (!Known(mapPointDto.Type, KnownTypes, "type", pointId, ref problem))
			{
				return false;
			}
			if (!Known(mapPointDto.Mode, KnownModes, "mode", pointId, ref problem))
			{
				return false;
			}
			if (!Known(mapPointDto.Show, KnownShow, "show", pointId, ref problem))
			{
				return false;
			}
			if (list2.Any((MapPoint known) => string.Equals(known.Id, pointId, StringComparison.Ordinal)))
			{
				problem = "two points are called '" + pointId + "'; a course names a point by its id";
				return false;
			}
			if (!TryTriple(mapPointDto.LocalKm, "point '" + pointId + "' localKm", out double[] triple6, out problem))
			{
				return false;
			}
			if (!TryGate(mapPointDto, pointId, mapKind, out MapGate gate, out problem))
			{
				return false;
			}
			if (!TryArea(mapPointDto, pointId, triple6, out MapArea area, out problem))
			{
				return false;
			}
			list2.Add(new MapPoint(pointId, mapPointDto.Name ?? pointId, mapPointDto.Type, mapPointDto.Mode, mapPointDto.Show, triple6, gate, area));
		}
		if (list.Count == 0 && list2.Count == 0 && mapKind == MapKind.Station)
		{
			problem = "there are no models and no points, so there is nothing to draw - a map of a planet or moon says \"kind\": \"body\"";
			return false;
		}
		problem = null;
		map = new MapDefinition
		{
			FormatVersion = num,
			Kind = mapKind,
			Id = result,
			Name = name,
			Location = location,
			Frame = new MapFrame(text, valueOrDefault),
			CentreKm = triple,
			RangeKm = valueOrDefault2,
			Grid = grid,
			Boundary = boundary,
			Models = list.ToArray(),
			Points = list2.ToArray(),
			Directory = directory
		};
		return true;
	}

	private static bool TryGate(MapPointDto p, string pointId, MapKind kind, out MapGate? gate, out string? problem)
	{
		gate = null;
		problem = null;
		if (!string.Equals(p.Type, "gate", StringComparison.OrdinalIgnoreCase))
		{
			if (p.Gate == null)
			{
				return true;
			}
			problem = $"point '{pointId}' has a 'gate' but is not a gate (its type is '{p.Type}')";
			return false;
		}
		if (kind != MapKind.Body)
		{
			problem = "point '" + pointId + "' is a gate on a station map. A gate's heading is measured from north on a body, and a station map has no north yet";
			return false;
		}
		MapGateDto gate2 = p.Gate;
		if (gate2 == null)
		{
			problem = "point '" + pointId + "' is a gate with no 'gate' - its widthM, heightM and headingDeg";
			return false;
		}
		double? widthM = gate2.WidthM;
		if (widthM.HasValue)
		{
			double valueOrDefault = widthM.GetValueOrDefault();
			if (valueOrDefault > 0.0 && double.IsFinite(valueOrDefault))
			{
				widthM = gate2.HeightM;
				if (widthM.HasValue)
				{
					double valueOrDefault2 = widthM.GetValueOrDefault();
					if (valueOrDefault2 > 0.0 && double.IsFinite(valueOrDefault2))
					{
						widthM = gate2.HeadingDeg;
						if (widthM.HasValue)
						{
							double valueOrDefault3 = widthM.GetValueOrDefault();
							if (double.IsFinite(valueOrDefault3) && !(valueOrDefault3 < 0.0) && !(valueOrDefault3 >= 360.0))
							{
								gate = new MapGate(valueOrDefault, valueOrDefault2, valueOrDefault3);
								return true;
							}
						}
						problem = "gate '" + pointId + "' has no usable 'headingDeg' - the direction it is flown through, from 0 (north) to under 360";
						return false;
					}
				}
				problem = "gate '" + pointId + "' has no usable 'heightM' - metres tall, more than zero";
				return false;
			}
		}
		problem = "gate '" + pointId + "' has no usable 'widthM' - metres across, more than zero";
		return false;
	}

	private static bool TryArea(MapPointDto p, string pointId, double[] at, out MapArea? area, out string? problem)
	{
		area = null;
		problem = null;
		MapAreaDto area2 = p.Area;
		if (area2 == null)
		{
			return true;
		}
		if (!string.Equals(p.Show, "hidden", StringComparison.OrdinalIgnoreCase))
		{
			problem = $"point '{pointId}' has an 'area' and is shown '{p.Show}'. An area stands in for a hidden point";
			return false;
		}
		if (!TryTriple(area2.CentreKm, "point '" + pointId + "' area centreKm", out double[] triple, out problem))
		{
			return false;
		}
		double? radiusKm = area2.RadiusKm;
		if (radiusKm.HasValue)
		{
			double valueOrDefault = radiusKm.GetValueOrDefault();
			if (valueOrDefault > 0.0 && double.IsFinite(valueOrDefault))
			{
				double num = at[0] - triple[0];
				double num2 = at[1] - triple[1];
				double num3 = at[2] - triple[2];
				double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
				if (num4 > valueOrDefault)
				{
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(108, 3, invariantCulture);
					handler.AppendLiteral("point '");
					handler.AppendFormatted(pointId);
					handler.AppendLiteral("' is ");
					handler.AppendFormatted(num4, "0.0");
					handler.AppendLiteral(" km from the centre of its area, which is ");
					handler.AppendFormatted(valueOrDefault, "0.#");
					handler.AppendLiteral(" km across the radius - the area has to hold its point");
					problem = string.Create(invariantCulture, ref handler);
					return false;
				}
				area = new MapArea(triple, valueOrDefault);
				return true;
			}
		}
		problem = "point '" + pointId + "' has an area with no usable 'radiusKm' - kilometres, more than zero";
		return false;
	}

	private static bool Known(string? value, string[] allowed, string field, string pointId, ref string? problem)
	{
		foreach (string b in allowed)
		{
			if (string.Equals(value, b, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		problem = $"point '{pointId}' has {field} '{value}'; this understands {string.Join(", ", allowed)}";
		return false;
	}

	private static bool TryTriple(double[]? values, string field, out double[] triple, out string? problem)
	{
		triple = Array.Empty<double>();
		if (values == null || values.Length != 3)
		{
			problem = "'" + field + "' needs three numbers, and has " + ((values == null) ? "none" : values.Length.ToString());
			return false;
		}
		for (int i = 0; i < values.Length; i++)
		{
			if (!double.IsFinite(values[i]))
			{
				problem = "'" + field + "' contains a value that is not a number";
				return false;
			}
		}
		triple = values;
		problem = null;
		return true;
	}
}
