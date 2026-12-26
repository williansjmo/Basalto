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
    private double? _hoverValue;

    /// <summary>Gets or sets the current rating value (0 to <see cref="Max"/>).</summary>
    [Description("Gets or sets the current rating value (0 to Max).")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Value
    {
        get => _value;
        set
        {
            value = Math.Round(Math.Clamp(value, 0, Max) * 2) / 2;
            if (!_value.Equals(value))
            {
                _value = value;
                ValueChanged?.Invoke(this, EventArgs.Empty);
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
            if (_max != value && value > 0)
            {
                _max = value;
                _value = Math.Clamp(_value, 0, _max);
                UpdateMinimumSize();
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
                UpdateMinimumSize();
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
                _hoverValue = null;
                Cursor = CanInteract ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }
    }

    /// <summary>Raised when <see cref="Value"/> changes.</summary>
    public event EventHandler? ValueChanged;

    private bool CanInteract => Enabled && !ReadOnly;

    /// <summary>Initializes a new instance of the <see cref="Rating"/> class.</summary>
    public Rating()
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
        TabStop = true;
        AccessibleRole = AccessibleRole.Slider;
        UpdateMinimumSize();
        Size = new Size(180, 32);
        Cursor = Cursors.Hand;
        EnabledChanged += (_, _) => UpdateEnabledState();
    }

    private void UpdateEnabledState()
    {
        Cursor = CanInteract ? Cursors.Hand : Cursors.Default;
        if (!Enabled)
        {
            _hoverValue = null;
        }

        Invalidate();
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

    private void UpdateMinimumSize()
    {
        int starSize = Math.Min(GetStarSize(), 24);
        int gap = Math.Min(GetStarGap(), 4);
        MinimumSize = new Size((Max * (starSize + gap)) - gap, starSize);
    }

    private Rectangle GetStarBounds(int index)
    {
        int starSize = GetStarSize();
        int gap = GetStarGap();
        int y = (Height - starSize) / 2;
        return new Rectangle(index * (starSize + gap), y, starSize, starSize);
    }

    private double? GetStarValueAt(Point point)
    {
        for (int i = 0; i < Max; i++)
        {
            Rectangle rect = GetStarBounds(i);
            if (!rect.Contains(point))
            {
                continue;
            }

            float ratio = (point.X - rect.Left) / (float)rect.Width;
            return ratio <= 0.5f ? i + 0.5 : i + 1;
        }

        return null;
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!CanInteract || e.Button != MouseButtons.Left)
        {
            return;
        }

        Focus();
        double? starValue = GetStarValueAt(e.Location);
        if (starValue.HasValue)
        {
            _hoverValue = starValue;
            Value = starValue.Value;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!CanInteract)
        {
            return;
        }

        double? starValue = GetStarValueAt(e.Location);
        if (!Nullable.Equals(_hoverValue, starValue))
        {
            _hoverValue = starValue;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverValue.HasValue)
        {
            _hoverValue = null;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!CanInteract)
        {
            return;
        }

        double next = _value;
        switch (e.KeyCode)
        {
            case Keys.Left:
            case Keys.Down:
                next = _value - 0.5;
                break;
            case Keys.Right:
            case Keys.Up:
                next = _value + 0.5;
                break;
            case Keys.Home:
                next = 0;
                break;
            case Keys.End:
                next = Max;
                break;
            default:
                return;
        }

        Value = next;
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        double displayValue = _hoverValue ?? Value;
        bool enabled = Enabled;
        bool interactive = CanInteract;
        Color emptyColor = enabled ? BasaltoTheme.BorderHairline : BasaltoTheme.BorderHairline;
        Color valueColor = !enabled
            ? BasaltoTheme.OnSurfaceDisabled
            : interactive && _hoverValue.HasValue
                ? BasaltoTheme.AccentHover
                : BasaltoTheme.SelectionIndicator;

        for (int i = 1; i <= Max; i++)
        {
            Rectangle starRect = GetStarBounds(i - 1);
            PointF[] points = GetStarPoints(starRect);
            using (var emptyBrush = new SolidBrush(emptyColor))
            {
                graphics.FillPolygon(emptyBrush, points);
            }

            double fill = Math.Clamp(displayValue - (i - 1), 0, 1);
            if (fill <= 0)
            {
                continue;
            }

            GraphicsState state = graphics.Save();
            if (fill < 1)
            {
                graphics.SetClip(new RectangleF(starRect.Left, starRect.Top, starRect.Width * (float)fill, starRect.Height));
            }

            using (var valueBrush = new SolidBrush(valueColor))
            {
                graphics.FillPolygon(valueBrush, points);
            }

            graphics.Restore(state);
        }

        if (Focused && Enabled && !ReadOnly)
        {
            int starSize = GetStarSize();
            int width = (Max * (starSize + GetStarGap())) - GetStarGap();
            Rectangle focusRect = new(1, ((Height - starSize) / 2) - 3, width + 2, starSize + 6);
            using var focusPen = new Pen(BasaltoTheme.FocusRing, 2f);
            graphics.DrawRectangle(focusPen, focusRect);
        }
    }

    private static PointF[] GetStarPoints(Rectangle bounds)
    {
        var points = new PointF[10];
        float cx = bounds.Left + (bounds.Width / 2f);
        float cy = bounds.Top + (bounds.Height / 2f);
        float outerRadius = bounds.Width / 2f;
        float innerRadius = outerRadius * 0.38f;

        for (int i = 0; i < 10; i++)
        {
            double angle = (Math.PI / 2) + (i * Math.PI / 5);
            float radius = i % 2 == 0 ? outerRadius : innerRadius;
            points[i] = new PointF(
                cx + (float)(radius * Math.Cos(angle)),
                cy - (float)(radius * Math.Sin(angle)));
        }

        return points;
    }
}
