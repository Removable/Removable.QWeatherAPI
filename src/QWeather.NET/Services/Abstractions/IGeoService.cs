using QWeather.NET.Models.Common;
using QWeather.NET.Models.Geo;

namespace QWeather.NET.Services.Abstractions;

/// <summary>
///     地理位置服务接口
/// </summary>
public interface IGeoService
{
    /// <summary>
    ///     城市搜索
    /// </summary>
    /// <param name="location">城市名称、经纬度坐标或LocationID</param>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>城市搜索结果</returns>
    Task<CityLookupResponse> CityLookupAsync(
        string location,
        CityLookupOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     获取热门城市
    /// </summary>
    /// <param name="options">查询选项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>热门城市列表</returns>
    Task<TopCityResponse> GetTopCitiesAsync(
        TopCityOptions? options = null,
        CancellationToken cancellationToken = default);
}
