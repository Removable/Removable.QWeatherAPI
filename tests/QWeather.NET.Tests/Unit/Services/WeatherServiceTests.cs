using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Common;
using QWeather.NET.Models.Weather;
using QWeather.NET.Services.Implementations;
using Xunit;
using UnitType = QWeather.NET.Core.Options.Unit;

namespace QWeather.NET.Tests.Unit.Services;

/// <summary>
///     WeatherService单元测试
/// </summary>
public class WeatherServiceTests
{
    private readonly Mock<IQWeatherHttpClient> _mockHttpClient;
    private readonly Mock<ILogger<WeatherService>> _mockLogger;
    private readonly QWeatherOptions _options;
    private readonly WeatherService _service;

    public WeatherServiceTests()
    {
        _mockHttpClient = new Mock<IQWeatherHttpClient>();
        _options = new QWeatherOptions
        {
            CredentialId = "test-cred-id",
            ProjectId = "test-project-id",
            PrivateKey = "test-private-key",
            DefaultLanguage = Language.ZhHans,
            DefaultUnit = UnitType.Metric
        };
        _mockLogger = new Mock<ILogger<WeatherService>>();
        _service = new WeatherService(
            _mockHttpClient.Object,
            Options.Create(_options),
            _mockLogger.Object);
    }

    [Fact]
    public void Constructor_WithNullHttpClient_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => new WeatherService(null!, Options.Create(_options));
        act.Should().Throw<ArgumentNullException>().WithParameterName("httpClient");
    }

    [Fact]
    public void Constructor_WithNullOptions_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => new WeatherService(_mockHttpClient.Object, null!);
        act.Should().Throw<ArgumentNullException>().WithParameterName("options");
    }

    [Fact]
    public async Task GetNowAsync_WithValidLocation_CallsHttpClientWithCorrectParameters()
    {
        // Arrange
        Location location = "101010100";
        var expectedResponse = new WeatherNowResponse { Code = "200" };

        _mockHttpClient
            .Setup(x => x.GetAsync<WeatherNowResponse>(
                It.IsAny<string>(),
                It.IsAny<IDictionary<string, string?>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _service.GetNowAsync(location);

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
        _mockHttpClient.Verify(x => x.GetAsync<WeatherNowResponse>(
            "/v7/weather/now",
            It.Is<IDictionary<string, string?>>(p =>
                p["location"] == "101010100" &&
                p["lang"] == "zh-hans" &&
                p["unit"] == "m"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetNowAsync_WithNullLocation_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = async () => await _service.GetNowAsync(null!);
        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("location");
    }

    [Fact]
    public async Task GetNowAsync_WithCustomOptions_PassesCorrectParameters()
    {
        // Arrange
        Location location = "101010100";
        var queryOptions = new WeatherQueryOptions { Language = Language.En, Unit = UnitType.Imperial };

        _mockHttpClient
            .Setup(x => x.GetAsync<WeatherNowResponse>(
                It.IsAny<string>(),
                It.IsAny<IDictionary<string, string?>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WeatherNowResponse { Code = "200" });

        // Act
        await _service.GetNowAsync(location, queryOptions);

        // Assert
        _mockHttpClient.Verify(x => x.GetAsync<WeatherNowResponse>(
            "/v7/weather/now",
            It.Is<IDictionary<string, string?>>(p =>
                p["lang"] == "en" &&
                p["unit"] == "i"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(7)]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(30)]
    public async Task GetDailyAsync_WithValidDays_CallsHttpClientWithCorrectEndpoint(int days)
    {
        // Arrange
        Location location = "101010100";
        _mockHttpClient
            .Setup(x => x.GetAsync<WeatherDailyResponse>(
                It.IsAny<string>(),
                It.IsAny<IDictionary<string, string?>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WeatherDailyResponse { Code = "200" });

        // Act
        await _service.GetDailyAsync(location, days);

        // Assert
        _mockHttpClient.Verify(x => x.GetAsync<WeatherDailyResponse>(
            $"/v7/weather/{days}d",
            It.IsAny<IDictionary<string, string?>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(20)]
    [InlineData(60)]
    public async Task GetDailyAsync_WithInvalidDays_ThrowsArgumentOutOfRangeException(int invalidDays)
    {
        // Arrange
        Location location = "101010100";

        // Act & Assert
        var act = async () => await _service.GetDailyAsync(location, invalidDays);
        await act.Should().ThrowAsync<ArgumentOutOfRangeException>()
            .WithParameterName("days")
            .WithMessage("*天数必须是以下值之一: 3, 7, 10, 15, 30*");
    }

    [Theory]
    [InlineData(24)]
    [InlineData(72)]
    [InlineData(168)]
    public async Task GetHourlyAsync_WithValidHours_CallsHttpClientWithCorrectEndpoint(int hours)
    {
        // Arrange
        Location location = "101010100";
        _mockHttpClient
            .Setup(x => x.GetAsync<WeatherHourlyResponse>(
                It.IsAny<string>(),
                It.IsAny<IDictionary<string, string?>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WeatherHourlyResponse { Code = "200" });

        // Act
        await _service.GetHourlyAsync(location, hours);

        // Assert
        _mockHttpClient.Verify(x => x.GetAsync<WeatherHourlyResponse>(
            $"/v7/weather/{hours}h",
            It.IsAny<IDictionary<string, string?>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(12)]
    [InlineData(48)]
    [InlineData(96)]
    [InlineData(200)]
    public async Task GetHourlyAsync_WithInvalidHours_ThrowsArgumentOutOfRangeException(int invalidHours)
    {
        // Arrange
        Location location = "101010100";

        // Act & Assert
        var act = async () => await _service.GetHourlyAsync(location, invalidHours);
        await act.Should().ThrowAsync<ArgumentOutOfRangeException>()
            .WithParameterName("hours")
            .WithMessage("*小时数必须是以下值之一: 24, 72, 168*");
    }

    [Fact]
    public async Task GetDailyAsync_WithCancellation_PropagatesCancellationToken()
    {
        // Arrange
        Location location = "101010100";
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        _mockHttpClient
            .Setup(x => x.GetAsync<WeatherDailyResponse>(
                It.IsAny<string>(),
                It.IsAny<IDictionary<string, string?>>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException());

        // Act & Assert
        var act = async () => await _service.GetDailyAsync(location, cancellationToken: cts.Token);
        await act.Should().ThrowAsync<TaskCanceledException>();
    }

    [Fact]
    public async Task GetHourlyAsync_DefaultParameters_Uses24HourForecast()
    {
        // Arrange
        Location location = "101010100";
        _mockHttpClient
            .Setup(x => x.GetAsync<WeatherHourlyResponse>(
                It.IsAny<string>(),
                It.IsAny<IDictionary<string, string?>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WeatherHourlyResponse { Code = "200" });

        // Act
        await _service.GetHourlyAsync(location);

        // Assert
        _mockHttpClient.Verify(x => x.GetAsync<WeatherHourlyResponse>(
            "/v7/weather/24h",
            It.IsAny<IDictionary<string, string?>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
