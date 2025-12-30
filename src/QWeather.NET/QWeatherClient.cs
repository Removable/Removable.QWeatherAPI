using Microsoft.Extensions.Options;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Services.Abstractions;
using QWeather.NET.Services.Implementations;

namespace QWeather.NET;

/// <summary>
///     和风天气SDK客户端（Facade模式）
/// </summary>
/// <remarks>
///     提供统一的入口点访问所有天气服务
/// </remarks>
public sealed class QWeatherClient : IQWeatherClient
{
    private readonly Lazy<IGeoService> _geoService;
    private readonly IQWeatherHttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly Lazy<IWarningService> _warningService;
    private readonly Lazy<IWeatherService> _weatherService;

    private bool _disposed;

    #region IDisposable

    /// <summary>
    ///     释放资源
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

        if (_ownsHttpClient && _httpClient is IDisposable disposable) disposable.Dispose();

        _disposed = true;
    }

    #endregion

    #region Constructors

    /// <summary>
    ///     使用配置选项创建客户端
    /// </summary>
    /// <param name="options">配置选项</param>
    public QWeatherClient(QWeatherOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        Options = options;
        _ownsHttpClient = true;

        // 创建HTTP客户端（会在内部验证配置）
        _httpClient = new QWeatherHttpClient(options);

        // 延迟初始化服务
        var optionsWrapper = Microsoft.Extensions.Options.Options.Create(Options);
        _geoService = new Lazy<IGeoService>(() => new GeoService(_httpClient, optionsWrapper));
        _weatherService = new Lazy<IWeatherService>(() => new WeatherService(_httpClient, optionsWrapper));
        _warningService = new Lazy<IWarningService>(() => new WarningService(_httpClient, optionsWrapper));
    }

    /// <summary>
    ///     使用配置选项创建客户端（用于DI场景）
    /// </summary>
    /// <param name="options">配置选项</param>
    public QWeatherClient(IOptions<QWeatherOptions> options)
        : this(options, null, null, null, null)
    {
    }

    /// <summary>
    ///     完整构造函数（用于DI场景）
    /// </summary>
    public QWeatherClient(
        IOptions<QWeatherOptions> options,
        IQWeatherHttpClient? httpClient,
        IGeoService? geoService,
        IWeatherService? weatherService,
        IWarningService? warningService)
    {
        ArgumentNullException.ThrowIfNull(options);

        Options = options.Value;
        _ownsHttpClient = httpClient is null;

        // 创建HTTP客户端（会在内部验证配置）
        _httpClient = httpClient ?? new QWeatherHttpClient(Options);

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
    ///     地理位置服务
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
    ///     天气服务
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
    ///     预警服务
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
    ///     当前配置选项
    /// </summary>
    public QWeatherOptions Options { get; }

    #endregion
}
