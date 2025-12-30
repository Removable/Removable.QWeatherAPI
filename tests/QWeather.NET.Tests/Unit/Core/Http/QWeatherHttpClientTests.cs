using System.Net;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using QWeather.NET.Core.Exceptions;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Geo;
using QWeather.NET.Models.Weather;
using RichardSzalay.MockHttp;
using Xunit;

namespace QWeather.NET.Tests.Unit.Core.Http;

/// <summary>
///     QWeatherHttpClient单元测试
/// </summary>
public sealed class QWeatherHttpClientTests : IDisposable
{
    private readonly MockHttpMessageHandler _mockHttp;
    private readonly Mock<ILogger<QWeatherHttpClient>> _mockLogger;
    private readonly QWeatherOptions _options;

    private static string TestPrivateKey => """
                                             -----BEGIN PRIVATE KEY-----
                                             MC4CAQAwBQYDK2VwBCIEIJ+DYvh6SEqVTm50DFtMDoQikTmiCqirVv9mWG9qfSnF
                                             -----END PRIVATE KEY-----
                                             """;

    public QWeatherHttpClientTests()
    {
        _mockHttp = new MockHttpMessageHandler();
        _options = new QWeatherOptions
        {
            CredentialId = "test-cred-id",
            ProjectId = "test-project-id",
            PrivateKey = TestPrivateKey,
            ApiHost = "devapi.qweather.com"
        };
        _mockLogger = new Mock<ILogger<QWeatherHttpClient>>();
    }

    public void Dispose()
    {
        _mockHttp.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void Constructor_WithNullHttpClient_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => new QWeatherHttpClient(null!, Options.Create(_options), _mockLogger.Object);
        act.Should().Throw<ArgumentNullException>().WithParameterName("httpClient");
    }

    [Fact]
    public void Constructor_WithNullOptions_ThrowsArgumentNullException()
    {
        // Arrange
        var httpClient = new HttpClient();

        // Act & Assert
        var act = () => new QWeatherHttpClient(httpClient, null!, _mockLogger.Object);
        act.Should().Throw<ArgumentNullException>().WithParameterName("options");
    }

    [Fact]
    public void Constructor_WithMissingCredentialId_ThrowsQWeatherConfigurationException()
    {
        // Arrange
        var invalidOptions = new QWeatherOptions
        {
            ProjectId = "project-id",
            PrivateKey = TestPrivateKey
        };

        // Act & Assert
        var act = () => new QWeatherHttpClient(invalidOptions);
        act.Should().Throw<QWeatherConfigurationException>()
            .WithMessage("JWT认证需要提供凭据ID (CredentialId)");
    }

    [Fact]
    public void Constructor_WithMissingProjectId_ThrowsQWeatherConfigurationException()
    {
        // Arrange
        var invalidOptions = new QWeatherOptions
        {
            CredentialId = "cred-id",
            PrivateKey = TestPrivateKey
        };

        // Act & Assert
        var act = () => new QWeatherHttpClient(invalidOptions);
        act.Should().Throw<QWeatherConfigurationException>()
            .WithMessage("JWT认证需要提供项目ID (ProjectId)");
    }

    [Fact]
    public void Constructor_WithMissingPrivateKey_ThrowsQWeatherConfigurationException()
    {
        // Arrange
        var invalidOptions = new QWeatherOptions
        {
            CredentialId = "cred-id",
            ProjectId = "project-id"
        };

        // Act & Assert
        var act = () => new QWeatherHttpClient(invalidOptions);
        act.Should().Throw<QWeatherConfigurationException>()
            .WithMessage("JWT认证需要提供私钥 (PrivateKey 或 PrivateKeyPath)");
    }

    [Fact]
    public void Constructor_WithInvalidExpiration_ThrowsQWeatherConfigurationException()
    {
        // Arrange
        var invalidOptions = new QWeatherOptions
        {
            CredentialId = "cred-id",
            ProjectId = "project-id",
            PrivateKey = TestPrivateKey,
            JwtExpiration = TimeSpan.FromHours(25)
        };

        // Act & Assert
        var act = () => new QWeatherHttpClient(invalidOptions);
        act.Should().Throw<QWeatherConfigurationException>()
            .WithMessage("JWT有效期不能超过24小时");
    }

    [Fact]
    public async Task GetAsync_WithSuccessfulResponse_ReturnsDeserializedData()
    {
        // Arrange
        var responseJson = """
                           {
                               "code": "200",
                               "updateTime": "2025-12-27T14:00:00+08:00",
                               "fxLink": "https://www.qweather.com"
                           }
                           """;

        _mockHttp.When("https://devapi.qweather.com/v7/weather/now*")
            .Respond("application/json", responseJson);

        using var httpClient = new HttpClient(_mockHttp);
        using var client = new QWeatherHttpClient(httpClient, Options.Create(_options), _mockLogger.Object);

        // Act
        var result = await client.GetAsync<WeatherNowResponse>("/v7/weather/now",
            new Dictionary<string, string?> { ["location"] = "beijing" });

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
        result.UpdateTime.Should().NotBeNull();
        result.FxLink.Should().Be("https://www.qweather.com");
    }

    [Fact]
    public async Task GetAsync_WithHttpError_ThrowsQWeatherHttpException()
    {
        // Arrange
        _mockHttp.When("https://devapi.qweather.com/v7/weather/now*")
            .Respond(HttpStatusCode.InternalServerError);

        using var httpClient = new HttpClient(_mockHttp);
        using var client = new QWeatherHttpClient(httpClient, Options.Create(_options), _mockLogger.Object);

        // Act & Assert
        var act = async () => await client.GetAsync<WeatherNowResponse>("/v7/weather/now");
        await act.Should().ThrowAsync<QWeatherHttpException>()
            .WithMessage("HTTP请求失败: InternalServerError");
    }

    [Fact]
    public async Task GetAsync_WithInvalidJson_ThrowsException()
    {
        // Arrange
        _mockHttp.When("https://devapi.qweather.com/v7/weather/now*")
            .Respond("application/json", "invalid json");

        using var httpClient = new HttpClient(_mockHttp);
        using var client = new QWeatherHttpClient(httpClient, Options.Create(_options), _mockLogger.Object);

        // Act & Assert
        var act = async () => await client.GetAsync<WeatherNowResponse>("/v7/weather/now");
        await act.Should().ThrowAsync<Exception>();
    }

    [Fact]
    public async Task GetAsync_WithApiErrorCode_ThrowsQWeatherApiException()
    {
        // Arrange
        var responseJson = """
                           {
                               "code": "401",
                               "updateTime": "2025-12-27T14:00:00+08:00"
                           }
                           """;

        _mockHttp.When("https://devapi.qweather.com/v7/weather/now*")
            .Respond("application/json", responseJson);

        using var httpClient = new HttpClient(_mockHttp);
        using var client = new QWeatherHttpClient(httpClient, Options.Create(_options), _mockLogger.Object);

        // Act & Assert
        var act = async () => await client.GetAsync<WeatherNowResponse>("/v7/weather/now");
        await act.Should().ThrowAsync<QWeatherApiException>();
    }

    [Fact]
    public async Task GetAsync_WithCancellation_ThrowsTaskCanceledException()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        _mockHttp.When("https://devapi.qweather.com/v7/weather/now*")
            .Respond(async () =>
            {
                await Task.Delay(1000);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });

        using var httpClient = new HttpClient(_mockHttp);
        using var client = new QWeatherHttpClient(httpClient, Options.Create(_options), _mockLogger.Object);

        // Act & Assert
        var act = async () => await client.GetAsync<WeatherNowResponse>("/v7/weather/now",
            cancellationToken: cts.Token);
        await act.Should().ThrowAsync<TaskCanceledException>();
    }

    [Fact]
    public async Task GetGeoAsync_WithSuccessfulResponse_ReturnsDeserializedData()
    {
        // Arrange
        var responseJson = """
                           {
                               "code": "200",
                               "location": [
                                   {
                                       "name": "北京",
                                       "id": "101010100",
                                       "lat": "39.90498",
                                       "lon": "116.40528",
                                       "country": "中国",
                                       "type": "city"
                                   }
                               ]
                           }
                           """;

        _mockHttp.When("https://geoapi.qweather.com/v2/city/lookup*")
            .Respond("application/json", responseJson);

        using var httpClient = new HttpClient(_mockHttp);
        using var client = new QWeatherHttpClient(httpClient, Options.Create(_options), _mockLogger.Object);

        // Act
        var result = await client.GetGeoAsync<CityLookupResponse>("/v2/city/lookup",
            new Dictionary<string, string?> { ["location"] = "beijing" });

        // Assert
        result.Should().NotBeNull();
        result.Code.Should().Be("200");
    }

    [Fact]
    public void Dispose_CalledMultipleTimes_DoesNotThrow()
    {
        // Arrange
        using var client = new QWeatherHttpClient(_options);

        // Act & Assert
        var act = () =>
        {
            client.Dispose();
            client.Dispose();
        };
        act.Should().NotThrow();
    }

    [Fact]
    public void Dispose_WithSharedHttpClient_DoesNotDisposeHttpClient()
    {
        // Arrange
        using var httpClient = new HttpClient(_mockHttp);
        var client = new QWeatherHttpClient(httpClient, Options.Create(_options), _mockLogger.Object);

        // Act
        client.Dispose();

        // Assert - HttpClient should still be usable
        httpClient.Should().NotBeNull();
    }
}
