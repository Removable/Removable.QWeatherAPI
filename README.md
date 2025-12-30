# QWeather.NET

[![NuGet](https://img.shields.io/nuget/v/QWeather.NET.svg)](https://www.nuget.org/packages/QWeather.NET/)
[![License](https://img.shields.io/github/license/Removable/QWeather.NET)](LICENSE)

和风天气 (QWeather) 官方 API 的 .NET SDK，提供简单、强大、可扩展的天气数据访问能力。

## 特性

- 🚀 **简单易用** - 一行代码即可获取天气数据
- 🔧 **功能完整** - 支持城市搜索、实时天气、天气预报、天气预警等核心功能
- 💉 **依赖注入** - 原生支持 Microsoft.Extensions.DependencyInjection
- 🔄 **异步优先** - 所有 API 均为异步设计
- 📝 **强类型** - 完整的类型定义，享受 IDE 智能提示
- 🛡️ **异常处理** - 清晰的异常层次结构，便于错误处理

## 安装

```bash
# 核心包
dotnet add package QWeather.NET

# 扩展包（可选，提供 DI 支持）
dotnet add package QWeather.NET.Extensions
```

## 快速开始

### 基本用法

```csharp
using QWeather.NET;

// 创建客户端
using var client = new QWeatherClient("your-api-key");

// 获取实时天气
var weather = await client.Weather.GetNowAsync("101010100");
Console.WriteLine($"温度: {weather.Now?.Temp}°C");
Console.WriteLine($"天气: {weather.Now?.Text}");

// 获取7天预报
var daily = await client.Weather.GetDailyAsync("101010100", 7);
foreach (var day in daily.Daily)
{
    Console.WriteLine($"{day.FxDate}: {day.TempMin}°C ~ {day.TempMax}°C");
}

// 城市搜索
var cities = await client.Geo.CityLookupAsync("北京");
foreach (var city in cities.Location)
{
    Console.WriteLine($"{city.Name} ({city.Id}) - {city.Country}");
}
```

### 使用经纬度坐标

```csharp
// 支持隐式转换
var weather = await client.Weather.GetNowAsync((116.41, 39.92));

// 或者显式创建
var location = new Coordinate(116.41, 39.92);
var weather = await client.Weather.GetNowAsync(location);
```

### 配置选项

```csharp
var options = new QWeatherOptions
{
    ApiKey = "your-api-key",
    ApiHost = "api.qweather.com",      // 付费订阅使用此域名
    DefaultLanguage = Language.En,      // 默认语言
    DefaultUnit = Unit.Imperial,        // 默认单位（英制）
    Timeout = TimeSpan.FromSeconds(60)  // 超时时间
};

using var client = new QWeatherClient(options);
```

### 依赖注入

```csharp
// Program.cs 或 Startup.cs
services.AddQWeather(options =>
{
    options.ApiKey = "your-api-key";
    options.DefaultLanguage = Language.ZhHans;
});

// 或者从配置文件读取
services.AddQWeather(configuration);

// 在服务中使用
public class WeatherService
{
    private readonly QWeatherClient _client;

    public WeatherService(QWeatherClient client)
    {
        _client = client;
    }

    public async Task<string> GetCurrentWeatherAsync(string location)
    {
        var weather = await _client.Weather.GetNowAsync(location);
        return weather.Now?.Text ?? "未知";
    }
}
```

### appsettings.json 配置示例

```json
{
  "QWeather": {
    "ApiKey": "your-api-key",
    "ApiHost": "devapi.qweather.com",
    "DefaultLanguage": "ZhHans",
    "DefaultUnit": "Metric",
    "Timeout": "00:00:30"
  }
}
```

## API 参考

### QWeatherClient

主入口类，提供以下服务：

| 属性        | 类型                | 说明     |
|-----------|-------------------|--------|
| `Geo`     | `IGeoService`     | 地理位置服务 |
| `Weather` | `IWeatherService` | 天气服务   |
| `Warning` | `IWarningService` | 预警服务   |

### IGeoService

| 方法                  | 说明     |
|---------------------|--------|
| `CityLookupAsync`   | 城市搜索   |
| `GetTopCitiesAsync` | 获取热门城市 |

### IWeatherService

| 方法               | 说明                      |
|------------------|-------------------------|
| `GetNowAsync`    | 获取实时天气                  |
| `GetDailyAsync`  | 获取每日天气预报（3/7/10/15/30天） |
| `GetHourlyAsync` | 获取逐小时天气预报（24/72/168小时）  |

### IWarningService

| 方法                | 说明       |
|-------------------|----------|
| `GetWarningAsync` | 获取实时天气预警 |

## 错误处理

SDK 提供清晰的异常层次结构：

```csharp
try
{
    var weather = await client.Weather.GetNowAsync("invalid-location");
}
catch (QWeatherAuthenticationException ex)
{
    // API密钥错误
    Console.WriteLine($"认证失败: {ex.Message}");
}
catch (QWeatherRateLimitException ex)
{
    // 超过请求限制
    Console.WriteLine($"请求过多，建议等待: {ex.RetryAfter}");
}
catch (QWeatherApiException ex)
{
    // 其他API错误
    Console.WriteLine($"API错误 [{ex.StatusCode}]: {ex.Message}");
}
catch (QWeatherHttpException ex)
{
    // 网络错误
    Console.WriteLine($"网络错误: {ex.Message}");
}
```

## 支持的语言

- 简体中文 (zh-hans)
- 繁体中文 (zh-hant)
- 英文 (en)
- 德语 (de)
- 西班牙语 (es)
- 法语 (fr)
- 意大利语 (it)
- 日语 (ja)
- 韩语 (ko)
- 俄语 (ru)
- 更多...

## 路线图

- [x] 核心框架
- [x] 城市搜索 API
- [x] 实时天气 API
- [x] 天气预报 API
- [x] 天气预警 API
- [ ] 分钟级降水 API
- [ ] 空气质量 API
- [ ] 生活指数 API
- [ ] 天文 API
- [ ] 缓存支持
- [ ] 重试策略 (Polly)

## 许可证

[MIT License](LICENSE)

## 贡献

欢迎提交 Issue 和 Pull Request！

## 相关链接

- [和风天气官网](https://www.qweather.com/)
- [和风天气开发文档](https://dev.qweather.com/docs/api/)
