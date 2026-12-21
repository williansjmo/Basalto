namespace Basalto.Core.Rendering;

/// <summary>
/// A connected sequence of points, optionally closed into a polygon. Useful for line plots,
/// area fills and sparklines.
/// </summary>
public sealed class ScenePolyline : SceneNode
{
    /// <summary>
    /// Initializes a polyline node.
    /// </summary>
    /// <param name="points">At least two points in drawing order. The sequence is copied.</param>
    /// <param name="stroke">Optional stroke.</param>
    /// <param name="fillToken">Optional fill color token, applied only when <paramref name="isClosed"/> is <see langword="true"/>.</param>
    /// <param name="fillOpacity">Fill opacity in 0..1. Defaults to 1.</param>
    /// <param name="isClosed">Whether the path closes back to its first point. Defaults to <see langword="false"/>.</param>
    /// <param name="title">Optional title.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when fewer than two points are supplied or <paramref name="fillToken"/> is whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="fillOpacity"/> is outside 0..1.</exception>
    public ScenePolyline(
        IEnumerable<ScenePoint> points,
        SceneStroke? stroke = null,
        string? fillToken = null,
        double fillOpacity = 1.0,
        bool isClosed = false,
        string? title = null)
        : base(title)
    {
        ArgumentNullException.ThrowIfNull(points);
        ScenePoint[] snapshot = points.ToArray();
        if (snapshot.Length < 2)
        {
            throw new ArgumentException("A polyline requires at least two points.", nameof(points));
        }

        SceneNodeValidation.ValidateOptionalToken(fillToken, nameof(fillToken));
        SceneNodeValidation.ValidateOpacity(fillOpacity, nameof(fillOpacity));

        Points = Array.AsReadOnly(snapshot);
        Stroke = stroke;
        FillToken = fillToken;
        FillOpacity = fillOpacity;
        IsClosed = isClosed;
    }

    /// <summary>Gets the immutable point sequence in drawing order.</summary>
    public IReadOnlyList<ScenePoint> Points { get; }

    /// <summary>Gets the optional stroke.</summary>
    public SceneStroke? Stroke { get; }

    /// <summary>Gets the optional fill color token.</summary>
    public string? FillToken { get; }

    /// <summary>Gets the fill opacity (0..1).</summary>
    public double FillOpacity { get; }

    /// <summary>Gets a value indicating whether the path is closed into a polygon.</summary>
    public bool IsClosed { get; }
}
