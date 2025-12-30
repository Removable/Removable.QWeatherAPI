using System.Text.Json.Serialization;
using QWeather.NET.Models.Common;

namespace QWeather.NET.Models.Weather;

/// <summary>
///     实时天气响应
/// </summary>
public record WeatherNowResponse : QWeatherResponse
{
    /// <summary>
    ///     实时天气数据
    /// </summary>
    [JsonPropertyName("now")]
    public WeatherNow? Now { get; init; }
}

/// <summary>
///     实时天气数据
/// </summary>
public record WeatherNow
{
    /// <summary>
    ///     数据观测时间
    /// </summary>
    [JsonPropertyName("obsTime")]
    public DateTime ObsTime { get; init; }

    /// <summary>
    ///     温度，默认单位：摄氏度
    /// </summary>
    [JsonPropertyName("temp")]
    public string Temp { get; init; } = string.Empty;

    /// <summary>
    ///     体感温度，默认单位：摄氏度
    /// </summary>
    [JsonPropertyName("feelsLike")]
    public string FeelsLike { get; init; } = string.Empty;

    /// <summary>
    ///     天气状况图标代码
    /// </summary>
    [JsonPropertyName("icon")]
    public string Icon { get; init; } = string.Empty;

    /// <summary>
    ///     天气状况文字描述
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;

    /// <summary>
    ///     风向360角度
    /// </summary>
    [JsonPropertyName("wind360")]
    public string Wind360 { get; init; } = string.Empty;

    /// <summary>
    ///     风向
    /// </summary>
    [JsonPropertyName("windDir")]
    public string WindDir { get; init; } = string.Empty;

    /// <summary>
    ///     风力等级
    /// </summary>
    [JsonPropertyName("windScale")]
    public string WindScale { get; init; } = string.Empty;

    /// <summary>
    ///     风速，公里/小时
    /// </summary>
    [JsonPropertyName("windSpeed")]
    public string WindSpeed { get; init; } = string.Empty;

    /// <summary>
    ///     相对湿度，百分比数值
    /// </summary>
    [JsonPropertyName("humidity")]
    public string Humidity { get; init; } = string.Empty;

    /// <summary>
    ///     当前小时累计降水量，默认单位：毫米
    /// </summary>
    [JsonPropertyName("precip")]
    public string Precip { get; init; } = string.Empty;

    /// <summary>
    ///     大气压强，默认单位：百帕
    /// </summary>
    [JsonPropertyName("pressure")]
    public string Pressure { get; init; } = string.Empty;

    /// <summary>
    ///     能见度，默认单位：公里
    /// </summary>
    [JsonPropertyName("vis")]
    public string Vis { get; init; } = string.Empty;

    /// <summary>
    ///     云量，百分比数值
    /// </summary>
    [JsonPropertyName("cloud")]
    public string? Cloud { get; init; }

    /// <summary>
    ///     露点温度
    /// </summary>
    [JsonPropertyName("dew")]
    public string? Dew { get; init; }
}
