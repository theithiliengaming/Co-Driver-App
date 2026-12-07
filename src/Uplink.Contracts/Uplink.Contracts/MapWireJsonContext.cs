using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Uplink.Contracts;

[JsonSerializable(typeof(MapDefinition))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
public class MapWireJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<MapDefinition>? _MapDefinition;

	private JsonTypeInfo<MapKind>? _MapKind;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private static readonly JsonEncodedText PropName_centreKm = JsonEncodedText.Encode("centreKm");

	private static readonly JsonEncodedText PropName_radiusKm = JsonEncodedText.Encode("radiusKm");

	private static readonly JsonEncodedText PropName_type = JsonEncodedText.Encode("type");

	private static readonly JsonEncodedText PropName_formatVersion = JsonEncodedText.Encode("formatVersion");

	private static readonly JsonEncodedText PropName_kind = JsonEncodedText.Encode("kind");

	private static readonly JsonEncodedText PropName_id = JsonEncodedText.Encode("id");

	private static readonly JsonEncodedText PropName_name = JsonEncodedText.Encode("name");

	private static readonly JsonEncodedText PropName_location = JsonEncodedText.Encode("location");

	private static readonly JsonEncodedText PropName_frame = JsonEncodedText.Encode("frame");

	private static readonly JsonEncodedText PropName_rangeKm = JsonEncodedText.Encode("rangeKm");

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

	private static readonly JsonEncodedText PropName_modelUpToLocal = JsonEncodedText.Encode("modelUpToLocal");

	private static readonly JsonEncodedText PropName_spinDeg = JsonEncodedText.Encode("spinDeg");

	private static readonly JsonEncodedText PropName_mode = JsonEncodedText.Encode("mode");

	private static readonly JsonEncodedText PropName_show = JsonEncodedText.Encode("show");

	private static readonly JsonEncodedText PropName_localKm = JsonEncodedText.Encode("localKm");

	private static readonly JsonEncodedText PropName_gate = JsonEncodedText.Encode("gate");

	private static readonly JsonEncodedText PropName_area = JsonEncodedText.Encode("area");

	public JsonTypeInfo<MapDefinition> MapDefinition => _MapDefinition ?? (_MapDefinition = (JsonTypeInfo<MapDefinition>)Options.GetTypeInfo(typeof(MapDefinition)));

	public JsonTypeInfo<MapKind> MapKind => _MapKind ?? (_MapKind = (JsonTypeInfo<MapKind>)Options.GetTypeInfo(typeof(MapKind)));

	public static MapWireJsonContext Default { get; } = new MapWireJsonContext(new JsonSerializerOptions(s_defaultOptions));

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

	private JsonTypeInfo<MapArea> Create_MapArea(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapArea> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapArea> objectInfo = new JsonObjectInfoValues<MapArea>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapArea((double[])args[0], (double)args[1]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapAreaPropInit(options),
				ConstructorParameterMetadataInitializer = MapAreaCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapArea).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(double[]),
					typeof(double)
				}, null),
				SerializeHandler = MapAreaSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapAreaPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<double[]> propertyInfo = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapArea),
			Converter = null,
			Getter = (object obj) => ((MapArea)obj).CentreKm,
			Setter = (object obj, double[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapArea).GetProperty("CentreKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapArea),
			Converter = null,
			Getter = (object obj) => ((MapArea)obj).RadiusKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadiusKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapArea).GetProperty("RadiusKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MapAreaSerializeHandler(Utf8JsonWriter writer, MapArea? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_centreKm);
		DoubleArraySerializeHandler(writer, value.CentreKm);
		writer.WriteNumber(PropName_radiusKm, value.RadiusKm);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapAreaCtorParamInit()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = "CentreKm",
				ParameterType = typeof(double[]),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "RadiusKm",
				ParameterType = typeof(double),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<MapBoundary> Create_MapBoundary(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapBoundary> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapBoundary> objectInfo = new JsonObjectInfoValues<MapBoundary>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapBoundary((string)args[0], (double)args[1]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapBoundaryPropInit(options),
				ConstructorParameterMetadataInitializer = MapBoundaryCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapBoundary).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(string),
					typeof(double)
				}, null),
				SerializeHandler = MapBoundarySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapBoundaryPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBoundary),
			Converter = null,
			Getter = (object obj) => ((MapBoundary)obj).Type,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBoundary).GetProperty("Type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBoundary),
			Converter = null,
			Getter = (object obj) => ((MapBoundary)obj).RadiusKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadiusKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBoundary).GetProperty("RadiusKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MapBoundarySerializeHandler(Utf8JsonWriter writer, MapBoundary? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_type, value.Type);
		writer.WriteNumber(PropName_radiusKm, value.RadiusKm);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapBoundaryCtorParamInit()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = "Type",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "RadiusKm",
				ParameterType = typeof(double),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<MapDefinition> Create_MapDefinition(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapDefinition> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapDefinition> objectInfo = new JsonObjectInfoValues<MapDefinition>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapDefinition
				{
					FormatVersion = (int)args[0],
					Kind = (MapKind)args[1],
					Id = (Guid)args[2],
					Name = (string)args[3],
					Location = (string)args[4],
					Frame = (MapFrame)args[5],
					CentreKm = (double[])args[6],
					RangeKm = (double)args[7],
					Grid = (MapGrid)args[8],
					Boundary = (MapBoundary)args[9],
					Models = (MapModel[])args[10],
					Points = (MapPoint[])args[11]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapDefinitionPropInit(options),
				ConstructorParameterMetadataInitializer = MapDefinitionCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapDefinition).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapDefinitionSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapDefinitionPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).FormatVersion,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FormatVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("FormatVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<MapKind> propertyInfo2 = new JsonPropertyInfoValues<MapKind>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Kind,
			Setter = (object obj, MapKind value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapKind), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<Guid> propertyInfo3 = new JsonPropertyInfoValues<Guid>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Id,
			Setter = (object obj, Guid value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Guid), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Name,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsRequired = true;
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Location,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Location",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Location", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsRequired = true;
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<MapFrame> propertyInfo6 = new JsonPropertyInfoValues<MapFrame>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Frame,
			Setter = (object obj, MapFrame? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Frame",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Frame", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapFrame), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsRequired = true;
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<double[]> propertyInfo7 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).CentreKm,
			Setter = (object obj, double[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("CentreKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsRequired = true;
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo8 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).RangeKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RangeKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("RangeKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsRequired = true;
		JsonPropertyInfoValues<MapGrid> propertyInfo9 = new JsonPropertyInfoValues<MapGrid>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Grid,
			Setter = (object obj, MapGrid? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Grid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Grid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapGrid), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<MapBoundary> propertyInfo10 = new JsonPropertyInfoValues<MapBoundary>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Boundary,
			Setter = (object obj, MapBoundary? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Boundary",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Boundary", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapBoundary), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<MapModel[]> propertyInfo11 = new JsonPropertyInfoValues<MapModel[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Models,
			Setter = (object obj, MapModel[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Models",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Models", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapModel[]), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsRequired = true;
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<MapPoint[]> propertyInfo12 = new JsonPropertyInfoValues<MapPoint[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = (object obj) => ((MapDefinition)obj).Points,
			Setter = (object obj, MapPoint[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Points",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Points", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapPoint[]), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapDefinition),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Directory",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapDefinition).GetProperty("Directory", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		return array;
	}

	private void MapDefinitionSerializeHandler(Utf8JsonWriter writer, MapDefinition? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_formatVersion, value.FormatVersion);
		writer.WritePropertyName(PropName_kind);
		JsonSerializer.Serialize(writer, value.Kind, MapKind);
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_location, value.Location);
		writer.WritePropertyName(PropName_frame);
		MapFrameSerializeHandler(writer, value.Frame);
		writer.WritePropertyName(PropName_centreKm);
		DoubleArraySerializeHandler(writer, value.CentreKm);
		writer.WriteNumber(PropName_rangeKm, value.RangeKm);
		writer.WritePropertyName(PropName_grid);
		MapGridSerializeHandler(writer, value.Grid);
		writer.WritePropertyName(PropName_boundary);
		MapBoundarySerializeHandler(writer, value.Boundary);
		writer.WritePropertyName(PropName_models);
		MapModelArraySerializeHandler(writer, value.Models);
		writer.WritePropertyName(PropName_points);
		MapPointArraySerializeHandler(writer, value.Points);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapDefinitionCtorParamInit()
	{
		return new JsonParameterInfoValues[12]
		{
			new JsonParameterInfoValues
			{
				Name = "FormatVersion",
				ParameterType = typeof(int),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Kind",
				ParameterType = typeof(MapKind),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Id",
				ParameterType = typeof(Guid),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Location",
				ParameterType = typeof(string),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Frame",
				ParameterType = typeof(MapFrame),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreKm",
				ParameterType = typeof(double[]),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RangeKm",
				ParameterType = typeof(double),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Grid",
				ParameterType = typeof(MapGrid),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Boundary",
				ParameterType = typeof(MapBoundary),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Models",
				ParameterType = typeof(MapModel[]),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Points",
				ParameterType = typeof(MapPoint[]),
				Position = 11,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<MapFrame> Create_MapFrame(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapFrame> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapFrame> objectInfo = new JsonObjectInfoValues<MapFrame>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapFrame((string)args[0], (int)args[1]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapFramePropInit(options),
				ConstructorParameterMetadataInitializer = MapFrameCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapFrame).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(string),
					typeof(int)
				}, null),
				SerializeHandler = MapFrameSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapFramePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapFrame),
			Converter = null,
			Getter = (object obj) => ((MapFrame)obj).Container,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Container",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapFrame).GetProperty("Container", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapFrame),
			Converter = null,
			Getter = (object obj) => ((MapFrame)obj).ContainerId,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ContainerId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapFrame).GetProperty("ContainerId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MapFrameSerializeHandler(Utf8JsonWriter writer, MapFrame? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_container, value.Container);
		writer.WriteNumber(PropName_containerId, value.ContainerId);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapFrameCtorParamInit()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = "Container",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "ContainerId",
				ParameterType = typeof(int),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<MapGate> Create_MapGate(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapGate> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapGate> objectInfo = new JsonObjectInfoValues<MapGate>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapGate((double)args[0], (double)args[1], (double)args[2]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapGatePropInit(options),
				ConstructorParameterMetadataInitializer = MapGateCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapGate).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(double),
					typeof(double),
					typeof(double)
				}, null),
				SerializeHandler = MapGateSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapGatePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<double> propertyInfo = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGate),
			Converter = null,
			Getter = (object obj) => ((MapGate)obj).WidthM,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WidthM",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGate).GetProperty("WidthM", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGate),
			Converter = null,
			Getter = (object obj) => ((MapGate)obj).HeightM,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HeightM",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGate).GetProperty("HeightM", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double> propertyInfo3 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGate),
			Converter = null,
			Getter = (object obj) => ((MapGate)obj).HeadingDeg,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HeadingDeg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGate).GetProperty("HeadingDeg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void MapGateSerializeHandler(Utf8JsonWriter writer, MapGate? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_widthM, value.WidthM);
		writer.WriteNumber(PropName_heightM, value.HeightM);
		writer.WriteNumber(PropName_headingDeg, value.HeadingDeg);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapGateCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "WidthM",
				ParameterType = typeof(double),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "HeightM",
				ParameterType = typeof(double),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "HeadingDeg",
				ParameterType = typeof(double),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<MapGrid> Create_MapGrid(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapGrid> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapGrid> objectInfo = new JsonObjectInfoValues<MapGrid>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapGrid((double[])args[0], (double[])args[1], (double)args[2]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapGridPropInit(options),
				ConstructorParameterMetadataInitializer = MapGridCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapGrid).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(double[]),
					typeof(double[]),
					typeof(double)
				}, null),
				SerializeHandler = MapGridSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapGridPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<double[]> propertyInfo = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGrid),
			Converter = null,
			Getter = (object obj) => ((MapGrid)obj).NormalLocal,
			Setter = (object obj, double[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NormalLocal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGrid).GetProperty("NormalLocal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<double[]> propertyInfo2 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGrid),
			Converter = null,
			Getter = (object obj) => ((MapGrid)obj).ThroughKm,
			Setter = (object obj, double[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ThroughKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGrid).GetProperty("ThroughKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo3 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapGrid),
			Converter = null,
			Getter = (object obj) => ((MapGrid)obj).StepKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StepKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapGrid).GetProperty("StepKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void MapGridSerializeHandler(Utf8JsonWriter writer, MapGrid? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_normalLocal);
		DoubleArraySerializeHandler(writer, value.NormalLocal);
		writer.WritePropertyName(PropName_throughKm);
		DoubleArraySerializeHandler(writer, value.ThroughKm);
		writer.WriteNumber(PropName_stepKm, value.StepKm);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapGridCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "NormalLocal",
				ParameterType = typeof(double[]),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "ThroughKm",
				ParameterType = typeof(double[]),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "StepKm",
				ParameterType = typeof(double),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<MapKind> Create_MapKind(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapKind> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(MapKind), new JsonStringEnumConverter<MapKind>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MapKind>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MapModel> Create_MapModel(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapModel> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapModel> objectInfo = new JsonObjectInfoValues<MapModel>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapModel((string)args[0], (string[])args[1], (double[])args[2], (double)args[3], (double[])args[4], (double)args[5]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapModelPropInit(options),
				ConstructorParameterMetadataInitializer = MapModelCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapModel).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[6]
				{
					typeof(string),
					typeof(string[]),
					typeof(double[]),
					typeof(double),
					typeof(double[]),
					typeof(double)
				}, null),
				SerializeHandler = MapModelSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapModelPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModel),
			Converter = null,
			Getter = (object obj) => ((MapModel)obj).File,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "File",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModel).GetProperty("File", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string[]> propertyInfo2 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModel),
			Converter = null,
			Getter = (object obj) => ((MapModel)obj).Meshes,
			Setter = (object obj, string[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Meshes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModel).GetProperty("Meshes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string[]), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<double[]> propertyInfo3 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModel),
			Converter = null,
			Getter = (object obj) => ((MapModel)obj).PositionKm,
			Setter = (object obj, double[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PositionKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModel).GetProperty("PositionKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo4 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModel),
			Converter = null,
			Getter = (object obj) => ((MapModel)obj).ScaleKmPerUnit,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScaleKmPerUnit",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModel).GetProperty("ScaleKmPerUnit", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double[]> propertyInfo5 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModel),
			Converter = null,
			Getter = (object obj) => ((MapModel)obj).ModelUpToLocal,
			Setter = (object obj, double[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ModelUpToLocal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModel).GetProperty("ModelUpToLocal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo6 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapModel),
			Converter = null,
			Getter = (object obj) => ((MapModel)obj).SpinDeg,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SpinDeg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapModel).GetProperty("SpinDeg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void MapModelSerializeHandler(Utf8JsonWriter writer, MapModel? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_file, value.File);
		writer.WritePropertyName(PropName_meshes);
		StringArraySerializeHandler(writer, value.Meshes);
		writer.WritePropertyName(PropName_positionKm);
		DoubleArraySerializeHandler(writer, value.PositionKm);
		writer.WriteNumber(PropName_scaleKmPerUnit, value.ScaleKmPerUnit);
		writer.WritePropertyName(PropName_modelUpToLocal);
		DoubleArraySerializeHandler(writer, value.ModelUpToLocal);
		writer.WriteNumber(PropName_spinDeg, value.SpinDeg);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapModelCtorParamInit()
	{
		return new JsonParameterInfoValues[6]
		{
			new JsonParameterInfoValues
			{
				Name = "File",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Meshes",
				ParameterType = typeof(string[]),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "PositionKm",
				ParameterType = typeof(double[]),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "ScaleKmPerUnit",
				ParameterType = typeof(double),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "ModelUpToLocal",
				ParameterType = typeof(double[]),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "SpinDeg",
				ParameterType = typeof(double),
				Position = 5,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<MapModel[]> Create_MapModelArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapModel[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<MapModel[]> collectionInfo = new JsonCollectionInfoValues<MapModel[]>
			{
				ObjectCreator = null,
				SerializeHandler = MapModelArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void MapModelArraySerializeHandler(Utf8JsonWriter writer, MapModel[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			MapModelSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<MapPoint> Create_MapPoint(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapPoint> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapPoint> objectInfo = new JsonObjectInfoValues<MapPoint>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapPoint((string)args[0], (string)args[1], (string)args[2], (string)args[3], (string)args[4], (double[])args[5], (MapGate)args[6], (MapArea)args[7]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapPointPropInit(options),
				ConstructorParameterMetadataInitializer = MapPointCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapPoint).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[8]
				{
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(double[]),
					typeof(MapGate),
					typeof(MapArea)
				}, null),
				SerializeHandler = MapPointSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapPointPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).Id,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).Name,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).Type,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("Type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).Mode,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Mode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("Mode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).Show,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Show",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("Show", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<double[]> propertyInfo6 = new JsonPropertyInfoValues<double[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).LocalKm,
			Setter = (object obj, double[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("LocalKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double[]), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<MapGate> propertyInfo7 = new JsonPropertyInfoValues<MapGate>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).Gate,
			Setter = (object obj, MapGate? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Gate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("Gate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapGate), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<MapArea> propertyInfo8 = new JsonPropertyInfoValues<MapArea>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapPoint),
			Converter = null,
			Getter = (object obj) => ((MapPoint)obj).Area,
			Setter = (object obj, MapArea? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Area",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapPoint).GetProperty("Area", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapArea), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private void MapPointSerializeHandler(Utf8JsonWriter writer, MapPoint? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_type, value.Type);
		writer.WriteString(PropName_mode, value.Mode);
		writer.WriteString(PropName_show, value.Show);
		writer.WritePropertyName(PropName_localKm);
		DoubleArraySerializeHandler(writer, value.LocalKm);
		writer.WritePropertyName(PropName_gate);
		MapGateSerializeHandler(writer, value.Gate);
		writer.WritePropertyName(PropName_area);
		MapAreaSerializeHandler(writer, value.Area);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapPointCtorParamInit()
	{
		return new JsonParameterInfoValues[8]
		{
			new JsonParameterInfoValues
			{
				Name = "Id",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Type",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Mode",
				ParameterType = typeof(string),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Show",
				ParameterType = typeof(string),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "LocalKm",
				ParameterType = typeof(double[]),
				Position = 5,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Gate",
				ParameterType = typeof(MapGate),
				Position = 6,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			},
			new JsonParameterInfoValues
			{
				Name = "Area",
				ParameterType = typeof(MapArea),
				Position = 7,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<MapPoint[]> Create_MapPointArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapPoint[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<MapPoint[]> collectionInfo = new JsonCollectionInfoValues<MapPoint[]>
			{
				ObjectCreator = null,
				SerializeHandler = MapPointArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void MapPointArraySerializeHandler(Utf8JsonWriter writer, MapPoint[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			MapPointSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<Guid> Create_Guid(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Guid> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Guid>(options, JsonMetadataServices.GuidConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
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

	public MapWireJsonContext(JsonSerializerOptions options)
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
		if (type == typeof(double[]))
		{
			return Create_DoubleArray(options);
		}
		if (type == typeof(MapArea))
		{
			return Create_MapArea(options);
		}
		if (type == typeof(MapBoundary))
		{
			return Create_MapBoundary(options);
		}
		if (type == typeof(MapDefinition))
		{
			return Create_MapDefinition(options);
		}
		if (type == typeof(MapFrame))
		{
			return Create_MapFrame(options);
		}
		if (type == typeof(MapGate))
		{
			return Create_MapGate(options);
		}
		if (type == typeof(MapGrid))
		{
			return Create_MapGrid(options);
		}
		if (type == typeof(MapKind))
		{
			return Create_MapKind(options);
		}
		if (type == typeof(MapModel))
		{
			return Create_MapModel(options);
		}
		if (type == typeof(MapModel[]))
		{
			return Create_MapModelArray(options);
		}
		if (type == typeof(MapPoint))
		{
			return Create_MapPoint(options);
		}
		if (type == typeof(MapPoint[]))
		{
			return Create_MapPointArray(options);
		}
		if (type == typeof(Guid))
		{
			return Create_Guid(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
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
