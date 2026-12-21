using Basalto.Core.Motion;

namespace Basalto.Core.Tests.Motion;

public sealed class SpringSpecTests
{
    [Fact]
    public void DefaultConstructor_MatchesGeneratedSpringTokens()
    {
        var spring = new SpringSpec();

        Assert.Equal(420.0, spring.Stiffness);
        Assert.Equal(30.0, spring.Damping);
        Assert.Equal(1.0, spring.Mass);
        Assert.Equal(Math.Sqrt(420.0), spring.NaturalFrequency, 10);
        Assert.Equal(30.0 / (2.0 * Math.Sqrt(420.0)), spring.DampingRatio, 10);
        Assert.True(spring.DampingRatio is > 0 and < 1);
    }

    [Theory]
    [InlineData(0, 1, 1, "stiffness")]
    [InlineData(-1, 1, 1, "stiffness")]
    [InlineData(double.NaN, 1, 1, "stiffness")]
    [InlineData(double.PositiveInfinity, 1, 1, "stiffness")]
    [InlineData(1, -1, 1, "damping")]
    [InlineData(1, double.NaN, 1, "damping")]
    [InlineData(1, double.PositiveInfinity, 1, "damping")]
    [InlineData(1, 1, 0, "mass")]
    [InlineData(1, 1, -1, "mass")]
    [InlineData(1, 1, double.NaN, "mass")]
    [InlineData(1, 1, double.PositiveInfinity, "mass")]
    public void Constructor_InvalidParameters_Throw(double stiffness, double damping, double mass, string paramName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new SpringSpec(stiffness, damping, mass));

        Assert.Equal(paramName, exception.ParamName);
    }

    [Fact]
    public void Evaluate_DefaultStruct_Throws()
    {
        SpringSpec invalid = default;

        Assert.True(double.IsNaN(invalid.NaturalFrequency));
        Assert.True(double.IsNaN(invalid.DampingRatio));
        Assert.Throws<InvalidOperationException>(() => invalid.Evaluate(0.1));
    }

    [Theory]
    [InlineData(-0.01, 0.0, "time")]
    [InlineData(double.NaN, 0.0, "time")]
    [InlineData(double.PositiveInfinity, 0.0, "time")]
    [InlineData(0.1, double.NaN, "initialVelocity")]
    [InlineData(0.1, double.PositiveInfinity, "initialVelocity")]
    public void Evaluate_InvalidArguments_Throw(double time, double initialVelocity, string paramName)
    {
        var spring = new SpringSpec();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => spring.Evaluate(time, initialVelocity));

        Assert.Equal(paramName, exception.ParamName);
    }

    [Fact]
    public void Evaluate_DefaultSpring_StartsAtZeroOvershootsAndSettles()
    {
        var spring = new SpringSpec();

        Assert.Equal(0.0, spring.Evaluate(0));
        Assert.True(spring.Evaluate(0.2) > 1.0);
        Assert.Equal(1.0, spring.Evaluate(10.0), 9);
    }

    [Fact]
    public void Evaluate_UndampedSpring_MatchesClosedForm()
    {
        var spring = new SpringSpec(stiffness: 1, damping: 0, mass: 1);

        Assert.Equal(0.0, spring.DampingRatio, 12);
        Assert.Equal(0.5, spring.Evaluate(Math.PI / 3), 12);
        Assert.Equal(1.0, spring.Evaluate(Math.PI / 2), 12);
        Assert.Equal(2.0, spring.Evaluate(Math.PI), 12);
        Assert.Equal(0.0, spring.Evaluate(2 * Math.PI), 12);
    }

    [Fact]
    public void Evaluate_UndampedSpringWithInitialVelocity_MatchesClosedForm()
    {
        var spring = new SpringSpec(stiffness: 1, damping: 0, mass: 1);

        Assert.Equal(3.0, spring.Evaluate(Math.PI / 2, initialVelocity: 2.0), 12);
        Assert.Equal(-1.0, spring.Evaluate(Math.PI / 2, initialVelocity: -2.0), 12);
    }

    [Fact]
    public void Evaluate_CriticallyDampedSpring_MatchesClosedFormWithoutOvershoot()
    {
        var spring = new SpringSpec(stiffness: 4, damping: 4, mass: 1);
        double time = 0.5;
        double expected = 1.0 - ((1.0 + (2.0 * time)) * Math.Exp(-2.0 * time));

        Assert.Equal(1.0, spring.DampingRatio, 12);
        Assert.Equal(expected, spring.Evaluate(time), 12);
        Assert.True(spring.Evaluate(0.2) is > 0 and < 1);
        Assert.True(spring.Evaluate(5.0) is > 0 and < 1);
        Assert.Equal(1.0, spring.Evaluate(20.0), 6);
    }

    [Fact]
    public void Evaluate_OverdampedSpring_ApproachesOneWithoutOvershoot()
    {
        var spring = new SpringSpec(stiffness: 1, damping: 3, mass: 1);

        Assert.True(spring.DampingRatio > 1);
        Assert.Equal(0.0, spring.Evaluate(0));
        double atOne = spring.Evaluate(1);
        double atFive = spring.Evaluate(5);
        Assert.InRange(atOne, 0.0, 1.0);
        Assert.InRange(atFive, atOne, 1.0);
        Assert.Equal(1.0, spring.Evaluate(100.0), 6);
    }

    [Fact]
    public void Interpolate_MapsSpringPositionBetweenBounds()
    {
        var spring = new SpringSpec(stiffness: 1, damping: 0, mass: 1);

        Assert.Equal(0.0, spring.Interpolate(0, 10, 0));
        Assert.Equal(5.0, spring.Interpolate(0, 10, Math.PI / 3), 12);
        Assert.Equal(10.0, spring.Interpolate(0, 10, Math.PI / 2), 12);
        Assert.Equal(5.0, spring.Interpolate(10, 0, Math.PI / 3), 12);

        Assert.Equal(
            "from",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => spring.Interpolate(double.NaN, 1, 0.1)).ParamName);
        Assert.Equal(
            "to",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => spring.Interpolate(0, double.NegativeInfinity, 0.1)).ParamName);
        Assert.Equal(
            "time",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => spring.Interpolate(0, 1, -0.1)).ParamName);
    }

    [Fact]
    public void RecordEquality_UsesParameters()
    {
        var first = new SpringSpec(420, 30, 1);
        var second = new SpringSpec(420, 30, 1);
        var different = new SpringSpec(420, 31, 1);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, different);
    }
}
