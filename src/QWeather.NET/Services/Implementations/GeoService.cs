using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Common;
using QWeather.NET.Models.Geo;
using QWeather.NET.Services.Abstractions;

namespace QWeather.NET.Services.Implementations;

/// <summary>
/// 地理位置服务实现
/// </summary>
public sealed class GeoService : BaseService, IGeoService
{
    private const string CityLookupEndpoint = "/v2/city/lookup";
    private const string TopCityEndpoint = "/v2/city/top";

    /// <summary>
    /// 创建GeoService实例
    /// </summary>
    public GeoService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        ILogger<GeoService>? logger = null)
        : base(httpClient, options, logger)
    {
    }

    /// <inheritdoc />
    public async Task<CityLookupResponse> CityLookupAsync(
        string location,
        CityLookupOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(location);

        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Searching for city: {Location}", location);

        return await GetGeoAsync<CityLookupResponse>(CityLookupEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TopCityResponse> GetTopCitiesAsync(
        TopCityOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, string?>();

        // 应用默认语言
        parameters["lang"] = options?.Language?.ToApiValue()
            ?? Options.DefaultLanguage.ToApiValue();

        if (options is not null)
        {
            if (options.Number.HasValue)
            {
                parameters["number"] = options.Number.Value.ToString();
            }

            if (!string.IsNullOrEmpty(options.Range))
            {
                parameters["range"] = options.Range;
            }
        }

        Logger?.LogDebug("Fetching top cities");

        return await GetGeoAsync<TopCityResponse>(TopCityEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }
}
