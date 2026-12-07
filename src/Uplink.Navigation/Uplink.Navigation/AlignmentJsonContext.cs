using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Uplink.Navigation;

[JsonSerializable(typeof(AlignmentFile))]
[JsonSerializable(typeof(AlignmentFileDto))]
[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal class AlignmentJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<AlignmentFile>? _AlignmentFile;

	private JsonTypeInfo<AlignmentFileDto>? _AlignmentFileDto;

	private JsonTypeInfo<DateTime?>? _NullableDateTime;

	private JsonTypeInfo<int?>? _NullableInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_containers = JsonEncodedText.Encode("containers");

	private static readonly JsonEncodedText PropName_container = JsonEncodedText.Encode("container");

	private static readonly JsonEncodedText PropName_samples = JsonEncodedText.Encode("samples");

	private static readonly JsonEncodedText PropName_residualMetres = JsonEncodedText.Encode("residualMetres");

	private static readonly JsonEncodedText PropName_centreXKm = JsonEncodedText.Encode("centreXKm");

	private static readonly JsonEncodedText PropName_centreYKm = JsonEncodedText.Encode("centreYKm");

	private static readonly JsonEncodedText PropName_centreZKm = JsonEncodedText.Encode("centreZKm");

	private static readonly JsonEncodedText PropName_centreOffsetMetres = JsonEncodedText.Encode("centreOffsetMetres");

	private static readonly JsonEncodedText PropName_centreSpreadMetres = JsonEncodedText.Encode("centreSpreadMetres");

	private static readonly JsonEncodedText PropName_phaseOffsetDegrees = JsonEncodedText.Encode("phaseOffsetDegrees");

	private static readonly JsonEncodedText PropName_thirdsAgreeMetres = JsonEncodedText.Encode("thirdsAgreeMetres");

	private static readonly JsonEncodedText PropName_driftDegrees = JsonEncodedText.Encode("driftDegrees");

	private static readonly JsonEncodedText PropName_measuredUtc = JsonEncodedText.Encode("measuredUtc");

	private static readonly JsonEncodedText PropName_dataVersion = JsonEncodedText.Encode("dataVersion");

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<AlignmentFile> AlignmentFile => _AlignmentFile ?? (_AlignmentFile = (JsonTypeInfo<AlignmentFile>)Options.GetTypeInfo(typeof(AlignmentFile)));

	public JsonTypeInfo<AlignmentFileDto> AlignmentFileDto => _AlignmentFileDto ?? (_AlignmentFileDto = (JsonTypeInfo<AlignmentFileDto>)Options.GetTypeInfo(typeof(AlignmentFileDto)));

	public JsonTypeInfo<DateTime?> NullableDateTime => _NullableDateTime ?? (_NullableDateTime = (JsonTypeInfo<DateTime?>)Options.GetTypeInfo(typeof(DateTime?)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public static AlignmentJsonContext Default { get; } = new AlignmentJsonContext(new JsonSerializerOptions(s_defaultOptions));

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

	private JsonTypeInfo<AlignmentFile> Create_AlignmentFile(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AlignmentFile> jsonTypeInfo))
		{
			JsonObjectInfoValues<AlignmentFile> objectInfo = new JsonObjectInfoValues<AlignmentFile>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new AlignmentFile
				{
					Containers = (List<MeasuredAlignment>)args[0]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => AlignmentFilePropInit(options),
				ConstructorParameterMetadataInitializer = AlignmentFileCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(AlignmentFile).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = AlignmentFileSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AlignmentFilePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<MeasuredAlignment>> propertyInfo = new JsonPropertyInfoValues<List<MeasuredAlignment>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AlignmentFile),
			Converter = null,
			Getter = (object obj) => ((AlignmentFile)obj).Containers,
			Setter = (object obj, List<MeasuredAlignment>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Containers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AlignmentFile).GetProperty("Containers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<MeasuredAlignment>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private void AlignmentFileSerializeHandler(Utf8JsonWriter writer, AlignmentFile? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_containers);
		ListMeasuredAlignmentSerializeHandler(writer, value.Containers);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] AlignmentFileCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "Containers",
				ParameterType = typeof(List<MeasuredAlignment>),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<AlignmentFileDto> Create_AlignmentFileDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AlignmentFileDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<AlignmentFileDto> objectInfo = new JsonObjectInfoValues<AlignmentFileDto>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new AlignmentFileDto
				{
					Containers = (List<MeasuredAlignmentDto>)args[0]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => AlignmentFileDtoPropInit(options),
				ConstructorParameterMetadataInitializer = AlignmentFileDtoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(AlignmentFileDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = AlignmentFileDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AlignmentFileDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<MeasuredAlignmentDto>> propertyInfo = new JsonPropertyInfoValues<List<MeasuredAlignmentDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AlignmentFileDto),
			Converter = null,
			Getter = (object obj) => ((AlignmentFileDto)obj).Containers,
			Setter = (object obj, List<MeasuredAlignmentDto>? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Containers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AlignmentFileDto).GetProperty("Containers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<MeasuredAlignmentDto>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private void AlignmentFileDtoSerializeHandler(Utf8JsonWriter writer, AlignmentFileDto? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_containers);
		ListMeasuredAlignmentDtoSerializeHandler(writer, value.Containers);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] AlignmentFileDtoCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "Containers",
				ParameterType = typeof(List<MeasuredAlignmentDto>),
				Position = 0,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<MeasuredAlignment> Create_MeasuredAlignment(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MeasuredAlignment> jsonTypeInfo))
		{
			JsonObjectInfoValues<MeasuredAlignment> objectInfo = new JsonObjectInfoValues<MeasuredAlignment>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MeasuredAlignment
				{
					Container = (string)args[0],
					Samples = (int)args[1],
					ResidualMetres = (double)args[2],
					CentreXKm = (double)args[3],
					CentreYKm = (double)args[4],
					CentreZKm = (double)args[5],
					CentreOffsetMetres = (double)args[6],
					CentreSpreadMetres = (double)args[7],
					PhaseOffsetDegrees = (double)args[8],
					ThirdsAgreeMetres = (double)args[9],
					DriftDegrees = (double)args[10],
					MeasuredUtc = (DateTime)args[11],
					DataVersion = (string)args[12]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MeasuredAlignmentPropInit(options),
				ConstructorParameterMetadataInitializer = MeasuredAlignmentCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MeasuredAlignment).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MeasuredAlignmentSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MeasuredAlignmentPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).Container,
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
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("Container", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).Samples,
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
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("Samples", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double> propertyInfo3 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).ResidualMetres,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResidualMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("ResidualMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double> propertyInfo4 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).CentreXKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreXKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("CentreXKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double> propertyInfo5 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).CentreYKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreYKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("CentreYKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double> propertyInfo6 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).CentreZKm,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreZKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("CentreZKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<double> propertyInfo7 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).CentreOffsetMetres,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreOffsetMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("CentreOffsetMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double> propertyInfo8 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).CentreSpreadMetres,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreSpreadMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("CentreSpreadMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<double> propertyInfo9 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).PhaseOffsetDegrees,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PhaseOffsetDegrees",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("PhaseOffsetDegrees", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<double> propertyInfo10 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).ThirdsAgreeMetres,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ThirdsAgreeMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("ThirdsAgreeMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<double> propertyInfo11 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).DriftDegrees,
			Setter = (object obj, double value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DriftDegrees",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("DriftDegrees", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<DateTime> propertyInfo12 = new JsonPropertyInfoValues<DateTime>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).MeasuredUtc,
			Setter = (object obj, DateTime value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MeasuredUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("MeasuredUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignment),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignment)obj).DataVersion,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignment).GetProperty("DataVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		return array;
	}

	private void MeasuredAlignmentSerializeHandler(Utf8JsonWriter writer, MeasuredAlignment? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_container, value.Container);
		writer.WriteNumber(PropName_samples, value.Samples);
		writer.WriteNumber(PropName_residualMetres, value.ResidualMetres);
		writer.WriteNumber(PropName_centreXKm, value.CentreXKm);
		writer.WriteNumber(PropName_centreYKm, value.CentreYKm);
		writer.WriteNumber(PropName_centreZKm, value.CentreZKm);
		writer.WriteNumber(PropName_centreOffsetMetres, value.CentreOffsetMetres);
		writer.WriteNumber(PropName_centreSpreadMetres, value.CentreSpreadMetres);
		writer.WriteNumber(PropName_phaseOffsetDegrees, value.PhaseOffsetDegrees);
		writer.WriteNumber(PropName_thirdsAgreeMetres, value.ThirdsAgreeMetres);
		writer.WriteNumber(PropName_driftDegrees, value.DriftDegrees);
		writer.WriteString(PropName_measuredUtc, value.MeasuredUtc);
		writer.WriteString(PropName_dataVersion, value.DataVersion);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MeasuredAlignmentCtorParamInit()
	{
		return new JsonParameterInfoValues[13]
		{
			new JsonParameterInfoValues
			{
				Name = "Container",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Samples",
				ParameterType = typeof(int),
				Position = 1,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ResidualMetres",
				ParameterType = typeof(double),
				Position = 2,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreXKm",
				ParameterType = typeof(double),
				Position = 3,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreYKm",
				ParameterType = typeof(double),
				Position = 4,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreZKm",
				ParameterType = typeof(double),
				Position = 5,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreOffsetMetres",
				ParameterType = typeof(double),
				Position = 6,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreSpreadMetres",
				ParameterType = typeof(double),
				Position = 7,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "PhaseOffsetDegrees",
				ParameterType = typeof(double),
				Position = 8,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ThirdsAgreeMetres",
				ParameterType = typeof(double),
				Position = 9,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DriftDegrees",
				ParameterType = typeof(double),
				Position = 10,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MeasuredUtc",
				ParameterType = typeof(DateTime),
				Position = 11,
				IsNullable = false,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DataVersion",
				ParameterType = typeof(string),
				Position = 12,
				IsNullable = false,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<MeasuredAlignmentDto> Create_MeasuredAlignmentDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MeasuredAlignmentDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<MeasuredAlignmentDto> objectInfo = new JsonObjectInfoValues<MeasuredAlignmentDto>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MeasuredAlignmentDto
				{
					Container = (string)args[0],
					Samples = (int?)args[1],
					ResidualMetres = (double?)args[2],
					CentreXKm = (double?)args[3],
					CentreYKm = (double?)args[4],
					CentreZKm = (double?)args[5],
					CentreOffsetMetres = (double?)args[6],
					CentreSpreadMetres = (double?)args[7],
					PhaseOffsetDegrees = (double?)args[8],
					ThirdsAgreeMetres = (double?)args[9],
					DriftDegrees = (double?)args[10],
					MeasuredUtc = (DateTime?)args[11],
					DataVersion = (string)args[12]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => MeasuredAlignmentDtoPropInit(options),
				ConstructorParameterMetadataInitializer = MeasuredAlignmentDtoCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MeasuredAlignmentDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MeasuredAlignmentDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).Container,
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
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("Container", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).Samples,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Samples",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("Samples", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double?> propertyInfo3 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).ResidualMetres,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResidualMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("ResidualMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double?> propertyInfo4 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).CentreXKm,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreXKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("CentreXKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double?> propertyInfo5 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).CentreYKm,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreYKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("CentreYKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double?> propertyInfo6 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).CentreZKm,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreZKm",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("CentreZKm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<double?> propertyInfo7 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).CentreOffsetMetres,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreOffsetMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("CentreOffsetMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<double?> propertyInfo8 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).CentreSpreadMetres,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CentreSpreadMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("CentreSpreadMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<double?> propertyInfo9 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).PhaseOffsetDegrees,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PhaseOffsetDegrees",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("PhaseOffsetDegrees", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<double?> propertyInfo10 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).ThirdsAgreeMetres,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ThirdsAgreeMetres",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("ThirdsAgreeMetres", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<double?> propertyInfo11 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).DriftDegrees,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DriftDegrees",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("DriftDegrees", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(double?), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<DateTime?> propertyInfo12 = new JsonPropertyInfoValues<DateTime?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).MeasuredUtc,
			Setter = (object obj, DateTime? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MeasuredUtc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("MeasuredUtc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTime?), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MeasuredAlignmentDto),
			Converter = null,
			Getter = (object obj) => ((MeasuredAlignmentDto)obj).DataVersion,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MeasuredAlignmentDto).GetProperty("DataVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		return array;
	}

	private void MeasuredAlignmentDtoSerializeHandler(Utf8JsonWriter writer, MeasuredAlignmentDto? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_container, value.Container);
		writer.WritePropertyName(PropName_samples);
		JsonSerializer.Serialize(writer, value.Samples, NullableInt32);
		writer.WritePropertyName(PropName_residualMetres);
		JsonSerializer.Serialize(writer, value.ResidualMetres, NullableDouble);
		writer.WritePropertyName(PropName_centreXKm);
		JsonSerializer.Serialize(writer, value.CentreXKm, NullableDouble);
		writer.WritePropertyName(PropName_centreYKm);
		JsonSerializer.Serialize(writer, value.CentreYKm, NullableDouble);
		writer.WritePropertyName(PropName_centreZKm);
		JsonSerializer.Serialize(writer, value.CentreZKm, NullableDouble);
		writer.WritePropertyName(PropName_centreOffsetMetres);
		JsonSerializer.Serialize(writer, value.CentreOffsetMetres, NullableDouble);
		writer.WritePropertyName(PropName_centreSpreadMetres);
		JsonSerializer.Serialize(writer, value.CentreSpreadMetres, NullableDouble);
		writer.WritePropertyName(PropName_phaseOffsetDegrees);
		JsonSerializer.Serialize(writer, value.PhaseOffsetDegrees, NullableDouble);
		writer.WritePropertyName(PropName_thirdsAgreeMetres);
		JsonSerializer.Serialize(writer, value.ThirdsAgreeMetres, NullableDouble);
		writer.WritePropertyName(PropName_driftDegrees);
		JsonSerializer.Serialize(writer, value.DriftDegrees, NullableDouble);
		writer.WritePropertyName(PropName_measuredUtc);
		JsonSerializer.Serialize(writer, value.MeasuredUtc, NullableDateTime);
		writer.WriteString(PropName_dataVersion, value.DataVersion);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] MeasuredAlignmentDtoCtorParamInit()
	{
		return new JsonParameterInfoValues[13]
		{
			new JsonParameterInfoValues
			{
				Name = "Container",
				ParameterType = typeof(string),
				Position = 0,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "Samples",
				ParameterType = typeof(int?),
				Position = 1,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ResidualMetres",
				ParameterType = typeof(double?),
				Position = 2,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreXKm",
				ParameterType = typeof(double?),
				Position = 3,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreYKm",
				ParameterType = typeof(double?),
				Position = 4,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreZKm",
				ParameterType = typeof(double?),
				Position = 5,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreOffsetMetres",
				ParameterType = typeof(double?),
				Position = 6,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "CentreSpreadMetres",
				ParameterType = typeof(double?),
				Position = 7,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "PhaseOffsetDegrees",
				ParameterType = typeof(double?),
				Position = 8,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "ThirdsAgreeMetres",
				ParameterType = typeof(double?),
				Position = 9,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DriftDegrees",
				ParameterType = typeof(double?),
				Position = 10,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "MeasuredUtc",
				ParameterType = typeof(DateTime?),
				Position = 11,
				IsNullable = true,
				IsMemberInitializer = true
			},
			new JsonParameterInfoValues
			{
				Name = "DataVersion",
				ParameterType = typeof(string),
				Position = 12,
				IsNullable = true,
				IsMemberInitializer = true
			}
		};
	}

	private JsonTypeInfo<List<MeasuredAlignment>> Create_ListMeasuredAlignment(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<MeasuredAlignment>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<MeasuredAlignment>> collectionInfo = new JsonCollectionInfoValues<List<MeasuredAlignment>>
			{
				ObjectCreator = () => new List<MeasuredAlignment>(),
				SerializeHandler = ListMeasuredAlignmentSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<MeasuredAlignment>, MeasuredAlignment>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListMeasuredAlignmentSerializeHandler(Utf8JsonWriter writer, List<MeasuredAlignment>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			MeasuredAlignmentSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<MeasuredAlignmentDto>> Create_ListMeasuredAlignmentDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<MeasuredAlignmentDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<MeasuredAlignmentDto>> collectionInfo = new JsonCollectionInfoValues<List<MeasuredAlignmentDto>>
			{
				ObjectCreator = () => new List<MeasuredAlignmentDto>(),
				SerializeHandler = ListMeasuredAlignmentDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<MeasuredAlignmentDto>, MeasuredAlignmentDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListMeasuredAlignmentDtoSerializeHandler(Utf8JsonWriter writer, List<MeasuredAlignmentDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			MeasuredAlignmentDtoSerializeHandler(writer, value[i]);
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

	public AlignmentJsonContext(JsonSerializerOptions options)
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
		if (type == typeof(AlignmentFile))
		{
			return Create_AlignmentFile(options);
		}
		if (type == typeof(AlignmentFileDto))
		{
			return Create_AlignmentFileDto(options);
		}
		if (type == typeof(MeasuredAlignment))
		{
			return Create_MeasuredAlignment(options);
		}
		if (type == typeof(MeasuredAlignmentDto))
		{
			return Create_MeasuredAlignmentDto(options);
		}
		if (type == typeof(List<MeasuredAlignment>))
		{
			return Create_ListMeasuredAlignment(options);
		}
		if (type == typeof(List<MeasuredAlignmentDto>))
		{
			return Create_ListMeasuredAlignmentDto(options);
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
