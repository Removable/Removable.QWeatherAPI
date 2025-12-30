using System.Text.Json.Serialization;
using QWeather.NET.Models.Common;

namespace QWeather.NET.Models.Geo;

/// <summary>
///     城市搜索响应
/// </summary>
public record CityLookupResponse : QWeatherResponse
{
    /// <summary>
    ///     城市列表
    /// </summary>
    [JsonPropertyName("location")]
    public IReadOnlyList<CityInfo> Location { get; init; } = [];
}

/// <summary>
///     热门城市响应
/// </summary>
public record TopCityResponse : QWeatherResponse
{
    /// <summary>
    ///     热门城市列表
    /// </summary>
    [JsonPropertyName("topCityList")]
    public IReadOnlyList<CityInfo> TopCityList { get; init; } = [];
}

/// <summary>
///     城市信息
/// </summary>
public record CityInfo
{
    /// <summary>
    ///     地区/城市名称
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市ID
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市纬度
    /// </summary>
    [JsonPropertyName("lat")]
    public string Lat { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市经度
    /// </summary>
    [JsonPropertyName("lon")]
    public string Lon { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市的上级行政区划名称
    /// </summary>
    [JsonPropertyName("adm2")]
    public string Adm2 { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市所属一级行政区域
    /// </summary>
    [JsonPropertyName("adm1")]
    public string Adm1 { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市所属国家名称
    /// </summary>
    [JsonPropertyName("country")]
    public string Country { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市所在时区
    /// </summary>
    [JsonPropertyName("tz")]
    public string Tz { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市目前与UTC时间偏移的小时数
    /// </summary>
    [JsonPropertyName("utcOffset")]
    public string UtcOffset { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市是否当前处于夏令时
    /// </summary>
    [JsonPropertyName("isDst")]
    public string IsDst { get; init; } = string.Empty;

    /// <summary>
    ///     地区/城市的属性
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    ///     地区评分
    /// </summary>
    [JsonPropertyName("rank")]
    public string Rank { get; init; } = string.Empty;

    /// <summary>
    ///     该地区的天气预报网页链接
    /// </summary>
    [JsonPropertyName("fxLink")]
    public string? FxLink { get; init; }
}
