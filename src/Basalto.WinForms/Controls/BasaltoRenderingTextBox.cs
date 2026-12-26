using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.WinForms.Rendering;

namespace Basalto.WinForms.Controls;

/// <summary>
/// Control piloto de cuadro de texto para Windows Forms que renderiza su croma (fondo, borde,
/// etiqueta, helper, error, anillo de foco) mediante la <em>display list</em> compartida de
/// <see cref="Basalto.Rendering"/>, y delega la edición a un <see cref="TextBox"/> nativo de Windows Forms
/// (ADR 0002). Sirve de prueba de concepto para la migración de controles nativos al display list
/// compartido (Fase 2 de ADR 0007).
/// </summary>
public class BasaltoRenderingTextBox : Panel
{
    private readonly RenderingSurface _surface = new();
    private readonly global::System.Windows.Forms.TextBox _innerTextBox = new();

    /// <summary>Gets or sets the text content.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new string Text
    {
        get => _innerTextBox.Text;
        set => _innerTextBox.Text = value;
    }

    /// <summary>Gets or sets the label text.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Label { get; set; }

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? HelperText { get; set; }

    /// <summary>Gets or sets the error text shown below the input.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? ErrorText { get; set; }

    /// <summary>Gets or sets the size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new string Size { get; set; } = "md";

    /// <summary>Gets or sets whether the input is read-only.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsReadOnly { get; set; }

    /// <summary>Gets or sets whether the input is required.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Required { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoRenderingTextBox"/> class.
    /// </summary>
    public BasaltoRenderingTextBox()
    {
        _surface.Dock = DockStyle.Fill;
        _surface.BackColor = Color.Transparent;

        _innerTextBox.BorderStyle = BorderStyle.None;
        _innerTextBox.BackColor = Color.Transparent;
        _innerTextBox.Multiline = false;
        _innerTextBox.TextChanged += (_, _) =>
        {
            Text = _innerTextBox.Text;
            UpdateScene();
        };
        _innerTextBox.GotFocus += (_, _) => UpdateScene();
        _innerTextBox.LostFocus += (_, _) => UpdateScene();
        _innerTextBox.MouseEnter += (_, _) => UpdateScene();
        _innerTextBox.MouseLeave += (_, _) => UpdateScene();

        Controls.Add(_surface);
        Controls.Add(_innerTextBox);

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
        var style = resolver.Resolve(VisualSpecs.Textbox, state, null, Size);

        var scene = TextboxVisualBuilder.Build(
            VisualSpecs.Textbox,
            style,
            ClientSize.Width,
            ClientSize.Height,
            Label,
            Text,
            HelperText,
            ErrorText);

        _surface.Scene = scene;
        _surface.Theme = theme;

        // Position the native text box inside the painted field area.
        var paddingInline = (int)(style.PaddingInline > 0 ? style.PaddingInline : 12);
        var fieldTop = Label is { Length: > 0 }
            ? (int)((style.FontSize.GetValueOrDefault(Basalto.Core.Theming.DesignTokens.FontSizeLabel) * 0.8) + Basalto.Core.Theming.DesignTokens.Spacing4)
            : 0;
        var height = style.Height > 0 ? style.Height : ClientSize.Height;

        _innerTextBox.Location = new Point(paddingInline, fieldTop);
        _innerTextBox.Size = new Size(
            Math.Max(0, ClientSize.Width - paddingInline * 2),
            Math.Max(0, (int)height));
    }

    private Basalto.Rendering.VisualState VisualStateFromFlags()
    {
        if (!Enabled)
        {
            return Basalto.Rendering.VisualState.Disabled;
        }

        if (IsReadOnly)
        {
            return Basalto.Rendering.VisualState.ReadOnly;
        }

        if (_innerTextBox.Focused)
        {
            return Basalto.Rendering.VisualState.FocusVisible;
        }

        if (!string.IsNullOrEmpty(ErrorText) || (Required && string.IsNullOrWhiteSpace(Text)))
        {
            return Basalto.Rendering.VisualState.Error;
        }

        if (_innerTextBox.ClientRectangle.Contains(_innerTextBox.PointToClient(Cursor.Position)))
        {
            return Basalto.Rendering.VisualState.Hover;
        }

        return Basalto.Rendering.VisualState.Default;
    }
}
