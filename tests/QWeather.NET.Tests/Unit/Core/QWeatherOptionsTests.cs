using FluentAssertions;
using QWeather.NET.Core.Options;
using Xunit;
using UnitEnum = QWeather.NET.Core.Options.Unit;

namespace QWeather.NET.Tests.Unit.Core;

public class QWeatherOptionsTests
{
    [Fact]
    public void DefaultValues_ShouldBeCorrect()
    {
        // Arrange & Act
        var options = new QWeatherOptions();

        // Assert
        options.CredentialId.Should().BeEmpty();
        options.ProjectId.Should().BeEmpty();
        options.PrivateKey.Should().BeNull();
        options.PrivateKeyPath.Should().BeNull();
        options.ApiHost.Should().Be("devapi.qweather.com");
        options.GeoApiHost.Should().Be("geoapi.qweather.com");
        options.UseHttps.Should().BeTrue();
        options.DefaultLanguage.Should().Be(Language.ZhHans);
        options.DefaultUnit.Should().Be(UnitEnum.Metric);
        options.Timeout.Should().Be(TimeSpan.FromSeconds(30));
        options.EnableGzip.Should().BeTrue();
        options.JwtExpiration.Should().Be(TimeSpan.FromMinutes(15));
    }

    [Fact]
    public void GetApiBaseUrl_WithHttps_ShouldReturnHttpsUrl()
    {
        // Arrange
        var options = new QWeatherOptions { ApiHost = "api.qweather.com", UseHttps = true };

        // Act
        var url = options.GetApiBaseUrl();

        // Assert
        url.Should().Be("https://api.qweather.com");
    }

    [Fact]
    public void GetApiBaseUrl_WithoutHttps_ShouldReturnHttpUrl()
    {
        // Arrange
        var options = new QWeatherOptions { ApiHost = "api.qweather.com", UseHttps = false };

        // Act
        var url = options.GetApiBaseUrl();

        // Assert
        url.Should().Be("http://api.qweather.com");
    }

    [Fact]
    public void GetGeoApiBaseUrl_ShouldReturnCorrectUrl()
    {
        // Arrange
        var options = new QWeatherOptions { GeoApiHost = "geoapi.qweather.com", UseHttps = true };

        // Act
        var url = options.GetGeoApiBaseUrl();

        // Assert
        url.Should().Be("https://geoapi.qweather.com");
    }
}
