using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Uplink.Contracts;

[JsonSerializable(typeof(MapDefinitionDto))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class MapWriteJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<MapDefinitionDto>? _MapDefinitionDto;

	private JsonTypeInfo<int?>? _NullableInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_centreKm = JsonEncodedText.Encode("centreKm");

	private static readonly JsonEncodedText PropName_radiusKm = JsonEncodedText.Encode("radiusKm");

	private static readonly JsonEncodedText PropName_type = JsonEncodedText.Encode("type");

	private static readonly JsonEncodedText PropName_localKm = JsonEncodedText.Encode("localKm");

	private static readonly JsonEncodedText PropName_formatVersion = JsonEncodedText.Encode("formatVersion");

	private static readonly JsonEncodedText PropName_kind = JsonEncodedText.Encode("kind");

	private static readonly JsonEncodedText PropName_id = JsonEncodedText.Encode("id");

	private static readonly JsonEncodedText PropName_name = JsonEncodedText.Encode("name");

	private static readonly JsonEncodedText PropName_location = JsonEncodedText.Encode("location");

	private static readonly JsonEncodedText PropName_frame = JsonEncodedText.Encode("frame");

	private static readonly JsonEncodedText PropName_centre = JsonEncodedText.Encode("centre");

	private static readonly JsonEncodedText PropName_range = JsonEncodedText.Encode("range");

	private static readonly JsonEncodedText PropName_grid = JsonEncodedText.Encode("grid");

	private static readonly JsonEncodedText PropName_boundary = JsonEncodedText.Encode("boundary");

	private static readonly JsonEncodedText PropName_models = JsonEncodedText.Encode("models");

	private static readonly JsonEncodedText PropName_points = JsonEncodedText.Encode("points");

	private static readonly JsonEncodedText PropName_container = JsonEncodedText.Encode("container");

	private static readonly JsonEncodedText PropName_containerId = JsonEncodedText.Encode("containerId");

	private static readonly JsonEncodedText PropName_widthM = JsonEncodedText.Encode("widthM");

	private static readonly JsonEncodedText PropName_heightM = JsonEncodedText.Encode("heightM");

	private static readonly JsonEncodedText PropName_headingDeg = JsonEncodedText.Encode("headingDeg");

	private static readonly JsonEncodedText PropName_normalLocal = JsonEncodedText.Encode("normalLocal");

	private static readonly JsonEncodedText PropName_throughKm = JsonEncodedText.Encode("throughKm");

	private static readonly JsonEncodedText PropName_stepKm = JsonEncodedText.Encode("stepKm");

	private static readonly JsonEncodedText PropName_file = JsonEncodedText.Encode("file");

	private static readonly JsonEncodedText PropName_meshes = JsonEncodedText.Encode("meshes");

	private static readonly JsonEncodedText PropName_positionKm = JsonEncodedText.Encode("positionKm");

	private static readonly JsonEncodedText PropName_scaleKmPerUnit = JsonEncodedText.Encode("scaleKmPerUnit");

	private static readonly JsonEncodedText PropName_rotation = JsonEncodedText.Encode("rotation");

	private static readonly JsonEncodedText PropName_mode = JsonEncodedText.Encode("mode");

	private static readonly JsonEncodedText PropName_show = JsonEncodedText.Encode("show");

	private static readonly JsonEncodedText PropName_gate = JsonEncodedText.Encode("gate");

	private static readonly JsonEncodedText PropName_area = JsonEncodedText.Encode("area");

	private static readonly JsonEncodedText PropName_sphereRadiusKm = JsonEncodedText.Encode("sphereRadiusKm");

	private static readonly JsonEncodedText PropName_modelUpToLocal = JsonEncodedText.Encode("modelUpToLocal");

	private static readonly JsonEncodedText PropName_spinDeg = JsonEncodedText.Encode("spinDeg");

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<MapDefinitionDto> MapDefinitionDto => _MapDefinitionDto ?? (_MapDefinitionDto = (JsonTypeInfo<MapDefinitionDto>)Options.GetTypeInfo(typeof(MapDefinitionDto)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public static MapWriteJsonContext Default { get; } = new MapWriteJsonContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double?> Create_NullableDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<double>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double[]> Create_DoubleArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<double[]> collectionInfo = new JsonCollectionInfoValues<double[]>
			{
				ObjectCreator = null,
				SerializeHandler = DoubleArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DoubleArraySerializeHandler(Utf8JsonWriter writer, double[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			writer.WriteNumberValue(value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<MapAreaDto> Create_MapAreaDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapAreaDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapAreaDto> objectInfo = new JsonObjectInfoValues<MapAreaDto>
			{
				ObjectCreator = () => new MapAreaDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapAreaDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapAreaDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapAreaDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapAreaDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<double[]> propertyInfo = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapAreaDto),
			Converter = null,
			Getter = (object obj) => ((MapAreaDto)obj).CentreKm,
			Setter = (object obj, double[]? value) =>
			{
				((MapAreaDto)obj).CentreKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapAreaDto).GetProperty("CentreKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double?> propertyInfo2 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapAreaDto),
			Converter = null,
			Getter = (object obj) => ((MapAreaDto)obj).RadiusKm,
			Setter = (object obj, double? value) =>
			{
				((MapAreaDto)obj).RadiusKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadiusKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapAreaDto).GetProperty("RadiusKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MapAreaDtoSerializeHandler(Utf8JsonWriter writer, MapAreaDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		double[] centreKm = value.CentreKm;
		if (centreKm != null)
		{
			writer.WritePropertyName(PropName_centreKm);
			DoubleArraySerializeHandler(writer, centreKm);
		}
		double? radiusKm = value.RadiusKm;
		if (radiusKm.HasValue)
		{
			writer.WritePropertyName(PropName_radiusKm);
			JsonSerializer.Serialize(writer, radiusKm, NullableDouble);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapBoundaryDto> Create_MapBoundaryDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapBoundaryDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapBoundaryDto> objectInfo = new JsonObjectInfoValues<MapBoundaryDto>
			{
				ObjectCreator = () => new MapBoundaryDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapBoundaryDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapBoundaryDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapBoundaryDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapBoundaryDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBoundaryDto),
			Converter = null,
			Getter = (object obj) => ((MapBoundaryDto)obj).Type,
			Setter = (object obj, string? value) =>
			{
				((MapBoundaryDto)obj).Type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBoundaryDto).GetProperty("Type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double?> propertyInfo2 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBoundaryDto),
			Converter = null,
			Getter = (object obj) => ((MapBoundaryDto)obj).RadiusKm,
			Setter = (object obj, double? value) =>
			{
				((MapBoundaryDto)obj).RadiusKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadiusKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBoundaryDto).GetProperty("RadiusKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MapBoundaryDtoSerializeHandler(Utf8JsonWriter writer, MapBoundaryDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string type = value.Type;
		if (type != null)
		{
			writer.WriteString(PropName_type, type);
		}
		double? radiusKm = value.RadiusKm;
		if (radiusKm.HasValue)
		{
			writer.WritePropertyName(PropName_radiusKm);
			JsonSerializer.Serialize(writer, radiusKm, NullableDouble);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapCentreDto> Create_MapCentreDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapCentreDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapCentreDto> objectInfo = new JsonObjectInfoValues<MapCentreDto>
			{
				ObjectCreator = () => new MapCentreDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapCentreDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapCentreDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapCentreDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapCentreDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<double[]> propertyInfo = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapCentreDto),
			Converter = null,
			Getter = (object obj) => ((MapCentreDto)obj).LocalKm,
			Setter = (object obj, double[]? value) =>
			{
				((MapCentreDto)obj).LocalKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapCentreDto).GetProperty("LocalKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private void MapCentreDtoSerializeHandler(Utf8JsonWriter writer, MapCentreDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		double[] localKm = value.LocalKm;
		if (localKm != null)
		{
			writer.WritePropertyName(PropName_localKm);
			DoubleArraySerializeHandler(writer, localKm);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapDefinitionDto> Create_MapDefinitionDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapDefinitionDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapDefinitionDto> objectInfo = new JsonObjectInfoValues<MapDefinitionDto>
			{
				ObjectCreator = () => new MapDefinitionDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapDefinitionDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapDefinitionDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapDefinitionDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapDefinitionDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[12];
		JsonPropertyInfoValues<int?> propertyInfo = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).FormatVersion,
			Setter = (object obj, int? value) =>
			{
				((MapDefinitionDto)obj).FormatVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FormatVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("FormatVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Kind,
			Setter = (object obj, string? value) =>
			{
				((MapDefinitionDto)obj).Kind = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((MapDefinitionDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((MapDefinitionDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Location,
			Setter = (object obj, string? value) =>
			{
				((MapDefinitionDto)obj).Location = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Location",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Location", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<MapFrameDto> propertyInfo6 = new JsonPropertyInfoValues<MapFrameDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Frame,
			Setter = (object obj, MapFrameDto? value) =>
			{
				((MapDefinitionDto)obj).Frame = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Frame",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Frame", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapFrameDto), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<MapCentreDto> propertyInfo7 = new JsonPropertyInfoValues<MapCentreDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Centre,
			Setter = (object obj, MapCentreDto? value) =>
			{
				((MapDefinitionDto)obj).Centre = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Centre",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Centre", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapCentreDto), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<MapRangeDto> propertyInfo8 = new JsonPropertyInfoValues<MapRangeDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Range,
			Setter = (object obj, MapRangeDto? value) =>
			{
				((MapDefinitionDto)obj).Range = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Range",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Range", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapRangeDto), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<MapGridDto> propertyInfo9 = new JsonPropertyInfoValues<MapGridDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Grid,
			Setter = (object obj, MapGridDto? value) =>
			{
				((MapDefinitionDto)obj).Grid = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Grid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Grid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapGridDto), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<MapBoundaryDto> propertyInfo10 = new JsonPropertyInfoValues<MapBoundaryDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Boundary,
			Setter = (object obj, MapBoundaryDto? value) =>
			{
				((MapDefinitionDto)obj).Boundary = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Boundary",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Boundary", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapBoundaryDto), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<MapModelDto[]> propertyInfo11 = new JsonPropertyInfoValues<MapModelDto[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Models,
			Setter = (object obj, MapModelDto[]? value) =>
			{
				((MapDefinitionDto)obj).Models = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Models",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Models", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapModelDto[]), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<MapPointDto[]> propertyInfo12 = new JsonPropertyInfoValues<MapPointDto[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinitionDto),
			Converter = null,
			Getter = (object obj) => ((MapDefinitionDto)obj).Points,
			Setter = (object obj, MapPointDto[]? value) =>
			{
				((MapDefinitionDto)obj).Points = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Points",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinitionDto).GetProperty("Points", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapPointDto[]), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		return array;
	}

	private void MapDefinitionDtoSerializeHandler(Utf8JsonWriter writer, MapDefinitionDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		int? formatVersion = value.FormatVersion;
		if (formatVersion.HasValue)
		{
			writer.WritePropertyName(PropName_formatVersion);
			JsonSerializer.Serialize(writer, formatVersion, NullableInt32);
		}
		string kind = value.Kind;
		if (kind != null)
		{
			writer.WriteString(PropName_kind, kind);
		}
		string id = value.Id;
		if (id != null)
		{
			writer.WriteString(PropName_id, id);
		}
		string name = value.Name;
		if (name != null)
		{
			writer.WriteString(PropName_name, name);
		}
		string location = value.Location;
		if (location != null)
		{
			writer.WriteString(PropName_location, location);
		}
		MapFrameDto frame = value.Frame;
		if (frame != null)
		{
			writer.WritePropertyName(PropName_frame);
			MapFrameDtoSerializeHandler(writer, frame);
		}
		MapCentreDto centre = value.Centre;
		if (centre != null)
		{
			writer.WritePropertyName(PropName_centre);
			MapCentreDtoSerializeHandler(writer, centre);
		}
		MapRangeDto range = value.Range;
		if (range != null)
		{
			writer.WritePropertyName(PropName_range);
			MapRangeDtoSerializeHandler(writer, range);
		}
		MapGridDto grid = value.Grid;
		if (grid != null)
		{
			writer.WritePropertyName(PropName_grid);
			MapGridDtoSerializeHandler(writer, grid);
		}
		MapBoundaryDto boundary = value.Boundary;
		if (boundary != null)
		{
			writer.WritePropertyName(PropName_boundary);
			MapBoundaryDtoSerializeHandler(writer, boundary);
		}
		MapModelDto[] models = value.Models;
		if (models != null)
		{
			writer.WritePropertyName(PropName_models);
			MapModelDtoArraySerializeHandler(writer, models);
		}
		MapPointDto[] points = value.Points;
		if (points != null)
		{
			writer.WritePropertyName(PropName_points);
			MapPointDtoArraySerializeHandler(writer, points);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapFrameDto> Create_MapFrameDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapFrameDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapFrameDto> objectInfo = new JsonObjectInfoValues<MapFrameDto>
			{
				ObjectCreator = () => new MapFrameDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapFrameDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapFrameDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapFrameDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapFrameDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapFrameDto),
			Converter = null,
			Getter = (object obj) => ((MapFrameDto)obj).Container,
			Setter = (object obj, string? value) =>
			{
				((MapFrameDto)obj).Container = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Container",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapFrameDto).GetProperty("Container", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapFrameDto),
			Converter = null,
			Getter = (object obj) => ((MapFrameDto)obj).ContainerId,
			Setter = (object obj, int? value) =>
			{
				((MapFrameDto)obj).ContainerId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ContainerId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapFrameDto).GetProperty("ContainerId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MapFrameDtoSerializeHandler(Utf8JsonWriter writer, MapFrameDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string container = value.Container;
		if (container != null)
		{
			writer.WriteString(PropName_container, container);
		}
		int? containerId = value.ContainerId;
		if (containerId.HasValue)
		{
			writer.WritePropertyName(PropName_containerId);
			JsonSerializer.Serialize(writer, containerId, NullableInt32);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapGateDto> Create_MapGateDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapGateDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapGateDto> objectInfo = new JsonObjectInfoValues<MapGateDto>
			{
				ObjectCreator = () => new MapGateDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapGateDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapGateDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapGateDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapGateDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<double?> propertyInfo = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGateDto),
			Converter = null,
			Getter = (object obj) => ((MapGateDto)obj).WidthM,
			Setter = (object obj, double? value) =>
			{
				((MapGateDto)obj).WidthM = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WidthM",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGateDto).GetProperty("WidthM", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double?> propertyInfo2 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGateDto),
			Converter = null,
			Getter = (object obj) => ((MapGateDto)obj).HeightM,
			Setter = (object obj, double? value) =>
			{
				((MapGateDto)obj).HeightM = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HeightM",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGateDto).GetProperty("HeightM", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double?> propertyInfo3 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGateDto),
			Converter = null,
			Getter = (object obj) => ((MapGateDto)obj).HeadingDeg,
			Setter = (object obj, double? value) =>
			{
				((MapGateDto)obj).HeadingDeg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HeadingDeg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGateDto).GetProperty("HeadingDeg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void MapGateDtoSerializeHandler(Utf8JsonWriter writer, MapGateDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		double? widthM = value.WidthM;
		if (widthM.HasValue)
		{
			writer.WritePropertyName(PropName_widthM);
			JsonSerializer.Serialize(writer, widthM, NullableDouble);
		}
		double? heightM = value.HeightM;
		if (heightM.HasValue)
		{
			writer.WritePropertyName(PropName_heightM);
			JsonSerializer.Serialize(writer, heightM, NullableDouble);
		}
		double? headingDeg = value.HeadingDeg;
		if (headingDeg.HasValue)
		{
			writer.WritePropertyName(PropName_headingDeg);
			JsonSerializer.Serialize(writer, headingDeg, NullableDouble);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapGridDto> Create_MapGridDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapGridDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapGridDto> objectInfo = new JsonObjectInfoValues<MapGridDto>
			{
				ObjectCreator = () => new MapGridDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapGridDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapGridDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapGridDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapGridDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<double[]> propertyInfo = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGridDto),
			Converter = null,
			Getter = (object obj) => ((MapGridDto)obj).NormalLocal,
			Setter = (object obj, double[]? value) =>
			{
				((MapGridDto)obj).NormalLocal = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NormalLocal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGridDto).GetProperty("NormalLocal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double[]> propertyInfo2 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGridDto),
			Converter = null,
			Getter = (object obj) => ((MapGridDto)obj).ThroughKm,
			Setter = (object obj, double[]? value) =>
			{
				((MapGridDto)obj).ThroughKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ThroughKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGridDto).GetProperty("ThroughKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double?> propertyInfo3 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGridDto),
			Converter = null,
			Getter = (object obj) => ((MapGridDto)obj).StepKm,
			Setter = (object obj, double? value) =>
			{
				((MapGridDto)obj).StepKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StepKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGridDto).GetProperty("StepKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void MapGridDtoSerializeHandler(Utf8JsonWriter writer, MapGridDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		double[] normalLocal = value.NormalLocal;
		if (normalLocal != null)
		{
			writer.WritePropertyName(PropName_normalLocal);
			DoubleArraySerializeHandler(writer, normalLocal);
		}
		double[] throughKm = value.ThroughKm;
		if (throughKm != null)
		{
			writer.WritePropertyName(PropName_throughKm);
			DoubleArraySerializeHandler(writer, throughKm);
		}
		double? stepKm = value.StepKm;
		if (stepKm.HasValue)
		{
			writer.WritePropertyName(PropName_stepKm);
			JsonSerializer.Serialize(writer, stepKm, NullableDouble);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapModelDto> Create_MapModelDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapModelDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapModelDto> objectInfo = new JsonObjectInfoValues<MapModelDto>
			{
				ObjectCreator = () => new MapModelDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapModelDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapModelDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapModelDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapModelDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModelDto),
			Converter = null,
			Getter = (object obj) => ((MapModelDto)obj).File,
			Setter = (object obj, string? value) =>
			{
				((MapModelDto)obj).File = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "File",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModelDto).GetProperty("File", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string[]> propertyInfo2 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModelDto),
			Converter = null,
			Getter = (object obj) => ((MapModelDto)obj).Meshes,
			Setter = (object obj, string[]? value) =>
			{
				((MapModelDto)obj).Meshes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Meshes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModelDto).GetProperty("Meshes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string[]), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double[]> propertyInfo3 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModelDto),
			Converter = null,
			Getter = (object obj) => ((MapModelDto)obj).PositionKm,
			Setter = (object obj, double[]? value) =>
			{
				((MapModelDto)obj).PositionKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PositionKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModelDto).GetProperty("PositionKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double?> propertyInfo4 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModelDto),
			Converter = null,
			Getter = (object obj) => ((MapModelDto)obj).ScaleKmPerUnit,
			Setter = (object obj, double? value) =>
			{
				((MapModelDto)obj).ScaleKmPerUnit = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScaleKmPerUnit",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModelDto).GetProperty("ScaleKmPerUnit", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<MapRotationDto> propertyInfo5 = new JsonPropertyInfoValues<MapRotationDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModelDto),
			Converter = null,
			Getter = (object obj) => ((MapModelDto)obj).Rotation,
			Setter = (object obj, MapRotationDto? value) =>
			{
				((MapModelDto)obj).Rotation = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rotation",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModelDto).GetProperty("Rotation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapRotationDto), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void MapModelDtoSerializeHandler(Utf8JsonWriter writer, MapModelDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string file = value.File;
		if (file != null)
		{
			writer.WriteString(PropName_file, file);
		}
		string[] meshes = value.Meshes;
		if (meshes != null)
		{
			writer.WritePropertyName(PropName_meshes);
			StringArraySerializeHandler(writer, meshes);
		}
		double[] positionKm = value.PositionKm;
		if (positionKm != null)
		{
			writer.WritePropertyName(PropName_positionKm);
			DoubleArraySerializeHandler(writer, positionKm);
		}
		double? scaleKmPerUnit = value.ScaleKmPerUnit;
		if (scaleKmPerUnit.HasValue)
		{
			writer.WritePropertyName(PropName_scaleKmPerUnit);
			JsonSerializer.Serialize(writer, scaleKmPerUnit, NullableDouble);
		}
		MapRotationDto rotation = value.Rotation;
		if (rotation != null)
		{
			writer.WritePropertyName(PropName_rotation);
			MapRotationDtoSerializeHandler(writer, rotation);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapModelDto[]> Create_MapModelDtoArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapModelDto[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<MapModelDto[]> collectionInfo = new JsonCollectionInfoValues<MapModelDto[]>
			{
				ObjectCreator = null,
				SerializeHandler = MapModelDtoArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void MapModelDtoArraySerializeHandler(Utf8JsonWriter writer, MapModelDto[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			MapModelDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<MapPointDto> Create_MapPointDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapPointDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapPointDto> objectInfo = new JsonObjectInfoValues<MapPointDto>
			{
				ObjectCreator = () => new MapPointDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapPointDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapPointDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapPointDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapPointDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((MapPointDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((MapPointDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).Type,
			Setter = (object obj, string? value) =>
			{
				((MapPointDto)obj).Type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("Type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).Mode,
			Setter = (object obj, string? value) =>
			{
				((MapPointDto)obj).Mode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Mode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("Mode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).Show,
			Setter = (object obj, string? value) =>
			{
				((MapPointDto)obj).Show = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Show",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("Show", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double[]> propertyInfo6 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).LocalKm,
			Setter = (object obj, double[]? value) =>
			{
				((MapPointDto)obj).LocalKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("LocalKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<MapGateDto> propertyInfo7 = new JsonPropertyInfoValues<MapGateDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).Gate,
			Setter = (object obj, MapGateDto? value) =>
			{
				((MapPointDto)obj).Gate = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Gate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("Gate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapGateDto), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<MapAreaDto> propertyInfo8 = new JsonPropertyInfoValues<MapAreaDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPointDto),
			Converter = null,
			Getter = (object obj) => ((MapPointDto)obj).Area,
			Setter = (object obj, MapAreaDto? value) =>
			{
				((MapPointDto)obj).Area = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Area",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPointDto).GetProperty("Area", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapAreaDto), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private void MapPointDtoSerializeHandler(Utf8JsonWriter writer, MapPointDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string id = value.Id;
		if (id != null)
		{
			writer.WriteString(PropName_id, id);
		}
		string name = value.Name;
		if (name != null)
		{
			writer.WriteString(PropName_name, name);
		}
		string type = value.Type;
		if (type != null)
		{
			writer.WriteString(PropName_type, type);
		}
		string mode = value.Mode;
		if (mode != null)
		{
			writer.WriteString(PropName_mode, mode);
		}
		string show = value.Show;
		if (show != null)
		{
			writer.WriteString(PropName_show, show);
		}
		double[] localKm = value.LocalKm;
		if (localKm != null)
		{
			writer.WritePropertyName(PropName_localKm);
			DoubleArraySerializeHandler(writer, localKm);
		}
		MapGateDto gate = value.Gate;
		if (gate != null)
		{
			writer.WritePropertyName(PropName_gate);
			MapGateDtoSerializeHandler(writer, gate);
		}
		MapAreaDto area = value.Area;
		if (area != null)
		{
			writer.WritePropertyName(PropName_area);
			MapAreaDtoSerializeHandler(writer, area);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapPointDto[]> Create_MapPointDtoArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapPointDto[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<MapPointDto[]> collectionInfo = new JsonCollectionInfoValues<MapPointDto[]>
			{
				ObjectCreator = null,
				SerializeHandler = MapPointDtoArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void MapPointDtoArraySerializeHandler(Utf8JsonWriter writer, MapPointDto[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			MapPointDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<MapRangeDto> Create_MapRangeDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapRangeDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapRangeDto> objectInfo = new JsonObjectInfoValues<MapRangeDto>
			{
				ObjectCreator = () => new MapRangeDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapRangeDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapRangeDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapRangeDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapRangeDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<double?> propertyInfo = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapRangeDto),
			Converter = null,
			Getter = (object obj) => ((MapRangeDto)obj).SphereRadiusKm,
			Setter = (object obj, double? value) =>
			{
				((MapRangeDto)obj).SphereRadiusKm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SphereRadiusKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapRangeDto).GetProperty("SphereRadiusKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private void MapRangeDtoSerializeHandler(Utf8JsonWriter writer, MapRangeDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		double? sphereRadiusKm = value.SphereRadiusKm;
		if (sphereRadiusKm.HasValue)
		{
			writer.WritePropertyName(PropName_sphereRadiusKm);
			JsonSerializer.Serialize(writer, sphereRadiusKm, NullableDouble);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<MapRotationDto> Create_MapRotationDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapRotationDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapRotationDto> objectInfo = new JsonObjectInfoValues<MapRotationDto>
			{
				ObjectCreator = () => new MapRotationDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapRotationDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MapRotationDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapRotationDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapRotationDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<double[]> propertyInfo = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapRotationDto),
			Converter = null,
			Getter = (object obj) => ((MapRotationDto)obj).ModelUpToLocal,
			Setter = (object obj, double[]? value) =>
			{
				((MapRotationDto)obj).ModelUpToLocal = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ModelUpToLocal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapRotationDto).GetProperty("ModelUpToLocal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double?> propertyInfo2 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapRotationDto),
			Converter = null,
			Getter = (object obj) => ((MapRotationDto)obj).SpinDeg,
			Setter = (object obj, double? value) =>
			{
				((MapRotationDto)obj).SpinDeg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SpinDeg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapRotationDto).GetProperty("SpinDeg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MapRotationDtoSerializeHandler(Utf8JsonWriter writer, MapRotationDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		double[] modelUpToLocal = value.ModelUpToLocal;
		if (modelUpToLocal != null)
		{
			writer.WritePropertyName(PropName_modelUpToLocal);
			DoubleArraySerializeHandler(writer, modelUpToLocal);
		}
		double? spinDeg = value.SpinDeg;
		if (spinDeg.HasValue)
		{
			writer.WritePropertyName(PropName_spinDeg);
			JsonSerializer.Serialize(writer, spinDeg, NullableDouble);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int?> Create_NullableInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<int>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string[]> Create_StringArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<string[]> collectionInfo = new JsonCollectionInfoValues<string[]>
			{
				ObjectCreator = null,
				SerializeHandler = StringArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void StringArraySerializeHandler(Utf8JsonWriter writer, string[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			writer.WriteStringValue(value[i]);
		}
		writer.WriteEndArray();
	}

	public MapWriteJsonContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(double?))
		{
			return Create_NullableDouble(options);
		}
		if (type == typeof(double[]))
		{
			return Create_DoubleArray(options);
		}
		if (type == typeof(MapAreaDto))
		{
			return Create_MapAreaDto(options);
		}
		if (type == typeof(MapBoundaryDto))
		{
			return Create_MapBoundaryDto(options);
		}
		if (type == typeof(MapCentreDto))
		{
			return Create_MapCentreDto(options);
		}
		if (type == typeof(MapDefinitionDto))
		{
			return Create_MapDefinitionDto(options);
		}
		if (type == typeof(MapFrameDto))
		{
			return Create_MapFrameDto(options);
		}
		if (type == typeof(MapGateDto))
		{
			return Create_MapGateDto(options);
		}
		if (type == typeof(MapGridDto))
		{
			return Create_MapGridDto(options);
		}
		if (type == typeof(MapModelDto))
		{
			return Create_MapModelDto(options);
		}
		if (type == typeof(MapModelDto[]))
		{
			return Create_MapModelDtoArray(options);
		}
		if (type == typeof(MapPointDto))
		{
			return Create_MapPointDto(options);
		}
		if (type == typeof(MapPointDto[]))
		{
			return Create_MapPointDtoArray(options);
		}
		if (type == typeof(MapRangeDto))
		{
			return Create_MapRangeDto(options);
		}
		if (type == typeof(MapRotationDto))
		{
			return Create_MapRotationDto(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(int?))
		{
			return Create_NullableInt32(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(string[]))
		{
			return Create_StringArray(options);
		}
		return null;
	}
}
