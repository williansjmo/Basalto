using System.Windows;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Wpf.Rendering;

namespace Basalto.Wpf.Rendering;

/// <summary>
/// View de WPF que renderiza una <see cref="RenderScene"/> mediante
/// <see cref="WpfCanvas"/> en su <see cref="OnRender"/>. Permite insertar una escena
/// de display list compartida en el árbol visual de WPF como cualquier otro control.
/// </summary>
public class RenderingSurface : FrameworkElement
{
    /// <summary>Gets or sets the render scene to paint.</summary>
    public RenderScene? Scene
    {
        get => (RenderScene?)GetValue(SceneProperty);
        set => SetValue(SceneProperty, value);
    }

    /// <summary>Identifies the <see cref="Scene"/> dependency property.</summary>
    public static readonly DependencyProperty SceneProperty = DependencyProperty.Register(
        nameof(Scene),
        typeof(RenderScene),
        typeof(RenderingSurface),
        new PropertyMetadata(null, (d, _) => ((RenderingSurface)d).InvalidateVisual()));

    /// <summary>Gets or sets the active theme used to resolve color tokens.</summary>
    public Theme? Theme
    {
        get => (Theme?)GetValue(ThemeProperty);
        set => SetValue(ThemeProperty, value);
    }

    /// <summary>Identifies the <see cref="Theme"/> dependency property.</summary>
    public static readonly DependencyProperty ThemeProperty = DependencyProperty.Register(
        nameof(Theme),
        typeof(Theme),
        typeof(RenderingSurface),
        new PropertyMetadata(null, (d, _) => ((RenderingSurface)d).InvalidateVisual()));

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);

        if (Scene is null || Theme is null)
        {
            return;
        }

        var resolver = new StyleResolver(Theme);
        var canvas = new WpfCanvas(drawingContext, resolver);
        SceneRenderer.Draw(Scene, canvas);
    }
}
