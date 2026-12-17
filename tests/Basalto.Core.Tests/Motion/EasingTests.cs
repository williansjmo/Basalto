using Basalto.Core.Motion;

namespace Basalto.Core.Tests.Motion;

public sealed class EasingTests
{
    [Fact]
    public void Linear_IsDefaultAndEvaluatesIdentityWithClamping()
    {
        Easing easing = default;

        Assert.Equal(EasingKind.Linear, easing.Kind);
        Assert.Equal(easing, Easing.Linear);
        Assert.Equal(0.0, easing.Evaluate(0));
        Assert.Equal(0.25, easing.Evaluate(0.25));
        Assert.Equal(0.5, easing.Evaluate(0.5));
        Assert.Equal(1.0, easing.Evaluate(1));
        Assert.Equal(0.0, easing.Evaluate(-2));
        Assert.Equal(1.0, easing.Evaluate(2));
    }

    [Fact]
    public void Evaluate_NaNAndInfiniteProgress_AreHandled()
    {
        Easing easing = Easing.Standard;

        Assert.Throws<ArgumentOutOfRangeException>(() => easing.Evaluate(double.NaN));
        Assert.Equal(0.0, easing.Evaluate(double.NegativeInfinity));
        Assert.Equal(1.0, easing.Evaluate(double.PositiveInfinity));
    }

    [Fact]
    public void Presets_MatchGeneratedTokenCurves()
    {
        Assert.Equal(Easing.CubicBezier(0.2, 0, 0, 1), Easing.Standard);
        Assert.Equal(Easing.CubicBezier(0, 0, 0, 1), Easing.Decelerate);
        Assert.Equal(Easing.CubicBezier(0.3, 0, 1, 1), Easing.Accelerate);
        Assert.Equal(Easing.CubicBezier(0.2, 0, 0, 1), Easing.Emphasized);
        Assert.Equal(Easing.Standard, Easing.Emphasized);
        Assert.NotEqual(Easing.Standard, Easing.Decelerate);
        Assert.Equal(EasingKind.CubicBezier, Easing.Standard.Kind);
        Assert.Equal(0.2, Easing.Standard.X1);
        Assert.Equal(0.0, Easing.Standard.Y1);
        Assert.Equal(0.0, Easing.Standard.X2);
        Assert.Equal(1.0, Easing.Standard.Y2);
    }

    [Fact]
    public void CubicBezier_MatchesCssEaseReferenceValue()
    {
        Easing ease = Easing.CubicBezier(0.25, 0.1, 0.25, 1);

        Assert.Equal(0.8024, ease.Evaluate(0.5), 3);
        Assert.Equal(0.0, ease.Evaluate(0));
        Assert.Equal(1.0, ease.Evaluate(1));
    }

    [Fact]
    public void CubicBezier_LinearControlPoints_AreApproximatelyIdentity()
    {
        Easing curve = Easing.CubicBezier(0, 0, 1, 1);

        foreach (double progress in new[] { 0.1, 0.25, 0.5, 0.75, 0.9 })
        {
            Assert.Equal(progress, curve.Evaluate(progress), 6);
        }
    }

    [Fact]
    public void CubicBezier_AllowsOvershootInY()
    {
        Easing overshoot = Easing.CubicBezier(0.3, 0, 0.4, 1.5);

        Assert.True(overshoot.Evaluate(0.7) > 1.0);
        Assert.Equal(0.0, overshoot.Evaluate(0));
        Assert.Equal(1.0, overshoot.Evaluate(1));
    }

    [Fact]
    public void CubicBezier_Presets_EndAtZeroAndOne()
    {
        foreach (Easing curve in new[] { Easing.Standard, Easing.Decelerate, Easing.Accelerate, Easing.Emphasized })
        {
            Assert.Equal(0.0, curve.Evaluate(0));
            Assert.Equal(1.0, curve.Evaluate(1));
            Assert.Equal(0.0, curve.Evaluate(-1));
            Assert.Equal(1.0, curve.Evaluate(2));
        }
    }

    [Theory]
    [InlineData(-0.1, 0, 0, 0, "x1")]
    [InlineData(1.1, 0, 0, 0, "x1")]
    [InlineData(double.NaN, 0, 0, 0, "x1")]
    [InlineData(double.PositiveInfinity, 0, 0, 0, "x1")]
    [InlineData(0, double.NaN, 0, 0, "y1")]
    [InlineData(0, double.NegativeInfinity, 0, 0, "y1")]
    [InlineData(0, 0, -0.1, 0, "x2")]
    [InlineData(0, 0, 1.1, 0, "x2")]
    [InlineData(0, 0, double.NaN, 0, "x2")]
    [InlineData(0, 0, 0, double.NaN, "y2")]
    [InlineData(0, 0, 0, double.PositiveInfinity, "y2")]
    public void CubicBezier_InvalidCoordinates_Throw(double x1, double y1, double x2, double y2, string paramName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Easing.CubicBezier(x1, y1, x2, y2));

        Assert.Equal(paramName, exception.ParamName);
    }
}
