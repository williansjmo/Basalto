using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled text input with label, helper text, error state and size variants.
/// </summary>
[ToolboxItem(true)]
[Description("A styled text input with label, helper text, error state and size variants.")]
public class TextBox : System.Windows.Forms.TextBox
{
    private string? label;
    private string? helperText;
    private string? errorText;
    private Core.Controls.TextBoxSize textBoxSize = Core.Controls.TextBoxSize.Medium;
    private bool hasError;

    /// <summary>Gets or sets the label text.</summary>
    [Description("Gets or sets the label text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Label
    {
        get => label;
        set
        {
            if (label != value)
            {
                label = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    [Description("Gets or sets the helper text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? HelperText
    {
        get => helperText;
        set
        {
            if (helperText != value)
            {
                helperText = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the error text shown below the input.</summary>
    [Description("Gets or sets the error text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ErrorText
    {
        get => errorText;
        set
        {
            if (errorText != value)
            {
                errorText = value;
                hasError = !string.IsNullOrEmpty(value);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the size variant.</summary>
    [Description("Gets or sets the size variant.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.TextBoxSize TextBoxSizeMode
    {
        get => textBoxSize;
        set
        {
            if (textBoxSize != value)
            {
                textBoxSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the input has an error.</summary>
    [Description("Gets or sets whether the input has an error.")]
    [DefaultValue(false)]
    public bool HasError
    {
        get => hasError;
        set
        {
            if (hasError != value)
            {
                hasError = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="TextBox"/> class.</summary>
    public TextBox()
    {
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = BasaltoTheme.SurfaceBase;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
    }

    private void UpdateSize()
    {
        Size = textBoxSize switch
        {
            Core.Controls.TextBoxSize.Small => new Size(200, 32),
            Core.Controls.TextBoxSize.Large => new Size(200, 48),
            _ => new Size(200, 40),
        };
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        Color borderColor = hasError ? BasaltoTheme.AccentPressed : BasaltoTheme.BorderSubtle;

        using (var path = CreateRoundedRectanglePath(bounds, 8))
        using (var pen = new Pen(borderColor, 1))
        {
            graphics.DrawPath(pen, path);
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
