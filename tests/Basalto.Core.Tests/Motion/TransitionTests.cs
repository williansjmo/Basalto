using Basalto.Core.Motion;

namespace Basalto.Core.Tests.Motion;

public sealed class TransitionTests
{
    [Fact]
    public void Default_IsTimedInstantTransition()
    {
        Transition transition = default;

        Assert.False(transition.IsSpring);
        Assert.Equal(AnimationSpec.Instant, transition.Animation);
        Assert.Equal(default, transition.Spring);
        Assert.Equal(1.0, transition.Evaluate(TimeSpan.Zero));
        Assert.Equal(2.0, transition.Interpolate(1, 2, TimeSpan.Zero));
    }

    [Fact]
    public void TimedTransition_EvaluatesAnimationSpec()
    {
        var spec = new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Linear);
        Transition transition = new(spec);

        Assert.False(transition.IsSpring);
        Assert.Equal(spec, transition.Animation);
        Assert.Equal(0.0, transition.Evaluate(TimeSpan.Zero));
        Assert.Equal(0.5, transition.Evaluate(TimeSpan.FromMilliseconds(50)));
        Assert.Equal(1.0, transition.Evaluate(TimeSpan.FromMilliseconds(100)));
        Assert.Equal(50.0, transition.Interpolate(0, 100, TimeSpan.FromMilliseconds(50)));
    }

    [Fact]
    public void SpringTransition_EvaluatesSpringInSeconds()
    {
        var spring = new SpringSpec(stiffness: 1, damping: 0, mass: 1);
        Transition transition = new(spring);

        Assert.True(transition.IsSpring);
        Assert.Equal(spring, transition.Spring);
        Assert.Equal(default, transition.Animation);
        Assert.Equal(0.0, transition.Evaluate(TimeSpan.Zero));
        Assert.Equal(0.5, transition.Evaluate(TimeSpan.FromSeconds(Math.PI / 3)), 6);
        Assert.Equal(1.0, transition.Evaluate(TimeSpan.FromSeconds(Math.PI / 2)), 6);
        Assert.Equal(5.0, transition.Interpolate(0, 10, TimeSpan.FromSeconds(Math.PI / 3)), 6);
    }

    [Fact]
    public void ReducedMotion_ResolvesImmediatelyToFinalValue()
    {
        Transition timed = new(new AnimationSpec(TimeSpan.FromSeconds(1), delay: TimeSpan.FromMilliseconds(200)));
        Transition spring = new(new SpringSpec(stiffness: 1, damping: 0, mass: 1));

        Assert.Equal(1.0, timed.Evaluate(TimeSpan.Zero, MotionPreference.Reduced));
        Assert.Equal(1.0, spring.Evaluate(TimeSpan.Zero, MotionPreference.Reduced));
        Assert.Equal(100.0, timed.Interpolate(0, 100, TimeSpan.Zero, MotionPreference.Reduced));
        Assert.Equal(-5.0, spring.Interpolate(3, -5, TimeSpan.FromSeconds(-1), MotionPreference.Reduced));
    }

    [Fact]
    public void SpringTransition_NegativeElapsed_Throws()
    {
        Transition spring = new(new SpringSpec());

        Assert.Equal(
            "elapsed",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => spring.Evaluate(TimeSpan.FromMilliseconds(-1))).ParamName);
    }

    [Fact]
    public void TimedTransition_NegativeElapsed_IsBeforeStart()
    {
        Transition timed = new(new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Linear));

        Assert.Equal(0.0, timed.Evaluate(TimeSpan.FromMilliseconds(-50)));
    }

    [Fact]
    public void UnknownMotionPreference_Throws()
    {
        Transition timed = new(AnimationSpec.Normal);

        Assert.Equal(
            "preference",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => timed.Evaluate(TimeSpan.Zero, (MotionPreference)99)).ParamName);
    }

    [Fact]
    public void Interpolate_InvalidBounds_Throw()
    {
        Transition timed = new(AnimationSpec.Normal);

        Assert.Equal(
            "from",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => timed.Interpolate(double.PositiveInfinity, 1, TimeSpan.Zero)).ParamName);
        Assert.Equal(
            "to",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => timed.Interpolate(0, double.NaN, TimeSpan.Zero)).ParamName);
    }

    [Fact]
    public void RecordEquality_DistinguishesTimedAndSpringTransitions()
    {
        var timedFirst = new Transition(new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Standard));
        var timedSecond = new Transition(new AnimationSpec(TimeSpan.FromMilliseconds(100), Easing.Standard));
        var springFirst = new Transition(new SpringSpec());
        var springSecond = new Transition(new SpringSpec());
        var timedOther = new Transition(AnimationSpec.Slow);

        Assert.Equal(timedFirst, timedSecond);
        Assert.Equal(springFirst, springSecond);
        Assert.NotEqual(timedFirst, springFirst);
        Assert.NotEqual(timedFirst, timedOther);
    }
}
