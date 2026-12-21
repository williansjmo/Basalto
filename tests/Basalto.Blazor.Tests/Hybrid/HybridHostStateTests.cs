using Basalto.Blazor.Hybrid;
using Basalto.Core.Motion;
using Basalto.Core.Theming;

namespace Basalto.Blazor.Tests.Hybrid;

public sealed class HybridHostStateTests
{
    [Fact]
    public void Default_HasSystemThemeFullMotionAndNoInsets()
    {
        HybridHostState state = HybridHostState.Default;

        Assert.Equal(ThemeVariant.System, state.Theme);
        Assert.Equal(HybridSafeArea.Zero, state.SafeArea);
        Assert.False(state.CanGoBack);
        Assert.Equal(MotionPreference.Full, state.MotionPreference);
        Assert.Equal(new HybridHostState(), state);
    }

    [Fact]
    public void Constructor_StoresAllValues()
    {
        var area = new HybridSafeArea(1, 2, 3, 4);
        var state = new HybridHostState(ThemeVariant.HighContrast, area, canGoBack: true, MotionPreference.Reduced);

        Assert.Equal(ThemeVariant.HighContrast, state.Theme);
        Assert.Equal(area, state.SafeArea);
        Assert.True(state.CanGoBack);
        Assert.Equal(MotionPreference.Reduced, state.MotionPreference);
    }

    [Fact]
    public void ConstructorAndWith_ValidateEnums()
    {
        Assert.Equal(
            "theme",
            Assert.Throws<ArgumentOutOfRangeException>(() => new HybridHostState((ThemeVariant)99)).ParamName);
        Assert.Equal(
            "motionPreference",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new HybridHostState(motionPreference: (MotionPreference)99)).ParamName);

        HybridHostState state = HybridHostState.Default;
        Assert.Throws<ArgumentOutOfRangeException>(() => state with { Theme = (ThemeVariant)(-1) });
        Assert.Throws<ArgumentOutOfRangeException>(() => state with { MotionPreference = (MotionPreference)2 });
    }

    [Fact]
    public void With_CreatesIndependentSnapshot()
    {
        HybridHostState original = new(ThemeVariant.Light, new HybridSafeArea(1, 0, 0, 0));
        HybridHostState updated = original with
        {
            Theme = ThemeVariant.Dark,
            SafeArea = new HybridSafeArea(2, 0, 0, 0),
            CanGoBack = true,
            MotionPreference = MotionPreference.Reduced,
        };

        Assert.Equal(ThemeVariant.Light, original.Theme);
        Assert.Equal(1, original.SafeArea.Top);
        Assert.False(original.CanGoBack);
        Assert.Equal(ThemeVariant.Dark, updated.Theme);
        Assert.Equal(2, updated.SafeArea.Top);
        Assert.True(updated.CanGoBack);
        Assert.Equal(MotionPreference.Reduced, updated.MotionPreference);
        Assert.NotEqual(original, updated);
    }

    [Fact]
    public void EventArgs_RequiresState()
    {
        Assert.Equal(
            "state",
            Assert.Throws<ArgumentNullException>(() => new HybridHostStateChangedEventArgs(null!)).ParamName);

        HybridHostState state = new(ThemeVariant.Dark);
        var args = new HybridHostStateChangedEventArgs(state);
        Assert.Same(state, args.State);
    }
}
