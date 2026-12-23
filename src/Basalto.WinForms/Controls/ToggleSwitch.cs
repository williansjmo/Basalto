using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled toggle switch for boolean settings.
/// </summary>
[ToolboxItem(true)]
[Description("A styled toggle switch for boolean settings.")]
public class ToggleSwitch : Control
{
    private bool isChecked;
    private string? label;
    private Core.Controls.ToggleSwitchSize toggleSwitchSize = Core.Controls.ToggleSwitchSize.Medium;

    /// <summary>Gets or sets the checked state.</summary>
    [Description("Gets or sets the checked state.")]
    [DefaultValue(false)]
    public bool IsChecked
    {
        get => isChecked;
        set
        {
            if (isChecked != value)
            {
                isChecked = value;
                Invalidate();
            }
        }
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
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the size variant.</summary>
    [Description("Gets or sets the size variant.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.ToggleSwitchSize ToggleSwitchSizeMode
    {
        get => toggleSwitchSize;
        set
        {
            if (toggleSwitchSize != value)
            {
                toggleSwitchSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="ToggleSwitch"/> class.</summary>
    public ToggleSwitch()
    {
        BackColor = Color.Transparent;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
    }

    private void UpdateSize()
    {
        (int trackWidth, int trackHeight, int thumbSize) = toggleSwitchSize switch
        {
            Core.Controls.ToggleSwitchSize.Small => (28, 16, 12),
            Core.Controls.ToggleSwitchSize.Large => (44, 24, 20),
            _ => (36, 20, 16),
        };
        Size = new Size(trackWidth + 60, trackHeight + 8);
    }

    /// <inheritdoc />
    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        IsChecked = !IsChecked;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        (int trackWidth, int trackHeight, int thumbSize) = toggleSwitchSize switch
        {
            Core.Controls.ToggleSwitchSize.Small => (28, 16, 12),
            Core.Controls.ToggleSwitchSize.Large => (44, 24, 20),
            _ => (36, 20, 16),
        };

        Rectangle trackRect = new(0, (Height - trackHeight) / 2, trackWidth, trackHeight);

        bool enabled = Enabled;
        Color trackColor = IsChecked ? BasaltoTheme.AccentDefault : BasaltoTheme.BorderControl;

        if (!enabled)
        {
            trackColor = BasaltoTheme.BorderHairline;
        }

        using (var path = CreateRoundedRectanglePath(trackRect, trackHeight / 2))
        using (var brush = new SolidBrush(trackColor))
        {
            graphics.FillPath(brush, path);
        }

        // Draw thumb
        int thumbX = IsChecked ? trackRect.Right - thumbSize - 2 : 2;
        Rectangle thumbRect = new(thumbX, trackRect.Y + (trackHeight - thumbSize) / 2, thumbSize, thumbSize);
        using (var brush = new SolidBrush(enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken))
        {
            graphics.FillEllipse(brush, thumbRect);
        }

        // Draw label
        if (!string.IsNullOrEmpty(Label))
        {
            TextRenderer.DrawText(
                graphics,
                Label,
                Font,
                new Rectangle(trackWidth + 8, 0, Width - trackWidth - 8, Height),
                enabled ? ForeColor : BasaltoTheme.OnSurfaceDisabled,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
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
