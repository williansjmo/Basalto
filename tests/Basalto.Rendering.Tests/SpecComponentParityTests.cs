using Basalto.Core.Theming;
using Basalto.Rendering;
using Xunit;

namespace Basalto.Rendering.Tests;

public sealed class SpecComponentParityTests
{
    [Fact]
    public void EveryVisualSpec_ResolvesWithoutThrowing_InAllThemes()
    {
        foreach (var theme in ThemeCatalog.All)
        {
            var resolver = new StyleResolver(theme);
            foreach (var (name, spec) in VisualSpecs.All)
            {
                var style = resolver.Resolve(spec, VisualState.Default);
                Assert.NotNull(style);
                Assert.Equal(spec.Name, name);
            }
        }
    }

    [Fact]
    public void EveryVisualSpec_HasDefaultState()
    {
        foreach (var (name, spec) in VisualSpecs.All)
        {
            Assert.True(spec.States.ContainsKey(VisualState.Default),
                $"Spec '{name}' must define a default state.");
            Assert.NotNull(spec.States[VisualState.Default]);
        }
    }

    [Fact]
    public void EveryVisualSpec_ReferencesOnlyKnownTokens()
    {
        foreach (var (name, spec) in VisualSpecs.All)
        {
            // Default state surface/border/label tokens must resolve.
            var resolver = new StyleResolver(ThemeCatalog.Light);
            var style = resolver.Resolve(spec, VisualState.Default);

            // Surface token, when a reference, must resolve to a non-null color unless it is "transparent"/"none".
            if (spec.States[VisualState.Default].Surface is { } surface && surface.IsReference)
            {
                var color = resolver.ResolveColor(surface);
                Assert.False(color is null, $"Spec '{name}' default surface references an unresolved token '{surface.Reference}'.");
            }

            if (spec.States[VisualState.Default].Border is { } border && border.IsReference)
            {
                var color = resolver.ResolveColor(border);
                Assert.False(color is null, $"Spec '{name}' default border references an unresolved token '{border.Reference}'.");
            }

            if (spec.States[VisualState.Default].Label is { } label && label.IsReference)
            {
                var color = resolver.ResolveColor(label);
                Assert.False(color is null, $"Spec '{name}' default label references an unresolved token '{label.Reference}'.");
            }
        }
    }

    [Fact]
    public void EveryNumericMetric_ResolvesToFinitePositiveValue()
    {
        foreach (var (name, spec) in VisualSpecs.All)
        {
            var resolver = new StyleResolver(ThemeCatalog.Light);
            var style = resolver.Resolve(spec, VisualState.Default);

            Assert.True(style.Height >= 0, $"Spec '{name}' height must be non-negative.");
            Assert.True(style.BorderWidth >= 0, $"Spec '{name}' border width must be non-negative.");
            Assert.True(style.Radius >= 0, $"Spec '{name}' radius must be non-negative.");
            Assert.True(style.Opacity >= 0 && style.Opacity <= 1, $"Spec '{name}' opacity must be in 0..1.");
            Assert.True(style.FocusRingWidth >= 0, $"Spec '{name}' focus ring width must be non-negative.");
        }
    }

    [Fact]
    public void EveryVariant_ResolvesInDefaultTheme()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        foreach (var (name, spec) in VisualSpecs.All)
        {
            foreach (var variantName in spec.Variants.Keys)
            {
                var style = resolver.Resolve(spec, VisualState.Default, variant: variantName);
                Assert.NotNull(style);
            }
        }
    }

    [Fact]
    public void EveryApplicableState_ResolvesWithoutThrowing()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        foreach (var (name, spec) in VisualSpecs.All)
        {
            foreach (var state in spec.States.Keys)
            {
                var style = resolver.Resolve(spec, state);
                Assert.NotNull(style);
            }

            foreach (var variantName in spec.Variants.Keys)
            {
                var allStates = spec.Variants[variantName].States.Keys.Concat(spec.States.Keys).Distinct();
                foreach (var state in allStates)
                {
                    try
                    {
                        var style = resolver.Resolve(spec, state, variant: variantName);
                        Assert.NotNull(style);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(
                            $"Failed to resolve spec '{name}', variant '{variantName}', state '{state}'.", ex);
                    }
                }
            }
        }
    }
}
