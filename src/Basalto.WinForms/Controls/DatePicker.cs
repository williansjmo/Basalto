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
    private ToolStripDropDown? _popup;
    private MonthCalendar? _calendar;
    private readonly Label _labelControl = new();
    private readonly Panel _displayPanel = new();
    private readonly Label _displayText = new();
    private readonly Button _button = new();
    private readonly Label _helperControl = new();
    private readonly Label _errorControl = new();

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
                UpdateDisplayText();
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
                _labelControl.Text = value;
                _labelControl.Visible = !string.IsNullOrEmpty(value);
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
                _helperControl.Text = value;
                _helperControl.Visible = !string.IsNullOrEmpty(value) && string.IsNullOrEmpty(_errorText);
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
                _errorControl.Text = value;
                _errorControl.Visible = !string.IsNullOrEmpty(value);
                _helperControl.Visible = !string.IsNullOrEmpty(_helperText) && string.IsNullOrEmpty(value);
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
                UpdateDisplayText();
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
                _button.Enabled = !value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets whether the popup calendar is open.</summary>
    public bool IsPopupOpen => _popupOpen;

    /// <summary>Initializes a new instance of the <see cref="DatePicker"/> class.</summary>
    public DatePicker()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;

        _labelControl.AutoSize = true;
        _labelControl.Font = new Font(Font, FontStyle.Bold);
        _labelControl.Visible = false;

        _displayText.AutoEllipsis = true;
        _displayText.TextAlign = ContentAlignment.MiddleLeft;
        _displayText.Dock = DockStyle.Fill;

        _displayPanel.Dock = DockStyle.Fill;
        _displayPanel.Padding = new Padding(10, 0, 30, 0);
        _displayPanel.Controls.Add(_displayText);
        _displayPanel.BackColor = Color.Transparent;

        _button.Text = "▾";
        _button.FlatStyle = FlatStyle.Flat;
        _button.FlatAppearance.BorderSize = 0;
        _button.Width = 28;
        _button.Dock = DockStyle.Right;
        _button.Cursor = Cursors.Hand;
        _button.Click += (_, _) => TogglePopup();

        _helperControl.AutoSize = true;
        _helperControl.Font = new Font(Font.FontFamily, 9f);
        _helperControl.Visible = false;

        _errorControl.AutoSize = true;
        _errorControl.Font = new Font(Font.FontFamily, 9f);
        _errorControl.Visible = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 5,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(_labelControl, 0, 0);

        var inputContainer = new Panel { Dock = DockStyle.Fill, Height = 40, BackColor = Color.Transparent };
        inputContainer.Controls.Add(_displayPanel);
        inputContainer.Controls.Add(_button);
        layout.Controls.Add(inputContainer, 0, 1);
        layout.Controls.Add(_helperControl, 0, 2);
        layout.Controls.Add(_errorControl, 0, 3);

        Controls.Add(layout);

        UpdateLayout();
        UpdateDisplayText();

        EnabledChanged += (_, _) => Invalidate();
    }

    private void UpdateLayout()
    {
        int height = _size switch
        {
            DatePickerSize.Small => 32,
            DatePickerSize.Large => 48,
            _ => 40,
        };
        _displayPanel.Height = height;
        _button.Height = height;
        _button.Font = new Font(Font.FontFamily, height / 4f, FontStyle.Bold);
        _displayText.Font = new Font(Font.FontFamily, height / 2.5f);
    }

    private void UpdateDisplayText()
    {
        _displayText.Text = Value.HasValue ? Value.Value.ToString("d") : _placeholder;
        _displayText.ForeColor = Value.HasValue ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceSecondary;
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
        _popup.Show(this, new Point(0, Height));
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

        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        var enabled = Enabled;
        var hasError = !string.IsNullOrEmpty(_errorText);

        var backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        var borderColor = !enabled ? BasaltoTheme.BorderHairline
            : hasError ? BasaltoTheme.DangerDefault
            : BasaltoTheme.BorderControl;
        var textColor = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;

        using var path = CreateRoundedRectanglePath(bounds, 10);
        using var brush = new SolidBrush(backColor);
        using var pen = new Pen(borderColor, hasError ? 2 : 1)
        {
            DashCap = DashCap.Round,
        };
        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);

        // Draw label required marker
        if (_required && enabled)
        {
            using var starBrush = new SolidBrush(BasaltoTheme.DangerDefault);
            graphics.FillPath(starBrush, CreateRoundedRectanglePath(new Rectangle(bounds.Right - 14, bounds.Top + 4, 6, 6), 2));
        }
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;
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
        _button.Enabled = Enabled && !_readOnly;
        _labelControl.Enabled = Enabled;
        _helperControl.Enabled = Enabled;
        _errorControl.Enabled = Enabled;
        Invalidate();
    }
}
