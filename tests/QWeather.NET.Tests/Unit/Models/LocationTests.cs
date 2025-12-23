using FluentAssertions;
using QWeather.NET.Models.Common;
using Xunit;

namespace QWeather.NET.Tests.Unit.Models;

public class LocationTests
{
    [Fact]
    public void LocationId_ToQueryString_ShouldReturnId()
    {
        // Arrange
        var location = new LocationId("101010100");

        // Act
        var result = location.ToQueryString();

        // Assert
        result.Should().Be("101010100");
    }

    [Fact]
    public void LocationId_WithEmptyId_ShouldThrowException()
    {
        // Arrange
        var location = new LocationId("");

        // Act
        var act = () => location.ToQueryString();

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Coordinate_ToQueryString_ShouldReturnFormattedCoordinate()
    {
        // Arrange
        var coordinate = new Coordinate(116.41, 39.92);

        // Act
        var result = coordinate.ToQueryString();

        // Assert
        result.Should().Be("116.41,39.92");
    }

    [Fact]
    public void Coordinate_WithInvalidLongitude_ShouldThrowException()
    {
        // Arrange
        var coordinate = new Coordinate(200, 39.92);

        // Act
        var act = () => coordinate.ToQueryString();

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Coordinate_WithInvalidLatitude_ShouldThrowException()
    {
        // Arrange
        var coordinate = new Coordinate(116.41, 100);

        // Act
        var act = () => coordinate.ToQueryString();

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Location_ImplicitConversionFromString_ShouldWork()
    {
        // Arrange & Act
        Location location = "101010100";

        // Assert
        location.Should().BeOfType<LocationId>();
        location.ToQueryString().Should().Be("101010100");
    }

    [Fact]
    public void Location_ImplicitConversionFromTuple_ShouldWork()
    {
        // Arrange & Act
        Location location = (116.41, 39.92);

        // Assert
        location.Should().BeOfType<Coordinate>();
        location.ToQueryString().Should().Be("116.41,39.92");
    }

    [Fact]
    public void Location_FromLocationId_ShouldCreateLocationId()
    {
        // Act
        var location = Location.FromLocationId("101010100");

        // Assert
        location.Should().BeOfType<LocationId>();
    }

    [Fact]
    public void Location_FromCoordinate_ShouldCreateCoordinate()
    {
        // Act
        var location = Location.FromCoordinate(116.41, 39.92);

        // Assert
        location.Should().BeOfType<Coordinate>();
    }
}
