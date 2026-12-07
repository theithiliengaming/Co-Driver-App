using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Uplink.Capture;
using Uplink.ViewHost;

namespace Uplink.Panel;

[JsonSerializable(typeof(PanelSettings))]
[JsonSerializable(typeof(PanelSettingsDto))]
[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class PanelSettingsJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<CaptureMethod>? _CaptureMethod;

	private JsonTypeInfo<CaptureMethod?>? _NullableCaptureMethod;

	private JsonTypeInfo<PanelMode>? _PanelMode;

	private JsonTypeInfo<PanelSettings>? _PanelSettings;

	private JsonTypeInfo<PanelSettingsDto>? _PanelSettingsDto;

	private JsonTypeInfo<PanelView>? _PanelView;

	private JsonTypeInfo<PanelView?>? _NullablePanelView;

	private JsonTypeInfo<LabelMode>? _LabelMode;

	private JsonTypeInfo<LabelMode?>? _NullableLabelMode;

	private JsonTypeInfo<int?>? _NullableInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_view = JsonEncodedText.Encode("view");

	private static readonly JsonEncodedText PropName_captureMethod = JsonEncodedText.Encode("captureMethod");

	private static readonly JsonEncodedText PropName_navOverlayVisible = JsonEncodedText.Encode("navOverlayVisible");

	private static readonly JsonEncodedText PropName_navOverlayOpacity = JsonEncodedText.Encode("navOverlayOpacity");

	private static readonly JsonEncodedText PropName_navOverlayKeepsUp = JsonEncodedText.Encode("navOverlayKeepsUp");

	private static readonly JsonEncodedText PropName_navSurfaceDistance = JsonEncodedText.Encode("navSurfaceDistance");

	private static readonly JsonEncodedText PropName_navigationMap = JsonEncodedText.Encode("navigationMap");

	private static readonly JsonEncodedText PropName_raceCountdownSeconds = JsonEncodedText.Encode("raceCountdownSeconds");

	private static readonly JsonEncodedText PropName_raceFinish = JsonEncodedText.Encode("raceFinish");

	private static readonly JsonEncodedText PropName_raceTones = JsonEncodedText.Encode("raceTones");

	private static readonly JsonEncodedText PropName_mode = JsonEncodedText.Encode("mode");

	private static readonly JsonEncodedText PropName_remoteRecordsLocally = JsonEncodedText.Encode("remoteRecordsLocally");

	private static readonly JsonEncodedText PropName_trackingHz = JsonEncodedText.Encode("trackingHz");

	private static readonly JsonEncodedText PropName_runsRoot = JsonEncodedText.Encode("runsRoot");

	private static readonly JsonEncodedText PropName_objectContainersCsvPath = JsonEncodedText.Encode("objectContainersCsvPath");

	private static readonly JsonEncodedText PropName_hudVisible = JsonEncodedText.Encode("hudVisible");

	private static readonly JsonEncodedText PropName_hudOpacity = JsonEncodedText.Encode("hudOpacity");

	private static readonly JsonEncodedText PropName_hudClickThrough = JsonEncodedText.Encode("hudClickThrough");

	private static readonly JsonEncodedText PropName_hudX = JsonEncodedText.Encode("hudX");

	private static readonly JsonEncodedText PropName_hudY = JsonEncodedText.Encode("hudY");

	private static readonly JsonEncodedText PropName_mainWindowPlacement = JsonEncodedText.Encode("mainWindowPlacement");

	private static readonly JsonEncodedText PropName_pointsWindowPlacement = JsonEncodedText.Encode("pointsWindowPlacement");

	private static readonly JsonEncodedText PropName_captureAreaWindowPlacement = JsonEncodedText.Encode("captureAreaWindowPlacement");

	private static readonly JsonEncodedText PropName_helpWindowPlacement = JsonEncodedText.Encode("helpWindowPlacement");

	private static readonly JsonEncodedText PropName_corePairing = JsonEncodedText.Encode("corePairing");

	private static readonly JsonEncodedText PropName_coreFingerprint = JsonEncodedText.Encode("coreFingerprint");

	private static readonly JsonEncodedText PropName_coreHost = JsonEncodedText.Encode("coreHost");

	private static readonly JsonEncodedText PropName_corePort = JsonEncodedText.Encode("corePort");

	private static readonly JsonEncodedText PropName_offerRuns = JsonEncodedText.Encode("offerRuns");

	private static readonly JsonEncodedText PropName_keepMissDecodes = JsonEncodedText.Encode("keepMissDecodes");

	private static readonly JsonEncodedText PropName_captureOffsetX = JsonEncodedText.Encode("captureOffsetX");

	private static readonly JsonEncodedText PropName_captureOffsetY = JsonEncodedText.Encode("captureOffsetY");

	private static readonly JsonEncodedText PropName_captureWidth = JsonEncodedText.Encode("captureWidth");

	private static readonly JsonEncodedText PropName_captureHeight = JsonEncodedText.Encode("captureHeight");

	private static readonly JsonEncodedText PropName_captureOrientationY = JsonEncodedText.Encode("captureOrientationY");

	private static readonly JsonEncodedText PropName_captureLocalY = JsonEncodedText.Encode("captureLocalY");

	private static readonly JsonEncodedText PropName_captureGlobalY = JsonEncodedText.Encode("captureGlobalY");

	private static readonly JsonEncodedText PropName_captureLineHeight = JsonEncodedText.Encode("captureLineHeight");

	private static readonly JsonEncodedText PropName_captureScale = JsonEncodedText.Encode("captureScale");

	private static readonly JsonEncodedText PropName_captureCharPitch = JsonEncodedText.Encode("captureCharPitch");

	private static readonly JsonEncodedText PropName_captureBaseline = JsonEncodedText.Encode("captureBaseline");

	private static readonly JsonEncodedText PropName_captureHudFoundOn = JsonEncodedText.Encode("captureHudFoundOn");

	private static readonly JsonEncodedText PropName_boxesRoot = JsonEncodedText.Encode("boxesRoot");

	private static readonly JsonEncodedText PropName_boxCaptureFps = JsonEncodedText.Encode("boxCaptureFps");

	private static readonly JsonEncodedText PropName_boxCaptureLoose = JsonEncodedText.Encode("boxCaptureLoose");

	private static readonly JsonEncodedText PropName_boxPlayRecalibrate = JsonEncodedText.Encode("boxPlayRecalibrate");

	private static readonly JsonEncodedText PropName_boxPlayLoop = JsonEncodedText.Encode("boxPlayLoop");

	private static readonly JsonEncodedText PropName_lastBoxCapture = JsonEncodedText.Encode("lastBoxCapture");

	private static readonly JsonEncodedText PropName_startStopHotkey = JsonEncodedText.Encode("startStopHotkey");

	private static readonly JsonEncodedText PropName_startStopModifiers = JsonEncodedText.Encode("startStopModifiers");

	private static readonly JsonEncodedText PropName_ocrHotkey = JsonEncodedText.Encode("ocrHotkey");

	private static readonly JsonEncodedText PropName_ocrModifiers = JsonEncodedText.Encode("ocrModifiers");

	private static readonly JsonEncodedText PropName_hudToggleHotkey = JsonEncodedText.Encode("hudToggleHotkey");

	private static readonly JsonEncodedText PropName_hudToggleModifiers = JsonEncodedText.Encode("hudToggleModifiers");

	private static readonly JsonEncodedText PropName_markHotkey = JsonEncodedText.Encode("markHotkey");

	private static readonly JsonEncodedText PropName_markModifiers = JsonEncodedText.Encode("markModifiers");

	private static readonly JsonEncodedText PropName_readyHotkey = JsonEncodedText.Encode("readyHotkey");

	private static readonly JsonEncodedText PropName_readyModifiers = JsonEncodedText.Encode("readyModifiers");

	private static readonly JsonEncodedText PropName_answerHotkey = JsonEncodedText.Encode("answerHotkey");

	private static readonly JsonEncodedText PropName_answerModifiers = JsonEncodedText.Encode("answerModifiers");

	private static readonly JsonEncodedText PropName_attackHotkey = JsonEncodedText.Encode("attackHotkey");

	private static readonly JsonEncodedText PropName_attackModifiers = JsonEncodedText.Encode("attackModifiers");

	private static readonly JsonEncodedText PropName_radarHotkey = JsonEncodedText.Encode("radarHotkey");

	private static readonly JsonEncodedText PropName_radarModifiers = JsonEncodedText.Encode("radarModifiers");

	private static readonly JsonEncodedText PropName_hudScale = JsonEncodedText.Encode("hudScale");

	private static readonly JsonEncodedText PropName_hudShowsPosition = JsonEncodedText.Encode("hudShowsPosition");

	private static readonly JsonEncodedText PropName_hudShowsKeys = JsonEncodedText.Encode("hudShowsKeys");

	private static readonly JsonEncodedText PropName_homeHost = JsonEncodedText.Encode("homeHost");

	private static readonly JsonEncodedText PropName_homePort = JsonEncodedText.Encode("homePort");

	private static readonly JsonEncodedText PropName_homeFingerprint = JsonEncodedText.Encode("homeFingerprint");

	private static readonly JsonEncodedText PropName_viewTrails = JsonEncodedText.Encode("viewTrails");

	private static readonly JsonEncodedText PropName_viewTrace = JsonEncodedText.Encode("viewTrace");

	private static readonly JsonEncodedText PropName_viewTraceSeconds = JsonEncodedText.Encode("viewTraceSeconds");

	private static readonly JsonEncodedText PropName_viewLabels = JsonEncodedText.Encode("viewLabels");

	private static readonly JsonEncodedText PropName_viewMap = JsonEncodedText.Encode("viewMap");

	private static readonly JsonEncodedText PropName_viewGlobal = JsonEncodedText.Encode("viewGlobal");

	private static readonly JsonEncodedText PropName_viewSkipMisdecoded = JsonEncodedText.Encode("viewSkipMisdecoded");

	private static readonly JsonEncodedText PropName_x = JsonEncodedText.Encode("x");

	private static readonly JsonEncodedText PropName_y = JsonEncodedText.Encode("y");

	private static readonly JsonEncodedText PropName_width = JsonEncodedText.Encode("width");

	private static readonly JsonEncodedText PropName_height = JsonEncodedText.Encode("height");

	private static readonly JsonEncodedText PropName_maximized = JsonEncodedText.Encode("maximized");

	public JsonTypeInfo<bool?> NullableBoolean => _NullableBoolean ?? (_NullableBoolean = (JsonTypeInfo<bool?>)Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<CaptureMethod> CaptureMethod => _CaptureMethod ?? (_CaptureMethod = (JsonTypeInfo<CaptureMethod>)Options.GetTypeInfo(typeof(CaptureMethod)));

	public JsonTypeInfo<CaptureMethod?> NullableCaptureMethod => _NullableCaptureMethod ?? (_NullableCaptureMethod = (JsonTypeInfo<CaptureMethod?>)Options.GetTypeInfo(typeof(CaptureMethod?)));

	public JsonTypeInfo<PanelMode> PanelMode => _PanelMode ?? (_PanelMode = (JsonTypeInfo<PanelMode>)Options.GetTypeInfo(typeof(PanelMode)));

	public JsonTypeInfo<PanelSettings> PanelSettings => _PanelSettings ?? (_PanelSettings = (JsonTypeInfo<PanelSettings>)Options.GetTypeInfo(typeof(PanelSettings)));

	public JsonTypeInfo<PanelSettingsDto> PanelSettingsDto => _PanelSettingsDto ?? (_PanelSettingsDto = (JsonTypeInfo<PanelSettingsDto>)Options.GetTypeInfo(typeof(PanelSettingsDto)));

	public JsonTypeInfo<PanelView> PanelView => _PanelView ?? (_PanelView = (JsonTypeInfo<PanelView>)Options.GetTypeInfo(typeof(PanelView)));

	public JsonTypeInfo<PanelView?> NullablePanelView => _NullablePanelView ?? (_NullablePanelView = (JsonTypeInfo<PanelView?>)Options.GetTypeInfo(typeof(PanelView?)));

	public JsonTypeInfo<LabelMode> LabelMode => _LabelMode ?? (_LabelMode = (JsonTypeInfo<LabelMode>)Options.GetTypeInfo(typeof(LabelMode)));

	public JsonTypeInfo<LabelMode?> NullableLabelMode => _NullableLabelMode ?? (_NullableLabelMode = (JsonTypeInfo<LabelMode?>)Options.GetTypeInfo(typeof(LabelMode?)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public static PanelSettingsJsonContext Default { get; } = new PanelSettingsJsonContext(new JsonSerializerOptions(s_defaultOptions));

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

	private JsonTypeInfo<CaptureMethod> Create_CaptureMethod(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<CaptureMethod> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(CaptureMethod), new JsonStringEnumConverter<CaptureMethod>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<CaptureMethod>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<CaptureMethod?> Create_NullableCaptureMethod(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<CaptureMethod?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<CaptureMethod>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<CaptureMethod?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<PanelMode> Create_PanelMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PanelMode> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(PanelMode), new JsonStringEnumConverter<PanelMode>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PanelMode>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<PanelSettings> Create_PanelSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PanelSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<PanelSettings> objectInfo = new JsonObjectInfoValues<PanelSettings>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new PanelSettings
				{
					View = (PanelView)args[0],
					CaptureMethod = (CaptureMethod)args[1],
					NavOverlayVisible = (bool)args[2],
					NavOverlayOpacity = (double)args[3],
					NavOverlayKeepsUp = (bool)args[4],
					NavSurfaceDistance = (bool)args[5],
					NavigationMap = (string)args[6],
					RaceCountdownSeconds = (int)args[7],
					RaceFinish = (string)args[8],
					RaceTones = (bool)args[9],
					Mode = (PanelMode)args[10],
					RemoteRecordsLocally = (bool)args[11],
					TrackingHz = (int)args[12],
					RunsRoot = (string)args[13],
					ObjectContainersCsvPath = (string)args[14],
					HudVisible = (bool)args[15],
					HudOpacity = (double)args[16],
					HudClickThrough = (bool)args[17],
					HudX = (double)args[18],
					HudY = (double)args[19],
					MainWindowPlacement = (WindowPlacement)args[20],
					PointsWindowPlacement = (WindowPlacement)args[21],
					CaptureAreaWindowPlacement = (WindowPlacement)args[22],
					HelpWindowPlacement = (WindowPlacement)args[23],
					CorePairing = (string)args[24],
					CoreFingerprint = (string)args[25],
					CoreHost = (string)args[26],
					CorePort = (int)args[27],
					OfferRuns = (bool)args[28],
					KeepMissDecodes = (bool)args[29],
					CaptureOffsetX = (int)args[30],
					CaptureOffsetY = (int)args[31],
					CaptureWidth = (int)args[32],
					CaptureHeight = (int)args[33],
					CaptureOrientationY = (int)args[34],
					CaptureLocalY = (int)args[35],
					CaptureGlobalY = (int)args[36],
					CaptureLineHeight = (int)args[37],
					CaptureScale = (double)args[38],
					CaptureCharPitch = (double)args[39],
					CaptureBaseline = (int)args[40],
					CaptureHudFoundOn = (string)args[41],
					BoxesRoot = (string)args[42],
					BoxCaptureFps = (double)args[43],
					BoxCaptureLoose = (bool)args[44],
					BoxPlayRecalibrate = (bool)args[45],
					BoxPlayLoop = (bool)args[46],
					LastBoxCapture = (string)args[47],
					StartStopHotkey = (string)args[48],
					StartStopModifiers = (string)args[49],
					OcrHotkey = (string)args[50],
					OcrModifiers = (string)args[51],
					HudToggleHotkey = (string)args[52],
					HudToggleModifiers = (string)args[53],
					MarkHotkey = (string)args[54],
					MarkModifiers = (string)args[55],
					ReadyHotkey = (string)args[56],
					ReadyModifiers = (string)args[57],
					AnswerHotkey = (string)args[58],
					AnswerModifiers = (string)args[59],
					AttackHotkey = (string)args[60],
					AttackModifiers = (string)args[61],
					RadarHotkey = (string)args[62],
					RadarModifiers = (string)args[63],
					HudScale = (double)args[64],
					HudShowsPosition = (bool)args[65],
					HudShowsKeys = (bool)args[66],
					HomeHost = (string)args[67],
					HomePort = (int)args[68],
					HomeFingerprint = (string)args[69],
					ViewTrails = (bool)args[70],
					ViewTrace = (bool)args[71],
					ViewTraceSeconds = (double)args[72],
					ViewLabels = (LabelMode)args[73],
					ViewMap = (bool)args[74],
					ViewGlobal = (bool)args[75],
					ViewSkipMisdecoded = (bool)args[76]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => PanelSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = PanelSettingsCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(PanelSettings).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = PanelSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PanelSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[77];
		JsonPropertyInfoValues<PanelView> propertyInfo = new JsonPropertyInfoValues<PanelView>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).View,
			Setter = (object obj, PanelView value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "View",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("View", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(PanelView), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<CaptureMethod> propertyInfo2 = new JsonPropertyInfoValues<CaptureMethod>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureMethod,
			Setter = (object obj, CaptureMethod value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureMethod",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureMethod", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(CaptureMethod), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).NavOverlayVisible,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavOverlayVisible",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("NavOverlayVisible", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double> propertyInfo4 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).NavOverlayOpacity,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavOverlayOpacity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("NavOverlayOpacity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).NavOverlayKeepsUp,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavOverlayKeepsUp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("NavOverlayKeepsUp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).NavSurfaceDistance,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavSurfaceDistance",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("NavSurfaceDistance", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).NavigationMap,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavigationMap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("NavigationMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).RaceCountdownSeconds,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RaceCountdownSeconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("RaceCountdownSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).RaceFinish,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RaceFinish",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("RaceFinish", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).RaceTones,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RaceTones",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("RaceTones", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<PanelMode> propertyInfo11 = new JsonPropertyInfoValues<PanelMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).Mode,
			Setter = (object obj, PanelMode value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Mode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("Mode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(PanelMode), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<bool> propertyInfo12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).RemoteRecordsLocally,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RemoteRecordsLocally",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("RemoteRecordsLocally", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).TrackingHz,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TrackingHz",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("TrackingHz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).RunsRoot,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RunsRoot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("RunsRoot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ObjectContainersCsvPath,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ObjectContainersCsvPath",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ObjectContainersCsvPath", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		array[14].IsGetNullable = false;
		array[14].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo16 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudVisible,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudVisible",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudVisible", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<double> propertyInfo17 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudOpacity,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudOpacity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudOpacity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<bool> propertyInfo18 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudClickThrough,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudClickThrough",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudClickThrough", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<double> propertyInfo19 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudX,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudX",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<double> propertyInfo20 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudY,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo21 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).MainWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MainWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("MainWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo22 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).PointsWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PointsWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("PointsWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo23 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureAreaWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureAreaWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureAreaWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo24 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HelpWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HelpWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HelpWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<string> propertyInfo25 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CorePairing,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CorePairing",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CorePairing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		array[24].IsGetNullable = false;
		array[24].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo26 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CoreFingerprint,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CoreFingerprint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CoreFingerprint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		array[25].IsGetNullable = false;
		array[25].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo27 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CoreHost,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CoreHost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CoreHost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		array[26].IsGetNullable = false;
		array[26].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo28 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CorePort,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CorePort",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CorePort", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<bool> propertyInfo29 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).OfferRuns,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OfferRuns",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("OfferRuns", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		JsonPropertyInfoValues<bool> propertyInfo30 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).KeepMissDecodes,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeepMissDecodes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("KeepMissDecodes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo30);
		JsonPropertyInfoValues<int> propertyInfo31 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureOffsetX,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureOffsetX",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureOffsetX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo31);
		JsonPropertyInfoValues<int> propertyInfo32 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureOffsetY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureOffsetY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureOffsetY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo32);
		JsonPropertyInfoValues<int> propertyInfo33 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureWidth,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureWidth",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureWidth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo33);
		JsonPropertyInfoValues<int> propertyInfo34 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureHeight,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo34);
		JsonPropertyInfoValues<int> propertyInfo35 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureOrientationY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureOrientationY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureOrientationY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo35);
		JsonPropertyInfoValues<int> propertyInfo36 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureLocalY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureLocalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureLocalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo36);
		JsonPropertyInfoValues<int> propertyInfo37 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureGlobalY,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureGlobalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureGlobalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo37);
		JsonPropertyInfoValues<int> propertyInfo38 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureLineHeight,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureLineHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureLineHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo38);
		JsonPropertyInfoValues<double> propertyInfo39 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureScale,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureScale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureScale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo39);
		JsonPropertyInfoValues<double> propertyInfo40 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureCharPitch,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureCharPitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureCharPitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo40);
		JsonPropertyInfoValues<int> propertyInfo41 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureBaseline,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo41);
		JsonPropertyInfoValues<string> propertyInfo42 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).CaptureHudFoundOn,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureHudFoundOn",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("CaptureHudFoundOn", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo42);
		array[41].IsGetNullable = false;
		array[41].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo43 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).BoxesRoot,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxesRoot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("BoxesRoot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo43);
		array[42].IsGetNullable = false;
		array[42].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo44 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).BoxCaptureFps,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxCaptureFps",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("BoxCaptureFps", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[43] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo44);
		JsonPropertyInfoValues<bool> propertyInfo45 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).BoxCaptureLoose,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxCaptureLoose",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("BoxCaptureLoose", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[44] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo45);
		JsonPropertyInfoValues<bool> propertyInfo46 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).BoxPlayRecalibrate,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxPlayRecalibrate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("BoxPlayRecalibrate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[45] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo46);
		JsonPropertyInfoValues<bool> propertyInfo47 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).BoxPlayLoop,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxPlayLoop",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("BoxPlayLoop", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[46] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo47);
		JsonPropertyInfoValues<string> propertyInfo48 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).LastBoxCapture,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastBoxCapture",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("LastBoxCapture", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[47] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo48);
		array[47].IsGetNullable = false;
		array[47].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo49 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).StartStopHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StartStopHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("StartStopHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[48] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo49);
		array[48].IsGetNullable = false;
		array[48].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo50 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).StartStopModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StartStopModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("StartStopModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[49] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo50);
		array[49].IsGetNullable = false;
		array[49].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo51 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).OcrHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OcrHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("OcrHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[50] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo51);
		array[50].IsGetNullable = false;
		array[50].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo52 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).OcrModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OcrModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("OcrModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[51] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo52);
		array[51].IsGetNullable = false;
		array[51].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo53 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudToggleHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudToggleHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudToggleHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[52] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo53);
		array[52].IsGetNullable = false;
		array[52].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo54 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudToggleModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudToggleModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudToggleModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[53] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo54);
		array[53].IsGetNullable = false;
		array[53].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo55 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).MarkHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MarkHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("MarkHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[54] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo55);
		array[54].IsGetNullable = false;
		array[54].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo56 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).MarkModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MarkModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("MarkModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[55] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo56);
		array[55].IsGetNullable = false;
		array[55].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo57 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ReadyHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReadyHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ReadyHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[56] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo57);
		array[56].IsGetNullable = false;
		array[56].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo58 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ReadyModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReadyModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ReadyModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[57] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo58);
		array[57].IsGetNullable = false;
		array[57].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo59 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).AnswerHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AnswerHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("AnswerHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[58] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo59);
		array[58].IsGetNullable = false;
		array[58].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo60 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).AnswerModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AnswerModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("AnswerModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[59] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo60);
		array[59].IsGetNullable = false;
		array[59].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo61 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).AttackHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AttackHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("AttackHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[60] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo61);
		array[60].IsGetNullable = false;
		array[60].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo62 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).AttackModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AttackModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("AttackModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[61] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo62);
		array[61].IsGetNullable = false;
		array[61].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo63 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).RadarHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadarHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("RadarHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[62] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo63);
		array[62].IsGetNullable = false;
		array[62].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo64 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).RadarModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadarModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("RadarModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[63] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo64);
		array[63].IsGetNullable = false;
		array[63].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo65 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudScale,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudScale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudScale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[64] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo65);
		JsonPropertyInfoValues<bool> propertyInfo66 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudShowsPosition,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudShowsPosition",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudShowsPosition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[65] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo66);
		JsonPropertyInfoValues<bool> propertyInfo67 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HudShowsKeys,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudShowsKeys",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HudShowsKeys", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[66] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo67);
		JsonPropertyInfoValues<string> propertyInfo68 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HomeHost,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeHost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HomeHost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[67] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo68);
		array[67].IsGetNullable = false;
		array[67].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo69 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HomePort,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomePort",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HomePort", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[68] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo69);
		JsonPropertyInfoValues<string> propertyInfo70 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).HomeFingerprint,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeFingerprint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("HomeFingerprint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[69] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo70);
		array[69].IsGetNullable = false;
		array[69].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo71 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ViewTrails,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewTrails",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ViewTrails", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[70] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo71);
		JsonPropertyInfoValues<bool> propertyInfo72 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ViewTrace,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewTrace",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ViewTrace", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[71] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo72);
		JsonPropertyInfoValues<double> propertyInfo73 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ViewTraceSeconds,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewTraceSeconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ViewTraceSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[72] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo73);
		JsonPropertyInfoValues<LabelMode> propertyInfo74 = new JsonPropertyInfoValues<LabelMode>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ViewLabels,
			Setter = (object obj, LabelMode value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewLabels",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ViewLabels", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LabelMode), Array.Empty<Type>(), null)
		};
		array[73] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo74);
		JsonPropertyInfoValues<bool> propertyInfo75 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ViewMap,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewMap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ViewMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[74] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo75);
		JsonPropertyInfoValues<bool> propertyInfo76 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ViewGlobal,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewGlobal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ViewGlobal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[75] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo76);
		JsonPropertyInfoValues<bool> propertyInfo77 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettings),
			Converter = null,
			Getter = (object obj) => ((PanelSettings)obj).ViewSkipMisdecoded,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewSkipMisdecoded",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettings).GetProperty("ViewSkipMisdecoded", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[76] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo77);
		return array;
	}

	private void PanelSettingsSerializeHandler(Utf8JsonWriter writer, PanelSettings? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_view);
		JsonSerializer.Serialize(writer, value.View, PanelView);
		writer.WritePropertyName(PropName_captureMethod);
		JsonSerializer.Serialize(writer, value.CaptureMethod, CaptureMethod);
		writer.WriteBoolean(PropName_navOverlayVisible, value.NavOverlayVisible);
		writer.WriteNumber(PropName_navOverlayOpacity, value.NavOverlayOpacity);
		writer.WriteBoolean(PropName_navOverlayKeepsUp, value.NavOverlayKeepsUp);
		writer.WriteBoolean(PropName_navSurfaceDistance, value.NavSurfaceDistance);
		writer.WriteString(PropName_navigationMap, value.NavigationMap);
		writer.WriteNumber(PropName_raceCountdownSeconds, value.RaceCountdownSeconds);
		writer.WriteString(PropName_raceFinish, value.RaceFinish);
		writer.WriteBoolean(PropName_raceTones, value.RaceTones);
		writer.WritePropertyName(PropName_mode);
		JsonSerializer.Serialize(writer, value.Mode, PanelMode);
		writer.WriteBoolean(PropName_remoteRecordsLocally, value.RemoteRecordsLocally);
		writer.WriteNumber(PropName_trackingHz, value.TrackingHz);
		writer.WriteString(PropName_runsRoot, value.RunsRoot);
		writer.WriteString(PropName_objectContainersCsvPath, value.ObjectContainersCsvPath);
		writer.WriteBoolean(PropName_hudVisible, value.HudVisible);
		writer.WriteNumber(PropName_hudOpacity, value.HudOpacity);
		writer.WriteBoolean(PropName_hudClickThrough, value.HudClickThrough);
		writer.WriteNumber(PropName_hudX, value.HudX);
		writer.WriteNumber(PropName_hudY, value.HudY);
		writer.WritePropertyName(PropName_mainWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.MainWindowPlacement);
		writer.WritePropertyName(PropName_pointsWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.PointsWindowPlacement);
		writer.WritePropertyName(PropName_captureAreaWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.CaptureAreaWindowPlacement);
		writer.WritePropertyName(PropName_helpWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.HelpWindowPlacement);
		writer.WriteString(PropName_corePairing, value.CorePairing);
		writer.WriteString(PropName_coreFingerprint, value.CoreFingerprint);
		writer.WriteString(PropName_coreHost, value.CoreHost);
		writer.WriteNumber(PropName_corePort, value.CorePort);
		writer.WriteBoolean(PropName_offerRuns, value.OfferRuns);
		writer.WriteBoolean(PropName_keepMissDecodes, value.KeepMissDecodes);
		writer.WriteNumber(PropName_captureOffsetX, value.CaptureOffsetX);
		writer.WriteNumber(PropName_captureOffsetY, value.CaptureOffsetY);
		writer.WriteNumber(PropName_captureWidth, value.CaptureWidth);
		writer.WriteNumber(PropName_captureHeight, value.CaptureHeight);
		writer.WriteNumber(PropName_captureOrientationY, value.CaptureOrientationY);
		writer.WriteNumber(PropName_captureLocalY, value.CaptureLocalY);
		writer.WriteNumber(PropName_captureGlobalY, value.CaptureGlobalY);
		writer.WriteNumber(PropName_captureLineHeight, value.CaptureLineHeight);
		writer.WriteNumber(PropName_captureScale, value.CaptureScale);
		writer.WriteNumber(PropName_captureCharPitch, value.CaptureCharPitch);
		writer.WriteNumber(PropName_captureBaseline, value.CaptureBaseline);
		writer.WriteString(PropName_captureHudFoundOn, value.CaptureHudFoundOn);
		writer.WriteString(PropName_boxesRoot, value.BoxesRoot);
		writer.WriteNumber(PropName_boxCaptureFps, value.BoxCaptureFps);
		writer.WriteBoolean(PropName_boxCaptureLoose, value.BoxCaptureLoose);
		writer.WriteBoolean(PropName_boxPlayRecalibrate, value.BoxPlayRecalibrate);
		writer.WriteBoolean(PropName_boxPlayLoop, value.BoxPlayLoop);
		writer.WriteString(PropName_lastBoxCapture, value.LastBoxCapture);
		writer.WriteString(PropName_startStopHotkey, value.StartStopHotkey);
		writer.WriteString(PropName_startStopModifiers, value.StartStopModifiers);
		writer.WriteString(PropName_ocrHotkey, value.OcrHotkey);
		writer.WriteString(PropName_ocrModifiers, value.OcrModifiers);
		writer.WriteString(PropName_hudToggleHotkey, value.HudToggleHotkey);
		writer.WriteString(PropName_hudToggleModifiers, value.HudToggleModifiers);
		writer.WriteString(PropName_markHotkey, value.MarkHotkey);
		writer.WriteString(PropName_markModifiers, value.MarkModifiers);
		writer.WriteString(PropName_readyHotkey, value.ReadyHotkey);
		writer.WriteString(PropName_readyModifiers, value.ReadyModifiers);
		writer.WriteString(PropName_answerHotkey, value.AnswerHotkey);
		writer.WriteString(PropName_answerModifiers, value.AnswerModifiers);
		writer.WriteString(PropName_attackHotkey, value.AttackHotkey);
		writer.WriteString(PropName_attackModifiers, value.AttackModifiers);
		writer.WriteString(PropName_radarHotkey, value.RadarHotkey);
		writer.WriteString(PropName_radarModifiers, value.RadarModifiers);
		writer.WriteNumber(PropName_hudScale, value.HudScale);
		writer.WriteBoolean(PropName_hudShowsPosition, value.HudShowsPosition);
		writer.WriteBoolean(PropName_hudShowsKeys, value.HudShowsKeys);
		writer.WriteString(PropName_homeHost, value.HomeHost);
		writer.WriteNumber(PropName_homePort, value.HomePort);
		writer.WriteString(PropName_homeFingerprint, value.HomeFingerprint);
		writer.WriteBoolean(PropName_viewTrails, value.ViewTrails);
		writer.WriteBoolean(PropName_viewTrace, value.ViewTrace);
		writer.WriteNumber(PropName_viewTraceSeconds, value.ViewTraceSeconds);
		writer.WritePropertyName(PropName_viewLabels);
		JsonSerializer.Serialize(writer, value.ViewLabels, LabelMode);
		writer.WriteBoolean(PropName_viewMap, value.ViewMap);
		writer.WriteBoolean(PropName_viewGlobal, value.ViewGlobal);
		writer.WriteBoolean(PropName_viewSkipMisdecoded, value.ViewSkipMisdecoded);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] PanelSettingsCtorParamInit()
	{
		return new JsonParameterInfoValues[77]
		{
			new JsonParameterInfoValues
			{
				Name = "View",
				ParameterType = typeof(PanelView),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureMethod",
				ParameterType = typeof(CaptureMethod),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavOverlayVisible",
				ParameterType = typeof(bool),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavOverlayOpacity",
				ParameterType = typeof(double),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavOverlayKeepsUp",
				ParameterType = typeof(bool),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavSurfaceDistance",
				ParameterType = typeof(bool),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavigationMap",
				ParameterType = typeof(string),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RaceCountdownSeconds",
				ParameterType = typeof(int),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RaceFinish",
				ParameterType = typeof(string),
				Position = 8,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RaceTones",
				ParameterType = typeof(bool),
				Position = 9,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Mode",
				ParameterType = typeof(PanelMode),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RemoteRecordsLocally",
				ParameterType = typeof(bool),
				Position = 11,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "TrackingHz",
				ParameterType = typeof(int),
				Position = 12,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RunsRoot",
				ParameterType = typeof(string),
				Position = 13,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ObjectContainersCsvPath",
				ParameterType = typeof(string),
				Position = 14,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudVisible",
				ParameterType = typeof(bool),
				Position = 15,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudOpacity",
				ParameterType = typeof(double),
				Position = 16,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudClickThrough",
				ParameterType = typeof(bool),
				Position = 17,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudX",
				ParameterType = typeof(double),
				Position = 18,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudY",
				ParameterType = typeof(double),
				Position = 19,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MainWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 20,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "PointsWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 21,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureAreaWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 22,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HelpWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 23,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CorePairing",
				ParameterType = typeof(string),
				Position = 24,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CoreFingerprint",
				ParameterType = typeof(string),
				Position = 25,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CoreHost",
				ParameterType = typeof(string),
				Position = 26,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CorePort",
				ParameterType = typeof(int),
				Position = 27,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OfferRuns",
				ParameterType = typeof(bool),
				Position = 28,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "KeepMissDecodes",
				ParameterType = typeof(bool),
				Position = 29,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureOffsetX",
				ParameterType = typeof(int),
				Position = 30,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureOffsetY",
				ParameterType = typeof(int),
				Position = 31,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureWidth",
				ParameterType = typeof(int),
				Position = 32,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureHeight",
				ParameterType = typeof(int),
				Position = 33,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureOrientationY",
				ParameterType = typeof(int),
				Position = 34,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureLocalY",
				ParameterType = typeof(int),
				Position = 35,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureGlobalY",
				ParameterType = typeof(int),
				Position = 36,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureLineHeight",
				ParameterType = typeof(int),
				Position = 37,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureScale",
				ParameterType = typeof(double),
				Position = 38,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureCharPitch",
				ParameterType = typeof(double),
				Position = 39,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureBaseline",
				ParameterType = typeof(int),
				Position = 40,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureHudFoundOn",
				ParameterType = typeof(string),
				Position = 41,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxesRoot",
				ParameterType = typeof(string),
				Position = 42,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxCaptureFps",
				ParameterType = typeof(double),
				Position = 43,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxCaptureLoose",
				ParameterType = typeof(bool),
				Position = 44,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxPlayRecalibrate",
				ParameterType = typeof(bool),
				Position = 45,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxPlayLoop",
				ParameterType = typeof(bool),
				Position = 46,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LastBoxCapture",
				ParameterType = typeof(string),
				Position = 47,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "StartStopHotkey",
				ParameterType = typeof(string),
				Position = 48,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "StartStopModifiers",
				ParameterType = typeof(string),
				Position = 49,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OcrHotkey",
				ParameterType = typeof(string),
				Position = 50,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OcrModifiers",
				ParameterType = typeof(string),
				Position = 51,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudToggleHotkey",
				ParameterType = typeof(string),
				Position = 52,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudToggleModifiers",
				ParameterType = typeof(string),
				Position = 53,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MarkHotkey",
				ParameterType = typeof(string),
				Position = 54,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MarkModifiers",
				ParameterType = typeof(string),
				Position = 55,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ReadyHotkey",
				ParameterType = typeof(string),
				Position = 56,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ReadyModifiers",
				ParameterType = typeof(string),
				Position = 57,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AnswerHotkey",
				ParameterType = typeof(string),
				Position = 58,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AnswerModifiers",
				ParameterType = typeof(string),
				Position = 59,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AttackHotkey",
				ParameterType = typeof(string),
				Position = 60,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AttackModifiers",
				ParameterType = typeof(string),
				Position = 61,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RadarHotkey",
				ParameterType = typeof(string),
				Position = 62,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RadarModifiers",
				ParameterType = typeof(string),
				Position = 63,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudScale",
				ParameterType = typeof(double),
				Position = 64,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudShowsPosition",
				ParameterType = typeof(bool),
				Position = 65,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudShowsKeys",
				ParameterType = typeof(bool),
				Position = 66,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HomeHost",
				ParameterType = typeof(string),
				Position = 67,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HomePort",
				ParameterType = typeof(int),
				Position = 68,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HomeFingerprint",
				ParameterType = typeof(string),
				Position = 69,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewTrails",
				ParameterType = typeof(bool),
				Position = 70,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewTrace",
				ParameterType = typeof(bool),
				Position = 71,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewTraceSeconds",
				ParameterType = typeof(double),
				Position = 72,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewLabels",
				ParameterType = typeof(LabelMode),
				Position = 73,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewMap",
				ParameterType = typeof(bool),
				Position = 74,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewGlobal",
				ParameterType = typeof(bool),
				Position = 75,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewSkipMisdecoded",
				ParameterType = typeof(bool),
				Position = 76,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<PanelSettingsDto> Create_PanelSettingsDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PanelSettingsDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<PanelSettingsDto> objectInfo = new JsonObjectInfoValues<PanelSettingsDto>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new PanelSettingsDto
				{
					View = (PanelView?)args[0],
					CaptureMethod = (CaptureMethod?)args[1],
					NavOverlayVisible = (bool?)args[2],
					NavOverlayOpacity = (double?)args[3],
					NavOverlayKeepsUp = (bool?)args[4],
					NavSurfaceDistance = (bool?)args[5],
					NavigationMap = (string)args[6],
					RaceCountdownSeconds = (int?)args[7],
					RaceFinish = (string)args[8],
					RaceTones = (bool?)args[9],
					Mode = (string)args[10],
					RemoteRecordsLocally = (bool?)args[11],
					TrackingHz = (int?)args[12],
					RunsRoot = (string)args[13],
					CorePairing = (string)args[14],
					CoreFingerprint = (string)args[15],
					CoreHost = (string)args[16],
					CorePort = (int?)args[17],
					OfferRuns = (bool?)args[18],
					KeepMissDecodes = (bool?)args[19],
					ObjectContainersCsvPath = (string)args[20],
					HudVisible = (bool?)args[21],
					HudOpacity = (double?)args[22],
					HudClickThrough = (bool?)args[23],
					HudX = (double?)args[24],
					HudY = (double?)args[25],
					MainWindowPlacement = (WindowPlacement)args[26],
					PointsWindowPlacement = (WindowPlacement)args[27],
					CaptureAreaWindowPlacement = (WindowPlacement)args[28],
					HelpWindowPlacement = (WindowPlacement)args[29],
					BoxesRoot = (string)args[30],
					BoxCaptureFps = (double?)args[31],
					BoxCaptureLoose = (bool?)args[32],
					BoxPlayRecalibrate = (bool?)args[33],
					BoxPlayLoop = (bool?)args[34],
					LastBoxCapture = (string)args[35],
					StartStopHotkey = (string)args[36],
					StartStopModifiers = (string)args[37],
					OcrHotkey = (string)args[38],
					OcrModifiers = (string)args[39],
					HudToggleHotkey = (string)args[40],
					HudToggleModifiers = (string)args[41],
					MarkHotkey = (string)args[42],
					MarkModifiers = (string)args[43],
					ReadyHotkey = (string)args[44],
					ReadyModifiers = (string)args[45],
					AnswerHotkey = (string)args[46],
					AnswerModifiers = (string)args[47],
					AttackHotkey = (string)args[48],
					AttackModifiers = (string)args[49],
					RadarHotkey = (string)args[50],
					RadarModifiers = (string)args[51],
					HudScale = (double?)args[52],
					HudShowsPosition = (bool?)args[53],
					HudShowsKeys = (bool?)args[54],
					HomeHost = (string)args[55],
					HomePort = (int?)args[56],
					HomeFingerprint = (string)args[57],
					CaptureOffsetX = (int?)args[58],
					CaptureOffsetY = (int?)args[59],
					CaptureWidth = (int?)args[60],
					CaptureHeight = (int?)args[61],
					CaptureOrientationY = (int?)args[62],
					CaptureLocalY = (int?)args[63],
					CaptureGlobalY = (int?)args[64],
					CaptureLineHeight = (int?)args[65],
					CaptureScale = (double?)args[66],
					CaptureCharPitch = (double?)args[67],
					CaptureBaseline = (int?)args[68],
					CaptureHudFoundOn = (string)args[69],
					ViewTrails = (bool?)args[70],
					ViewTrace = (bool?)args[71],
					ViewTraceSeconds = (double?)args[72],
					ViewLabels = (LabelMode?)args[73],
					ViewMap = (bool?)args[74],
					ViewGlobal = (bool?)args[75],
					ViewSkipMisdecoded = (bool?)args[76]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => PanelSettingsDtoPropInit(options),
				ConstructorParameterMetadataInitializer = PanelSettingsDtoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(PanelSettingsDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = PanelSettingsDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PanelSettingsDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[77];
		JsonPropertyInfoValues<PanelView?> propertyInfo = new JsonPropertyInfoValues<PanelView?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).View,
			Setter = (object obj, PanelView? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "View",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("View", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(PanelView?), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<CaptureMethod?> propertyInfo2 = new JsonPropertyInfoValues<CaptureMethod?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureMethod,
			Setter = (object obj, CaptureMethod? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureMethod",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureMethod", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(CaptureMethod?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool?> propertyInfo3 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).NavOverlayVisible,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavOverlayVisible",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("NavOverlayVisible", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double?> propertyInfo4 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).NavOverlayOpacity,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavOverlayOpacity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("NavOverlayOpacity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool?> propertyInfo5 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).NavOverlayKeepsUp,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavOverlayKeepsUp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("NavOverlayKeepsUp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<bool?> propertyInfo6 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).NavSurfaceDistance,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavSurfaceDistance",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("NavSurfaceDistance", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).NavigationMap,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NavigationMap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("NavigationMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int?> propertyInfo8 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).RaceCountdownSeconds,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RaceCountdownSeconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("RaceCountdownSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).RaceFinish,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RaceFinish",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("RaceFinish", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool?> propertyInfo10 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).RaceTones,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RaceTones",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("RaceTones", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).Mode,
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
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("Mode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<bool?> propertyInfo12 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).RemoteRecordsLocally,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RemoteRecordsLocally",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("RemoteRecordsLocally", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int?> propertyInfo13 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).TrackingHz,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TrackingHz",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("TrackingHz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).RunsRoot,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RunsRoot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("RunsRoot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CorePairing,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CorePairing",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CorePairing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<string> propertyInfo16 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CoreFingerprint,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CoreFingerprint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CoreFingerprint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CoreHost,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CoreHost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CoreHost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<int?> propertyInfo18 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CorePort,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CorePort",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CorePort", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<bool?> propertyInfo19 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).OfferRuns,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OfferRuns",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("OfferRuns", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<bool?> propertyInfo20 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).KeepMissDecodes,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeepMissDecodes",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("KeepMissDecodes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<string> propertyInfo21 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ObjectContainersCsvPath,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ObjectContainersCsvPath",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ObjectContainersCsvPath", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<bool?> propertyInfo22 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudVisible,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudVisible",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudVisible", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<double?> propertyInfo23 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudOpacity,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudOpacity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudOpacity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<bool?> propertyInfo24 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudClickThrough,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudClickThrough",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudClickThrough", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<double?> propertyInfo25 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudX,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudX",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<double?> propertyInfo26 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudY,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo27 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).MainWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MainWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("MainWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo28 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).PointsWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PointsWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("PointsWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo29 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureAreaWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureAreaWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureAreaWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		JsonPropertyInfoValues<WindowPlacement> propertyInfo30 = new JsonPropertyInfoValues<WindowPlacement>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HelpWindowPlacement,
			Setter = (object obj, WindowPlacement? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HelpWindowPlacement",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HelpWindowPlacement", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WindowPlacement), Array.Empty<Type>(), null)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo30);
		JsonPropertyInfoValues<string> propertyInfo31 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).BoxesRoot,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxesRoot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("BoxesRoot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo31);
		JsonPropertyInfoValues<double?> propertyInfo32 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).BoxCaptureFps,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxCaptureFps",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("BoxCaptureFps", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo32);
		JsonPropertyInfoValues<bool?> propertyInfo33 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).BoxCaptureLoose,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxCaptureLoose",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("BoxCaptureLoose", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo33);
		JsonPropertyInfoValues<bool?> propertyInfo34 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).BoxPlayRecalibrate,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxPlayRecalibrate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("BoxPlayRecalibrate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo34);
		JsonPropertyInfoValues<bool?> propertyInfo35 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).BoxPlayLoop,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BoxPlayLoop",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("BoxPlayLoop", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo35);
		JsonPropertyInfoValues<string> propertyInfo36 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).LastBoxCapture,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastBoxCapture",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("LastBoxCapture", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo36);
		JsonPropertyInfoValues<string> propertyInfo37 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).StartStopHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StartStopHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("StartStopHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo37);
		JsonPropertyInfoValues<string> propertyInfo38 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).StartStopModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StartStopModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("StartStopModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo38);
		JsonPropertyInfoValues<string> propertyInfo39 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).OcrHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OcrHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("OcrHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo39);
		JsonPropertyInfoValues<string> propertyInfo40 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).OcrModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OcrModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("OcrModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo40);
		JsonPropertyInfoValues<string> propertyInfo41 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudToggleHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudToggleHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudToggleHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo41);
		JsonPropertyInfoValues<string> propertyInfo42 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudToggleModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudToggleModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudToggleModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo42);
		JsonPropertyInfoValues<string> propertyInfo43 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).MarkHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MarkHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("MarkHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo43);
		JsonPropertyInfoValues<string> propertyInfo44 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).MarkModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MarkModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("MarkModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[43] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo44);
		JsonPropertyInfoValues<string> propertyInfo45 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ReadyHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReadyHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ReadyHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[44] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo45);
		JsonPropertyInfoValues<string> propertyInfo46 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ReadyModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReadyModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ReadyModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[45] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo46);
		JsonPropertyInfoValues<string> propertyInfo47 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).AnswerHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AnswerHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("AnswerHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[46] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo47);
		JsonPropertyInfoValues<string> propertyInfo48 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).AnswerModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AnswerModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("AnswerModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[47] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo48);
		JsonPropertyInfoValues<string> propertyInfo49 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).AttackHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AttackHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("AttackHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[48] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo49);
		JsonPropertyInfoValues<string> propertyInfo50 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).AttackModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AttackModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("AttackModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[49] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo50);
		JsonPropertyInfoValues<string> propertyInfo51 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).RadarHotkey,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadarHotkey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("RadarHotkey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[50] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo51);
		JsonPropertyInfoValues<string> propertyInfo52 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).RadarModifiers,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RadarModifiers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("RadarModifiers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[51] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo52);
		JsonPropertyInfoValues<double?> propertyInfo53 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudScale,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudScale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudScale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[52] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo53);
		JsonPropertyInfoValues<bool?> propertyInfo54 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudShowsPosition,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudShowsPosition",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudShowsPosition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[53] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo54);
		JsonPropertyInfoValues<bool?> propertyInfo55 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HudShowsKeys,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HudShowsKeys",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HudShowsKeys", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[54] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo55);
		JsonPropertyInfoValues<string> propertyInfo56 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HomeHost,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeHost",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HomeHost", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[55] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo56);
		JsonPropertyInfoValues<int?> propertyInfo57 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HomePort,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomePort",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HomePort", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[56] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo57);
		JsonPropertyInfoValues<string> propertyInfo58 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).HomeFingerprint,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HomeFingerprint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("HomeFingerprint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[57] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo58);
		JsonPropertyInfoValues<int?> propertyInfo59 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureOffsetX,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureOffsetX",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureOffsetX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[58] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo59);
		JsonPropertyInfoValues<int?> propertyInfo60 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureOffsetY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureOffsetY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureOffsetY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[59] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo60);
		JsonPropertyInfoValues<int?> propertyInfo61 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureWidth,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureWidth",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureWidth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[60] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo61);
		JsonPropertyInfoValues<int?> propertyInfo62 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureHeight,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[61] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo62);
		JsonPropertyInfoValues<int?> propertyInfo63 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureOrientationY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureOrientationY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureOrientationY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[62] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo63);
		JsonPropertyInfoValues<int?> propertyInfo64 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureLocalY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureLocalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureLocalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[63] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo64);
		JsonPropertyInfoValues<int?> propertyInfo65 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureGlobalY,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureGlobalY",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureGlobalY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[64] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo65);
		JsonPropertyInfoValues<int?> propertyInfo66 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureLineHeight,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureLineHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureLineHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[65] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo66);
		JsonPropertyInfoValues<double?> propertyInfo67 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureScale,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureScale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureScale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[66] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo67);
		JsonPropertyInfoValues<double?> propertyInfo68 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureCharPitch,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureCharPitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureCharPitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[67] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo68);
		JsonPropertyInfoValues<int?> propertyInfo69 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureBaseline,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureBaseline",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureBaseline", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[68] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo69);
		JsonPropertyInfoValues<string> propertyInfo70 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).CaptureHudFoundOn,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CaptureHudFoundOn",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("CaptureHudFoundOn", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[69] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo70);
		JsonPropertyInfoValues<bool?> propertyInfo71 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ViewTrails,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewTrails",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ViewTrails", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[70] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo71);
		JsonPropertyInfoValues<bool?> propertyInfo72 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ViewTrace,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewTrace",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ViewTrace", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[71] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo72);
		JsonPropertyInfoValues<double?> propertyInfo73 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ViewTraceSeconds,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewTraceSeconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ViewTraceSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[72] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo73);
		JsonPropertyInfoValues<LabelMode?> propertyInfo74 = new JsonPropertyInfoValues<LabelMode?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ViewLabels,
			Setter = (object obj, LabelMode? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewLabels",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ViewLabels", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LabelMode?), Array.Empty<Type>(), null)
		};
		array[73] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo74);
		JsonPropertyInfoValues<bool?> propertyInfo75 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ViewMap,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewMap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ViewMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[74] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo75);
		JsonPropertyInfoValues<bool?> propertyInfo76 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ViewGlobal,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewGlobal",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ViewGlobal", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[75] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo76);
		JsonPropertyInfoValues<bool?> propertyInfo77 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PanelSettingsDto),
			Converter = null,
			Getter = (object obj) => ((PanelSettingsDto)obj).ViewSkipMisdecoded,
			Setter = (object obj, bool? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewSkipMisdecoded",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PanelSettingsDto).GetProperty("ViewSkipMisdecoded", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool?), Array.Empty<Type>(), null)
		};
		array[76] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo77);
		return array;
	}

	private void PanelSettingsDtoSerializeHandler(Utf8JsonWriter writer, PanelSettingsDto? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_view);
		JsonSerializer.Serialize(writer, value.View, NullablePanelView);
		writer.WritePropertyName(PropName_captureMethod);
		JsonSerializer.Serialize(writer, value.CaptureMethod, NullableCaptureMethod);
		writer.WritePropertyName(PropName_navOverlayVisible);
		JsonSerializer.Serialize(writer, value.NavOverlayVisible, NullableBoolean);
		writer.WritePropertyName(PropName_navOverlayOpacity);
		JsonSerializer.Serialize(writer, value.NavOverlayOpacity, NullableDouble);
		writer.WritePropertyName(PropName_navOverlayKeepsUp);
		JsonSerializer.Serialize(writer, value.NavOverlayKeepsUp, NullableBoolean);
		writer.WritePropertyName(PropName_navSurfaceDistance);
		JsonSerializer.Serialize(writer, value.NavSurfaceDistance, NullableBoolean);
		writer.WriteString(PropName_navigationMap, value.NavigationMap);
		writer.WritePropertyName(PropName_raceCountdownSeconds);
		JsonSerializer.Serialize(writer, value.RaceCountdownSeconds, NullableInt32);
		writer.WriteString(PropName_raceFinish, value.RaceFinish);
		writer.WritePropertyName(PropName_raceTones);
		JsonSerializer.Serialize(writer, value.RaceTones, NullableBoolean);
		writer.WriteString(PropName_mode, value.Mode);
		writer.WritePropertyName(PropName_remoteRecordsLocally);
		JsonSerializer.Serialize(writer, value.RemoteRecordsLocally, NullableBoolean);
		writer.WritePropertyName(PropName_trackingHz);
		JsonSerializer.Serialize(writer, value.TrackingHz, NullableInt32);
		writer.WriteString(PropName_runsRoot, value.RunsRoot);
		writer.WriteString(PropName_corePairing, value.CorePairing);
		writer.WriteString(PropName_coreFingerprint, value.CoreFingerprint);
		writer.WriteString(PropName_coreHost, value.CoreHost);
		writer.WritePropertyName(PropName_corePort);
		JsonSerializer.Serialize(writer, value.CorePort, NullableInt32);
		writer.WritePropertyName(PropName_offerRuns);
		JsonSerializer.Serialize(writer, value.OfferRuns, NullableBoolean);
		writer.WritePropertyName(PropName_keepMissDecodes);
		JsonSerializer.Serialize(writer, value.KeepMissDecodes, NullableBoolean);
		writer.WriteString(PropName_objectContainersCsvPath, value.ObjectContainersCsvPath);
		writer.WritePropertyName(PropName_hudVisible);
		JsonSerializer.Serialize(writer, value.HudVisible, NullableBoolean);
		writer.WritePropertyName(PropName_hudOpacity);
		JsonSerializer.Serialize(writer, value.HudOpacity, NullableDouble);
		writer.WritePropertyName(PropName_hudClickThrough);
		JsonSerializer.Serialize(writer, value.HudClickThrough, NullableBoolean);
		writer.WritePropertyName(PropName_hudX);
		JsonSerializer.Serialize(writer, value.HudX, NullableDouble);
		writer.WritePropertyName(PropName_hudY);
		JsonSerializer.Serialize(writer, value.HudY, NullableDouble);
		writer.WritePropertyName(PropName_mainWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.MainWindowPlacement);
		writer.WritePropertyName(PropName_pointsWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.PointsWindowPlacement);
		writer.WritePropertyName(PropName_captureAreaWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.CaptureAreaWindowPlacement);
		writer.WritePropertyName(PropName_helpWindowPlacement);
		WindowPlacementSerializeHandler(writer, value.HelpWindowPlacement);
		writer.WriteString(PropName_boxesRoot, value.BoxesRoot);
		writer.WritePropertyName(PropName_boxCaptureFps);
		JsonSerializer.Serialize(writer, value.BoxCaptureFps, NullableDouble);
		writer.WritePropertyName(PropName_boxCaptureLoose);
		JsonSerializer.Serialize(writer, value.BoxCaptureLoose, NullableBoolean);
		writer.WritePropertyName(PropName_boxPlayRecalibrate);
		JsonSerializer.Serialize(writer, value.BoxPlayRecalibrate, NullableBoolean);
		writer.WritePropertyName(PropName_boxPlayLoop);
		JsonSerializer.Serialize(writer, value.BoxPlayLoop, NullableBoolean);
		writer.WriteString(PropName_lastBoxCapture, value.LastBoxCapture);
		writer.WriteString(PropName_startStopHotkey, value.StartStopHotkey);
		writer.WriteString(PropName_startStopModifiers, value.StartStopModifiers);
		writer.WriteString(PropName_ocrHotkey, value.OcrHotkey);
		writer.WriteString(PropName_ocrModifiers, value.OcrModifiers);
		writer.WriteString(PropName_hudToggleHotkey, value.HudToggleHotkey);
		writer.WriteString(PropName_hudToggleModifiers, value.HudToggleModifiers);
		writer.WriteString(PropName_markHotkey, value.MarkHotkey);
		writer.WriteString(PropName_markModifiers, value.MarkModifiers);
		writer.WriteString(PropName_readyHotkey, value.ReadyHotkey);
		writer.WriteString(PropName_readyModifiers, value.ReadyModifiers);
		writer.WriteString(PropName_answerHotkey, value.AnswerHotkey);
		writer.WriteString(PropName_answerModifiers, value.AnswerModifiers);
		writer.WriteString(PropName_attackHotkey, value.AttackHotkey);
		writer.WriteString(PropName_attackModifiers, value.AttackModifiers);
		writer.WriteString(PropName_radarHotkey, value.RadarHotkey);
		writer.WriteString(PropName_radarModifiers, value.RadarModifiers);
		writer.WritePropertyName(PropName_hudScale);
		JsonSerializer.Serialize(writer, value.HudScale, NullableDouble);
		writer.WritePropertyName(PropName_hudShowsPosition);
		JsonSerializer.Serialize(writer, value.HudShowsPosition, NullableBoolean);
		writer.WritePropertyName(PropName_hudShowsKeys);
		JsonSerializer.Serialize(writer, value.HudShowsKeys, NullableBoolean);
		writer.WriteString(PropName_homeHost, value.HomeHost);
		writer.WritePropertyName(PropName_homePort);
		JsonSerializer.Serialize(writer, value.HomePort, NullableInt32);
		writer.WriteString(PropName_homeFingerprint, value.HomeFingerprint);
		writer.WritePropertyName(PropName_captureOffsetX);
		JsonSerializer.Serialize(writer, value.CaptureOffsetX, NullableInt32);
		writer.WritePropertyName(PropName_captureOffsetY);
		JsonSerializer.Serialize(writer, value.CaptureOffsetY, NullableInt32);
		writer.WritePropertyName(PropName_captureWidth);
		JsonSerializer.Serialize(writer, value.CaptureWidth, NullableInt32);
		writer.WritePropertyName(PropName_captureHeight);
		JsonSerializer.Serialize(writer, value.CaptureHeight, NullableInt32);
		writer.WritePropertyName(PropName_captureOrientationY);
		JsonSerializer.Serialize(writer, value.CaptureOrientationY, NullableInt32);
		writer.WritePropertyName(PropName_captureLocalY);
		JsonSerializer.Serialize(writer, value.CaptureLocalY, NullableInt32);
		writer.WritePropertyName(PropName_captureGlobalY);
		JsonSerializer.Serialize(writer, value.CaptureGlobalY, NullableInt32);
		writer.WritePropertyName(PropName_captureLineHeight);
		JsonSerializer.Serialize(writer, value.CaptureLineHeight, NullableInt32);
		writer.WritePropertyName(PropName_captureScale);
		JsonSerializer.Serialize(writer, value.CaptureScale, NullableDouble);
		writer.WritePropertyName(PropName_captureCharPitch);
		JsonSerializer.Serialize(writer, value.CaptureCharPitch, NullableDouble);
		writer.WritePropertyName(PropName_captureBaseline);
		JsonSerializer.Serialize(writer, value.CaptureBaseline, NullableInt32);
		writer.WriteString(PropName_captureHudFoundOn, value.CaptureHudFoundOn);
		writer.WritePropertyName(PropName_viewTrails);
		JsonSerializer.Serialize(writer, value.ViewTrails, NullableBoolean);
		writer.WritePropertyName(PropName_viewTrace);
		JsonSerializer.Serialize(writer, value.ViewTrace, NullableBoolean);
		writer.WritePropertyName(PropName_viewTraceSeconds);
		JsonSerializer.Serialize(writer, value.ViewTraceSeconds, NullableDouble);
		writer.WritePropertyName(PropName_viewLabels);
		JsonSerializer.Serialize(writer, value.ViewLabels, NullableLabelMode);
		writer.WritePropertyName(PropName_viewMap);
		JsonSerializer.Serialize(writer, value.ViewMap, NullableBoolean);
		writer.WritePropertyName(PropName_viewGlobal);
		JsonSerializer.Serialize(writer, value.ViewGlobal, NullableBoolean);
		writer.WritePropertyName(PropName_viewSkipMisdecoded);
		JsonSerializer.Serialize(writer, value.ViewSkipMisdecoded, NullableBoolean);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] PanelSettingsDtoCtorParamInit()
	{
		return new JsonParameterInfoValues[77]
		{
			new JsonParameterInfoValues
			{
				Name = "View",
				ParameterType = typeof(PanelView?),
				Position = 0,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureMethod",
				ParameterType = typeof(CaptureMethod?),
				Position = 1,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavOverlayVisible",
				ParameterType = typeof(bool?),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavOverlayOpacity",
				ParameterType = typeof(double?),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavOverlayKeepsUp",
				ParameterType = typeof(bool?),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavSurfaceDistance",
				ParameterType = typeof(bool?),
				Position = 5,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "NavigationMap",
				ParameterType = typeof(string),
				Position = 6,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RaceCountdownSeconds",
				ParameterType = typeof(int?),
				Position = 7,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RaceFinish",
				ParameterType = typeof(string),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RaceTones",
				ParameterType = typeof(bool?),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Mode",
				ParameterType = typeof(string),
				Position = 10,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RemoteRecordsLocally",
				ParameterType = typeof(bool?),
				Position = 11,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "TrackingHz",
				ParameterType = typeof(int?),
				Position = 12,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RunsRoot",
				ParameterType = typeof(string),
				Position = 13,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CorePairing",
				ParameterType = typeof(string),
				Position = 14,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CoreFingerprint",
				ParameterType = typeof(string),
				Position = 15,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CoreHost",
				ParameterType = typeof(string),
				Position = 16,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CorePort",
				ParameterType = typeof(int?),
				Position = 17,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OfferRuns",
				ParameterType = typeof(bool?),
				Position = 18,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "KeepMissDecodes",
				ParameterType = typeof(bool?),
				Position = 19,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ObjectContainersCsvPath",
				ParameterType = typeof(string),
				Position = 20,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudVisible",
				ParameterType = typeof(bool?),
				Position = 21,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudOpacity",
				ParameterType = typeof(double?),
				Position = 22,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudClickThrough",
				ParameterType = typeof(bool?),
				Position = 23,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudX",
				ParameterType = typeof(double?),
				Position = 24,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudY",
				ParameterType = typeof(double?),
				Position = 25,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MainWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 26,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "PointsWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 27,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureAreaWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 28,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HelpWindowPlacement",
				ParameterType = typeof(WindowPlacement),
				Position = 29,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxesRoot",
				ParameterType = typeof(string),
				Position = 30,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxCaptureFps",
				ParameterType = typeof(double?),
				Position = 31,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxCaptureLoose",
				ParameterType = typeof(bool?),
				Position = 32,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxPlayRecalibrate",
				ParameterType = typeof(bool?),
				Position = 33,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "BoxPlayLoop",
				ParameterType = typeof(bool?),
				Position = 34,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "LastBoxCapture",
				ParameterType = typeof(string),
				Position = 35,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "StartStopHotkey",
				ParameterType = typeof(string),
				Position = 36,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "StartStopModifiers",
				ParameterType = typeof(string),
				Position = 37,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OcrHotkey",
				ParameterType = typeof(string),
				Position = 38,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "OcrModifiers",
				ParameterType = typeof(string),
				Position = 39,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudToggleHotkey",
				ParameterType = typeof(string),
				Position = 40,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudToggleModifiers",
				ParameterType = typeof(string),
				Position = 41,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MarkHotkey",
				ParameterType = typeof(string),
				Position = 42,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MarkModifiers",
				ParameterType = typeof(string),
				Position = 43,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ReadyHotkey",
				ParameterType = typeof(string),
				Position = 44,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ReadyModifiers",
				ParameterType = typeof(string),
				Position = 45,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AnswerHotkey",
				ParameterType = typeof(string),
				Position = 46,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AnswerModifiers",
				ParameterType = typeof(string),
				Position = 47,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AttackHotkey",
				ParameterType = typeof(string),
				Position = 48,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "AttackModifiers",
				ParameterType = typeof(string),
				Position = 49,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RadarHotkey",
				ParameterType = typeof(string),
				Position = 50,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "RadarModifiers",
				ParameterType = typeof(string),
				Position = 51,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudScale",
				ParameterType = typeof(double?),
				Position = 52,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudShowsPosition",
				ParameterType = typeof(bool?),
				Position = 53,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HudShowsKeys",
				ParameterType = typeof(bool?),
				Position = 54,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HomeHost",
				ParameterType = typeof(string),
				Position = 55,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HomePort",
				ParameterType = typeof(int?),
				Position = 56,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "HomeFingerprint",
				ParameterType = typeof(string),
				Position = 57,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureOffsetX",
				ParameterType = typeof(int?),
				Position = 58,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureOffsetY",
				ParameterType = typeof(int?),
				Position = 59,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureWidth",
				ParameterType = typeof(int?),
				Position = 60,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureHeight",
				ParameterType = typeof(int?),
				Position = 61,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureOrientationY",
				ParameterType = typeof(int?),
				Position = 62,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureLocalY",
				ParameterType = typeof(int?),
				Position = 63,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureGlobalY",
				ParameterType = typeof(int?),
				Position = 64,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureLineHeight",
				ParameterType = typeof(int?),
				Position = 65,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureScale",
				ParameterType = typeof(double?),
				Position = 66,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureCharPitch",
				ParameterType = typeof(double?),
				Position = 67,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureBaseline",
				ParameterType = typeof(int?),
				Position = 68,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CaptureHudFoundOn",
				ParameterType = typeof(string),
				Position = 69,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewTrails",
				ParameterType = typeof(bool?),
				Position = 70,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewTrace",
				ParameterType = typeof(bool?),
				Position = 71,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewTraceSeconds",
				ParameterType = typeof(double?),
				Position = 72,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewLabels",
				ParameterType = typeof(LabelMode?),
				Position = 73,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewMap",
				ParameterType = typeof(bool?),
				Position = 74,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewGlobal",
				ParameterType = typeof(bool?),
				Position = 75,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ViewSkipMisdecoded",
				ParameterType = typeof(bool?),
				Position = 76,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<PanelView> Create_PanelView(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PanelView> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(PanelView), new JsonStringEnumConverter<PanelView>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PanelView>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<PanelView?> Create_NullablePanelView(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PanelView?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<PanelView>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PanelView?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<WindowPlacement> Create_WindowPlacement(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<WindowPlacement> jsonTypeInfo))
		{
			JsonObjectInfoValues<WindowPlacement> objectInfo = new JsonObjectInfoValues<WindowPlacement>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new WindowPlacement((int)args[0], (int)args[1], (double?)args[2], (double?)args[3], (bool)args[4]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => WindowPlacementPropInit(options),
				ConstructorParameterMetadataInitializer = WindowPlacementCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(WindowPlacement).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[5]
				{
					typeof(int),
					typeof(int),
					typeof(double?),
					typeof(double?),
					typeof(bool)
				}, null),
				SerializeHandler = WindowPlacementSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] WindowPlacementPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WindowPlacement),
			Converter = null,
			Getter = (object obj) => ((WindowPlacement)obj).X,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "X",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WindowPlacement).GetProperty("X", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WindowPlacement),
			Converter = null,
			Getter = (object obj) => ((WindowPlacement)obj).Y,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Y",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WindowPlacement).GetProperty("Y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double?> propertyInfo3 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WindowPlacement),
			Converter = null,
			Getter = (object obj) => ((WindowPlacement)obj).Width,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Width",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WindowPlacement).GetProperty("Width", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double?> propertyInfo4 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WindowPlacement),
			Converter = null,
			Getter = (object obj) => ((WindowPlacement)obj).Height,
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
			AttributeProviderFactory = () => typeof(WindowPlacement).GetProperty("Height", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WindowPlacement),
			Converter = null,
			Getter = (object obj) => ((WindowPlacement)obj).Maximized,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Maximized",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WindowPlacement).GetProperty("Maximized", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void WindowPlacementSerializeHandler(Utf8JsonWriter writer, WindowPlacement? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_x, value.X);
		writer.WriteNumber(PropName_y, value.Y);
		writer.WritePropertyName(PropName_width);
		JsonSerializer.Serialize(writer, value.Width, NullableDouble);
		writer.WritePropertyName(PropName_height);
		JsonSerializer.Serialize(writer, value.Height, NullableDouble);
		writer.WriteBoolean(PropName_maximized, value.Maximized);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] WindowPlacementCtorParamInit()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = "X",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Y",
				ParameterType = typeof(int),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Width",
				ParameterType = typeof(double?),
				Position = 2,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			},
			new JsonParameterInfoValues
			{
				Name = "Height",
				ParameterType = typeof(double?),
				Position = 3,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			},
			new JsonParameterInfoValues
			{
				Name = "Maximized",
				ParameterType = typeof(bool),
				Position = 4,
				HasDefaultValue = true,
				DefaultValue = false,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<LabelMode> Create_LabelMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LabelMode> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(LabelMode), new JsonStringEnumConverter<LabelMode>(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LabelMode>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<LabelMode?> Create_NullableLabelMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LabelMode?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<LabelMode>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LabelMode?>(options, nullableConverter);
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

	public PanelSettingsJsonContext(JsonSerializerOptions options)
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
		if (type == typeof(CaptureMethod))
		{
			return Create_CaptureMethod(options);
		}
		if (type == typeof(CaptureMethod?))
		{
			return Create_NullableCaptureMethod(options);
		}
		if (type == typeof(PanelMode))
		{
			return Create_PanelMode(options);
		}
		if (type == typeof(PanelSettings))
		{
			return Create_PanelSettings(options);
		}
		if (type == typeof(PanelSettingsDto))
		{
			return Create_PanelSettingsDto(options);
		}
		if (type == typeof(PanelView))
		{
			return Create_PanelView(options);
		}
		if (type == typeof(PanelView?))
		{
			return Create_NullablePanelView(options);
		}
		if (type == typeof(WindowPlacement))
		{
			return Create_WindowPlacement(options);
		}
		if (type == typeof(LabelMode))
		{
			return Create_LabelMode(options);
		}
		if (type == typeof(LabelMode?))
		{
			return Create_NullableLabelMode(options);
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
