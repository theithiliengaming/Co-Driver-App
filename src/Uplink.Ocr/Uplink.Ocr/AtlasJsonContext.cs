using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Uplink.Ocr;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(AtlasJson))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class AtlasJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<AtlasJson>? _AtlasJson;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly JsonEncodedText PropName_font_size = JsonEncodedText.Encode("font_size");

	private static readonly JsonEncodedText PropName_letter_spacing = JsonEncodedText.Encode("letter_spacing");

	private static readonly JsonEncodedText PropName_glyphs = JsonEncodedText.Encode("glyphs");

	private static readonly JsonEncodedText PropName_x = JsonEncodedText.Encode("x");

	private static readonly JsonEncodedText PropName_y = JsonEncodedText.Encode("y");

	private static readonly JsonEncodedText PropName_width = JsonEncodedText.Encode("width");

	private static readonly JsonEncodedText PropName_height = JsonEncodedText.Encode("height");

	private static readonly JsonEncodedText PropName_bearing_x = JsonEncodedText.Encode("bearing_x");

	private static readonly JsonEncodedText PropName_bearing_y = JsonEncodedText.Encode("bearing_y");

	private static readonly JsonEncodedText PropName_advance = JsonEncodedText.Encode("advance");

	public JsonTypeInfo<AtlasJson> AtlasJson => _AtlasJson ?? (_AtlasJson = (JsonTypeInfo<AtlasJson>)Options.GetTypeInfo(typeof(AtlasJson)));

	public static AtlasJsonContext Default { get; } = new AtlasJsonContext(new JsonSerializerOptions(s_defaultOptions));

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

	private JsonTypeInfo<AtlasJson> Create_AtlasJson(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AtlasJson> jsonTypeInfo))
		{
			JsonObjectInfoValues<AtlasJson> objectInfo = new JsonObjectInfoValues<AtlasJson>
			{
				ObjectCreator = () => new AtlasJson(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => AtlasJsonPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(AtlasJson).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = AtlasJsonSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AtlasJsonPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<double> propertyInfo = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AtlasJson),
			Converter = null,
			Getter = (object obj) => ((AtlasJson)obj).FontSize,
			Setter = (object obj, double value) =>
			{
				((AtlasJson)obj).FontSize = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FontSize",
			JsonPropertyName = "font_size",
			AttributeProviderFactory = () => typeof(AtlasJson).GetProperty("FontSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AtlasJson),
			Converter = null,
			Getter = (object obj) => ((AtlasJson)obj).LetterSpacing,
			Setter = (object obj, double value) =>
			{
				((AtlasJson)obj).LetterSpacing = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LetterSpacing",
			JsonPropertyName = "letter_spacing",
			AttributeProviderFactory = () => typeof(AtlasJson).GetProperty("LetterSpacing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<Dictionary<string, GlyphMetrics>> propertyInfo3 = new JsonPropertyInfoValues<Dictionary<string, GlyphMetrics>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AtlasJson),
			Converter = null,
			Getter = (object obj) => ((AtlasJson)obj).Glyphs,
			Setter = (object obj, Dictionary<string, GlyphMetrics>? value) =>
			{
				((AtlasJson)obj).Glyphs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Glyphs",
			JsonPropertyName = "glyphs",
			AttributeProviderFactory = () => typeof(AtlasJson).GetProperty("Glyphs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, GlyphMetrics>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		return array;
	}

	private void AtlasJsonSerializeHandler(Utf8JsonWriter writer, AtlasJson? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_font_size, value.FontSize);
		writer.WriteNumber(PropName_letter_spacing, value.LetterSpacing);
		writer.WritePropertyName(PropName_glyphs);
		DictionaryStringGlyphMetricsSerializeHandler(writer, value.Glyphs);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<GlyphMetrics> Create_GlyphMetrics(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GlyphMetrics> jsonTypeInfo))
		{
			JsonObjectInfoValues<GlyphMetrics> objectInfo = new JsonObjectInfoValues<GlyphMetrics>
			{
				ObjectCreator = () => new GlyphMetrics(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GlyphMetricsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(GlyphMetrics).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = GlyphMetricsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GlyphMetricsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GlyphMetrics),
			Converter = null,
			Getter = (object obj) => ((GlyphMetrics)obj).X,
			Setter = (object obj, int value) =>
			{
				((GlyphMetrics)obj).X = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "X",
			JsonPropertyName = "x",
			AttributeProviderFactory = () => typeof(GlyphMetrics).GetProperty("X", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GlyphMetrics),
			Converter = null,
			Getter = (object obj) => ((GlyphMetrics)obj).Y,
			Setter = (object obj, int value) =>
			{
				((GlyphMetrics)obj).Y = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Y",
			JsonPropertyName = "y",
			AttributeProviderFactory = () => typeof(GlyphMetrics).GetProperty("Y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GlyphMetrics),
			Converter = null,
			Getter = (object obj) => ((GlyphMetrics)obj).Width,
			Setter = (object obj, int value) =>
			{
				((GlyphMetrics)obj).Width = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Width",
			JsonPropertyName = "width",
			AttributeProviderFactory = () => typeof(GlyphMetrics).GetProperty("Width", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GlyphMetrics),
			Converter = null,
			Getter = (object obj) => ((GlyphMetrics)obj).Height,
			Setter = (object obj, int value) =>
			{
				((GlyphMetrics)obj).Height = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Height",
			JsonPropertyName = "height",
			AttributeProviderFactory = () => typeof(GlyphMetrics).GetProperty("Height", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GlyphMetrics),
			Converter = null,
			Getter = (object obj) => ((GlyphMetrics)obj).BearingX,
			Setter = (object obj, int value) =>
			{
				((GlyphMetrics)obj).BearingX = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BearingX",
			JsonPropertyName = "bearing_x",
			AttributeProviderFactory = () => typeof(GlyphMetrics).GetProperty("BearingX", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GlyphMetrics),
			Converter = null,
			Getter = (object obj) => ((GlyphMetrics)obj).BearingY,
			Setter = (object obj, int value) =>
			{
				((GlyphMetrics)obj).BearingY = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "BearingY",
			JsonPropertyName = "bearing_y",
			AttributeProviderFactory = () => typeof(GlyphMetrics).GetProperty("BearingY", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GlyphMetrics),
			Converter = null,
			Getter = (object obj) => ((GlyphMetrics)obj).Advance,
			Setter = (object obj, int value) =>
			{
				((GlyphMetrics)obj).Advance = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Advance",
			JsonPropertyName = "advance",
			AttributeProviderFactory = () => typeof(GlyphMetrics).GetProperty("Advance", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		return array;
	}

	private void GlyphMetricsSerializeHandler(Utf8JsonWriter writer, GlyphMetrics? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_x, value.X);
		writer.WriteNumber(PropName_y, value.Y);
		writer.WriteNumber(PropName_width, value.Width);
		writer.WriteNumber(PropName_height, value.Height);
		writer.WriteNumber(PropName_bearing_x, value.BearingX);
		writer.WriteNumber(PropName_bearing_y, value.BearingY);
		writer.WriteNumber(PropName_advance, value.Advance);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, GlyphMetrics>> Create_DictionaryStringGlyphMetrics(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, GlyphMetrics>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, GlyphMetrics>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, GlyphMetrics>>
			{
				ObjectCreator = () => new Dictionary<string, GlyphMetrics>(),
				SerializeHandler = DictionaryStringGlyphMetricsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, GlyphMetrics>, string, GlyphMetrics>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringGlyphMetricsSerializeHandler(Utf8JsonWriter writer, Dictionary<string, GlyphMetrics>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, GlyphMetrics> item in value)
		{
			writer.WritePropertyName(item.Key);
			GlyphMetricsSerializeHandler(writer, item.Value);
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

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public AtlasJsonContext(JsonSerializerOptions options)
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
		if (type == typeof(AtlasJson))
		{
			return Create_AtlasJson(options);
		}
		if (type == typeof(GlyphMetrics))
		{
			return Create_GlyphMetrics(options);
		}
		if (type == typeof(Dictionary<string, GlyphMetrics>))
		{
			return Create_DictionaryStringGlyphMetrics(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		return null;
	}
}
