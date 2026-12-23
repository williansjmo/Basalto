using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled action button with variants, sizes, icon support and loading state.
/// </summary>
[ToolboxItem(true)]
[Description("A styled action button with variants, sizes, icon support and loading state.")]
public class Button : System.Windows.Forms.Button
{
    private ButtonVariant variant = ButtonVariant.Primary;
    private Core.Controls.ButtonSize buttonSize = Core.Controls.ButtonSize.Medium;
    private bool isLoading;
    private bool isHovered;
    private bool isPressed;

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

    /// <summary>Gets or sets whether the button shows a loading spinner.</summary>
    [Description("Gets or sets whether the button shows a loading spinner.")]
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

    /// <summary>Initializes a new instance of the <see cref="Button"/> class.</summary>
    public Button()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Color.Transparent;
        FlatAppearance.MouseDownBackColor = Color.Transparent;
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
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
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Parent?.BackColor ?? BasaltoTheme.SurfaceBase);

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        Color backColor = GetBackColor();
        Color foreColor = GetForeColor();
        Color borderColor = GetBorderColor();

        using (var path = CreateRoundedRectanglePath(bounds, 10))
        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, 1))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        TextRenderer.DrawText(
            graphics,
            Text,
            Font,
            bounds,
            foreColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private Color GetBackColor()
    {
        if (!Enabled)
        {
            return BasaltoTheme.SurfaceSunken;
        }

        return variant switch
        {
            ButtonVariant.Primary => isPressed ? BasaltoTheme.AccentPressed : isHovered ? BasaltoTheme.AccentHover : BasaltoTheme.AccentDefault,
            ButtonVariant.Secondary => BasaltoTheme.SurfaceRaised,
            ButtonVariant.Outline => Color.Transparent,
            ButtonVariant.Ghost => Color.Transparent,
            ButtonVariant.Danger => isPressed ? BasaltoTheme.AccentPressed : isHovered ? BasaltoTheme.AccentHover : BasaltoTheme.AccentDefault,
            _ => BasaltoTheme.AccentDefault,
        };
    }

    private Color GetForeColor()
    {
        if (!Enabled)
        {
            return BasaltoTheme.OnSurfaceDisabled;
        }

        return variant switch
        {
            ButtonVariant.Primary => BasaltoTheme.OnAccent,
            ButtonVariant.Secondary => BasaltoTheme.OnSurfacePrimary,
            ButtonVariant.Outline => BasaltoTheme.OnSurfacePrimary,
            ButtonVariant.Ghost => BasaltoTheme.OnSurfacePrimary,
            ButtonVariant.Danger => BasaltoTheme.OnAccent,
            _ => BasaltoTheme.OnAccent,
        };
    }

    private Color GetBorderColor()
    {
        if (!Enabled)
        {
            return BasaltoTheme.BorderHairline;
        }

        return variant switch
        {
            ButtonVariant.Primary => Color.Transparent,
            ButtonVariant.Secondary => Color.Transparent,
            ButtonVariant.Outline => BasaltoTheme.BorderControl,
            ButtonVariant.Ghost => Color.Transparent,
            ButtonVariant.Danger => Color.Transparent,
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
