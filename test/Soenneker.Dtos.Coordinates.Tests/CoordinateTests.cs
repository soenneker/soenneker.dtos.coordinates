using Soenneker.Tests.Unit;

namespace Soenneker.Dtos.Coordinates.Tests;

public sealed class CoordinateTests : UnitTest
{
    [Test]
    [Arguments("F3")]
    [Arguments("F150")]
    public async System.Threading.Tasks.Task FormattingPreservesCultureAndPrecision(string format)
    {
        var culture = System.Globalization.CultureInfo.GetCultureInfo("fr-FR");
        var point = new Coordinate(45.25, -75.5);
        string expected = point.Latitude.ToString(format, culture) + ", " + point.Longitude.ToString(format, culture);
        await Assert.That(point.ToString(format, culture)).IsEqualTo(expected);
    }
}
