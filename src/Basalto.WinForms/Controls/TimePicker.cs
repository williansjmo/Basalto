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
    private readonly Label _labelControl = new();
    private readonly Panel _displayPanel = new();
    private readonly TextBox _timeText = new();
    private readonly Button _upHour = new();
    private readonly Button _downHour = new();
    private readonly Button _upMinute = new();
    private readonly Button _downMinute = new();
    private readonly Label _helperControl = new();
    private readonly Label _errorControl = new();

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
                _timeText.ReadOnly = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="TimePicker"/> class.</summary>
    public TimePicker()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        MinimumSize = new Size(150, 32);

        _labelControl.AutoSize = true;
        _labelControl.Font = new Font(Font, FontStyle.Bold);
        _labelControl.Visible = false;

        _timeText.TextAlign = HorizontalAlignment.Center;
        _timeText.Text = UpdateTimeTextValue();
        _timeText.ReadOnly = true;
        _timeText.BorderStyle = BorderStyle.None;
        _timeText.BackColor = Color.Transparent;
        _timeText.Dock = DockStyle.Fill;
        _timeText.TextChanged += (_, _) =>
        {
            if (TimeSpan.TryParse(_timeText.Text, out var ts))
            {
                Value = ts;
            }
        };

        _displayPanel.Dock = DockStyle.Fill;
        _displayPanel.Padding = new Padding(10, 0, 10, 0);
        _displayPanel.Controls.Add(_timeText);
        _displayPanel.BackColor = Color.Transparent;

        MakeSpinButton(_upHour, "▲", () => ChangeHour(1));
        MakeSpinButton(_downHour, "▼", () => ChangeHour(-1));
        MakeSpinButton(_upMinute, "▲", () => ChangeMinute(1));
        MakeSpinButton(_downMinute, "▼", () => ChangeMinute(-1));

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

        var spins = new TableLayoutPanel { Dock = DockStyle.Right, Width = 52, ColumnCount = 1, RowCount = 2 };
        spins.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        spins.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        spins.Controls.Add(_upHour, 0, 0);
        spins.Controls.Add(_downHour, 0, 1);

        var spinsMin = new TableLayoutPanel { Dock = DockStyle.Right, Width = 52, ColumnCount = 1, RowCount = 2 };
        spinsMin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        spinsMin.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        spinsMin.Controls.Add(_upMinute, 0, 0);
        spinsMin.Controls.Add(_downMinute, 0, 1);

        inputContainer.Controls.Add(spins);
        inputContainer.Controls.Add(spinsMin);
        layout.Controls.Add(inputContainer, 0, 1);
        layout.Controls.Add(_helperControl, 0, 2);
        layout.Controls.Add(_errorControl, 0, 3);

        Controls.Add(layout);

        UpdateLayout();
        UpdateTimeText();

        EnabledChanged += (_, _) => Invalidate();
    }

    private void MakeSpinButton(Button button, string text, Action action)
    {
        button.Text = text;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Width = 24;
        button.Height = 20;
        button.Font = new Font(Font.FontFamily, 9f, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.Click += (_, _) =>
        {
            if (!Enabled || _readOnly)
            {
                return;
            }

            action();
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
        int height = _size switch
        {
            TimePickerSize.Small => 32,
            TimePickerSize.Large => 48,
            _ => 40,
        };
        _displayPanel.Height = height;
        _timeText.Font = new Font(Font.FontFamily, height / 2.5f, FontStyle.Regular);
        _upHour.Height = height / 2;
        _downHour.Height = height / 2;
        _upMinute.Height = height / 2;
        _downMinute.Height = height / 2;
    }

    private string UpdateTimeTextValue()
    {
        return Value.HasValue ? Value.Value.ToString(@"hh\:mm") : _placeholder;
    }

    private void UpdateTimeText()
    {
        _timeText.Text = UpdateTimeTextValue();
        _timeText.ForeColor = Value.HasValue ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceSecondary;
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

        using var path = CreateRoundedRectanglePath(bounds, 10);
        using var brush = new SolidBrush(backColor);
        using var pen = new Pen(borderColor, hasError ? 2 : 1);
        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);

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
        _timeText.Enabled = Enabled && !_readOnly;
        _labelControl.Enabled = Enabled;
        _helperControl.Enabled = Enabled;
        _errorControl.Enabled = Enabled;
        _upHour.Enabled = Enabled && !_readOnly;
        _downHour.Enabled = Enabled && !_readOnly;
        _upMinute.Enabled = Enabled && !_readOnly;
        _downMinute.Enabled = Enabled && !_readOnly;
        Invalidate();
    }
}
