using System.Text;
using FluentAssertions;
using QWeather.NET.Core.Authentication;
using QWeather.NET.Core.Options;
using Xunit;

namespace QWeather.NET.Tests.Unit.Core.Authentication;

/// <summary>
///     认证处理器单元测试
/// </summary>
public class AuthenticationHandlerTests
{
    [Fact]
    public void JwtBearerAuthHandler_Constructor_WithValidPrivateKey_CreatesHandler()
    {
        // Arrange
        var validPrivateKey = GenerateTestPrivateKey();
        var options = new QWeatherOptions
        {
            CredentialId = "cred-id",
            ProjectId = "project-id",
            PrivateKey = validPrivateKey
        };

        // Act
        var handler = new JwtBearerAuthHandler(options);

        // Assert
        handler.Should().NotBeNull();
    }

    [Fact]
    public void JwtBearerAuthHandler_AppendAuthenticationToUrl_DoesNotModifyUrl()
    {
        // Arrange
        var validPrivateKey = GenerateTestPrivateKey();
        var options = new QWeatherOptions
        {
            CredentialId = "cred-id",
            ProjectId = "project-id",
            PrivateKey = validPrivateKey
        };
        var handler = new JwtBearerAuthHandler(options);
        var urlBuilder = new StringBuilder("https://api.qweather.com/v7/weather/now");
        var originalUrl = urlBuilder.ToString();

        // Act
        var result = handler.AppendAuthenticationToUrl(urlBuilder, true);

        // Assert
        result.Should().BeTrue();
        urlBuilder.ToString().Should().Be(originalUrl);
    }

    [Fact]
    public void JwtBearerAuthHandler_ApplyAuthentication_SetsAuthorizationHeader()
    {
        // Arrange
        var validPrivateKey = GenerateTestPrivateKey();
        var options = new QWeatherOptions
        {
            CredentialId = "cred-id",
            ProjectId = "project-id",
            PrivateKey = validPrivateKey
        };
        var handler = new JwtBearerAuthHandler(options);
        var request = new HttpRequestMessage(HttpMethod.Get, "https://api.qweather.com");

        // Act
        handler.ApplyAuthentication(request);

        // Assert
        request.Headers.Authorization.Should().NotBeNull();
        request.Headers.Authorization!.Scheme.Should().Be("Bearer");
        request.Headers.Authorization.Parameter.Should().NotBeNullOrWhiteSpace();
    }

    private static string GenerateTestPrivateKey()
    {
        // Generate a valid Ed25519 private key for testing
        return """
               -----BEGIN PRIVATE KEY-----
               MC4CAQAwBQYDK2VwBCIEIJ+DYvh6SEqVTm50DFtMDoQikTmiCqirVv9mWG9qfSnF
               -----END PRIVATE KEY-----
               """;
    }
}
