using QWeather.NET.Models.Common;
using QWeather.NET.Models.Weather;

namespace QWeather.NET.Services.Abstractions;

/// <summary>
///     天气服务接口
/// </summary>
public interface IWeatherService
{
    /// <summary>
    ///     获取实时天气
    /// </summary>
    /// <param name="location">位置（LocationID或经纬度）</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实时天气数据</returns>
    Task<WeatherNowResponse> GetNowAsync(
        Location location,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     获取每日天气预报
    /// </summary>
    /// <param name="location">位置</param>
    /// <param name="days">预报天数 (3, 7, 10, 15, 30)</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>每日天气预报</returns>
    Task<WeatherDailyResponse> GetDailyAsync(
        Location location,
        int days = 7,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     获取逐小时天气预报
    /// </summary>
    /// <param name="location">位置</param>
    /// <param name="hours">预报小时数 (24, 72, 168)</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>逐小时天气预报</returns>
    Task<WeatherHourlyResponse> GetHourlyAsync(
        Location location,
        int hours = 24,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default);
}
