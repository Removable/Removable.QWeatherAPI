# Models Layer - 详细设计

## 1. 组件概览

Models层负责定义所有数据传输对象（DTO），包括请求参数、响应数据、通用类型和枚举。

```
Models Layer
├── Common/                 # 通用模型
│   ├── Location.cs         # 位置抽象
│   ├── QWeatherResponse.cs # 响应基类
│   ├── ReferInfo.cs        # 数据来源信息
│   └── QueryOptions.cs     # 查询选项基类
├── Enums/                  # 枚举定义
│   ├── Language.cs
│   ├── Unit.cs
│   └── StatusCode.cs
├── Geo/                    # 地理API模型
│   ├── CityInfo.cs
│   ├── CityLookupResponse.cs
│   └── TopCityResponse.cs
├── Weather/                # 天气API模型
│   ├── WeatherNow.cs
│   ├── WeatherDaily.cs
│   ├── WeatherHourly.cs
│   └── *Response.cs
└── Warning/                # 预警API模型
    ├── WarningInfo.cs
    └── WeatherWarningResponse.cs
```

---

## 2. 通用模型设计

### 2.1 Location类型系统

```csharp
namespace QWeather.NET.Core.Models.Common;

/// <summary>
/// 位置抽象基类
/// </summary>
/// <remarks>
/// 支持LocationID和经纬度坐标两种方式指定位置
/// </remarks>
public abstract record Location
{
    /// <summary>
    /// 转换为API查询字符串
    /// </summary>
    public abstract string ToQueryString();

    /// <summary>
    /// 从字符串隐式转换为LocationId
    /// </summary>
    public static implicit operator Location(string locationId) =>
        new LocationId(locationId);

    /// <summary>
    /// 从元组隐式转换为Coordinate
    /// </summary>
    public static implicit operator Location((double Longitude, double Latitude) coord) =>
        new Coordinate(coord.Longitude, coord.Latitude);

    /// <summary>
    /// 解析字符串为Location
    /// </summary>
    public static Location Parse(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        // 检查是否是坐标格式 (经度,纬度)
        if (value.Contains(','))
        {
            var parts = value.Split(',');
            if (parts.Length == 2 &&
                double.TryParse(parts[0].Trim(), out var lon) &&
                double.TryParse(parts[1].Trim(), out var lat))
            {
                return new Coordinate(lon, lat);
            }
        }

        return new LocationId(value);
    }
}

/// <summary>
/// 位置ID（城市ID或区域ID）
/// </summary>
/// <param name="Value">位置ID值</param>
public sealed record LocationId(string Value) : Location
{
    /// <summary>
    /// 位置ID值
    /// </summary>
    public string Value { get; init; } = Value ?? throw new ArgumentNullException(nameof(Value));

    public override string ToQueryString() => Value;

    public override string ToString() => Value;
}

/// <summary>
/// 经纬度坐标
/// </summary>
/// <param name="Longitude">经度 (-180 ~ 180)</param>
/// <param name="Latitude">纬度 (-90 ~ 90)</param>
public sealed record Coordinate(double Longitude, double Latitude) : Location
{
    /// <summary>
    /// 经度
    /// </summary>
    public double Longitude { get; init; } = ValidateLongitude(Longitude);

    /// <summary>
    /// 纬度
    /// </summary>
    public double Latitude { get; init; } = ValidateLatitude(Latitude);

    public override string ToQueryString() => $"{Longitude:F2},{Latitude:F2}";

    public override string ToString() => $"({Longitude:F4}, {Latitude:F4})";

    private static double ValidateLongitude(double value)
    {
        if (value < -180 || value > 180)
            throw new ArgumentOutOfRangeException(
                nameof(value),
                $"Longitude must be between -180 and 180, got {value}");
        return value;
    }

    private static double ValidateLatitude(double value)
    {
        if (value < -90 || value > 90)
            throw new ArgumentOutOfRangeException(
                nameof(value),
                $"Latitude must be between -90 and 90, got {value}");
        return value;
    }
}
```

### 2.2 响应基类

```csharp
namespace QWeather.NET.Core.Models.Common;

/// <summary>
/// 和风天气API响应基类
/// </summary>
public abstract record QWeatherResponse
{
    /// <summary>
    /// API状态码
    /// </summary>
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// 最近更新时间
    /// </summary>
    [JsonPropertyName("updateTime")]
    public DateTimeOffset UpdateTime { get; init; }

    /// <summary>
    /// 响应式页面链接
    /// </summary>
    [JsonPropertyName("fxLink")]
    public string? FxLink { get; init; }

    /// <summary>
    /// 数据来源信息
    /// </summary>
    [JsonPropertyName("refer")]
    public ReferInfo? Refer { get; init; }

    /// <summary>
    /// 请求是否成功
    /// </summary>
    [JsonIgnore]
    public bool IsSuccess => Code == "200";

    /// <summary>
    /// 解析后的状态码
    /// </summary>
    [JsonIgnore]
    public StatusCode StatusCode => Enum.TryParse<StatusCode>(Code, out var result)
        ? result
        : StatusCode.Unknown;

    /// <summary>
    /// 如果请求失败则抛出异常
    /// </summary>
    public void ThrowIfError()
    {
        if (!IsSuccess)
        {
            throw new QWeatherApiException(StatusCode, GetErrorMessage());
        }
    }

    /// <summary>
    /// 获取错误消息
    /// </summary>
    protected virtual string GetErrorMessage() => StatusCode switch
    {
        StatusCode.NoData => "Request succeeded but no data available",
        StatusCode.BadRequest => "Invalid request parameters",
        StatusCode.Unauthorized => "Authentication failed",
        StatusCode.Forbidden => "Access denied",
        StatusCode.NotFound => "Resource not found",
        StatusCode.TooManyRequests => "Rate limit exceeded",
        StatusCode.InternalServerError => "Server error",
        _ => $"Request failed with code: {Code}"
    };
}

/// <summary>
/// 数据来源信息
/// </summary>
public sealed record ReferInfo
{
    /// <summary>
    /// 数据来源
    /// </summary>
    [JsonPropertyName("sources")]
    public IReadOnlyList<string> Sources { get; init; } = Array.Empty<string>();

    /// <summary>
    /// 许可证信息
    /// </summary>
    [JsonPropertyName("license")]
    public IReadOnlyList<string> License { get; init; } = Array.Empty<string>();
}
```

### 2.3 查询选项基类

```csharp
namespace QWeather.NET.Core.Models.Common;

/// <summary>
/// 查询选项基类
/// </summary>
public abstract record QueryOptions
{
    /// <summary>
    /// 语言
    /// </summary>
    public Language? Language { get; init; }

    /// <summary>
    /// 单位
    /// </summary>
    public Unit? Unit { get; init; }

    /// <summary>
    /// 转换为查询参数字典
    /// </summary>
    public virtual IDictionary<string, string?> ToQueryParameters()
    {
        var parameters = new Dictionary<string, string?>();

        if (Language.HasValue)
        {
            parameters["lang"] = Language.Value.ToApiValue();
        }

        if (Unit.HasValue)
        {
            parameters["unit"] = Unit.Value.ToApiValue();
        }

        return parameters;
    }
}

/// <summary>
/// 天气查询选项
/// </summary>
public sealed record WeatherQueryOptions : QueryOptions
{
    // 天气API特有的选项可以在这里添加
}

/// <summary>
/// 城市查询选项
/// </summary>
public sealed record CityLookupOptions : QueryOptions
{
    /// <summary>
    /// 行政区划范围
    /// </summary>
    public string? Adm { get; init; }

    /// <summary>
    /// 返回结果数量 (1-20)
    /// </summary>
    public int? Number { get; init; }

    /// <summary>
    /// 搜索范围（国家代码）
    /// </summary>
    public string? Range { get; init; }

    public override IDictionary<string, string?> ToQueryParameters()
    {
        var parameters = base.ToQueryParameters();

        if (!string.IsNullOrEmpty(Adm))
            parameters["adm"] = Adm;

        if (Number.HasValue)
            parameters["number"] = Number.Value.ToString();

        if (!string.IsNullOrEmpty(Range))
            parameters["range"] = Range;

        return parameters;
    }
}

/// <summary>
/// 热门城市查询选项
/// </summary>
public sealed record TopCityOptions : QueryOptions
{
    /// <summary>
    /// 返回结果数量
    /// </summary>
    public int? Number { get; init; }

    /// <summary>
    /// 搜索范围（国家代码）
    /// </summary>
    public string? Range { get; init; }

    public override IDictionary<string, string?> ToQueryParameters()
    {
        var parameters = base.ToQueryParameters();

        if (Number.HasValue)
            parameters["number"] = Number.Value.ToString();

        if (!string.IsNullOrEmpty(Range))
            parameters["range"] = Range;

        return parameters;
    }
}

/// <summary>
/// 预警查询选项
/// </summary>
public sealed record WarningQueryOptions : QueryOptions
{
    // 预警API特有的选项
}
```

---

## 3. 枚举定义

### 3.1 Language枚举

```csharp
namespace QWeather.NET.Core.Models.Enums;

/// <summary>
/// 语言选项
/// </summary>
public enum Language
{
    /// <summary>简体中文 (默认)</summary>
    [EnumMember(Value = "zh-hans")]
    ZhHans = 0,

    /// <summary>繁体中文</summary>
    [EnumMember(Value = "zh-hant")]
    ZhHant,

    /// <summary>英文</summary>
    [EnumMember(Value = "en")]
    En,

    /// <summary>德语</summary>
    [EnumMember(Value = "de")]
    De,

    /// <summary>西班牙语</summary>
    [EnumMember(Value = "es")]
    Es,

    /// <summary>法语</summary>
    [EnumMember(Value = "fr")]
    Fr,

    /// <summary>意大利语</summary>
    [EnumMember(Value = "it")]
    It,

    /// <summary>日语</summary>
    [EnumMember(Value = "ja")]
    Ja,

    /// <summary>韩语</summary>
    [EnumMember(Value = "ko")]
    Ko,

    /// <summary>俄语</summary>
    [EnumMember(Value = "ru")]
    Ru,

    /// <summary>印地语</summary>
    [EnumMember(Value = "hi")]
    Hi,

    /// <summary>泰语</summary>
    [EnumMember(Value = "th")]
    Th,

    /// <summary>阿拉伯语</summary>
    [EnumMember(Value = "ar")]
    Ar,

    /// <summary>葡萄牙语</summary>
    [EnumMember(Value = "pt")]
    Pt,

    /// <summary>荷兰语</summary>
    [EnumMember(Value = "nl")]
    Nl,

    /// <summary>土耳其语</summary>
    [EnumMember(Value = "tr")]
    Tr
}

/// <summary>
/// Language扩展方法
/// </summary>
public static class LanguageExtensions
{
    private static readonly Dictionary<Language, string> _values = new()
    {
        [Language.ZhHans] = "zh-hans",
        [Language.ZhHant] = "zh-hant",
        [Language.En] = "en",
        [Language.De] = "de",
        [Language.Es] = "es",
        [Language.Fr] = "fr",
        [Language.It] = "it",
        [Language.Ja] = "ja",
        [Language.Ko] = "ko",
        [Language.Ru] = "ru",
        [Language.Hi] = "hi",
        [Language.Th] = "th",
        [Language.Ar] = "ar",
        [Language.Pt] = "pt",
        [Language.Nl] = "nl",
        [Language.Tr] = "tr"
    };

    /// <summary>
    /// 转换为API参数值
    /// </summary>
    public static string ToApiValue(this Language language) =>
        _values.TryGetValue(language, out var value) ? value : "zh-hans";
}
```

### 3.2 Unit枚举

```csharp
namespace QWeather.NET.Core.Models.Enums;

/// <summary>
/// 度量单位
/// </summary>
public enum Unit
{
    /// <summary>
    /// 公制单位 (默认)
    /// 温度: °C, 风速: km/h, 气压: hPa, 能见度: km
    /// </summary>
    [EnumMember(Value = "m")]
    Metric = 0,

    /// <summary>
    /// 英制单位
    /// 温度: °F, 风速: mph, 气压: inHg, 能见度: mi
    /// </summary>
    [EnumMember(Value = "i")]
    Imperial
}

/// <summary>
/// Unit扩展方法
/// </summary>
public static class UnitExtensions
{
    /// <summary>
    /// 转换为API参数值
    /// </summary>
    public static string ToApiValue(this Unit unit) => unit switch
    {
        Unit.Metric => "m",
        Unit.Imperial => "i",
        _ => "m"
    };
}
```

### 3.3 StatusCode枚举

```csharp
namespace QWeather.NET.Core.Models.Enums;

/// <summary>
/// API状态码
/// </summary>
public enum StatusCode
{
    /// <summary>未知状态</summary>
    Unknown = 0,

    /// <summary>请求成功</summary>
    Success = 200,

    /// <summary>请求成功，但没有查询到任何数据</summary>
    NoData = 204,

    /// <summary>请求参数错误</summary>
    BadRequest = 400,

    /// <summary>认证失败</summary>
    Unauthorized = 401,

    /// <summary>无访问权限</summary>
    Forbidden = 403,

    /// <summary>请求的数据或地区不存在</summary>
    NotFound = 404,

    /// <summary>超过访问次数或余额不足</summary>
    TooManyRequests = 429,

    /// <summary>服务器内部错误</summary>
    InternalServerError = 500
}

/// <summary>
/// StatusCode扩展方法
/// </summary>
public static class StatusCodeExtensions
{
    /// <summary>
    /// 是否为成功状态
    /// </summary>
    public static bool IsSuccess(this StatusCode code) =>
        code is StatusCode.Success or StatusCode.NoData;

    /// <summary>
    /// 是否可重试
    /// </summary>
    public static bool IsRetryable(this StatusCode code) =>
        code is StatusCode.TooManyRequests or StatusCode.InternalServerError;

    /// <summary>
    /// 是否为客户端错误
    /// </summary>
    public static bool IsClientError(this StatusCode code) =>
        code is StatusCode.BadRequest or StatusCode.Unauthorized or
        StatusCode.Forbidden or StatusCode.NotFound;

    /// <summary>
    /// 获取描述信息
    /// </summary>
    public static string GetDescription(this StatusCode code) => code switch
    {
        StatusCode.Success => "请求成功",
        StatusCode.NoData => "请求成功，但没有数据",
        StatusCode.BadRequest => "请求参数错误",
        StatusCode.Unauthorized => "认证失败",
        StatusCode.Forbidden => "无访问权限",
        StatusCode.NotFound => "数据不存在",
        StatusCode.TooManyRequests => "超过访问限制",
        StatusCode.InternalServerError => "服务器错误",
        _ => "未知错误"
    };
}
```

---

## 4. Geo模型

### 4.1 CityInfo

```csharp
namespace QWeather.NET.Core.Models.Geo;

/// <summary>
/// 城市信息
/// </summary>
public sealed record CityInfo : Location
{
    /// <summary>
    /// 地区/城市名称
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 地区/城市ID
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// 经度
    /// </summary>
    [JsonPropertyName("lon")]
    public decimal Longitude { get; init; }

    /// <summary>
    /// 纬度
    /// </summary>
    [JsonPropertyName("lat")]
    public decimal Latitude { get; init; }

    /// <summary>
    /// 上级行政区划名称
    /// </summary>
    [JsonPropertyName("adm2")]
    public string Adm2 { get; init; } = string.Empty;

    /// <summary>
    /// 一级行政区划名称
    /// </summary>
    [JsonPropertyName("adm1")]
    public string Adm1 { get; init; } = string.Empty;

    /// <summary>
    /// 国家名称
    /// </summary>
    [JsonPropertyName("country")]
    public string Country { get; init; } = string.Empty;

    /// <summary>
    /// 时区
    /// </summary>
    [JsonPropertyName("tz")]
    public string TimeZone { get; init; } = string.Empty;

    /// <summary>
    /// UTC时间偏移
    /// </summary>
    [JsonPropertyName("utcOffset")]
    public string UtcOffset { get; init; } = string.Empty;

    /// <summary>
    /// 是否夏令时
    /// </summary>
    [JsonPropertyName("isDst")]
    public string IsDst { get; init; } = string.Empty;

    /// <summary>
    /// 地区/城市类型
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// 地区评分
    /// </summary>
    [JsonPropertyName("rank")]
    public string Rank { get; init; } = string.Empty;

    /// <summary>
    /// 该地区的天气预报链接
    /// </summary>
    [JsonPropertyName("fxLink")]
    public string? FxLink { get; init; }

    public override string ToQueryString() => Id;

    public override string ToString() => $"{Name} ({Id})";
}
```

### 4.2 响应模型

```csharp
namespace QWeather.NET.Core.Models.Geo;

/// <summary>
/// 城市搜索响应
/// </summary>
public sealed record CityLookupResponse : QWeatherResponse
{
    /// <summary>
    /// 城市列表
    /// </summary>
    [JsonPropertyName("location")]
    public IReadOnlyList<CityInfo> Location { get; init; } = Array.Empty<CityInfo>();

    /// <summary>
    /// 是否有结果
    /// </summary>
    [JsonIgnore]
    public bool HasResults => Location.Count > 0;

    /// <summary>
    /// 第一个结果（如果存在）
    /// </summary>
    [JsonIgnore]
    public CityInfo? FirstOrDefault => Location.FirstOrDefault();
}

/// <summary>
/// 热门城市响应
/// </summary>
public sealed record TopCityResponse : QWeatherResponse
{
    /// <summary>
    /// 热门城市列表
    /// </summary>
    [JsonPropertyName("topCityList")]
    public IReadOnlyList<CityInfo> TopCityList { get; init; } = Array.Empty<CityInfo>();
}
```

---

## 5. Weather模型

### 5.1 WeatherNow

```csharp
namespace QWeather.NET.Core.Models.Weather;

/// <summary>
/// 实时天气数据
/// </summary>
public sealed record WeatherNow
{
    /// <summary>
    /// 数据观测时间
    /// </summary>
    [JsonPropertyName("obsTime")]
    public DateTimeOffset ObservationTime { get; init; }

    /// <summary>
    /// 温度（默认单位：°C）
    /// </summary>
    [JsonPropertyName("temp")]
    public decimal Temperature { get; init; }

    /// <summary>
    /// 体感温度（默认单位：°C）
    /// </summary>
    [JsonPropertyName("feelsLike")]
    public decimal FeelsLike { get; init; }

    /// <summary>
    /// 天气图标代码
    /// </summary>
    /// <remarks>
    /// 参考 https://icons.qweather.com/
    /// </remarks>
    [JsonPropertyName("icon")]
    public string Icon { get; init; } = string.Empty;

    /// <summary>
    /// 天气状况文字描述
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;

    /// <summary>
    /// 风向360度角
    /// </summary>
    [JsonPropertyName("wind360")]
    public int Wind360 { get; init; }

    /// <summary>
    /// 风向描述
    /// </summary>
    [JsonPropertyName("windDir")]
    public string WindDir { get; init; } = string.Empty;

    /// <summary>
    /// 风力等级
    /// </summary>
    [JsonPropertyName("windScale")]
    public string WindScale { get; init; } = string.Empty;

    /// <summary>
    /// 风速（默认单位：km/h）
    /// </summary>
    [JsonPropertyName("windSpeed")]
    public decimal WindSpeed { get; init; }

    /// <summary>
    /// 相对湿度（%）
    /// </summary>
    [JsonPropertyName("humidity")]
    public int Humidity { get; init; }

    /// <summary>
    /// 1小时降水量（默认单位：mm）
    /// </summary>
    [JsonPropertyName("precip")]
    public decimal Precip { get; init; }

    /// <summary>
    /// 大气压强（默认单位：hPa）
    /// </summary>
    [JsonPropertyName("pressure")]
    public int Pressure { get; init; }

    /// <summary>
    /// 能见度（默认单位：km）
    /// </summary>
    [JsonPropertyName("vis")]
    public decimal Visibility { get; init; }

    /// <summary>
    /// 云量（%），可能为空
    /// </summary>
    [JsonPropertyName("cloud")]
    public int? Cloud { get; init; }

    /// <summary>
    /// 露点温度（默认单位：°C），可能为空
    /// </summary>
    [JsonPropertyName("dew")]
    public decimal? Dew { get; init; }
}

/// <summary>
/// 实时天气响应
/// </summary>
public sealed record WeatherNowResponse : QWeatherResponse
{
    /// <summary>
    /// 实时天气数据
    /// </summary>
    [JsonPropertyName("now")]
    public WeatherNow Now { get; init; } = null!;
}
```

### 5.2 WeatherDaily

```csharp
namespace QWeather.NET.Core.Models.Weather;

/// <summary>
/// 每日天气预报数据
/// </summary>
public sealed record WeatherDaily
{
    /// <summary>
    /// 预报日期
    /// </summary>
    [JsonPropertyName("fxDate")]
    public DateOnly ForecastDate { get; init; }

    /// <summary>
    /// 日出时间
    /// </summary>
    [JsonPropertyName("sunrise")]
    public string? Sunrise { get; init; }

    /// <summary>
    /// 日落时间
    /// </summary>
    [JsonPropertyName("sunset")]
    public string? Sunset { get; init; }

    /// <summary>
    /// 月升时间
    /// </summary>
    [JsonPropertyName("moonrise")]
    public string? Moonrise { get; init; }

    /// <summary>
    /// 月落时间
    /// </summary>
    [JsonPropertyName("moonset")]
    public string? Moonset { get; init; }

    /// <summary>
    /// 月相名称
    /// </summary>
    [JsonPropertyName("moonPhase")]
    public string? MoonPhase { get; init; }

    /// <summary>
    /// 月相图标代码
    /// </summary>
    [JsonPropertyName("moonPhaseIcon")]
    public string? MoonPhaseIcon { get; init; }

    /// <summary>
    /// 最高温度
    /// </summary>
    [JsonPropertyName("tempMax")]
    public decimal TempMax { get; init; }

    /// <summary>
    /// 最低温度
    /// </summary>
    [JsonPropertyName("tempMin")]
    public decimal TempMin { get; init; }

    /// <summary>
    /// 白天天气图标代码
    /// </summary>
    [JsonPropertyName("iconDay")]
    public string IconDay { get; init; } = string.Empty;

    /// <summary>
    /// 白天天气描述
    /// </summary>
    [JsonPropertyName("textDay")]
    public string TextDay { get; init; } = string.Empty;

    /// <summary>
    /// 夜间天气图标代码
    /// </summary>
    [JsonPropertyName("iconNight")]
    public string IconNight { get; init; } = string.Empty;

    /// <summary>
    /// 夜间天气描述
    /// </summary>
    [JsonPropertyName("textNight")]
    public string TextNight { get; init; } = string.Empty;

    /// <summary>
    /// 白天风向360度角
    /// </summary>
    [JsonPropertyName("wind360Day")]
    public int Wind360Day { get; init; }

    /// <summary>
    /// 白天风向
    /// </summary>
    [JsonPropertyName("windDirDay")]
    public string WindDirDay { get; init; } = string.Empty;

    /// <summary>
    /// 白天风力等级
    /// </summary>
    [JsonPropertyName("windScaleDay")]
    public string WindScaleDay { get; init; } = string.Empty;

    /// <summary>
    /// 白天风速
    /// </summary>
    [JsonPropertyName("windSpeedDay")]
    public decimal WindSpeedDay { get; init; }

    /// <summary>
    /// 夜间风向360度角
    /// </summary>
    [JsonPropertyName("wind360Night")]
    public int Wind360Night { get; init; }

    /// <summary>
    /// 夜间风向
    /// </summary>
    [JsonPropertyName("windDirNight")]
    public string WindDirNight { get; init; } = string.Empty;

    /// <summary>
    /// 夜间风力等级
    /// </summary>
    [JsonPropertyName("windScaleNight")]
    public string WindScaleNight { get; init; } = string.Empty;

    /// <summary>
    /// 夜间风速
    /// </summary>
    [JsonPropertyName("windSpeedNight")]
    public decimal WindSpeedNight { get; init; }

    /// <summary>
    /// 相对湿度
    /// </summary>
    [JsonPropertyName("humidity")]
    public int Humidity { get; init; }

    /// <summary>
    /// 降水量
    /// </summary>
    [JsonPropertyName("precip")]
    public decimal Precip { get; init; }

    /// <summary>
    /// 大气压强
    /// </summary>
    [JsonPropertyName("pressure")]
    public int Pressure { get; init; }

    /// <summary>
    /// 能见度
    /// </summary>
    [JsonPropertyName("vis")]
    public decimal Visibility { get; init; }

    /// <summary>
    /// 云量
    /// </summary>
    [JsonPropertyName("cloud")]
    public int? Cloud { get; init; }

    /// <summary>
    /// 紫外线强度指数
    /// </summary>
    [JsonPropertyName("uvIndex")]
    public int UvIndex { get; init; }
}

/// <summary>
/// 每日天气预报响应
/// </summary>
public sealed record WeatherDailyResponse : QWeatherResponse
{
    /// <summary>
    /// 每日预报数据列表
    /// </summary>
    [JsonPropertyName("daily")]
    public IReadOnlyList<WeatherDaily> Daily { get; init; } = Array.Empty<WeatherDaily>();

    /// <summary>
    /// 今天的预报（如果存在）
    /// </summary>
    [JsonIgnore]
    public WeatherDaily? Today => Daily.FirstOrDefault(d =>
        d.ForecastDate == DateOnly.FromDateTime(DateTime.Today));

    /// <summary>
    /// 明天的预报（如果存在）
    /// </summary>
    [JsonIgnore]
    public WeatherDaily? Tomorrow => Daily.FirstOrDefault(d =>
        d.ForecastDate == DateOnly.FromDateTime(DateTime.Today.AddDays(1)));
}
```

### 5.3 WeatherHourly

```csharp
namespace QWeather.NET.Core.Models.Weather;

/// <summary>
/// 逐小时天气预报数据
/// </summary>
public sealed record WeatherHourly
{
    /// <summary>
    /// 预报时间
    /// </summary>
    [JsonPropertyName("fxTime")]
    public DateTimeOffset ForecastTime { get; init; }

    /// <summary>
    /// 温度
    /// </summary>
    [JsonPropertyName("temp")]
    public decimal Temperature { get; init; }

    /// <summary>
    /// 天气图标代码
    /// </summary>
    [JsonPropertyName("icon")]
    public string Icon { get; init; } = string.Empty;

    /// <summary>
    /// 天气描述
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;

    /// <summary>
    /// 风向360度角
    /// </summary>
    [JsonPropertyName("wind360")]
    public int Wind360 { get; init; }

    /// <summary>
    /// 风向
    /// </summary>
    [JsonPropertyName("windDir")]
    public string WindDir { get; init; } = string.Empty;

    /// <summary>
    /// 风力等级
    /// </summary>
    [JsonPropertyName("windScale")]
    public string WindScale { get; init; } = string.Empty;

    /// <summary>
    /// 风速
    /// </summary>
    [JsonPropertyName("windSpeed")]
    public decimal WindSpeed { get; init; }

    /// <summary>
    /// 相对湿度
    /// </summary>
    [JsonPropertyName("humidity")]
    public int Humidity { get; init; }

    /// <summary>
    /// 逐小时降水概率（%）
    /// </summary>
    [JsonPropertyName("pop")]
    public int? Pop { get; init; }

    /// <summary>
    /// 1小时降水量
    /// </summary>
    [JsonPropertyName("precip")]
    public decimal Precip { get; init; }

    /// <summary>
    /// 大气压强
    /// </summary>
    [JsonPropertyName("pressure")]
    public int Pressure { get; init; }

    /// <summary>
    /// 云量
    /// </summary>
    [JsonPropertyName("cloud")]
    public int? Cloud { get; init; }

    /// <summary>
    /// 露点温度
    /// </summary>
    [JsonPropertyName("dew")]
    public decimal? Dew { get; init; }
}

/// <summary>
/// 逐小时天气预报响应
/// </summary>
public sealed record WeatherHourlyResponse : QWeatherResponse
{
    /// <summary>
    /// 逐小时预报数据列表
    /// </summary>
    [JsonPropertyName("hourly")]
    public IReadOnlyList<WeatherHourly> Hourly { get; init; } = Array.Empty<WeatherHourly>();

    /// <summary>
    /// 获取指定时间范围内的预报
    /// </summary>
    public IEnumerable<WeatherHourly> GetRange(DateTimeOffset from, DateTimeOffset to) =>
        Hourly.Where(h => h.ForecastTime >= from && h.ForecastTime <= to);

    /// <summary>
    /// 获取未来N小时的预报
    /// </summary>
    public IEnumerable<WeatherHourly> GetNextHours(int hours) =>
        Hourly.Where(h => h.ForecastTime <= DateTimeOffset.Now.AddHours(hours));
}
```

---

## 6. Warning模型

```csharp
namespace QWeather.NET.Core.Models.Warning;

/// <summary>
/// 预警信息
/// </summary>
public sealed record WarningInfo
{
    /// <summary>
    /// 预警ID
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// 预警发布单位
    /// </summary>
    [JsonPropertyName("sender")]
    public string? Sender { get; init; }

    /// <summary>
    /// 预警发布时间
    /// </summary>
    [JsonPropertyName("pubTime")]
    public DateTimeOffset PublishTime { get; init; }

    /// <summary>
    /// 预警标题
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// 预警开始时间
    /// </summary>
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// 预警结束时间
    /// </summary>
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// 预警状态
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// 预警严重等级
    /// </summary>
    [JsonPropertyName("severity")]
    public string? Severity { get; init; }

    /// <summary>
    /// 预警严重等级颜色
    /// </summary>
    [JsonPropertyName("severityColor")]
    public string? SeverityColor { get; init; }

    /// <summary>
    /// 预警类型ID
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// 预警类型名称
    /// </summary>
    [JsonPropertyName("typeName")]
    public string TypeName { get; init; } = string.Empty;

    /// <summary>
    /// 预警紧迫程度
    /// </summary>
    [JsonPropertyName("urgency")]
    public string? Urgency { get; init; }

    /// <summary>
    /// 预警确定性
    /// </summary>
    [JsonPropertyName("certainty")]
    public string? Certainty { get; init; }

    /// <summary>
    /// 预警详细描述
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;

    /// <summary>
    /// 预警关联区域
    /// </summary>
    [JsonPropertyName("related")]
    public string? Related { get; init; }

    /// <summary>
    /// 预警是否生效中
    /// </summary>
    [JsonIgnore]
    public bool IsActive =>
        Status?.Equals("active", StringComparison.OrdinalIgnoreCase) == true &&
        (EndTime is null || EndTime > DateTimeOffset.Now);
}

/// <summary>
/// 天气预警响应
/// </summary>
public sealed record WeatherWarningResponse : QWeatherResponse
{
    /// <summary>
    /// 预警列表
    /// </summary>
    [JsonPropertyName("warning")]
    public IReadOnlyList<WarningInfo> Warning { get; init; } = Array.Empty<WarningInfo>();

    /// <summary>
    /// 是否有活动预警
    /// </summary>
    [JsonIgnore]
    public bool HasActiveWarnings => Warning.Any(w => w.IsActive);

    /// <summary>
    /// 获取活动预警
    /// </summary>
    [JsonIgnore]
    public IEnumerable<WarningInfo> ActiveWarnings => Warning.Where(w => w.IsActive);
}
```

---

## 7. 模型关系图

```
┌─────────────────────────────────────────────────────────────────────┐
│                      Models Layer Relationships                      │
├─────────────────────────────────────────────────────────────────────┤
│                                                                      │
│                    ┌───────────────────────┐                        │
│                    │   QWeatherResponse    │                        │
│                    │      (abstract)       │                        │
│                    └───────────┬───────────┘                        │
│                                │                                     │
│        ┌───────────────────────┼───────────────────────┐            │
│        │                       │                       │             │
│        ▼                       ▼                       ▼             │
│  ┌───────────┐         ┌───────────┐         ┌───────────────┐     │
│  │CityLookup │         │WeatherNow │         │WeatherWarning │     │
│  │Response   │         │Response   │         │Response       │     │
│  └─────┬─────┘         └─────┬─────┘         └───────┬───────┘     │
│        │                     │                       │              │
│        │ contains            │ contains              │ contains     │
│        ▼                     ▼                       ▼              │
│  ┌───────────┐         ┌───────────┐         ┌───────────────┐     │
│  │ CityInfo  │         │WeatherNow │         │  WarningInfo  │     │
│  │  (list)   │         │  (single) │         │    (list)     │     │
│  └───────────┘         └───────────┘         └───────────────┘     │
│                                                                      │
│                    ┌───────────────────────┐                        │
│                    │      Location         │                        │
│                    │     (abstract)        │                        │
│                    └───────────┬───────────┘                        │
│                                │                                     │
│              ┌─────────────────┼─────────────────┐                  │
│              │                 │                 │                   │
│              ▼                 ▼                 ▼                   │
│        ┌──────────┐     ┌──────────┐     ┌──────────┐              │
│        │LocationId│     │Coordinate│     │ CityInfo │              │
│        │ (record) │     │ (record) │     │(inherits)│              │
│        └──────────┘     └──────────┘     └──────────┘              │
│                                                                      │
│                    ┌───────────────────────┐                        │
│                    │    QueryOptions       │                        │
│                    │     (abstract)        │                        │
│                    └───────────┬───────────┘                        │
│                                │                                     │
│        ┌───────────────────────┼───────────────────────┐            │
│        │                       │                       │             │
│        ▼                       ▼                       ▼             │
│  ┌────────────┐         ┌────────────┐         ┌────────────┐      │
│  │CityLookup  │         │  Weather   │         │  Warning   │      │
│  │Options     │         │QueryOptions│         │QueryOptions│      │
│  └────────────┘         └────────────┘         └────────────┘      │
│                                                                      │
└─────────────────────────────────────────────────────────────────────┘
```

---

**文档版本**: 1.0
**最后更新**: 2025-12-23
