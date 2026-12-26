using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A button with a toggleable state (pressed/unpressed).
/// </summary>
[ToolboxItem(true)]
[Description("A button with a toggleable state (pressed/unpressed).")]
public class ToggleButton : System.Windows.Forms.Button
{
    private ButtonVariant variant = ButtonVariant.Outline;
    private Core.Controls.ButtonSize buttonSize = Core.Controls.ButtonSize.Medium;
    private bool isChecked;
    private bool isHovered;
    private bool isPressed;
    private bool isLoading;

    /// <summary>Gets or sets the visual variant of the button.</summary>
    [Description("Gets or sets the visual variant of the button.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public ButtonVariant Variant
    {
        get => variant;
        set
        {
            if (variant != value)
            {
                variant = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the size of the button.</summary>
    [Description("Gets or sets the size of the button.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.ButtonSize ButtonSizeMode
    {
        get => buttonSize;
        set
        {
            if (buttonSize != value)
            {
                buttonSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the toggle state.</summary>
    [Description("Gets or sets the toggle state.")]
    [DefaultValue(false)]
    public bool IsChecked
    {
        get => isChecked;
        set
        {
            if (isChecked != value)
            {
                isChecked = value;
                CheckedChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the toggle button shows a loading spinner.</summary>
    [Description("Gets or sets whether the toggle button shows a loading spinner.")]
    [DefaultValue(false)]
    public bool IsLoading
    {
        get => isLoading;
        set
        {
            if (isLoading != value)
            {
                isLoading = value;
                Enabled = !value;
                Invalidate();
            }
        }
    }

    /// <summary>Raised when <see cref="IsChecked"/> changes.</summary>
    public event EventHandler? CheckedChanged;

    /// <summary>Initializes a new instance of the <see cref="ToggleButton"/> class.</summary>
    public ToggleButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Color.Transparent;
        FlatAppearance.MouseDownBackColor = Color.Transparent;
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        SetStyle(
            ControlStyles.UserPaint
            | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor,
            true);
        UpdateSize();
        EnabledChanged += (_, _) =>
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        };
    }

    private void UpdateSize()
    {
        Size = buttonSize switch
        {
            Core.Controls.ButtonSize.Small => new Size(80, 32),
            Core.Controls.ButtonSize.Large => new Size(120, 48),
            _ => new Size(100, 40),
        };
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        isHovered = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        isHovered = false;
        isPressed = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        isPressed = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        isPressed = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!Enabled)
        {
            return;
        }

        IsChecked = !IsChecked;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        bool enabled = Enabled && !isLoading;
        Color backColor = GetBackColor(enabled);
        Color foreColor = enabled ? GetForeColor() : BasaltoTheme.OnSurfaceDisabled;
        Color borderColor = GetBorderColor(enabled);

        if (!enabled)
        {
            backColor = BasaltoTheme.SurfaceSunken;
            borderColor = Color.Transparent;
        }

        using (var path = CreateRoundedRectanglePath(bounds, 8))
        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, 1))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        Rectangle textBounds = bounds;
        if (isLoading)
        {
            DrawSpinner(graphics, bounds, foreColor);
            textBounds = new Rectangle(bounds.X + 12, bounds.Y, bounds.Width - 12, bounds.Height);
        }

        TextRenderer.DrawText(
            graphics,
            Text,
            Font,
            textBounds,
            foreColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private static void DrawSpinner(Graphics graphics, Rectangle bounds, Color color)
    {
        int size = 14;
        Rectangle spinnerRect = new(bounds.X + 12, bounds.Y + ((bounds.Height - size) / 2), size, size);
        using var pen = new Pen(color, 2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        graphics.DrawArc(pen, spinnerRect, -90, 240);
    }

    private Color GetBackColor(bool enabled)
    {
        if (!enabled)
        {
            return BasaltoTheme.SurfaceSunken;
        }

        if (isChecked)
        {
            return isPressed ? BasaltoTheme.AccentPressed : isHovered ? BasaltoTheme.AccentHover : BasaltoTheme.AccentDefault;
        }

        return variant switch
        {
            ButtonVariant.Primary => isPressed ? BasaltoTheme.AccentPressed : isHovered ? BasaltoTheme.AccentHover : BasaltoTheme.AccentDefault,
            ButtonVariant.Secondary => isPressed ? BasaltoTheme.BorderHairline : isHovered ? BasaltoTheme.BorderHairline : BasaltoTheme.SurfaceSunken,
            ButtonVariant.Outline => isPressed ? BasaltoTheme.SurfaceSunken : isHovered ? BasaltoTheme.SurfaceSunken : Color.Transparent,
            ButtonVariant.Ghost => isPressed ? BasaltoTheme.SurfaceSunken : isHovered ? BasaltoTheme.SurfaceSunken : Color.Transparent,
            ButtonVariant.Danger => isPressed ? BasaltoTheme.AccentPressed : isHovered ? BasaltoTheme.AccentHover : BasaltoTheme.AccentDefault,
            _ => Color.Transparent,
        };
    }

    private Color GetForeColor()
    {
        if (isChecked)
        {
            return BasaltoTheme.OnAccent;
        }

        return variant switch
        {
            ButtonVariant.Primary => BasaltoTheme.OnAccent,
            ButtonVariant.Secondary => BasaltoTheme.OnSurfacePrimary,
            ButtonVariant.Outline => BasaltoTheme.OnSurfacePrimary,
            ButtonVariant.Ghost => BasaltoTheme.OnSurfacePrimary,
            ButtonVariant.Danger => BasaltoTheme.OnAccent,
            _ => BasaltoTheme.OnSurfacePrimary,
        };
    }

    private Color GetBorderColor(bool enabled)
    {
        if (!enabled || isChecked)
        {
            return Color.Transparent;
        }

        return variant switch
        {
            ButtonVariant.Outline => BasaltoTheme.BorderStrong,
            _ => Color.Transparent,
        };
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
