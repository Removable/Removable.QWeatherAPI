using System.Text.Json.Serialization;

namespace QWeather.NET.Models.Common;

/// <summary>
///     和风天气API响应基类
/// </summary>
public abstract record QWeatherResponse
{
    /// <summary>
    ///     API状态码
    /// </summary>
    /// <remarks>
    ///     200: 请求成功
    ///     204: 请求成功但没有数据
    ///     400: 请求错误
    ///     401: 认证失败
    ///     402: 超过访问次数或余额不足
    ///     403: 无访问权限
    ///     404: 数据或地区不存在
    ///     429: 超过QPM限制
    ///     500: 服务器错误
    /// </remarks>
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    /// <summary>
    ///     当前API的最近更新时间
    /// </summary>
    [JsonPropertyName("updateTime")]
    public DateTime? UpdateTime { get; init; }

    /// <summary>
    ///     当前数据的响应式页面
    /// </summary>
    [JsonPropertyName("fxLink")]
    public string? FxLink { get; init; }

    /// <summary>
    ///     请求是否成功
    /// </summary>
    [JsonIgnore]
    public bool IsSuccess => Code is "200" or "204";

    /// <summary>
    ///     请求是否无数据
    /// </summary>
    [JsonIgnore]
    public bool IsNoData => Code == "204";
}

/// <summary>
///     引用信息
/// </summary>
public record ReferInfo
{
    /// <summary>
    ///     数据来源
    /// </summary>
    [JsonPropertyName("sources")]
    public IReadOnlyList<string>? Sources { get; init; }

    /// <summary>
    ///     数据许可
    /// </summary>
    [JsonPropertyName("license")]
    public IReadOnlyList<string>? License { get; init; }
}
