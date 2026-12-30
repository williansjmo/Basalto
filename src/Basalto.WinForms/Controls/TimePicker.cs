using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled time picker with hour/minute spinner controls and Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A styled time picker with hour/minute spinner controls and Basalto styling.")]
public class TimePicker : Control
{
    private const int LabelHeight = 20;
    private const int MessageHeight = 18;
    private const int FieldRadius = 10;
    private const int TextInset = 12;
    private const int SpinAreaWidth = 52;

    private TimeSpan? _value;
    private TimePickerSize _size = TimePickerSize.Medium;
    private string? _label;
    private string? _helperText;
    private string? _errorText;
    private string _placeholder = "Seleccionar hora";
    private bool _required;
    private bool _readOnly;
    private bool _updatingText;
    private bool _hovered;
    private int _hoverSpin = -1;
    private Font? _valueFont;
    private readonly System.Windows.Forms.TextBox _timeText = new();

    /// <summary>Gets or sets the selected time of day.</summary>
    [Description("Gets or sets the selected time of day.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public TimeSpan? Value
    {
        get => _value;
        set
        {
            if (_value != value)
            {
                _value = value;
                UpdateTimeText();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="TimePickerSize.Medium"/>.</summary>
    [Description("Gets or sets the visual density.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(TimePickerSize.Medium)]
    public TimePickerSize SizeMode
    {
        get => _size;
        set
        {
            if (_size != value)
            {
                _size = value;
                UpdateLayout();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the associated label text.</summary>
    [Description("Gets or sets the associated label text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Label
    {
        get => _label;
        set
        {
            if (_label != value)
            {
                _label = value;
                UpdateLayout();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets optional helper text shown below the input.</summary>
    [Description("Gets or sets optional helper text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? HelperText
    {
        get => _helperText;
        set
        {
            if (_helperText != value)
            {
                _helperText = value;
                UpdateLayout();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets optional error text. When set, the picker enters the error state.</summary>
    [Description("Gets or sets optional error text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ErrorText
    {
        get => _errorText;
        set
        {
            if (_errorText != value)
            {
                _errorText = value;
                UpdateLayout();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the placeholder text shown when no time is selected.</summary>
    [Description("Gets or sets the placeholder text shown when no time is selected.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Placeholder
    {
        get => _placeholder;
        set
        {
            if (_placeholder != value)
            {
                _placeholder = value;
                UpdateTimeText();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether a time is required.</summary>
    [Description("Gets or sets whether a time is required.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsRequired
    {
        get => _required;
        set
        {
            if (_required != value)
            {
                _required = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    [Description("Gets or sets whether the picker is read-only.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsReadOnly
    {
        get => _readOnly;
        set
        {
            if (_readOnly != value)
            {
                _readOnly = value;
                UpdateColors();
                Invalidate();
            }
        }
    }

    /// <summary>Raised when <see cref="Value"/> changes.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="TimePicker"/> class.</summary>
    public TimePicker()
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
        AccessibleRole = AccessibleRole.Grouping;
        Size = new Size(220, GetInputHeight());

        _timeText.BorderStyle = BorderStyle.None;
        _timeText.AutoSize = false;
        _timeText.TextAlign = HorizontalAlignment.Center;
        _timeText.TabStop = false;
        _timeText.BackColor = BasaltoTheme.SurfaceRaised;
        _timeText.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        _timeText.GotFocus += (_, _) => Invalidate();
        _timeText.LostFocus += (_, _) => Invalidate();
        _timeText.TextChanged += (_, _) =>
        {
            if (_updatingText)
            {
                return;
            }

            if (TimeSpan.TryParse(_timeText.Text, out var ts))
            {
                Value = ts;
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        };
        _timeText.Leave += (_, _) =>
        {
            if (!_readOnly)
            {
                UpdateTimeText();
            }
        };
        _timeText.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (TimeSpan.TryParse(_timeText.Text, out var ts))
                {
                    Value = ts;
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    UpdateTimeText();
                }

                e.SuppressKeyPress = true;
            }
        };

        Controls.Add(_timeText);
        UpdateLayout();
        UpdateTimeText();
        UpdateColors();

        EnabledChanged += (_, _) => UpdateColors();
    }

    private int GetInputHeight() => _size switch
    {
        TimePickerSize.Small => 32,
        TimePickerSize.Large => 48,
        _ => 40,
    };

    private int TopOffset => string.IsNullOrEmpty(_label) ? 0 : LabelHeight;

    private int BottomOffset => string.IsNullOrEmpty(_helperText) && string.IsNullOrEmpty(_errorText) ? 0 : MessageHeight;

    private void UpdateMinimumHeight()
    {
        int height = TopOffset + GetInputHeight() + BottomOffset;
        MinimumSize = new Size(0, height);
        if (Height < height)
        {
            Height = height;
        }
    }

    private Rectangle GetFieldBounds()
    {
        Rectangle bounds = ClientRectangle;
        bounds.Y += TopOffset;
        bounds.Height = Math.Min(GetInputHeight(), Math.Max(0, bounds.Height - TopOffset));
        bounds.Inflate(-1, 0);
        return bounds;
    }

    private Rectangle GetSpinArea(Rectangle field)
    {
        int width = Math.Min(SpinAreaWidth, Math.Max(0, field.Width / 2));
        return new Rectangle(field.Right - width, field.Y, width, field.Height);
    }

    private int HitTestSpin(Point location, Rectangle field)
    {
        Rectangle area = GetSpinArea(field);
        if (!area.Contains(location))
        {
            return -1;
        }

        int halfWidth = Math.Max(1, area.Width / 2);
        int halfHeight = Math.Max(1, area.Height / 2);
        int column = location.X < area.Left + halfWidth ? 0 : 1;
        int row = location.Y < area.Top + halfHeight ? 0 : 1;
        return (row * 2) + column;
    }

    private Font GetValueFont()
    {
        float size = _size switch
        {
            TimePickerSize.Small => 9f,
            TimePickerSize.Large => 11.5f,
            _ => 10.25f,
        };
        if (_valueFont is not null && _valueFont.Size == size && _valueFont.FontFamily.Name == Font.FontFamily.Name)
        {
            return _valueFont;
        }

        var font = new Font(Font.FontFamily, size, FontStyle.Regular);
        Font? stale = _valueFont;
        _valueFont = font;
        _timeText.Font = font;
        stale?.Dispose();
        return font;
    }

    private void UpdateLayout()
    {
        UpdateMinimumHeight();
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        Font font = GetValueFont();
        Rectangle field = GetFieldBounds();
        Rectangle spinArea = GetSpinArea(field);
        int textWidth = Math.Max(10, field.Width - spinArea.Width - (TextInset * 2));
        int textHeight = Math.Min(field.Height, Math.Max(16, font.Height + 2));
        int top = field.Y + Math.Max(0, (field.Height - textHeight) / 2);
        _timeText.Bounds = new Rectangle(field.X + TextInset, top, textWidth, textHeight);
    }

    private string UpdateTimeTextValue()
    {
        return Value.HasValue ? Value.Value.ToString(@"hh\:mm") : _placeholder;
    }

    private void UpdateTimeText()
    {
        _updatingText = true;
        _timeText.Text = UpdateTimeTextValue();
        _updatingText = false;
        UpdateColors();
    }

    private void UpdateColors()
    {
        bool enabled = Enabled;
        _timeText.BackColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        _timeText.ForeColor = !enabled
            ? BasaltoTheme.OnSurfaceDisabled
            : Value.HasValue
                ? BasaltoTheme.OnSurfacePrimary
                : BasaltoTheme.OnSurfaceSecondary;
        _timeText.ReadOnly = !enabled || _readOnly;
        Invalidate();
    }

    private void ChangeHour(int delta)
    {
        var hours = ((_value?.Hours ?? 0) + delta + 24) % 24;
        Value = new TimeSpan(hours, _value?.Minutes ?? 0, 0);
    }

    private void ChangeMinute(int delta)
    {
        var minutes = ((_value?.Minutes ?? 0) + delta + 60) % 60;
        Value = new TimeSpan(_value?.Hours ?? 0, minutes, 0);
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        UpdateColors();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateLayout();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateLayout();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        if (!_timeText.Focused)
        {
            _timeText.Focus();
        }

        Invalidate();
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
        _hoverSpin = -1;
        Cursor = Cursors.Default;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool interactive = Enabled && !_readOnly;
        int spin = interactive ? HitTestSpin(e.Location, GetFieldBounds()) : -1;
        Cursor = spin >= 0 ? Cursors.Hand : Cursors.Default;
        if (spin != _hoverSpin)
        {
            _hoverSpin = spin;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        Rectangle field = GetFieldBounds();
        int spin = HitTestSpin(e.Location, field);
        if (spin >= 0)
        {
            if (!Enabled || _readOnly)
            {
                return;
            }

            switch (spin)
            {
                case 0:
                    ChangeHour(1);
                    break;
                case 1:
                    ChangeMinute(1);
                    break;
                case 2:
                    ChangeHour(-1);
                    break;
                default:
                    ChangeMinute(-1);
                    break;
            }

            ValueChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
            return;
        }

        if (Enabled && field.Contains(e.Location))
        {
            _timeText.Focus();
        }
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        bool interactive = enabled && !_readOnly;
        bool hasError = !string.IsNullOrEmpty(_errorText);
        bool focused = ContainsFocus;
        Color textColor = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        Color secondaryColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;

        if (!string.IsNullOrEmpty(_label))
        {
            string labelText = _required ? $"{_label} *" : _label;
            using var labelFont = new Font(Font, FontStyle.Bold);
            TextRenderer.DrawText(
                graphics,
                labelText,
                labelFont,
                new Rectangle(0, 0, Width, LabelHeight),
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        Rectangle field = GetFieldBounds();
        Color surface = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color border = !enabled
            ? BasaltoTheme.BorderHairline
            : hasError
                ? BasaltoTheme.DangerDefault
                : focused
                    ? BasaltoTheme.FocusRing
                    : _hovered && interactive ? BasaltoTheme.BorderStrong : BasaltoTheme.BorderControl;

        using (var path = CreateRoundedRectanglePath(field, FieldRadius))
        using (var brush = new SolidBrush(surface))
        using (var pen = new Pen(border, hasError || focused ? 2f : 1f))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        Rectangle spinArea = GetSpinArea(field);
        if (spinArea.Width > 0)
        {
            using var dividerPen = new Pen(BasaltoTheme.BorderHairline, 1f);
            graphics.DrawLine(dividerPen, spinArea.Left, field.Y + 6, spinArea.Left, field.Bottom - 6);

            int halfWidth = Math.Max(1, spinArea.Width / 2);
            int halfHeight = Math.Max(1, spinArea.Height / 2);
            Color arrowColor = interactive ? secondaryColor : BasaltoTheme.OnSurfaceDisabled;
            for (int index = 0; index < 4; index++)
            {
                int column = index % 2;
                int row = index / 2;
                Rectangle cell = new(
                    spinArea.Left + (column * halfWidth),
                    spinArea.Top + (row * halfHeight),
                    halfWidth,
                    halfHeight);

                if (interactive && index == _hoverSpin)
                {
                    Rectangle highlight = cell;
                    highlight.Inflate(-2, -2);
                    using var highlightPath = CreateRoundedRectanglePath(highlight, 4);
                    using var highlightBrush = new SolidBrush(BasaltoTheme.SurfaceSunken);
                    graphics.FillPath(highlightBrush, highlightPath);
                }

                int centerX = cell.Left + (cell.Width / 2);
                int centerY = cell.Top + (cell.Height / 2);
                Point[] points = (row == 0)
                    ? [new Point(centerX, centerY - 4), new Point(centerX - 4, centerY + 3), new Point(centerX + 4, centerY + 3)]
                    : [new Point(centerX, centerY + 4), new Point(centerX - 4, centerY - 3), new Point(centerX + 4, centerY - 3)];

                using var arrowBrush = new SolidBrush(arrowColor);
                graphics.FillPolygon(arrowBrush, points);
            }
        }

        string? message = hasError ? _errorText : _helperText;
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
                    : secondaryColor,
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
            _timeText.Dispose();
            _valueFont?.Dispose();
            _valueFont = null;
        }

        base.Dispose(disposing);
    }
}
