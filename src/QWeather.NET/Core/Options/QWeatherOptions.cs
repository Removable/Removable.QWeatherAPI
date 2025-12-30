namespace QWeather.NET.Core.Options;

/// <summary>
///     和风天气SDK配置选项
/// </summary>
public sealed class QWeatherOptions
{
    /// <summary>
    ///     配置节名称
    /// </summary>
    public const string SectionName = "QWeather";

    /// <summary>
    ///     凭据ID (JWT Header中的kid)
    /// </summary>
    /// <remarks>
    ///     可在和风天气控制台项目管理中查看
    /// </remarks>
    public string CredentialId { get; set; } = string.Empty;

    /// <summary>
    ///     项目ID (JWT Payload中的sub)
    /// </summary>
    /// <remarks>
    ///     可在和风天气控制台项目管理中查看
    /// </remarks>
    public string ProjectId { get; set; } = string.Empty;

    /// <summary>
    ///     Ed25519私钥 (PEM格式字符串)
    /// </summary>
    /// <remarks>
    ///     PrivateKey 和 PrivateKeyPath 二选一
    /// </remarks>
    public string? PrivateKey { get; set; }

    /// <summary>
    ///     Ed25519私钥文件路径
    /// </summary>
    /// <remarks>
    ///     PrivateKey 和 PrivateKeyPath 二选一
    /// </remarks>
    public string? PrivateKeyPath { get; set; }

    /// <summary>
    ///     JWT有效期
    /// </summary>
    /// <remarks>
    ///     默认15分钟，最长不超过24小时(86400秒)
    /// </remarks>
    public TimeSpan JwtExpiration { get; set; } = TimeSpan.FromMinutes(15);

    /// <summary>
    ///     API主机地址
    /// </summary>
    /// <remarks>
    ///     免费订阅使用 devapi.qweather.com
    ///     付费订阅使用 api.qweather.com
    /// </remarks>
    public string ApiHost { get; set; } = "devapi.qweather.com";

    /// <summary>
    ///     GEO API主机地址
    /// </summary>
    public string GeoApiHost { get; set; } = "geoapi.qweather.com";

    /// <summary>
    ///     是否使用HTTPS
    /// </summary>
    public bool UseHttps { get; set; } = true;

    /// <summary>
    ///     默认语言
    /// </summary>
    public Language DefaultLanguage { get; set; } = Language.ZhHans;

    /// <summary>
    ///     默认单位
    /// </summary>
    public Unit DefaultUnit { get; set; } = Unit.Metric;

    /// <summary>
    ///     请求超时时间
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    ///     是否启用GZip压缩
    /// </summary>
    public bool EnableGzip { get; set; } = true;

    /// <summary>
    ///     获取API基础URL
    /// </summary>
    public string GetApiBaseUrl() =>
        $"{(UseHttps ? "https" : "http")}://{ApiHost}";

    /// <summary>
    ///     获取GEO API基础URL
    /// </summary>
    public string GetGeoApiBaseUrl() =>
        $"{(UseHttps ? "https" : "http")}://{GeoApiHost}";
}
