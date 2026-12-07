using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Uplink.Navigation;

[JsonSerializable(typeof(NavPointFile))]
[JsonSerializable(typeof(NavPointFileDto))]
[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class NavPointJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<NavFrame>? _NavFrame;

	private JsonTypeInfo<NavFrame?>? _NullableNavFrame;

	private JsonTypeInfo<NavPointFile>? _NavPointFile;

	private JsonTypeInfo<NavPointFileDto>? _NavPointFileDto;

	private JsonTypeInfo<NavPointKind>? _NavPointKind;

	private JsonTypeInfo<NavPointKind?>? _NullableNavPointKind;

	private JsonTypeInfo<DateTime?>? _NullableDateTime;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_id = JsonEncodedText.Encode("id");

	private static readonly JsonEncodedText PropName_name = JsonEncodedText.Encode("name");

	private static readonly JsonEncodedText PropName_comment = JsonEncodedText.Encode("comment");

	private static readonly JsonEncodedText PropName_kind = JsonEncodedText.Encode("kind");

	private static readonly JsonEncodedText PropName_frame = JsonEncodedText.Encode("frame");

	private static readonly JsonEncodedText PropName_container = JsonEncodedText.Encode("container");

	private static readonly JsonEncodedText PropName_x = JsonEncodedText.Encode("x");

	private static readonly JsonEncodedText PropName_y = JsonEncodedText.Encode("y");

	private static readonly JsonEncodedText PropName_z = JsonEncodedText.Encode("z");

	private static readonly JsonEncodedText PropName_latitude = JsonEncodedText.Encode("latitude");

	private static readonly JsonEncodedText PropName_longitude = JsonEncodedText.Encode("longitude");

	private static readonly JsonEncodedText PropName_height = JsonEncodedText.Encode("height");

	private static readonly JsonEncodedText PropName_savedUtc = JsonEncodedText.Encode("savedUtc");

	private static readonly JsonEncodedText PropName_session = JsonEncodedText.Encode("session");

	private static readonly JsonEncodedText PropName_shown = JsonEncodedText.Encode("shown");

	private static readonly JsonEncodedText PropName_points = JsonEncodedText.Encode("points");

	public JsonTypeInfo<bool?> NullableBoolean => _NullableBoolean ?? (_NullableBoolean = (JsonTypeInfo<bool?>)Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<NavFrame> NavFrame => _NavFrame ?? (_NavFrame = (JsonTypeInfo<NavFrame>)Options.GetTypeInfo(typeof(NavFrame)));

	public JsonTypeInfo<NavFrame?> NullableNavFrame => _NullableNavFrame ?? (_NullableNavFrame = (JsonTypeInfo<NavFrame?>)Options.GetTypeInfo(typeof(NavFrame?)));

	public JsonTypeInfo<NavPointFile> NavPointFile => _NavPointFile ?? (_NavPointFile = (JsonTypeInfo<NavPointFile>)Options.GetTypeInfo(typeof(NavPointFile)));

	public JsonTypeInfo<NavPointFileDto> NavPointFileDto => _NavPointFileDto ?? (_NavPointFileDto = (JsonTypeInfo<NavPointFileDto>)Options.GetTypeInfo(typeof(NavPointFileDto)));

	public JsonTypeInfo<NavPointKind> NavPointKind => _NavPointKind ?? (_NavPointKind = (JsonTypeInfo<NavPointKind>)Options.GetTypeInfo(typeof(NavPointKind)));

	public JsonTypeInfo<NavPointKind?> NullableNavPointKind => _NullableNavPointKind ?? (_NullableNavPointKind = (JsonTypeInfo<NavPointKind?>)Options.GetTypeInfo(typeof(NavPointKind?)));

	public JsonTypeInfo<DateTime?> NullableDateTime => _NullableDateTime ?? (_NullableDateTime = (JsonTypeInfo<DateTime?>)Options.GetTypeInfo(typeof(DateTime?)));

	public static NavPointJsonContext Default { get; } = new NavPointJsonContext(new JsonSerializerOptions(s_defaultOptions));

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

	private JsonTypeInfo<bool?> Create_NullableBoolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<bool>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool?>(options, nullableConverter);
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

	private JsonTypeInfo<NavFrame> Create_NavFrame(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavFrame> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(NavFrame), new JsonStringEnumConverter<NavFrame>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<NavFrame>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<NavFrame?> Create_NullableNavFrame(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavFrame?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<NavFrame>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<NavFrame?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<NavPoint> Create_NavPoint(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavPoint> jsonTypeInfo))
		{
			JsonObjectInfoValues<NavPoint> objectInfo = new JsonObjectInfoValues<NavPoint>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new NavPoint
				{
					Id = (string)args[0],
					Name = (string)args[1],
					Comment = (string)args[2],
					Kind = (NavPointKind)args[3],
					Frame = (NavFrame)args[4],
					Container = (string)args[5],
					X = (double)args[6],
					Y = (double)args[7],
					Z = (double)args[8],
					Latitude = (double)args[9],
					Longitude = (double)args[10],
					Height = (double)args[11],
					SavedUtc = (DateTime)args[12],
					Session = (string)args[13],
					Shown = (bool)args[14]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => NavPointPropInit(options),
				ConstructorParameterMetadataInitializer = NavPointCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(NavPoint).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = NavPointSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NavPointPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Id,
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
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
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
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Name,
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
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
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
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Comment,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Comment",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Comment", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<NavPointKind> propertyInfo4 = new JsonPropertyInfoValues<NavPointKind>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Kind,
			Setter = (object obj, NavPointKind value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(NavPointKind), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<NavFrame> propertyInfo5 = new JsonPropertyInfoValues<NavFrame>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Frame,
			Setter = (object obj, NavFrame value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Frame",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Frame", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(NavFrame), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Container,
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
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Container", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo7 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).X,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "X",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("X", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double> propertyInfo8 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Y,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Y",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<double> propertyInfo9 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Z,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Z",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Z", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<double> propertyInfo10 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Latitude,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Latitude",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Latitude", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<double> propertyInfo11 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Longitude,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Longitude",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Longitude", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<double> propertyInfo12 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Height,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Height",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Height", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<DateTime> propertyInfo13 = new JsonPropertyInfoValues<DateTime>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).SavedUtc,
			Setter = (object obj, DateTime value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SavedUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("SavedUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Session,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Session",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Session", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo15 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPoint),
			Converter = null,
			Getter = (object obj) => ((NavPoint)obj).Shown,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shown",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPoint).GetProperty("Shown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		return array;
	}

	private void NavPointSerializeHandler(Utf8JsonWriter writer, NavPoint? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_comment, value.Comment);
		writer.WritePropertyName(PropName_kind);
		JsonSerializer.Serialize(writer, value.Kind, NavPointKind);
		writer.WritePropertyName(PropName_frame);
		JsonSerializer.Serialize(writer, value.Frame, NavFrame);
		writer.WriteString(PropName_container, value.Container);
		writer.WriteNumber(PropName_x, value.X);
		writer.WriteNumber(PropName_y, value.Y);
		writer.WriteNumber(PropName_z, value.Z);
		writer.WriteNumber(PropName_latitude, value.Latitude);
		writer.WriteNumber(PropName_longitude, value.Longitude);
		writer.WriteNumber(PropName_height, value.Height);
		writer.WriteString(PropName_savedUtc, value.SavedUtc);
		writer.WriteString(PropName_session, value.Session);
		writer.WriteBoolean(PropName_shown, value.Shown);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] NavPointCtorParamInit()
	{
		return new JsonParameterInfoValues[15]
		{
			new JsonParameterInfoValues
			{
				Name = "Id",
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
				Name = "Comment",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Kind",
				ParameterType = typeof(NavPointKind),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Frame",
				ParameterType = typeof(NavFrame),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Container",
				ParameterType = typeof(string),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "X",
				ParameterType = typeof(double),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Y",
				ParameterType = typeof(double),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Z",
				ParameterType = typeof(double),
				Position = 8,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Latitude",
				ParameterType = typeof(double),
				Position = 9,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Longitude",
				ParameterType = typeof(double),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Height",
				ParameterType = typeof(double),
				Position = 11,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "SavedUtc",
				ParameterType = typeof(DateTime),
				Position = 12,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Session",
				ParameterType = typeof(string),
				Position = 13,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Shown",
				ParameterType = typeof(bool),
				Position = 14,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<NavPointDto> Create_NavPointDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavPointDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<NavPointDto> objectInfo = new JsonObjectInfoValues<NavPointDto>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new NavPointDto
				{
					Id = (string)args[0],
					Name = (string)args[1],
					Comment = (string)args[2],
					Kind = (NavPointKind?)args[3],
					Frame = (NavFrame?)args[4],
					Container = (string)args[5],
					X = (double?)args[6],
					Y = (double?)args[7],
					Z = (double?)args[8],
					Latitude = (double?)args[9],
					Longitude = (double?)args[10],
					Height = (double?)args[11],
					SavedUtc = (DateTime?)args[12],
					Session = (string)args[13],
					Shown = (bool?)args[14]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => NavPointDtoPropInit(options),
				ConstructorParameterMetadataInitializer = NavPointDtoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(NavPointDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = NavPointDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NavPointDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Id,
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
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Name,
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
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Comment,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Comment",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Comment", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<NavPointKind?> propertyInfo4 = new JsonPropertyInfoValues<NavPointKind?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Kind,
			Setter = (object obj, NavPointKind? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(NavPointKind?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<NavFrame?> propertyInfo5 = new JsonPropertyInfoValues<NavFrame?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Frame,
			Setter = (object obj, NavFrame? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Frame",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Frame", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(NavFrame?), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Container,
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
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Container", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<double?> propertyInfo7 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).X,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "X",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("X", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double?> propertyInfo8 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Y,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Y",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<double?> propertyInfo9 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Z,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Z",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Z", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<double?> propertyInfo10 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Latitude,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Latitude",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Latitude", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<double?> propertyInfo11 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Longitude,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Longitude",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Longitude", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<double?> propertyInfo12 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Height,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Height",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Height", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<DateTime?> propertyInfo13 = new JsonPropertyInfoValues<DateTime?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).SavedUtc,
			Setter = (object obj, DateTime? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SavedUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("SavedUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime?), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Session,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Session",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Session", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<bool?> propertyInfo15 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointDto),
			Converter = null,
			Getter = (object obj) => ((NavPointDto)obj).Shown,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shown",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointDto).GetProperty("Shown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		return array;
	}

	private void NavPointDtoSerializeHandler(Utf8JsonWriter writer, NavPointDto? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_comment, value.Comment);
		writer.WritePropertyName(PropName_kind);
		JsonSerializer.Serialize(writer, value.Kind, NullableNavPointKind);
		writer.WritePropertyName(PropName_frame);
		JsonSerializer.Serialize(writer, value.Frame, NullableNavFrame);
		writer.WriteString(PropName_container, value.Container);
		writer.WritePropertyName(PropName_x);
		JsonSerializer.Serialize(writer, value.X, NullableDouble);
		writer.WritePropertyName(PropName_y);
		JsonSerializer.Serialize(writer, value.Y, NullableDouble);
		writer.WritePropertyName(PropName_z);
		JsonSerializer.Serialize(writer, value.Z, NullableDouble);
		writer.WritePropertyName(PropName_latitude);
		JsonSerializer.Serialize(writer, value.Latitude, NullableDouble);
		writer.WritePropertyName(PropName_longitude);
		JsonSerializer.Serialize(writer, value.Longitude, NullableDouble);
		writer.WritePropertyName(PropName_height);
		JsonSerializer.Serialize(writer, value.Height, NullableDouble);
		writer.WritePropertyName(PropName_savedUtc);
		JsonSerializer.Serialize(writer, value.SavedUtc, NullableDateTime);
		writer.WriteString(PropName_session, value.Session);
		writer.WritePropertyName(PropName_shown);
		JsonSerializer.Serialize(writer, value.Shown, NullableBoolean);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] NavPointDtoCtorParamInit()
	{
		return new JsonParameterInfoValues[15]
		{
			new JsonParameterInfoValues
			{
				Name = "Id",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = true,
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
				Name = "Comment",
				ParameterType = typeof(string),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Kind",
				ParameterType = typeof(NavPointKind?),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Frame",
				ParameterType = typeof(NavFrame?),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Container",
				ParameterType = typeof(string),
				Position = 5,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "X",
				ParameterType = typeof(double?),
				Position = 6,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Y",
				ParameterType = typeof(double?),
				Position = 7,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Z",
				ParameterType = typeof(double?),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Latitude",
				ParameterType = typeof(double?),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Longitude",
				ParameterType = typeof(double?),
				Position = 10,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Height",
				ParameterType = typeof(double?),
				Position = 11,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "SavedUtc",
				ParameterType = typeof(DateTime?),
				Position = 12,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Session",
				ParameterType = typeof(string),
				Position = 13,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Shown",
				ParameterType = typeof(bool?),
				Position = 14,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<NavPointFile> Create_NavPointFile(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavPointFile> jsonTypeInfo))
		{
			JsonObjectInfoValues<NavPointFile> objectInfo = new JsonObjectInfoValues<NavPointFile>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new NavPointFile
				{
					Points = (List<NavPoint>)args[0]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => NavPointFilePropInit(options),
				ConstructorParameterMetadataInitializer = NavPointFileCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(NavPointFile).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = NavPointFileSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NavPointFilePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<NavPoint>> propertyInfo = new JsonPropertyInfoValues<List<NavPoint>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointFile),
			Converter = null,
			Getter = (object obj) => ((NavPointFile)obj).Points,
			Setter = (object obj, List<NavPoint>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Points",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointFile).GetProperty("Points", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<NavPoint>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private void NavPointFileSerializeHandler(Utf8JsonWriter writer, NavPointFile? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_points);
		ListNavPointSerializeHandler(writer, value.Points);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] NavPointFileCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "Points",
				ParameterType = typeof(List<NavPoint>),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<NavPointFileDto> Create_NavPointFileDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavPointFileDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<NavPointFileDto> objectInfo = new JsonObjectInfoValues<NavPointFileDto>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new NavPointFileDto
				{
					Points = (List<NavPointDto>)args[0]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => NavPointFileDtoPropInit(options),
				ConstructorParameterMetadataInitializer = NavPointFileDtoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(NavPointFileDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = NavPointFileDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NavPointFileDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<NavPointDto>> propertyInfo = new JsonPropertyInfoValues<List<NavPointDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NavPointFileDto),
			Converter = null,
			Getter = (object obj) => ((NavPointFileDto)obj).Points,
			Setter = (object obj, List<NavPointDto>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Points",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NavPointFileDto).GetProperty("Points", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<NavPointDto>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private void NavPointFileDtoSerializeHandler(Utf8JsonWriter writer, NavPointFileDto? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_points);
		ListNavPointDtoSerializeHandler(writer, value.Points);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] NavPointFileDtoCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "Points",
				ParameterType = typeof(List<NavPointDto>),
				Position = 0,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<NavPointKind> Create_NavPointKind(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavPointKind> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(NavPointKind), new JsonStringEnumConverter<NavPointKind>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<NavPointKind>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<NavPointKind?> Create_NullableNavPointKind(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NavPointKind?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<NavPointKind>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<NavPointKind?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<NavPoint>> Create_ListNavPoint(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<NavPoint>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<NavPoint>> collectionInfo = new JsonCollectionInfoValues<List<NavPoint>>
			{
				ObjectCreator = () => new List<NavPoint>(),
				SerializeHandler = ListNavPointSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<NavPoint>, NavPoint>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListNavPointSerializeHandler(Utf8JsonWriter writer, List<NavPoint>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			NavPointSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<NavPointDto>> Create_ListNavPointDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<NavPointDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<NavPointDto>> collectionInfo = new JsonCollectionInfoValues<List<NavPointDto>>
			{
				ObjectCreator = () => new List<NavPointDto>(),
				SerializeHandler = ListNavPointDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<NavPointDto>, NavPointDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListNavPointDtoSerializeHandler(Utf8JsonWriter writer, List<NavPointDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			NavPointDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<DateTime> Create_DateTime(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DateTime> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTime>(options, JsonMetadataServices.DateTimeConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DateTime?> Create_NullableDateTime(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DateTime?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<DateTime>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTime?>(options, nullableConverter);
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

	public NavPointJsonContext(JsonSerializerOptions options)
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
		if (type == typeof(bool?))
		{
			return Create_NullableBoolean(options);
		}
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(double?))
		{
			return Create_NullableDouble(options);
		}
		if (type == typeof(NavFrame))
		{
			return Create_NavFrame(options);
		}
		if (type == typeof(NavFrame?))
		{
			return Create_NullableNavFrame(options);
		}
		if (type == typeof(NavPoint))
		{
			return Create_NavPoint(options);
		}
		if (type == typeof(NavPointDto))
		{
			return Create_NavPointDto(options);
		}
		if (type == typeof(NavPointFile))
		{
			return Create_NavPointFile(options);
		}
		if (type == typeof(NavPointFileDto))
		{
			return Create_NavPointFileDto(options);
		}
		if (type == typeof(NavPointKind))
		{
			return Create_NavPointKind(options);
		}
		if (type == typeof(NavPointKind?))
		{
			return Create_NullableNavPointKind(options);
		}
		if (type == typeof(List<NavPoint>))
		{
			return Create_ListNavPoint(options);
		}
		if (type == typeof(List<NavPointDto>))
		{
			return Create_ListNavPointDto(options);
		}
		if (type == typeof(DateTime))
		{
			return Create_DateTime(options);
		}
		if (type == typeof(DateTime?))
		{
			return Create_NullableDateTime(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		return null;
	}
}
