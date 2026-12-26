using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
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
public class TextBox : Control
{
    private const int LabelHeight = 20;
    private const int MessageHeight = 18;

    private readonly System.Windows.Forms.TextBox inner = new();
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
    private bool hovered;

    /// <summary>Gets or sets the text associated with the control.</summary>
    [Description("Gets or sets the text associated with the control.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [AllowNull]
    public override string Text
    {
        get => inner.Text;
        set => inner.Text = value ?? string.Empty;
    }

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
                UpdateLayoutMetrics();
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
                UpdateLayoutMetrics();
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
                UpdateLayoutMetrics();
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
                inner.PlaceholderText = value ?? string.Empty;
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
                UpdateLayoutMetrics();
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
                inner.ReadOnly = value;
                UpdateInnerColors();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the underlying text can be edited.</summary>
    [Description("Gets or sets whether the underlying text can be edited.")]
    [DefaultValue(false)]
    public bool ReadOnly
    {
        get => isReadOnly;
        set => IsReadOnly = value;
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
    public int MaxLength
    {
        get => maxLength;
        set
        {
            if (maxLength != value)
            {
                maxLength = value;
                inner.MaxLength = value > 0 ? value : 0;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the character used to mask input.</summary>
    [Description("Gets or sets the character used to mask input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public char PasswordChar
    {
        get => inner.PasswordChar;
        set => inner.PasswordChar = value;
    }

    /// <summary>Initializes a new instance of the <see cref="TextBox"/> class.</summary>
    public TextBox()
    {
        SetStyle(
            ControlStyles.UserPaint
            | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.Selectable
            | ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;

        inner.BorderStyle = BorderStyle.None;
        inner.AutoSize = false;
        inner.BackColor = BasaltoTheme.SurfaceRaised;
        inner.ForeColor = BasaltoTheme.OnSurfacePrimary;
        inner.ReadOnly = isReadOnly;
        inner.GotFocus += (_, _) =>
        {
            focused = true;
            Invalidate();
        };
        inner.LostFocus += (_, _) =>
        {
            focused = false;
            Invalidate();
        };
        inner.Enter += (_, _) => Invalidate();
        inner.Leave += (_, _) => Invalidate();
        inner.TextChanged += (_, _) =>
        {
            OnTextChanged(EventArgs.Empty);
            Invalidate();
        };

        Controls.Add(inner);
        UpdateLayoutMetrics();
        UpdateInnerColors();
    }

    private int GetInputHeight() => textBoxSize switch
    {
        Core.Controls.TextBoxSize.Small => 32,
        Core.Controls.TextBoxSize.Large => 48,
        _ => 40,
    };

    private int TopOffset => string.IsNullOrEmpty(label) ? 0 : LabelHeight;

    private int BottomOffset => string.IsNullOrEmpty(helperText) && string.IsNullOrEmpty(errorText) ? 0 : MessageHeight;

    private Rectangle GetInputBounds()
    {
        return new Rectangle(0, TopOffset, Width, GetInputHeight());
    }

    private void UpdateLayoutMetrics()
    {
        int needed = GetInputHeight() + TopOffset + BottomOffset;
        MinimumSize = new Size(0, needed);
        if (Height < needed)
        {
            Height = needed;
        }

        LayoutInner();
    }

    private void LayoutInner()
    {
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        Rectangle field = GetInputBounds();
        int textHeight = Math.Max(16, Font.Height + 2);
        int top = field.Top + Math.Max(2, (field.Height - textHeight) / 2);
        inner.Bounds = new Rectangle(12, top, Math.Max(10, field.Width - 24), textHeight);
    }

    private void UpdateInnerColors()
    {
        bool enabled = Enabled;
        Color surface = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        inner.BackColor = surface;
        inner.ForeColor = !enabled
            ? BasaltoTheme.OnSurfaceDisabled
            : isReadOnly ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfacePrimary;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        inner.Enabled = Enabled;
        UpdateInnerColors();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        inner.Font = Font;
        LayoutInner();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutInner();
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        hovered = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        hovered = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        inner.Focus();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        bool isFocused = focused || inner.Focused;
        Rectangle bounds = GetInputBounds();
        bounds.Inflate(-1, -1);

        Color backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color borderColor = !enabled ? BasaltoTheme.BorderHairline
            : hasError ? BasaltoTheme.DangerDefault
            : isFocused ? BasaltoTheme.FocusRing
            : hovered ? BasaltoTheme.BorderStrong
            : BasaltoTheme.BorderControl;

        using (var path = CreateRoundedRectanglePath(bounds, 10))
        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, isFocused || hasError ? 2f : 1f))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        if (!string.IsNullOrEmpty(label))
        {
            using var labelFont = new Font(Font, FontStyle.Bold);
            string labelText = required ? $"{label} *" : label;
            TextRenderer.DrawText(
                graphics,
                labelText,
                labelFont,
                new Rectangle(0, 0, Width, LabelHeight),
                enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        if (maxLength > 0 && maxLength < int.MaxValue && !string.IsNullOrEmpty(inner.Text))
        {
            string counter = $"{inner.Text.Length} / {maxLength}";
            Size counterSize = TextRenderer.MeasureText(counter, Font);
            var counterPoint = new Point(
                bounds.Right - counterSize.Width - 8,
                bounds.Bottom - counterSize.Height - 2);
            Color counterColor = inner.Text.Length > maxLength * 0.9 ? BasaltoTheme.AccentPressed : BasaltoTheme.OnSurfaceSecondary;
            TextRenderer.DrawText(graphics, counter, Font, counterPoint, counterColor);
        }

        string? message = hasError ? errorText : helperText;
        if (!string.IsNullOrEmpty(message))
        {
            using var helperFont = new Font(Font.FontFamily, 9f);
            TextRenderer.DrawText(
                graphics,
                message,
                helperFont,
                new Rectangle(0, Height - MessageHeight, Width, MessageHeight),
                hasError
                    ? (enabled ? BasaltoTheme.DangerDefault : BasaltoTheme.OnSurfaceDisabled)
                    : (enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Max(2, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            inner.Dispose();
        }

        base.Dispose(disposing);
    }
}
