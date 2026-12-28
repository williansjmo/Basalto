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
    private readonly Panel _inputContainer = new();
    private readonly Label _labelControl = new();
    private readonly Panel _displayPanel = new();
    private readonly Label _displayText = new();
    private readonly System.Windows.Forms.Button _button = new();
    private readonly Label _helperControl = new();
    private readonly Label _errorControl = new();
    private TableLayoutPanel _layout = null!;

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
                UpdateLabel();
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
                UpdateMessages();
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
                UpdateMessages();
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
                UpdateLabel();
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
                _button.Enabled = Enabled && !value;
                UpdateColors();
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

        _labelControl.AutoSize = true;
        _labelControl.Font = new Font(Font, FontStyle.Bold);
        _labelControl.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _labelControl.Visible = false;

        _displayText.AutoEllipsis = true;
        _displayText.TextAlign = ContentAlignment.MiddleLeft;
        _displayText.Dock = DockStyle.Fill;
        _displayText.ForeColor = BasaltoTheme.OnSurfaceSecondary;

        _displayPanel.Dock = DockStyle.Fill;
        _displayPanel.Padding = new Padding(10, 0, 0, 0);
        _displayPanel.Margin = new Padding(0);
        _displayPanel.Controls.Add(_displayText);
        _displayPanel.BackColor = Color.Transparent;

        _button.Text = "▾";
        _button.FlatStyle = FlatStyle.Flat;
        _button.FlatAppearance.BorderSize = 0;
        _button.FlatAppearance.MouseOverBackColor = BasaltoTheme.SurfaceSunken;
        _button.FlatAppearance.MouseDownBackColor = BasaltoTheme.SurfaceSunken;
        _button.BackColor = BasaltoTheme.SurfaceRaised;
        _button.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        _button.Font = new Font(Font.FontFamily, 9.5f, FontStyle.Bold);
        _button.Width = 30;
        _button.Dock = DockStyle.Right;
        _button.Margin = new Padding(0);
        _button.Cursor = Cursors.Hand;
        _button.TabStop = false;
        _button.Click += (_, _) => TogglePopup();

        _helperControl.AutoSize = true;
        _helperControl.Font = new Font(Font.FontFamily, 9f);
        _helperControl.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        _helperControl.Visible = false;

        _errorControl.AutoSize = true;
        _errorControl.Font = new Font(Font.FontFamily, 9f);
        _errorControl.ForeColor = BasaltoTheme.DangerDefault;
        _errorControl.Visible = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 5,
        };
        _layout = layout;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(_labelControl, 0, 0);

        _inputContainer.Dock = DockStyle.Fill;
        _inputContainer.Height = 40;
        _inputContainer.Margin = new Padding(0);
        _inputContainer.BackColor = Color.Transparent;
        _inputContainer.Controls.Add(_displayPanel);
        _inputContainer.Controls.Add(_button);
        layout.Controls.Add(_inputContainer, 0, 1);
        layout.Controls.Add(_helperControl, 0, 2);
        layout.Controls.Add(_errorControl, 0, 3);

        Controls.Add(layout);

        UpdateLayout();
        UpdateLabel();
        UpdateMessages();
        UpdateDisplayText();
        Size = new Size(280, 50);

        EnabledChanged += (_, _) => UpdateColors();
    }

    private void UpdateLabel()
    {
        _labelControl.Text = _required && !string.IsNullOrEmpty(_label) ? $"{_label} *" : _label ?? string.Empty;
        _labelControl.Visible = !string.IsNullOrEmpty(_label);
        UpdateMinimumHeight();
    }

    private void UpdateMessages()
    {
        bool hasError = !string.IsNullOrEmpty(_errorText);
        _errorControl.Text = _errorText ?? string.Empty;
        _errorControl.Visible = hasError;
        _helperControl.Text = _helperText ?? string.Empty;
        _helperControl.Visible = !hasError && !string.IsNullOrEmpty(_helperText);
        UpdateMinimumHeight();
    }

    private int GetInputHeight() => _size switch
    {
        DatePickerSize.Small => 32,
        DatePickerSize.Large => 48,
        _ => 40,
    };

    private void UpdateMinimumHeight()
    {
        int height = GetInputHeight();
        if (!string.IsNullOrEmpty(_label))
        {
            // 22 = 15 (alto del Label) + 4 (margen inferior de la etiqueta) + 3 de aire
            height += 22;
        }

        if (!string.IsNullOrEmpty(_helperText) || !string.IsNullOrEmpty(_errorText))
        {
            height += 18;
        }

        MinimumSize = new Size(0, height);
        if (Height < height)
        {
            Height = height;
        }
    }

    private void UpdateLayout()
    {
        int height = GetInputHeight();
        _inputContainer.Height = height;
        _displayPanel.Height = height;
        _button.Height = height;
        _displayText.Font = new Font(Font.FontFamily, _size switch
        {
            DatePickerSize.Small => 9f,
            DatePickerSize.Large => 11.5f,
            _ => 10.25f,
        });
        UpdateMinimumHeight();
    }

    private void UpdateColors()
    {
        bool enabled = Enabled;
        _displayText.ForeColor = !enabled
            ? BasaltoTheme.OnSurfaceDisabled
            : Value.HasValue
                ? BasaltoTheme.OnSurfacePrimary
                : BasaltoTheme.OnSurfaceSecondary;
        _button.ForeColor = enabled && !_readOnly ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;
        _button.BackColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        _button.FlatAppearance.MouseOverBackColor = enabled && !_readOnly ? BasaltoTheme.SurfaceSunken : _button.BackColor;
        _button.FlatAppearance.MouseDownBackColor = _button.FlatAppearance.MouseOverBackColor;
        _button.Enabled = enabled && !_readOnly;
        _labelControl.ForeColor = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        _helperControl.ForeColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;
        _errorControl.ForeColor = enabled ? BasaltoTheme.DangerDefault : BasaltoTheme.OnSurfaceDisabled;
        Invalidate();
    }

    private void UpdateDisplayText()
    {
        _displayText.Text = Value.HasValue ? Value.Value.ToString("d") : _placeholder;
        bool enabled = Enabled;
        _displayText.ForeColor = !enabled
            ? BasaltoTheme.OnSurfaceDisabled
            : Value.HasValue
                ? BasaltoTheme.OnSurfacePrimary
                : BasaltoTheme.OnSurfaceSecondary;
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

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // El borde se dibuja en coordenadas del control, no del contenedor:
        // _inputContainer.Bounds esta desplazado por su Margin dentro del
        // TableLayoutPanel (x=3), asi que el marco salia 3 px a la derecha.
        Rectangle bounds = _inputContainer.Bounds;
        bounds.Offset(-_inputContainer.Left, -_inputContainer.Top);
        bounds.Inflate(-1, 0);
        bounds.Width -= 1;

        bool enabled = Enabled;
        bool hasError = !string.IsNullOrEmpty(_errorText);
        bool focused = ContainsFocus;

        Color backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color borderColor = !enabled
            ? BasaltoTheme.BorderHairline
            : hasError
                ? BasaltoTheme.DangerDefault
                : focused ? BasaltoTheme.FocusRing : BasaltoTheme.BorderControl;

        using var path = CreateRoundedRectanglePath(bounds, 10);
        using var brush = new SolidBrush(backColor);
        using var pen = new Pen(borderColor, hasError || focused ? 2 : 1);
        graphics.FillPath(brush, path);

        // El TableLayoutPanel le da 3 px de margen a sus hijos: la etiqueta
        // (row 0) y el campo (row 1) quedaban desfasados entre si y respecto
        // al marco, que se dibuja en x=0.
        foreach (Control child in _layout.Controls)
        {
            child.Margin = new Padding(0);
        }

        // La etiqueta necesita su propio margen inferior: sin el, la fila 0
        // mide solo el alto del texto y la etiqueta se pega al borde superior
        // del marco del campo.
        _labelControl.Margin = new Padding(0, 0, 0, 4);

        graphics.DrawPath(pen, path);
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

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        UpdateColors();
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
