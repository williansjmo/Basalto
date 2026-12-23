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
    private string? placeholder;
    private Core.Controls.TextBoxSize textBoxSize = Core.Controls.TextBoxSize.Medium;
    private bool hasError;
    private bool isReadOnly;
    private bool required;
    private int maxLength = int.MaxValue;
    private bool focused;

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

    /// <summary>Gets or sets the placeholder text shown while the input is empty.</summary>
    [Description("Gets or sets the placeholder text shown while the input is empty.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Placeholder
    {
        get => placeholder;
        set
        {
            if (placeholder != value)
            {
                placeholder = value;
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

    /// <summary>Gets or sets whether the input is read-only.</summary>
    [Description("Gets or sets whether the input is read-only.")]
    [DefaultValue(false)]
    public bool IsReadOnly
    {
        get => isReadOnly;
        set
        {
            if (isReadOnly != value)
            {
                isReadOnly = value;
                ReadOnly = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the field is required.</summary>
    [Description("Gets or sets whether the field is required.")]
    [DefaultValue(false)]
    public bool Required
    {
        get => required;
        set
        {
            if (required != value)
            {
                required = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the maximum number of characters accepted by the input.</summary>
    [Description("Gets or sets the maximum number of characters accepted by the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public new int MaxLength
    {
        get => maxLength;
        set
        {
            if (maxLength != value)
            {
                maxLength = value;
                base.MaxLength = value > 0 ? value : int.MaxValue;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="TextBox"/> class.</summary>
    public TextBox()
    {
        BorderStyle = BorderStyle.None;
        BackColor = BasaltoTheme.SurfaceRaised;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
        GotFocus += (_, _) => { focused = true; Invalidate(); };
        LostFocus += (_, _) => { focused = false; Invalidate(); };
        TextChanged += (_, _) => Invalidate();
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

        bool enabled = Enabled;
        Color backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color borderColor = !enabled ? BasaltoTheme.BorderHairline
            : hasError ? BasaltoTheme.DangerDefault
            : focused ? BasaltoTheme.FocusRing
            : BasaltoTheme.BorderControl;
        Color textColor = !enabled ? BasaltoTheme.OnSurfaceDisabled
            : isReadOnly ? BasaltoTheme.OnSurfaceSecondary
            : BasaltoTheme.OnSurfacePrimary;

        using (var path = CreateRoundedRectanglePath(bounds, 10))
        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, focused || hasError ? 2 : 1))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        if (string.IsNullOrEmpty(Text) && !focused && !string.IsNullOrEmpty(placeholder))
        {
            Color placeholderColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;
            var placeholderSize = TextRenderer.MeasureText(placeholder, Font);
            var placeholderPoint = new Point(
                bounds.X + (bounds.Width - placeholderSize.Width) / 2,
                bounds.Y + (bounds.Height - placeholderSize.Height) / 2);
            TextRenderer.DrawText(graphics, placeholder, Font, placeholderPoint, placeholderColor);
        }
        else
        {
            var textSize = TextRenderer.MeasureText(Text, Font);
            var textPoint = new Point(
                bounds.X + (bounds.Width - textSize.Width) / 2,
                bounds.Y + (bounds.Height - textSize.Height) / 2);
            TextRenderer.DrawText(graphics, Text, Font, textPoint, textColor);
        }

        if (maxLength > 0 && maxLength < int.MaxValue && !string.IsNullOrEmpty(Text))
        {
            string counter = $"{Text.Length} / {maxLength}";
            Size counterSize = TextRenderer.MeasureText(counter, Font);
            var counterPoint = new Point(
                bounds.Right - counterSize.Width - 4,
                bounds.Bottom - counterSize.Height - 4);
            Color counterColor = Text.Length > maxLength * 0.9 ? BasaltoTheme.AccentPressed : BasaltoTheme.OnSurfaceSecondary;
            TextRenderer.DrawText(graphics, counter, Font, counterPoint, counterColor);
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
