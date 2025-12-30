using System.Text.Json.Serialization;
using QWeather.NET.Models.Geo;
using QWeather.NET.Models.Warning;
using QWeather.NET.Models.Weather;

namespace QWeather.NET.Core.Serialization;

/// <summary>
///     QWeather JSON 序列化上下文 (Source Generator)
/// </summary>
/// <remarks>
///     使用 Source Generator 提供编译时生成的序列化器，避免运行时反射，
///     提升序列化/反序列化性能并支持 AOT 编译。
/// </remarks>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    WriteIndented = false,
    AllowTrailingCommas = true,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(WeatherNowResponse))]
[JsonSerializable(typeof(WeatherDailyResponse))]
[JsonSerializable(typeof(WeatherHourlyResponse))]
[JsonSerializable(typeof(WeatherWarningResponse))]
[JsonSerializable(typeof(CityLookupResponse))]
[JsonSerializable(typeof(TopCityResponse))]
public partial class QWeatherJsonContext : JsonSerializerContext
{
}
