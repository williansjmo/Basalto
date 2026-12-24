using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A color picker with a hue slider, swatch palette, preview and hex/RGB text input.
/// </summary>
public partial class ColorPicker : IDisposable
{
    private const string DefaultInputId = "bsl-colorpicker";

    /// <summary>Gets or sets the selected color in hexadecimal format (e.g. <c>#2D5BFF</c>).</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the selected color changes.</summary>
    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>Gets or sets the associated label text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets optional helper text rendered below the input.</summary>
    [Parameter]
    public string? HelperText { get; set; }

    /// <summary>Gets or sets optional error text. When set, the picker enters the error state.</summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is required.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is read-only.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => $"{DefaultInputId}-{_instanceId}";
    private static int _nextId;

    private int _instanceId;

    private string? _hex;
    private double _hue;
    private double _saturation;
    private double _valueBrightness;

    private string CssWrapperClass =>
        "bsl-colorpicker-wrapper"
        + (Disabled ? " bsl-colorpicker--disabled" : "")
        + (ReadOnly ? " bsl-colorpicker--readonly" : "");

    private bool IsInteractive => !Disabled && !ReadOnly;

    private string? AriaRequired => Required ? "true" : null;

    private string? DescribedByIds
    {
        get
        {
            var ids = new List<string>(2);
            if (HasError)
            {
                ids.Add($"{ResolvedInputId}-error");
            }
            else if (!string.IsNullOrEmpty(HelperText))
            {
                ids.Add($"{ResolvedInputId}-helper");
            }

            return ids.Count > 0 ? string.Join(' ', ids) : null;
        }
    }

    private string PreviewCssClass =>
        "bsl-colorpicker__preview" + (string.IsNullOrEmpty(_hex) ? " bsl-colorpicker__preview--empty" : "");

    private string? PreviewStyle => string.IsNullOrEmpty(_hex) ? null : $"background-color: {_hex}";

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_instanceId == 0)
        {
            _instanceId = System.Threading.Interlocked.Increment(ref _nextId);
        }

        if (!string.IsNullOrEmpty(Value) && _hex != Value)
        {
            _hex = Value;
            TryParseHex(_hex, out var h, out var s, out var v);
            _hue = h;
            _saturation = s;
            _valueBrightness = v;
        }
    }

    private string? AriaInvalid => HasError ? "true" : null;

    private bool HasError => !string.IsNullOrEmpty(ErrorText);

    private async Task SetHexAsync(string hex)
    {
        if (!IsInteractive)
        {
            return;
        }

        var normalized = NormalizeHex(hex);
        if (normalized is null)
        {
            return;
        }

        if (_hex != normalized)
        {
            _hex = normalized;
            TryParseHex(normalized, out var h, out var s, out var v);
            _hue = h;
            _saturation = s;
            _valueBrightness = v;
            await ValueChanged.InvokeAsync(normalized);
        }
    }

    private async Task SetHueAsync(double hue)
    {
        if (!IsInteractive)
        {
            return;
        }

        _hue = hue % 360;
        if (_hue < 0) _hue += 360;
        HsvToRgb(_hue, _saturation, _valueBrightness, out var r, out var g, out var b);
        _hex = $"#{r:X2}{g:X2}{b:X2}";
        await ValueChanged.InvokeAsync(_hex);
    }

    private async Task SetSwatchAsync(string hex)
    {
        if (!IsInteractive)
        {
            return;
        }

        await SetHexAsync(hex);
    }

    private void OnHueInput(ChangeEventArgs e)
    {
        _ = SetHueAsync(double.Parse(e.Value?.ToString() ?? "0", NumberStyles.Any, CultureInfo.InvariantCulture));
    }

    private void OnHexInput(ChangeEventArgs e)
    {
        _ = SetHexAsync(e.Value?.ToString() ?? string.Empty);
    }

    private static bool TryParseHex(string? hex, out double h, out double s, out double v)
    {
        h = s = v = 0;
        if (string.IsNullOrWhiteSpace(hex))
        {
            return false;
        }

        var normalized = NormalizeHex(hex);
        if (normalized is null)
        {
            return false;
        }

        if (normalized.Length != 7)
        {
            return false;
        }

        if (!byte.TryParse(normalized.Substring(1, 2), System.Globalization.NumberStyles.HexNumber, null, out var r) ||
            !byte.TryParse(normalized.Substring(3, 2), System.Globalization.NumberStyles.HexNumber, null, out var g) ||
            !byte.TryParse(normalized.Substring(5, 2), System.Globalization.NumberStyles.HexNumber, null, out var b))
        {
            return false;
        }

        RgbToHsv(r, g, b, out h, out s, out v);
        return true;
    }

    private static string? NormalizeHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return null;
        }

        var h = hex.Trim().StartsWith("#") ? hex.Trim() : "#" + hex.Trim();
        if (h.Length == 4)
        {
            h = $"#{h[1]}{h[1]}{h[2]}{h[2]}{h[3]}{h[3]}";
        }

        return h.Length == 7 ? h : null;
    }

    private static void RgbToHsv(int r, int g, int b, out double h, out double s, out double v)
    {
        var rf = r / 255.0;
        var gf = g / 255.0;
        var bf = b / 255.0;
        var max = Math.Max(rf, Math.Max(gf, bf));
        var min = Math.Min(rf, Math.Min(gf, bf));
        var delta = max - min;

        v = max;
        s = max == 0 ? 0 : delta / max;

        if (delta == 0)
        {
            h = 0;
        }
        else if (max == rf)
        {
            h = 60 * (((gf - bf) / delta) % 6);
        }
        else if (max == gf)
        {
            h = 60 * (((bf - rf) / delta) + 2);
        }
        else
        {
            h = 60 * (((rf - gf) / delta) + 4);
        }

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
    public void Dispose()
    {
        // No unmanaged resources
    }
}
