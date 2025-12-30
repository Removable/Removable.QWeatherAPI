using System.Text;

namespace QWeather.NET.Core.Authentication;

/// <summary>
///     认证处理器接口
/// </summary>
public interface IAuthenticationHandler
{
    /// <summary>
    ///     应用认证信息到HTTP请求
    /// </summary>
    /// <param name="request">HTTP请求消息</param>
    void ApplyAuthentication(HttpRequestMessage request);

    /// <summary>
    ///     向URL追加认证参数（如果需要）
    /// </summary>
    /// <param name="urlBuilder">URL构建器</param>
    /// <param name="isFirstParameter">是否为第一个参数</param>
    /// <returns>更新后的isFirstParameter值</returns>
    bool AppendAuthenticationToUrl(StringBuilder urlBuilder, bool isFirstParameter);
}
