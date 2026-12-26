using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.WinForms.Rendering;

namespace Basalto.WinForms.Controls;

/// <summary>
/// Control piloto de tarjeta para Windows Forms que renderiza su croma (superficie, borde,
/// radio, elevación) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y usa un <see cref="Panel"/> nativo de Windows Forms para
/// el contenido (título, cuerpo, pie) (ADR 0002). Sirve de prueba de concepto para la migración
/// de controles nativos al display list compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingCard : Panel
{
    private readonly RenderingSurface _surface = new();

    /// <summary>Gets or sets the card title.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Title { get; set; }

    /// <summary>Gets or sets whether the card has elevated shadow.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsElevated { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingCard"/> class.
    /// </summary>
    public BasaltoRenderingCard()
    {
        _surface.Dock = DockStyle.Fill;
        _surface.BackColor = Color.Transparent;

        Controls.Add(_surface);

        UpdateScene();
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateScene();
    }

    private void UpdateScene()
    {
        var theme = Basalto.Core.Theming.ThemeCatalog.Light;
        var resolver = new StyleResolver(theme);
        var state = IsElevated
            ? Basalto.Rendering.VisualState.Hover
            : Basalto.Rendering.VisualState.Default;
        var style = resolver.Resolve(VisualSpecs.Card, state, null, "md");

        var scene = CardVisualBuilder.Build(
            VisualSpecs.Card,
            style,
            ClientSize.Width,
            ClientSize.Height,
            Title,
            Text);

        _surface.Scene = scene;
        _surface.Theme = theme;
    }
}
