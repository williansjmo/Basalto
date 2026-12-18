namespace Basalto.Core.Rendering;

/// <summary>
/// Dispatches the nodes of a <see cref="RenderScene"/> to an <see cref="IBasaltoCanvas"/> in drawing order.
/// </summary>
public static class SceneRenderer
{
    /// <summary>
    /// Draws every node of <paramref name="scene"/> onto <paramref name="canvas"/> in list order.
    /// </summary>
    /// <param name="scene">Scene to draw.</param>
    /// <param name="canvas">Canvas receiving the drawing calls.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="scene"/> or <paramref name="canvas"/> is null.</exception>
    /// <exception cref="NotSupportedException">Thrown when the scene contains a node type this dispatch does not know.</exception>
    public static void Draw(RenderScene scene, IBasaltoCanvas canvas)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(canvas);
        foreach (SceneNode node in scene.Nodes)
        {
            Draw(node, canvas);
        }
    }

    /// <summary>
    /// Draws a single scene node onto <paramref name="canvas"/>.
    /// </summary>
    /// <param name="node">Scene node to draw.</param>
    /// <param name="canvas">Canvas receiving the drawing call.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="node"/> or <paramref name="canvas"/> is null.</exception>
    /// <exception cref="NotSupportedException">Thrown when the node type is not supported.</exception>
    public static void Draw(SceneNode node, IBasaltoCanvas canvas)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(canvas);
        switch (node)
        {
            case SceneRectangle rectangle:
                canvas.DrawRectangle(rectangle);
                break;
            case SceneLine line:
                canvas.DrawLine(line);
                break;
            case ScenePolyline polyline:
                canvas.DrawPolyline(polyline);
                break;
            case SceneCircle circle:
                canvas.DrawCircle(circle);
                break;
            case SceneText text:
                canvas.DrawText(text);
                break;
            default:
                throw new NotSupportedException($"Scene node type '{node.GetType().Name}' is not supported.");
        }
    }
}
