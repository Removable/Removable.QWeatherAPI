using QWeather.NET.Core.Options;
using QWeather.NET.Services.Abstractions;

namespace QWeather.NET;

/// <summary>
///     和风天气SDK客户端接口
/// </summary>
/// <remarks>
///     提供统一的入口点访问所有天气服务。
///     此接口便于在单元测试中进行 Mock。
/// </remarks>
public interface IQWeatherClient : IDisposable
{
    /// <summary>
    ///     地理位置服务
    /// </summary>
    IGeoService Geo { get; }

    /// <summary>
    ///     天气服务
    /// </summary>
    IWeatherService Weather { get; }

    /// <summary>
    ///     预警服务
    /// </summary>
    IWarningService Warning { get; }

    /// <summary>
    ///     当前配置选项
    /// </summary>
    QWeatherOptions Options { get; }
}
