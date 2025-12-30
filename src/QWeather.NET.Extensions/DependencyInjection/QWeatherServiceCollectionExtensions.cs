using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Services.Abstractions;
using QWeather.NET.Services.Implementations;

namespace QWeather.NET.Extensions.DependencyInjection;

/// <summary>
///     IServiceCollection扩展方法
/// </summary>
public static class QWeatherServiceCollectionExtensions
{
    /// <summary>
    ///     添加和风天气SDK服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configure">配置委托</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddQWeather(
        this IServiceCollection services,
        Action<QWeatherOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);
        return services.AddQWeatherCore();
    }

    /// <summary>
    ///     添加和风天气SDK服务（从配置节读取）
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddQWeather(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.Configure<QWeatherOptions>(configuration.GetSection(QWeatherOptions.SectionName));
        return services.AddQWeatherCore();
    }

    /// <summary>
    ///     添加和风天气SDK服务（从配置节读取，指定节名称）
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置</param>
    /// <param name="sectionName">配置节名称</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddQWeather(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);

        services.Configure<QWeatherOptions>(configuration.GetSection(sectionName));
        return services.AddQWeatherCore();
    }

    /// <summary>
    ///     添加核心服务
    /// </summary>
    private static IServiceCollection AddQWeatherCore(this IServiceCollection services)
    {
        // 注册HttpClient，配置 Gzip 解压缩
        services.AddHttpClient<IQWeatherHttpClient, QWeatherHttpClient>()
            .ConfigurePrimaryHttpMessageHandler(sp =>
            {
                var options = sp.GetRequiredService<IOptions<QWeatherOptions>>().Value;
                var handler = new HttpClientHandler();

                if (options.EnableGzip)
                    handler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                return handler;
            })
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<QWeatherOptions>>().Value;
                client.Timeout = options.Timeout;
            });

        // 注册服务
        services.TryAddScoped<IGeoService, GeoService>();
        services.TryAddScoped<IWeatherService, WeatherService>();
        services.TryAddScoped<IWarningService, WarningService>();

        // 注册QWeatherClient（同时注册接口和实现类）
        services.TryAddScoped<QWeatherClient>();
        services.TryAddScoped<IQWeatherClient>(sp => sp.GetRequiredService<QWeatherClient>());

        return services;
    }
}
