namespace Basalto.Core.Rendering;

/// <summary>
/// A rectangular scene region in device-independent pixels (DIP). Width and height are non-negative.
/// </summary>
public readonly record struct SceneRect
{
    /// <summary>
    /// Initializes a rectangle from its top-left corner and non-negative size.
    /// </summary>
    /// <param name="x">Left edge.</param>
    /// <param name="y">Top edge.</param>
    /// <param name="width">Width. Must be finite and zero or greater.</param>
    /// <param name="height">Height. Must be finite and zero or greater.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a coordinate is not finite or a dimension is not finite/negative.</exception>
    public SceneRect(double x, double y, double width, double height)
    {
        if (!double.IsFinite(x))
        {
            throw new ArgumentOutOfRangeException(nameof(x), x, "Scene rectangle coordinates must be finite.");
        }

        if (!double.IsFinite(y))
        {
            throw new ArgumentOutOfRangeException(nameof(y), y, "Scene rectangle coordinates must be finite.");
        }

        if (!double.IsFinite(width) || width < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Scene rectangle dimensions must be finite and non-negative.");
        }

        if (!double.IsFinite(height) || height < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Scene rectangle dimensions must be finite and non-negative.");
        }

        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>Gets the left edge.</summary>
    public double X { get; }

    /// <summary>Gets the top edge.</summary>
    public double Y { get; }

    /// <summary>Gets the width.</summary>
    public double Width { get; }

    /// <summary>Gets the height.</summary>
    public double Height { get; }

    /// <summary>Gets the left edge (<see cref="X"/>).</summary>
    public double Left => X;

    /// <summary>Gets the top edge (<see cref="Y"/>).</summary>
    public double Top => Y;

    /// <summary>Gets the right edge (<see cref="X"/> plus <see cref="Width"/>).</summary>
    public double Right => X + Width;

    /// <summary>Gets the bottom edge (<see cref="Y"/> plus <see cref="Height"/>).</summary>
    public double Bottom => Y + Height;

    /// <summary>Gets the horizontal center.</summary>
    public double CenterX => X + (Width / 2.0);

    /// <summary>Gets the vertical center.</summary>
    public double CenterY => Y + (Height / 2.0);

    /// <summary>Gets a value indicating whether the rectangle has zero width or zero height.</summary>
    public bool IsEmpty => Width == 0 || Height == 0;

    /// <summary>
    /// Determines whether <paramref name="point"/> lies inside or on the boundary of this rectangle.
    /// </summary>
    /// <param name="point">Point to test.</param>
    /// <returns><see langword="true"/> when the point is within the closed rectangle.</returns>
    public bool Contains(ScenePoint point) =>
        point.X >= Left && point.X <= Right && point.Y >= Top && point.Y <= Bottom;

    /// <summary>
    /// Computes the shortest Euclidean distance from <paramref name="point"/> to this rectangle.
    /// Points inside or on the boundary have distance zero.
    /// </summary>
    /// <param name="point">Point to measure.</param>
    /// <returns>The non-negative distance in DIP.</returns>
    public double DistanceTo(ScenePoint point)
    {
        double dx = 0;
        if (point.X < Left)
        {
            dx = Left - point.X;
        }
        else if (point.X > Right)
        {
            dx = point.X - Right;
        }

        double dy = 0;
        if (point.Y < Top)
        {
            dy = Top - point.Y;
        }
        else if (point.Y > Bottom)
        {
            dy = point.Y - Bottom;
        }

        return Math.Sqrt((dx * dx) + (dy * dy));
    }
}
