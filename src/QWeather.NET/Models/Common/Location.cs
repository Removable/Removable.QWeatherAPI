using System.Globalization;

namespace QWeather.NET.Models.Common;

/// <summary>
///     位置抽象基类
/// </summary>
public abstract record Location
{
    /// <summary>
    ///     转换为API查询字符串
    /// </summary>
    public abstract string ToQueryString();

    /// <summary>
    ///     从LocationID创建位置
    /// </summary>
    public static Location FromLocationId(string locationId) => new LocationId(locationId);

    /// <summary>
    ///     从经纬度创建位置
    /// </summary>
    public static Location FromCoordinate(double longitude, double latitude) =>
        new Coordinate(longitude, latitude);

    /// <summary>
    ///     隐式转换：字符串 -> LocationId
    /// </summary>
    public static implicit operator Location(string locationId) => new LocationId(locationId);

    /// <summary>
    ///     隐式转换：元组 -> Coordinate
    /// </summary>
    public static implicit operator Location((double Longitude, double Latitude) coordinate) =>
        new Coordinate(coordinate.Longitude, coordinate.Latitude);
}

/// <summary>
///     LocationID位置
/// </summary>
/// <param name="Id">位置ID</param>
public sealed record LocationId(string Id) : Location
{
    /// <inheritdoc />
    public override string ToQueryString()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Id);
        return Id;
    }

    /// <summary>
    ///     隐式转换：字符串 -> LocationId
    /// </summary>
    public static implicit operator LocationId(string locationId) => new(locationId);

    /// <inheritdoc />
    public override string ToString() => Id;
}

/// <summary>
///     经纬度坐标位置
/// </summary>
/// <param name="Longitude">经度</param>
/// <param name="Latitude">纬度</param>
public sealed record Coordinate(double Longitude, double Latitude) : Location
{
    /// <inheritdoc />
    public override string ToQueryString()
    {
        ValidateCoordinate();
        return $"{Longitude.ToString(CultureInfo.InvariantCulture)},{Latitude.ToString(CultureInfo.InvariantCulture)}";
    }

    /// <summary>
    ///     验证坐标有效性
    /// </summary>
    private void ValidateCoordinate()
    {
        if (Longitude is < -180 or > 180)
            throw new ArgumentOutOfRangeException(nameof(Longitude), Longitude, "经度必须在-180到180之间");

        if (Latitude is < -90 or > 90)
            throw new ArgumentOutOfRangeException(nameof(Latitude), Latitude, "纬度必须在-90到90之间");
    }

    /// <summary>
    ///     隐式转换：元组 -> Coordinate
    /// </summary>
    public static implicit operator Coordinate((double Longitude, double Latitude) coordinate) =>
        new(coordinate.Longitude, coordinate.Latitude);

    /// <inheritdoc />
    public override string ToString() => $"({Longitude}, {Latitude})";
}
