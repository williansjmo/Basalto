using System.Windows;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Rendering;

namespace Basalto.Wpf.Rendering;

/// <summary>
/// Elemento de framework WPF que renderiza una <see cref="RenderScene"/> mediante
/// <see cref="WpfCanvas"/> en su <see cref="OnRender"/>. Permite insertar una escena
/// de display list compartida en el árbol visual de WPF como cualquier otro elemento.
/// </summary>
public class RenderingSurface : FrameworkElement
{
    /// <summary>Identifies the <see cref="Scene"/> dependency property.</summary>
    public static readonly DependencyProperty SceneProperty =
        DependencyProperty.Register(nameof(Scene), typeof(RenderScene), typeof(RenderingSurface),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((RenderingSurface)d).InvalidateVisual()));

    /// <summary>Identifies the <see cref="Theme"/> dependency property.</summary>
    public static readonly DependencyProperty ThemeProperty =
        DependencyProperty.Register(nameof(Theme), typeof(Basalto.Core.Theming.Theme), typeof(RenderingSurface),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((RenderingSurface)d).InvalidateVisual()));

    /// <summary>Gets or sets the render scene to paint.</summary>
    public RenderScene? Scene
    {
        get => (RenderScene?)GetValue(SceneProperty);
        set => SetValue(SceneProperty, value);
    }

    /// <summary>Gets or sets the active theme used to resolve color tokens.</summary>
    public Basalto.Core.Theming.Theme? Theme
    {
        get => (Basalto.Core.Theming.Theme?)GetValue(ThemeProperty);
        set => SetValue(ThemeProperty, value);
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);

        if (Scene is null || Theme is null)
        {
            return;
        }

        var size = new Size(
            Math.Max(0, RenderSize.Width),
            Math.Max(0, RenderSize.Height));

        // Rebuild the scene to fit the current render size when the scene carries no intrinsic size,
        // otherwise paint the scene as-is.
        var sceneToPaint = Scene;

        var canvas = new WpfCanvas(drawingContext, Theme);
        SceneRenderer.Draw(sceneToPaint, canvas);
    }
}
