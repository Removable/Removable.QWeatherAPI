using System.Text.Json.Serialization;
using QWeather.NET.Models.Common;

namespace QWeather.NET.Models.Weather;

/// <summary>
///     每日天气预报响应
/// </summary>
public record WeatherDailyResponse : QWeatherResponse
{
    /// <summary>
    ///     每日天气预报列表
    /// </summary>
    [JsonPropertyName("daily")]
    public IReadOnlyList<WeatherDaily> Daily { get; init; } = [];
}

/// <summary>
///     每日天气预报数据
/// </summary>
public record WeatherDaily
{
    /// <summary>
    ///     预报日期
    /// </summary>
    [JsonPropertyName("fxDate")]
    public DateOnly FxDate { get; init; }

    /// <summary>
    ///     日出时间
    /// </summary>
    [JsonPropertyName("sunrise")]
    public string? Sunrise { get; init; }

    /// <summary>
    ///     日落时间
    /// </summary>
    [JsonPropertyName("sunset")]
    public string? Sunset { get; init; }

    /// <summary>
    ///     月升时间
    /// </summary>
    [JsonPropertyName("moonrise")]
    public string? Moonrise { get; init; }

    /// <summary>
    ///     月落时间
    /// </summary>
    [JsonPropertyName("moonset")]
    public string? Moonset { get; init; }

    /// <summary>
    ///     月相名称
    /// </summary>
    [JsonPropertyName("moonPhase")]
    public string? MoonPhase { get; init; }

    /// <summary>
    ///     月相图标代码
    /// </summary>
    [JsonPropertyName("moonPhaseIcon")]
    public string? MoonPhaseIcon { get; init; }

    /// <summary>
    ///     最高温度
    /// </summary>
    [JsonPropertyName("tempMax")]
    public string TempMax { get; init; } = string.Empty;

    /// <summary>
    ///     最低温度
    /// </summary>
    [JsonPropertyName("tempMin")]
    public string TempMin { get; init; } = string.Empty;

    /// <summary>
    ///     白天天气状况图标代码
    /// </summary>
    [JsonPropertyName("iconDay")]
    public string IconDay { get; init; } = string.Empty;

    /// <summary>
    ///     白天天气状况文字描述
    /// </summary>
    [JsonPropertyName("textDay")]
    public string TextDay { get; init; } = string.Empty;

    /// <summary>
    ///     夜间天气状况图标代码
    /// </summary>
    [JsonPropertyName("iconNight")]
    public string IconNight { get; init; } = string.Empty;

    /// <summary>
    ///     夜间天气状况文字描述
    /// </summary>
    [JsonPropertyName("textNight")]
    public string TextNight { get; init; } = string.Empty;

    /// <summary>
    ///     白天风向360角度
    /// </summary>
    [JsonPropertyName("wind360Day")]
    public string Wind360Day { get; init; } = string.Empty;

    /// <summary>
    ///     白天风向
    /// </summary>
    [JsonPropertyName("windDirDay")]
    public string WindDirDay { get; init; } = string.Empty;

    /// <summary>
    ///     白天风力等级
    /// </summary>
    [JsonPropertyName("windScaleDay")]
    public string WindScaleDay { get; init; } = string.Empty;

    /// <summary>
    ///     白天风速
    /// </summary>
    [JsonPropertyName("windSpeedDay")]
    public string WindSpeedDay { get; init; } = string.Empty;

    /// <summary>
    ///     夜间风向360角度
    /// </summary>
    [JsonPropertyName("wind360Night")]
    public string Wind360Night { get; init; } = string.Empty;

    /// <summary>
    ///     夜间风向
    /// </summary>
    [JsonPropertyName("windDirNight")]
    public string WindDirNight { get; init; } = string.Empty;

    /// <summary>
    ///     夜间风力等级
    /// </summary>
    [JsonPropertyName("windScaleNight")]
    public string WindScaleNight { get; init; } = string.Empty;

    /// <summary>
    ///     夜间风速
    /// </summary>
    [JsonPropertyName("windSpeedNight")]
    public string WindSpeedNight { get; init; } = string.Empty;

    /// <summary>
    ///     相对湿度
    /// </summary>
    [JsonPropertyName("humidity")]
    public string Humidity { get; init; } = string.Empty;

    /// <summary>
    ///     当天总降水量
    /// </summary>
    [JsonPropertyName("precip")]
    public string Precip { get; init; } = string.Empty;

    /// <summary>
    ///     大气压强
    /// </summary>
    [JsonPropertyName("pressure")]
    public string Pressure { get; init; } = string.Empty;

    /// <summary>
    ///     能见度
    /// </summary>
    [JsonPropertyName("vis")]
    public string Vis { get; init; } = string.Empty;

    /// <summary>
    ///     云量
    /// </summary>
    [JsonPropertyName("cloud")]
    public string? Cloud { get; init; }

    /// <summary>
    ///     紫外线强度指数
    /// </summary>
    [JsonPropertyName("uvIndex")]
    public string? UvIndex { get; init; }
}
