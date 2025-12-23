# QWeather.NET SDK - 项目规格说明书 (PRD)

> **版本**: 1.0
> **日期**: 2025-12-23
> **状态**: Draft
> **许可证**: MIT

---

## 📋 执行摘要

QWeather.NET 是一个开源的.NET SDK，用于集成和风天气开发者API服务。该SDK面向独立开发者和创业团队，提供简单易用的API接口，同时支持企业级应用所需的高级特性（依赖注入、缓存、重试策略等）。

### 核心价值主张
- ✅ **快速集成**：3行代码即可获取天气数据
- ✅ **强类型安全**：完整的类型定义和智能提示
- ✅ **生产级质量**：支持DI、缓存、重试等企业级特性
- ✅ **开箱即用**：合理的默认配置，高级功能可选
- ✅ **中文优先**：文档和社区支持以中文为主

---

## 🎯 项目目标

### 主要目标
1. 为.NET生态提供官方质量的和风天气SDK
2. 降低天气数据集成的技术门槛
3. 建立活跃的开源社区和贡献者生态

### 成功指标
| 指标 | 目标值 | 时间框架 |
|------|--------|----------|
| GitHub Stars | 100+ | 6个月 |
| NuGet下载量 | 1000+ | 6个月 |
| 活跃贡献者 | 3+ | 1年 |
| Issue解决率 | 90%+ | 持续 |
| 测试覆盖率 | 80%+ | 发布前 |

---

## 👥 目标用户

### 主要用户画像：独立开发者/创业团队

**特征**：
- 需要快速集成天气功能到应用中
- 资源有限，希望开箱即用
- 重视代码质量但时间紧迫
- 需要中文文档和社区支持

**使用场景**：
- 天气类App/小程序开发
- 智能家居/IoT设备集成
- 旅游/物流/户外活动平台
- 数据可视化项目

**痛点**：
- 现有SDK缺失或质量不佳
- 需要手动处理HTTP请求和JSON解析
- 缺少完整的错误处理和重试机制
- 文档不足或只有英文

---

## 🚀 功能范围

### Phase 1: MVP版本（v1.0）- 核心功能

#### 1. GeoAPI服务
- ✅ 城市搜索 (City Lookup)
- ✅ 热门城市查询 (Top City)
- ⏸️ POI搜索 (延后到v1.1)
- ⏸️ POI范围搜索 (延后到v1.1)

#### 2. 天气预报服务
- ✅ 实时天气 (Weather Now)
- ✅ 每日天气预报 (Daily Forecast: 3/7/10/15/30天)
- ✅ 逐小时天气预报 (Hourly Forecast: 24/72/168小时)
- ⏸️ 格点天气 (延后到v1.2)

#### 3. 预警服务
- ✅ 实时天气预警 (Weather Warning)

#### 4. 核心基础设施
- ✅ HTTP客户端封装 (HttpClientFactory集成)
- ✅ JWT Bearer Token认证
- ✅ Gzip自动解压缩
- ✅ 强类型请求/响应模型
- ✅ 自定义异常体系
- ✅ 基础日志记录 (ILogger集成)
- ✅ 多语言支持 (Language参数)
- ✅ 单位切换支持 (Metric/Imperial)
- ✅ 取消令牌支持 (CancellationToken)

#### 5. 文档
- ✅ README快速开始指南
- ✅ XML注释生成API文档
- ✅ 基础使用示例代码

### Phase 2: 扩展功能（v1.1-v1.2）
- 空气质量API
- 天气指数API
- 分钟预报API
- POI搜索功能
- Extensions包（DI、缓存、重试）

### Phase 3: 高级功能（v2.0+）
- 时光机API（历史数据）
- 热带气旋API（台风）
- 海洋数据API
- 太阳辐射/天文API
- 控制台API
- Source Generator性能优化

---

## 🏗️ 技术架构

### 技术栈
- **.NET版本**: .NET 10 (LTS)
- **目标框架**: net10.0
- **包管理**: Central Package Management
- **序列化**: System.Text.Json
- **HTTP客户端**: IHttpClientFactory (Microsoft.Extensions.Http)
- **测试框架**: xUnit + FluentAssertions + Moq

### 架构分层

```
┌─────────────────────────────────────────┐
│     Extensions Layer (可选)              │
│  - DI扩展                                │
│  - 缓存装饰器                            │
│  - Polly重试策略                         │
│  - 日志增强                              │
└─────────────────────────────────────────┘
              ↓ 依赖
┌─────────────────────────────────────────┐
│     Services Layer (API服务)             │
│  - IGeoService / GeoService             │
│  - IWeatherService / WeatherService     │
│  - IWarningService / WarningService     │
└─────────────────────────────────────────┘
              ↓ 依赖
┌─────────────────────────────────────────┐
│     Models Layer (数据模型)              │
│  - Request Models                       │
│  - Response Models                      │
│  - Common Models (Location, Refer)      │
│  - Enums (Language, Unit, StatusCode)   │
└─────────────────────────────────────────┘
              ↓ 依赖
┌─────────────────────────────────────────┐
│     Core Layer (基础设施)                │
│  - QWeatherClient                       │
│  - HttpClient封装                        │
│  - Authentication                       │
│  - Serialization (JsonConverters)       │
│  - Exceptions                           │
│  - Options (QWeatherOptions)            │
└─────────────────────────────────────────┘
```

### 项目结构

```
QWeather.NET/
├── src/
│   ├── QWeather.NET.Core/              # 主包
│   │   ├── Client/
│   │   │   ├── QWeatherClient.cs
│   │   │   ├── IQWeatherHttpClient.cs
│   │   │   └── QWeatherHttpClient.cs
│   │   ├── Models/
│   │   │   ├── Common/
│   │   │   │   ├── Location.cs
│   │   │   │   ├── ReferInfo.cs
│   │   │   │   └── QWeatherResponse.cs
│   │   │   ├── Geo/
│   │   │   │   ├── CityInfo.cs
│   │   │   │   ├── CityLookupRequest.cs
│   │   │   │   └── CityLookupResponse.cs
│   │   │   ├── Weather/
│   │   │   │   ├── WeatherNow.cs
│   │   │   │   ├── WeatherDaily.cs
│   │   │   │   ├── WeatherHourly.cs
│   │   │   │   └── ...Responses.cs
│   │   │   └── Warning/
│   │   │       ├── WarningInfo.cs
│   │   │       └── WarningResponse.cs
│   │   ├── Services/
│   │   │   ├── IGeoService.cs
│   │   │   ├── GeoService.cs
│   │   │   ├── IWeatherService.cs
│   │   │   ├── WeatherService.cs
│   │   │   ├── IWarningService.cs
│   │   │   └── WarningService.cs
│   │   ├── Exceptions/
│   │   │   ├── QWeatherException.cs
│   │   │   ├── QWeatherApiException.cs
│   │   │   ├── QWeatherHttpException.cs
│   │   │   ├── QWeatherAuthenticationException.cs
│   │   │   └── QWeatherRateLimitException.cs
│   │   ├── Serialization/
│   │   │   ├── DateTimeOffsetConverter.cs
│   │   │   ├── DecimalConverter.cs
│   │   │   └── JsonSerializerOptionsProvider.cs
│   │   ├── Options/
│   │   │   └── QWeatherOptions.cs
│   │   └── QWeatherClient.cs
│   │
│   └── QWeather.NET.Extensions/        # 扩展包 (Phase 2)
│       ├── DependencyInjection/
│       │   └── ServiceCollectionExtensions.cs
│       ├── Caching/
│       │   └── CachedQWeatherClient.cs
│       ├── Resilience/
│       │   └── PollyExtensions.cs
│       └── Logging/
│           └── LoggingExtensions.cs
│
├── tests/
│   ├── QWeather.NET.Core.Tests/
│   │   ├── Services/
│   │   ├── Models/
│   │   └── Client/
│   └── QWeather.NET.Integration.Tests/
│
├── samples/                            # Phase 3
│   ├── ConsoleApp/
│   ├── AspNetCoreApi/
│   └── BlazorApp/
│
├── docs/
│   ├── zh-cn/
│   │   ├── 快速开始.md
│   │   ├── API参考/
│   │   ├── 高级功能.md
│   │   └── 常见问题.md
│   └── en/
│       └── README.md
│
├── .github/
│   ├── workflows/
│   │   ├── ci.yml
│   │   └── publish.yml
│   ├── ISSUE_TEMPLATE/
│   └── PULL_REQUEST_TEMPLATE.md
│
├── QWeather.NET.sln
├── Directory.Build.props
├── Directory.Packages.props
├── .editorconfig
├── README.md
├── LICENSE
├── CHANGELOG.md
├── CONTRIBUTING.md
└── CODE_OF_CONDUCT.md
```

---

## 💻 API设计

### 设计哲学：Simple by Default, Powerful When Needed

#### 简单使用（快速开始）

```csharp
using QWeather.NET;

// 最简单的用法 - 3行代码获取天气
var client = new QWeatherClient("your-api-key");
var weather = await client.Weather.GetNowAsync("101010100");
Console.WriteLine($"温度: {weather.Now.Temp}°C，天气: {weather.Now.Text}");
```

#### 高级使用（企业级应用）

```csharp
using QWeather.NET;
using QWeather.NET.Extensions;
using Microsoft.Extensions.DependencyInjection;

// 依赖注入配置
services.AddQWeather(options => {
    options.ApiKey = configuration["QWeather:ApiKey"];
    options.ApiHost = "https://devapi.qweather.com"; // 或 api.qweather.com
    options.DefaultLanguage = Language.ZhHans;
    options.DefaultUnit = Unit.Metric;
    options.Timeout = TimeSpan.FromSeconds(30);
})
.AddMemoryCache(TimeSpan.FromMinutes(10))  // 缓存
.AddRetryPolicy(retryCount: 3);             // 重试

// 使用
var weatherService = serviceProvider.GetRequiredService<IWeatherService>();

// 支持多种Location类型
var weather1 = await weatherService.GetNowAsync("101010100");                    // LocationID
var weather2 = await weatherService.GetNowAsync((116.41, 39.92));                // 经纬度元组
var weather3 = await weatherService.GetNowAsync(new Coordinate(116.41, 39.92));  // Coordinate对象

// 可选参数
var weather4 = await weatherService.GetNowAsync("101010100", new WeatherQueryOptions
{
    Language = Language.En,
    Unit = Unit.Imperial
}, cancellationToken);
```

### 核心类和接口

#### QWeatherClient（主入口）

```csharp
public class QWeatherClient : IDisposable
{
    // 构造函数
    public QWeatherClient(string apiKey, QWeatherOptions? options = null);
    public QWeatherClient(IOptions<QWeatherOptions> options);

    // 服务属性
    public IGeoService Geo { get; }
    public IWeatherService Weather { get; }
    public IWarningService Warning { get; }

    // 配置属性
    public QWeatherOptions Options { get; }
}
```

#### IGeoService（地理位置服务）

```csharp
public interface IGeoService
{
    /// <summary>
    /// 城市搜索
    /// </summary>
    Task<CityLookupResponse> CityLookupAsync(
        string location,
        CityLookupOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 热门城市查询
    /// </summary>
    Task<TopCityResponse> GetTopCitiesAsync(
        TopCityOptions? options = null,
        CancellationToken cancellationToken = default);
}
```

#### IWeatherService（天气服务）

```csharp
public interface IWeatherService
{
    /// <summary>
    /// 获取实时天气
    /// </summary>
    Task<WeatherNowResponse> GetNowAsync(
        Location location,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取每日天气预报
    /// </summary>
    /// <param name="days">预报天数: 3, 7, 10, 15, 30</param>
    Task<WeatherDailyResponse> GetDailyAsync(
        Location location,
        int days = 7,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取逐小时天气预报
    /// </summary>
    /// <param name="hours">预报小时数: 24, 72, 168</param>
    Task<WeatherHourlyResponse> GetHourlyAsync(
        Location location,
        int hours = 24,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);
}
```

#### IWarningService（预警服务）

```csharp
public interface IWarningService
{
    /// <summary>
    /// 获取实时天气预警
    /// </summary>
    Task<WeatherWarningResponse> GetWarningAsync(
        Location location,
        WarningQueryOptions? options = null,
        CancellationToken cancellationToken = default);
}
```

### 数据模型示例

#### Location（位置抽象）

```csharp
public abstract record Location
{
    public abstract string ToQueryString();

    public static implicit operator Location(string locationId) => new LocationId(locationId);
    public static implicit operator Location((double Longitude, double Latitude) coordinate)
        => new Coordinate(coordinate.Longitude, coordinate.Latitude);
}

public record LocationId(string Value) : Location
{
    public override string ToQueryString() => Value;
}

public record Coordinate(double Longitude, double Latitude) : Location
{
    public override string ToQueryString() => $"{Longitude:F2},{Latitude:F2}";
}
```

#### WeatherNowResponse（实时天气响应）

```csharp
public record WeatherNowResponse : QWeatherResponse
{
    [JsonPropertyName("now")]
    public WeatherNow Now { get; init; } = null!;
}

public record WeatherNow
{
    /// <summary>
    /// 数据观测时间
    /// </summary>
    [JsonPropertyName("obsTime")]
    public DateTimeOffset ObservationTime { get; init; }

    /// <summary>
    /// 温度（°C）
    /// </summary>
    [JsonPropertyName("temp")]
    public decimal Temperature { get; init; }

    /// <summary>
    /// 体感温度（°C）
    /// </summary>
    [JsonPropertyName("feelsLike")]
    public decimal FeelsLike { get; init; }

    /// <summary>
    /// 天气图标代码
    /// </summary>
    [JsonPropertyName("icon")]
    public string IconCode { get; init; } = string.Empty;

    /// <summary>
    /// 天气状况描述
    /// </summary>
    [JsonPropertyName("text")]
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// 风向360度
    /// </summary>
    [JsonPropertyName("wind360")]
    public int WindDirection360 { get; init; }

    /// <summary>
    /// 风向描述
    /// </summary>
    [JsonPropertyName("windDir")]
    public string WindDirectionText { get; init; } = string.Empty;

    /// <summary>
    /// 风力等级
    /// </summary>
    [JsonPropertyName("windScale")]
    public string WindScale { get; init; } = string.Empty;

    /// <summary>
    /// 风速（km/h）
    /// </summary>
    [JsonPropertyName("windSpeed")]
    public decimal WindSpeed { get; init; }

    /// <summary>
    /// 相对湿度（%）
    /// </summary>
    [JsonPropertyName("humidity")]
    public int Humidity { get; init; }

    /// <summary>
    /// 1小时降水量（mm）
    /// </summary>
    [JsonPropertyName("precip")]
    public decimal Precipitation { get; init; }

    /// <summary>
    /// 大气压强（hPa）
    /// </summary>
    [JsonPropertyName("pressure")]
    public int Pressure { get; init; }

    /// <summary>
    /// 能见度（km）
    /// </summary>
    [JsonPropertyName("vis")]
    public decimal Visibility { get; init; }

    /// <summary>
    /// 云量（%），可能为空
    /// </summary>
    [JsonPropertyName("cloud")]
    public int? CloudCoverage { get; init; }

    /// <summary>
    /// 露点温度（°C），可能为空
    /// </summary>
    [JsonPropertyName("dew")]
    public decimal? DewPoint { get; init; }
}
```

#### 枚举类型

```csharp
/// <summary>
/// 语言选项
/// </summary>
public enum Language
{
    /// <summary>简体中文</summary>
    [EnumMember(Value = "zh-hans")]
    ZhHans,

    /// <summary>繁体中文</summary>
    [EnumMember(Value = "zh-hant")]
    ZhHant,

    /// <summary>英文</summary>
    [EnumMember(Value = "en")]
    En,

    /// <summary>日文</summary>
    [EnumMember(Value = "ja")]
    Ja,

    // 更多语言...
}

/// <summary>
/// 单位选项
/// </summary>
public enum Unit
{
    /// <summary>公制单位（默认）</summary>
    [EnumMember(Value = "m")]
    Metric,

    /// <summary>英制单位</summary>
    [EnumMember(Value = "i")]
    Imperial
}

/// <summary>
/// API状态码
/// </summary>
public enum StatusCode
{
    /// <summary>请求成功</summary>
    Success = 200,

    /// <summary>请求成功但无数据</summary>
    NoData = 204,

    /// <summary>请求参数错误</summary>
    BadRequest = 400,

    /// <summary>认证失败</summary>
    Unauthorized = 401,

    /// <summary>无访问权限</summary>
    Forbidden = 403,

    /// <summary>请求资源不存在</summary>
    NotFound = 404,

    /// <summary>超过访问次数或余额不足</summary>
    TooManyRequests = 429,

    /// <summary>服务器内部错误</summary>
    InternalServerError = 500
}
```

### 异常体系

```csharp
// 基础异常
public class QWeatherException : Exception
{
    public string? Code { get; }
    public QWeatherException(string message, string? code = null, Exception? innerException = null);
}

// API错误异常
public class QWeatherApiException : QWeatherException
{
    public StatusCode StatusCode { get; }
    public HttpStatusCode? HttpStatusCode { get; }
    public QWeatherApiException(StatusCode statusCode, string message);
}

// HTTP通信异常
public class QWeatherHttpException : QWeatherException
{
    public HttpStatusCode HttpStatusCode { get; }
    // 构造函数...
}

// 认证异常
public class QWeatherAuthenticationException : QWeatherApiException
{
    // 401/403处理
}

// 限流异常
public class QWeatherRateLimitException : QWeatherApiException
{
    public TimeSpan? RetryAfter { get; }
    public int? RemainingQuota { get; }
    // 从响应头解析限流信息
}
```

---

## 🔧 高级特性（Extensions包）

### 1. 依赖注入

```csharp
services.AddQWeather(options => {
    options.ApiKey = configuration["QWeather:ApiKey"];
    options.ApiHost = "https://devapi.qweather.com";
    options.DefaultLanguage = Language.ZhHans;
    options.Timeout = TimeSpan.FromSeconds(30);
});

// 使用
var weatherService = serviceProvider.GetRequiredService<IWeatherService>();
```

### 2. 缓存策略

```csharp
services.AddQWeather(...)
    .AddMemoryCache(options => {
        options.WeatherNowExpiration = TimeSpan.FromMinutes(10);
        options.DailyForecastExpiration = TimeSpan.FromMinutes(30);
        options.GeoApiExpiration = TimeSpan.FromHours(24);
    });
```

### 3. 重试策略（Polly）

```csharp
services.AddQWeather(...)
    .AddRetryPolicy(options => {
        options.RetryCount = 3;
        options.ExponentialBackoff = true;
        options.RetryOn = new[] {
            StatusCode.InternalServerError,
            StatusCode.TooManyRequests
        };
    });
```

### 4. 日志记录

```csharp
services.AddQWeather(...)
    .AddLogging(options => {
        options.LogLevel = LogLevel.Information;
        options.SensitiveDataLogging = false; // 不记录API密钥
    });

// 日志输出示例：
// [INFO] QWeather.NET: Requesting weather data for location: 101010100
// [DEBUG] QWeather.NET: API request completed in 234ms
// [WARNING] QWeather.NET: Rate limit approaching: 98/100 requests remaining
// [ERROR] QWeather.NET: API request failed with status code 500
```

---

## 📦 NuGet包策略

### 包命名
- **主包**: `QWeather.NET` 或 `QWeather.NET.Core`
- **扩展包**: `QWeather.NET.Extensions`

### 包元数据

```xml
<PackageId>QWeather.NET</PackageId>
<Version>1.0.0</Version>
<Authors>Your Name</Authors>
<Description>和风天气API的官方.NET SDK / Official .NET SDK for QWeather API</Description>
<PackageTags>qweather;weather;forecast;api;sdk;weather-api;china</PackageTags>
<PackageLicenseExpression>MIT</PackageLicenseExpression>
<PackageProjectUrl>https://github.com/yourusername/QWeather.NET</PackageProjectUrl>
<RepositoryUrl>https://github.com/yourusername/QWeather.NET</RepositoryUrl>
<PackageIcon>icon.png</PackageIcon>
<PackageReadmeFile>README.md</PackageReadmeFile>
<PackageReleaseNotes>查看完整更新日志: https://github.com/yourusername/QWeather.NET/blob/main/CHANGELOG.md</PackageReleaseNotes>
```

### 依赖关系

#### QWeather.NET.Core
```xml
<PackageReference Include="System.Text.Json" Version="10.0.0" />
<PackageReference Include="Microsoft.Extensions.Http" Version="10.0.0" />
<PackageReference Include="Microsoft.Extensions.Options" Version="10.0.0" />
```

#### QWeather.NET.Extensions
```xml
<PackageReference Include="QWeather.NET.Core" Version="1.0.0" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="10.0.0" />
<PackageReference Include="Microsoft.Extensions.Caching.Memory" Version="10.0.0" />
<PackageReference Include="Polly.Extensions.Http" Version="3.0.0" />
```

---

## 🧪 测试策略

### 测试覆盖率目标：80%+

### 单元测试

```csharp
// 示例：测试GeoService.CityLookupAsync
[Fact]
public async Task CityLookupAsync_ValidLocation_ReturnsExpectedCity()
{
    // Arrange
    var mockHttpClient = CreateMockHttpClient(expectedResponse);
    var geoService = new GeoService(mockHttpClient);

    // Act
    var result = await geoService.CityLookupAsync("北京");

    // Assert
    result.Should().NotBeNull();
    result.Code.Should().Be("200");
    result.Locations.Should().ContainSingle(c => c.Name == "北京");
}

[Fact]
public async Task GetNowAsync_ApiReturns500_ThrowsQWeatherApiException()
{
    // Arrange
    var mockHttpClient = CreateMockHttpClient(statusCode: 500);
    var weatherService = new WeatherService(mockHttpClient);

    // Act & Assert
    await Assert.ThrowsAsync<QWeatherApiException>(() =>
        weatherService.GetNowAsync("101010100"));
}
```

### 集成测试

```csharp
[Fact]
[Trait("Category", "Integration")]
public async Task RealApiCall_GetWeatherNow_ReturnsValidData()
{
    // Arrange
    var apiKey = TestConfiguration.GetApiKey(); // 从测试配置读取
    var client = new QWeatherClient(apiKey);

    // Act
    var result = await client.Weather.GetNowAsync("101010100");

    // Assert
    result.Should().NotBeNull();
    result.Now.Temperature.Should().BeInRange(-50, 60);
}
```

### 测试工具
- xUnit
- FluentAssertions
- Moq
- Bogus (测试数据生成)

---

## 🔒 安全性和最佳实践

### 安全措施

1. **API密钥保护**
   - 从环境变量或配置文件读取，不硬编码
   - 日志中脱敏（仅显示前4位）
   - 支持Azure Key Vault等密钥管理服务

2. **HTTPS强制**
   - 默认拒绝HTTP连接
   - 仅允许HTTPS API Host

3. **输入验证**
   - 经纬度范围检查（-90到90，-180到180）
   - LocationID格式验证
   - 参数合法性检查

### 性能优化

1. **HttpClient最佳实践**
   - 使用IHttpClientFactory避免socket耗尽
   - 连接池复用
   - 配置合理的超时时间

2. **内存管理**
   - 使用Record类型减少内存占用
   - 避免不必要的字符串拷贝
   - 考虑使用ArrayPool<byte>处理大型响应

3. **异步模式**
   - 所有公共API都是异步的
   - 支持CancellationToken
   - 使用ConfigureAwait(false)

### 代码质量

1. **静态分析**
   - 启用所有.NET Analyzers
   - StyleCop规则
   - Nullable引用类型

2. **代码审查**
   - PR模板和检查清单
   - 至少1个reviewer批准
   - CI/CD自动化检查

---

## 📅 开发路线图

### Phase 1: MVP版本（v1.0）- 预计2-3个月

**目标**: 发布第一个可用版本到NuGet

**里程碑**:
- ✅ 项目初始化和架构搭建 (Week 1)
- ✅ Core层实现 (Week 2-3)
- ✅ GeoAPI服务实现 (Week 4)
- ✅ Weather服务实现 (Week 5-6)
- ✅ Warning服务实现 (Week 7)
- ✅ 单元测试和集成测试 (Week 8)
- ✅ 文档编写 (Week 9)
- ✅ CI/CD配置 (Week 10)
- ✅ 发布到NuGet (Week 11)

**交付物**:
- QWeather.NET.Core v1.0.0
- 中文文档（快速开始、API参考）
- GitHub仓库（README、LICENSE、CONTRIBUTING）

### Phase 2: 扩展功能（v1.1-v1.2）- 预计2个月

**目标**: 增强功能和易用性

**功能**:
- 空气质量API
- 天气指数API
- 分钟预报API
- POI搜索功能
- Extensions包（DI、缓存、重试）

**交付物**:
- QWeather.NET.Core v1.1.0
- QWeather.NET.Extensions v1.0.0
- 扩展文档和示例

### Phase 3: 完整功能（v2.0）- 预计3个月

**目标**: 覆盖所有和风天气API

**功能**:
- 时光机API（历史数据）
- 热带气旋API（台风）
- 海洋数据API
- 太阳辐射/天文API
- 控制台API
- Source Generator优化
- 性能调优

**交付物**:
- QWeather.NET v2.0.0
- 完整示例项目（Console、ASP.NET Core、Blazor）
- 英文文档

---

## 📚 文档策略

### 文档类型

#### 1. README.md（快速开始）
- 项目简介
- 快速安装（NuGet命令）
- 3分钟快速开始示例
- 主要特性列表
- 链接到详细文档

#### 2. API参考文档
- XML注释自动生成
- 每个公共类和方法的详细说明
- 参数说明和返回值
- 使用示例

#### 3. 用户指南
- **快速开始** (`docs/zh-cn/快速开始.md`)
  - 安装
  - 获取API密钥
  - 第一个示例

- **核心概念** (`docs/zh-cn/核心概念.md`)
  - Location类型
  - 多语言支持
  - 单位转换
  - 错误处理

- **API参考** (`docs/zh-cn/API参考/`)
  - GeoAPI
  - Weather API
  - Warning API

- **高级功能** (`docs/zh-cn/高级功能.md`)
  - 依赖注入
  - 缓存策略
  - 重试机制
  - 日志记录

- **最佳实践** (`docs/zh-cn/最佳实践.md`)
  - 性能优化
  - 错误处理模式
  - 安全性建议

- **常见问题** (`docs/zh-cn/常见问题.md`)

#### 4. 贡献指南
- CONTRIBUTING.md (中文)
- Code of Conduct
- 开发环境设置
- PR流程

### 文档维护
- 代码变更时同步更新文档
- 每个PR都要求文档更新
- 定期审查文档准确性

---

## 🌟 开源社区建设

### GitHub仓库配置

**Topics**:
- `csharp`
- `dotnet`
- `weather-api`
- `qweather`
- `sdk`
- `weather-forecast`
- `dotnet10`

**README徽章**:
```markdown
![Build Status](https://github.com/username/QWeather.NET/workflows/CI/badge.svg)
![NuGet Version](https://img.shields.io/nuget/v/QWeather.NET.svg)
![NuGet Downloads](https://img.shields.io/nuget/dt/QWeather.NET.svg)
![License](https://img.shields.io/badge/license-MIT-blue.svg)
```

### Issue模板

#### Bug Report
```markdown
**描述问题**
简洁清晰地描述bug

**复现步骤**
1. 使用API '...'
2. 传入参数 '...'
3. 发生错误

**期望行为**
应该返回什么结果

**实际行为**
实际返回了什么

**环境信息**
- QWeather.NET版本: [如 1.0.0]
- .NET版本: [如 .NET 10]
- 操作系统: [如 Windows 11]

**额外信息**
其他相关信息
```

#### Feature Request
```markdown
**功能描述**
清晰描述你希望添加的功能

**使用场景**
描述这个功能解决什么问题

**建议的实现方式**
如果有想法，可以描述实现方式

**替代方案**
是否考虑过其他解决方案
```

### PR模板

```markdown
## 变更描述
简要描述这个PR的内容

## 变更类型
- [ ] Bug修复
- [ ] 新功能
- [ ] 破坏性变更
- [ ] 文档更新
- [ ] 性能优化
- [ ] 代码重构

## 检查清单
- [ ] 代码遵循项目的代码规范
- [ ] 已添加/更新单元测试
- [ ] 所有测试通过
- [ ] 已更新相关文档
- [ ] 已更新CHANGELOG.md
- [ ] PR标题遵循Conventional Commits规范

## 相关Issue
关闭 #(issue编号)

## 测试说明
描述如何测试这个变更
```

### 社区互动策略

1. **响应时间承诺**
   - Issues: 48小时内首次响应
   - PRs: 72小时内首次审查
   - Discussions: 1周内响应

2. **贡献者激励**
   - 标记 `good first issue` 欢迎新贡献者
   - 认可贡献者（CONTRIBUTORS.md）
   - 及时合并高质量PR

3. **社区沟通渠道**
   - GitHub Discussions（主要）
   - QQ群/微信群（可选）
   - 博客文章和教程

---

## 🚀 CI/CD流程

### GitHub Actions Workflow

#### CI Pipeline (`.github/workflows/ci.yml`)

```yaml
name: CI

on:
  push:
    branches: [ main, dev ]
  pull_request:
    branches: [ main ]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore --configuration Release

      - name: Test
        run: dotnet test --no-build --verbosity normal --collect:"XPlat Code Coverage"

      - name: Upload coverage to Codecov
        uses: codecov/codecov-action@v3
```

#### Publish Pipeline (`.github/workflows/publish.yml`)

```yaml
name: Publish to NuGet

on:
  push:
    tags:
      - 'v*.*.*'

jobs:
  publish:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Pack
        run: dotnet pack --configuration Release --output ./artifacts

      - name: Push to NuGet
        run: dotnet nuget push ./artifacts/*.nupkg --api-key ${{secrets.NUGET_API_KEY}} --source https://api.nuget.org/v3/index.json

      - name: Create GitHub Release
        uses: softprops/action-gh-release@v1
        with:
          files: ./artifacts/*.nupkg
          generate_release_notes: true
```

---

## 📊 成功指标和监控

### 技术指标
- ✅ 单元测试覆盖率 ≥ 80%
- ✅ 集成测试覆盖所有API端点
- ✅ CI构建成功率 ≥ 95%
- ✅ NuGet包下载量增长
- ✅ 代码质量评分（Sonar）≥ A级

### 社区指标
- GitHub Stars
- Fork数量
- Open/Closed Issues比例
- PR贡献者数量
- 文档访问量

### 用户反馈
- Issue质量和频率
- 功能请求类型
- 社区讨论活跃度

---

## 🔄 版本管理策略

### 语义化版本（SemVer 2.0）

格式: `MAJOR.MINOR.PATCH`

- **MAJOR**: 破坏性变更（不向后兼容）
- **MINOR**: 新功能（向后兼容）
- **PATCH**: Bug修复（向后兼容）

### 版本历史示例

```
v1.0.0 (2025-03-01) - 首个稳定版本
├── GeoAPI: 城市搜索、热门城市
├── WeatherAPI: 实时、每日、逐小时预报
└── WarningAPI: 实时预警

v1.1.0 (2025-05-01) - 功能扩展
├── GeoAPI: 新增POI搜索
├── 新增空气质量API
└── 新增天气指数API

v1.2.0 (2025-06-01) - Extensions包
├── 依赖注入支持
├── 缓存机制
└── Polly重试策略

v2.0.0 (2025-09-01) - 完整覆盖
├── 所有12个API类别
├── 性能优化
└── 破坏性变更：重构部分API
```

---

## 📖 参考资源

### 官方文档
- [和风天气开发文档](https://dev.qweather.com/docs/api/)
- [和风天气控制台](https://console.qweather.com/)

### .NET资源
- [.NET 10 文档](https://docs.microsoft.com/dotnet/)
- [HttpClientFactory最佳实践](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests)
- [System.Text.Json文档](https://docs.microsoft.com/en-us/dotnet/standard/serialization/system-text-json-overview)

### 开源参考
- [Octokit.NET](https://github.com/octokit/octokit.net) - GitHub API的.NET客户端
- [Azure SDK for .NET](https://github.com/Azure/azure-sdk-for-net) - 微软官方SDK设计模式
- [RestSharp](https://github.com/restsharp/RestSharp) - 成熟的REST客户端库

---

## 🎯 关键成功因素

1. **用户体验优先**
   - 简单易用的API设计
   - 清晰的错误信息
   - 完善的文档

2. **代码质量**
   - 高测试覆盖率
   - 遵循最佳实践
   - 持续代码审查

3. **社区建设**
   - 及时响应反馈
   - 欢迎贡献者
   - 保持项目活跃

4. **持续迭代**
   - 定期发布新版本
   - 及时修复bug
   - 倾听用户需求

---

## 📝 附录

### A. 和风天气API概览

| API类别 | MVP | Phase 2 | Phase 3 | 说明 |
|---------|-----|---------|---------|------|
| GeoAPI | ✅ 部分 | ✅ 完整 | - | 城市搜索、热门城市、POI |
| 天气预报 | ✅ 核心 | ✅ 完整 | - | 实时、每日、逐小时、格点 |
| 预警 | ✅ | - | - | 实时天气预警 |
| 空气质量 | - | ✅ | - | 实时和预报AQI |
| 天气指数 | - | ✅ | - | 生活指数 |
| 分钟预报 | - | ✅ | - | 中国1公里精度降雨 |
| 时光机 | - | - | ✅ | 历史数据 |
| 台风 | - | - | ✅ | 热带气旋 |
| 海洋 | - | - | ✅ | 潮汐数据 |
| 太阳辐射 | - | - | ✅ | DNI/DHI/GHI |
| 天文 | - | - | ✅ | 日月数据 |
| 控制台API | - | - | ✅ | 账号统计 |

### B. 技术债务和未来优化

**已识别的技术债务**:
1. Source Generator优化（Phase 3）
2. 更细粒度的缓存控制
3. 支持自定义序列化器
4. 支持更多认证方式

**性能优化方向**:
1. 使用`Span<T>`和`Memory<T>`减少内存分配
2. 实现连接池的精细控制
3. 考虑使用gRPC（如果和风提供）
4. 批量请求支持

### C. 许可证和法律声明

**SDK许可证**: MIT License

**和风天气API使用条款**:
- 使用SDK需要遵守和风天气的服务条款
- API密钥由和风天气控制台获取
- 请求配额和限制由和风天气账号类型决定

**免责声明**:
此SDK为非官方实现，与和风天气无官方关联。数据准确性和可用性由和风天气API保证，SDK仅提供访问接口。

---

**文档版本**: 1.0
**最后更新**: 2025-12-23
**维护者**: [您的名字]
**联系方式**: [您的邮箱/GitHub]

---

> 💡 **下一步行动**:
> 1. 审查和确认此PRD
> 2. 创建GitHub仓库和初始化项目结构
> 3. 开始Phase 1开发
> 4. 设置CI/CD流程
> 5. 编写第一批单元测试

**祝项目成功！** 🎉
