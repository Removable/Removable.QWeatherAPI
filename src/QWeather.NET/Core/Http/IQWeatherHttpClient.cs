using QWeather.NET.Models.Common;

namespace QWeather.NET.Core.Http;

/// <summary>
///     和风天气HTTP客户端接口
/// </summary>
public interface IQWeatherHttpClient
{
    /// <summary>
    ///     发送GET请求
    /// </summary>
    /// <typeparam name="TResponse">响应类型</typeparam>
    /// <param name="endpoint">API端点</param>
    /// <param name="parameters">查询参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应结果</returns>
    Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse;

    /// <summary>
    ///     发送GET请求到GEO API
    /// </summary>
    /// <typeparam name="TResponse">响应类型</typeparam>
    /// <param name="endpoint">API端点</param>
    /// <param name="parameters">查询参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应结果</returns>
    Task<TResponse> GetGeoAsync<TResponse>(
        string endpoint,
        IDictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
        where TResponse : QWeatherResponse;
}
