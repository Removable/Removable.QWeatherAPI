namespace QWeather.NET.Core.Exceptions;

/// <summary>
///     和风天气SDK异常基类
/// </summary>
public class QWeatherException : Exception
{
    /// <summary>
    ///     创建QWeatherException实例
    /// </summary>
    public QWeatherException()
    {
    }

    /// <summary>
    ///     创建QWeatherException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    public QWeatherException(string message)
        : base(message)
    {
    }

    /// <summary>
    ///     创建QWeatherException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    public QWeatherException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
///     API异常 - 当API返回错误状态码时抛出
/// </summary>
public class QWeatherApiException : QWeatherException
{
    /// <summary>
    ///     创建QWeatherApiException实例
    /// </summary>
    /// <param name="statusCode">API状态码</param>
    /// <param name="message">异常消息</param>
    public QWeatherApiException(string statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    /// <summary>
    ///     创建QWeatherApiException实例
    /// </summary>
    /// <param name="statusCode">API状态码</param>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    public QWeatherApiException(string statusCode, string message, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    /// <summary>
    ///     API状态码
    /// </summary>
    public string StatusCode { get; }
}

/// <summary>
///     认证异常 - 当API密钥无效或过期时抛出
/// </summary>
public class QWeatherAuthenticationException : QWeatherApiException
{
    /// <summary>
    ///     创建QWeatherAuthenticationException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    public QWeatherAuthenticationException(string message)
        : base("401", message)
    {
    }

    /// <summary>
    ///     创建QWeatherAuthenticationException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    public QWeatherAuthenticationException(string message, Exception innerException)
        : base("401", message, innerException)
    {
    }
}

/// <summary>
///     频率限制异常 - 当请求超过限制时抛出
/// </summary>
public class QWeatherRateLimitException : QWeatherApiException
{
    /// <summary>
    ///     创建QWeatherRateLimitException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="retryAfter">建议的重试等待时间</param>
    public QWeatherRateLimitException(string message, TimeSpan? retryAfter = null)
        : base("429", message)
    {
        RetryAfter = retryAfter;
    }

    /// <summary>
    ///     创建QWeatherRateLimitException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="retryAfter">建议的重试等待时间</param>
    /// <param name="innerException">内部异常</param>
    public QWeatherRateLimitException(string message, TimeSpan? retryAfter, Exception innerException)
        : base("429", message, innerException)
    {
        RetryAfter = retryAfter;
    }

    /// <summary>
    ///     建议的重试等待时间
    /// </summary>
    public TimeSpan? RetryAfter { get; }
}

/// <summary>
///     HTTP异常 - 当发生网络错误时抛出
/// </summary>
public class QWeatherHttpException : QWeatherException
{
    /// <summary>
    ///     创建QWeatherHttpException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="httpStatusCode">HTTP状态码</param>
    public QWeatherHttpException(string message, int? httpStatusCode = null)
        : base(message)
    {
        HttpStatusCode = httpStatusCode;
    }

    /// <summary>
    ///     创建QWeatherHttpException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    /// <param name="httpStatusCode">HTTP状态码</param>
    public QWeatherHttpException(string message, Exception innerException, int? httpStatusCode = null)
        : base(message, innerException)
    {
        HttpStatusCode = httpStatusCode;
    }

    /// <summary>
    ///     HTTP状态码
    /// </summary>
    public int? HttpStatusCode { get; }
}

/// <summary>
///     配置异常 - 当配置无效时抛出
/// </summary>
public class QWeatherConfigurationException : QWeatherException
{
    /// <summary>
    ///     创建QWeatherConfigurationException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    public QWeatherConfigurationException(string message)
        : base(message)
    {
    }

    /// <summary>
    ///     创建QWeatherConfigurationException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    public QWeatherConfigurationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
///     验证异常 - 当参数验证失败时抛出
/// </summary>
public class QWeatherValidationException : QWeatherException
{
    /// <summary>
    ///     创建QWeatherValidationException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="parameterName">参数名</param>
    public QWeatherValidationException(string message, string? parameterName = null)
        : base(message)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    ///     创建QWeatherValidationException实例
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    /// <param name="parameterName">参数名</param>
    public QWeatherValidationException(string message, Exception innerException, string? parameterName = null)
        : base(message, innerException)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    ///     验证错误的参数名
    /// </summary>
    public string? ParameterName { get; }
}
