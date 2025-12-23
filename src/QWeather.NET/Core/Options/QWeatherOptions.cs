namespace QWeather.NET.Core.Options;

/// <summary>
/// 和风天气SDK配置选项
/// </summary>
public sealed class QWeatherOptions
{
    /// <summary>
    /// 配置节名称
    /// </summary>
    public const string SectionName = "QWeather";

    /// <summary>
    /// API密钥（必需）
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// API主机地址
    /// </summary>
    /// <remarks>
    /// 免费订阅使用 devapi.qweather.com
    /// 付费订阅使用 api.qweather.com
    /// </remarks>
    public string ApiHost { get; set; } = "devapi.qweather.com";

    /// <summary>
    /// GEO API主机地址
    /// </summary>
    public string GeoApiHost { get; set; } = "geoapi.qweather.com";

    /// <summary>
    /// 是否使用HTTPS
    /// </summary>
    public bool UseHttps { get; set; } = true;

    /// <summary>
    /// 默认语言
    /// </summary>
    public Language DefaultLanguage { get; set; } = Language.ZhHans;

    /// <summary>
    /// 默认单位
    /// </summary>
    public Unit DefaultUnit { get; set; } = Unit.Metric;

    /// <summary>
    /// 请求超时时间
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// 是否启用GZip压缩
    /// </summary>
    public bool EnableGzip { get; set; } = true;

    /// <summary>
    /// 获取API基础URL
    /// </summary>
    public string GetApiBaseUrl() =>
        $"{(UseHttps ? "https" : "http")}://{ApiHost}";

    /// <summary>
    /// 获取GEO API基础URL
    /// </summary>
    public string GetGeoApiBaseUrl() =>
        $"{(UseHttps ? "https" : "http")}://{GeoApiHost}";
}

/// <summary>
/// 语言枚举
/// </summary>
public enum Language
{
    /// <summary>
    /// 简体中文
    /// </summary>
    ZhHans,

    /// <summary>
    /// 繁体中文
    /// </summary>
    ZhHant,

    /// <summary>
    /// 英文
    /// </summary>
    En,

    /// <summary>
    /// 德语
    /// </summary>
    De,

    /// <summary>
    /// 西班牙语
    /// </summary>
    Es,

    /// <summary>
    /// 法语
    /// </summary>
    Fr,

    /// <summary>
    /// 意大利语
    /// </summary>
    It,

    /// <summary>
    /// 日语
    /// </summary>
    Ja,

    /// <summary>
    /// 韩语
    /// </summary>
    Ko,

    /// <summary>
    /// 俄语
    /// </summary>
    Ru,

    /// <summary>
    /// 印地语
    /// </summary>
    Hi,

    /// <summary>
    /// 泰语
    /// </summary>
    Th,

    /// <summary>
    /// 阿拉伯语
    /// </summary>
    Ar,

    /// <summary>
    /// 葡萄牙语
    /// </summary>
    Pt,

    /// <summary>
    /// 荷兰语
    /// </summary>
    Nl,

    /// <summary>
    /// 希腊语
    /// </summary>
    El,

    /// <summary>
    /// 拉丁语
    /// </summary>
    La,

    /// <summary>
    /// 瑞典语
    /// </summary>
    Sv,

    /// <summary>
    /// 印尼语
    /// </summary>
    Id,

    /// <summary>
    /// 波兰语
    /// </summary>
    Pl,

    /// <summary>
    /// 土耳其语
    /// </summary>
    Tr,

    /// <summary>
    /// 捷克语
    /// </summary>
    Cs,

    /// <summary>
    /// 爱沙尼亚语
    /// </summary>
    Et,

    /// <summary>
    /// 越南语
    /// </summary>
    Vi,

    /// <summary>
    /// 菲律宾语
    /// </summary>
    Fil,

    /// <summary>
    /// 芬兰语
    /// </summary>
    Fi,

    /// <summary>
    /// 希伯来语
    /// </summary>
    He,

    /// <summary>
    /// 冰岛语
    /// </summary>
    Is,

    /// <summary>
    /// 挪威语
    /// </summary>
    Nb
}

/// <summary>
/// 单位枚举
/// </summary>
public enum Unit
{
    /// <summary>
    /// 公制单位（默认）
    /// </summary>
    Metric,

    /// <summary>
    /// 英制单位
    /// </summary>
    Imperial
}
