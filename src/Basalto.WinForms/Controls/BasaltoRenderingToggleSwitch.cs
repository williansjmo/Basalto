using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.WinForms.Rendering;

namespace Basalto.WinForms.Controls;

/// <summary>
/// Control piloto de interruptor de palanca para Windows Forms que renderiza su croma (pista,
/// pulgar, etiqueta, anillo de foco) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y delega la interacción a un <see cref="CheckBox"/> nativo
/// de Windows Forms con estilo de botón (ADR 0002). Sirve de prueba de concepto para la migración
/// de controles nativos al display list compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingToggleSwitch : Panel
{
    private readonly RenderingSurface _surface = new();
    private readonly CheckBox _innerToggle = new();

    /// <summary>Gets or sets the checked state.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsChecked
    {
        get => _innerToggle.Checked;
        set => _innerToggle.Checked = value;
    }

    /// <summary>Gets or sets the label text.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Label { get; set; }

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new string Size { get; set; } = "md";

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingToggleSwitch"/> class.
    /// </summary>
    public BasaltoRenderingToggleSwitch()
    {
        _surface.Dock = DockStyle.Fill;
        _surface.BackColor = Color.Transparent;

        _innerToggle.Appearance = Appearance.Button;
        _innerToggle.FlatStyle = FlatStyle.Flat;
        _innerToggle.FlatAppearance.BorderSize = 0;
        _innerToggle.BackColor = Color.Transparent;
        _innerToggle.UseVisualStyleBackColor = false;
        _innerToggle.CheckedChanged += (_, _) => UpdateScene();
        _innerToggle.GotFocus += (_, _) => UpdateScene();
        _innerToggle.LostFocus += (_, _) => UpdateScene();
        _innerToggle.MouseEnter += (_, _) => UpdateScene();
        _innerToggle.MouseLeave += (_, _) => UpdateScene();

        Controls.Add(_surface);
        Controls.Add(_innerToggle);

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
        var state = VisualStateFromFlags();
        var style = resolver.Resolve(VisualSpecs.Toggleswitch, state, null, Size);

        var scene = ToggleSwitchVisualBuilder.Build(
            VisualSpecs.Toggleswitch,
            style,
            ClientSize.Width,
            ClientSize.Height,
            IsChecked,
            Label);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native toggle button over the painted track area.
        var trackHeight = style.Height > 0 ? style.Height : 20.0;
        var trackWidth = trackHeight * 2.0;
        var trackY = (ClientSize.Height - trackHeight) / 2.0;

        _innerToggle.Location = new Point(0, (int)trackY);
        _innerToggle.Size = new Size(
            Math.Max(0, ClientSize.Width),
            Math.Max(0, (int)trackHeight));
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!Enabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (_innerToggle.Focused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (IsChecked)
        {
            return Basalto.Rendering.VisualState.Checked;
        }

        if (_innerToggle.ClientRectangle.Contains(_innerToggle.PointToClient(Cursor.Position)))
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
