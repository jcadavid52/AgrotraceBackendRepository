using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Exceptions;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class LocationTests
{
    [Fact]
    public void Create_KeepsCoordinatesAltitudeAndDescription()
    {
        var location = Location.Create(4.6, -74.1, "Vereda Chapinero", 2600);

        location.Latitude.ShouldBe(4.6);
        location.Longitude.ShouldBe(-74.1);
        location.Altitude.ShouldBe(2600d);
        location.Description.ShouldBe("Vereda Chapinero");
    }

    [Fact]
    public void Create_WithoutAltitude_LeavesAltitudeEmpty()
    {
        var location = Location.Create(4.6, -74.1, "Vereda Chapinero");

        location.Altitude.ShouldBeNull();
    }

    [Theory]
    [InlineData(91)]
    [InlineData(-91)]
    [InlineData(double.NaN)]
    public void Create_WithInvalidLatitude_ThrowsBusinessRuleException(double latitude)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Location.Create(latitude, -74.1, "Vereda Chapinero"));

        exception.Code.ShouldBe("LATITUDE_FAILED");
    }

    [Theory]
    [InlineData(181)]
    [InlineData(-181)]
    [InlineData(double.PositiveInfinity)]
    public void Create_WithInvalidLongitude_ThrowsBusinessRuleException(double longitude)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Location.Create(4.6, longitude, "Vereda Chapinero"));

        exception.Code.ShouldBe("LONGITUDE_FAILED");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankDescription_ThrowsBusinessRuleException(string description)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Location.Create(4.6, -74.1, description));

        exception.Code.ShouldBe("DESCRIPTION_FAILED");
    }
}
