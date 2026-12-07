using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Uplink.Capture;

[JsonSerializable(typeof(BoxCaptureManifest))]
[JsonSerializable(typeof(BoxCaptureManifestDto))]
[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class BoxManifestJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<BoxCaptureManifest>? _BoxCaptureManifest;

	private JsonTypeInfo<BoxCaptureManifestDto>? _BoxCaptureManifestDto;

	private JsonTypeInfo<DateTime?>? _NullableDateTime;

	private JsonTypeInfo<int?>? _NullableInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_version = JsonEncodedText.Encode("version");

	private static readonly JsonEncodedText PropName_captureId = JsonEncodedText.Encode("captureId");

	private static readonly JsonEncodedText PropName_startedAtUtc = JsonEncodedText.Encode("startedAtUtc");

	private static readonly JsonEncodedText PropName_endedAtUtc = JsonEncodedText.Encode("endedAtUtc");

	private static readonly JsonEncodedText PropName_frameCount = JsonEncodedText.Encode("frameCount");

	private static readonly JsonEncodedText PropName_droppedFrames = JsonEncodedText.Encode("droppedFrames");

	private static readonly JsonEncodedText PropName_sessionRateHz = JsonEncodedText.Encode("sessionRateHz");

	private static readonly JsonEncodedText PropName_boxRateHz = JsonEncodedText.Encode("boxRateHz");

	private static readonly JsonEncodedText PropName_everyNth = JsonEncodedText.Encode("everyNth");

	private static readonly JsonEncodedText PropName_loose = JsonEncodedText.Encode("loose");

	private static readonly JsonEncodedText PropName_pixelFormat = JsonEncodedText.Encode("pixelFormat");

	private static readonly JsonEncodedText PropName_clockNote = JsonEncodedText.Encode("clockNote");

	private static readonly JsonEncodedText PropName_decoderVersion = JsonEncodedText.Encode("decoderVersion");

	private static readonly JsonEncodedText PropName_captureBackend = JsonEncodedText.Encode("captureBackend");

	private static readonly JsonEncodedText PropName_zone = JsonEncodedText.Encode("zone");

	private static readonly JsonEncodedText PropName_windowWidth = JsonEncodedText.Encode("windowWidth");

	private static readonly JsonEncodedText PropName_windowHeight = JsonEncodedText.Encode("windowHeight");

	private static readonly JsonEncodedText PropName_layout = JsonEncodedText.Encode("layout");

	private static readonly JsonEncodedText PropName_calibrationReport = JsonEncodedText.Encode("calibrationReport");

	private static readonly JsonEncodedText PropName_offsetX = JsonEncodedText.Encode("offsetX");

	private static readonly JsonEncodedText PropName_offsetY = JsonEncodedText.Encode("offsetY");

	private static readonly JsonEncodedText PropName_width = JsonEncodedText.Encode("width");

	private static readonly JsonEncodedText PropName_height = JsonEncodedText.Encode("height");

	private static readonly JsonEncodedText PropName_scale = JsonEncodedText.Encode("scale");

	private static readonly JsonEncodedText PropName_charPitch = JsonEncodedText.Encode("charPitch");

	private static readonly JsonEncodedText PropName_orientationY = JsonEncodedText.Encode("orientationY");

	private static readonly JsonEncodedText PropName_localY = JsonEncodedText.Encode("localY");

	private static readonly JsonEncodedText PropName_globalY = JsonEncodedText.Encode("globalY");

	private static readonly JsonEncodedText PropName_lineHeight = JsonEncodedText.Encode("lineHeight");

	private static readonly JsonEncodedText PropName_linePitch = JsonEncodedText.Encode("linePitch");

	private static readonly JsonEncodedText PropName_firstLineY = JsonEncodedText.Encode("firstLineY");

	private static readonly JsonEncodedText PropName_orientationX0 = JsonEncodedText.Encode("orientationX0");

	private static readonly JsonEncodedText PropName_localX0 = JsonEncodedText.Encode("localX0");

	private static readonly JsonEncodedText PropName_globalX0 = JsonEncodedText.Encode("globalX0");

	private static readonly JsonEncodedText PropName_orientationBaseline = JsonEncodedText.Encode("orientationBaseline");

	private static readonly JsonEncodedText PropName_localBaseline = JsonEncodedText.Encode("localBaseline");

	private static readonly JsonEncodedText PropName_globalBaseline = JsonEncodedText.Encode("globalBaseline");

	private static readonly JsonEncodedText PropName_globalRefine = JsonEncodedText.Encode("globalRefine");

	private static readonly JsonEncodedText PropName_localRefine = JsonEncodedText.Encode("localRefine");

	private static readonly JsonEncodedText PropName_orientationRefine = JsonEncodedText.Encode("orientationRefine");

	private static readonly JsonEncodedText PropName_refineStep = JsonEncodedText.Encode("refineStep");

	public JsonTypeInfo<bool?> NullableBoolean => _NullableBoolean ?? (_NullableBoolean = (JsonTypeInfo<bool?>)Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<BoxCaptureManifest> BoxCaptureManifest => _BoxCaptureManifest ?? (_BoxCaptureManifest = (JsonTypeInfo<BoxCaptureManifest>)Options.GetTypeInfo(typeof(BoxCaptureManifest)));

	public JsonTypeInfo<BoxCaptureManifestDto> BoxCaptureManifestDto => _BoxCaptureManifestDto ?? (_BoxCaptureManifestDto = (JsonTypeInfo<BoxCaptureManifestDto>)Options.GetTypeInfo(typeof(BoxCaptureManifestDto)));

	public JsonTypeInfo<DateTime?> NullableDateTime => _NullableDateTime ?? (_NullableDateTime = (JsonTypeInfo<DateTime?>)Options.GetTypeInfo(typeof(DateTime?)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public static BoxManifestJsonContext Default { get; } = new BoxManifestJsonContext(new JsonSerializerOptions(s_defaultOptions));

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

	private JsonTypeInfo<BoxCaptureManifest> Create_BoxCaptureManifest(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<BoxCaptureManifest> jsonTypeInfo))
		{
			JsonObjectInfoValues<BoxCaptureManifest> objectInfo = new JsonObjectInfoValues<BoxCaptureManifest>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new BoxCaptureManifest
				{
					Version = (int)args[0],
					CaptureId = (string)args[1],
					StartedAtUtc = (DateTime)args[2],
					EndedAtUtc = (DateTime?)args[3],
					FrameCount = (int)args[4],
					DroppedFrames = (int)args[5],
					SessionRateHz = (int)args[6],
					BoxRateHz = (double)args[7],
					EveryNth = (int)args[8],
					Loose = (bool)args[9],
					PixelFormat = (string)args[10],
					ClockNote = (string)args[11],
					DecoderVersion = (string)args[12],
					CaptureBackend = (string)args[13],
					Zone = (string)args[14],
					WindowWidth = (int)args[15],
					WindowHeight = (int)args[16],
					Layout = (BoxLayout)args[17],
					CalibrationReport = (string)args[18]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => BoxCaptureManifestPropInit(options),
				ConstructorParameterMetadataInitializer = BoxCaptureManifestCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(BoxCaptureManifest).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = BoxCaptureManifestSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] BoxCaptureManifestPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[19];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).Version,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("Version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).CaptureId,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("CaptureId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<DateTime> propertyInfo3 = new JsonPropertyInfoValues<DateTime>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).StartedAtUtc,
			Setter = (object obj, DateTime value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StartedAtUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("StartedAtUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<DateTime?> propertyInfo4 = new JsonPropertyInfoValues<DateTime?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).EndedAtUtc,
			Setter = (object obj, DateTime? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EndedAtUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("EndedAtUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).FrameCount,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FrameCount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("FrameCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).DroppedFrames,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DroppedFrames",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("DroppedFrames", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).SessionRateHz,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SessionRateHz",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("SessionRateHz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double> propertyInfo8 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).BoxRateHz,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxRateHz",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("BoxRateHz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).EveryNth,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EveryNth",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("EveryNth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).Loose,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loose",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("Loose", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).PixelFormat,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PixelFormat",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("PixelFormat", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).ClockNote,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClockNote",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("ClockNote", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).DecoderVersion,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DecoderVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("DecoderVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).CaptureBackend,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureBackend",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("CaptureBackend", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).Zone,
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
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("Zone", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		array[14].IsGetNullable = false;
		array[14].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).WindowWidth,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WindowWidth",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("WindowWidth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).WindowHeight,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WindowHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("WindowHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<BoxLayout> propertyInfo18 = new JsonPropertyInfoValues<BoxLayout>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).Layout,
			Setter = (object obj, BoxLayout? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Layout",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("Layout", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(BoxLayout), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		array[17].IsGetNullable = false;
		array[17].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo19 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifest),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifest)obj).CalibrationReport,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CalibrationReport",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifest).GetProperty("CalibrationReport", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		array[18].IsGetNullable = false;
		array[18].IsSetNullable = false;
		return array;
	}

	private void BoxCaptureManifestSerializeHandler(Utf8JsonWriter writer, BoxCaptureManifest? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_version, value.Version);
		writer.WriteString(PropName_captureId, value.CaptureId);
		writer.WriteString(PropName_startedAtUtc, value.StartedAtUtc);
		writer.WritePropertyName(PropName_endedAtUtc);
		JsonSerializer.Serialize(writer, value.EndedAtUtc, NullableDateTime);
		writer.WriteNumber(PropName_frameCount, value.FrameCount);
		writer.WriteNumber(PropName_droppedFrames, value.DroppedFrames);
		writer.WriteNumber(PropName_sessionRateHz, value.SessionRateHz);
		writer.WriteNumber(PropName_boxRateHz, value.BoxRateHz);
		writer.WriteNumber(PropName_everyNth, value.EveryNth);
		writer.WriteBoolean(PropName_loose, value.Loose);
		writer.WriteString(PropName_pixelFormat, value.PixelFormat);
		writer.WriteString(PropName_clockNote, value.ClockNote);
		writer.WriteString(PropName_decoderVersion, value.DecoderVersion);
		writer.WriteString(PropName_captureBackend, value.CaptureBackend);
		writer.WriteString(PropName_zone, value.Zone);
		writer.WriteNumber(PropName_windowWidth, value.WindowWidth);
		writer.WriteNumber(PropName_windowHeight, value.WindowHeight);
		writer.WritePropertyName(PropName_layout);
		BoxLayoutSerializeHandler(writer, value.Layout);
		writer.WriteString(PropName_calibrationReport, value.CalibrationReport);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] BoxCaptureManifestCtorParamInit()
	{
		return new JsonParameterInfoValues[19]
		{
			new JsonParameterInfoValues
			{
				Name = "Version",
				ParameterType = typeof(int),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureId",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "StartedAtUtc",
				ParameterType = typeof(DateTime),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "EndedAtUtc",
				ParameterType = typeof(DateTime?),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "FrameCount",
				ParameterType = typeof(int),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DroppedFrames",
				ParameterType = typeof(int),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "SessionRateHz",
				ParameterType = typeof(int),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxRateHz",
				ParameterType = typeof(double),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "EveryNth",
				ParameterType = typeof(int),
				Position = 8,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Loose",
				ParameterType = typeof(bool),
				Position = 9,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "PixelFormat",
				ParameterType = typeof(string),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ClockNote",
				ParameterType = typeof(string),
				Position = 11,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DecoderVersion",
				ParameterType = typeof(string),
				Position = 12,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureBackend",
				ParameterType = typeof(string),
				Position = 13,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Zone",
				ParameterType = typeof(string),
				Position = 14,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "WindowWidth",
				ParameterType = typeof(int),
				Position = 15,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "WindowHeight",
				ParameterType = typeof(int),
				Position = 16,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Layout",
				ParameterType = typeof(BoxLayout),
				Position = 17,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CalibrationReport",
				ParameterType = typeof(string),
				Position = 18,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<BoxCaptureManifestDto> Create_BoxCaptureManifestDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<BoxCaptureManifestDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<BoxCaptureManifestDto> objectInfo = new JsonObjectInfoValues<BoxCaptureManifestDto>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new BoxCaptureManifestDto
				{
					Version = (int?)args[0],
					CaptureId = (string)args[1],
					StartedAtUtc = (DateTime?)args[2],
					EndedAtUtc = (DateTime?)args[3],
					FrameCount = (int?)args[4],
					DroppedFrames = (int?)args[5],
					SessionRateHz = (int?)args[6],
					BoxRateHz = (double?)args[7],
					EveryNth = (int?)args[8],
					Loose = (bool?)args[9],
					PixelFormat = (string)args[10],
					ClockNote = (string)args[11],
					DecoderVersion = (string)args[12],
					CaptureBackend = (string)args[13],
					Zone = (string)args[14],
					WindowWidth = (int?)args[15],
					WindowHeight = (int?)args[16],
					Layout = (BoxLayoutDto)args[17],
					CalibrationReport = (string)args[18]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => BoxCaptureManifestDtoPropInit(options),
				ConstructorParameterMetadataInitializer = BoxCaptureManifestDtoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = BoxCaptureManifestDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] BoxCaptureManifestDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[19];
		JsonPropertyInfoValues<int?> propertyInfo = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).Version,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("Version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).CaptureId,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("CaptureId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<DateTime?> propertyInfo3 = new JsonPropertyInfoValues<DateTime?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).StartedAtUtc,
			Setter = (object obj, DateTime? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StartedAtUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("StartedAtUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<DateTime?> propertyInfo4 = new JsonPropertyInfoValues<DateTime?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).EndedAtUtc,
			Setter = (object obj, DateTime? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EndedAtUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("EndedAtUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int?> propertyInfo5 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).FrameCount,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FrameCount",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("FrameCount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int?> propertyInfo6 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).DroppedFrames,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DroppedFrames",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("DroppedFrames", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int?> propertyInfo7 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).SessionRateHz,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SessionRateHz",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("SessionRateHz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double?> propertyInfo8 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).BoxRateHz,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxRateHz",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("BoxRateHz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int?> propertyInfo9 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).EveryNth,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EveryNth",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("EveryNth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool?> propertyInfo10 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).Loose,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loose",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("Loose", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).PixelFormat,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PixelFormat",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("PixelFormat", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).ClockNote,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClockNote",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("ClockNote", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).DecoderVersion,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DecoderVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("DecoderVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).CaptureBackend,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureBackend",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("CaptureBackend", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).Zone,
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
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("Zone", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<int?> propertyInfo16 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).WindowWidth,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WindowWidth",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("WindowWidth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int?> propertyInfo17 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).WindowHeight,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WindowHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("WindowHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<BoxLayoutDto> propertyInfo18 = new JsonPropertyInfoValues<BoxLayoutDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).Layout,
			Setter = (object obj, BoxLayoutDto? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Layout",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("Layout", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(BoxLayoutDto), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<string> propertyInfo19 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxCaptureManifestDto),
			Converter = null,
			Getter = (object obj) => ((BoxCaptureManifestDto)obj).CalibrationReport,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CalibrationReport",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxCaptureManifestDto).GetProperty("CalibrationReport", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		return array;
	}

	private void BoxCaptureManifestDtoSerializeHandler(Utf8JsonWriter writer, BoxCaptureManifestDto? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_version);
		JsonSerializer.Serialize(writer, value.Version, NullableInt32);
		writer.WriteString(PropName_captureId, value.CaptureId);
		writer.WritePropertyName(PropName_startedAtUtc);
		JsonSerializer.Serialize(writer, value.StartedAtUtc, NullableDateTime);
		writer.WritePropertyName(PropName_endedAtUtc);
		JsonSerializer.Serialize(writer, value.EndedAtUtc, NullableDateTime);
		writer.WritePropertyName(PropName_frameCount);
		JsonSerializer.Serialize(writer, value.FrameCount, NullableInt32);
		writer.WritePropertyName(PropName_droppedFrames);
		JsonSerializer.Serialize(writer, value.DroppedFrames, NullableInt32);
		writer.WritePropertyName(PropName_sessionRateHz);
		JsonSerializer.Serialize(writer, value.SessionRateHz, NullableInt32);
		writer.WritePropertyName(PropName_boxRateHz);
		JsonSerializer.Serialize(writer, value.BoxRateHz, NullableDouble);
		writer.WritePropertyName(PropName_everyNth);
		JsonSerializer.Serialize(writer, value.EveryNth, NullableInt32);
		writer.WritePropertyName(PropName_loose);
		JsonSerializer.Serialize(writer, value.Loose, NullableBoolean);
		writer.WriteString(PropName_pixelFormat, value.PixelFormat);
		writer.WriteString(PropName_clockNote, value.ClockNote);
		writer.WriteString(PropName_decoderVersion, value.DecoderVersion);
		writer.WriteString(PropName_captureBackend, value.CaptureBackend);
		writer.WriteString(PropName_zone, value.Zone);
		writer.WritePropertyName(PropName_windowWidth);
		JsonSerializer.Serialize(writer, value.WindowWidth, NullableInt32);
		writer.WritePropertyName(PropName_windowHeight);
		JsonSerializer.Serialize(writer, value.WindowHeight, NullableInt32);
		writer.WritePropertyName(PropName_layout);
		BoxLayoutDtoSerializeHandler(writer, value.Layout);
		writer.WriteString(PropName_calibrationReport, value.CalibrationReport);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] BoxCaptureManifestDtoCtorParamInit()
	{
		return new JsonParameterInfoValues[19]
		{
			new JsonParameterInfoValues
			{
				Name = "Version",
				ParameterType = typeof(int?),
				Position = 0,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureId",
				ParameterType = typeof(string),
				Position = 1,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "StartedAtUtc",
				ParameterType = typeof(DateTime?),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "EndedAtUtc",
				ParameterType = typeof(DateTime?),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "FrameCount",
				ParameterType = typeof(int?),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DroppedFrames",
				ParameterType = typeof(int?),
				Position = 5,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "SessionRateHz",
				ParameterType = typeof(int?),
				Position = 6,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxRateHz",
				ParameterType = typeof(double?),
				Position = 7,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "EveryNth",
				ParameterType = typeof(int?),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Loose",
				ParameterType = typeof(bool?),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "PixelFormat",
				ParameterType = typeof(string),
				Position = 10,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ClockNote",
				ParameterType = typeof(string),
				Position = 11,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DecoderVersion",
				ParameterType = typeof(string),
				Position = 12,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureBackend",
				ParameterType = typeof(string),
				Position = 13,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Zone",
				ParameterType = typeof(string),
				Position = 14,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "WindowWidth",
				ParameterType = typeof(int?),
				Position = 15,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "WindowHeight",
				ParameterType = typeof(int?),
				Position = 16,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Layout",
				ParameterType = typeof(BoxLayoutDto),
				Position = 17,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CalibrationReport",
				ParameterType = typeof(string),
				Position = 18,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<BoxLayout> Create_BoxLayout(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<BoxLayout> jsonTypeInfo))
		{
			JsonObjectInfoValues<BoxLayout> objectInfo = new JsonObjectInfoValues<BoxLayout>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new BoxLayout
				{
					OffsetX = (int)args[0],
					OffsetY = (int)args[1],
					Width = (int)args[2],
					Height = (int)args[3],
					Scale = (double)args[4],
					CharPitch = (double)args[5],
					OrientationY = (int)args[6],
					LocalY = (int)args[7],
					GlobalY = (int)args[8],
					LineHeight = (int)args[9],
					LinePitch = (double)args[10],
					FirstLineY = (int)args[11],
					OrientationX0 = (double)args[12],
					LocalX0 = (double)args[13],
					GlobalX0 = (double)args[14],
					OrientationBaseline = (int)args[15],
					LocalBaseline = (int)args[16],
					GlobalBaseline = (int)args[17],
					GlobalRefine = (double)args[18],
					LocalRefine = (double)args[19],
					OrientationRefine = (double)args[20],
					RefineStep = (double)args[21]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => BoxLayoutPropInit(options),
				ConstructorParameterMetadataInitializer = BoxLayoutCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(BoxLayout).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = BoxLayoutSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] BoxLayoutPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[22];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).OffsetX,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OffsetX",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("OffsetX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).OffsetY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OffsetY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("OffsetY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).Width,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Width",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("Width", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).Height,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Height",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("Height", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double> propertyInfo5 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).Scale,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Scale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("Scale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double> propertyInfo6 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).CharPitch,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CharPitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("CharPitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).OrientationY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("OrientationY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).LocalY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("LocalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).GlobalY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("GlobalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).LineHeight,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LineHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("LineHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<double> propertyInfo11 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).LinePitch,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LinePitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("LinePitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).FirstLineY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FirstLineY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("FirstLineY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<double> propertyInfo13 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).OrientationX0,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationX0",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("OrientationX0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<double> propertyInfo14 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).LocalX0,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalX0",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("LocalX0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<double> propertyInfo15 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).GlobalX0,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalX0",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("GlobalX0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).OrientationBaseline,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("OrientationBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).LocalBaseline,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("LocalBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<int> propertyInfo18 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).GlobalBaseline,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("GlobalBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<double> propertyInfo19 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).GlobalRefine,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalRefine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("GlobalRefine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<double> propertyInfo20 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).LocalRefine,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalRefine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("LocalRefine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<double> propertyInfo21 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).OrientationRefine,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationRefine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("OrientationRefine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<double> propertyInfo22 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayout),
			Converter = null,
			Getter = (object obj) => ((BoxLayout)obj).RefineStep,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RefineStep",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayout).GetProperty("RefineStep", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		return array;
	}

	private void BoxLayoutSerializeHandler(Utf8JsonWriter writer, BoxLayout? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_offsetX, value.OffsetX);
		writer.WriteNumber(PropName_offsetY, value.OffsetY);
		writer.WriteNumber(PropName_width, value.Width);
		writer.WriteNumber(PropName_height, value.Height);
		writer.WriteNumber(PropName_scale, value.Scale);
		writer.WriteNumber(PropName_charPitch, value.CharPitch);
		writer.WriteNumber(PropName_orientationY, value.OrientationY);
		writer.WriteNumber(PropName_localY, value.LocalY);
		writer.WriteNumber(PropName_globalY, value.GlobalY);
		writer.WriteNumber(PropName_lineHeight, value.LineHeight);
		writer.WriteNumber(PropName_linePitch, value.LinePitch);
		writer.WriteNumber(PropName_firstLineY, value.FirstLineY);
		writer.WriteNumber(PropName_orientationX0, value.OrientationX0);
		writer.WriteNumber(PropName_localX0, value.LocalX0);
		writer.WriteNumber(PropName_globalX0, value.GlobalX0);
		writer.WriteNumber(PropName_orientationBaseline, value.OrientationBaseline);
		writer.WriteNumber(PropName_localBaseline, value.LocalBaseline);
		writer.WriteNumber(PropName_globalBaseline, value.GlobalBaseline);
		writer.WriteNumber(PropName_globalRefine, value.GlobalRefine);
		writer.WriteNumber(PropName_localRefine, value.LocalRefine);
		writer.WriteNumber(PropName_orientationRefine, value.OrientationRefine);
		writer.WriteNumber(PropName_refineStep, value.RefineStep);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] BoxLayoutCtorParamInit()
	{
		return new JsonParameterInfoValues[22]
		{
			new JsonParameterInfoValues
			{
				Name = "OffsetX",
				ParameterType = typeof(int),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OffsetY",
				ParameterType = typeof(int),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Width",
				ParameterType = typeof(int),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Height",
				ParameterType = typeof(int),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Scale",
				ParameterType = typeof(double),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CharPitch",
				ParameterType = typeof(double),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationY",
				ParameterType = typeof(int),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalY",
				ParameterType = typeof(int),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalY",
				ParameterType = typeof(int),
				Position = 8,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LineHeight",
				ParameterType = typeof(int),
				Position = 9,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LinePitch",
				ParameterType = typeof(double),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "FirstLineY",
				ParameterType = typeof(int),
				Position = 11,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationX0",
				ParameterType = typeof(double),
				Position = 12,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalX0",
				ParameterType = typeof(double),
				Position = 13,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalX0",
				ParameterType = typeof(double),
				Position = 14,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationBaseline",
				ParameterType = typeof(int),
				Position = 15,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalBaseline",
				ParameterType = typeof(int),
				Position = 16,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalBaseline",
				ParameterType = typeof(int),
				Position = 17,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalRefine",
				ParameterType = typeof(double),
				Position = 18,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalRefine",
				ParameterType = typeof(double),
				Position = 19,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationRefine",
				ParameterType = typeof(double),
				Position = 20,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RefineStep",
				ParameterType = typeof(double),
				Position = 21,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<BoxLayoutDto> Create_BoxLayoutDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<BoxLayoutDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<BoxLayoutDto> objectInfo = new JsonObjectInfoValues<BoxLayoutDto>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new BoxLayoutDto
				{
					OffsetX = (int?)args[0],
					OffsetY = (int?)args[1],
					Width = (int?)args[2],
					Height = (int?)args[3],
					Scale = (double?)args[4],
					CharPitch = (double?)args[5],
					OrientationY = (int?)args[6],
					LocalY = (int?)args[7],
					GlobalY = (int?)args[8],
					LineHeight = (int?)args[9],
					LinePitch = (double?)args[10],
					FirstLineY = (int?)args[11],
					OrientationX0 = (double?)args[12],
					LocalX0 = (double?)args[13],
					GlobalX0 = (double?)args[14],
					OrientationBaseline = (int?)args[15],
					LocalBaseline = (int?)args[16],
					GlobalBaseline = (int?)args[17],
					GlobalRefine = (double?)args[18],
					LocalRefine = (double?)args[19],
					OrientationRefine = (double?)args[20],
					RefineStep = (double?)args[21]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => BoxLayoutDtoPropInit(options),
				ConstructorParameterMetadataInitializer = BoxLayoutDtoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(BoxLayoutDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = BoxLayoutDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] BoxLayoutDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[22];
		JsonPropertyInfoValues<int?> propertyInfo = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).OffsetX,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OffsetX",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("OffsetX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).OffsetY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OffsetY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("OffsetY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int?> propertyInfo3 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).Width,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Width",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("Width", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int?> propertyInfo4 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).Height,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Height",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("Height", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double?> propertyInfo5 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).Scale,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Scale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("Scale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double?> propertyInfo6 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).CharPitch,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CharPitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("CharPitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int?> propertyInfo7 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).OrientationY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("OrientationY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int?> propertyInfo8 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).LocalY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("LocalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int?> propertyInfo9 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).GlobalY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("GlobalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int?> propertyInfo10 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).LineHeight,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LineHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("LineHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<double?> propertyInfo11 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).LinePitch,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LinePitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("LinePitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int?> propertyInfo12 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).FirstLineY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FirstLineY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("FirstLineY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<double?> propertyInfo13 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).OrientationX0,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationX0",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("OrientationX0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<double?> propertyInfo14 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).LocalX0,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalX0",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("LocalX0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<double?> propertyInfo15 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).GlobalX0,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalX0",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("GlobalX0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<int?> propertyInfo16 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).OrientationBaseline,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("OrientationBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int?> propertyInfo17 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).LocalBaseline,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("LocalBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<int?> propertyInfo18 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).GlobalBaseline,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("GlobalBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<double?> propertyInfo19 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).GlobalRefine,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GlobalRefine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("GlobalRefine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<double?> propertyInfo20 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).LocalRefine,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LocalRefine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("LocalRefine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<double?> propertyInfo21 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).OrientationRefine,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OrientationRefine",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("OrientationRefine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<double?> propertyInfo22 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BoxLayoutDto),
			Converter = null,
			Getter = (object obj) => ((BoxLayoutDto)obj).RefineStep,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RefineStep",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BoxLayoutDto).GetProperty("RefineStep", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		return array;
	}

	private void BoxLayoutDtoSerializeHandler(Utf8JsonWriter writer, BoxLayoutDto? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_offsetX);
		JsonSerializer.Serialize(writer, value.OffsetX, NullableInt32);
		writer.WritePropertyName(PropName_offsetY);
		JsonSerializer.Serialize(writer, value.OffsetY, NullableInt32);
		writer.WritePropertyName(PropName_width);
		JsonSerializer.Serialize(writer, value.Width, NullableInt32);
		writer.WritePropertyName(PropName_height);
		JsonSerializer.Serialize(writer, value.Height, NullableInt32);
		writer.WritePropertyName(PropName_scale);
		JsonSerializer.Serialize(writer, value.Scale, NullableDouble);
		writer.WritePropertyName(PropName_charPitch);
		JsonSerializer.Serialize(writer, value.CharPitch, NullableDouble);
		writer.WritePropertyName(PropName_orientationY);
		JsonSerializer.Serialize(writer, value.OrientationY, NullableInt32);
		writer.WritePropertyName(PropName_localY);
		JsonSerializer.Serialize(writer, value.LocalY, NullableInt32);
		writer.WritePropertyName(PropName_globalY);
		JsonSerializer.Serialize(writer, value.GlobalY, NullableInt32);
		writer.WritePropertyName(PropName_lineHeight);
		JsonSerializer.Serialize(writer, value.LineHeight, NullableInt32);
		writer.WritePropertyName(PropName_linePitch);
		JsonSerializer.Serialize(writer, value.LinePitch, NullableDouble);
		writer.WritePropertyName(PropName_firstLineY);
		JsonSerializer.Serialize(writer, value.FirstLineY, NullableInt32);
		writer.WritePropertyName(PropName_orientationX0);
		JsonSerializer.Serialize(writer, value.OrientationX0, NullableDouble);
		writer.WritePropertyName(PropName_localX0);
		JsonSerializer.Serialize(writer, value.LocalX0, NullableDouble);
		writer.WritePropertyName(PropName_globalX0);
		JsonSerializer.Serialize(writer, value.GlobalX0, NullableDouble);
		writer.WritePropertyName(PropName_orientationBaseline);
		JsonSerializer.Serialize(writer, value.OrientationBaseline, NullableInt32);
		writer.WritePropertyName(PropName_localBaseline);
		JsonSerializer.Serialize(writer, value.LocalBaseline, NullableInt32);
		writer.WritePropertyName(PropName_globalBaseline);
		JsonSerializer.Serialize(writer, value.GlobalBaseline, NullableInt32);
		writer.WritePropertyName(PropName_globalRefine);
		JsonSerializer.Serialize(writer, value.GlobalRefine, NullableDouble);
		writer.WritePropertyName(PropName_localRefine);
		JsonSerializer.Serialize(writer, value.LocalRefine, NullableDouble);
		writer.WritePropertyName(PropName_orientationRefine);
		JsonSerializer.Serialize(writer, value.OrientationRefine, NullableDouble);
		writer.WritePropertyName(PropName_refineStep);
		JsonSerializer.Serialize(writer, value.RefineStep, NullableDouble);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] BoxLayoutDtoCtorParamInit()
	{
		return new JsonParameterInfoValues[22]
		{
			new JsonParameterInfoValues
			{
				Name = "OffsetX",
				ParameterType = typeof(int?),
				Position = 0,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OffsetY",
				ParameterType = typeof(int?),
				Position = 1,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Width",
				ParameterType = typeof(int?),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Height",
				ParameterType = typeof(int?),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Scale",
				ParameterType = typeof(double?),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CharPitch",
				ParameterType = typeof(double?),
				Position = 5,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationY",
				ParameterType = typeof(int?),
				Position = 6,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalY",
				ParameterType = typeof(int?),
				Position = 7,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalY",
				ParameterType = typeof(int?),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LineHeight",
				ParameterType = typeof(int?),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LinePitch",
				ParameterType = typeof(double?),
				Position = 10,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "FirstLineY",
				ParameterType = typeof(int?),
				Position = 11,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationX0",
				ParameterType = typeof(double?),
				Position = 12,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalX0",
				ParameterType = typeof(double?),
				Position = 13,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalX0",
				ParameterType = typeof(double?),
				Position = 14,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationBaseline",
				ParameterType = typeof(int?),
				Position = 15,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalBaseline",
				ParameterType = typeof(int?),
				Position = 16,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalBaseline",
				ParameterType = typeof(int?),
				Position = 17,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "GlobalRefine",
				ParameterType = typeof(double?),
				Position = 18,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LocalRefine",
				ParameterType = typeof(double?),
				Position = 19,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OrientationRefine",
				ParameterType = typeof(double?),
				Position = 20,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RefineStep",
				ParameterType = typeof(double?),
				Position = 21,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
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

	public BoxManifestJsonContext(JsonSerializerOptions options)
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
		if (type == typeof(BoxCaptureManifest))
		{
			return Create_BoxCaptureManifest(options);
		}
		if (type == typeof(BoxCaptureManifestDto))
		{
			return Create_BoxCaptureManifestDto(options);
		}
		if (type == typeof(BoxLayout))
		{
			return Create_BoxLayout(options);
		}
		if (type == typeof(BoxLayoutDto))
		{
			return Create_BoxLayoutDto(options);
		}
		if (type == typeof(DateTime))
		{
			return Create_DateTime(options);
		}
		if (type == typeof(DateTime?))
		{
			return Create_NullableDateTime(options);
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
		return null;
	}
}
