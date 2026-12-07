using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Uplink.Contracts;

[JsonSerializable(typeof(MapDefinitionDto))]
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class MapJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<MapDefinitionDto>? _MapDefinitionDto;

	private JsonTypeInfo<int?>? _NullableInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		AllowTrailingCommas = true,
		PropertyNameCaseInsensitive = true,
		ReadCommentHandling = JsonCommentHandling.Skip
	};

	private static readonly JsonEncodedText PropName_CentreKm = JsonEncodedText.Encode("CentreKm");

	private static readonly JsonEncodedText PropName_RadiusKm = JsonEncodedText.Encode("RadiusKm");

	private static readonly JsonEncodedText PropName_Type = JsonEncodedText.Encode("Type");

	private static readonly JsonEncodedText PropName_LocalKm = JsonEncodedText.Encode("LocalKm");

	private static readonly JsonEncodedText PropName_FormatVersion = JsonEncodedText.Encode("FormatVersion");

	private static readonly JsonEncodedText PropName_Kind = JsonEncodedText.Encode("Kind");

	private static readonly JsonEncodedText PropName_Id = JsonEncodedText.Encode("Id");

	private static readonly JsonEncodedText PropName_Name = JsonEncodedText.Encode("Name");

	private static readonly JsonEncodedText PropName_Location = JsonEncodedText.Encode("Location");

	private static readonly JsonEncodedText PropName_Frame = JsonEncodedText.Encode("Frame");

	private static readonly JsonEncodedText PropName_Centre = JsonEncodedText.Encode("Centre");

	private static readonly JsonEncodedText PropName_Range = JsonEncodedText.Encode("Range");

	private static readonly JsonEncodedText PropName_Grid = JsonEncodedText.Encode("Grid");

	private static readonly JsonEncodedText PropName_Boundary = JsonEncodedText.Encode("Boundary");

	private static readonly JsonEncodedText PropName_Models = JsonEncodedText.Encode("Models");

	private static readonly JsonEncodedText PropName_Points = JsonEncodedText.Encode("Points");

	private static readonly JsonEncodedText PropName_Container = JsonEncodedText.Encode("Container");

	private static readonly JsonEncodedText PropName_ContainerId = JsonEncodedText.Encode("ContainerId");

	private static readonly JsonEncodedText PropName_WidthM = JsonEncodedText.Encode("WidthM");

	private static readonly JsonEncodedText PropName_HeightM = JsonEncodedText.Encode("HeightM");

	private static readonly JsonEncodedText PropName_HeadingDeg = JsonEncodedText.Encode("HeadingDeg");

	private static readonly JsonEncodedText PropName_NormalLocal = JsonEncodedText.Encode("NormalLocal");

	private static readonly JsonEncodedText PropName_ThroughKm = JsonEncodedText.Encode("ThroughKm");

	private static readonly JsonEncodedText PropName_StepKm = JsonEncodedText.Encode("StepKm");

	private static readonly JsonEncodedText PropName_File = JsonEncodedText.Encode("File");

	private static readonly JsonEncodedText PropName_Meshes = JsonEncodedText.Encode("Meshes");

	private static readonly JsonEncodedText PropName_PositionKm = JsonEncodedText.Encode("PositionKm");

	private static readonly JsonEncodedText PropName_ScaleKmPerUnit = JsonEncodedText.Encode("ScaleKmPerUnit");

	private static readonly JsonEncodedText PropName_Rotation = JsonEncodedText.Encode("Rotation");

	private static readonly JsonEncodedText PropName_Mode = JsonEncodedText.Encode("Mode");

	private static readonly JsonEncodedText PropName_Show = JsonEncodedText.Encode("Show");

	private static readonly JsonEncodedText PropName_Gate = JsonEncodedText.Encode("Gate");

	private static readonly JsonEncodedText PropName_Area = JsonEncodedText.Encode("Area");

	private static readonly JsonEncodedText PropName_SphereRadiusKm = JsonEncodedText.Encode("SphereRadiusKm");

	private static readonly JsonEncodedText PropName_ModelUpToLocal = JsonEncodedText.Encode("ModelUpToLocal");

	private static readonly JsonEncodedText PropName_SpinDeg = JsonEncodedText.Encode("SpinDeg");

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<MapDefinitionDto> MapDefinitionDto => _MapDefinitionDto ?? (_MapDefinitionDto = (JsonTypeInfo<MapDefinitionDto>)Options.GetTypeInfo(typeof(MapDefinitionDto)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public static MapJsonContext Default { get; } = new MapJsonContext(new JsonSerializerOptions(s_defaultOptions));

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
		writer.WritePropertyName(PropName_CentreKm);
		DoubleArraySerializeHandler(writer, value.CentreKm);
		writer.WritePropertyName(PropName_RadiusKm);
		JsonSerializer.Serialize(writer, value.RadiusKm, NullableDouble);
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
		writer.WriteString(PropName_Type, value.Type);
		writer.WritePropertyName(PropName_RadiusKm);
		JsonSerializer.Serialize(writer, value.RadiusKm, NullableDouble);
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
		writer.WritePropertyName(PropName_LocalKm);
		DoubleArraySerializeHandler(writer, value.LocalKm);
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
		writer.WritePropertyName(PropName_FormatVersion);
		JsonSerializer.Serialize(writer, value.FormatVersion, NullableInt32);
		writer.WriteString(PropName_Kind, value.Kind);
		writer.WriteString(PropName_Id, value.Id);
		writer.WriteString(PropName_Name, value.Name);
		writer.WriteString(PropName_Location, value.Location);
		writer.WritePropertyName(PropName_Frame);
		MapFrameDtoSerializeHandler(writer, value.Frame);
		writer.WritePropertyName(PropName_Centre);
		MapCentreDtoSerializeHandler(writer, value.Centre);
		writer.WritePropertyName(PropName_Range);
		MapRangeDtoSerializeHandler(writer, value.Range);
		writer.WritePropertyName(PropName_Grid);
		MapGridDtoSerializeHandler(writer, value.Grid);
		writer.WritePropertyName(PropName_Boundary);
		MapBoundaryDtoSerializeHandler(writer, value.Boundary);
		writer.WritePropertyName(PropName_Models);
		MapModelDtoArraySerializeHandler(writer, value.Models);
		writer.WritePropertyName(PropName_Points);
		MapPointDtoArraySerializeHandler(writer, value.Points);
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
		writer.WriteString(PropName_Container, value.Container);
		writer.WritePropertyName(PropName_ContainerId);
		JsonSerializer.Serialize(writer, value.ContainerId, NullableInt32);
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
		writer.WritePropertyName(PropName_WidthM);
		JsonSerializer.Serialize(writer, value.WidthM, NullableDouble);
		writer.WritePropertyName(PropName_HeightM);
		JsonSerializer.Serialize(writer, value.HeightM, NullableDouble);
		writer.WritePropertyName(PropName_HeadingDeg);
		JsonSerializer.Serialize(writer, value.HeadingDeg, NullableDouble);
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
		writer.WritePropertyName(PropName_NormalLocal);
		DoubleArraySerializeHandler(writer, value.NormalLocal);
		writer.WritePropertyName(PropName_ThroughKm);
		DoubleArraySerializeHandler(writer, value.ThroughKm);
		writer.WritePropertyName(PropName_StepKm);
		JsonSerializer.Serialize(writer, value.StepKm, NullableDouble);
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
		writer.WriteString(PropName_File, value.File);
		writer.WritePropertyName(PropName_Meshes);
		StringArraySerializeHandler(writer, value.Meshes);
		writer.WritePropertyName(PropName_PositionKm);
		DoubleArraySerializeHandler(writer, value.PositionKm);
		writer.WritePropertyName(PropName_ScaleKmPerUnit);
		JsonSerializer.Serialize(writer, value.ScaleKmPerUnit, NullableDouble);
		writer.WritePropertyName(PropName_Rotation);
		MapRotationDtoSerializeHandler(writer, value.Rotation);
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
		writer.WriteString(PropName_Id, value.Id);
		writer.WriteString(PropName_Name, value.Name);
		writer.WriteString(PropName_Type, value.Type);
		writer.WriteString(PropName_Mode, value.Mode);
		writer.WriteString(PropName_Show, value.Show);
		writer.WritePropertyName(PropName_LocalKm);
		DoubleArraySerializeHandler(writer, value.LocalKm);
		writer.WritePropertyName(PropName_Gate);
		MapGateDtoSerializeHandler(writer, value.Gate);
		writer.WritePropertyName(PropName_Area);
		MapAreaDtoSerializeHandler(writer, value.Area);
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
		writer.WritePropertyName(PropName_SphereRadiusKm);
		JsonSerializer.Serialize(writer, value.SphereRadiusKm, NullableDouble);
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
		writer.WritePropertyName(PropName_ModelUpToLocal);
		DoubleArraySerializeHandler(writer, value.ModelUpToLocal);
		writer.WritePropertyName(PropName_SpinDeg);
		JsonSerializer.Serialize(writer, value.SpinDeg, NullableDouble);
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

	public MapJsonContext(JsonSerializerOptions options)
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
