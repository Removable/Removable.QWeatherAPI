using System.Text.Json.Serialization;
using QWeather.NET.Models.Common;

namespace QWeather.NET.Models.Weather;

/// <summary>
///     逐小时天气预报响应
/// </summary>
public record WeatherHourlyResponse : QWeatherResponse
{
    /// <summary>
    ///     逐小时天气预报列表
    /// </summary>
    [JsonPropertyName("hourly")]
    public IReadOnlyList<WeatherHourly> Hourly { get; init; } = [];
}

/// <summary>
///     逐小时天气预报数据
/// </summary>
public record WeatherHourly
{
    /// <summary>
    ///     预报时间
    /// </summary>
    [JsonPropertyName("fxTime")]
    public DateTime FxTime { get; init; }

    /// <summary>
    ///     温度
    /// </summary>
    [JsonPropertyName("temp")]
    public string Temp { get; init; } = string.Empty;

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
    ///     风速
    /// </summary>
    [JsonPropertyName("windSpeed")]
    public string WindSpeed { get; init; } = string.Empty;

    /// <summary>
    ///     相对湿度
    /// </summary>
    [JsonPropertyName("humidity")]
    public string Humidity { get; init; } = string.Empty;

    /// <summary>
    ///     当前小时累计降水量
    /// </summary>
    [JsonPropertyName("precip")]
    public string Precip { get; init; } = string.Empty;

    /// <summary>
    ///     逐小时预报降水概率
    /// </summary>
    [JsonPropertyName("pop")]
    public string? Pop { get; init; }

    /// <summary>
    ///     大气压强
    /// </summary>
    [JsonPropertyName("pressure")]
    public string Pressure { get; init; } = string.Empty;

    /// <summary>
    ///     云量
    /// </summary>
    [JsonPropertyName("cloud")]
    public string? Cloud { get; init; }

    /// <summary>
    ///     露点温度
    /// </summary>
    [JsonPropertyName("dew")]
    public string? Dew { get; init; }
}
