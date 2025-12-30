using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using QWeather.NET.Core.Exceptions;
using QWeather.NET.Core.Http;
using QWeather.NET.Core.Options;
using QWeather.NET.Services.Abstractions;
using Xunit;
using UnitType = QWeather.NET.Core.Options.Unit;

namespace QWeather.NET.Tests.Unit;

/// <summary>
///     QWeatherClient单元测试
/// </summary>
public class QWeatherClientTests
{
    private readonly QWeatherOptions _validOptions;

    private static string TestPrivateKey => """
                                             -----BEGIN PRIVATE KEY-----
                                             MC4CAQAwBQYDK2VwBCIEIJ+DYvh6SEqVTm50DFtMDoQikTmiCqirVv9mWG9qfSnF
                                             -----END PRIVATE KEY-----
                                             """;

    public QWeatherClientTests()
    {
        _validOptions = new QWeatherOptions
        {
            CredentialId = "test-cred-id",
            ProjectId = "test-project-id",
            PrivateKey = TestPrivateKey
        };
    }

    [Fact]
    public void Constructor_WithValidOptions_CreatesValidClient()
    {
        // Act
        using var client = new QWeatherClient(_validOptions);

        // Assert
        client.Should().NotBeNull();
        client.Options.CredentialId.Should().Be("test-cred-id");
        client.Weather.Should().NotBeNull();
        client.Geo.Should().NotBeNull();
        client.Warning.Should().NotBeNull();
    }

    [Fact]
    public void Constructor_WithNullOptions_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => new QWeatherClient((QWeatherOptions)null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithMissingCredentials_ThrowsQWeatherConfigurationException()
    {
        // Arrange
        var invalidOptions = new QWeatherOptions();

        // Act & Assert
        var act = () => new QWeatherClient(invalidOptions);
        act.Should().Throw<QWeatherConfigurationException>();
    }

    [Fact]
    public void Constructor_WithIOptions_CreatesValidClient()
    {
        // Arrange
        var optionsWrapper = Options.Create(_validOptions);

        // Act
        using var client = new QWeatherClient(optionsWrapper);

        // Assert
        client.Should().NotBeNull();
        client.Options.Should().Be(_validOptions);
    }

    [Fact]
    public void Constructor_WithDependencies_UsesProvidedServices()
    {
        // Arrange
        var mockHttpClient = new Mock<IQWeatherHttpClient>();
        var mockGeoService = new Mock<IGeoService>();
        var mockWeatherService = new Mock<IWeatherService>();
        var mockWarningService = new Mock<IWarningService>();

        // Act
        using var client = new QWeatherClient(
            Options.Create(_validOptions),
            mockHttpClient.Object,
            mockGeoService.Object,
            mockWeatherService.Object,
            mockWarningService.Object);

        // Assert
        client.Geo.Should().BeSameAs(mockGeoService.Object);
        client.Weather.Should().BeSameAs(mockWeatherService.Object);
        client.Warning.Should().BeSameAs(mockWarningService.Object);
    }

    [Fact]
    public void Services_LazyInitialization_OnlyCreatesWhenAccessed()
    {
        // Arrange & Act
        using var client = new QWeatherClient(_validOptions);

        // Services should be created only when accessed
        var weather = client.Weather;
        var geo = client.Geo;

        // Assert
        weather.Should().NotBeNull();
        geo.Should().NotBeNull();
        weather.Should().BeSameAs(client.Weather); // Same instance on second access
    }

    [Fact]
    public void Weather_AfterDispose_ThrowsObjectDisposedException()
    {
        // Arrange
        var client = new QWeatherClient(_validOptions);
        client.Dispose();

        // Act & Assert
        var act = () => client.Weather;
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Geo_AfterDispose_ThrowsObjectDisposedException()
    {
        // Arrange
        var client = new QWeatherClient(_validOptions);
        client.Dispose();

        // Act & Assert
        var act = () => client.Geo;
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Warning_AfterDispose_ThrowsObjectDisposedException()
    {
        // Arrange
        var client = new QWeatherClient(_validOptions);
        client.Dispose();

        // Act & Assert
        var act = () => client.Warning;
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Dispose_CalledMultipleTimes_DoesNotThrow()
    {
        // Arrange
        var client = new QWeatherClient(_validOptions);

        // Act & Assert
        var act = () =>
        {
            client.Dispose();
            client.Dispose();
            client.Dispose();
        };
        act.Should().NotThrow();
    }

    [Fact]
    public void Dispose_WithSharedHttpClient_DoesNotThrow()
    {
        // Arrange
        var mockHttpClient = new Mock<IQWeatherHttpClient>();
        var client = new QWeatherClient(
            Options.Create(_validOptions),
            mockHttpClient.Object,
            null, null, null);

        // Act & Assert - Should not throw even when HttpClient is shared
        var act = () => client.Dispose();
        act.Should().NotThrow();
    }

    [Fact]
    public void Options_ReturnsConfigurationOptions()
    {
        // Arrange
        using var client = new QWeatherClient(_validOptions);

        // Act
        var options = client.Options;

        // Assert
        options.Should().BeSameAs(_validOptions);
        options.CredentialId.Should().Be("test-cred-id");
    }

    [Fact]
    public void Constructor_WithDefaultLanguageAndUnit_AppliesCorrectDefaults()
    {
        // Arrange
        var options = new QWeatherOptions
        {
            CredentialId = "test-cred-id",
            ProjectId = "test-project-id",
            PrivateKey = TestPrivateKey,
            DefaultLanguage = Language.En,
            DefaultUnit = UnitType.Imperial
        };

        // Act
        using var client = new QWeatherClient(options);

        // Assert
        client.Options.DefaultLanguage.Should().Be(Language.En);
        client.Options.DefaultUnit.Should().Be(UnitType.Imperial);
    }
}
