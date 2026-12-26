using Basalto.Core.Rendering;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Rendering;

/// <summary>
/// View de MAUI que renderiza una <see cref="RenderScene"/> mediante
/// <see cref="MauiSceneRenderer"/> en su superficie de dibujo. Permite insertar una escena
/// de display list compartida en el árbol visual de MAUI como cualquier otro control.
/// </summary>
public class MauiRenderingSurface : GraphicsView
{
    private class SceneDrawable : IDrawable
    {
        public RenderScene? Scene { get; set; }
        public Theme? Theme { get; set; }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (Scene is null || Theme is null)
            {
                return;
            }

            MauiSceneRenderer.Draw(canvas, Scene);
        }
    }

    private readonly SceneDrawable _drawable = new();

    /// <summary>Gets or sets the render scene to paint.</summary>
    public RenderScene? Scene
    {
        get => _drawable.Scene;
        set
        {
            _drawable.Scene = value;
            InvalidateSurface();
        }
    }

    /// <summary>Gets or sets the active theme used to resolve color tokens.</summary>
    public Theme? Theme
    {
        get => _drawable.Theme;
        set
        {
            _drawable.Theme = value;
            InvalidateSurface();
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MauiRenderingSurface"/> class.
    /// </summary>
    public MauiRenderingSurface()
    {
        Drawable = _drawable;
    }

    private void InvalidateSurface() => Invalidate();
}
