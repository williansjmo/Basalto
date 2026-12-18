using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class TickGeneratorTests
{
    private const double Hour = 3_600_000.0;
    private const double Day = 86_400_000.0;

    [Theory]
    [InlineData(100.0, 5, 20.0)]
    [InlineData(10.0, 1, 10.0)]
    [InlineData(1.0, 3, 0.5)]
    [InlineData(3.0, 2, 2.0)]
    [InlineData(11.0, 2, 10.0)]
    [InlineData(0.3, 3, 0.1)]
    [InlineData(0.6, 3, 0.2)]
    [InlineData(0.001, 1, 0.001)]
    [InlineData(0.0009, 1, 0.001)]
    [InlineData(1000.0, 1, 1000.0)]
    [InlineData(15.0, 1, 20.0)]
    [InlineData(50.0, 1, 50.0)]
    [InlineData(51.0, 1, 100.0)]
    [InlineData(1.5, 1, 2.0)]
    [InlineData(0.7, 2, 0.5)]
    public void NiceStep_UsesOneTwoFiveSequence(double range, int targetTickCount, double expected)
    {
        double step = TickGenerator.NiceStep(range, targetTickCount);

        Assert.Equal(expected, step, 12);
    }

    [Theory]
    [InlineData(0.0, 5, "range")]
    [InlineData(-1.0, 5, "range")]
    [InlineData(double.NaN, 5, "range")]
    [InlineData(double.PositiveInfinity, 5, "range")]
    [InlineData(double.Epsilon, 10_000, "range")]
    [InlineData(10.0, 0, "targetTickCount")]
    [InlineData(10.0, -1, "targetTickCount")]
    [InlineData(10.0, 10_001, "targetTickCount")]
    public void NiceStep_InvalidArguments_Throw(double range, int targetTickCount, string paramName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => TickGenerator.NiceStep(range, targetTickCount));

        Assert.Equal(paramName, exception.ParamName);
    }

    [Fact]
    public void Generate_ZeroToHundred_ReturnsNiceTicks()
    {
        IReadOnlyList<double> ticks = TickGenerator.Generate(0, 100, 5);

        Assert.Equal([0.0, 20.0, 40.0, 60.0, 80.0, 100.0], ticks);
    }

    [Fact]
    public void Generate_ExtendsDomainToOuterNiceBounds()
    {
        IReadOnlyList<double> ticks = TickGenerator.Generate(3, 97, 5);

        Assert.Equal([0.0, 20.0, 40.0, 60.0, 80.0, 100.0], ticks);
    }

    [Fact]
    public void Generate_NegativeAndCrossingZeroDomains_ReturnAscendingTicks()
    {
        Assert.Equal(
            [-100.0, -80.0, -60.0, -40.0, -20.0],
            TickGenerator.Generate(-100, -20, 4));
        Assert.Equal(
            [-20.0, -10.0, 0.0, 10.0, 20.0, 30.0, 40.0],
            TickGenerator.Generate(-12, 37, 5));
        Assert.Equal(
            [-100.0, -50.0, 0.0, 50.0, 100.0],
            TickGenerator.Generate(80, -80, 4));
    }

    [Fact]
    public void Generate_DescendingDomain_MatchesAscendingDomain()
    {
        Assert.Equal(
            TickGenerator.Generate(3, 97, 5),
            TickGenerator.Generate(97, 3, 5));
    }

    [Fact]
    public void Generate_FractionalDomain_ProducesPreciseSteps()
    {
        IReadOnlyList<double> ticks = TickGenerator.Generate(1.21, 1.29, 5);

        AssertTicks([1.2, 1.22, 1.24, 1.26, 1.28, 1.3], ticks);
        AssertTicks(
            [0.0, 0.2, 0.4, 0.6, 0.8, 1.0],
            TickGenerator.Generate(0, 1, 5));
    }

    [Fact]
    public void Generate_TinyStepsAboveOne_MicroAreNotCollapsed()
    {
        IReadOnlyList<double> ticks = TickGenerator.Generate(1e-6, 1e-6 + 1e-12, 5);

        Assert.InRange(ticks.Count, 2, 7);
        for (int i = 1; i < ticks.Count; i++)
        {
            Assert.True(ticks[i] > ticks[i - 1]);
        }
    }

    [Fact]
    public void Generate_EqualDomain_ReturnsSingleTick()
    {
        Assert.Equal([42.0], TickGenerator.Generate(42, 42, 5));
        Assert.Equal([0.0], TickGenerator.Generate(0, 0, 1));
    }

    [Fact]
    public void Generate_AlwaysCoversDomainAndRespectsTickBound()
    {
        (double Min, double Max, int Target)[] cases =
        [
            (0, 1, 1),
            (0, 1, 2),
            (3, 97, 5),
            (-12, 37, 5),
            (1234.5, 9876.5, 7),
            (-0.005, 0.005, 3),
            (100, 101, 10),
            (-999.9, -0.1, 4),
        ];

        foreach ((double min, double max, int target) in cases)
        {
            IReadOnlyList<double> ticks = TickGenerator.Generate(min, max, target);
            double step = TickGenerator.NiceStep(max - min, target);

            Assert.InRange(ticks.Count, 2, target + 2);
            Assert.True(ticks[0] <= min + 1e-9);
            Assert.True(ticks[^1] >= max - 1e-9);
            Assert.Equal(ticks[0], Math.Round(ticks[0] / step) * step, 9);
            for (int i = 1; i < ticks.Count; i++)
            {
                Assert.True(ticks[i] > ticks[i - 1]);
                Assert.Equal(step, ticks[i] - ticks[i - 1], 9);
            }
        }
    }

    [Fact]
    public void Generate_InvalidArguments_Throw()
    {
        Assert.Equal(
            "domainMin",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.Generate(double.NaN, 1, 5)).ParamName);
        Assert.Equal(
            "domainMax",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.Generate(0, double.PositiveInfinity, 5)).ParamName);
        Assert.Equal(
            "targetTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.Generate(0, 1, 0)).ParamName);
        Assert.Equal(
            "targetTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.Generate(0, 1, 10_001)).ParamName);
        Assert.Equal(
            "domainMin",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.Generate(double.NaN, double.NaN, 5)).ParamName);
        Assert.Equal(
            "domainMax",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => TickGenerator.Generate(-double.MaxValue, double.MaxValue, 5)).ParamName);
    }

    [Fact]
    public void GenerateTime_FixedIntervals_AlignToEpochBoundaries()
    {
        AssertTicks(
            [0, 200, 400, 600, 800, 1000],
            TickGenerator.GenerateTime(0, 1000, 5));
        AssertTicks(
            [0, 120_000, 240_000, 360_000, 480_000, 600_000],
            TickGenerator.GenerateTime(0, 600_000, 5));
        AssertTicks(
            [-Hour, -Hour / 2, 0, Hour / 2, Hour],
            TickGenerator.GenerateTime(-Hour, Hour, 4));
        AssertTicks(
            [0, 6 * Hour, 12 * Hour, 18 * Hour, 24 * Hour],
            TickGenerator.GenerateTime(0, Day, 5));
    }

    [Fact]
    public void GenerateTime_CoversDomainWithOuterFixedTicks()
    {
        IReadOnlyList<double> ticks = TickGenerator.GenerateTime(10 * 60_000, 70 * 60_000, 4);

        AssertTicks(
            [0, 900_000, 1_800_000, 2_700_000, 3_600_000, 4_500_000],
            ticks);
    }

    [Fact]
    public void GenerateTime_LongRange_UsesDaySteps()
    {
        IReadOnlyList<double> ticks = TickGenerator.GenerateTime(0, 30 * Day, 4);

        AssertTicks([0, 14 * Day, 28 * Day, 42 * Day], ticks);
    }

    [Fact]
    public void GenerateTime_CalendarMonths_AlignToMonthStarts()
    {
        DateTimeOffset start = new(2026, 1, 15, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset end = new(2026, 4, 10, 0, 0, 0, TimeSpan.Zero);

        IReadOnlyList<DateTimeOffset> ticks = TickGenerator.GenerateTime(start, end, 3);

        Assert.Equal(
            [
                new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 5, 1, 0, 0, 0, TimeSpan.Zero),
            ],
            ticks);
        Assert.All(ticks, tick => Assert.Equal(TimeSpan.Zero, tick.Offset));
    }

    [Fact]
    public void GenerateTime_CalendarQuartersAndHalfYears_AlignTo1970()
    {
        DateTimeOffset quarterStart = new(2026, 1, 15, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset quarterEnd = new(2026, 8, 1, 0, 0, 0, TimeSpan.Zero);

        Assert.Equal(
            [
                new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
            ],
            TickGenerator.GenerateTime(quarterStart, quarterEnd, 3));

        Assert.Equal(
            [
                new DateTimeOffset(2021, 1, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2021, 7, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2022, 1, 1, 0, 0, 0, TimeSpan.Zero),
            ],
            TickGenerator.GenerateTime(
                new DateTimeOffset(2021, 1, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2022, 1, 1, 0, 0, 0, TimeSpan.Zero),
                2));
    }

    [Fact]
    public void GenerateTime_MultiYearRange_UsesNiceYearSteps()
    {
        DateTimeOffset start = new(2020, 1, 1, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset end = new(2029, 12, 31, 0, 0, 0, TimeSpan.Zero);

        Assert.Equal(
            [
                new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2030, 1, 1, 0, 0, 0, TimeSpan.Zero),
            ],
            TickGenerator.GenerateTime(start, end, 2));
    }

    [Fact]
    public void GenerateTime_PreEpochCalendarMonths_UseFloorDivision()
    {
        DateTimeOffset start = new(1969, 12, 15, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset end = new(1970, 1, 10, 0, 0, 0, TimeSpan.Zero);

        Assert.Equal(
            [
                new DateTimeOffset(1969, 12, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(1970, 2, 1, 0, 0, 0, TimeSpan.Zero),
            ],
            TickGenerator.GenerateTime(start, end, 1));
    }

    [Fact]
    public void GenerateTime_DateTimeOffsetOverload_NormalizesOffsetsAndOrder()
    {
        DateTimeOffset start = new(2026, 1, 1, 1, 0, 0, TimeSpan.FromHours(2));
        DateTimeOffset end = new(2026, 1, 1, 3, 0, 0, TimeSpan.FromHours(2));
        DateTimeOffset[] expected =
        [
            new DateTimeOffset(2025, 12, 31, 23, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2025, 12, 31, 23, 30, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 1, 1, 0, 30, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 1, 1, 1, 0, 0, TimeSpan.Zero),
        ];

        IReadOnlyList<DateTimeOffset> ticks = TickGenerator.GenerateTime(start, end, 4);
        IReadOnlyList<DateTimeOffset> reversed = TickGenerator.GenerateTime(end, start, 4);

        Assert.Equal(expected, ticks);
        Assert.Equal(expected, reversed);
        Assert.All(ticks, tick => Assert.Equal(TimeSpan.Zero, tick.Offset));
        Assert.All(reversed, tick => Assert.Equal(TimeSpan.Zero, tick.Offset));
    }

    [Fact]
    public void GenerateTime_DateTimeOffsetEqual_ReturnsSingleUtcTick()
    {
        DateTimeOffset value = new(2026, 5, 1, 10, 0, 0, TimeSpan.FromHours(-4));

        IReadOnlyList<DateTimeOffset> ticks = TickGenerator.GenerateTime(value, value, 5);

        Assert.Single(ticks);
        Assert.Equal(value, ticks[0]);
        Assert.Equal(TimeSpan.Zero, ticks[0].Offset);
        Assert.Equal(14, ticks[0].Hour);
    }

    [Fact]
    public void GenerateTime_NumericEqual_ReturnsSingleTick()
    {
        Assert.Equal([1234.5], TickGenerator.GenerateTime(1234.5, 1234.5, 5));
    }

    [Fact]
    public void GenerateTime_InvalidArguments_Throw()
    {
        Assert.Equal(
            "domainMinUnixMilliseconds",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.GenerateTime(double.NaN, 1, 5)).ParamName);
        Assert.Equal(
            "domainMaxUnixMilliseconds",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.GenerateTime(0, double.PositiveInfinity, 5)).ParamName);
        Assert.Equal(
            "targetTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.GenerateTime(0, 1000, 0)).ParamName);
        Assert.Equal(
            "targetTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(() => TickGenerator.GenerateTime(0, 1000, 10_001)).ParamName);
        Assert.Equal(
            "domainMinUnixMilliseconds",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => TickGenerator.GenerateTime(-62_135_596_800_001.0, 0, 5)).ParamName);
        Assert.Equal(
            "domainMaxUnixMilliseconds",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => TickGenerator.GenerateTime(0, 253_402_300_800_000.0, 5)).ParamName);
        Assert.Equal(
            "targetTickCount",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => TickGenerator.GenerateTime(DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch, 0)).ParamName);
    }

    [Fact]
    public void GenerateTime_SubSecondAndSubMillisecondDomains_AreCovered()
    {
        AssertTicks([0, 20, 40, 60, 80, 100], TickGenerator.GenerateTime(0, 100, 5));
        AssertTicks([0, 1], TickGenerator.GenerateTime(0, 0.25, 5));
    }

    private static void AssertTicks(double[] expected, IReadOnlyList<double> actual)
    {
        Assert.Equal(expected.Length, actual.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], actual[i], 9);
        }
    }
}
