using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled circular progress indicator (ring) for determinate and indeterminate states.
/// </summary>
[ToolboxItem(true)]
[Description("A styled circular progress indicator (ring) for determinate and indeterminate states.")]
public class ProgressRing : Control
{
    private int minimum;
    private int maximum = 100;
    private int value;
    private bool isIndeterminate;
    private Core.Controls.ProgressRingSize progressRingSize = Core.Controls.ProgressRingSize.Medium;
    private System.Windows.Forms.Timer? animationTimer;
    private float animationAngle;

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

    /// <summary>Gets or sets whether the progress ring is running an indeterminate animation.</summary>
    [Description("Gets or sets whether the progress ring is running an indeterminate animation.")]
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

    /// <summary>Gets or sets the progress ring size.</summary>
    [Description("Gets or sets the progress ring size.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.ProgressRingSize ProgressRingSizeMode
    {
        get => progressRingSize;
        set
        {
            if (progressRingSize != value)
            {
                progressRingSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="ProgressRing"/> class.</summary>
    public ProgressRing()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
    }

    private void UpdateSize()
    {
        int size = progressRingSize switch
        {
            Core.Controls.ProgressRingSize.Small => 32,
            Core.Controls.ProgressRingSize.Large => 64,
            _ => 48,
        };
        Size = new Size(size, size);
    }

    private void StartAnimation()
    {
        animationTimer ??= new System.Windows.Forms.Timer { Interval = 50 };
        animationTimer.Tick += (_, _) =>
        {
            animationAngle = (animationAngle + 10) % 360;
            Invalidate();
        };
        animationTimer.Start();
    }

    private void StopAnimation()
    {
        animationTimer?.Stop();
        animationAngle = 0;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-4, -4);

        // Draw track
        using (var pen = new Pen(BasaltoTheme.SurfaceSunken, 4) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            graphics.DrawArc(pen, bounds, 0, 360);
        }

        // Draw indicator
        using (var pen = new Pen(BasaltoTheme.AccentDefault, 4) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            if (isIndeterminate)
            {
                graphics.DrawArc(pen, bounds, animationAngle, 90);
            }
            else
            {
                int range = maximum - minimum;
                float progress = range > 0 ? (float)(value - minimum) / range : 0;
                float sweepAngle = progress * 360;
                if (sweepAngle > 0)
                {
                    graphics.DrawArc(pen, bounds, -90, sweepAngle);
                }
            }
        }
    }

    /// <summary>Releases the resources used by the <see cref="ProgressRing"/>.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            animationTimer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
