using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A slider for selecting a numeric value within a range, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A slider for selecting a numeric value within a range, painted with Basalto styling.")]
public class Slider : Control
{
    private const int ThumbSize = 16;
    private const int TrackThickness = 6;
    private const int EdgePadding = 10;
    private const int ValueArea = 40;

    private double _minimum;
    private double _maximum = 100;
    private double _step = 1;
    private double _value;
    private bool _vertical;
    private bool _hovered;
    private bool _dragging;
    private bool _focused;

    /// <summary>Gets or sets the current value.</summary>
    [Description("Gets or sets the current value.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Value
    {
        get => _value;
        set
        {
            double snapped = Snap(value);
            if (!_value.Equals(snapped))
            {
                _value = snapped;
                ValueChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the minimum value.</summary>
    [Description("Gets or sets the minimum value.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Minimum
    {
        get => _minimum;
        set
        {
            if (_minimum.Equals(value) || value >= _maximum)
            {
                return;
            }

            _minimum = value;
            OnRangeChanged();
        }
    }

    /// <summary>Gets or sets the maximum value.</summary>
    [Description("Gets or sets the maximum value.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Maximum
    {
        get => _maximum;
        set
        {
            if (_maximum.Equals(value) || value <= _minimum)
            {
                return;
            }

            _maximum = value;
            OnRangeChanged();
        }
    }

    /// <summary>Gets or sets the step increment.</summary>
    [Description("Gets or sets the step increment.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Step
    {
        get => _step;
        set
        {
            if (!_step.Equals(value) && value > 0)
            {
                _step = value;
                Value = Value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the slider is stacked vertically.</summary>
    [Description("Gets or sets whether the slider is stacked vertically.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Vertical
    {
        get => _vertical;
        set
        {
            if (_vertical == value)
            {
                return;
            }

            bool shouldSwap = (value && Width > Height) || (!value && Height > Width);
            _vertical = value;
            if (shouldSwap)
            {
                Size = new Size(Height, Width);
            }

            Invalidate();
        }
    }

    /// <summary>Gets or sets whether the slider is disabled.</summary>
    [Description("Gets or sets whether the slider is disabled.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsDisabled
    {
        get => !Enabled;
        set => Enabled = !value;
    }

    /// <summary>Raised when <see cref="Value"/> changes.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="Slider"/> class.</summary>
    public Slider()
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
        MinimumSize = new Size(120, 32);
        Size = new Size(300, 40);
        Cursor = Cursors.Hand;
        EnabledChanged += (_, _) => UpdateCursor();
    }

    private double Snap(double value)
    {
        value = Math.Clamp(value, _minimum, _maximum);
        if (_step > 0)
        {
            value = _minimum + (Math.Round((value - _minimum) / _step, MidpointRounding.AwayFromZero) * _step);
            value = Math.Clamp(value, _minimum, _maximum);
            value = Math.Round(value, 6);
        }

        return value;
    }

    private void OnRangeChanged()
    {
        _value = Snap(_value);
        Invalidate();
    }

    private void UpdateCursor()
    {
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
    }

    private Rectangle GetTrackRectangle()
    {
        if (_vertical)
        {
            int usableHeight = Math.Max(ThumbSize, Height - EdgePadding * 2 - 20);
            int x = (Width - TrackThickness) / 2;
            return new Rectangle(x, EdgePadding, TrackThickness, usableHeight);
        }

        int usableWidth = Math.Max(ThumbSize, Width - EdgePadding * 2 - ValueArea);
        int y = (Height - TrackThickness) / 2;
        return new Rectangle(EdgePadding, y, usableWidth, TrackThickness);
    }

    private float GetRatio()
    {
        double range = _maximum - _minimum;
        return range <= 0 ? 0f : (float)((_value - _minimum) / range);
    }

    private PointF GetThumbCenter()
    {
        Rectangle track = GetTrackRectangle();
        float ratio = GetRatio();
        if (_vertical)
        {
            float y = track.Bottom - (ratio * track.Height);
            return new PointF(track.X + (track.Width / 2f), y);
        }

        float x = track.Left + (ratio * track.Width);
        return new PointF(x, track.Y + (track.Height / 2f));
    }

    private void UpdateFromPoint(Point point)
    {
        Rectangle track = GetTrackRectangle();
        float ratio = _vertical
            ? 1f - ((point.Y - track.Top) / (float)track.Height)
            : (point.X - track.Left) / (float)track.Width;
        ratio = Math.Clamp(ratio, 0f, 1f);
        Value = _minimum + (ratio * (_maximum - _minimum));
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left)
        {
            return;
        }

        Focus();
        _dragging = true;
        Capture = true;
        UpdateFromPoint(e.Location);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_dragging && Enabled)
        {
            UpdateFromPoint(e.Location);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_dragging)
        {
            _dragging = false;
            Capture = false;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!Enabled || !Focused)
        {
            return;
        }

        double delta = (_step > 0 ? _step : 1) * Math.Sign(e.Delta);
        Value = _value + delta;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled)
        {
            return;
        }

        double step = _step > 0 ? _step : 1;
        double next = _value;
        switch (e.KeyCode)
        {
            case Keys.Left:
            case Keys.Down:
                next = _value - step;
                break;
            case Keys.Right:
            case Keys.Up:
                next = _value + step;
                break;
            case Keys.PageDown:
                next = _value - (step * 10);
                break;
            case Keys.PageUp:
                next = _value + (step * 10);
                break;
            case Keys.Home:
                next = _minimum;
                break;
            case Keys.End:
                next = _maximum;
                break;
            default:
                return;
        }

        Value = next;
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        _focused = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        _focused = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        UpdateCursor();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        Color trackColor = enabled ? BasaltoTheme.BorderHairline : BasaltoTheme.BorderHairline;
        Color valueColor = enabled ? BasaltoTheme.SelectionIndicator : BasaltoTheme.OnSurfaceDisabled;
        Color thumbFill = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color thumbBorder = enabled
            ? (_dragging ? BasaltoTheme.AccentPressed : _hovered ? BasaltoTheme.AccentHover : BasaltoTheme.AccentDefault)
            : BasaltoTheme.BorderHairline;
        Color valueTextColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;

        Rectangle track = GetTrackRectangle();
        PointF center = GetThumbCenter();

        using (var trackPath = CreateRoundedRectanglePath(track, TrackThickness / 2f))
        using (var trackBrush = new SolidBrush(trackColor))
        {
            graphics.FillPath(trackBrush, trackPath);
        }

        RectangleF activeRect;
        if (_vertical)
        {
            activeRect = new RectangleF(track.X, center.Y, track.Width, track.Bottom - center.Y);
        }
        else
        {
            activeRect = new RectangleF(track.X, track.Y, center.X - track.X, track.Height);
        }

        if (activeRect.Width > 0 && activeRect.Height > 0)
        {
            using var activePath = CreateRoundedRectanglePath(Rectangle.Round(activeRect), TrackThickness / 2f);
            using var activeBrush = new SolidBrush(valueColor);
            graphics.FillPath(activeBrush, activePath);
        }

        RectangleF thumbRect = new(
            center.X - (ThumbSize / 2f),
            center.Y - (ThumbSize / 2f),
            ThumbSize,
            ThumbSize);

        if (_focused && enabled)
        {
            using var focusPen = new Pen(BasaltoTheme.FocusRing, 2f);
            graphics.DrawEllipse(focusPen, thumbRect.X - 3, thumbRect.Y - 3, ThumbSize + 6, ThumbSize + 6);
        }

        using (var thumbBrush = new SolidBrush(thumbFill))
        using (var thumbPen = new Pen(thumbBorder, 2f))
        {
            graphics.FillEllipse(thumbBrush, thumbRect);
            graphics.DrawEllipse(thumbPen, thumbRect);
        }

        string text = _value.ToString("0.##", CultureInfo.InvariantCulture);
        if (_vertical)
        {
            Rectangle textRect = new(0, Height - 20, Width, 18);
            TextRenderer.DrawText(
                graphics,
                text,
                Font,
                textRect,
                valueTextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
        else
        {
            Rectangle textRect = new(Width - ValueArea, 0, ValueArea - 4, Height);
            TextRenderer.DrawText(
                graphics,
                text,
                Font,
                textRect,
                valueTextColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, float radius)
    {
        var path = new GraphicsPath();
        float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        if (diameter <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
