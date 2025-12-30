using System.Collections.Frozen;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Common;
using QWeather.NET.Models.Weather;
using QWeather.NET.Services.Abstractions;

namespace QWeather.NET.Services.Implementations;

/// <summary>
///     天气服务实现
/// </summary>
public sealed class WeatherService : BaseService, IWeatherService
{
    private const string WeatherNowEndpoint = "/v7/weather/now";
    private const string WeatherDailyEndpointTemplate = "/v7/weather/{0}d";
    private const string WeatherHourlyEndpointTemplate = "/v7/weather/{0}h";

    /// <summary>
    ///     支持的每日预报天数 (使用 FrozenSet 提供 O(1) 查找性能)
    /// </summary>
    private static readonly FrozenSet<int> ValidDays = FrozenSet.ToFrozenSet([3, 7, 10, 15, 30]);

    /// <summary>
    ///     支持的逐小时预报小时数 (使用 FrozenSet 提供 O(1) 查找性能)
    /// </summary>
    private static readonly FrozenSet<int> ValidHours = FrozenSet.ToFrozenSet([24, 72, 168]);

    /// <summary>
    ///     缓存的天数验证错误消息
    /// </summary>
    private static readonly string ValidDaysErrorMessage = $"天数必须是以下值之一: {string.Join(", ", ValidDays)}";

    /// <summary>
    ///     缓存的小时数验证错误消息
    /// </summary>
    private static readonly string ValidHoursErrorMessage = $"小时数必须是以下值之一: {string.Join(", ", ValidHours)}";

    /// <summary>
    ///     创建WeatherService实例
    /// </summary>
    public WeatherService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        ILogger<WeatherService>? logger = null)
        : base(httpClient, options, logger)
    {
    }

    /// <inheritdoc />
    public async Task<WeatherNowResponse> GetNowAsync(
        Location location,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching current weather for {Location}", location);

        return await GetAsync<WeatherNowResponse>(WeatherNowEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<WeatherDailyResponse> GetDailyAsync(
        Location location,
        int days = 7,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);
        ValidateDays(days);

        var endpoint = string.Format(WeatherDailyEndpointTemplate, days);
        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching {Days}-day forecast for {Location}", days, location);

        return await GetAsync<WeatherDailyResponse>(endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<WeatherHourlyResponse> GetHourlyAsync(
        Location location,
        int hours = 24,
        WeatherQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);
        ValidateHours(hours);

        var endpoint = string.Format(WeatherHourlyEndpointTemplate, hours);
        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching {Hours}-hour forecast for {Location}", hours, location);

        return await GetAsync<WeatherHourlyResponse>(endpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    ///     验证天数参数
    /// </summary>
    private static void ValidateDays(int days)
    {
        if (!ValidDays.Contains(days))
            throw new ArgumentOutOfRangeException(
                nameof(days),
                days,
                ValidDaysErrorMessage);
    }

    /// <summary>
    ///     验证小时数参数
    /// </summary>
    private static void ValidateHours(int hours)
    {
        if (!ValidHours.Contains(hours))
            throw new ArgumentOutOfRangeException(
                nameof(hours),
                hours,
                ValidHoursErrorMessage);
    }
}
