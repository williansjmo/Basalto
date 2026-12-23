using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A rating control with star-based input, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A rating control with star-based input, painted with Basalto styling.")]
public class Rating : Control
{
    private double _value;
    private int _max = 5;
    private RatingSize _size = RatingSize.Medium;
    private bool _readOnly;

    /// <summary>Gets or sets the current rating value (0 to <see cref="Max"/>).</summary>
    [Description("Gets or sets the current rating value (0 to Max).")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Value
    {
        get => _value;
        set
        {
            value = Math.Clamp(value, 0, Max);
            if (_value != value)
            {
                _value = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the maximum number of stars.</summary>
    [Description("Gets or sets the maximum number of stars.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Max
    {
        get => _max;
        set
        {
            if (_max != value)
            {
                _max = Math.Max(1, value);
                Value = Math.Clamp(_value, 0, _max);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the visual density.</summary>
    [Description("Gets or sets the visual density.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public RatingSize SizeMode
    {
        get => _size;
        set
        {
            if (_size != value)
            {
                _size = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the rating is read-only.</summary>
    [Description("Gets or sets whether the rating is read-only.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ReadOnly
    {
        get => _readOnly;
        set
        {
            if (_readOnly != value)
            {
                _readOnly = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="Rating"/> class.</summary>
    public Rating()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        MinimumSize = new Size(Max * 24, 24);
        Size = new Size(Max * 32, 32);
        Click += (_, _) =>
        {
            if (!Enabled || ReadOnly) return;
            var star = GetStarAt(PointToClient(Cursor.Position));
            if (star >= 1 && star <= Max) Value = star;
        };
        MouseMove += (_, e) =>
        {
            if (!Enabled || ReadOnly) return;
            var star = GetStarAt(e.Location);
            if (star >= 1 && star <= Max) Value = star;
        };
        MouseLeave += (_, _) => { /* restore to value on leave */ };
    }

    private int GetStarAt(Point p)
    {
        var starSize = GetStarSize();
        var gap = GetStarGap();
        for (int i = 0; i < Max; i++)
        {
            var starRect = new Rectangle(i * (starSize + gap), 0, starSize, starSize);
            if (starRect.Contains(p)) return i + 1;
        }
        return 0;
    }

    private int GetStarSize() => SizeMode switch
    {
        RatingSize.Small => 24,
        RatingSize.Large => 40,
        _ => 32,
    };

    private int GetStarGap() => SizeMode switch
    {
        RatingSize.Small => 4,
        RatingSize.Large => 8,
        _ => 6,
    };

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var starSize = GetStarSize();
        var gap = GetStarGap();
        var y = (Height - starSize) / 2;

        var enabled = Enabled;
        var emptyColor = enabled ? BasaltoTheme.BorderControl : BasaltoTheme.BorderHairline;
        var valueColor = BasaltoTheme.SelectionIndicator;

        for (int i = 1; i <= Max; i++)
        {
            var x = (i - 1) * (starSize + gap);
            var starRect = new Rectangle(x, y, starSize, starSize);
            var isFilled = Value >= i;
            var isHalf = Value > i - 1 && Value < i;

            var starBrush = isFilled ? new SolidBrush(valueColor) : new SolidBrush(emptyColor);
            using (starBrush)
            {
                graphics.FillPolygon(starBrush, GetStarPoints(starRect));
            }
        }
    }

    private static PointF[] GetStarPoints(Rectangle bounds)
    {
        var points = new PointF[10];
        var cx = bounds.Left + bounds.Width / 2f;
        var cy = bounds.Top + bounds.Height / 2f;
        var outerRadius = bounds.Width / 2f;
        var innerRadius = outerRadius * 0.38f;

        for (int i = 0; i < 10; i++)
        {
            var angle = Math.PI / 2 + i * Math.PI / 5;
            var radius = i % 2 == 0 ? outerRadius : innerRadius;
            points[i] = new PointF(cx + (float)(radius * Math.Cos(angle)), cy - (float)(radius * Math.Sin(angle)));
        }
        return points;
    }
}
