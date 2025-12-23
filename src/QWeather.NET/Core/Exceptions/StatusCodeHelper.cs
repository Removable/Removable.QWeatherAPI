namespace QWeather.NET.Core.Exceptions;

/// <summary>
/// API状态码帮助类
/// </summary>
public static class StatusCodeHelper
{
    /// <summary>
    /// 获取状态码的描述信息
    /// </summary>
    /// <param name="statusCode">状态码</param>
    /// <returns>描述信息</returns>
    public static string GetDescription(string statusCode) => statusCode switch
    {
        "200" => "请求成功",
        "204" => "请求成功，但没有数据",
        "400" => "请求错误，可能包含错误的请求参数或缺少必选的请求参数",
        "401" => "认证失败，可能使用了错误的KEY、数字签名错误、KEY的类型错误",
        "402" => "超过访问次数或余额不足以支持继续访问服务",
        "403" => "无访问权限，可能是绑定的PackageName、BundleID、域名IP地址不一致",
        "404" => "查询的数据或地区不存在",
        "429" => "超过限定的QPM（每分钟访问次数）",
        "500" => "服务器内部错误",
        _ => $"未知状态码: {statusCode}"
    };

    /// <summary>
    /// 判断状态码是否表示成功
    /// </summary>
    /// <param name="statusCode">状态码</param>
    /// <returns>是否成功</returns>
    public static bool IsSuccess(string statusCode) =>
        statusCode is "200" or "204";

    /// <summary>
    /// 判断状态码是否表示认证错误
    /// </summary>
    /// <param name="statusCode">状态码</param>
    /// <returns>是否认证错误</returns>
    public static bool IsAuthenticationError(string statusCode) =>
        statusCode is "401" or "403";

    /// <summary>
    /// 判断状态码是否表示频率限制
    /// </summary>
    /// <param name="statusCode">状态码</param>
    /// <returns>是否频率限制</returns>
    public static bool IsRateLimitError(string statusCode) =>
        statusCode is "402" or "429";

    /// <summary>
    /// 判断状态码是否可重试
    /// </summary>
    /// <param name="statusCode">状态码</param>
    /// <returns>是否可重试</returns>
    public static bool IsRetryable(string statusCode) =>
        statusCode is "429" or "500";

    /// <summary>
    /// 根据状态码抛出相应的异常
    /// </summary>
    /// <param name="statusCode">状态码</param>
    /// <exception cref="QWeatherApiException">API异常</exception>
    public static void ThrowIfError(string statusCode)
    {
        if (IsSuccess(statusCode))
        {
            return;
        }

        var message = GetDescription(statusCode);

        if (IsAuthenticationError(statusCode))
        {
            throw new QWeatherAuthenticationException(message);
        }

        if (IsRateLimitError(statusCode))
        {
            var retryAfter = statusCode == "429" ? TimeSpan.FromSeconds(60) : (TimeSpan?)null;
            throw new QWeatherRateLimitException(message, retryAfter);
        }

        throw new QWeatherApiException(statusCode, message);
    }
}
