using System.Text;
using System.Text.Json;
using NSec.Cryptography;
using QWeather.NET.Core.Exceptions;

namespace QWeather.NET.Core.Authentication;

/// <summary>
///     JWT令牌生成器（带缓存）
/// </summary>
/// <remarks>
///     生成符合和风天气规范的JWT令牌，使用Ed25519算法签名。
///     内置缓存机制，在令牌过期前自动刷新。
/// </remarks>
public sealed class JwtTokenGenerator
{
    // 缓存提前刷新的时间余量（提前60秒刷新）
    private static readonly TimeSpan _refreshMargin = TimeSpan.FromSeconds(60);
    private readonly Lock _lock = new();
    private string? _cachedToken;
    private DateTimeOffset _tokenExpiry;

    /// <summary>
    ///     获取或生成JWT令牌（自动缓存）
    /// </summary>
    /// <param name="credentialId">凭据ID (kid)</param>
    /// <param name="projectId">项目ID (sub)</param>
    /// <param name="privateKeyPem">Ed25519私钥 (PEM格式)</param>
    /// <param name="expiration">令牌有效期</param>
    /// <returns>JWT令牌字符串</returns>
    public string GetToken(
        string credentialId,
        string projectId,
        string privateKeyPem,
        TimeSpan expiration)
    {
        lock (_lock)
        {
            var now = DateTimeOffset.UtcNow;

            // 如果缓存有效且未到刷新时间，直接返回缓存
            if (_cachedToken is not null && now < _tokenExpiry - _refreshMargin) return _cachedToken;

            // 生成新令牌
            var (token, expiry) = GenerateToken(credentialId, projectId, privateKeyPem, expiration);
            _cachedToken = token;
            _tokenExpiry = expiry;

            return token;
        }
    }

    /// <summary>
    ///     清除缓存的令牌
    /// </summary>
    public void ClearCache()
    {
        lock (_lock)
        {
            _cachedToken = null;
            _tokenExpiry = default;
        }
    }

    /// <summary>
    ///     生成JWT令牌
    /// </summary>
    private static (string Token, DateTimeOffset Expiry) GenerateToken(
        string credentialId,
        string projectId,
        string privateKeyPem,
        TimeSpan expiration)
    {
        // 验证有效期不超过24小时
        if (expiration > TimeSpan.FromHours(24)) throw new QWeatherConfigurationException("JWT有效期不能超过24小时");

        // 加载私钥
        using var key = LoadPrivateKeyFromPem(privateKeyPem);

        // 计算时间戳（iat提前30秒以避免时钟偏差）
        var now = DateTimeOffset.UtcNow;
        var iat = now.AddSeconds(-30).ToUnixTimeSeconds();
        var exp = now.Add(expiration).ToUnixTimeSeconds();

        // 构建Header
        var header = new { alg = "EdDSA", kid = credentialId };
        var headerJson = JsonSerializer.Serialize(header);
        var headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));

        // 构建Payload
        var payload = new { sub = projectId, iat, exp };
        var payloadJson = JsonSerializer.Serialize(payload);
        var payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

        // 签名数据
        var dataToSign = $"{headerBase64}.{payloadBase64}";
        var dataBytes = Encoding.UTF8.GetBytes(dataToSign);

        // Ed25519签名
        var algorithm = SignatureAlgorithm.Ed25519;
        var signature = algorithm.Sign(key, dataBytes);
        var signatureBase64 = Base64UrlEncode(signature);

        // 组合JWT
        var token = $"{dataToSign}.{signatureBase64}";

        return (token, now.Add(expiration));
    }

    /// <summary>
    ///     从PEM字符串或文件路径加载私钥
    /// </summary>
    /// <param name="privateKey">PEM格式私钥字符串</param>
    /// <param name="privateKeyPath">私钥文件路径</param>
    /// <returns>PEM格式私钥字符串</returns>
    /// <exception cref="QWeatherConfigurationException">配置错误时抛出</exception>
    public static string LoadPrivateKey(string? privateKey, string? privateKeyPath)
    {
        // 优先使用直接提供的私钥字符串
        if (!string.IsNullOrWhiteSpace(privateKey)) return privateKey;

        // 从文件路径加载
        if (!string.IsNullOrWhiteSpace(privateKeyPath))
        {
            if (!File.Exists(privateKeyPath)) throw new QWeatherConfigurationException($"私钥文件不存在: {privateKeyPath}");

            try
            {
                return File.ReadAllText(privateKeyPath);
            }
            catch (Exception ex)
            {
                throw new QWeatherConfigurationException($"读取私钥文件失败: {privateKeyPath}", ex);
            }
        }

        throw new QWeatherConfigurationException("JWT认证需要提供私钥 (PrivateKey 或 PrivateKeyPath)");
    }

    /// <summary>
    ///     从PEM格式加载Ed25519私钥
    /// </summary>
    private static Key LoadPrivateKeyFromPem(string pem)
    {
        try
        {
            // 解析PEM格式私钥
            var pemContent = pem
                .Replace("-----BEGIN PRIVATE KEY-----", "", StringComparison.Ordinal)
                .Replace("-----END PRIVATE KEY-----", "", StringComparison.Ordinal)
                .Replace("\r", "", StringComparison.Ordinal)
                .Replace("\n", "", StringComparison.Ordinal)
                .Trim();

            var derBytes = Convert.FromBase64String(pemContent);

            // PKCS#8格式的Ed25519私钥结构：
            // SEQUENCE {
            //   INTEGER 0
            //   SEQUENCE { OID 1.3.101.112 }  -- Ed25519 OID
            //   OCTET STRING { OCTET STRING { 32-byte private key } }
            // }
            // 对于Ed25519，实际的32字节私钥在DER结构的末尾
            // 标准PKCS#8 Ed25519私钥是48字节，私钥数据从偏移16开始
            byte[] rawPrivateKey;

            if (derBytes.Length == 48)
                // 标准PKCS#8格式 (48字节)
                rawPrivateKey = derBytes[16..48];
            else if (derBytes.Length == 32)
                // 原始32字节私钥
                rawPrivateKey = derBytes;
            else
                throw new QWeatherConfigurationException(
                    $"无效的Ed25519私钥格式，预期48或32字节，实际{derBytes.Length}字节");

            // 使用NSec创建Ed25519密钥
            var algorithm = SignatureAlgorithm.Ed25519;
            return Key.Import(algorithm, rawPrivateKey, KeyBlobFormat.RawPrivateKey);
        }
        catch (QWeatherConfigurationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new QWeatherConfigurationException("无法加载Ed25519私钥，请确保私钥格式正确", ex);
        }
    }

    /// <summary>
    ///     Base64URL编码（不带填充）
    /// </summary>
    private static string Base64UrlEncode(byte[] data)
    {
        // 使用标准Base64编码，然后转换为Base64URL
        var base64 = Convert.ToBase64String(data);

        // 替换字符并移除填充
        return base64
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}
