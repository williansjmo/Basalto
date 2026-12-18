namespace Basalto.Core.Rendering;

/// <summary>
/// A two-dimensional point in device-independent pixels (DIP).
/// </summary>
public readonly record struct ScenePoint
{
    /// <summary>
    /// Initializes a point.
    /// </summary>
    /// <param name="x">Horizontal coordinate. Must be finite.</param>
    /// <param name="y">Vertical coordinate. Must be finite.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="x"/> or <paramref name="y"/> is not finite.</exception>
    public ScenePoint(double x, double y)
    {
        if (!double.IsFinite(x))
        {
            throw new ArgumentOutOfRangeException(nameof(x), x, "Scene coordinates must be finite.");
        }

        if (!double.IsFinite(y))
        {
            throw new ArgumentOutOfRangeException(nameof(y), y, "Scene coordinates must be finite.");
        }

        X = x;
        Y = y;
    }

    /// <summary>Gets the horizontal coordinate.</summary>
    public double X { get; }

    /// <summary>Gets the vertical coordinate.</summary>
    public double Y { get; }
}
