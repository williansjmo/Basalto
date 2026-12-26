using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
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
    private const int LabelHeight = 20;
    private const int HelperHeight = 18;
    private const int SwatchSize = 22;
    private const int SwatchGap = 4;
    private const int SwatchColumns = 8;

    private static readonly string[] DefaultSwatches =
    [
        "#000000", "#FFFFFF", "#2D5BFF", "#1E46E0", "#0F1F5E",
        "#9DB4FF", "#EEF2FF", "#0B0F17", "#7A8594", "#F5F6F8",
        "#F97066", "#4A160F", "#273142", "#06080C", "#151C27",
    ];

    private string? _value;
    private string? _label;
    private string? _helperText;
    private string? _errorText;
    private string _placeholder = "#2D5BFF";
    private bool _required;
    private bool _readOnly;
    private double _hue;
    private bool _updatingText;
    private bool _draggingHue;
    private bool _hexFocused;

    private readonly System.Windows.Forms.TextBox _hexInput = new();
    private readonly System.Windows.Forms.Timer _textDebounce = new() { Interval = 150 };

    /// <summary>Gets or sets the selected color in hexadecimal format.</summary>
    [Description("Gets or sets the selected color in hexadecimal format.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Value
    {
        get => _value;
        set
        {
            string? normalized = NormalizeHex(value);
            if (_value != normalized)
            {
                _value = normalized;
                _hue = HueFromHex(_value);
                if (!_updatingText)
                {
                    _updatingText = true;
                    _hexInput.Text = _value ?? string.Empty;
                    _updatingText = false;
                }

                ValueChanged?.Invoke(this, EventArgs.Empty);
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
                _hexInput.PlaceholderText = value;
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
                UpdateInteraction();
                Invalidate();
            }
        }
    }

    /// <summary>Raised when <see cref="Value"/> changes.</summary>
    public event EventHandler? ValueChanged;

    private bool CanInteract => Enabled && !_readOnly;

    /// <summary>Initializes a new instance of the <see cref="ColorPicker"/> class.</summary>
    public ColorPicker()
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
        MinimumSize = new Size(320, 170);
        Size = new Size(420, 170);
        Cursor = Cursors.Default;

        _hexInput.BorderStyle = BorderStyle.None;
        _hexInput.BackColor = BasaltoTheme.SurfaceRaised;
        _hexInput.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _hexInput.Font = new Font(Font.FontFamily, 10f);
        _hexInput.PlaceholderText = _placeholder;
        _hexInput.Text = string.Empty;
        _hexInput.GotFocus += (_, _) =>
        {
            _hexFocused = true;
            Invalidate();
        };
        _hexInput.LostFocus += (_, _) =>
        {
            _hexFocused = false;
            NormalizeHexInput();
            Invalidate();
        };
        _hexInput.TextChanged += (_, _) => OnHexTextChanged();
        _textDebounce.Tick += (_, _) =>
        {
            _textDebounce.Stop();
            CommitHexText();
        };
        Controls.Add(_hexInput);

        UpdateLayout();
        UpdateInteraction();
        EnabledChanged += (_, _) =>
        {
            UpdateInteraction();
            Invalidate();
        };
    }

    private void OnHexTextChanged()
    {
        if (_updatingText)
        {
            return;
        }

        _textDebounce.Stop();
        _textDebounce.Start();
        Invalidate();
    }

    private void CommitHexText()
    {
        if (_updatingText || !CanInteract)
        {
            return;
        }

        string? normalized = NormalizeHex(_hexInput.Text);
        if (normalized is null || normalized == _value)
        {
            return;
        }

        _updatingText = true;
        _value = normalized;
        _hue = HueFromHex(normalized);
        string text = _hexInput.Text;
        int caret = _hexInput.SelectionStart;
        _hexInput.Text = normalized;
        _hexInput.SelectionStart = Math.Min(caret, normalized.Length);
        _updatingText = false;
        ValueChanged?.Invoke(this, EventArgs.Empty);
        Invalidate();
    }

    private void NormalizeHexInput()
    {
        _textDebounce.Stop();
        CommitHexText();
        if (!CanInteract)
        {
            return;
        }

        if (NormalizeHex(_hexInput.Text) is null)
        {
            _updatingText = true;
            _hexInput.Text = _value ?? string.Empty;
            _updatingText = false;
        }
    }

    private void UpdateInteraction()
    {
        bool interactive = Enabled && !_readOnly;
        _hexInput.Enabled = Enabled;
        _hexInput.ReadOnly = !interactive;
        _hexInput.BackColor = Enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        _hexInput.ForeColor = Enabled
            ? (interactive ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceSecondary)
            : BasaltoTheme.OnSurfaceDisabled;
        _ = UpdateLayout();
    }

    private int TopOffset => string.IsNullOrEmpty(_label) ? 4 : LabelHeight + 4;

    private Rectangle GetPreviewRectangle()
    {
        int top = TopOffset;
        return new Rectangle(10, top, 44, 32);
    }

    private Rectangle GetHueTrackRectangle()
    {
        Rectangle preview = GetPreviewRectangle();
        int rightPadding = 14;
        int left = preview.Right + 12;
        int width = Math.Max(60, Right - left - rightPadding);
        return new Rectangle(left, preview.Y + ((preview.Height - 6) / 2), width, 6);
    }

    private Rectangle GetHueHitRectangle()
    {
        Rectangle track = GetHueTrackRectangle();
        return Rectangle.Inflate(track, 0, 8);
    }

    private Rectangle GetSwatchBounds(int index)
    {
        Rectangle preview = GetPreviewRectangle();
        int top = preview.Bottom + 10;
        int column = index % SwatchColumns;
        int row = index / SwatchColumns;
        return new Rectangle(
            preview.X + (column * (SwatchSize + SwatchGap)),
            top + (row * (SwatchSize + SwatchGap)),
            SwatchSize,
            SwatchSize);
    }

    private Rectangle GetHexRectangle()
    {
        int top = GetSwatchBounds(DefaultSwatches.Length - 1).Bottom + 10;
        return new Rectangle(10, top, 110, 30);
    }

    private int UpdateLayout()
    {
        Rectangle hex = GetHexRectangle();
        _hexInput.Bounds = new Rectangle(hex.X + 8, hex.Y + ((hex.Height - _hexInput.PreferredHeight) / 2), hex.Width - 16, _hexInput.PreferredHeight);
        return hex.Bottom;
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateLayout();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateLayout();
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!CanInteract || e.Button != MouseButtons.Left)
        {
            return;
        }

        if (GetHueHitRectangle().Contains(e.Location))
        {
            _draggingHue = true;
            Capture = true;
            UpdateHueFromPoint(e.X);
            return;
        }

        for (int i = 0; i < DefaultSwatches.Length; i++)
        {
            if (GetSwatchBounds(i).Contains(e.Location))
            {
                Value = DefaultSwatches[i];
                return;
            }
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_draggingHue && CanInteract)
        {
            UpdateHueFromPoint(e.X);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_draggingHue)
        {
            _draggingHue = false;
            Capture = false;
        }
    }

    private void UpdateHueFromPoint(int x)
    {
        Rectangle track = GetHueTrackRectangle();
        double ratio = Math.Clamp((x - track.Left) / (double)Math.Max(1, track.Width), 0, 1);
        _hue = ratio * 360;
        HsvToRgb(_hue, 1, 1, out byte r, out byte g, out byte b);
        string hex = $"#{r:X2}{g:X2}{b:X2}";
        if (_value != hex)
        {
            _value = hex;
            _updatingText = true;
            _hexInput.Text = hex;
            _updatingText = false;
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        Invalidate();
    }

    private static string? NormalizeHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return null;
        }

        string h = hex.Trim();
        if (!h.StartsWith('#'))
        {
            h = "#" + h;
        }

        if (h.Length == 4)
        {
            h = $"#{h[1]}{h[1]}{h[2]}{h[2]}{h[3]}{h[3]}";
        }

        if (h.Length != 7)
        {
            return null;
        }

        for (int i = 1; i < 7; i++)
        {
            if (!Uri.IsHexDigit(h[i]))
            {
                return null;
            }
        }

        return h.ToUpperInvariant();
    }

    private static double HueFromHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex) || hex.Length != 7)
        {
            return 0;
        }

        if (!int.TryParse(hex.AsSpan(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int r) ||
            !int.TryParse(hex.AsSpan(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int g) ||
            !int.TryParse(hex.AsSpan(5, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int b))
        {
            return 0;
        }

        RgbToHsv(r, g, b, out double h, out _, out _);
        return h;
    }

    private static void RgbToHsv(int r, int g, int b, out double h, out double s, out double v)
    {
        double rf = r / 255.0;
        double gf = g / 255.0;
        double bf = b / 255.0;
        double max = Math.Max(rf, Math.Max(gf, bf));
        double min = Math.Min(rf, Math.Min(gf, bf));
        double delta = max - min;
        v = max;
        s = max == 0 ? 0 : delta / max;
        h = delta == 0 ? 0 :
            max == rf ? 60 * (((gf - bf) / delta) % 6) :
            max == gf ? 60 * (((bf - rf) / delta) + 2) :
            60 * (((rf - gf) / delta) + 4);
        if (h < 0)
        {
            h += 360;
        }
    }

    private static void HsvToRgb(double h, double s, double v, out byte r, out byte g, out byte b)
    {
        double c = v * s;
        double x = c * (1 - Math.Abs(((h / 60) % 2) - 1));
        double m = v - c;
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
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        bool interactive = CanInteract;
        bool hasError = !string.IsNullOrEmpty(_errorText);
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

        // Preview swatch
        Rectangle preview = GetPreviewRectangle();
        Color previewColor = Color.Empty;
        if (!string.IsNullOrEmpty(_value))
        {
            previewColor = ColorTranslator.FromHtml(_value);
        }

        using (var previewPath = CreateRoundedRectanglePath(preview, 8))
        using (var previewBrush = new SolidBrush(previewColor.IsEmpty ? (enabled ? BasaltoTheme.SurfaceSunken : BasaltoTheme.SurfaceSunken) : previewColor))
        using (var previewPen = new Pen(hasError ? BasaltoTheme.DangerDefault : BasaltoTheme.BorderControl, 1f))
        {
            graphics.FillPath(previewBrush, previewPath);
            graphics.DrawPath(previewPen, previewPath);
        }

        // Hue bar
        Rectangle track = GetHueTrackRectangle();
        RectangleF hueRect = new(track.X, track.Y, track.Width, track.Height);
        using (var huePath = CreateRoundedRectanglePath(Rectangle.Round(hueRect), 3))
        using (var hueBrush = new LinearGradientBrush(
            new Rectangle(track.X - 1, track.Y, track.Width + 2, track.Height),
            Color.Red,
            Color.Red,
            LinearGradientMode.Horizontal))
        {
            ColorBlend blend = new()
            {
                Colors =
                [
                    Color.FromArgb(255, 255, 0, 0),
                    Color.FromArgb(255, 255, 255, 0),
                    Color.FromArgb(255, 0, 255, 0),
                    Color.FromArgb(255, 0, 255, 255),
                    Color.FromArgb(255, 0, 0, 255),
                    Color.FromArgb(255, 255, 0, 255),
                    Color.FromArgb(255, 255, 0, 0),
                ],
                Positions = [0f, 0.17f, 0.33f, 0.5f, 0.67f, 0.83f, 1f],
            };
            hueBrush.InterpolationColors = blend;
            graphics.FillPath(hueBrush, huePath);
        }

        float thumbX = track.Left + ((float)(_hue / 360.0) * track.Width);
        float thumbY = track.Y + (track.Height / 2f);
        Color thumbBorder = !interactive
            ? BasaltoTheme.BorderHairline
            : _draggingHue ? BasaltoTheme.AccentPressed : BasaltoTheme.AccentDefault;
        using (var thumbBrush = new SolidBrush(BasaltoTheme.SurfaceRaised))
        using (var thumbPen = new Pen(thumbBorder, 2f))
        {
            graphics.FillEllipse(thumbBrush, thumbX - 8, thumbY - 8, 16, 16);
            graphics.DrawEllipse(thumbPen, thumbX - 8, thumbY - 8, 16, 16);
        }

        // Swatches
        for (int i = 0; i < DefaultSwatches.Length; i++)
        {
            string swatch = DefaultSwatches[i];
            Rectangle bounds = GetSwatchBounds(i);
            Color swatchColor = ColorTranslator.FromHtml(swatch);
            using var swatchPath = CreateRoundedRectanglePath(bounds, 4);
            using var swatchBrush = new SolidBrush(enabled ? swatchColor : Color.FromArgb(120, swatchColor));
            graphics.FillPath(swatchBrush, swatchPath);
            bool selected = string.Equals(_value, swatch, StringComparison.OrdinalIgnoreCase);
            Color borderColor = !enabled
                ? BasaltoTheme.BorderHairline
                : selected
                    ? BasaltoTheme.FocusRing
                    : BasaltoTheme.BorderHairline;
            using var borderPen = new Pen(borderColor, selected ? 2f : 1f);
            graphics.DrawPath(borderPen, swatchPath);
        }

        // Hex input frame
        Rectangle hex = GetHexRectangle();
        using (var hexPath = CreateRoundedRectanglePath(hex, 8))
        using (var hexBrush = new SolidBrush(enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken))
        {
            Color hexBorder = !enabled
                ? BasaltoTheme.BorderHairline
                : hasError
                    ? BasaltoTheme.DangerDefault
                    : _hexFocused ? BasaltoTheme.FocusRing : BasaltoTheme.BorderControl;
            using var hexPen = new Pen(hexBorder, hasError || _hexFocused ? 2f : 1f);
            graphics.FillPath(hexBrush, hexPath);
            graphics.DrawPath(hexPen, hexPath);
        }

        string? message = hasError ? _errorText : _helperText;
        if (!string.IsNullOrEmpty(message))
        {
            using var helperFont = new Font(Font.FontFamily, 9f);
            TextRenderer.DrawText(
                graphics,
                message,
                helperFont,
                new Rectangle(0, Height - HelperHeight, Width, HelperHeight),
                hasError ? BasaltoTheme.DangerDefault : secondaryColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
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
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _textDebounce.Dispose();
            _hexInput.Dispose();
        }

        base.Dispose(disposing);
    }
}
