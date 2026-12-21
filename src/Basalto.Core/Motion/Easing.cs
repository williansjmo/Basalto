namespace Basalto.Core.Motion;

/// <summary>
/// Animation easing curve. Supports linear and CSS-compatible cubic Bézier curves, with presets matching
/// the generated <c>motion.ease.*</c> tokens.
/// </summary>
public readonly record struct Easing
{
    private const double Epsilon = 1e-9;
    private const double ParameterTolerance = 1e-10;

    private Easing(EasingKind kind, double x1, double y1, double x2, double y2)
    {
        Kind = kind;
        X1 = x1;
        Y1 = y1;
        X2 = x2;
        Y2 = y2;
    }

    /// <summary>Gets the curve family.</summary>
    public EasingKind Kind { get; }

    /// <summary>Gets the x coordinate of the first control point (0 when <see cref="Kind"/> is <see cref="EasingKind.Linear"/>).</summary>
    public double X1 { get; }

    /// <summary>Gets the y coordinate of the first control point.</summary>
    public double Y1 { get; }

    /// <summary>Gets the x coordinate of the second control point.</summary>
    public double X2 { get; }

    /// <summary>Gets the y coordinate of the second control point.</summary>
    public double Y2 { get; }

    /// <summary>Gets the linear easing curve (<c>f(t) = t</c>). This is also the <see langword="default"/> value.</summary>
    public static Easing Linear => default;

    /// <summary>Gets the standard cubic Bézier curve <c>cubic-bezier(0.2, 0, 0, 1)</c> (<c>motion.ease.standard</c>).</summary>
    public static Easing Standard => CubicBezier(0.2, 0, 0, 1);

    /// <summary>Gets the decelerate cubic Bézier curve <c>cubic-bezier(0, 0, 0, 1)</c> (<c>motion.ease.decelerate</c>).</summary>
    public static Easing Decelerate => CubicBezier(0, 0, 0, 1);

    /// <summary>Gets the accelerate cubic Bézier curve <c>cubic-bezier(0.3, 0, 1, 1)</c> (<c>motion.ease.accelerate</c>).</summary>
    public static Easing Accelerate => CubicBezier(0.3, 0, 1, 1);

    /// <summary>Gets the emphasized cubic Bézier curve <c>cubic-bezier(0.2, 0, 0, 1)</c> (<c>motion.ease.emphasized</c>).</summary>
    public static Easing Emphasized => CubicBezier(0.2, 0, 0, 1);

    /// <summary>
    /// Creates a cubic Bézier easing curve equivalent to the CSS <c>cubic-bezier(x1, y1, x2, y2)</c> function.
    /// </summary>
    /// <param name="x1">X coordinate of the first control point. Must be between 0 and 1.</param>
    /// <param name="y1">Y coordinate of the first control point. May overshoot outside 0..1.</param>
    /// <param name="x2">X coordinate of the second control point. Must be between 0 and 1.</param>
    /// <param name="y2">Y coordinate of the second control point. May overshoot outside 0..1.</param>
    /// <returns>The easing curve.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when any coordinate is not finite or x1/x2 are outside 0..1.</exception>
    public static Easing CubicBezier(double x1, double y1, double x2, double y2)
    {
        ValidateUnitInterval(x1, nameof(x1));
        ValidateFinite(y1, nameof(y1));
        ValidateUnitInterval(x2, nameof(x2));
        ValidateFinite(y2, nameof(y2));
        return new Easing(EasingKind.CubicBezier, x1, y1, x2, y2);
    }

    /// <summary>
    /// Evaluates the easing curve at <paramref name="progress"/>.
    /// </summary>
    /// <param name="progress">Linear progress; values outside 0..1 are clamped.</param>
    /// <returns>
    /// Eased progress. Cubic Bézier curves may overshoot outside 0..1 when their y control points do.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="progress"/> is NaN.</exception>
    public double Evaluate(double progress)
    {
        if (double.IsNaN(progress))
        {
            throw new ArgumentOutOfRangeException(nameof(progress), progress, "Progress cannot be NaN.");
        }

        double clamped = Math.Clamp(progress, 0.0, 1.0);
        if (Kind == EasingKind.Linear || clamped == 0.0 || clamped == 1.0)
        {
            return clamped;
        }

        double t = SolveParameter(clamped);
        return Cubic(t, Y1, Y2);
    }

    private static void ValidateUnitInterval(double value, string paramName)
    {
        if (!double.IsFinite(value) || value is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Cubic Bézier x coordinates must be finite and between 0 and 1.");
        }
    }

    private static void ValidateFinite(double value, string paramName)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Cubic Bézier y coordinates must be finite.");
        }
    }

    private double SolveParameter(double x)
    {
        double t = x;
        for (int i = 0; i < 8; i++)
        {
            double error = Cubic(t, X1, X2) - x;
            if (Math.Abs(error) < ParameterTolerance)
            {
                return t;
            }

            double slope = CubicDerivative(t, X1, X2);
            if (Math.Abs(slope) < Epsilon)
            {
                break;
            }

            double next = t - (error / slope);
            if (next is < 0 or > 1)
            {
                break;
            }

            t = next;
        }

        double low = 0.0;
        double high = 1.0;
        t = x;
        for (int i = 0; i < 64; i++)
        {
            double error = Cubic(t, X1, X2) - x;
            if (Math.Abs(error) < ParameterTolerance)
            {
                return t;
            }

            if (error < 0)
            {
                low = t;
            }
            else
            {
                high = t;
            }

            t = (low + high) * 0.5;
        }

        return t;
    }

    private static double Cubic(double t, double p1, double p2)
    {
        double u = 1.0 - t;
        return (3.0 * u * u * t * p1) + (3.0 * u * t * t * p2) + (t * t * t);
    }

    private static double CubicDerivative(double t, double p1, double p2)
    {
        double u = 1.0 - t;
        return (3.0 * u * u * p1) + (6.0 * u * t * (p2 - p1)) + (3.0 * t * t * (1.0 - p2));
    }
}
