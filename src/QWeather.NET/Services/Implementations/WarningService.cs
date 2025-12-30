using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Common;
using QWeather.NET.Models.Warning;
using QWeather.NET.Services.Abstractions;

namespace QWeather.NET.Services.Implementations;

/// <summary>
///     预警服务实现
/// </summary>
public sealed class WarningService : BaseService, IWarningService
{
    private const string WarningEndpoint = "/v7/warning/now";

    /// <summary>
    ///     创建WarningService实例
    /// </summary>
    public WarningService(
        IQWeatherHttpClient httpClient,
        IOptions<QWeatherOptions> options,
        ILogger<WarningService>? logger = null)
        : base(httpClient, options, logger)
    {
    }

    /// <inheritdoc />
    public async Task<WeatherWarningResponse> GetWarningAsync(
        Location location,
        WarningQueryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        var parameters = BuildParameters(location, options);

        Logger?.LogDebug("Fetching weather warnings for {Location}", location);

        return await GetAsync<WeatherWarningResponse>(WarningEndpoint, parameters, cancellationToken)
            .ConfigureAwait(false);
    }
}
