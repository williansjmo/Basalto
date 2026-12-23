using Basalto.Core.Motion;

namespace Basalto.Core.Tests.Motion;

public sealed class AnimationSpecTests
{
    [Fact]
    public void Default_IsInstantLinearAnimation()
    {
        AnimationSpec spec = default;

        Assert.Equal(TimeSpan.Zero, spec.Duration);
        Assert.Equal(TimeSpan.Zero, spec.Delay);
        Assert.Equal(Easing.Linear, spec.Easing);
        Assert.Equal(TimeSpan.Zero, spec.TotalDuration);
        Assert.Equal(1.0, spec.NormalizedProgress(TimeSpan.Zero));
        Assert.Equal(1.0, spec.Evaluate(TimeSpan.Zero));
        Assert.Equal(spec, AnimationSpec.Instant);
    }

    [Fact]
    public void Presets_MatchMotionDurationTokens()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(120), AnimationSpec.Fast.Duration);
        Assert.Equal(Easing.Standard, AnimationSpec.Fast.Easing);
        Assert.Equal(TimeSpan.FromMilliseconds(180), AnimationSpec.Normal.Duration);
        Assert.Equal(Easing.Standard, AnimationSpec.Normal.Easing);
        Assert.Equal(TimeSpan.FromMilliseconds(260), AnimationSpec.Slow.Duration);
        Assert.Equal(Easing.Standard, AnimationSpec.Slow.Easing);
        Assert.Equal(TimeSpan.FromMilliseconds(360), AnimationSpec.Emphasized.Duration);
        Assert.Equal(Easing.Emphasized, AnimationSpec.Emphasized.Easing);
        Assert.Equal(TimeSpan.Zero, AnimationSpec.Instant.Duration);
        Assert.Equal(TimeSpan.Zero, AnimationSpec.Fast.Delay);
    }

    [Fact]
    public void Constructor_NegativeTimes_Throw()
    {
        Assert.Equal(
            "duration",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new AnimationSpec(TimeSpan.FromMilliseconds(-1))).ParamName);
        Assert.Equal(
            "delay",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new AnimationSpec(TimeSpan.FromMilliseconds(10), delay: TimeSpan.FromMilliseconds(-1))).ParamName);
    }

    [Fact]
    public void NormalizedProgress_HonorsDelayDurationAndClamping()
    {
        var spec = new AnimationSpec(
            TimeSpan.FromMilliseconds(100),
            Easing.Linear,
            TimeSpan.FromMilliseconds(50));

        Assert.Equal(TimeSpan.FromMilliseconds(150), spec.TotalDuration);
        Assert.Equal(0.0, spec.NormalizedProgress(TimeSpan.FromMilliseconds(-10)));
        Assert.Equal(0.0, spec.NormalizedProgress(TimeSpan.Zero));
        Assert.Equal(0.0, spec.NormalizedProgress(TimeSpan.FromMilliseconds(49)));
        Assert.Equal(0.0, spec.NormalizedProgress(TimeSpan.FromMilliseconds(50)));
        Assert.Equal(0.5, spec.NormalizedProgress(TimeSpan.FromMilliseconds(100)));
        Assert.Equal(1.0, spec.NormalizedProgress(TimeSpan.FromMilliseconds(150)));
        Assert.Equal(1.0, spec.NormalizedProgress(TimeSpan.FromSeconds(10)));
        Assert.Equal(0.5, spec.Evaluate(TimeSpan.FromMilliseconds(100)));
    }

    [Fact]
    public void ZeroDuration_WithDelay_JumpsToEndAfterDelay()
    {
        var spec = new AnimationSpec(TimeSpan.Zero, Easing.Standard, TimeSpan.FromMilliseconds(20));

        Assert.Equal(0.0, spec.NormalizedProgress(TimeSpan.FromMilliseconds(19)));
        Assert.Equal(1.0, spec.NormalizedProgress(TimeSpan.FromMilliseconds(20)));
        Assert.Equal(1.0, spec.Evaluate(TimeSpan.FromMilliseconds(20)));
    }

    [Fact]
    public void Evaluate_AppliesEasing()
    {
        var linear = new AnimationSpec(TimeSpan.FromMilliseconds(100));
        var eased = new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Standard);

        Assert.Equal(0.5, linear.Evaluate(TimeSpan.FromMilliseconds(50)));
        Assert.Equal(Easing.Standard.Evaluate(0.5), eased.Evaluate(TimeSpan.FromMilliseconds(50)));
        Assert.True(eased.Evaluate(TimeSpan.FromMilliseconds(50)) > 0.5);
    }

    [Fact]
    public void For_FullKeepsSpecificationAndReducedReturnsInstant()
    {
        AnimationSpec spec = AnimationSpec.Emphasized;

        Assert.Equal(spec, spec.For(MotionPreference.Full));
        Assert.Equal(AnimationSpec.Instant, spec.For(MotionPreference.Reduced));
        Assert.Equal(1.0, spec.For(MotionPreference.Reduced).Evaluate(TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => spec.For((MotionPreference)99));
    }

    [Fact]
    public void Interpolate_UsesEasedProgressAndValidatesBounds()
    {
        var spec = new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Linear);

        Assert.Equal(10.0, spec.Interpolate(10, 20, TimeSpan.Zero));
        Assert.Equal(15.0, spec.Interpolate(10, 20, TimeSpan.FromMilliseconds(50)));
        Assert.Equal(20.0, spec.Interpolate(10, 20, TimeSpan.FromMilliseconds(100)));
        Assert.Equal(15.0, spec.Interpolate(20, 10, TimeSpan.FromMilliseconds(50)));

        Assert.Equal(
            "from",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => spec.Interpolate(double.NaN, 1, TimeSpan.Zero)).ParamName);
        Assert.Equal(
            "to",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => spec.Interpolate(0, double.PositiveInfinity, TimeSpan.Zero)).ParamName);
    }

    [Fact]
    public void RecordEquality_UsesAllComponents()
    {
        var first = new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Standard, TimeSpan.FromMilliseconds(10));
        var second = new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Standard, TimeSpan.FromMilliseconds(10));
        var differentDuration = new AnimationSpec(TimeSpan.FromMilliseconds(101), Easing.Standard, TimeSpan.FromMilliseconds(10));
        var differentEasing = new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Linear, TimeSpan.FromMilliseconds(10));
        var differentDelay = new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Standard, TimeSpan.Zero);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, differentDuration);
        Assert.NotEqual(first, differentEasing);
        Assert.NotEqual(first, differentDelay);
    }
}
