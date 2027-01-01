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
    private const int MessageHeight = 18;
    private const int BodyPadding = 12;
    private const int PreviewSize = 32;
    private const int ControlsGap = 12;
    private const int StackGap = 8;
    private const int HueRowHeight = 20;
    private const int HueSliderHeight = 12;
    private const int SwatchSize = 24;
    private const int SwatchGap = 4;
    private const int SwatchColumns = 8;
    private const int SwatchRows = 2;
    private const int InputWidth = 110;
    private const int InputHeight = 32;
    private const int SwatchesHeight = (SwatchRows * SwatchSize) + ((SwatchRows - 1) * SwatchGap);
    private const int StackHeight = HueRowHeight + StackGap + SwatchesHeight + StackGap + InputHeight;
    private const int BodyHeight = (BodyPadding * 2) + StackHeight;

    private static readonly string[] DefaultSwatches =
    [
        "#000000", "#FFFFFF", "#2D5BFF", "#1E46E0", "#0F1F5E",
        "#9DB4FF", "#EEF2FF", "#0B0F17", "#7A8598", "#F5F6F8",
        "#F97066", "#4A160F", "#273142", "#06080C", "#151C27", "#12B76A",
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
    private bool _hovered;

    private readonly System.Windows.Forms.TextBox _hexInput = new();
    private readonly System.Windows.Forms.Timer _textDebounce = new() { Interval = 150 };
    private Font? _hexFont;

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

    /// <summary>Gets or sets the placeholder text.</summary>
    [Description("Gets or sets the placeholder text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Placeholder
    {
        get => _placeholder;
        set
        {
            if (_placeholder != value)
            {
                _placeholder = value ?? string.Empty;
                _hexInput.PlaceholderText = _placeholder;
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
        Size = new Size(420, BodyHeight);
        Cursor = Cursors.Default;

        _hexInput.BorderStyle = BorderStyle.None;
        _hexInput.BackColor = BasaltoTheme.SurfaceRaised;
        _hexInput.ForeColor = BasaltoTheme.OnSurfacePrimary;
        UpdateHexFont();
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

    private int TopOffset => string.IsNullOrEmpty(_label) ? 0 : LabelHeight;

    private int BottomOffset => string.IsNullOrEmpty(_helperText) && string.IsNullOrEmpty(_errorText) ? 0 : MessageHeight;

    private Rectangle GetBodyBounds()
    {
        return new Rectangle(1, TopOffset, Math.Max(0, Width - 2), BodyHeight - 1);
    }

    private Rectangle GetPreviewRectangle()
    {
        Rectangle body = GetBodyBounds();
        return new Rectangle(body.Left + BodyPadding, body.Top + BodyPadding, PreviewSize, PreviewSize);
    }

    private int ContentTop => GetBodyBounds().Top + BodyPadding;

    private int ControlsLeft => GetPreviewRectangle().Right + ControlsGap;

    private int ControlsWidth => Math.Max(40, GetBodyBounds().Right - BodyPadding - ControlsLeft);

    private Rectangle GetHueTrackRectangle()
    {
        return new Rectangle(
            ControlsLeft,
            ContentTop + ((HueRowHeight - HueSliderHeight) / 2),
            ControlsWidth,
            HueSliderHeight);
    }

    private Rectangle GetHueHitRectangle()
    {
        Rectangle track = GetHueTrackRectangle();
        return new Rectangle(track.X, ContentTop, track.Width, HueRowHeight);
    }

    private Rectangle GetSwatchBounds(int index)
    {
        int column = index % SwatchColumns;
        int row = index / SwatchColumns;
        return new Rectangle(
            ControlsLeft + (column * (SwatchSize + SwatchGap)),
            ContentTop + HueRowHeight + StackGap + (row * (SwatchSize + SwatchGap)),
            SwatchSize,
            SwatchSize);
    }

    private Rectangle GetHexRectangle()
    {
        int width = Math.Min(InputWidth, ControlsWidth);
        return new Rectangle(
            ControlsLeft,
            ContentTop + HueRowHeight + StackGap + SwatchesHeight + StackGap,
            width,
            InputHeight);
    }

    private void UpdateMinimumHeight()
    {
        int height = TopOffset + BodyHeight + BottomOffset;
        MinimumSize = new Size(320, height);
        if (Height < height)
        {
            Height = height;
        }
    }

    private void UpdateLayout()
    {
        UpdateMinimumHeight();
        Rectangle hex = GetHexRectangle();
        int inputHeight = Math.Max(16, _hexInput.PreferredHeight);
        int inputTop = hex.Y + Math.Max(0, (hex.Height - inputHeight) / 2);
        _hexInput.Bounds = new Rectangle(
            hex.X + 8,
            inputTop,
            Math.Max(10, hex.Width - 16),
            inputHeight);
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
        bool interactive = CanInteract;
        _hexInput.Enabled = Enabled;
        _hexInput.ReadOnly = !interactive;
        _hexInput.BackColor = Enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        _hexInput.ForeColor = Enabled
            ? (interactive ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceSecondary)
            : BasaltoTheme.OnSurfaceDisabled;
        UpdateLayout();
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateLayout();
    }

    private void UpdateHexFont()
    {
        var font = new Font(Font.FontFamily, 10f);
        Font? stale = _hexFont;
        _hexFont = font;
        _hexInput.Font = font;
        stale?.Dispose();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateHexFont();
        UpdateLayout();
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
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (Enabled)
        {
            Focus();
        }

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
            Invalidate();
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
        bool focused = ContainsFocus || _hexFocused || _draggingHue;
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

        Rectangle body = GetBodyBounds();
        Color bodySurface = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color bodyBorder = !enabled
            ? BasaltoTheme.BorderHairline
            : hasError
                ? BasaltoTheme.DangerDefault
                : focused
                    ? BasaltoTheme.FocusRing
                    : _hovered && interactive ? BasaltoTheme.BorderStrong : BasaltoTheme.BorderControl;
        using (var bodyPath = CreateRoundedRectanglePath(body, 10))
        using (var bodyBrush = new SolidBrush(bodySurface))
        using (var bodyPen = new Pen(bodyBorder, hasError || focused ? 2f : 1f))
        {
            graphics.FillPath(bodyBrush, bodyPath);
            graphics.DrawPath(bodyPen, bodyPath);
        }

        // Preview swatch
        Rectangle preview = GetPreviewRectangle();
        Color previewColor = Color.Empty;
        if (!string.IsNullOrEmpty(_value))
        {
            previewColor = ColorTranslator.FromHtml(_value);
        }

        Color previewBorder = enabled ? BasaltoTheme.BorderControl : BasaltoTheme.BorderHairline;
        using (var previewPath = CreateRoundedRectanglePath(preview, 10))
        {
            if (previewColor.IsEmpty)
            {
                using var emptyBrush = new SolidBrush(bodySurface);
                graphics.FillPath(emptyBrush, previewPath);
                using var diagonalPen = new Pen(previewBorder, 1f);
                graphics.DrawLine(diagonalPen, preview.Left + 2, preview.Bottom - 2, preview.Right - 2, preview.Top + 2);
            }
            else
            {
                using var previewBrush = new SolidBrush(enabled ? previewColor : Color.FromArgb(140, previewColor));
                graphics.FillPath(previewBrush, previewPath);
            }

            using var previewPen = new Pen(previewBorder, 1f);
            graphics.DrawPath(previewPen, previewPath);
        }

        // Hue slider
        Rectangle track = GetHueTrackRectangle();
        using (var huePath = CreateRoundedRectanglePath(track, HueSliderHeight / 2))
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

            if (!interactive)
            {
                using var wash = new SolidBrush(Color.FromArgb(enabled ? 115 : 140, bodySurface));
                graphics.FillPath(wash, huePath);
            }

            Color hueBorder = interactive ? BasaltoTheme.BorderControl : BasaltoTheme.BorderHairline;
            using var huePen = new Pen(hueBorder, 1f);
            graphics.DrawPath(huePen, huePath);
        }

        float thumbX = track.Left + ((float)(_hue / 360.0) * track.Width);
        float thumbY = track.Top + (track.Height / 2f);
        Color thumbFill = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color thumbBorder = interactive
            ? (_draggingHue ? BasaltoTheme.AccentPressed : BasaltoTheme.AccentDefault)
            : (enabled ? BasaltoTheme.BorderStrong : BasaltoTheme.BorderHairline);
        using (var thumbBrush = new SolidBrush(thumbFill))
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
            Color swatchFill = enabled && interactive ? swatchColor : Color.FromArgb(140, swatchColor);
            using var swatchBrush = new SolidBrush(swatchFill);
            graphics.FillPath(swatchBrush, swatchPath);
            bool selected = string.Equals(_value, swatch, StringComparison.OrdinalIgnoreCase);
            Color borderColor = !enabled
                ? BasaltoTheme.BorderHairline
                : selected
                    ? BasaltoTheme.FocusRing
                    : BasaltoTheme.BorderControl;
            using var borderPen = new Pen(borderColor, selected && enabled ? 2f : 1f);
            graphics.DrawPath(borderPen, swatchPath);
        }

        // Hex input frame
        Rectangle hex = GetHexRectangle();
        using (var hexPath = CreateRoundedRectanglePath(hex, 4))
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
            _textDebounce.Dispose();
            _hexInput.Dispose();
            _hexFont?.Dispose();
            _hexFont = null;
        }

        base.Dispose(disposing);
    }
}
