using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled date picker with an inline month calendar popup and Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A styled date picker with an inline month calendar popup and Basalto styling.")]
public class DatePicker : Control
{
    private const int LabelHeight = 20;
    private const int MessageHeight = 18;
    private const int FieldRadius = 10;
    private const int FieldHorizontalPadding = 12;
    private const int ChevronAreaWidth = 36;

    private DateTime? _value;
    private DateTime _displayDate = DateTime.Today;
    private DatePickerSize _size = DatePickerSize.Medium;
    private string? _label;
    private string? _helperText;
    private string? _errorText;
    private string _placeholder = "Seleccionar fecha";
    private bool _required;
    private bool _readOnly;
    private bool _popupOpen;
    private bool _hovered;
    private ToolStripDropDown? _popup;
    private MonthCalendar? _calendar;

    /// <summary>Gets or sets the selected date.</summary>
    [Description("Gets or sets the selected date.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DateTime? Value
    {
        get => _value;
        set
        {
            if (_value != value)
            {
                _value = value;
                if (value.HasValue)
                {
                    _displayDate = value.Value;
                }

                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="DatePickerSize.Medium"/>.</summary>
    [Description("Gets or sets the visual density.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(DatePickerSize.Medium)]
    public DatePickerSize SizeMode
    {
        get => _size;
        set
        {
            if (_size != value)
            {
                _size = value;
                UpdateMinimumHeight();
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
                UpdateMinimumHeight();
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
                UpdateMinimumHeight();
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
                UpdateMinimumHeight();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the placeholder text shown when no date is selected.</summary>
    [Description("Gets or sets the placeholder text shown when no date is selected.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Placeholder
    {
        get => _placeholder;
        set
        {
            if (_placeholder != value)
            {
                _placeholder = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether a date is required.</summary>
    [Description("Gets or sets whether a date is required.")]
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
                if (_readOnly)
                {
                    ClosePopup();
                }

                Invalidate();
            }
        }
    }

    /// <summary>Gets whether the popup calendar is open.</summary>
    public bool IsPopupOpen => _popupOpen;

    /// <summary>Raised when <see cref="Value"/> changes.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="DatePicker"/> class.</summary>
    public DatePicker()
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
        AccessibleRole = AccessibleRole.ComboBox;
        Size = new Size(280, GetInputHeight());
        UpdateMinimumHeight();

        EnabledChanged += (_, _) =>
        {
            if (!Enabled)
            {
                ClosePopup();
            }

            Invalidate();
        };
    }

    private int GetInputHeight() => _size switch
    {
        DatePickerSize.Small => 32,
        DatePickerSize.Large => 48,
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

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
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
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        UpdateCursor(PointToClient(Cursor.Position));
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        Cursor = Cursors.Default;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        UpdateCursor(e.Location);
    }

    private void UpdateCursor(Point location)
    {
        Cursor = Enabled && !_readOnly && GetFieldBounds().Contains(location) ? Cursors.Hand : Cursors.Default;
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || !Enabled)
        {
            return;
        }

        Focus();
        if (!_readOnly && GetFieldBounds().Contains(e.Location))
        {
            TogglePopup();
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled)
        {
            return;
        }

        if (e.KeyCode == Keys.Escape && _popupOpen)
        {
            ClosePopup();
            e.Handled = true;
        }
        else if (!_readOnly
            && (e.KeyCode == Keys.Enter
                || e.KeyCode == Keys.Space
                || (e.KeyCode == Keys.Down && e.Alt)))
        {
            TogglePopup();
            e.Handled = true;
        }
    }

    private void TogglePopup()
    {
        if (!Enabled || _readOnly)
        {
            return;
        }

        if (_popupOpen)
        {
            ClosePopup();
            return;
        }

        _popup = new ToolStripDropDown
        {
            AutoSize = false,
            Size = new Size(220, 240),
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            BackColor = BasaltoTheme.SurfaceRaised,
        };

        _calendar = new MonthCalendar
        {
            AnnuallyBoldedDates = Array.Empty<DateTime>(),
            MonthlyBoldedDates = Array.Empty<DateTime>(),
            ShowTodayCircle = true,
            ShowWeekNumbers = false,
        };
        if (_value.HasValue)
        {
            _calendar.SetDate(_value.Value);
        }

        _calendar.DateSelected += (_, e) =>
        {
            Value = e.Start;
            ValueChanged?.Invoke(this, EventArgs.Empty);
            ClosePopup();
        };
        _calendar.DateChanged += (_, e) => _displayDate = e.Start;

        var host = new ToolStripControlHost(_calendar)
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            AutoSize = false,
            Size = new Size(216, 236),
        };
        _popup.Items.Add(host);
        _popup.Closed += (_, _) =>
        {
            _popupOpen = false;
            _popup = null;
            _calendar = null;
            Invalidate();
        };
        _popup.OwnerItem = null;

        Rectangle field = GetFieldBounds();
        _popup.Show(this, new Point(field.Left, field.Bottom + 4));
        _popupOpen = true;
        Invalidate();
    }

    private void ClosePopup()
    {
        if (_popup is not null)
        {
            _popup.Close();
            _popupOpen = false;
            _popup = null;
            _calendar = null;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        bool hasError = !string.IsNullOrEmpty(_errorText);
        bool focused = Focused || _popupOpen;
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
                    : _hovered && !_readOnly ? BasaltoTheme.BorderStrong : BasaltoTheme.BorderControl;

        using (var path = CreateRoundedRectanglePath(field, FieldRadius))
        using (var brush = new SolidBrush(surface))
        using (var pen = new Pen(border, hasError || focused ? 2f : 1f))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        string display = _value.HasValue ? _value.Value.ToString("d") : _placeholder;
        using var valueFont = new Font(Font.FontFamily, _size switch
        {
            DatePickerSize.Small => 9f,
            DatePickerSize.Large => 11.5f,
            _ => 10.25f,
        });
        Rectangle textRect = new(
            field.X + FieldHorizontalPadding,
            field.Y,
            Math.Max(0, field.Width - FieldHorizontalPadding - ChevronAreaWidth),
            field.Height);
        Color valueColor = !enabled
            ? BasaltoTheme.OnSurfaceDisabled
            : _value.HasValue
                ? BasaltoTheme.OnSurfacePrimary
                : BasaltoTheme.OnSurfaceSecondary;
        TextRenderer.DrawText(
            graphics,
            display,
            valueFont,
            textRect,
            valueColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

        int chevronX = field.Right - 24;
        int chevronY = field.Y + (field.Height / 2);
        using var chevronPen = new Pen(
            enabled && !_readOnly ? secondaryColor : BasaltoTheme.OnSurfaceDisabled,
            2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };
        if (_popupOpen)
        {
            graphics.DrawLines(chevronPen,
            [
                new Point(chevronX, chevronY + 2),
                new Point(chevronX + 4, chevronY - 2),
                new Point(chevronX + 8, chevronY + 2),
            ]);
        }
        else
        {
            graphics.DrawLines(chevronPen,
            [
                new Point(chevronX, chevronY - 2),
                new Point(chevronX + 4, chevronY + 2),
                new Point(chevronX + 8, chevronY - 2),
            ]);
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
            ClosePopup();
        }

        base.Dispose(disposing);
    }
}
