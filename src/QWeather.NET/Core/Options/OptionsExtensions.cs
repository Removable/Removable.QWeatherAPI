namespace QWeather.NET.Core.Options;

/// <summary>
///     语言枚举扩展方法
/// </summary>
public static class LanguageExtensions
{
    /// <summary>
    ///     将语言枚举转换为API参数值
    /// </summary>
    public static string ToApiValue(this Language language) => language switch
    {
        Language.ZhHans => "zh-hans",
        Language.ZhHant => "zh-hant",
        Language.En => "en",
        Language.De => "de",
        Language.Es => "es",
        Language.Fr => "fr",
        Language.It => "it",
        Language.Ja => "ja",
        Language.Ko => "ko",
        Language.Ru => "ru",
        Language.Hi => "hi",
        Language.Th => "th",
        Language.Ar => "ar",
        Language.Pt => "pt",
        Language.Nl => "nl",
        Language.El => "el",
        Language.La => "la",
        Language.Sv => "sv",
        Language.Id => "id",
        Language.Pl => "pl",
        Language.Tr => "tr",
        Language.Cs => "cs",
        Language.Et => "et",
        Language.Vi => "vi",
        Language.Fil => "fil",
        Language.Fi => "fi",
        Language.He => "he",
        Language.Is => "is",
        Language.Nb => "nb",
        _ => "zh-hans"
    };

    /// <summary>
    ///     从API参数值解析语言枚举
    /// </summary>
    public static Language FromApiValue(string value) => value?.ToLowerInvariant() switch
    {
        "zh-hans" or "zh" => Language.ZhHans,
        "zh-hant" => Language.ZhHant,
        "en" => Language.En,
        "de" => Language.De,
        "es" => Language.Es,
        "fr" => Language.Fr,
        "it" => Language.It,
        "ja" => Language.Ja,
        "ko" => Language.Ko,
        "ru" => Language.Ru,
        "hi" => Language.Hi,
        "th" => Language.Th,
        "ar" => Language.Ar,
        "pt" => Language.Pt,
        "nl" => Language.Nl,
        "el" => Language.El,
        "la" => Language.La,
        "sv" => Language.Sv,
        "id" => Language.Id,
        "pl" => Language.Pl,
        "tr" => Language.Tr,
        "cs" => Language.Cs,
        "et" => Language.Et,
        "vi" => Language.Vi,
        "fil" => Language.Fil,
        "fi" => Language.Fi,
        "he" => Language.He,
        "is" => Language.Is,
        "nb" => Language.Nb,
        _ => Language.ZhHans
    };
}

/// <summary>
///     单位枚举扩展方法
/// </summary>
public static class UnitExtensions
{
    /// <summary>
    ///     将单位枚举转换为API参数值
    /// </summary>
    public static string ToApiValue(this Unit unit) => unit switch
    {
        Unit.Metric => "m",
        Unit.Imperial => "i",
        _ => "m"
    };

    /// <summary>
    ///     从API参数值解析单位枚举
    /// </summary>
    public static Unit FromApiValue(string value) => value?.ToLowerInvariant() switch
    {
        "m" or "metric" => Unit.Metric,
        "i" or "imperial" => Unit.Imperial,
        _ => Unit.Metric
    };
}
