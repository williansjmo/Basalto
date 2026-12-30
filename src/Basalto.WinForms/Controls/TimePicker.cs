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
    private TimeSpan? _value;
    private TimePickerSize _size = TimePickerSize.Medium;
    private string? _label;
    private string? _helperText;
    private string? _errorText;
    private string _placeholder = "Seleccionar hora";
    private bool _required;
    private bool _readOnly;
    private bool _updatingText;
    private readonly Panel _inputContainer = new();
    private readonly Label _labelControl = new();
    private readonly Panel _displayPanel = new();
    private readonly System.Windows.Forms.TextBox _timeText = new();
    private readonly System.Windows.Forms.Button _upHour = new();
    private readonly System.Windows.Forms.Button _downHour = new();
    private readonly System.Windows.Forms.Button _upMinute = new();
    private readonly System.Windows.Forms.Button _downMinute = new();
    private readonly Label _helperControl = new();
    private readonly Label _errorControl = new();
    private TableLayoutPanel _layout = null!;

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
                _timeText.ReadOnly = value;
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

        _labelControl.AutoSize = true;
        _labelControl.Font = new Font(Font, FontStyle.Bold);
        _labelControl.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _labelControl.Visible = false;

        _timeText.TextAlign = HorizontalAlignment.Center;
        _timeText.BorderStyle = BorderStyle.None;
        _timeText.BackColor = BasaltoTheme.SurfaceRaised;
        _timeText.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        _timeText.Dock = DockStyle.Fill;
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

        _displayPanel.Dock = DockStyle.Fill;
        _displayPanel.Padding = new Padding(10, 0, 0, 0);
        _displayPanel.Margin = new Padding(0);
        _displayPanel.Controls.Add(_timeText);
        _displayPanel.BackColor = Color.Transparent;

        MakeSpinButton(_upHour, "▴", () => ChangeHour(1));
        MakeSpinButton(_downHour, "▾", () => ChangeHour(-1));
        MakeSpinButton(_upMinute, "▴", () => ChangeMinute(1));
        MakeSpinButton(_downMinute, "▾", () => ChangeMinute(-1));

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

        // Un solo panel para las cuatro flechas: horas y minutos en dos
        // columnas. Antes eran dos TableLayoutPanel Dock=Right independientes
        // y WinForms los apilaba en el mismo punto (el segundo quedaba encima
        // del primero), asi que las flechas se veian duplicadas y desfasadas.
        var spins = new TableLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 52,
            ColumnCount = 2,
            RowCount = 2,
            Margin = new Padding(0),
            BackColor = BasaltoTheme.SurfaceRaised,
        };
        spins.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        spins.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        spins.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        spins.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        spins.Controls.Add(_upHour, 0, 0);
        spins.Controls.Add(_upMinute, 1, 0);
        spins.Controls.Add(_downHour, 0, 1);
        spins.Controls.Add(_downMinute, 1, 1);

        _inputContainer.Controls.Add(spins);
        layout.Controls.Add(_inputContainer, 0, 1);
        layout.Controls.Add(_helperControl, 0, 2);
        layout.Controls.Add(_errorControl, 0, 3);

        Controls.Add(layout);

        UpdateLayout();
        UpdateLabel();
        UpdateMessages();
        UpdateTimeText();
        UpdateColors();
        Size = new Size(220, 50);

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
        TimePickerSize.Small => 32,
        TimePickerSize.Large => 48,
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

    private void MakeSpinButton(System.Windows.Forms.Button button, string text, Action action)
    {
        button.Text = text;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = BasaltoTheme.SurfaceSunken;
        button.FlatAppearance.MouseDownBackColor = BasaltoTheme.SurfaceSunken;
        button.BackColor = BasaltoTheme.SurfaceRaised;
        button.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        button.TabStop = false;
        button.Dock = DockStyle.Fill;
        button.Margin = Padding.Empty;
        button.Font = new Font(Font.FontFamily, 7.5f, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.Click += (_, _) =>
        {
            if (!Enabled || _readOnly)
            {
                return;
            }

            action();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        };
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

    private void UpdateLayout()
    {
        int height = GetInputHeight();
        _inputContainer.Height = height;
        _displayPanel.Height = height;

        // El TextBox nativo mide su propia altura (19 px) y con Dock=Fill no se
        // estiraba: quedaba pegado arriba en vez de centrado en el campo.
        _timeText.Top = Math.Max(0, (height - _timeText.Height) / 2);
        _timeText.Font = new Font(Font.FontFamily, _size switch
        {
            TimePickerSize.Small => 9f,
            TimePickerSize.Large => 11.5f,
            _ => 10.25f,
        }, FontStyle.Regular);
        _upHour.Height = height / 2;
        _downHour.Height = height / 2;
        _upMinute.Height = height / 2;
        _downMinute.Height = height / 2;
        UpdateMinimumHeight();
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
        Color spinColor = enabled && !_readOnly ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;
        Color spinBack = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color spinHover = enabled && !_readOnly ? BasaltoTheme.SurfaceSunken : spinBack;
        _upHour.ForeColor = spinColor;
        _downHour.ForeColor = spinColor;
        _upMinute.ForeColor = spinColor;
        _downMinute.ForeColor = spinColor;
        foreach (System.Windows.Forms.Button spin in new[] { _upHour, _downHour, _upMinute, _downMinute })
        {
            spin.BackColor = spinBack;
            spin.FlatAppearance.MouseOverBackColor = spinHover;
            spin.FlatAppearance.MouseDownBackColor = spinHover;
            spin.Enabled = enabled && !_readOnly;
        }
        _labelControl.ForeColor = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        _helperControl.ForeColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;
        _errorControl.ForeColor = enabled ? BasaltoTheme.DangerDefault : BasaltoTheme.OnSurfaceDisabled;
        Invalidate();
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
}
