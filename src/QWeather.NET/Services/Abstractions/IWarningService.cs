using QWeather.NET.Models.Common;
using QWeather.NET.Models.Warning;

namespace QWeather.NET.Services.Abstractions;

/// <summary>
///     预警服务接口
/// </summary>
public interface IWarningService
{
    /// <summary>
    ///     获取实时天气预警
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
