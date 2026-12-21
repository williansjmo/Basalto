using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled progress bar for linear progress indication.
/// </summary>
[ToolboxItem(true)]
[Description("A styled progress bar for linear progress indication.")]
public class ProgressBar : Control
{
    private int minimum;
    private int maximum = 100;
    private int value;
    private bool isIndeterminate;
    private Core.Controls.ProgressBarSize progressBarSize = Core.Controls.ProgressBarSize.Medium;
    private System.Windows.Forms.Timer? animationTimer;
    private int animationOffset;

    /// <summary>Gets or sets the minimum value of the range.</summary>
    [Description("Gets or sets the minimum value of the range.")]
    [DefaultValue(0)]
    public int Minimum
    {
        get => minimum;
        set
        {
            if (minimum != value)
            {
                minimum = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the maximum value of the range.</summary>
    [Description("Gets or sets the maximum value of the range.")]
    [DefaultValue(100)]
    public int Maximum
    {
        get => maximum;
        set
        {
            if (maximum != value)
            {
                maximum = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the current position within the range.</summary>
    [Description("Gets or sets the current position within the range.")]
    [DefaultValue(0)]
    public int Value
    {
        get => value;
        set
        {
            int newValue = System.Math.Max(minimum, System.Math.Min(maximum, value));
            if (this.value != newValue)
            {
                this.value = newValue;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the progress bar is running an indeterminate animation.</summary>
    [Description("Gets or sets whether the progress bar is running an indeterminate animation.")]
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
                    StartAnimation();
                }
                else
                {
                    StopAnimation();
                }
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the progress bar size.</summary>
    [Description("Gets or sets the progress bar size.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.ProgressBarSize ProgressBarSizeMode
    {
        get => progressBarSize;
        set
        {
            if (progressBarSize != value)
            {
                progressBarSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="ProgressBar"/> class.</summary>
    public ProgressBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
    }

    private void UpdateSize()
    {
        int height = progressBarSize switch
        {
            Core.Controls.ProgressBarSize.Small => 4,
            Core.Controls.ProgressBarSize.Large => 12,
            _ => 8,
        };
        Size = new Size(200, height);
    }

    private void StartAnimation()
    {
        animationTimer ??= new System.Windows.Forms.Timer { Interval = 50 };
        animationTimer.Tick += (_, _) =>
        {
            animationOffset = (animationOffset + 5) % Width;
            Invalidate();
        };
        animationTimer.Start();
    }

    private void StopAnimation()
    {
        animationTimer?.Stop();
        animationOffset = 0;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;

        // Draw track
        using (var path = CreateRoundedRectanglePath(bounds, bounds.Height / 2))
        using (var brush = new SolidBrush(BasaltoTheme.SurfaceSunken))
        {
            graphics.FillPath(brush, path);
        }

        // Draw indicator
        if (isIndeterminate)
        {
            int indicatorWidth = Width / 3;
            int indicatorX = animationOffset - indicatorWidth;
            Rectangle indicatorRect = new(indicatorX, 0, indicatorWidth, Height);
            using var path = CreateRoundedRectanglePath(indicatorRect, indicatorRect.Height / 2);
            using var brush = new SolidBrush(BasaltoTheme.AccentDefault);
            graphics.FillPath(brush, path);
        }
        else
        {
            int range = maximum - minimum;
            float progress = range > 0 ? (float)(value - minimum) / range : 0;
            int indicatorWidth = (int)(progress * Width);
            if (indicatorWidth > 0)
            {
                Rectangle indicatorRect = new(0, 0, indicatorWidth, Height);
                using var path = CreateRoundedRectanglePath(indicatorRect, indicatorRect.Height / 2);
                using var brush = new SolidBrush(BasaltoTheme.AccentDefault);
                graphics.FillPath(brush, path);
            }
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

    /// <summary>Releases the resources used by the <see cref="ProgressBar"/>.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            animationTimer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
