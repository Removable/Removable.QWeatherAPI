using FluentAssertions;
using Microsoft.Extensions.Configuration;
using QWeather.NET.Core.Exceptions;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Common;
using Xunit;
using UnitType = QWeather.NET.Core.Options.Unit;

namespace QWeather.NET.Tests.Integration;

/// <summary>
///     API集成测试
/// </summary>
/// <remarks>
///     这些测试需要有效的JWT认证凭据才能运行
///     可以通过appsettings.json配置
/// </remarks>
[Collection("Integration Tests")]
public sealed class QWeatherApiIntegrationTests : IAsyncLifetime, IDisposable
{
    private readonly IConfiguration _configuration;
    private QWeatherClient? _client;
    private bool _disposed;
    private bool _hasValidCredentials;

    public QWeatherApiIntegrationTests()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true)
            .Build();
    }

    public Task InitializeAsync()
    {
        var options = _configuration.GetSection(QWeatherOptions.SectionName).Get<QWeatherOptions>()
                      ?? new QWeatherOptions();

        if (!HasValidCredentials(options))
        {
            _hasValidCredentials = false;
            return Task.CompletedTask;
        }

        try
        {
            _client = new QWeatherClient(options);
            _hasValidCredentials = true;
        }
        catch (QWeatherConfigurationException)
        {
            _hasValidCredentials = false;
        }

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _client?.Dispose();
        _disposed = true;
    }

    [Fact]
    public async Task GetNowAsync_WithBeijingLocation_ReturnsValidWeatherData()
    {
        // Skip if no credentials configured
        if (!_hasValidCredentials) return;

        // Arrange
        Location location = "101010100"; // Beijing

        // Act
        var result = await _client!.Weather.GetNowAsync(location);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
        result.UpdateTime.Should().NotBeNull();
        result.FxLink.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetDailyAsync_WithSevenDayForecast_ReturnsValidData()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        Location location = "101010100";

        // Act
        var result = await _client!.Weather.GetDailyAsync(location);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
    }

    [Fact]
    public async Task GetHourlyAsync_With24HourForecast_ReturnsValidData()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        Location location = "101010100";

        // Act
        var result = await _client!.Weather.GetHourlyAsync(location);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
    }

    [Fact]
    public async Task GetNowAsync_WithCoordinates_ReturnsValidWeatherData()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        var location = Location.FromCoordinate(116.4074, 39.9042); // Beijing coordinates (lon, lat)

        // Act
        var result = await _client!.Weather.GetNowAsync(location);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
    }

    [Fact]
    public async Task GetNowAsync_WithCustomLanguage_ReturnsLocalizedData()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        Location location = "101010100";
        var options = new WeatherQueryOptions { Language = Language.ZhHans };

        // Act
        var result = await _client!.Weather.GetNowAsync(location, options);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
    }

    [Fact]
    public async Task GetDailyAsync_WithImperialUnits_ReturnsCorrectUnitData()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        Location location = "101010100";
        var options = new WeatherQueryOptions { Unit = UnitType.Imperial };

        // Act
        var result = await _client!.Weather.GetDailyAsync(location, 3, options);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
    }

    [Fact]
    public async Task GetNowAsync_WithInvalidLocation_ReturnsErrorCode()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        Location invalidLocation = "invalid-location-id";

        // Act & Assert
        var act = async () => await _client!.Weather.GetNowAsync(invalidLocation);
        await act.Should().ThrowAsync<Exception>(); // Should throw API exception
    }

    [Fact]
    public async Task MultipleRequests_Sequential_AllSucceed()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        Location location = "101010100";

        // Act - Make multiple sequential requests
        var result1 = await _client!.Weather.GetNowAsync(location);
        var result2 = await _client!.Weather.GetDailyAsync(location, 3);
        var result3 = await _client!.Weather.GetHourlyAsync(location);

        // Assert
        result1.Code.Should().Be("200");
        result2.Code.Should().Be("200");
        result3.Code.Should().Be("200");
    }

    [Fact]
    public async Task GetNowAsync_WithCancellation_ThrowsTaskCanceledException()
    {
        if (!_hasValidCredentials) return;

        // Arrange
        Location location = "101010100";
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync(); // Cancel almost immediately

        // Act & Assert
        var act = async () => await _client!.Weather.GetNowAsync(location, cancellationToken: cts.Token);
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    private static bool HasValidCredentials(QWeatherOptions options)
    {
        if (IsPlaceholder(options.CredentialId) || IsPlaceholder(options.ProjectId))
            return false;

        if (!string.IsNullOrWhiteSpace(options.PrivateKey))
            return !IsPlaceholder(options.PrivateKey);

        if (!string.IsNullOrWhiteSpace(options.PrivateKeyPath))
        {
            var path = options.PrivateKeyPath.Trim();
            return !IsPlaceholder(path) && File.Exists(path);
        }

        return false;
    }

    private static bool IsPlaceholder(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;

        var normalized = value.Trim();
        return normalized.Equals("YOUR_API_KEY_HERE", StringComparison.OrdinalIgnoreCase)
               || normalized.Equals("YOUR_CREDENTIAL_ID", StringComparison.OrdinalIgnoreCase)
               || normalized.Equals("YOUR_PROJECT_ID", StringComparison.OrdinalIgnoreCase);
    }
}
