using QWeather.NET.Core.Options;

namespace QWeather.NET.Models.Common;

/// <summary>
/// 查询选项基类
/// </summary>
public abstract record QueryOptions
{
    /// <summary>
    /// 语言
    /// </summary>
    public Language? Language { get; init; }

    /// <summary>
    /// 转换为查询参数字典
    /// </summary>
    public virtual IDictionary<string, string?> ToQueryParameters()
    {
        var parameters = new Dictionary<string, string?>();

        if (Language.HasValue)
        {
            parameters["lang"] = Language.Value.ToApiValue();
        }

        return parameters;
    }
}

/// <summary>
/// 天气查询选项
/// </summary>
public record WeatherQueryOptions : QueryOptions
{
    /// <summary>
    /// 单位
    /// </summary>
    public Unit? Unit { get; init; }

    /// <inheritdoc />
    public override IDictionary<string, string?> ToQueryParameters()
    {
        var parameters = base.ToQueryParameters();

        if (Unit.HasValue)
        {
            parameters["unit"] = Unit.Value.ToApiValue();
        }

        return parameters;
    }
}

/// <summary>
/// 城市查询选项
/// </summary>
public record CityLookupOptions : QueryOptions
{
    /// <summary>
    /// 上级行政区划
    /// </summary>
    public string? Adm { get; init; }

    /// <summary>
    /// 返回结果数量（1-20）
    /// </summary>
    public int? Number { get; init; }

    /// <summary>
    /// 搜索范围
    /// </summary>
    /// <remarks>
    /// world: 全球
    /// cn: 中国
    /// ISO 3166 国家代码
    /// </remarks>
    public string? Range { get; init; }

    /// <inheritdoc />
    public override IDictionary<string, string?> ToQueryParameters()
    {
        var parameters = base.ToQueryParameters();

        if (!string.IsNullOrEmpty(Adm))
        {
            parameters["adm"] = Adm;
        }

        if (Number.HasValue)
        {
            parameters["number"] = Number.Value.ToString();
        }

        if (!string.IsNullOrEmpty(Range))
        {
            parameters["range"] = Range;
        }

        return parameters;
    }
}

/// <summary>
/// 热门城市查询选项
/// </summary>
public record TopCityOptions : QueryOptions
{
    /// <summary>
    /// 返回结果数量（1-20）
    /// </summary>
    public int? Number { get; init; }

    /// <summary>
    /// 搜索范围
    /// </summary>
    public string? Range { get; init; }

    /// <inheritdoc />
    public override IDictionary<string, string?> ToQueryParameters()
    {
        var parameters = base.ToQueryParameters();

        if (Number.HasValue)
        {
            parameters["number"] = Number.Value.ToString();
        }

        if (!string.IsNullOrEmpty(Range))
        {
            parameters["range"] = Range;
        }

        return parameters;
    }
}

/// <summary>
/// 预警查询选项
/// </summary>
public record WarningQueryOptions : QueryOptions
{
    /// <inheritdoc />
    public override IDictionary<string, string?> ToQueryParameters()
    {
        return base.ToQueryParameters();
    }
}
