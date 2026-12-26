using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Basalto.Core.Rendering;
using Basalto.Rendering;

namespace Basalto.WinForms.Rendering;

/// <summary>
/// Control de Windows Forms que renderiza una <see cref="RenderScene"/> mediante
/// <see cref="GdiPlusCanvas"/> en su <see cref="OnPaint"/>. Permite insertar una escena
/// de display list compartida en el árbol visual de WinForms como cualquier otro control.
/// </summary>
public class RenderingSurface : Control
{
    /// <summary>Gets or sets the render scene to paint.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public RenderScene? Scene { get; set; }

    /// <summary>Gets or sets the active theme used to resolve color tokens.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Basalto.Core.Theming.Theme? Theme { get; set; }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (Scene is null || Theme is null)
        {
            return;
        }

        var canvas = new GdiPlusCanvas(e.Graphics, Theme);
        SceneRenderer.Draw(Scene, canvas);
    }
}
