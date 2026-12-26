using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.WinForms.Rendering;

namespace Basalto.WinForms.Controls;

/// <summary>
/// Control piloto de botón para Windows Forms que renderiza su croma (fondo, borde, etiqueta,
/// anillo de foco) mediante la <em>display list</em> compartida de <see cref="Basalto.Rendering"/>,
/// y delega la interacción a un <see cref="Button"/> nativo de Windows Forms (ADR 0002). Sirve de
/// prueba de concepto para la migración de controles nativos al display list compartido
/// (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingButton : Panel
{
    private readonly RenderingSurface _surface = new();
    private readonly Button _innerButton = new();

    /// <summary>Gets or sets the button label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new string Text
    {
        get => _innerButton.Text;
        set => _innerButton.Text = value;
    }

    /// <summary>Gets or sets whether the button is pressed.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsPressed { get; set; }

    /// <summary>Gets or sets whether the button has focus.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsFocused { get; set; }

    /// <summary>Gets or sets the variant name (for example <c>primary</c>, <c>danger</c>).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Variant { get; set; }

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new string Size { get; set; } = "md";

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingButton"/> class.
    /// </summary>
    public BasaltoRenderingButton()
    {
        _surface.Dock = DockStyle.Fill;
        _surface.BackColor = Color.Transparent;

        _innerButton.FlatStyle = FlatStyle.Flat;
        _innerButton.FlatAppearance.BorderSize = 0;
        _innerButton.BackColor = Color.Transparent;
        _innerButton.ForeColor = Color.Black;
        _innerButton.UseVisualStyleBackColor = false;
        _innerButton.Click += (_, _) =>
        {
            IsPressed = !IsPressed;
            UpdateScene();
        };
        _innerButton.GotFocus += (_, _) =>
        {
            IsFocused = true;
            UpdateScene();
        };
        _innerButton.LostFocus += (_, _) =>
        {
            IsFocused = false;
            UpdateScene();
        };
        _innerButton.MouseEnter += (_, _) => UpdateScene();
        _innerButton.MouseLeave += (_, _) => UpdateScene();

        Controls.Add(_surface);
        Controls.Add(_innerButton);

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
        var style = resolver.Resolve(VisualSpecs.Button, state, Variant, Size);

        var scene = ButtonVisualBuilder.Build(
            VisualSpecs.Button,
            style,
            ClientSize.Width,
            ClientSize.Height,
            _innerButton.Text,
            iconStart: true);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native button over the painted area.
        var padding = style.PaddingInline;
        var height = style.Height > 0 ? style.Height : ClientSize.Height;
        var y = (ClientSize.Height - height) / 2.0;

        _innerButton.Location = new Point((int)padding, (int)y);
        _innerButton.Size = new Size(
            Math.Max(0, ClientSize.Width - (int)(padding * 2)),
            Math.Max(0, (int)height));
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!Enabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (IsPressed)
        {
            return Basalto.Rendering.VisualState.Pressed;
        }

        if (IsFocused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (_innerButton.ClientRectangle.Contains(PointToClient(Cursor.Position)))
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
