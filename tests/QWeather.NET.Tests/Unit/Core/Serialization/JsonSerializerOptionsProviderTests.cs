using System.Text;
using System.Text.Json;
using FluentAssertions;
using QWeather.NET.Core.Serialization;
using Xunit;

namespace QWeather.NET.Tests.Unit.Core.Serialization;

/// <summary>
///     JSON序列化选项提供器和转换器单元测试
/// </summary>
public class JsonSerializerOptionsProviderTests
{
    [Fact]
    public void Default_ReturnsValidJsonSerializerOptions()
    {
        // Act
        var options = JsonSerializerOptionsProvider.Default;

        // Assert
        options.Should().NotBeNull();
        options.Converters.Should().NotBeEmpty();
    }

    [Fact]
    public void Default_ReturnsSameInstanceOnMultipleCalls()
    {
        // Act
        var options1 = JsonSerializerOptionsProvider.Default;
        var options2 = JsonSerializerOptionsProvider.Default;

        // Assert
        options1.Should().BeSameAs(options2);
    }

    [Theory]
    [InlineData("2025-12-27T14:30:00+08:00")]
    [InlineData("2025-12-27 14:30:00")]
    [InlineData("2025-12-27 14:30")]
    [InlineData("2025-12-27")]
    [InlineData("202512271430")]
    public void DateTimeConverter_Read_ParsesValidFormats(string dateTimeString)
    {
        // Arrange
        var json = $"\"{dateTimeString}\"";
        var converter = new DateTimeConverter();

        // Act
        var result = JsonSerializer.Deserialize<DateTime>(json, JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().NotBe(default);
    }

    [Fact]
    public void DateTimeConverter_Read_WithEmptyString_ReturnsDefault()
    {
        // Arrange
        var json = "\"\"";

        // Act
        var result = JsonSerializer.Deserialize<DateTime>(json, JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().Be(default);
    }

    [Fact]
    public void DateTimeConverter_Write_FormatsCorrectly()
    {
        // Arrange
        var dateTime = new DateTime(2025, 12, 27, 14, 30, 0, DateTimeKind.Local);

        // Act
        var json = JsonSerializer.Serialize(dateTime, JsonSerializerOptionsProvider.Default);

        // Assert
        json.Should().Contain("2025-12-27");
        json.Should().Contain("14:30:00");
    }

    [Theory]
    [InlineData("2025-12-27")]
    [InlineData("2025-01-01")]
    public void DateOnlyConverter_Read_ParsesValidFormats(string dateString)
    {
        // Arrange
        var json = $"\"{dateString}\"";

        // Act
        var result = JsonSerializer.Deserialize<DateOnly>(json, JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().NotBe(default);
    }

    [Fact]
    public void DateOnlyConverter_Read_WithEmptyString_ReturnsDefault()
    {
        // Arrange
        var json = "\"\"";

        // Act
        var result = JsonSerializer.Deserialize<DateOnly>(json, JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().Be(default);
    }

    [Fact]
    public void DateOnlyConverter_Write_FormatsCorrectly()
    {
        // Arrange
        var date = new DateOnly(2025, 12, 27);

        // Act
        var json = JsonSerializer.Serialize(date, JsonSerializerOptionsProvider.Default);

        // Assert
        json.Should().Be("\"2025-12-27\"");
    }

    [Theory]
    [InlineData("14:30")]
    [InlineData("14:30:45")]
    public void TimeOnlyConverter_Read_ParsesValidFormats(string timeString)
    {
        // Arrange
        var json = $"{{\"Time\":\"{timeString}\"}}";
        var converter = JsonSerializerOptionsProvider.Default.Converters
            .OfType<TimeOnlyConverter>()
            .First();

        // Act - Test the converter directly
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes($"\"{timeString}\""));
        reader.Read(); // Move to the value
        var result = converter.Read(ref reader, typeof(TimeOnly), JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().NotBe(default);
    }

    [Fact]
    public void TimeOnlyConverter_Read_WithEmptyString_ReturnsDefault()
    {
        // Arrange
        var converter = JsonSerializerOptionsProvider.Default.Converters
            .OfType<TimeOnlyConverter>()
            .First();

        // Act - Test the converter directly
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes("\"\""));
        reader.Read(); // Move to the value
        var result = converter.Read(ref reader, typeof(TimeOnly), JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().Be(default);
    }

    [Fact]
    public void TimeOnlyConverter_Write_FormatsCorrectly()
    {
        // Arrange
        var time = new TimeOnly(14, 30);
        var converter = JsonSerializerOptionsProvider.Default.Converters
            .OfType<TimeOnlyConverter>()
            .First();

        // Act - Test the converter directly
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);
        converter.Write(writer, time, JsonSerializerOptionsProvider.Default);
        writer.Flush();
        var json = Encoding.UTF8.GetString(stream.ToArray());

        // Assert
        json.Should().Be("\"14:30\"");
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("\"1\"", true)]
    [InlineData("\"0\"", false)]
    [InlineData("\"true\"", true)]
    [InlineData("\"True\"", true)]
    [InlineData("\"false\"", false)]
    [InlineData("1", true)]
    [InlineData("0", false)]
    public void BooleanStringConverter_Read_ParsesVariousFormats(string json, bool expected)
    {
        // Arrange
        var converter = JsonSerializerOptionsProvider.Default.Converters
            .OfType<BooleanStringConverter>()
            .First();

        // Act - Test the converter directly
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json));
        reader.Read();
        var result = converter.Read(ref reader, typeof(bool), JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void BooleanStringConverter_Write_WritesStandardBoolean()
    {
        // Arrange
        var value = true;
        var converter = JsonSerializerOptionsProvider.Default.Converters
            .OfType<BooleanStringConverter>()
            .First();

        // Act - Test the converter directly
        using var stream = new MemoryStream();
        using var writer = new Utf8JsonWriter(stream);
        converter.Write(writer, value, JsonSerializerOptionsProvider.Default);
        writer.Flush();
        var json = Encoding.UTF8.GetString(stream.ToArray());

        // Assert
        json.Should().Be("true");
    }

    [Fact]
    public void BooleanStringConverter_Read_WithInvalidString_ReturnsFalse()
    {
        // Arrange
        var jsonBytes = Encoding.UTF8.GetBytes("\"invalid\"");
        var converter = JsonSerializerOptionsProvider.Default.Converters
            .OfType<BooleanStringConverter>()
            .First();

        // Act - Test the converter directly
        var reader = new Utf8JsonReader(jsonBytes);
        reader.Read();
        var result = converter.Read(ref reader, typeof(bool), JsonSerializerOptionsProvider.Default);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Converters_ContainAllRequiredTypes()
    {
        // Act
        var options = JsonSerializerOptionsProvider.Default;

        // Assert - Verify all custom converters are present
        options.Converters.Should().Contain(c => c.GetType() == typeof(DateTimeConverter));
        options.Converters.Should().Contain(c => c.GetType() == typeof(DateOnlyConverter));
        options.Converters.Should().Contain(c => c.GetType() == typeof(TimeOnlyConverter));
        options.Converters.Should().Contain(c => c.GetType() == typeof(BooleanStringConverter));
    }
}
