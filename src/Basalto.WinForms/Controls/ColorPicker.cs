using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A color picker with hue slider, swatch palette, preview and hex input, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A color picker with hue slider, swatch palette, preview and hex input, painted with Basalto styling.")]
public class ColorPicker : Control
{
    private string? _value;
    private string? _label;
    private string? _helperText;
    private string? _errorText;
    private string _placeholder = "#2D5BFF";
    private bool _required;
    private bool _readOnly;
    private double _hue;

    private readonly Label _labelControl = new();
    private readonly Panel _displayPanel = new();
    private readonly Label _preview = new();
    private readonly TextBox _hexInput = new();
    private readonly TrackBar _hueSlider = new();
    private readonly FlowLayoutPanel _swatches = new();
    private readonly Label _helperControl = new();
    private readonly Label _errorControl = new();

    private static readonly string[] DefaultSwatches =
    [
        "#000000", "#FFFFFF", "#2D5BFF", "#1E46E0", "#0F1F5E",
        "#9DB4FF", "#EEF2FF", "#0B0F17", "#7A8598", "#F5F6F8",
        "#F97066", "#4A160F", "#273142", "#06080C", "#151C27",
    ];

    /// <summary>Gets or sets the selected color in hexadecimal format.</summary>
    [Description("Gets or sets the selected color in hexadecimal format.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Value
    {
        get => _value;
        set
        {
            if (_value != value)
            {
                _value = NormalizeHex(value);
                _hue = HueFromHex(_value);
                _hexInput.Text = _value ?? string.Empty;
                _preview.BackColor = string.IsNullOrEmpty(_value) ? Color.Transparent : ColorTranslator.FromHtml(_value);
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

    /// <summary>Gets or sets the placeholder text.</summary>
    [Description("Gets or sets the placeholder text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Placeholder
    {
        get => _placeholder;
        set
        {
            if (_placeholder != value)
            {
                _placeholder = value;
                _hexInput.Text = string.IsNullOrEmpty(_value) ? _placeholder : _value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether a color is required.</summary>
    [Description("Gets or sets whether a color is required.")]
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
                _hexInput.ReadOnly = value;
                _hueSlider.Enabled = !value;
                foreach (Control swatch in _swatches.Controls) swatch.Enabled = !value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="ColorPicker"/> class.</summary>
    public ColorPicker()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        MinimumSize = new Size(260, 140);
        Size = new Size(340, 160);

        _labelControl.AutoSize = true;
        _labelControl.Font = new Font(Font, FontStyle.Bold);
        _labelControl.Visible = false;

        _preview.Size = new Size(32, 32);
        _preview.BackColor = Color.Transparent;
        _preview.BorderStyle = BorderStyle.FixedSingle;

        _hexInput.Text = _placeholder;
        _hexInput.ReadOnly = true;
        _hexInput.BorderStyle = BorderStyle.FixedSingle;
        _hexInput.TextChanged += (_, _) =>
        {
            var n = NormalizeHex(_hexInput.Text);
            if (n is not null) Value = n;
        };

        _hueSlider.Minimum = 0;
        _hueSlider.Maximum = 360;
        _hueSlider.Value = 0;
        _hueSlider.TickFrequency = 30;
        _hueSlider.ValueChanged += (_, _) =>
        {
            _hue = _hueSlider.Value;
            HsvToRgb(_hue, 1, 1, out var r, out var g, out var b);
            Value = $"#{r:X2}{g:X2}{b:X2}";
        };

        _helperControl.AutoSize = true;
        _helperControl.Font = new Font(Font.FontFamily, 9f);
        _helperControl.Visible = false;

        _errorControl.AutoSize = true;
        _errorControl.Font = new Font(Font.FontFamily, 9f);
        _errorControl.Visible = false;

        foreach (var swatch in DefaultSwatches)
        {
            var b = new Button { Size = new Size(22, 22), Margin = new Padding(2), BackColor = ColorTranslator.FromHtml(swatch), FlatStyle = FlatStyle.Flat, Tag = swatch };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (_, _) => Value = swatch;
            _swatches.Controls.Add(b);
        }

        _swatches.FlowDirection = FlowDirection.LeftToRight;
        _swatches.AutoSize = true;
        _swatches.WrapContents = false;
        _swatches.MaximumSize = new Size(900, 26);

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

        var inputRow = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 4 };
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputRow.Controls.Add(_preview, 0, 0);
        inputRow.Controls.Add(_hueSlider, 1, 0);
        inputRow.Controls.Add(_swatches, 2, 0);
        inputRow.Controls.Add(_hexInput, 3, 0);
        layout.Controls.Add(inputRow, 0, 1);
        layout.Controls.Add(_helperControl, 0, 2);
        layout.Controls.Add(_errorControl, 0, 3);

        Controls.Add(layout);

        UpdateLayout();
        EnabledChanged += (_, _) => Invalidate();
    }

    private void UpdateLayout()
    {
        int barHeight = 22;
        _preview.Size = new Size(32, 32);
        _hueSlider.Height = barHeight;
        _hexInput.Height = barHeight;
        _hexInput.Width = 70;
    }

    private static string? NormalizeHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return null;
        var h = hex.Trim();
        if (!h.StartsWith("#")) h = "#" + h;
        if (h.Length == 4) h = $"#{h[1]}{h[1]}{h[2]}{h[2]}{h[3]}{h[3]}";
        return h.Length == 7 ? h : null;
    }

    private double HueFromHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex) || hex.Length != 7) return 0;
        if (!byte.TryParse(hex.Substring(1, 2), System.Globalization.NumberStyles.HexNumber, null, out var r) ||
            !byte.TryParse(hex.Substring(3, 2), System.Globalization.NumberStyles.HexNumber, null, out var g) ||
            !byte.TryParse(hex.Substring(5, 2), System.Globalization.NumberStyles.HexNumber, null, out var b))
        {
            return 0;
        }
        RgbToHsv(r, g, b, out var h, out _, out _);
        return h;
    }

    private static void RgbToHsv(int r, int g, int b, out double h, out double s, out double v)
    {
        var rf = r / 255.0; var gf = g / 255.0; var bf = b / 255.0;
        var max = Math.Max(rf, Math.Max(gf, bf));
        var min = Math.Min(rf, Math.Min(gf, bf));
        var delta = max - min;
        v = max;
        s = max == 0 ? 0 : delta / max;
        h = delta == 0 ? 0 :
            max == rf ? (60 * (((gf - bf) / delta) % 6)) :
            max == gf ? (60 * (((bf - rf) / delta) + 2)) :
            (60 * (((rf - gf) / delta) + 4));
        if (h < 0) h += 360;
    }

    private static void HsvToRgb(double h, double s, double v, out byte r, out byte g, out byte b)
    {
        var c = v * s;
        var x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        var m = v - c;
        double rr, gg, bb;
        if (h < 60) { rr = c; gg = x; bb = 0; }
        else if (h < 120) { rr = x; gg = c; bb = 0; }
        else if (h < 180) { rr = 0; gg = c; bb = x; }
        else if (h < 240) { rr = 0; gg = x; bb = c; }
        else if (h < 300) { rr = x; gg = 0; bb = c; }
        else { rr = c; gg = 0; bb = x; }
        r = (byte)Math.Round((rr + m) * 255);
        g = (byte)Math.Round((gg + m) * 255);
        b = (byte)Math.Round((bb + m) * 255);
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
        var borderColor = !enabled ? BasaltoTheme.BorderHairline : hasError ? BasaltoTheme.DangerDefault : BasaltoTheme.BorderControl;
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
        _hexInput.Enabled = Enabled && !_readOnly;
        _hueSlider.Enabled = Enabled && !_readOnly;
        foreach (Control swatch in _swatches.Controls) swatch.Enabled = Enabled && !_readOnly;
        _labelControl.Enabled = Enabled;
        _helperControl.Enabled = Enabled;
        _errorControl.Enabled = Enabled;
        Invalidate();
    }
}
