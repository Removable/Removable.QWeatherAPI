# Services Layer - 详细设计

## 1. 组件概览

Services层负责封装API业务逻辑，提供清晰的接口抽象，便于测试和扩展。

```
Services Layer
├── Abstractions/           # 服务接口
│   ├── IGeoService.cs
│   ├── IWeatherService.cs
│   └── IWarningService.cs
├── Implementations/        # 服务实现
│   ├── BaseService.cs
│   ├── GeoService.cs
│   ├── WeatherService.cs
│   └── WarningService.cs
└── QWeatherClient.cs       # Facade入口
```

---

## 2. 服务接口设计

### 2.1 IGeoService

```csharp
namespace QWeather.NET.Core.Services;

/// <summary>
/// 地理位置服务接口
/// </summary>
public interface IGeoService
{
    /// <summary>
    /// 城市搜索
    /// </summary>
    /// <param name="location">城市名称、经纬度坐标或LocationID</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>城市搜索结果</returns>
    /// <exception cref="ArgumentException">location为空时抛出</exception>
    /// <exception cref="QWeatherApiException">API返回错误时抛出</exception>
    Task<CityLookupResponse> CityLookupAsync(
        string location,
        CityLookupOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取热门城市
    /// </summary>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>热门城市列表</returns>
    Task<TopCityResponse> GetTopCitiesAsync(
        TopCityOptions? options = null,
        CancellationToken cancellationToken = default);

    // === Phase 2 APIs ===

    /// <summary>
    /// POI搜索
    /// </summary>
    /// <param name="location">位置</param>
    /// <param name="type">POI类型</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>POI搜索结果</returns>
    // Task<PoiLookupResponse> PoiLookupAsync(
    //     string location,
    //     string type,
    //     PoiLookupOptions? options = null,
    //     CancellationToken cancellationToken = default);

    /// <summary>
    /// POI范围搜索
    /// </summary>
    // Task<PoiRangeResponse> PoiRangeAsync(...);
}
```

### 2.2 IWeatherService

```csharp
namespace QWeather.NET.Core.Services;

/// <summary>
/// 天气服务接口
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// 获取实时天气
    /// </summary>
    /// <param name="location">位置（LocationID或经纬度）</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实时天气数据</returns>
    /// <exception cref="ArgumentNullException">location为null时抛出</exception>
    /// <exception cref="QWeatherApiException">API返回错误时抛出</exception>
    Task<WeatherNowResponse> GetNowAsync(
        Location location,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取每日天气预报
    /// </summary>
    /// <param name="location">位置</param>
    /// <param name="days">预报天数 (3, 7, 10, 15, 30)</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>每日天气预报</returns>
    /// <exception cref="ArgumentOutOfRangeException">days参数无效时抛出</exception>
    Task<WeatherDailyResponse> GetDailyAsync(
        Location location,
        int days = 7,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取逐小时天气预报
    /// </summary>
    /// <param name="location">位置</param>
    /// <param name="hours">预报小时数 (24, 72, 168)</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>逐小时天气预报</returns>
    /// <exception cref="ArgumentOutOfRangeException">hours参数无效时抛出</exception>
    Task<WeatherHourlyResponse> GetHourlyAsync(
        Location location,
        int hours = 24,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);

    // === Phase 2 APIs ===

    /// <summary>
    /// 获取格点实时天气（基于坐标）
    /// </summary>
    // Task<GridWeatherNowResponse> GetGridNowAsync(
    //     Coordinate coordinate,
    //     WeatherQueryOptions? options = null,
    //     CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取格点每日天气预报
    /// </summary>
    // Task<GridWeatherDailyResponse> GetGridDailyAsync(...);

    /// <summary>
    /// 获取格点逐小时天气预报
    /// </summary>
    // Task<GridWeatherHourlyResponse> GetGridHourlyAsync(...);
}
```

### 2.3 IWarningService

```csharp
namespace QWeather.NET.Core.Services;

/// <summary>
/// 预警服务接口
/// </summary>
public interface IWarningService
{
    /// <summary>
    /// 获取实时天气预警
    /// </summary>
    /// <param name="location">位置</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>天气预警信息</returns>
    Task<WeatherWarningResponse> GetWarningAsync(
        Location location,
        WarningQueryOptions? options = null,
        CancellationToken cancellationToken = default);
}
```

---

## 3. 服务实现

### 3.1 BaseService（基类）

```csharp
namespace QWeather.NET.Core.Services;

/// <summary>
/// 服务基类，提供通用功能
/// </summary>
public abstract class BaseService
{
    /// <summary>
    /// HTTP客户端
    /// </summary>
    protected readonly IQWeatherHttpClient HttpClient;

    /// <summary>
    /// 配置选项
    /// </summary>
    protected readonly QWeatherOptions Options;

    /// <summary>
    /// 位置验证器
    /// </summary>
    protected readonly IValidator<Location> LocationValidator;

    /// <summary>
    /// 日志记录器
    /// </summary>
    protected readonly ILogger? Logger;

    protected BaseService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        IValidator<Location>? locationValidator = null,
        ILogger? logger = null)
    {
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        LocationValidator = locationValidator ?? new LocationValidator();
        Logger = logger;
    }

    /// <summary>
    /// 发送GET请求并返回响应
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
    /// 构建查询参数
    /// </summary>
    protected IDictionary<string, string?> BuildParameters(
        Location location,
        QueryOptions? options = null)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["location"] = location.ToQueryString()
        };

        // 应用默认选项
        ApplyDefaultOptions(parameters);

        // 应用自定义选项
        if (options is not null)
        {
            foreach (var (key, value) in options.ToQueryParameters())
            {
                if (!string.IsNullOrEmpty(value))
                {
                    parameters[key] = value;
                }
            }
        }

        return parameters;
    }

    /// <summary>
    /// 构建查询参数（字符串位置）
    /// </summary>
    protected IDictionary<string, string?> BuildParameters(
        string location,
        QueryOptions? options = null)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["location"] = location
        };

        ApplyDefaultOptions(parameters);

        if (options is not null)
        {
            foreach (var (key, value) in options.ToQueryParameters())
            {
                if (!string.IsNullOrEmpty(value))
                {
                    parameters[key] = value;
                }
            }
        }

        return parameters;
    }

    /// <summary>
    /// 应用默认配置选项
    /// </summary>
    private void ApplyDefaultOptions(IDictionary<string, string?> parameters)
    {
        // 只有当参数中没有指定时才使用默认值
        if (!parameters.ContainsKey("lang"))
        {
            parameters["lang"] = Options.DefaultLanguage.ToApiValue();
        }

        if (!parameters.ContainsKey("unit"))
        {
            parameters["unit"] = Options.DefaultUnit.ToApiValue();
        }
    }

    /// <summary>
    /// 验证位置参数
    /// </summary>
    protected void ValidateLocation(Location location)
    {
        ArgumentNullException.ThrowIfNull(location);

        var result = LocationValidator.Validate(location);
        result.ThrowIfInvalid();
    }

    /// <summary>
    /// 验证字符串位置参数
    /// </summary>
    protected static void ValidateLocationString(string location)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(location);
    }
}
```

### 3.2 GeoService

```csharp
namespace QWeather.NET.Core.Services;

/// <summary>
/// 地理位置服务实现
/// </summary>
public sealed class GeoService : BaseService, IGeoService
{
    private const string CityLookupEndpoint = "/v7/geo/city/lookup";
    private const string TopCityEndpoint = "/v7/geo/top/city";

    public GeoService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        IValidator<Location>? locationValidator = null,
        ILogger<GeoService>? logger = null)
        : base(httpClient, options, locationValidator, logger)
    {
    }

    /// <inheritdoc />
    public async Task<CityLookupResponse> CityLookupAsync(
        string location,
        CityLookupOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ValidateLocationString(location);

        var parameters = BuildParameters(location, options);

        // 添加CityLookup特有的参数
        if (options is not null)
        {
            if (!string.IsNullOrEmpty(options.Adm))
                parameters["adm"] = options.Adm;

            if (options.Number.HasValue)
                parameters["number"] = options.Number.Value.ToString();

            if (!string.IsNullOrEmpty(options.Range))
                parameters["range"] = options.Range;
        }

        Logger?.LogDebug("Searching for city: {Location}", location);

        return await GetAsync<CityLookupResponse>(CityLookupEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TopCityResponse> GetTopCitiesAsync(
        TopCityOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, string?>();

        ApplyOptionsToParameters(parameters, options);

        if (options is not null)
        {
            if (options.Number.HasValue)
                parameters["number"] = options.Number.Value.ToString();

            if (!string.IsNullOrEmpty(options.Range))
                parameters["range"] = options.Range;
        }

        Logger?.LogDebug("Fetching top cities");

        return await GetAsync<TopCityResponse>(TopCityEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    private void ApplyOptionsToParameters(
        IDictionary<string, string?> parameters,
        QueryOptions? options)
    {
        // 应用默认语言
        parameters["lang"] = options?.Language?.ToApiValue()
            ?? Options.DefaultLanguage.ToApiValue();
    }
}
```

### 3.3 WeatherService

```csharp
namespace QWeather.NET.Core.Services;

/// <summary>
/// 天气服务实现
/// </summary>
public sealed class WeatherService : BaseService, IWeatherService
{
    private const string WeatherNowEndpoint = "/v7/weather/now";
    private const string WeatherDailyEndpointTemplate = "/v7/weather/{0}d";
    private const string WeatherHourlyEndpointTemplate = "/v7/weather/{0}h";

    /// <summary>
    /// 支持的每日预报天数
    /// </summary>
    private static readonly int[] ValidDays = [3, 7, 10, 15, 30];

    /// <summary>
    /// 支持的逐小时预报小时数
    /// </summary>
    private static readonly int[] ValidHours = [24, 72, 168];

    public WeatherService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        IValidator<Location>? locationValidator = null,
        ILogger<WeatherService>? logger = null)
        : base(httpClient, options, locationValidator, logger)
    {
    }

    /// <inheritdoc />
    public async Task<WeatherNowResponse> GetNowAsync(
        Location location,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ValidateLocation(location);

        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching current weather for {Location}", location);

        return await GetAsync<WeatherNowResponse>(WeatherNowEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<WeatherDailyResponse> GetDailyAsync(
        Location location,
        int days = 7,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ValidateLocation(location);
        ValidateDays(days);

        var endpoint = string.Format(WeatherDailyEndpointTemplate, days);
        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching {Days}-day forecast for {Location}", days, location);

        return await GetAsync<WeatherDailyResponse>(endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<WeatherHourlyResponse> GetHourlyAsync(
        Location location,
        int hours = 24,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ValidateLocation(location);
        ValidateHours(hours);

        var endpoint = string.Format(WeatherHourlyEndpointTemplate, hours);
        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching {Hours}-hour forecast for {Location}", hours, location);

        return await GetAsync<WeatherHourlyResponse>(endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// 验证天数参数
    /// </summary>
    private static void ValidateDays(int days)
    {
        if (!ValidDays.Contains(days))
        {
            throw new ArgumentOutOfRangeException(
                nameof(days),
                days,
                $"Days must be one of: {string.Join(", ", ValidDays)}");
        }
    }

    /// <summary>
    /// 验证小时数参数
    /// </summary>
    private static void ValidateHours(int hours)
    {
        if (!ValidHours.Contains(hours))
        {
            throw new ArgumentOutOfRangeException(
                nameof(hours),
                hours,
                $"Hours must be one of: {string.Join(", ", ValidHours)}");
        }
    }
}
```

### 3.4 WarningService

```csharp
namespace QWeather.NET.Core.Services;

/// <summary>
/// 预警服务实现
/// </summary>
public sealed class WarningService : BaseService, IWarningService
{
    private const string WarningEndpoint = "/v7/warning/now";

    public WarningService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        IValidator<Location>? locationValidator = null,
        ILogger<WarningService>? logger = null)
        : base(httpClient, options, locationValidator, logger)
    {
    }

    /// <inheritdoc />
    public async Task<WeatherWarningResponse> GetWarningAsync(
        Location location,
        WarningQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ValidateLocation(location);

        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching weather warnings for {Location}", location);

        return await GetAsync<WeatherWarningResponse>(WarningEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }
}
```

---

## 4. QWeatherClient（Facade）

```csharp
namespace QWeather.NET.Core;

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
        : this(apiKey, new QWeatherOptions { ApiKey = apiKey })
    {
    }

    /// <summary>
    /// 使用API密钥和配置创建客户端
    /// </summary>
    /// <param name="apiKey">API密钥</param>
    /// <param name="options">配置选项</param>
    public QWeatherClient(string apiKey, QWeatherOptions options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentNullException.ThrowIfNull(options);

        options.ApiKey = apiKey;
        _options = options;

        // 创建默认的HttpClient
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        };
        var httpClient = new HttpClient(handler);
        _httpClient = new QWeatherHttpClient(httpClient, Microsoft.Extensions.Options.Options.Create(options));
        _ownsHttpClient = true;

        // 延迟初始化服务
        _geoService = new Lazy<IGeoService>(() =>
            new GeoService(_httpClient, Microsoft.Extensions.Options.Options.Create(_options)));
        _weatherService = new Lazy<IWeatherService>(() =>
            new WeatherService(_httpClient, Microsoft.Extensions.Options.Options.Create(_options)));
        _warningService = new Lazy<IWarningService>(() =>
            new WarningService(_httpClient, Microsoft.Extensions.Options.Options.Create(_options)));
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
        _ownsHttpClient = httpClient is null;

        if (httpClient is null)
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
            var client = new HttpClient(handler);
            _httpClient = new QWeatherHttpClient(client, options);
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

    public void Dispose()
    {
        if (_disposed) return;

        if (_ownsHttpClient && _httpClient is IDisposable disposable)
        {
            disposable.Dispose();
        }

        _disposed = true;
    }

    #endregion
}
```

---

## 5. 服务使用示例

### 5.1 简单使用

```csharp
// 最简单的用法
using var client = new QWeatherClient("your-api-key");

// 获取实时天气
var weather = await client.Weather.GetNowAsync("101010100");
Console.WriteLine($"温度: {weather.Now.Temperature}°C");
Console.WriteLine($"天气: {weather.Now.Text}");

// 获取7天预报
var daily = await client.Weather.GetDailyAsync("101010100", 7);
foreach (var day in daily.Daily)
{
    Console.WriteLine($"{day.ForecastDate}: {day.TempMin}°C ~ {day.TempMax}°C");
}

// 城市搜索
var cities = await client.Geo.CityLookupAsync("北京");
foreach (var city in cities.Location)
{
    Console.WriteLine($"{city.Name} ({city.Id}) - {city.Country}");
}

// 获取预警
var warnings = await client.Warning.GetWarningAsync("101010100");
foreach (var warning in warnings.ActiveWarnings)
{
    Console.WriteLine($"[{warning.Severity}] {warning.Title}");
}
```

### 5.2 使用配置选项

```csharp
var options = new QWeatherOptions
{
    ApiKey = "your-api-key",
    ApiHost = "api.qweather.com",  // 付费订阅
    DefaultLanguage = Language.En,
    DefaultUnit = Unit.Imperial,
    Timeout = TimeSpan.FromSeconds(60)
};

using var client = new QWeatherClient(options.ApiKey, options);

// 使用英制单位获取天气
var weather = await client.Weather.GetNowAsync((116.41, 39.92));
Console.WriteLine($"Temperature: {weather.Now.Temperature}°F");
```

### 5.3 使用查询选项

```csharp
using var client = new QWeatherClient("your-api-key");

// 覆盖默认语言
var weather = await client.Weather.GetNowAsync(
    "101010100",
    new WeatherQueryOptions
    {
        Language = Language.Ja,
        Unit = Unit.Imperial
    });

// 城市搜索选项
var cities = await client.Geo.CityLookupAsync(
    "北京",
    new CityLookupOptions
    {
        Range = "cn",       // 只搜索中国
        Number = 5,         // 返回5个结果
        Language = Language.En
    });
```

### 5.4 错误处理

```csharp
using var client = new QWeatherClient("your-api-key");

try
{
    var weather = await client.Weather.GetNowAsync("invalid-location");
}
catch (QWeatherAuthenticationException ex)
{
    Console.WriteLine($"认证失败: {ex.Message}");
    // 检查API密钥是否正确
}
catch (QWeatherRateLimitException ex)
{
    Console.WriteLine($"超过限制: {ex.Message}");
    if (ex.RetryAfter.HasValue)
    {
        Console.WriteLine($"建议等待: {ex.RetryAfter.Value.TotalSeconds}秒");
    }
}
catch (QWeatherApiException ex)
{
    Console.WriteLine($"API错误 [{ex.StatusCode}]: {ex.Message}");
}
catch (QWeatherHttpException ex)
{
    Console.WriteLine($"网络错误: {ex.Message}");
    // 可以重试
}
```

### 5.5 取消操作

```csharp
using var client = new QWeatherClient("your-api-key");
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

try
{
    var weather = await client.Weather.GetNowAsync(
        "101010100",
        cancellationToken: cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("操作被取消或超时");
}
```

---

## 6. 服务交互图

```
┌─────────────────────────────────────────────────────────────────────┐
│                    Services Layer Interaction                        │
├─────────────────────────────────────────────────────────────────────┤
│                                                                      │
│   User Code                                                          │
│       │                                                              │
│       │ client.Weather.GetNowAsync(location)                         │
│       ▼                                                              │
│   ┌───────────────────┐                                             │
│   │  QWeatherClient   │                                             │
│   │     (Facade)      │                                             │
│   └─────────┬─────────┘                                             │
│             │                                                        │
│             │ Lazy<IWeatherService>                                  │
│             ▼                                                        │
│   ┌───────────────────┐                                             │
│   │  WeatherService   │                                             │
│   │  : BaseService    │                                             │
│   └─────────┬─────────┘                                             │
│             │                                                        │
│             │ 1. ValidateLocation(location)                          │
│             │ 2. BuildParameters(location, options)                  │
│             │ 3. GetAsync<WeatherNowResponse>(endpoint, params)      │
│             ▼                                                        │
│   ┌───────────────────┐                                             │
│   │  IQWeatherHttp    │                                             │
│   │     Client        │                                             │
│   └─────────┬─────────┘                                             │
│             │                                                        │
│             │ HTTP Request                                           │
│             ▼                                                        │
│   ┌───────────────────┐                                             │
│   │  和风天气 API      │                                             │
│   └───────────────────┘                                             │
│                                                                      │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 7. 服务扩展点

### 7.1 添加新服务

```csharp
// 1. 定义接口
public interface IAirQualityService
{
    Task<AirQualityNowResponse> GetNowAsync(
        Location location,
        AirQualityQueryOptions? options = null,
        CancellationToken cancellationToken = default);
}

// 2. 实现服务
public sealed class AirQualityService : BaseService, IAirQualityService
{
    private const string AirQualityNowEndpoint = "/v7/air/now";

    public AirQualityService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options)
        : base(httpClient, options)
    {
    }

    public async Task<AirQualityNowResponse> GetNowAsync(
        Location location,
        AirQualityQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ValidateLocation(location);
        var parameters = BuildParameters(location, options);
        return await GetAsync<AirQualityNowResponse>(
            AirQualityNowEndpoint, parameters, cancellationToken);
    }
}

// 3. 添加到QWeatherClient
public sealed class QWeatherClient
{
    private readonly Lazy<IAirQualityService> _airQualityService;

    public IAirQualityService AirQuality => _airQualityService.Value;
}
```

### 7.2 服务装饰器

```csharp
// 缓存装饰器示例
public sealed class CachedWeatherService : IWeatherService
{
    private readonly IWeatherService _inner;
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _expiration;

    public CachedWeatherService(
        IWeatherService inner,
        IMemoryCache cache,
        TimeSpan? expiration = null)
    {
        _inner = inner;
        _cache = cache;
        _expiration = expiration ?? TimeSpan.FromMinutes(10);
    }

    public async Task<WeatherNowResponse> GetNowAsync(
        Location location,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var cacheKey = $"weather:now:{location.ToQueryString()}";

        if (_cache.TryGetValue<WeatherNowResponse>(cacheKey, out var cached))
        {
            return cached!;
        }

        var result = await _inner.GetNowAsync(location, options, cancellationToken);

        _cache.Set(cacheKey, result, _expiration);

        return result;
    }

    // ... 其他方法类似
}
```

---

**文档版本**: 1.0
**最后更新**: 2025-12-23
