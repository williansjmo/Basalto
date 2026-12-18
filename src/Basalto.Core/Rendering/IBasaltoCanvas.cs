namespace Basalto.Core.Rendering;

/// <summary>
/// Platform-neutral drawing surface consumed by native renderers (WPF, Windows Forms, MAUI).
/// Each method receives an immutable scene node whose colors are token names; the implementation
/// resolves those tokens through its palette or theme and draws in device-independent pixels.
/// </summary>
public interface IBasaltoCanvas
{
    /// <summary>Draws a filled and/or stroked rectangle.</summary>
    /// <param name="rectangle">Rectangle node to draw.</param>
    void DrawRectangle(SceneRectangle rectangle);

    /// <summary>Draws a straight line segment.</summary>
    /// <param name="line">Line node to draw.</param>
    void DrawLine(SceneLine line);

    /// <summary>Draws an open polyline or a closed filled polygon.</summary>
    /// <param name="polyline">Polyline node to draw.</param>
    void DrawPolyline(ScenePolyline polyline);

    /// <summary>Draws a circle.</summary>
    /// <param name="circle">Circle node to draw.</param>
    void DrawCircle(SceneCircle circle);

    /// <summary>Draws a single line of text with its resolved anchor and baseline.</summary>
    /// <param name="text">Text node to draw.</param>
    void DrawText(SceneText text);
}
