using System.Net;
using Microsoft.Extensions.Options;
using QWeather.NET.Core.Exceptions;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Services.Abstractions;
using QWeather.NET.Services.Implementations;

namespace QWeather.NET;

/// <summary>
/// 和风天气SDK客户端（Facade模式）
/// </summary>
/// <remarks>
/// 提供统一的入口点访问所有天气服务
/// </remarks>
public sealed class QWeatherClient : IDisposable
{
    private readonly IQWeatherHttpClient _httpClient;
    private readonly QWeatherOptions _options;
    private readonly bool _ownsHttpClient;

    private readonly Lazy<IGeoService> _geoService;
    private readonly Lazy<IWeatherService> _weatherService;
    private readonly Lazy<IWarningService> _warningService;

    private bool _disposed;

    #region Constructors

    /// <summary>
    /// 使用API密钥创建客户端（最简单的用法）
    /// </summary>
    /// <param name="apiKey">和风天气API密钥</param>
    public QWeatherClient(string apiKey)
        : this(new QWeatherOptions { ApiKey = apiKey })
    {
    }

    /// <summary>
    /// 使用配置选项创建客户端
    /// </summary>
    /// <param name="options">配置选项</param>
    public QWeatherClient(QWeatherOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new QWeatherConfigurationException("API密钥不能为空");
        }

        _options = options;
        _ownsHttpClient = true;

        // 创建HTTP客户端
        _httpClient = new QWeatherHttpClient(options);

        // 延迟初始化服务
        var optionsWrapper = Microsoft.Extensions.Options.Options.Create(_options);
        _geoService = new Lazy<IGeoService>(() => new GeoService(_httpClient, optionsWrapper));
        _weatherService = new Lazy<IWeatherService>(() => new WeatherService(_httpClient, optionsWrapper));
        _warningService = new Lazy<IWarningService>(() => new WarningService(_httpClient, optionsWrapper));
    }

    /// <summary>
    /// 使用配置选项创建客户端（用于DI场景）
    /// </summary>
    /// <param name="options">配置选项</param>
    public QWeatherClient(IOptions<QWeatherOptions> options)
        : this(options, null, null, null, null)
    {
    }

    /// <summary>
    /// 完整构造函数（用于DI场景）
    /// </summary>
    public QWeatherClient(
        IOptions<QWeatherOptions> options,
        IQWeatherHttpClient? httpClient,
        IGeoService? geoService,
        IWeatherService? weatherService,
        IWarningService? warningService)
    {
        ArgumentNullException.ThrowIfNull(options);

        _options = options.Value;

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new QWeatherConfigurationException("API密钥不能为空");
        }

        _ownsHttpClient = httpClient is null;

        if (httpClient is null)
        {
            _httpClient = new QWeatherHttpClient(_options);
        }
        else
        {
            _httpClient = httpClient;
        }

        // 使用提供的服务或创建默认实现
        _geoService = new Lazy<IGeoService>(() =>
            geoService ?? new GeoService(_httpClient, options));
        _weatherService = new Lazy<IWeatherService>(() =>
            weatherService ?? new WeatherService(_httpClient, options));
        _warningService = new Lazy<IWarningService>(() =>
            warningService ?? new WarningService(_httpClient, options));
    }

    #endregion

    #region Properties

    /// <summary>
    /// 地理位置服务
    /// </summary>
    public IGeoService Geo
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _geoService.Value;
        }
    }

    /// <summary>
    /// 天气服务
    /// </summary>
    public IWeatherService Weather
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _weatherService.Value;
        }
    }

    /// <summary>
    /// 预警服务
    /// </summary>
    public IWarningService Warning
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _warningService.Value;
        }
    }

    /// <summary>
    /// 当前配置选项
    /// </summary>
    public QWeatherOptions Options => _options;

    #endregion

    #region IDisposable

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        if (_ownsHttpClient && _httpClient is IDisposable disposable)
        {
            disposable.Dispose();
        }

        _disposed = true;
    }

    #endregion
}
