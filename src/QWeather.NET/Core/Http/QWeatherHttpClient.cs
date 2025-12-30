using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QWeather.NET.Core.Authentication;
using QWeather.NET.Core.Exceptions;
using QWeather.NET.Core.Options;
using QWeather.NET.Core.Serialization;
using QWeather.NET.Models.Common;

namespace QWeather.NET.Core.Http;

/// <summary>
///     和风天气HTTP客户端实现
/// </summary>
public sealed class QWeatherHttpClient : IQWeatherHttpClient, IDisposable
{
    private readonly IAuthenticationHandler _authHandler;
    private readonly HttpClient _httpClient;
    private readonly ILogger<QWeatherHttpClient>? _logger;
    private readonly QWeatherOptions _options;
    private readonly bool _ownsHttpClient;
    private bool _disposed;

    /// <summary>
    ///     创建QWeatherHttpClient实例（用于DI场景）
    /// </summary>
    public QWeatherHttpClient(
        HttpClient httpClient,
        IOptions<QWeatherOptions> options,
        ILogger<QWeatherHttpClient>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);

        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
        _ownsHttpClient = false;

        ValidateOptions();
        _authHandler = new JwtBearerAuthHandler(_options);
    }

    /// <summary>
    ///     创建QWeatherHttpClient实例（独立使用）
    /// </summary>
    public QWeatherHttpClient(QWeatherOptions options, ILogger<QWeatherHttpClient>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        _options = options;
        _logger = logger;
        _ownsHttpClient = true;

        ValidateOptions();
        _authHandler = new JwtBearerAuthHandler(_options);

        var handler = new HttpClientHandler();
        if (_options.EnableGzip)
            handler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

        _httpClient = new HttpClient(handler) { Timeout = _options.Timeout };
    }

    public void Dispose()
    {
        if (_disposed) return;

        if (_ownsHttpClient) _httpClient.Dispose();

        _disposed = true;
    }

    /// <inheritdoc />
    public async Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse
    {
        var baseUrl = _options.GetApiBaseUrl();
        return await SendRequestAsync<TResponse>(baseUrl, endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TResponse> GetGeoAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse
    {
        var baseUrl = _options.GetGeoApiBaseUrl();
        return await SendRequestAsync<TResponse>(baseUrl, endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<TResponse> SendRequestAsync<TResponse>(
        string baseUrl,
        string endpoint,
        IDictionary<string, string?>? parameters,
        CancellationToken cancellationToken)
        where TResponse : QWeatherResponse
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var url = BuildUrl(baseUrl, endpoint, parameters);

        _logger?.LogDebug("Sending request to {Url}", url);

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            // 应用认证信息到请求头
            _authHandler.ApplyAuthentication(request);

            using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                _logger?.LogWarning("HTTP request failed with status code {StatusCode}", response.StatusCode);
                throw new QWeatherHttpException(
                    $"HTTP请求失败: {response.StatusCode}",
                    (int)response.StatusCode);
            }

            var result = await response.Content
                .ReadFromJsonAsync<TResponse>(JsonSerializerOptionsProvider.Default, cancellationToken)
                .ConfigureAwait(false);

            if (result is null) throw new QWeatherApiException("PARSE_ERROR", "无法解析API响应");

            // 检查API状态码
            StatusCodeHelper.ThrowIfError(result.Code);

            _logger?.LogDebug("Request completed successfully with code {Code}", result.Code);

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger?.LogError(ex, "HTTP request failed");
            throw new QWeatherHttpException("网络请求失败", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger?.LogError(ex, "Request timed out");
            throw new QWeatherHttpException("请求超时", ex);
        }
    }

    private static string BuildUrl(string baseUrl, string endpoint, IDictionary<string, string?>? parameters)
    {
        // 预估 URL 长度以减少 StringBuilder 重新分配
        var estimatedLength = baseUrl.Length + endpoint.Length + 256;
        var sb = new StringBuilder(estimatedLength);

        sb.Append(baseUrl);
        sb.Append(endpoint);

        // JWT认证通过请求头传递，不需要追加URL参数
        var isFirstParameter = true;

        if (parameters is not null)
            foreach (var (key, value) in parameters)
                if (!string.IsNullOrEmpty(value))
                {
                    sb.Append(isFirstParameter ? '?' : '&');
                    isFirstParameter = false;
                    sb.Append(Uri.EscapeDataString(key));
                    sb.Append('=');
                    sb.Append(Uri.EscapeDataString(value));
                }

        return sb.ToString();
    }

    private void ValidateOptions()
    {
        if (string.IsNullOrWhiteSpace(_options.CredentialId))
            throw new QWeatherConfigurationException("JWT认证需要提供凭据ID (CredentialId)");
        if (string.IsNullOrWhiteSpace(_options.ProjectId))
            throw new QWeatherConfigurationException("JWT认证需要提供项目ID (ProjectId)");
        if (string.IsNullOrWhiteSpace(_options.PrivateKey) &&
            string.IsNullOrWhiteSpace(_options.PrivateKeyPath))
            throw new QWeatherConfigurationException("JWT认证需要提供私钥 (PrivateKey 或 PrivateKeyPath)");
        if (_options.JwtExpiration > TimeSpan.FromHours(24))
            throw new QWeatherConfigurationException("JWT有效期不能超过24小时");
        if (_options.JwtExpiration <= TimeSpan.Zero)
            throw new QWeatherConfigurationException("JWT有效期必须大于0");
    }
}
