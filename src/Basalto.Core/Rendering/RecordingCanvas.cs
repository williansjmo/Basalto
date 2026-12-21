using System.Collections.ObjectModel;

namespace Basalto.Core.Rendering;

/// <summary>
/// An <see cref="IBasaltoCanvas"/> implementation that records the nodes it receives in drawing order.
/// Useful as a test double for native renderers and to verify scene dispatch without a graphics device.
/// </summary>
public sealed class RecordingCanvas : IBasaltoCanvas
{
    private readonly List<SceneNode> _nodes = new();
    private readonly ReadOnlyCollection<SceneNode> _view;

    /// <summary>
    /// Initializes an empty recorder.
    /// </summary>
    public RecordingCanvas()
    {
        _view = _nodes.AsReadOnly();
    }

    /// <summary>Gets the recorded nodes in drawing order. The list updates as nodes are drawn and cleared.</summary>
    public IReadOnlyList<SceneNode> Nodes => _view;

    /// <summary>Gets the number of recorded draw calls.</summary>
    public int Count => _nodes.Count;

    /// <summary>
    /// Removes all recorded nodes.
    /// </summary>
    public void Clear() => _nodes.Clear();

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="rectangle"/> is null.</exception>
    public void DrawRectangle(SceneRectangle rectangle)
    {
        ArgumentNullException.ThrowIfNull(rectangle);
        _nodes.Add(rectangle);
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="line"/> is null.</exception>
    public void DrawLine(SceneLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        _nodes.Add(line);
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="polyline"/> is null.</exception>
    public void DrawPolyline(ScenePolyline polyline)
    {
        ArgumentNullException.ThrowIfNull(polyline);
        _nodes.Add(polyline);
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="circle"/> is null.</exception>
    public void DrawCircle(SceneCircle circle)
    {
        ArgumentNullException.ThrowIfNull(circle);
        _nodes.Add(circle);
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is null.</exception>
    public void DrawText(SceneText text)
    {
        ArgumentNullException.ThrowIfNull(text);
        _nodes.Add(text);
    }
}
