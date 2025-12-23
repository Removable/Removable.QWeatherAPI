using FluentAssertions;
using QWeather.NET.Core.Options;
using Xunit;
using LanguageEnum = QWeather.NET.Core.Options.Language;
using UnitEnum = QWeather.NET.Core.Options.Unit;

namespace QWeather.NET.Tests.Unit.Core;

public class OptionsExtensionsTests
{
    [Theory]
    [InlineData(LanguageEnum.ZhHans, "zh-hans")]
    [InlineData(LanguageEnum.ZhHant, "zh-hant")]
    [InlineData(LanguageEnum.En, "en")]
    [InlineData(LanguageEnum.Ja, "ja")]
    [InlineData(LanguageEnum.Ko, "ko")]
    public void Language_ToApiValue_ShouldReturnCorrectValue(LanguageEnum language, string expected)
    {
        // Act
        var result = language.ToApiValue();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("zh-hans", LanguageEnum.ZhHans)]
    [InlineData("zh", LanguageEnum.ZhHans)]
    [InlineData("zh-hant", LanguageEnum.ZhHant)]
    [InlineData("en", LanguageEnum.En)]
    [InlineData("ja", LanguageEnum.Ja)]
    [InlineData("EN", LanguageEnum.En)]
    public void Language_FromApiValue_ShouldParseCorrectly(string value, LanguageEnum expected)
    {
        // Act
        var result = LanguageExtensions.FromApiValue(value);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(UnitEnum.Metric, "m")]
    [InlineData(UnitEnum.Imperial, "i")]
    public void Unit_ToApiValue_ShouldReturnCorrectValue(UnitEnum unit, string expected)
    {
        // Act
        var result = unit.ToApiValue();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("m", UnitEnum.Metric)]
    [InlineData("metric", UnitEnum.Metric)]
    [InlineData("i", UnitEnum.Imperial)]
    [InlineData("imperial", UnitEnum.Imperial)]
    [InlineData("M", UnitEnum.Metric)]
    public void Unit_FromApiValue_ShouldParseCorrectly(string value, UnitEnum expected)
    {
        // Act
        var result = UnitExtensions.FromApiValue(value);

        // Assert
        result.Should().Be(expected);
    }
}
