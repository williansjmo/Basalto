namespace Basalto.Core.Motion;

/// <summary>
/// Curve family used by an <see cref="Easing"/>.
/// </summary>
public enum EasingKind
{
    /// <summary>Identity curve: <c>f(t) = t</c>.</summary>
    Linear,

    /// <summary>Cubic Bézier curve with x control points constrained to 0..1.</summary>
    CubicBezier,
}
