using System.Text.Json.Serialization;
using QWeather.NET.Models.Common;

namespace QWeather.NET.Models.Warning;

/// <summary>
///     天气预警响应
/// </summary>
public record WeatherWarningResponse : QWeatherResponse
{
    /// <summary>
    ///     预警列表
    /// </summary>
    [JsonPropertyName("warning")]
    public IReadOnlyList<WeatherWarning> Warning { get; init; } = [];
}

/// <summary>
///     天气预警数据
/// </summary>
public record WeatherWarning
{
    /// <summary>
    ///     预警ID
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>
    ///     预警发布单位
    /// </summary>
    [JsonPropertyName("sender")]
    public string? Sender { get; init; }

    /// <summary>
    ///     预警发布时间
    /// </summary>
    [JsonPropertyName("pubTime")]
    public DateTime PubTime { get; init; }

    /// <summary>
    ///     预警标题
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    /// <summary>
    ///     预警开始时间
    /// </summary>
    [JsonPropertyName("startTime")]
    public DateTime? StartTime { get; init; }

    /// <summary>
    ///     预警结束时间
    /// </summary>
    [JsonPropertyName("endTime")]
    public DateTime? EndTime { get; init; }

    /// <summary>
    ///     预警状态
    /// </summary>
    /// <remarks>
    ///     active: 预警中
    ///     update: 预警信息更新
    ///     cancel: 取消预警
    /// </remarks>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    ///     预警等级
    /// </summary>
    [JsonPropertyName("level")]
    public string? Level { get; init; }

    /// <summary>
    ///     预警严重等级
    /// </summary>
    [JsonPropertyName("severity")]
    public string? Severity { get; init; }

    /// <summary>
    ///     预警严重等级颜色
    /// </summary>
    [JsonPropertyName("severityColor")]
    public string? SeverityColor { get; init; }

    /// <summary>
    ///     预警类型ID
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    ///     预警类型名称
    /// </summary>
    [JsonPropertyName("typeName")]
    public string? TypeName { get; init; }

    /// <summary>
    ///     预警紧迫程度
    /// </summary>
    [JsonPropertyName("urgency")]
    public string? Urgency { get; init; }

    /// <summary>
    ///     预警确定性
    /// </summary>
    [JsonPropertyName("certainty")]
    public string? Certainty { get; init; }

    /// <summary>
    ///     预警详细文字描述
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    ///     与本条预警相关联的预警ID
    /// </summary>
    [JsonPropertyName("related")]
    public string? Related { get; init; }
}
