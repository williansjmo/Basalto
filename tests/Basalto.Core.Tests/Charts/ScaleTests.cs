using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class ScaleTests
{
    [Fact]
    public void Linear_MapsDomainToRangeAndInverts()
    {
        Scale scale = Scale.Linear(0, 100, 0, 200);

        Assert.Equal(ScaleKind.Linear, scale.Kind);
        Assert.Equal(0.0, scale.DomainMin);
        Assert.Equal(100.0, scale.DomainMax);
        Assert.Equal(0.0, scale.RangeMin);
        Assert.Equal(200.0, scale.RangeMax);
        Assert.Empty(scale.Categories);
        Assert.Equal(0.0, scale.Padding);
        Assert.Equal(0.0, scale.BandWidth);
        Assert.Equal(0.0, scale.Map(0));
        Assert.Equal(100.0, scale.Map(50));
        Assert.Equal(200.0, scale.Map(100));
        Assert.Equal(300.0, scale.Map(150));
        Assert.Equal(-100.0, scale.Map(-50));
        Assert.Equal(0.0, scale.Invert(0));
        Assert.Equal(50.0, scale.Invert(100));
        Assert.Equal(150.0, scale.Invert(300));
    }

    [Fact]
    public void Linear_ReversedRangeAndDomain_WorkInBothDirections()
    {
        Scale reversedRange = Scale.Linear(0, 100, 200, 0);

        Assert.Equal(200.0, reversedRange.Map(0));
        Assert.Equal(150.0, reversedRange.Map(25));
        Assert.Equal(0.0, reversedRange.Map(100));
        Assert.Equal(25.0, reversedRange.Invert(150));

        Scale reversedDomain = Scale.Linear(100, 0, 0, 200);

        Assert.Equal(0.0, reversedDomain.Map(100));
        Assert.Equal(100.0, reversedDomain.Map(50));
        Assert.Equal(200.0, reversedDomain.Map(0));
        Assert.Equal(25.0, reversedDomain.Invert(150));
    }

    [Theory]
    [InlineData(double.NaN, 1, 0, 1, "domainMin")]
    [InlineData(1, double.PositiveInfinity, 0, 1, "domainMax")]
    public void Linear_NonFiniteInput_Throws(double min, double max, double rangeMin, double rangeMax, string paramName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Scale.Linear(min, max, rangeMin, rangeMax));

        Assert.Equal(paramName, exception.ParamName);
    }

    [Fact]
    public void Linear_MapAndInvert_ValidateInput()
    {
        Scale scale = Scale.Linear(0, 100, 0, 100);

        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(double.NaN)).ParamName);
        Assert.Equal(
            "position",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Invert(double.NegativeInfinity)).ParamName);
        Assert.Throws<InvalidOperationException>(() => scale.Map(DateTimeOffset.UnixEpoch));
        Assert.Throws<InvalidOperationException>(() => scale.MapBandStart(0));
        Assert.Throws<InvalidOperationException>(() => scale.MapBandCenter(0));
        Assert.Throws<InvalidOperationException>(() => scale.CategoryIndexAt(10));
    }

    [Theory]
    [InlineData(double.NaN, 1, 0, 1, "domainMin")]
    [InlineData(0, double.PositiveInfinity, 0, 1, "domainMax")]
    [InlineData(0, 0, 0, 1, "domainMax")]
    [InlineData(0, 1, double.NaN, 1, "rangeMin")]
    [InlineData(0, 1, 0, double.NegativeInfinity, "rangeMax")]
    [InlineData(0, 1, 5, 5, "rangeMax")]
    public void Linear_InvalidBounds_Throw(
        double domainMin,
        double domainMax,
        double rangeMin,
        double rangeMax,
        string paramName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => Scale.Linear(domainMin, domainMax, rangeMin, rangeMax));

        Assert.Equal(paramName, exception.ParamName);
    }

    [Fact]
    public void Time_MapsEpochMillisecondsAndTimestamps()
    {
        DateTimeOffset start = DateTimeOffset.UnixEpoch.AddHours(1);
        DateTimeOffset end = start.AddHours(1);
        Scale scale = Scale.Time(start, end, 0, 600);

        Assert.Equal(ScaleKind.Time, scale.Kind);
        Assert.Equal(start.ToUnixTimeMilliseconds(), scale.DomainMin);
        Assert.Equal(end.ToUnixTimeMilliseconds(), scale.DomainMax);
        Assert.Empty(scale.Categories);
        Assert.Equal(0.0, scale.Map(start));
        Assert.Equal(300.0, scale.Map(start.AddMinutes(30)));
        Assert.Equal(600.0, scale.Map(end));
        Assert.Equal(start.AddMinutes(15).ToUnixTimeMilliseconds(), scale.Invert(150), 6);

        DateTimeOffset mid = start.AddMinutes(30);
        Assert.Equal(300.0, scale.Map(mid.ToUnixTimeMilliseconds()));
    }

    [Fact]
    public void Time_NumericOverloadAndNegativeEpoch_Work()
    {
        Scale scale = Scale.Time(-3_600_000.0, 3_600_000.0, 0, 100);

        Assert.Equal(25.0, scale.Map(-1_800_000.0));
        Assert.Equal(75.0, scale.Map(1_800_000.0));
        Assert.Equal(-1_800_000.0, scale.Invert(25), 6);
    }

    [Fact]
    public void Time_InvalidBounds_Throw()
    {
        DateTimeOffset start = DateTimeOffset.UnixEpoch;

        Assert.Equal(
            "domainMax",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Time(start, start, 0, 1)).ParamName);
        Assert.Equal(
            "rangeMax",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Time(start, start.AddHours(1), 0, 0)).ParamName);
        Assert.Equal(
            "rangeMin",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Time(start, start.AddHours(1), double.NaN, 1)).ParamName);
        Assert.Equal(
            "domainMax",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Time(0.0, 0.0, 0, 1)).ParamName);
    }

    [Fact]
    public void Log_MapsOrdersOfMagnitudeAndInverts()
    {
        Scale scale = Scale.Log(1, 100, 0, 100);

        Assert.Equal(ScaleKind.Log, scale.Kind);
        Assert.Equal(0.0, scale.Map(1));
        Assert.Equal(25.0, scale.Map(Math.Sqrt(10)));
        Assert.Equal(50.0, scale.Map(10));
        Assert.Equal(100.0, scale.Map(100));
        Assert.Equal(-50.0, scale.Map(0.1), 10);
        Assert.Equal(10.0, scale.Invert(50), 10);
        Assert.Equal(0.1, scale.Invert(-50), 10);
        Assert.Equal(100.0, scale.Invert(100), 10);
        Assert.Equal(3.0, scale.Invert(scale.Map(3)), 10);
        Assert.Equal(0.0, scale.BandWidth);
    }

    [Fact]
    public void Log_InvalidInputs_Throw()
    {
        Scale scale = Scale.Log(1, 100, 0, 100);

        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(0)).ParamName);
        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(-1)).ParamName);
        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(double.NaN)).ParamName);

        Assert.Equal(
            "domainMin",
            Assert.Throws<ArgumentOutOfRangeException>(() => Scale.Log(0, 100, 0, 100)).ParamName);
        Assert.Equal(
            "domainMin",
            Assert.Throws<ArgumentOutOfRangeException>(() => Scale.Log(double.NaN, 100, 0, 100)).ParamName);
        Assert.Equal(
            "domainMax",
            Assert.Throws<ArgumentOutOfRangeException>(() => Scale.Log(1, 0, 0, 100)).ParamName);
        Assert.Equal(
            "domainMax",
            Assert.Throws<ArgumentOutOfRangeException>(() => Scale.Log(1, 1, 0, 100)).ParamName);
        Assert.Equal(
            "rangeMin",
            Assert.Throws<ArgumentOutOfRangeException>(() => Scale.Log(1, 100, double.PositiveInfinity, 100)).ParamName);
        Assert.Equal(
            "rangeMax",
            Assert.Throws<ArgumentOutOfRangeException>(() => Scale.Log(1, 100, 0, 0)).ParamName);
    }

    [Fact]
    public void Category_NoPadding_MapsBandsAndCenters()
    {
        Scale scale = Scale.Category(["A", "B", "C", "D"], 0, 100);

        Assert.Equal(ScaleKind.Category, scale.Kind);
        Assert.Equal(0.0, scale.DomainMin);
        Assert.Equal(4.0, scale.DomainMax);
        Assert.Equal(["A", "B", "C", "D"], scale.Categories);
        Assert.Equal(0.0, scale.Padding);
        Assert.Equal(25.0, scale.BandWidth);
        Assert.Equal(0.0, scale.MapBandStart(0));
        Assert.Equal(25.0, scale.MapBandStart(1));
        Assert.Equal(75.0, scale.MapBandStart(3));
        Assert.Equal(12.5, scale.MapBandCenter(0));
        Assert.Equal(37.5, scale.MapBandCenter(1));
        Assert.Equal(87.5, scale.MapBandCenter(3));
        Assert.Equal(12.5, scale.Map(0));
        Assert.Equal(62.5, scale.Map(2));
        Assert.Equal(87.5, scale.Map(3));

        Assert.Equal(0, scale.CategoryIndexAt(0));
        Assert.Equal(0, scale.CategoryIndexAt(12.5));
        Assert.Equal(0, scale.CategoryIndexAt(24.999));
        Assert.Equal(1, scale.CategoryIndexAt(25));
        Assert.Equal(2, scale.CategoryIndexAt(50));
        Assert.Equal(3, scale.CategoryIndexAt(99.9));
        Assert.Equal(3, scale.CategoryIndexAt(100));
        Assert.Equal(-1, scale.CategoryIndexAt(-0.1));
        Assert.Equal(-1, scale.CategoryIndexAt(100.1));
        Assert.Equal(-1, scale.CategoryIndexAt(double.NaN));
        Assert.Equal(-1, scale.CategoryIndexAt(double.PositiveInfinity));
    }

    [Fact]
    public void Category_WithPadding_LeavesGapsBetweenBands()
    {
        Scale scale = Scale.Category(["A", "B", "C", "D"], 0, 100, 0.2);

        Assert.Equal(0.2, scale.Padding);
        Assert.Equal(20.0, scale.BandWidth);
        Assert.Equal(2.5, scale.MapBandStart(0));
        Assert.Equal(27.5, scale.MapBandStart(1));
        Assert.Equal(12.5, scale.MapBandCenter(0));
        Assert.Equal(37.5, scale.MapBandCenter(1));
        Assert.Equal(12.5, scale.Map(0));

        Assert.Equal(0, scale.CategoryIndexAt(2.5));
        Assert.Equal(0, scale.CategoryIndexAt(22.5));
        Assert.Equal(-1, scale.CategoryIndexAt(23));
        Assert.Equal(-1, scale.CategoryIndexAt(24.9));
        Assert.Equal(1, scale.CategoryIndexAt(27.5));
        Assert.Equal(1, scale.CategoryIndexAt(47.5));
        Assert.Equal(-1, scale.CategoryIndexAt(48));
        Assert.Equal(2, scale.CategoryIndexAt(52.5));
        Assert.Equal(2, scale.CategoryIndexAt(72.5));
        Assert.Equal(-1, scale.CategoryIndexAt(75));
        Assert.Equal(3, scale.CategoryIndexAt(77.5));
        Assert.Equal(3, scale.CategoryIndexAt(97.5));
    }

    [Fact]
    public void Category_PaddingOne_IsInvalid()
    {
        Assert.Equal(
            "padding",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Category(["A"], 0, 100, 1)).ParamName);
    }

    [Fact]
    public void Category_ReversedRangeWithoutPadding_SharedBoundariesFollowIndexOrder()
    {
        Scale scale = Scale.Category(["A", "B", "C", "D"], 100, 0);

        Assert.Equal(0, scale.CategoryIndexAt(100));
        Assert.Equal(1, scale.CategoryIndexAt(75));
        Assert.Equal(2, scale.CategoryIndexAt(50));
        Assert.Equal(3, scale.CategoryIndexAt(25));
        Assert.Equal(3, scale.CategoryIndexAt(0));
        Assert.Equal(-1, scale.CategoryIndexAt(-0.1));
        Assert.Equal(-1, scale.CategoryIndexAt(100.1));
    }

    [Fact]
    public void Category_ReversedRange_KeepsBandGeometryAndLookup()
    {
        Scale scale = Scale.Category(["A", "B", "C", "D"], 100, 0, 0.2);

        Assert.Equal(20.0, scale.BandWidth);
        Assert.Equal(97.5, scale.MapBandStart(0));
        Assert.Equal(72.5, scale.MapBandStart(1));
        Assert.Equal(87.5, scale.MapBandCenter(0));
        Assert.Equal(62.5, scale.MapBandCenter(1));
        Assert.Equal(12.5, scale.MapBandCenter(3));
        Assert.Equal(87.5, scale.Map(0));
        Assert.Equal(12.5, scale.Map(3));

        Assert.Equal(0, scale.CategoryIndexAt(97.5));
        Assert.Equal(0, scale.CategoryIndexAt(77.5));
        Assert.Equal(-1, scale.CategoryIndexAt(77.4));
        Assert.Equal(1, scale.CategoryIndexAt(72.5));
        Assert.Equal(1, scale.CategoryIndexAt(52.5));
        Assert.Equal(-1, scale.CategoryIndexAt(50));
        Assert.Equal(2, scale.CategoryIndexAt(47.5));
        Assert.Equal(3, scale.CategoryIndexAt(22.5));
        Assert.Equal(3, scale.CategoryIndexAt(2.5));
        Assert.Equal(-1, scale.CategoryIndexAt(2.4));
        Assert.Equal(-1, scale.CategoryIndexAt(99));
    }

    [Fact]
    public void Category_InvalidIndexes_Throw()
    {
        Scale scale = Scale.Category(["A", "B"], 0, 100);

        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(0.5)).ParamName);
        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(-1)).ParamName);
        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(2)).ParamName);
        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(double.NaN)).ParamName);
        Assert.Equal(
            "index",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.MapBandStart(-1)).ParamName);
        Assert.Equal(
            "index",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.MapBandStart(2)).ParamName);
        Assert.Equal(
            "index",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.MapBandCenter(2)).ParamName);
        Assert.Throws<InvalidOperationException>(() => scale.Invert(50));
    }

    [Fact]
    public void Category_EmptyCategories_AreAllowedButCannotMap()
    {
        Scale scale = Scale.Category(Array.Empty<string>(), 0, 100);

        Assert.Empty(scale.Categories);
        Assert.Equal(0.0, scale.DomainMax);
        Assert.Equal(0.0, scale.BandWidth);
        Assert.Equal(-1, scale.CategoryIndexAt(50));
        Assert.Equal(
            "value",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.Map(0)).ParamName);
        Assert.Equal(
            "index",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.MapBandStart(0)).ParamName);
        Assert.Equal(
            "index",
            Assert.Throws<ArgumentOutOfRangeException>(() => scale.MapBandCenter(0)).ParamName);
    }

    [Fact]
    public void Category_SnapshotsLabels()
    {
        List<string> labels = ["A", "B"];
        Scale scale = Scale.Category(labels, 0, 100);

        labels[0] = "Changed";
        labels.Add("C");

        Assert.Equal(["A", "B"], scale.Categories);
        Assert.Throws<NotSupportedException>(() => ((IList<string>)scale.Categories)[0] = "X");
    }

    [Fact]
    public void Category_InvalidArguments_Throw()
    {
        Assert.Equal(
            "categories",
            Assert.Throws<ArgumentNullException>(() => Scale.Category(null!, 0, 100)).ParamName);
        Assert.Equal(
            "categories",
            Assert.Throws<ArgumentException>(() => Scale.Category(["A", null!], 0, 100)).ParamName);
        Assert.Equal(
            "categories",
            Assert.Throws<ArgumentException>(() => Scale.Category(["A", " "], 0, 100)).ParamName);
        Assert.Equal(
            "rangeMin",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Category(["A"], double.NaN, 100)).ParamName);
        Assert.Equal(
            "rangeMax",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Category(["A"], 0, double.NegativeInfinity)).ParamName);
        Assert.Equal(
            "rangeMax",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Category(["A"], 10, 10)).ParamName);
        Assert.Equal(
            "padding",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Category(["A"], 0, 100, -0.1)).ParamName);
        Assert.Equal(
            "padding",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => Scale.Category(["A"], 0, 100, double.NaN)).ParamName);
    }
}
