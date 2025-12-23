using System.Text.Json;
using System.Text.Json.Serialization;

namespace QWeather.NET.Core.Serialization;

/// <summary>
/// JSON序列化选项提供器
/// </summary>
public static class JsonSerializerOptionsProvider
{
    private static JsonSerializerOptions? _default;

    /// <summary>
    /// 获取默认的JSON序列化选项
    /// </summary>
    public static JsonSerializerOptions Default => _default ??= CreateDefault();

    /// <summary>
    /// 创建默认的JSON序列化选项
    /// </summary>
    private static JsonSerializerOptions CreateDefault()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        // 添加自定义转换器
        options.Converters.Add(new DateTimeConverter());
        options.Converters.Add(new DateOnlyConverter());
        options.Converters.Add(new TimeOnlyConverter());
        options.Converters.Add(new BooleanStringConverter());

        return options;
    }
}

/// <summary>
/// DateTime转换器 - 支持ISO 8601格式
/// </summary>
public sealed class DateTimeConverter : JsonConverter<DateTime>
{
    private static readonly string[] Formats =
    [
        "yyyy-MM-ddTHH:mm:sszzz",
        "yyyy-MM-ddTHH:mmzzz",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd",
        "yyyyMMddHHmm"
    ];

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
        {
            return default;
        }

        foreach (var format in Formats)
        {
            if (DateTime.TryParseExact(value, format, null,
                System.Globalization.DateTimeStyles.None, out var result))
            {
                return result;
            }
        }

        if (DateTime.TryParse(value, out var parsed))
        {
            return parsed;
        }

        return default;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:sszzz"));
    }
}

/// <summary>
/// DateOnly转换器
/// </summary>
public sealed class DateOnlyConverter : JsonConverter<DateOnly>
{
    private const string Format = "yyyy-MM-dd";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
        {
            return default;
        }

        if (DateOnly.TryParseExact(value, Format, out var result))
        {
            return result;
        }

        if (DateOnly.TryParse(value, out var parsed))
        {
            return parsed;
        }

        return default;
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format));
    }
}

/// <summary>
/// TimeOnly转换器
/// </summary>
public sealed class TimeOnlyConverter : JsonConverter<TimeOnly>
{
    private static readonly string[] Formats = ["HH:mm", "HH:mm:ss"];

    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
        {
            return default;
        }

        foreach (var format in Formats)
        {
            if (TimeOnly.TryParseExact(value, format, out var result))
            {
                return result;
            }
        }

        if (TimeOnly.TryParse(value, out var parsed))
        {
            return parsed;
        }

        return default;
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("HH:mm"));
    }
}

/// <summary>
/// 布尔值字符串转换器 - 支持 "0"/"1" 格式
/// </summary>
public sealed class BooleanStringConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.String => reader.GetString() is "1" or "true" or "True",
            JsonTokenType.Number => reader.GetInt32() == 1,
            _ => false
        };
    }

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
    {
        writer.WriteBooleanValue(value);
    }
}
