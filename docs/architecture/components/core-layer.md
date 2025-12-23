# Core Layer - 详细设计

## 1. 组件概览

Core层是SDK的基础设施层，提供HTTP通信、认证、序列化和异常处理等核心功能。

```
Core Layer
├── Client/                 # HTTP客户端
│   ├── IQWeatherHttpClient.cs
│   ├── QWeatherHttpClient.cs
│   └── HttpClientHandler.cs
├── Authentication/         # 认证处理
│   ├── IAuthenticationHandler.cs
│   └── JwtBearerAuthHandler.cs
├── Serialization/          # 序列化
│   ├── JsonSerializerOptionsProvider.cs
│   ├── Converters/
│   │   ├── DateTimeOffsetConverter.cs
│   │   ├── StringToNumberConverter.cs
│   │   └── EnumMemberConverter.cs
├── Exceptions/             # 异常体系
│   ├── QWeatherException.cs
│   ├── QWeatherApiException.cs
│   ├── QWeatherHttpException.cs
│   ├── QWeatherAuthenticationException.cs
│   └── QWeatherRateLimitException.cs
├── Options/                # 配置选项
│   ├── QWeatherOptions.cs
│   └── QWeatherOptionsValidator.cs
└── Validation/             # 输入验证
    ├── IValidator.cs
    └── LocationValidator.cs
```

---

## 2. HTTP客户端设计

### 2.1 接口定义

```csharp
namespace QWeather.NET.Core.Client;

/// <summary>
/// 和风天气HTTP客户端接口
/// </summary>
public interface IQWeatherHttpClient
{
    /// <summary>
    /// 发送GET请求并返回反序列化的响应
    /// </summary>
    /// <typeparam name="TResponse">响应类型</typeparam>
    /// <param name="endpoint">API端点路径 (如 "/v7/weather/now")</param>
    /// <param name="parameters">查询参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>反序列化的响应对象</returns>
    Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse;

    /// <summary>
    /// 发送GET请求并返回原始JSON字符串
    /// </summary>
    Task<string> GetRawAsync(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default);
}
```

### 2.2 实现类

```csharp
namespace QWeather.NET.Core.Client;

/// <summary>
/// 和风天气HTTP客户端实现
/// </summary>
public sealed class QWeatherHttpClient : IQWeatherHttpClient, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly QWeatherOptions _options;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly IAuthenticationHandler _authHandler;
    private readonly ILogger<QWeatherHttpClient>? _logger;
    private bool _disposed;

    /// <summary>
    /// 使用HttpClient和配置创建实例
    /// </summary>
    public QWeatherHttpClient(
        HttpClient httpClient,
        IOptions<QWeatherOptions> options,
        IAuthenticationHandler? authHandler = null,
        ILogger<QWeatherHttpClient>? logger = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _jsonOptions = JsonSerializerOptionsProvider.Default;
        _authHandler = authHandler ?? new JwtBearerAuthHandler();
        _logger = logger;

        ConfigureHttpClient();
    }

    /// <summary>
    /// 简化构造函数（用于非DI场景）
    /// </summary>
    public QWeatherHttpClient(string apiKey, QWeatherOptions? options = null)
        : this(
            CreateDefaultHttpClient(),
            Options.Create(options ?? new QWeatherOptions { ApiKey = apiKey }))
    {
    }

    public async Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var uri = BuildRequestUri(endpoint, parameters);
        var request = new HttpRequestMessage(HttpMethod.Get, uri);

        // 应用认证
        _authHandler.ApplyAuthentication(request, _options);

        _logger?.LogDebug("Sending request to {Endpoint}", endpoint);
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var response = await _httpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            stopwatch.Stop();
            _logger?.LogDebug("Request completed in {Duration}ms", stopwatch.ElapsedMilliseconds);

            return await HandleResponseAsync<TResponse>(response, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            _logger?.LogError(ex, "HTTP request failed for {Endpoint}", endpoint);
            throw new QWeatherHttpException(
                $"HTTP request failed: {ex.Message}",
                ex.StatusCode,
                ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger?.LogError(ex, "Request timeout for {Endpoint}", endpoint);
            throw new QWeatherHttpException(
                "Request timed out",
                null,
                ex);
        }
    }

    public async Task<string> GetRawAsync(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var uri = BuildRequestUri(endpoint, parameters);
        var request = new HttpRequestMessage(HttpMethod.Get, uri);
        _authHandler.ApplyAuthentication(request, _options);

        using var response = await _httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    #region Private Methods

    private void ConfigureHttpClient()
    {
        _httpClient.BaseAddress = new Uri($"https://{_options.ApiHost}");
        _httpClient.Timeout = _options.Timeout;
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
        _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(
            new StringWithQualityHeaderValue("gzip"));
    }

    private Uri BuildRequestUri(string endpoint, IDictionary<string, string?>? parameters)
    {
        var builder = new StringBuilder(endpoint);

        if (parameters?.Count > 0)
        {
            builder.Append('?');
            var first = true;
            foreach (var (key, value) in parameters)
            {
                if (string.IsNullOrEmpty(value)) continue;

                if (!first) builder.Append('&');
                builder.Append(Uri.EscapeDataString(key));
                builder.Append('=');
                builder.Append(Uri.EscapeDataString(value));
                first = false;
            }
        }

        return new Uri(builder.ToString(), UriKind.Relative);
    }

    private async Task<TResponse> HandleResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
        where TResponse : QWeatherResponse
    {
        // 检查HTTP状态码
        if (!response.IsSuccessStatusCode)
        {
            await HandleHttpErrorAsync(response, cancellationToken).ConfigureAwait(false);
        }

        // 反序列化响应
        await using var stream = await response.Content
            .ReadAsStreamAsync(cancellationToken)
            .ConfigureAwait(false);

        var result = await JsonSerializer
            .DeserializeAsync<TResponse>(stream, _jsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (result is null)
        {
            throw new QWeatherSerializationException("Failed to deserialize response");
        }

        // 检查API状态码
        if (!result.IsSuccess)
        {
            HandleApiError(result, response);
        }

        return result;
    }

    private async Task HandleHttpErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var content = await response.Content
            .ReadAsStringAsync(cancellationToken)
            .ConfigureAwait(false);

        throw response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => new QWeatherAuthenticationException(
                "Authentication failed. Please check your API key.",
                StatusCode.Unauthorized),
            HttpStatusCode.Forbidden => new QWeatherAuthenticationException(
                "Access forbidden. Please check your subscription.",
                StatusCode.Forbidden),
            HttpStatusCode.TooManyRequests => CreateRateLimitException(response),
            _ => new QWeatherHttpException(
                $"HTTP request failed with status {response.StatusCode}",
                response.StatusCode)
        };
    }

    private void HandleApiError(QWeatherResponse response, HttpResponseMessage httpResponse)
    {
        var statusCode = response.StatusCode;
        var message = GetErrorMessage(statusCode);

        throw statusCode switch
        {
            StatusCode.Unauthorized or StatusCode.Forbidden =>
                new QWeatherAuthenticationException(message, statusCode),
            StatusCode.TooManyRequests =>
                CreateRateLimitException(httpResponse),
            _ => new QWeatherApiException(statusCode, message)
        };
    }

    private QWeatherRateLimitException CreateRateLimitException(HttpResponseMessage response)
    {
        TimeSpan? retryAfter = null;
        int? remaining = null;

        if (response.Headers.TryGetValues("X-QW-RateLimit-Remaining", out var remainingValues))
        {
            if (int.TryParse(remainingValues.FirstOrDefault(), out var r))
                remaining = r;
        }

        if (response.Headers.RetryAfter?.Delta is { } delta)
        {
            retryAfter = delta;
        }

        return new QWeatherRateLimitException(
            "Rate limit exceeded. Please slow down your requests.",
            retryAfter,
            remaining);
    }

    private static string GetErrorMessage(StatusCode statusCode) => statusCode switch
    {
        StatusCode.Success => "Success",
        StatusCode.NoData => "Request succeeded but no data available",
        StatusCode.BadRequest => "Invalid request parameters",
        StatusCode.Unauthorized => "Authentication failed",
        StatusCode.Forbidden => "Access denied",
        StatusCode.NotFound => "Resource not found",
        StatusCode.TooManyRequests => "Rate limit exceeded",
        StatusCode.InternalServerError => "Server error",
        _ => $"Unknown error: {statusCode}"
    };

    private static HttpClient CreateDefaultHttpClient()
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        };
        return new HttpClient(handler);
    }

    #endregion

    public void Dispose()
    {
        if (_disposed) return;
        // 注意：不dispose HttpClient，因为可能由HttpClientFactory管理
        _disposed = true;
    }
}
```

---

## 3. 认证处理器设计

### 3.1 接口定义

```csharp
namespace QWeather.NET.Core.Authentication;

/// <summary>
/// 认证处理器接口
/// </summary>
public interface IAuthenticationHandler
{
    /// <summary>
    /// 将认证信息应用到HTTP请求
    /// </summary>
    void ApplyAuthentication(HttpRequestMessage request, QWeatherOptions options);
}
```

### 3.2 JWT Bearer实现

```csharp
namespace QWeather.NET.Core.Authentication;

/// <summary>
/// JWT Bearer Token认证处理器
/// </summary>
public sealed class JwtBearerAuthHandler : IAuthenticationHandler
{
    public void ApplyAuthentication(HttpRequestMessage request, QWeatherOptions options)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.ApiKey);

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
    }
}
```

---

## 4. 序列化配置

### 4.1 选项提供者

```csharp
namespace QWeather.NET.Core.Serialization;

/// <summary>
/// JSON序列化选项提供者
/// </summary>
public static class JsonSerializerOptionsProvider
{
    private static JsonSerializerOptions? _default;

    /// <summary>
    /// 获取默认的JSON序列化选项（单例）
    /// </summary>
    public static JsonSerializerOptions Default => _default ??= CreateDefaultOptions();

    private static JsonSerializerOptions CreateDefaultOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            WriteIndented = false
        };

        // 添加自定义转换器
        options.Converters.Add(new DateTimeOffsetConverter());
        options.Converters.Add(new StringToDecimalConverter());
        options.Converters.Add(new StringToIntConverter());
        options.Converters.Add(new EnumMemberConverter<Language>());
        options.Converters.Add(new EnumMemberConverter<Unit>());
        options.Converters.Add(new NullableStringConverter());

        return options;
    }
}
```

### 4.2 自定义转换器

```csharp
namespace QWeather.NET.Core.Serialization.Converters;

/// <summary>
/// ISO 8601日期时间转换器
/// </summary>
public sealed class DateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
    private static readonly string[] Formats =
    [
        "yyyy-MM-ddTHH:mm:sszzz",
        "yyyy-MM-ddTHH:mmzzz",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd"
    ];

    public override DateTimeOffset Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
            return default;

        if (DateTimeOffset.TryParseExact(
            value,
            Formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var result))
        {
            return result;
        }

        if (DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, out result))
        {
            return result;
        }

        throw new JsonException($"Unable to parse '{value}' as DateTimeOffset");
    }

    public override void Write(
        Utf8JsonWriter writer,
        DateTimeOffset value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:sszzz"));
    }
}

/// <summary>
/// 字符串到Decimal转换器（和风API返回数字为字符串）
/// </summary>
public sealed class StringToDecimalConverter : JsonConverter<decimal>
{
    public override decimal Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => decimal.TryParse(reader.GetString(), out var d) ? d : 0,
            JsonTokenType.Number => reader.GetDecimal(),
            JsonTokenType.Null => 0,
            _ => throw new JsonException($"Unexpected token type: {reader.TokenType}")
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        decimal value,
        JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value);
    }
}

/// <summary>
/// 字符串到Int转换器
/// </summary>
public sealed class StringToIntConverter : JsonConverter<int>
{
    public override int Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => int.TryParse(reader.GetString(), out var i) ? i : 0,
            JsonTokenType.Number => reader.GetInt32(),
            JsonTokenType.Null => 0,
            _ => throw new JsonException($"Unexpected token type: {reader.TokenType}")
        };
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value);
    }
}

/// <summary>
/// EnumMember属性转换器
/// </summary>
public sealed class EnumMemberConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    private readonly Dictionary<string, TEnum> _stringToEnum = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<TEnum, string> _enumToString = new();

    public EnumMemberConverter()
    {
        foreach (var value in Enum.GetValues<TEnum>())
        {
            var member = typeof(TEnum).GetMember(value.ToString()).FirstOrDefault();
            var attribute = member?.GetCustomAttribute<EnumMemberAttribute>();
            var stringValue = attribute?.Value ?? value.ToString();

            _stringToEnum[stringValue] = value;
            _enumToString[value] = stringValue;
        }
    }

    public override TEnum Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
            return default;

        return _stringToEnum.TryGetValue(value, out var result)
            ? result
            : Enum.TryParse<TEnum>(value, ignoreCase: true, out var parsed)
                ? parsed
                : default;
    }

    public override void Write(
        Utf8JsonWriter writer,
        TEnum value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(_enumToString.TryGetValue(value, out var s) ? s : value.ToString());
    }
}

/// <summary>
/// 处理空字符串为null的转换器
/// </summary>
public sealed class NullableStringConverter : JsonConverter<string?>
{
    public override string? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        string? value,
        JsonSerializerOptions options)
    {
        if (value is null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue(value);
    }
}
```

---

## 5. 异常体系设计

### 5.1 基础异常

```csharp
namespace QWeather.NET.Core.Exceptions;

/// <summary>
/// 和风天气SDK基础异常
/// </summary>
public class QWeatherException : Exception
{
    /// <summary>
    /// 错误代码
    /// </summary>
    public string? Code { get; }

    public QWeatherException(string message)
        : base(message)
    {
    }

    public QWeatherException(string message, string? code)
        : base(message)
    {
        Code = code;
    }

    public QWeatherException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    public QWeatherException(string message, string? code, Exception? innerException)
        : base(message, innerException)
    {
        Code = code;
    }
}
```

### 5.2 API异常

```csharp
namespace QWeather.NET.Core.Exceptions;

/// <summary>
/// API错误异常（和风天气API返回非200状态码）
/// </summary>
public class QWeatherApiException : QWeatherException
{
    /// <summary>
    /// API状态码
    /// </summary>
    public StatusCode StatusCode { get; }

    /// <summary>
    /// HTTP状态码（如果适用）
    /// </summary>
    public HttpStatusCode? HttpStatusCode { get; }

    public QWeatherApiException(StatusCode statusCode, string message)
        : base(message, ((int)statusCode).ToString())
    {
        StatusCode = statusCode;
    }

    public QWeatherApiException(
        StatusCode statusCode,
        string message,
        HttpStatusCode? httpStatusCode)
        : base(message, ((int)statusCode).ToString())
    {
        StatusCode = statusCode;
        HttpStatusCode = httpStatusCode;
    }

    /// <summary>
    /// 是否可重试
    /// </summary>
    public bool IsRetryable => StatusCode is
        StatusCode.InternalServerError or
        StatusCode.TooManyRequests;
}
```

### 5.3 HTTP异常

```csharp
namespace QWeather.NET.Core.Exceptions;

/// <summary>
/// HTTP通信异常
/// </summary>
public class QWeatherHttpException : QWeatherException
{
    /// <summary>
    /// HTTP状态码
    /// </summary>
    public HttpStatusCode? HttpStatusCode { get; }

    public QWeatherHttpException(string message, HttpStatusCode? statusCode)
        : base(message)
    {
        HttpStatusCode = statusCode;
    }

    public QWeatherHttpException(
        string message,
        HttpStatusCode? statusCode,
        Exception? innerException)
        : base(message, innerException)
    {
        HttpStatusCode = statusCode;
    }

    /// <summary>
    /// 是否可重试
    /// </summary>
    public bool IsRetryable => HttpStatusCode is
        System.Net.HttpStatusCode.InternalServerError or
        System.Net.HttpStatusCode.BadGateway or
        System.Net.HttpStatusCode.ServiceUnavailable or
        System.Net.HttpStatusCode.GatewayTimeout or
        System.Net.HttpStatusCode.TooManyRequests;
}
```

### 5.4 认证异常

```csharp
namespace QWeather.NET.Core.Exceptions;

/// <summary>
/// 认证失败异常
/// </summary>
public class QWeatherAuthenticationException : QWeatherApiException
{
    public QWeatherAuthenticationException(string message, StatusCode statusCode)
        : base(statusCode, message)
    {
    }

    public override string Message => StatusCode switch
    {
        StatusCode.Unauthorized => $"Authentication failed: {base.Message}. Please verify your API key.",
        StatusCode.Forbidden => $"Access denied: {base.Message}. Please check your subscription level.",
        _ => base.Message
    };
}
```

### 5.5 限流异常

```csharp
namespace QWeather.NET.Core.Exceptions;

/// <summary>
/// API限流异常
/// </summary>
public class QWeatherRateLimitException : QWeatherApiException
{
    /// <summary>
    /// 建议的重试等待时间
    /// </summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>
    /// 剩余配额
    /// </summary>
    public int? RemainingQuota { get; }

    public QWeatherRateLimitException(
        string message,
        TimeSpan? retryAfter = null,
        int? remainingQuota = null)
        : base(StatusCode.TooManyRequests, message)
    {
        RetryAfter = retryAfter;
        RemainingQuota = remainingQuota;
    }
}
```

### 5.6 序列化异常

```csharp
namespace QWeather.NET.Core.Exceptions;

/// <summary>
/// JSON序列化/反序列化异常
/// </summary>
public class QWeatherSerializationException : QWeatherException
{
    /// <summary>
    /// JSON路径（如果可用）
    /// </summary>
    public string? JsonPath { get; }

    public QWeatherSerializationException(string message)
        : base(message)
    {
    }

    public QWeatherSerializationException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    public QWeatherSerializationException(string message, string? jsonPath, Exception? innerException)
        : base(message, innerException)
    {
        JsonPath = jsonPath;
    }
}
```

---

## 6. 配置选项设计

### 6.1 选项类

```csharp
namespace QWeather.NET.Core.Options;

/// <summary>
/// 和风天气SDK配置选项
/// </summary>
public sealed class QWeatherOptions
{
    /// <summary>
    /// API密钥（必需）
    /// </summary>
    public required string ApiKey { get; set; }

    /// <summary>
    /// API主机地址
    /// </summary>
    /// <remarks>
    /// 免费订阅使用 devapi.qweather.com
    /// 付费订阅使用 api.qweather.com
    /// </remarks>
    public string ApiHost { get; set; } = "devapi.qweather.com";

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
    /// 最大重试次数（0表示不重试）
    /// </summary>
    public int MaxRetries { get; set; } = 0;

    /// <summary>
    /// 是否启用日志记录
    /// </summary>
    public bool EnableLogging { get; set; } = false;

    /// <summary>
    /// 是否使用Gzip压缩
    /// </summary>
    public bool UseGzip { get; set; } = true;

    /// <summary>
    /// 是否在日志中脱敏敏感数据
    /// </summary>
    public bool MaskSensitiveData { get; set; } = true;
}
```

### 6.2 选项验证器

```csharp
namespace QWeather.NET.Core.Options;

/// <summary>
/// 配置选项验证器
/// </summary>
public sealed class QWeatherOptionsValidator : IValidateOptions<QWeatherOptions>
{
    public ValidateOptionsResult Validate(string? name, QWeatherOptions options)
    {
        var failures = new List<string>();

        // 验证API Key
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            failures.Add("ApiKey is required and cannot be empty");
        }

        // 验证API Host
        if (string.IsNullOrWhiteSpace(options.ApiHost))
        {
            failures.Add("ApiHost is required");
        }
        else if (!IsValidHost(options.ApiHost))
        {
            failures.Add($"ApiHost '{options.ApiHost}' is not a valid host");
        }

        // 验证Timeout
        if (options.Timeout <= TimeSpan.Zero)
        {
            failures.Add("Timeout must be greater than zero");
        }
        else if (options.Timeout > TimeSpan.FromMinutes(5))
        {
            failures.Add("Timeout cannot exceed 5 minutes");
        }

        // 验证MaxRetries
        if (options.MaxRetries < 0 || options.MaxRetries > 10)
        {
            failures.Add("MaxRetries must be between 0 and 10");
        }

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }

    private static bool IsValidHost(string host)
    {
        // 移除可能的协议前缀
        host = host.Replace("https://", "").Replace("http://", "");

        // 检查是否是有效的主机名
        return Uri.CheckHostName(host) != UriHostNameType.Unknown;
    }
}
```

---

## 7. 输入验证设计

### 7.1 验证器接口

```csharp
namespace QWeather.NET.Core.Validation;

/// <summary>
/// 验证器接口
/// </summary>
/// <typeparam name="T">要验证的类型</typeparam>
public interface IValidator<in T>
{
    /// <summary>
    /// 验证对象
    /// </summary>
    /// <param name="value">要验证的值</param>
    /// <returns>验证结果</returns>
    ValidationResult Validate(T value);
}

/// <summary>
/// 验证结果
/// </summary>
public sealed record ValidationResult
{
    public bool IsValid { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static ValidationResult Success() => new() { IsValid = true };
    public static ValidationResult Failure(params string[] errors) => new()
    {
        IsValid = false,
        Errors = errors
    };

    public void ThrowIfInvalid()
    {
        if (!IsValid)
        {
            throw new ArgumentException(string.Join("; ", Errors));
        }
    }
}
```

### 7.2 Location验证器

```csharp
namespace QWeather.NET.Core.Validation;

/// <summary>
/// Location验证器
/// </summary>
public sealed class LocationValidator : IValidator<Location>
{
    public ValidationResult Validate(Location value)
    {
        return value switch
        {
            null => ValidationResult.Failure("Location cannot be null"),
            LocationId locationId => ValidateLocationId(locationId),
            Coordinate coordinate => ValidateCoordinate(coordinate),
            _ => ValidationResult.Success()
        };
    }

    private static ValidationResult ValidateLocationId(LocationId locationId)
    {
        if (string.IsNullOrWhiteSpace(locationId.Value))
        {
            return ValidationResult.Failure("LocationId value cannot be empty");
        }

        // LocationID通常是数字，但也可能包含字母
        if (locationId.Value.Length > 50)
        {
            return ValidationResult.Failure("LocationId is too long");
        }

        return ValidationResult.Success();
    }

    private static ValidationResult ValidateCoordinate(Coordinate coordinate)
    {
        var errors = new List<string>();

        if (coordinate.Latitude < -90 || coordinate.Latitude > 90)
        {
            errors.Add($"Latitude must be between -90 and 90, got {coordinate.Latitude}");
        }

        if (coordinate.Longitude < -180 || coordinate.Longitude > 180)
        {
            errors.Add($"Longitude must be between -180 and 180, got {coordinate.Longitude}");
        }

        return errors.Count > 0
            ? ValidationResult.Failure(errors.ToArray())
            : ValidationResult.Success();
    }
}
```

---

## 8. 组件交互图

```
┌─────────────────────────────────────────────────────────────────────┐
│                    Core Layer Component Interaction                  │
├─────────────────────────────────────────────────────────────────────┤
│                                                                      │
│   User Code                                                          │
│       │                                                              │
│       │ 1. Call service method                                       │
│       ▼                                                              │
│   ┌───────────────┐                                                 │
│   │    Service    │                                                 │
│   │  (Weather/Geo)│                                                 │
│   └───────┬───────┘                                                 │
│           │                                                          │
│           │ 2. Validate input                                        │
│           ▼                                                          │
│   ┌───────────────┐                                                 │
│   │   Validator   │ ─────────────────────┐                          │
│   └───────┬───────┘                      │ Invalid                  │
│           │                              ▼                           │
│           │ 3. Build params        ┌───────────────┐                │
│           │                        │ ArgumentExc.  │                │
│           ▼                        └───────────────┘                │
│   ┌───────────────┐                                                 │
│   │ HttpClient    │                                                 │
│   └───────┬───────┘                                                 │
│           │                                                          │
│           │ 4. Apply auth                                            │
│           ▼                                                          │
│   ┌───────────────┐                                                 │
│   │   AuthHandler │                                                 │
│   └───────┬───────┘                                                 │
│           │                                                          │
│           │ 5. Send HTTP request                                     │
│           ▼                                                          │
│   ┌───────────────┐                                                 │
│   │  HttpClient   │ ─────────────────────┐                          │
│   │  (System)     │                      │ HTTP Error               │
│   └───────┬───────┘                      ▼                           │
│           │                        ┌───────────────┐                │
│           │                        │ QWeatherHttp  │                │
│           │                        │   Exception   │                │
│           │ 6. Deserialize         └───────────────┘                │
│           ▼                                                          │
│   ┌───────────────┐                                                 │
│   │ JsonSerializer│ ─────────────────────┐                          │
│   │   + Converters│                      │ Parse Error              │
│   └───────┬───────┘                      ▼                           │
│           │                        ┌───────────────┐                │
│           │                        │QWeatherSeria- │                │
│           │                        │lizationExc.   │                │
│           │ 7. Check API status    └───────────────┘                │
│           ▼                                                          │
│   ┌───────────────┐                                                 │
│   │  Response     │ ─────────────────────┐                          │
│   │  Validation   │                      │ API Error                │
│   └───────┬───────┘                      ▼                           │
│           │                        ┌───────────────┐                │
│           │                        │ QWeatherApi   │                │
│           │ 8. Return result       │   Exception   │                │
│           ▼                        └───────────────┘                │
│   ┌───────────────┐                                                 │
│   │   Response    │                                                 │
│   │   Model       │                                                 │
│   └───────────────┘                                                 │
│                                                                      │
└─────────────────────────────────────────────────────────────────────┘
```

---

**文档版本**: 1.0
**最后更新**: 2025-12-23
