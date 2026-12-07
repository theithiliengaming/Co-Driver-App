using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Uplink.Protocol;

namespace Uplink.ViewHost;

[JsonSerializable(typeof(List<MapIndexEntry>))]
[JsonSerializable(typeof(ViewerSelf))]
[JsonSerializable(typeof(ViewSettings))]
[JsonSerializable(typeof(ViewerReport))]
[JsonSerializable(typeof(MatchReplay))]
[JsonSerializable(typeof(ClockOffset))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, Converters = new Type[]
{
	typeof(JsonStringEnumConverter<LabelMode>),
	typeof(JsonStringEnumConverter<CoordinateSet>),
	typeof(JsonStringEnumConverter<MarkerShape>)
}, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
public class ViewerJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<CoordinateSet>? _CoordinateSet;

	private JsonTypeInfo<MarkerShape>? _MarkerShape;

	private JsonTypeInfo<MarkerShape?>? _NullableMarkerShape;

	private JsonTypeInfo<ClockOffset>? _ClockOffset;

	private JsonTypeInfo<LabelMode>? _LabelMode;

	private JsonTypeInfo<MatchReplay>? _MatchReplay;

	private JsonTypeInfo<ViewerReport>? _ViewerReport;

	private JsonTypeInfo<ViewerSelf>? _ViewerSelf;

	private JsonTypeInfo<ViewSettings>? _ViewSettings;

	private JsonTypeInfo<List<MapIndexEntry>>? _ListMapIndexEntry;

	private JsonTypeInfo<long?>? _NullableInt64;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		Converters = 
		{
			(JsonConverter)new JsonStringEnumConverter<LabelMode>(),
			(JsonConverter)new JsonStringEnumConverter<CoordinateSet>(),
			(JsonConverter)new JsonStringEnumConverter<MarkerShape>()
		},
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private static readonly JsonEncodedText PropName_internalName = JsonEncodedText.Encode("internalName");

	private static readonly JsonEncodedText PropName_name = JsonEncodedText.Encode("name");

	private static readonly JsonEncodedText PropName_type = JsonEncodedText.Encode("type");

	private static readonly JsonEncodedText PropName_system = JsonEncodedText.Encode("system");

	private static readonly JsonEncodedText PropName_centreKmX = JsonEncodedText.Encode("centreKmX");

	private static readonly JsonEncodedText PropName_centreKmY = JsonEncodedText.Encode("centreKmY");

	private static readonly JsonEncodedText PropName_centreKmZ = JsonEncodedText.Encode("centreKmZ");

	private static readonly JsonEncodedText PropName_radiusKm = JsonEncodedText.Encode("radiusKm");

	private static readonly JsonEncodedText PropName_sizeKm = JsonEncodedText.Encode("sizeKm");

	private static readonly JsonEncodedText PropName_showBodies = JsonEncodedText.Encode("showBodies");

	private static readonly JsonEncodedText PropName_wireframeDetail = JsonEncodedText.Encode("wireframeDetail");

	private static readonly JsonEncodedText PropName_containersFile = JsonEncodedText.Encode("containersFile");

	private static readonly JsonEncodedText PropName_containersStatus = JsonEncodedText.Encode("containersStatus");

	private static readonly JsonEncodedText PropName_models = JsonEncodedText.Encode("models");

	private static readonly JsonEncodedText PropName_revision = JsonEncodedText.Encode("revision");

	private static readonly JsonEncodedText PropName_map = JsonEncodedText.Encode("map");

	private static readonly JsonEncodedText PropName_bodies = JsonEncodedText.Encode("bodies");

	private static readonly JsonEncodedText PropName_teams = JsonEncodedText.Encode("teams");

	private static readonly JsonEncodedText PropName_racers = JsonEncodedText.Encode("racers");

	private static readonly JsonEncodedText PropName_defaultShape = JsonEncodedText.Encode("defaultShape");

	private static readonly JsonEncodedText PropName_uuid = JsonEncodedText.Encode("uuid");

	private static readonly JsonEncodedText PropName_teamUuid = JsonEncodedText.Encode("teamUuid");

	private static readonly JsonEncodedText PropName_shape = JsonEncodedText.Encode("shape");

	private static readonly JsonEncodedText PropName_colour = JsonEncodedText.Encode("colour");

	private static readonly JsonEncodedText PropName_offsetMs = JsonEncodedText.Encode("offsetMs");

	private static readonly JsonEncodedText PropName_id = JsonEncodedText.Encode("id");

	private static readonly JsonEncodedText PropName_kind = JsonEncodedText.Encode("kind");

	private static readonly JsonEncodedText PropName_container = JsonEncodedText.Encode("container");

	private static readonly JsonEncodedText PropName_runId = JsonEncodedText.Encode("runId");

	private static readonly JsonEncodedText PropName_startsAtUtcMicros = JsonEncodedText.Encode("startsAtUtcMicros");

	private static readonly JsonEncodedText PropName_presentation = JsonEncodedText.Encode("presentation");

	private static readonly JsonEncodedText PropName_run = JsonEncodedText.Encode("run");

	private static readonly JsonEncodedText PropName_zone = JsonEncodedText.Encode("zone");

	private static readonly JsonEncodedText PropName_set = JsonEncodedText.Encode("set");

	private static readonly JsonEncodedText PropName_samples = JsonEncodedText.Encode("samples");

	private static readonly JsonEncodedText PropName_durationS = JsonEncodedText.Encode("durationS");

	private static readonly JsonEncodedText PropName_rateHz = JsonEncodedText.Encode("rateHz");

	private static readonly JsonEncodedText PropName_lengthKm = JsonEncodedText.Encode("lengthKm");

	private static readonly JsonEncodedText PropName_gapS = JsonEncodedText.Encode("gapS");

	private static readonly JsonEncodedText PropName_fitRmsKm = JsonEncodedText.Encode("fitRmsKm");

	private static readonly JsonEncodedText PropName_fitMaxKm = JsonEncodedText.Encode("fitMaxKm");

	private static readonly JsonEncodedText PropName_malformed = JsonEncodedText.Encode("malformed");

	private static readonly JsonEncodedText PropName_missingSeries = JsonEncodedText.Encode("missingSeries");

	private static readonly JsonEncodedText PropName_incomplete = JsonEncodedText.Encode("incomplete");

	private static readonly JsonEncodedText PropName_excluded = JsonEncodedText.Encode("excluded");

	private static readonly JsonEncodedText PropName_jumps = JsonEncodedText.Encode("jumps");

	private static readonly JsonEncodedText PropName_rawLengthKm = JsonEncodedText.Encode("rawLengthKm");

	private static readonly JsonEncodedText PropName_liveTracks = JsonEncodedText.Encode("liveTracks");

	private static readonly JsonEncodedText PropName_camera = JsonEncodedText.Encode("camera");

	private static readonly JsonEncodedText PropName_showTrails = JsonEncodedText.Encode("showTrails");

	private static readonly JsonEncodedText PropName_showTrace = JsonEncodedText.Encode("showTrace");

	private static readonly JsonEncodedText PropName_traceSeconds = JsonEncodedText.Encode("traceSeconds");

	private static readonly JsonEncodedText PropName_labels = JsonEncodedText.Encode("labels");

	private static readonly JsonEncodedText PropName_hidden = JsonEncodedText.Encode("hidden");

	private static readonly JsonEncodedText PropName_showMap = JsonEncodedText.Encode("showMap");

	private static readonly JsonEncodedText PropName_skipMisdecoded = JsonEncodedText.Encode("skipMisdecoded");

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<CoordinateSet> CoordinateSet => _CoordinateSet ?? (_CoordinateSet = (JsonTypeInfo<CoordinateSet>)Options.GetTypeInfo(typeof(CoordinateSet)));

	public JsonTypeInfo<MarkerShape> MarkerShape => _MarkerShape ?? (_MarkerShape = (JsonTypeInfo<MarkerShape>)Options.GetTypeInfo(typeof(MarkerShape)));

	public JsonTypeInfo<MarkerShape?> NullableMarkerShape => _NullableMarkerShape ?? (_NullableMarkerShape = (JsonTypeInfo<MarkerShape?>)Options.GetTypeInfo(typeof(MarkerShape?)));

	public JsonTypeInfo<ClockOffset> ClockOffset => _ClockOffset ?? (_ClockOffset = (JsonTypeInfo<ClockOffset>)Options.GetTypeInfo(typeof(ClockOffset)));

	public JsonTypeInfo<LabelMode> LabelMode => _LabelMode ?? (_LabelMode = (JsonTypeInfo<LabelMode>)Options.GetTypeInfo(typeof(LabelMode)));

	public JsonTypeInfo<MatchReplay> MatchReplay => _MatchReplay ?? (_MatchReplay = (JsonTypeInfo<MatchReplay>)Options.GetTypeInfo(typeof(MatchReplay)));

	public JsonTypeInfo<ViewerReport> ViewerReport => _ViewerReport ?? (_ViewerReport = (JsonTypeInfo<ViewerReport>)Options.GetTypeInfo(typeof(ViewerReport)));

	public JsonTypeInfo<ViewerSelf> ViewerSelf => _ViewerSelf ?? (_ViewerSelf = (JsonTypeInfo<ViewerSelf>)Options.GetTypeInfo(typeof(ViewerSelf)));

	public JsonTypeInfo<ViewSettings> ViewSettings => _ViewSettings ?? (_ViewSettings = (JsonTypeInfo<ViewSettings>)Options.GetTypeInfo(typeof(ViewSettings)));

	public JsonTypeInfo<List<MapIndexEntry>> ListMapIndexEntry => _ListMapIndexEntry ?? (_ListMapIndexEntry = (JsonTypeInfo<List<MapIndexEntry>>)Options.GetTypeInfo(typeof(List<MapIndexEntry>)));

	public JsonTypeInfo<long?> NullableInt64 => _NullableInt64 ?? (_NullableInt64 = (JsonTypeInfo<long?>)Options.GetTypeInfo(typeof(long?)));

	public static ViewerJsonContext Default { get; } = new ViewerJsonContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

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

	private JsonTypeInfo<CoordinateSet> Create_CoordinateSet(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<CoordinateSet> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<CoordinateSet>(options, JsonMetadataServices.GetEnumConverter<CoordinateSet>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MapBody> Create_MapBody(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapBody> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapBody> objectInfo = new JsonObjectInfoValues<MapBody>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapBody
				{
					InternalName = (string)args[0],
					Name = (string)args[1],
					Type = (string)args[2],
					System = (string)args[3],
					CentreKmX = (double)args[4],
					CentreKmY = (double)args[5],
					CentreKmZ = (double)args[6],
					RadiusKm = (double)args[7]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapBodyPropInit(options),
				ConstructorParameterMetadataInitializer = MapBodyCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapBody).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapBodySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapBodyPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).InternalName,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InternalName",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("InternalName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).Name,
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
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).Type,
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
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("Type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).System,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "System",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("System", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double> propertyInfo5 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).CentreKmX,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreKmX",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("CentreKmX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double> propertyInfo6 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).CentreKmY,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreKmY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("CentreKmY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<double> propertyInfo7 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).CentreKmZ,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreKmZ",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("CentreKmZ", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double> propertyInfo8 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapBody),
			Converter = null,
			Getter = (object obj) => ((MapBody)obj).RadiusKm,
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
			AttributeProviderFactory = () => typeof(MapBody).GetProperty("RadiusKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private void MapBodySerializeHandler(Utf8JsonWriter writer, MapBody? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string internalName = value.InternalName;
		if (internalName != null)
		{
			writer.WriteString(PropName_internalName, internalName);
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
		string system = value.System;
		if (system != null)
		{
			writer.WriteString(PropName_system, system);
		}
		writer.WriteNumber(PropName_centreKmX, value.CentreKmX);
		writer.WriteNumber(PropName_centreKmY, value.CentreKmY);
		writer.WriteNumber(PropName_centreKmZ, value.CentreKmZ);
		writer.WriteNumber(PropName_radiusKm, value.RadiusKm);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapBodyCtorParamInit()
	{
		return new JsonParameterInfoValues[8]
		{
			new JsonParameterInfoValues
			{
				Name = "InternalName",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Type",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "System",
				ParameterType = typeof(string),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreKmX",
				ParameterType = typeof(double),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreKmY",
				ParameterType = typeof(double),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreKmZ",
				ParameterType = typeof(double),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RadiusKm",
				ParameterType = typeof(double),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<MapSettings> Create_MapSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapSettings> objectInfo = new JsonObjectInfoValues<MapSettings>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapSettings
				{
					SizeKm = (double)args[0],
					ShowBodies = (bool)args[1],
					WireframeDetail = (int)args[2],
					ContainersFile = (string)args[3],
					ContainersStatus = (string)args[4],
					Models = (IReadOnlyList<string>)args[5]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = MapSettingsCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapSettings).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<double> propertyInfo = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapSettings),
			Converter = null,
			Getter = (object obj) => ((MapSettings)obj).SizeKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SizeKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapSettings).GetProperty("SizeKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapSettings),
			Converter = null,
			Getter = (object obj) => ((MapSettings)obj).ShowBodies,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShowBodies",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapSettings).GetProperty("ShowBodies", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapSettings),
			Converter = null,
			Getter = (object obj) => ((MapSettings)obj).WireframeDetail,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WireframeDetail",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapSettings).GetProperty("WireframeDetail", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapSettings),
			Converter = null,
			Getter = (object obj) => ((MapSettings)obj).ContainersFile,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ContainersFile",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapSettings).GetProperty("ContainersFile", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapSettings),
			Converter = null,
			Getter = (object obj) => ((MapSettings)obj).ContainersStatus,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ContainersStatus",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapSettings).GetProperty("ContainersStatus", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo6 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapSettings),
			Converter = null,
			Getter = (object obj) => ((MapSettings)obj).Models,
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Models",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapSettings).GetProperty("Models", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		return array;
	}

	private void MapSettingsSerializeHandler(Utf8JsonWriter writer, MapSettings? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_sizeKm, value.SizeKm);
		writer.WriteBoolean(PropName_showBodies, value.ShowBodies);
		writer.WriteNumber(PropName_wireframeDetail, value.WireframeDetail);
		string containersFile = value.ContainersFile;
		if (containersFile != null)
		{
			writer.WriteString(PropName_containersFile, containersFile);
		}
		string containersStatus = value.ContainersStatus;
		if (containersStatus != null)
		{
			writer.WriteString(PropName_containersStatus, containersStatus);
		}
		IReadOnlyList<string> models = value.Models;
		if (models != null)
		{
			writer.WritePropertyName(PropName_models);
			IReadOnlyListStringSerializeHandler(writer, models);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapSettingsCtorParamInit()
	{
		return new JsonParameterInfoValues[6]
		{
			new JsonParameterInfoValues
			{
				Name = "SizeKm",
				ParameterType = typeof(double),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ShowBodies",
				ParameterType = typeof(bool),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "WireframeDetail",
				ParameterType = typeof(int),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ContainersFile",
				ParameterType = typeof(string),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ContainersStatus",
				ParameterType = typeof(string),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Models",
				ParameterType = typeof(IReadOnlyList<string>),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<MarkerShape> Create_MarkerShape(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MarkerShape> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MarkerShape>(options, JsonMetadataServices.GetEnumConverter<MarkerShape>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MarkerShape?> Create_NullableMarkerShape(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MarkerShape?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<MarkerShape>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<MarkerShape?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<PresentationDocument> Create_PresentationDocument(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PresentationDocument> jsonTypeInfo))
		{
			JsonObjectInfoValues<PresentationDocument> objectInfo = new JsonObjectInfoValues<PresentationDocument>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new PresentationDocument
				{
					Revision = (int)args[0],
					Map = (MapSettings)args[1],
					Bodies = (IReadOnlyList<MapBody>)args[2],
					Teams = (IReadOnlyList<TeamInfo>)args[3],
					Racers = (IReadOnlyList<RacerPresentation>)args[4],
					DefaultShape = (MarkerShape)args[5]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => PresentationDocumentPropInit(options),
				ConstructorParameterMetadataInitializer = PresentationDocumentCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(PresentationDocument).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = PresentationDocumentSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PresentationDocumentPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PresentationDocument),
			Converter = null,
			Getter = (object obj) => ((PresentationDocument)obj).Revision,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Revision",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PresentationDocument).GetProperty("Revision", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<MapSettings> propertyInfo2 = new JsonPropertyInfoValues<MapSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PresentationDocument),
			Converter = null,
			Getter = (object obj) => ((PresentationDocument)obj).Map,
			Setter = (object obj, MapSettings? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Map",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PresentationDocument).GetProperty("Map", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MapSettings), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<MapBody>> propertyInfo3 = new JsonPropertyInfoValues<IReadOnlyList<MapBody>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PresentationDocument),
			Converter = null,
			Getter = (object obj) => ((PresentationDocument)obj).Bodies,
			Setter = (object obj, IReadOnlyList<MapBody>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Bodies",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PresentationDocument).GetProperty("Bodies", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<MapBody>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<TeamInfo>> propertyInfo4 = new JsonPropertyInfoValues<IReadOnlyList<TeamInfo>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PresentationDocument),
			Converter = null,
			Getter = (object obj) => ((PresentationDocument)obj).Teams,
			Setter = (object obj, IReadOnlyList<TeamInfo>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Teams",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PresentationDocument).GetProperty("Teams", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<TeamInfo>), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<RacerPresentation>> propertyInfo5 = new JsonPropertyInfoValues<IReadOnlyList<RacerPresentation>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PresentationDocument),
			Converter = null,
			Getter = (object obj) => ((PresentationDocument)obj).Racers,
			Setter = (object obj, IReadOnlyList<RacerPresentation>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Racers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PresentationDocument).GetProperty("Racers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<RacerPresentation>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<MarkerShape> propertyInfo6 = new JsonPropertyInfoValues<MarkerShape>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PresentationDocument),
			Converter = null,
			Getter = (object obj) => ((PresentationDocument)obj).DefaultShape,
			Setter = (object obj, MarkerShape value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DefaultShape",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PresentationDocument).GetProperty("DefaultShape", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MarkerShape), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void PresentationDocumentSerializeHandler(Utf8JsonWriter writer, PresentationDocument? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_revision, value.Revision);
		MapSettings map = value.Map;
		if ((object)map != null)
		{
			writer.WritePropertyName(PropName_map);
			MapSettingsSerializeHandler(writer, map);
		}
		IReadOnlyList<MapBody> bodies = value.Bodies;
		if (bodies != null)
		{
			writer.WritePropertyName(PropName_bodies);
			IReadOnlyListMapBodySerializeHandler(writer, bodies);
		}
		IReadOnlyList<TeamInfo> teams = value.Teams;
		if (teams != null)
		{
			writer.WritePropertyName(PropName_teams);
			IReadOnlyListTeamInfoSerializeHandler(writer, teams);
		}
		IReadOnlyList<RacerPresentation> racers = value.Racers;
		if (racers != null)
		{
			writer.WritePropertyName(PropName_racers);
			IReadOnlyListRacerPresentationSerializeHandler(writer, racers);
		}
		writer.WritePropertyName(PropName_defaultShape);
		JsonSerializer.Serialize(writer, value.DefaultShape, MarkerShape);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] PresentationDocumentCtorParamInit()
	{
		return new JsonParameterInfoValues[6]
		{
			new JsonParameterInfoValues
			{
				Name = "Revision",
				ParameterType = typeof(int),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Map",
				ParameterType = typeof(MapSettings),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Bodies",
				ParameterType = typeof(IReadOnlyList<MapBody>),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Teams",
				ParameterType = typeof(IReadOnlyList<TeamInfo>),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Racers",
				ParameterType = typeof(IReadOnlyList<RacerPresentation>),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DefaultShape",
				ParameterType = typeof(MarkerShape),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<RacerPresentation> Create_RacerPresentation(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RacerPresentation> jsonTypeInfo))
		{
			JsonObjectInfoValues<RacerPresentation> objectInfo = new JsonObjectInfoValues<RacerPresentation>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new RacerPresentation
				{
					Uuid = (string)args[0],
					Name = (string)args[1],
					TeamUuid = (string)args[2],
					Shape = (MarkerShape?)args[3],
					Colour = (string)args[4]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => RacerPresentationPropInit(options),
				ConstructorParameterMetadataInitializer = RacerPresentationCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(RacerPresentation).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = RacerPresentationSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RacerPresentationPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RacerPresentation),
			Converter = null,
			Getter = (object obj) => ((RacerPresentation)obj).Uuid,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Uuid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RacerPresentation).GetProperty("Uuid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RacerPresentation),
			Converter = null,
			Getter = (object obj) => ((RacerPresentation)obj).Name,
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
			AttributeProviderFactory = () => typeof(RacerPresentation).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RacerPresentation),
			Converter = null,
			Getter = (object obj) => ((RacerPresentation)obj).TeamUuid,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TeamUuid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RacerPresentation).GetProperty("TeamUuid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<MarkerShape?> propertyInfo4 = new JsonPropertyInfoValues<MarkerShape?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RacerPresentation),
			Converter = null,
			Getter = (object obj) => ((RacerPresentation)obj).Shape,
			Setter = (object obj, MarkerShape? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shape",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RacerPresentation).GetProperty("Shape", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(MarkerShape?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RacerPresentation),
			Converter = null,
			Getter = (object obj) => ((RacerPresentation)obj).Colour,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Colour",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RacerPresentation).GetProperty("Colour", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void RacerPresentationSerializeHandler(Utf8JsonWriter writer, RacerPresentation? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string uuid = value.Uuid;
		if (uuid != null)
		{
			writer.WriteString(PropName_uuid, uuid);
		}
		string name = value.Name;
		if (name != null)
		{
			writer.WriteString(PropName_name, name);
		}
		string teamUuid = value.TeamUuid;
		if (teamUuid != null)
		{
			writer.WriteString(PropName_teamUuid, teamUuid);
		}
		MarkerShape? shape = value.Shape;
		if (shape.HasValue)
		{
			writer.WritePropertyName(PropName_shape);
			JsonSerializer.Serialize(writer, shape, NullableMarkerShape);
		}
		string colour = value.Colour;
		if (colour != null)
		{
			writer.WriteString(PropName_colour, colour);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] RacerPresentationCtorParamInit()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = "Uuid",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "TeamUuid",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Shape",
				ParameterType = typeof(MarkerShape?),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Colour",
				ParameterType = typeof(string),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<TeamInfo> Create_TeamInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TeamInfo> jsonTypeInfo))
		{
			JsonObjectInfoValues<TeamInfo> objectInfo = new JsonObjectInfoValues<TeamInfo>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new TeamInfo
				{
					Uuid = (string)args[0],
					Name = (string)args[1],
					Colour = (string)args[2]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => TeamInfoPropInit(options),
				ConstructorParameterMetadataInitializer = TeamInfoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(TeamInfo).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = TeamInfoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TeamInfoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TeamInfo),
			Converter = null,
			Getter = (object obj) => ((TeamInfo)obj).Uuid,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Uuid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(TeamInfo).GetProperty("Uuid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TeamInfo),
			Converter = null,
			Getter = (object obj) => ((TeamInfo)obj).Name,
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
			AttributeProviderFactory = () => typeof(TeamInfo).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TeamInfo),
			Converter = null,
			Getter = (object obj) => ((TeamInfo)obj).Colour,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Colour",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(TeamInfo).GetProperty("Colour", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void TeamInfoSerializeHandler(Utf8JsonWriter writer, TeamInfo? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string uuid = value.Uuid;
		if (uuid != null)
		{
			writer.WriteString(PropName_uuid, uuid);
		}
		string name = value.Name;
		if (name != null)
		{
			writer.WriteString(PropName_name, name);
		}
		string colour = value.Colour;
		if (colour != null)
		{
			writer.WriteString(PropName_colour, colour);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] TeamInfoCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "Uuid",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Colour",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<ClockOffset> Create_ClockOffset(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ClockOffset> jsonTypeInfo))
		{
			JsonObjectInfoValues<ClockOffset> objectInfo = new JsonObjectInfoValues<ClockOffset>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ClockOffset
				{
					OffsetMs = (double)args[0]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => ClockOffsetPropInit(options),
				ConstructorParameterMetadataInitializer = ClockOffsetCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ClockOffset).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = ClockOffsetSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ClockOffsetPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<double> propertyInfo = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ClockOffset),
			Converter = null,
			Getter = (object obj) => ((ClockOffset)obj).OffsetMs,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OffsetMs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ClockOffset).GetProperty("OffsetMs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private void ClockOffsetSerializeHandler(Utf8JsonWriter writer, ClockOffset? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_offsetMs, value.OffsetMs);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ClockOffsetCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "OffsetMs",
				ParameterType = typeof(double),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<LabelMode> Create_LabelMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LabelMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LabelMode>(options, JsonMetadataServices.GetEnumConverter<LabelMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MapIndexEntry> Create_MapIndexEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MapIndexEntry> jsonTypeInfo))
		{
			JsonObjectInfoValues<MapIndexEntry> objectInfo = new JsonObjectInfoValues<MapIndexEntry>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MapIndexEntry
				{
					Id = (Guid)args[0],
					Name = (string)args[1],
					Kind = (string)args[2],
					Container = (string)args[3]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MapIndexEntryPropInit(options),
				ConstructorParameterMetadataInitializer = MapIndexEntryCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MapIndexEntry).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MapIndexEntrySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MapIndexEntryPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<Guid> propertyInfo = new JsonPropertyInfoValues<Guid>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapIndexEntry),
			Converter = null,
			Getter = (object obj) => ((MapIndexEntry)obj).Id,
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
			AttributeProviderFactory = () => typeof(MapIndexEntry).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Guid), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapIndexEntry),
			Converter = null,
			Getter = (object obj) => ((MapIndexEntry)obj).Name,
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
			AttributeProviderFactory = () => typeof(MapIndexEntry).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapIndexEntry),
			Converter = null,
			Getter = (object obj) => ((MapIndexEntry)obj).Kind,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MapIndexEntry).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MapIndexEntry),
			Converter = null,
			Getter = (object obj) => ((MapIndexEntry)obj).Container,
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
			AttributeProviderFactory = () => typeof(MapIndexEntry).GetProperty("Container", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		return array;
	}

	private void MapIndexEntrySerializeHandler(Utf8JsonWriter writer, MapIndexEntry? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		string name = value.Name;
		if (name != null)
		{
			writer.WriteString(PropName_name, name);
		}
		string kind = value.Kind;
		if (kind != null)
		{
			writer.WriteString(PropName_kind, kind);
		}
		string container = value.Container;
		if (container != null)
		{
			writer.WriteString(PropName_container, container);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MapIndexEntryCtorParamInit()
	{
		return new JsonParameterInfoValues[4]
		{
			new JsonParameterInfoValues
			{
				Name = "Id",
				ParameterType = typeof(Guid),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Kind",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Container",
				ParameterType = typeof(string),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<MatchRacer> Create_MatchRacer(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MatchRacer> jsonTypeInfo))
		{
			JsonObjectInfoValues<MatchRacer> objectInfo = new JsonObjectInfoValues<MatchRacer>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MatchRacer
				{
					Uuid = (string)args[0],
					Name = (string)args[1]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MatchRacerPropInit(options),
				ConstructorParameterMetadataInitializer = MatchRacerCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MatchRacer).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MatchRacerSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MatchRacerPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MatchRacer),
			Converter = null,
			Getter = (object obj) => ((MatchRacer)obj).Uuid,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Uuid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MatchRacer).GetProperty("Uuid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MatchRacer),
			Converter = null,
			Getter = (object obj) => ((MatchRacer)obj).Name,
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
			AttributeProviderFactory = () => typeof(MatchRacer).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MatchRacerSerializeHandler(Utf8JsonWriter writer, MatchRacer? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string uuid = value.Uuid;
		if (uuid != null)
		{
			writer.WriteString(PropName_uuid, uuid);
		}
		string name = value.Name;
		if (name != null)
		{
			writer.WriteString(PropName_name, name);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MatchRacerCtorParamInit()
	{
		return new JsonParameterInfoValues[2]
		{
			new JsonParameterInfoValues
			{
				Name = "Uuid",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<MatchReplay> Create_MatchReplay(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MatchReplay> jsonTypeInfo))
		{
			JsonObjectInfoValues<MatchReplay> objectInfo = new JsonObjectInfoValues<MatchReplay>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MatchReplay
				{
					RunId = (string)args[0],
					Racers = (IReadOnlyList<MatchRacer>)args[1],
					StartsAtUtcMicros = (long?)args[2],
					Presentation = (PresentationDocument)args[3]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MatchReplayPropInit(options),
				ConstructorParameterMetadataInitializer = MatchReplayCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MatchReplay).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MatchReplaySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MatchReplayPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MatchReplay),
			Converter = null,
			Getter = (object obj) => ((MatchReplay)obj).RunId,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RunId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MatchReplay).GetProperty("RunId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<IReadOnlyList<MatchRacer>> propertyInfo2 = new JsonPropertyInfoValues<IReadOnlyList<MatchRacer>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MatchReplay),
			Converter = null,
			Getter = (object obj) => ((MatchReplay)obj).Racers,
			Setter = (object obj, IReadOnlyList<MatchRacer>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Racers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MatchReplay).GetProperty("Racers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<MatchRacer>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<long?> propertyInfo3 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MatchReplay),
			Converter = null,
			Getter = (object obj) => ((MatchReplay)obj).StartsAtUtcMicros,
			Setter = (object obj, long? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StartsAtUtcMicros",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MatchReplay).GetProperty("StartsAtUtcMicros", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<PresentationDocument> propertyInfo4 = new JsonPropertyInfoValues<PresentationDocument>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MatchReplay),
			Converter = null,
			Getter = (object obj) => ((MatchReplay)obj).Presentation,
			Setter = (object obj, PresentationDocument? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Presentation",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MatchReplay).GetProperty("Presentation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(PresentationDocument), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private void MatchReplaySerializeHandler(Utf8JsonWriter writer, MatchReplay? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string runId = value.RunId;
		if (runId != null)
		{
			writer.WriteString(PropName_runId, runId);
		}
		IReadOnlyList<MatchRacer> racers = value.Racers;
		if (racers != null)
		{
			writer.WritePropertyName(PropName_racers);
			IReadOnlyListMatchRacerSerializeHandler(writer, racers);
		}
		long? startsAtUtcMicros = value.StartsAtUtcMicros;
		if (startsAtUtcMicros.HasValue)
		{
			writer.WritePropertyName(PropName_startsAtUtcMicros);
			JsonSerializer.Serialize(writer, startsAtUtcMicros, NullableInt64);
		}
		PresentationDocument presentation = value.Presentation;
		if ((object)presentation != null)
		{
			writer.WritePropertyName(PropName_presentation);
			PresentationDocumentSerializeHandler(writer, presentation);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MatchReplayCtorParamInit()
	{
		return new JsonParameterInfoValues[4]
		{
			new JsonParameterInfoValues
			{
				Name = "RunId",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Racers",
				ParameterType = typeof(IReadOnlyList<MatchRacer>),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "StartsAtUtcMicros",
				ParameterType = typeof(long?),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Presentation",
				ParameterType = typeof(PresentationDocument),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<ViewerReport> Create_ViewerReport(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ViewerReport> jsonTypeInfo))
		{
			JsonObjectInfoValues<ViewerReport> objectInfo = new JsonObjectInfoValues<ViewerReport>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ViewerReport
				{
					Run = (string)args[0],
					Zone = (string)args[1],
					Set = (string)args[2],
					Samples = (int)args[3],
					DurationS = (double)args[4],
					RateHz = (double)args[5],
					LengthKm = (double)args[6],
					GapS = (double)args[7],
					FitRmsKm = (double?)args[8],
					FitMaxKm = (double?)args[9],
					Malformed = (int)args[10],
					MissingSeries = (int)args[11],
					Incomplete = (int)args[12],
					Excluded = (int)args[13],
					Jumps = (int)args[14],
					RawLengthKm = (double?)args[15],
					LiveTracks = (int)args[16],
					Camera = (string)args[17]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => ViewerReportPropInit(options),
				ConstructorParameterMetadataInitializer = ViewerReportCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ViewerReport).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = ViewerReportSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ViewerReportPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[18];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Run,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Run",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Run", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Zone,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Zone",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Zone", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Set,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Set",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Set", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Samples,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Samples",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Samples", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double> propertyInfo5 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).DurationS,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DurationS",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("DurationS", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double> propertyInfo6 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).RateHz,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RateHz",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("RateHz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<double> propertyInfo7 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).LengthKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LengthKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("LengthKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double> propertyInfo8 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).GapS,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GapS",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("GapS", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<double?> propertyInfo9 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).FitRmsKm,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FitRmsKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("FitRmsKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<double?> propertyInfo10 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).FitMaxKm,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FitMaxKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("FitMaxKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Malformed,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Malformed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Malformed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).MissingSeries,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MissingSeries",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("MissingSeries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Incomplete,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Incomplete",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Incomplete", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Excluded,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Excluded",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Excluded", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Jumps,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Jumps",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Jumps", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<double?> propertyInfo16 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).RawLengthKm,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RawLengthKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("RawLengthKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).LiveTracks,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LiveTracks",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("LiveTracks", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<string> propertyInfo18 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerReport),
			Converter = null,
			Getter = (object obj) => ((ViewerReport)obj).Camera,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Camera",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerReport).GetProperty("Camera", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		return array;
	}

	private void ViewerReportSerializeHandler(Utf8JsonWriter writer, ViewerReport? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string run = value.Run;
		if (run != null)
		{
			writer.WriteString(PropName_run, run);
		}
		string zone = value.Zone;
		if (zone != null)
		{
			writer.WriteString(PropName_zone, zone);
		}
		string set = value.Set;
		if (set != null)
		{
			writer.WriteString(PropName_set, set);
		}
		writer.WriteNumber(PropName_samples, value.Samples);
		writer.WriteNumber(PropName_durationS, value.DurationS);
		writer.WriteNumber(PropName_rateHz, value.RateHz);
		writer.WriteNumber(PropName_lengthKm, value.LengthKm);
		writer.WriteNumber(PropName_gapS, value.GapS);
		double? fitRmsKm = value.FitRmsKm;
		if (fitRmsKm.HasValue)
		{
			writer.WritePropertyName(PropName_fitRmsKm);
			JsonSerializer.Serialize(writer, fitRmsKm, NullableDouble);
		}
		double? fitMaxKm = value.FitMaxKm;
		if (fitMaxKm.HasValue)
		{
			writer.WritePropertyName(PropName_fitMaxKm);
			JsonSerializer.Serialize(writer, fitMaxKm, NullableDouble);
		}
		writer.WriteNumber(PropName_malformed, value.Malformed);
		writer.WriteNumber(PropName_missingSeries, value.MissingSeries);
		writer.WriteNumber(PropName_incomplete, value.Incomplete);
		writer.WriteNumber(PropName_excluded, value.Excluded);
		writer.WriteNumber(PropName_jumps, value.Jumps);
		double? rawLengthKm = value.RawLengthKm;
		if (rawLengthKm.HasValue)
		{
			writer.WritePropertyName(PropName_rawLengthKm);
			JsonSerializer.Serialize(writer, rawLengthKm, NullableDouble);
		}
		writer.WriteNumber(PropName_liveTracks, value.LiveTracks);
		string camera = value.Camera;
		if (camera != null)
		{
			writer.WriteString(PropName_camera, camera);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ViewerReportCtorParamInit()
	{
		return new JsonParameterInfoValues[18]
		{
			new JsonParameterInfoValues
			{
				Name = "Run",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Zone",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Set",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Samples",
				ParameterType = typeof(int),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DurationS",
				ParameterType = typeof(double),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RateHz",
				ParameterType = typeof(double),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LengthKm",
				ParameterType = typeof(double),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GapS",
				ParameterType = typeof(double),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "FitRmsKm",
				ParameterType = typeof(double?),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "FitMaxKm",
				ParameterType = typeof(double?),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Malformed",
				ParameterType = typeof(int),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MissingSeries",
				ParameterType = typeof(int),
				Position = 11,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Incomplete",
				ParameterType = typeof(int),
				Position = 12,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Excluded",
				ParameterType = typeof(int),
				Position = 13,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Jumps",
				ParameterType = typeof(int),
				Position = 14,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RawLengthKm",
				ParameterType = typeof(double?),
				Position = 15,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LiveTracks",
				ParameterType = typeof(int),
				Position = 16,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Camera",
				ParameterType = typeof(string),
				Position = 17,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<ViewerSelf> Create_ViewerSelf(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ViewerSelf> jsonTypeInfo))
		{
			JsonObjectInfoValues<ViewerSelf> objectInfo = new JsonObjectInfoValues<ViewerSelf>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ViewerSelf
				{
					Uuid = (string)args[0]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => ViewerSelfPropInit(options),
				ConstructorParameterMetadataInitializer = ViewerSelfCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ViewerSelf).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = ViewerSelfSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ViewerSelfPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewerSelf),
			Converter = null,
			Getter = (object obj) => ((ViewerSelf)obj).Uuid,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Uuid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewerSelf).GetProperty("Uuid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private void ViewerSelfSerializeHandler(Utf8JsonWriter writer, ViewerSelf? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		string uuid = value.Uuid;
		if (uuid != null)
		{
			writer.WriteString(PropName_uuid, uuid);
		}
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ViewerSelfCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "Uuid",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<ViewSettings> Create_ViewSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ViewSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<ViewSettings> objectInfo = new JsonObjectInfoValues<ViewSettings>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ViewSettings
				{
					ShowTrails = (bool)args[0],
					ShowTrace = (bool)args[1],
					TraceSeconds = (double)args[2],
					Labels = (LabelMode)args[3],
					Hidden = (IReadOnlyList<string>)args[4],
					ShowMap = (bool)args[5],
					Set = (CoordinateSet)args[6],
					SkipMisdecoded = (bool)args[7]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => ViewSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = ViewSettingsCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ViewSettings).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = ViewSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ViewSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).ShowTrails,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShowTrails",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("ShowTrails", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).ShowTrace,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShowTrace",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("ShowTrace", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double> propertyInfo3 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).TraceSeconds,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TraceSeconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("TraceSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<LabelMode> propertyInfo4 = new JsonPropertyInfoValues<LabelMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).Labels,
			Setter = (object obj, LabelMode value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Labels",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("Labels", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LabelMode), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<IReadOnlyList<string>> propertyInfo5 = new JsonPropertyInfoValues<IReadOnlyList<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).Hidden,
			Setter = (object obj, IReadOnlyList<string>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hidden",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("Hidden", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IReadOnlyList<string>), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).ShowMap,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ShowMap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("ShowMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<CoordinateSet> propertyInfo7 = new JsonPropertyInfoValues<CoordinateSet>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).Set,
			Setter = (object obj, CoordinateSet value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Set",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("Set", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(CoordinateSet), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ViewSettings),
			Converter = null,
			Getter = (object obj) => ((ViewSettings)obj).SkipMisdecoded,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkipMisdecoded",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ViewSettings).GetProperty("SkipMisdecoded", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private void ViewSettingsSerializeHandler(Utf8JsonWriter writer, ViewSettings? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteBoolean(PropName_showTrails, value.ShowTrails);
		writer.WriteBoolean(PropName_showTrace, value.ShowTrace);
		writer.WriteNumber(PropName_traceSeconds, value.TraceSeconds);
		writer.WritePropertyName(PropName_labels);
		JsonSerializer.Serialize(writer, value.Labels, LabelMode);
		IReadOnlyList<string> hidden = value.Hidden;
		if (hidden != null)
		{
			writer.WritePropertyName(PropName_hidden);
			IReadOnlyListStringSerializeHandler(writer, hidden);
		}
		writer.WriteBoolean(PropName_showMap, value.ShowMap);
		writer.WritePropertyName(PropName_set);
		JsonSerializer.Serialize(writer, value.Set, CoordinateSet);
		writer.WriteBoolean(PropName_skipMisdecoded, value.SkipMisdecoded);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ViewSettingsCtorParamInit()
	{
		return new JsonParameterInfoValues[8]
		{
			new JsonParameterInfoValues
			{
				Name = "ShowTrails",
				ParameterType = typeof(bool),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ShowTrace",
				ParameterType = typeof(bool),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "TraceSeconds",
				ParameterType = typeof(double),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Labels",
				ParameterType = typeof(LabelMode),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Hidden",
				ParameterType = typeof(IReadOnlyList<string>),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ShowMap",
				ParameterType = typeof(bool),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Set",
				ParameterType = typeof(CoordinateSet),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "SkipMisdecoded",
				ParameterType = typeof(bool),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<IReadOnlyList<MapBody>> Create_IReadOnlyListMapBody(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<MapBody>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<MapBody>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<MapBody>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListMapBodySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<MapBody>, MapBody>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListMapBodySerializeHandler(Utf8JsonWriter writer, IReadOnlyList<MapBody>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (MapBody item in value)
		{
			MapBodySerializeHandler(writer, item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<RacerPresentation>> Create_IReadOnlyListRacerPresentation(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<RacerPresentation>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<RacerPresentation>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<RacerPresentation>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListRacerPresentationSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<RacerPresentation>, RacerPresentation>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListRacerPresentationSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<RacerPresentation>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (RacerPresentation item in value)
		{
			RacerPresentationSerializeHandler(writer, item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<TeamInfo>> Create_IReadOnlyListTeamInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<TeamInfo>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<TeamInfo>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<TeamInfo>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListTeamInfoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<TeamInfo>, TeamInfo>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListTeamInfoSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<TeamInfo>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (TeamInfo item in value)
		{
			TeamInfoSerializeHandler(writer, item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<MatchRacer>> Create_IReadOnlyListMatchRacer(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<MatchRacer>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<MatchRacer>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<MatchRacer>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListMatchRacerSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<MatchRacer>, MatchRacer>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListMatchRacerSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<MatchRacer>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (MatchRacer item in value)
		{
			MatchRacerSerializeHandler(writer, item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyList<string>> Create_IReadOnlyListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<string>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<string>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListStringSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<string>, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListStringSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<string>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (string item in value)
		{
			writer.WriteStringValue(item);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<MapIndexEntry>> Create_ListMapIndexEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<MapIndexEntry>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<MapIndexEntry>> collectionInfo = new JsonCollectionInfoValues<List<MapIndexEntry>>
			{
				ObjectCreator = () => new List<MapIndexEntry>(),
				SerializeHandler = ListMapIndexEntrySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<MapIndexEntry>, MapIndexEntry>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListMapIndexEntrySerializeHandler(Utf8JsonWriter writer, List<MapIndexEntry>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			MapIndexEntrySerializeHandler(writer, value[i]);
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

	private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long?> Create_NullableInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<long>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long?>(options, nullableConverter);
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

	public ViewerJsonContext(JsonSerializerOptions options)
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
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(double?))
		{
			return Create_NullableDouble(options);
		}
		if (type == typeof(CoordinateSet))
		{
			return Create_CoordinateSet(options);
		}
		if (type == typeof(MapBody))
		{
			return Create_MapBody(options);
		}
		if (type == typeof(MapSettings))
		{
			return Create_MapSettings(options);
		}
		if (type == typeof(MarkerShape))
		{
			return Create_MarkerShape(options);
		}
		if (type == typeof(MarkerShape?))
		{
			return Create_NullableMarkerShape(options);
		}
		if (type == typeof(PresentationDocument))
		{
			return Create_PresentationDocument(options);
		}
		if (type == typeof(RacerPresentation))
		{
			return Create_RacerPresentation(options);
		}
		if (type == typeof(TeamInfo))
		{
			return Create_TeamInfo(options);
		}
		if (type == typeof(ClockOffset))
		{
			return Create_ClockOffset(options);
		}
		if (type == typeof(LabelMode))
		{
			return Create_LabelMode(options);
		}
		if (type == typeof(MapIndexEntry))
		{
			return Create_MapIndexEntry(options);
		}
		if (type == typeof(MatchRacer))
		{
			return Create_MatchRacer(options);
		}
		if (type == typeof(MatchReplay))
		{
			return Create_MatchReplay(options);
		}
		if (type == typeof(ViewerReport))
		{
			return Create_ViewerReport(options);
		}
		if (type == typeof(ViewerSelf))
		{
			return Create_ViewerSelf(options);
		}
		if (type == typeof(ViewSettings))
		{
			return Create_ViewSettings(options);
		}
		if (type == typeof(IReadOnlyList<MapBody>))
		{
			return Create_IReadOnlyListMapBody(options);
		}
		if (type == typeof(IReadOnlyList<RacerPresentation>))
		{
			return Create_IReadOnlyListRacerPresentation(options);
		}
		if (type == typeof(IReadOnlyList<TeamInfo>))
		{
			return Create_IReadOnlyListTeamInfo(options);
		}
		if (type == typeof(IReadOnlyList<MatchRacer>))
		{
			return Create_IReadOnlyListMatchRacer(options);
		}
		if (type == typeof(IReadOnlyList<string>))
		{
			return Create_IReadOnlyListString(options);
		}
		if (type == typeof(List<MapIndexEntry>))
		{
			return Create_ListMapIndexEntry(options);
		}
		if (type == typeof(Guid))
		{
			return Create_Guid(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(long))
		{
			return Create_Int64(options);
		}
		if (type == typeof(long?))
		{
			return Create_NullableInt64(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		return null;
	}
}
