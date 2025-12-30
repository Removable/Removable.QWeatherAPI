using System.Net.Http.Headers;
using System.Text;
using QWeather.NET.Core.Options;

namespace QWeather.NET.Core.Authentication;

/// <summary>
///     JWT Bearer Token认证处理器
/// </summary>
/// <remarks>
///     使用Ed25519算法签名的JWT，通过Authorization: Bearer请求头传递
/// </remarks>
/// <remarks>
///     创建JwtBearerAuthHandler实例
/// </remarks>
public sealed class JwtBearerAuthHandler(QWeatherOptions options) : IAuthenticationHandler
{
    private readonly string _privateKeyPem = JwtTokenGenerator.LoadPrivateKey(
        options.PrivateKey,
        options.PrivateKeyPath);

    private readonly JwtTokenGenerator _tokenGenerator = new();

    /// <inheritdoc />
    public void ApplyAuthentication(HttpRequestMessage request)
    {
        var token = _tokenGenerator.GetToken(
            options.CredentialId!,
            options.ProjectId!,
            _privateKeyPem,
            options.JwtExpiration);

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    /// <inheritdoc />
    public bool AppendAuthenticationToUrl(StringBuilder urlBuilder, bool isFirstParameter)
    {
        // JWT Bearer方式不需要在URL中添加参数
        return isFirstParameter;
    }
}
