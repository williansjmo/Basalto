namespace Basalto.Core.Rendering;

/// <summary>
/// A straight line segment between two scene points.
/// </summary>
public sealed class SceneLine : SceneNode
{
    /// <summary>
    /// Initializes a line node.
    /// </summary>
    /// <param name="start">Start point.</param>
    /// <param name="end">End point.</param>
    /// <param name="stroke">Stroke of the line.</param>
    /// <param name="title">Optional title.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="stroke"/> is null.</exception>
    public SceneLine(ScenePoint start, ScenePoint end, SceneStroke stroke, string? title = null)
        : base(title)
    {
        ArgumentNullException.ThrowIfNull(stroke);
        Start = start;
        End = end;
        Stroke = stroke;
    }

    /// <summary>Gets the start point.</summary>
    public ScenePoint Start { get; }

    /// <summary>Gets the end point.</summary>
    public ScenePoint End { get; }

    /// <summary>Gets the stroke.</summary>
    public SceneStroke Stroke { get; }
}
