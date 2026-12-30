using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled checkbox with checked, unchecked and indeterminate states.
/// </summary>
[ToolboxItem(true)]
[Description("A styled checkbox with checked, unchecked and indeterminate states.")]
public class CheckBox : System.Windows.Forms.CheckBox
{
    private Core.Controls.CheckBoxSize checkBoxSize = Core.Controls.CheckBoxSize.Medium;
    private bool isIndeterminate;

    /// <summary>Gets or sets the size variant.</summary>
    [Description("Gets or sets the size variant.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.CheckBoxSize CheckBoxSizeMode
    {
        get => checkBoxSize;
        set
        {
            if (checkBoxSize != value)
            {
                checkBoxSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the checkbox is in the indeterminate state.</summary>
    [Description("Gets or sets whether the checkbox is in the indeterminate state.")]
    [DefaultValue(false)]
    public bool IsIndeterminate
    {
        get => isIndeterminate;
        set
        {
            if (isIndeterminate != value)
            {
                isIndeterminate = value;
                if (value)
                {
                    Checked = false;
                }
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="CheckBox"/> class.</summary>
    public CheckBox()
    {
        BackColor = Color.Transparent;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        // SupportsTransparentBackColor es obligatorio: sin el, un BackColor
        // Transparent no se resuelve contra el padre y el buffer queda con
        // restos de la pintura anterior (texto de otro control encimado).
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        UpdateSize();
    }

    private void UpdateSize()
    {
        int boxSize = checkBoxSize switch
        {
            Core.Controls.CheckBoxSize.Small => 16,
            Core.Controls.CheckBoxSize.Large => 24,
            _ => 20,
        };

        // Ancho: el del texto + gap + padding, nunca menor que el box.
        // Antes era 200 fijo, asi que en un FlowLayoutPanel TopDown se superponia
        // a la fila siguiente y la etiqueta se pintaba encima del box de al lado.
        Size labelSize = string.IsNullOrEmpty(Text)
            ? Size.Empty
            : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine);

        int width = boxSize + 8 + labelSize.Width;
        Height = boxSize + 8;
        Width = Math.Max(width, boxSize + 8);
    }

    /// <inheritdoc />
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        UpdateSize();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateSize();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        // base.OnPaint(e) NO se llama: System.Windows.Forms.CheckBox pinta su
        // propio texto y casilla en el mismo rect, y con UserPaint el texto del
        // control base se dibujaba encima de la etiqueta de este control.
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Limpia el buffer con el color del padre (Transparent no lo hace solo).
        graphics.Clear(Parent?.BackColor ?? BackColor);

        int boxSize = checkBoxSize switch
        {
            Core.Controls.CheckBoxSize.Small => 16,
            Core.Controls.CheckBoxSize.Large => 24,
            _ => 20,
        };

        Rectangle boxRect = new(0, (Height - boxSize) / 2, boxSize, boxSize);

        bool enabled = Enabled;
        Color backColor = Checked || isIndeterminate ? BasaltoTheme.AccentDefault : BasaltoTheme.SurfaceRaised;
        Color borderColor = Checked || isIndeterminate ? BasaltoTheme.AccentDefault : BasaltoTheme.BorderControl;

        if (!enabled)
        {
            backColor = BasaltoTheme.SurfaceSunken;
            borderColor = BasaltoTheme.BorderHairline;
        }

        using (var path = CreateRoundedRectanglePath(boxRect, 6))
        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, 2))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        if (Checked || isIndeterminate)
        {
            // Icono = area de contenido del box (box - 4), igual que el svg del CSS
            // (position:absolute + inset:0 dentro de un box border-box).
            // Los puntos son los del svg del CSS sobre un viewBox de 24:
            // checkmark polyline "20 6 9 17 4 12", dash "M 5 12 h 14".
            float iconSize = boxSize - 4f;
            float k = iconSize / 24f;
            float iconLeft = boxRect.X + 2f;
            float iconTop = boxRect.Y + 2f;
            // El svg del CSS tiene stroke-width 3 sobre viewBox 24, escalado al icono:
            // 3 * iconSize / 24 = 1.5 / 2.0 / 2.5 para sm / md / lg.
            float strokeWidth = 3f * k;

            using var pen = new Pen(enabled ? BasaltoTheme.OnAccent : BasaltoTheme.OnSurfaceDisabled, strokeWidth);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;

            if (Checked)
            {
                PointF[] points =
                [
                    new PointF(iconLeft + 20f * k, iconTop + 6f * k),
                    new PointF(iconLeft + 9f * k, iconTop + 17f * k),
                    new PointF(iconLeft + 4f * k, iconTop + 12f * k),
                ];
                graphics.DrawLines(pen, points);
            }
            else
            {
                float dashY = iconTop + 12f * k;
                graphics.DrawLine(pen, iconLeft + 5f * k, dashY, iconLeft + 19f * k, dashY);
            }
        }

        // Draw label
        if (!string.IsNullOrEmpty(Text))
        {
            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                new Rectangle(boxSize + 8, 0, Width - boxSize - 8, Height),
                enabled ? ForeColor : BasaltoTheme.OnSurfaceDisabled,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = radius * 2;
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
