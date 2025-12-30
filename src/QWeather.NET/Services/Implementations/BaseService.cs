using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Common;

namespace QWeather.NET.Services.Implementations;

/// <summary>
///     服务基类，提供通用功能
/// </summary>
public abstract class BaseService
{
    /// <summary>
    ///     HTTP客户端
    /// </summary>
    private readonly IQWeatherHttpClient _httpClient;

    /// <summary>
    ///     日志记录器
    /// </summary>
    private readonly ILogger? _logger;

    /// <summary>
    ///     配置选项
    /// </summary>
    private readonly QWeatherOptions _options;

    /// <summary>
    ///     创建BaseService实例
    /// </summary>
    protected BaseService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        ILogger? logger = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger;
    }

    /// <summary>
    ///     获取HTTP客户端
    /// </summary>
    protected IQWeatherHttpClient HttpClient => _httpClient;

    /// <summary>
    ///     获取配置选项
    /// </summary>
    protected QWeatherOptions Options => _options;

    /// <summary>
    ///     获取日志记录器
    /// </summary>
    protected ILogger? Logger => _logger;

    /// <summary>
    ///     发送GET请求并返回响应
    /// </summary>
    protected async Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse
    {
        Logger?.LogDebug("Calling {Endpoint} with {ParamCount} parameters",
            endpoint, parameters?.Count ?? 0);

        return await HttpClient.GetAsync<TResponse>(endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    ///     发送GET请求到GEO API并返回响应
    /// </summary>
    protected async Task<TResponse> GetGeoAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse
    {
        Logger?.LogDebug("Calling GEO {Endpoint} with {ParamCount} parameters",
            endpoint, parameters?.Count ?? 0);

        return await HttpClient.GetGeoAsync<TResponse>(endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    ///     构建查询参数
    /// </summary>
    protected IDictionary<string, string?> BuildParameters(
        Location location,
        QueryOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(location);

        var parameters = new Dictionary<string, string?> { ["location"] = location.ToQueryString() };

        ApplyDefaultOptions(parameters);

        if (options is not null)
            foreach (var (key, value) in options.ToQueryParameters())
                if (!string.IsNullOrEmpty(value))
                    parameters[key] = value;

        return parameters;
    }

    /// <summary>
    ///     构建查询参数（字符串位置）
    /// </summary>
    protected IDictionary<string, string?> BuildParameters(
        string location,
        QueryOptions? options = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(location);

        var parameters = new Dictionary<string, string?> { ["location"] = location };

        ApplyDefaultOptions(parameters);

        if (options is not null)
            foreach (var (key, value) in options.ToQueryParameters())
                if (!string.IsNullOrEmpty(value))
                    parameters[key] = value;

        return parameters;
    }

    /// <summary>
    ///     应用默认配置选项
    /// </summary>
    private void ApplyDefaultOptions(IDictionary<string, string?> parameters)
    {
        if (!parameters.ContainsKey("lang")) parameters["lang"] = Options.DefaultLanguage.ToApiValue();

        if (!parameters.ContainsKey("unit")) parameters["unit"] = Options.DefaultUnit.ToApiValue();
    }
}
