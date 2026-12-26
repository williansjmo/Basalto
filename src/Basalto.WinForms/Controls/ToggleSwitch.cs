using System;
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
    private bool hovered;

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
                CheckedChanged?.Invoke(this, EventArgs.Empty);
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
                UpdateSize();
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

    /// <summary>Raised when <see cref="IsChecked"/> changes.</summary>
    public event EventHandler? CheckedChanged;

    /// <summary>Initializes a new instance of the <see cref="ToggleSwitch"/> class.</summary>
    public ToggleSwitch()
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
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        TabStop = true;
        AccessibleRole = AccessibleRole.CheckButton;
        Cursor = Cursors.Hand;
        UpdateSize();
        EnabledChanged += (_, _) =>
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        };
    }

    private (int TrackWidth, int TrackHeight, int ThumbSize) GetMetrics() => toggleSwitchSize switch
    {
        Core.Controls.ToggleSwitchSize.Small => (28, 16, 12),
        Core.Controls.ToggleSwitchSize.Large => (44, 24, 20),
        _ => (36, 20, 16),
    };

    private void UpdateSize()
    {
        (int trackWidth, int trackHeight, _) = GetMetrics();
        int labelWidth = string.IsNullOrEmpty(label) ? 0 : TextRenderer.MeasureText(label, Font).Width + 10;
        int textHeight = TextRenderer.MeasureText("Ag", Font).Height;
        Size = new Size(trackWidth + labelWidth, Math.Max(trackHeight, textHeight) + 6);
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateSize();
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

        Focus();
        IsChecked = !IsChecked;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled)
        {
            return;
        }

        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
        {
            IsChecked = !IsChecked;
            e.Handled = true;
        }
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
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        (int trackWidth, int trackHeight, int thumbSize) = GetMetrics();

        Rectangle trackRect = new(0, (Height - trackHeight) / 2, trackWidth, trackHeight);

        bool enabled = Enabled;
        Color trackColor = IsChecked
            ? (enabled ? (hovered ? BasaltoTheme.AccentHover : BasaltoTheme.AccentDefault) : BasaltoTheme.BorderHairline)
            : (enabled ? (hovered ? BasaltoTheme.BorderStrong : BasaltoTheme.BorderControl) : BasaltoTheme.BorderHairline);

        if (Focused && enabled)
        {
            using var focusPen = new Pen(BasaltoTheme.FocusRing, 2f);
            graphics.DrawPath(
                focusPen,
                CreateRoundedRectanglePath(
                    new Rectangle(trackRect.X - 3, trackRect.Y - 3, trackRect.Width + 6, trackRect.Height + 6),
                    (trackRect.Height / 2) + 3));
        }

        using (var path = CreateRoundedRectanglePath(trackRect, trackRect.Height / 2))
        using (var brush = new SolidBrush(trackColor))
        {
            graphics.FillPath(brush, path);
        }

        int thumbX = IsChecked ? trackRect.Right - thumbSize - 2 : trackRect.X + 2;
        Rectangle thumbRect = new(thumbX, trackRect.Y + ((trackHeight - thumbSize) / 2), thumbSize, thumbSize);
        using (var brush = new SolidBrush(enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken))
        {
            graphics.FillEllipse(brush, thumbRect);
        }

        if (!string.IsNullOrEmpty(Label))
        {
            TextRenderer.DrawText(
                graphics,
                Label,
                Font,
                new Rectangle(trackWidth + 8, 0, Width - trackWidth - 8, Height),
                enabled ? ForeColor : BasaltoTheme.OnSurfaceDisabled,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine);
        }
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Max(1, radius * 2);
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Invalidate();
    }
}
