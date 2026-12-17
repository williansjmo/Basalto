using System.Globalization;

namespace Basalto.Core.Theming;

/// <summary>
/// Immutable 8-bit-per-channel RGBA color used across Basalto theming and rendering.
/// </summary>
public readonly record struct BasaltoColor
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoColor"/> struct.
    /// </summary>
    /// <param name="r">Red channel (0-255).</param>
    /// <param name="g">Green channel (0-255).</param>
    /// <param name="b">Blue channel (0-255).</param>
    /// <param name="a">Alpha channel (0-255). Defaults to 255 (opaque).</param>
    public BasaltoColor(byte r, byte g, byte b, byte a = 255)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    /// <summary>Gets the red channel (0-255).</summary>
    public byte R { get; }

    /// <summary>Gets the green channel (0-255).</summary>
    public byte G { get; }

    /// <summary>Gets the blue channel (0-255).</summary>
    public byte B { get; }

    /// <summary>Gets the alpha channel (0-255).</summary>
    public byte A { get; }

    /// <summary>Gets a value indicating whether the color is fully opaque.</summary>
    public bool IsOpaque => A == 255;

    /// <summary>Gets the relative luminance (WCAG 2.x) of the RGB channels, ignoring alpha.</summary>
    public double RelativeLuminance
    {
        get
        {
            var r = Linearize(R);
            var g = Linearize(G);
            var b = Linearize(B);
            return (0.2126 * r) + (0.7152 * g) + (0.0722 * b);
        }
    }

    /// <summary>
    /// Creates an opaque color from 8-bit RGB channels.
    /// </summary>
    /// <param name="r">Red channel (0-255).</param>
    /// <param name="g">Green channel (0-255).</param>
    /// <param name="b">Blue channel (0-255).</param>
    /// <returns>The created color.</returns>
    public static BasaltoColor FromRgb(byte r, byte g, byte b) => new(r, g, b);

    /// <summary>
    /// Creates a color from 8-bit ARGB channels.
    /// </summary>
    /// <param name="a">Alpha channel (0-255).</param>
    /// <param name="r">Red channel (0-255).</param>
    /// <param name="g">Green channel (0-255).</param>
    /// <param name="b">Blue channel (0-255).</param>
    /// <returns>The created color.</returns>
    public static BasaltoColor FromArgb(byte a, byte r, byte g, byte b) => new(r, g, b, a);

    /// <summary>
    /// Parses a hexadecimal color in the form <c>#RRGGBB</c> or <c>#RRGGBBAA</c>
    /// (the leading <c>#</c> is optional).
    /// </summary>
    /// <param name="hex">Hexadecimal color text.</param>
    /// <returns>The parsed color.</returns>
    /// <exception cref="FormatException">Thrown when the text is not a valid hexadecimal color.</exception>
    public static BasaltoColor FromHex(string hex)
    {
        ArgumentNullException.ThrowIfNull(hex);

        var text = hex.AsSpan().Trim();
        if (text.Length > 0 && text[0] == '#')
        {
            text = text[1..];
        }

        if (text.Length is not (6 or 8))
        {
            throw new FormatException($"'{hex}' is not a valid hexadecimal color. Expected #RRGGBB or #RRGGBBAA.");
        }

        if (!byte.TryParse(text[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r) ||
            !byte.TryParse(text.Slice(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g) ||
            !byte.TryParse(text.Slice(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b))
        {
            throw new FormatException($"'{hex}' is not a valid hexadecimal color.");
        }

        if (text.Length == 8)
        {
            if (!byte.TryParse(text.Slice(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var a))
            {
                throw new FormatException($"'{hex}' is not a valid hexadecimal color.");
            }

            return new BasaltoColor(r, g, b, a);
        }

        return new BasaltoColor(r, g, b);
    }

    /// <summary>
    /// Returns a copy of this color with the specified alpha channel.
    /// </summary>
    /// <param name="alpha">Alpha channel (0-255).</param>
    /// <returns>The color with the new alpha.</returns>
    public BasaltoColor WithAlpha(byte alpha) => new(R, G, B, alpha);

    /// <summary>
    /// Computes the WCAG 2.x contrast ratio between this color and <paramref name="other"/>.
    /// The result ranges from 1.0 (identical luminance) to 21.0 (black against white).
    /// </summary>
    /// <param name="other">The color to compare against.</param>
    /// <returns>The contrast ratio.</returns>
    public double ContrastRatio(BasaltoColor other)
    {
        var l1 = RelativeLuminance;
        var l2 = other.RelativeLuminance;
        var lighter = Math.Max(l1, l2);
        var darker = Math.Min(l1, l2);
        return (lighter + 0.05) / (darker + 0.05);
    }

    /// <summary>
    /// Composites this color as a source-over overlay on top of <paramref name="background"/>.
    /// </summary>
    /// <param name="background">The destination (background) color.</param>
    /// <returns>The composited color.</returns>
    public BasaltoColor CompositeOver(BasaltoColor background)
    {
        var sa = A / 255.0;
        var ba = background.A / 255.0;
        var outA = sa + (ba * (1 - sa));
        if (outA <= 0)
        {
            return default;
        }

        var r = ((R * sa) + (background.R * ba * (1 - sa))) / outA;
        var g = ((G * sa) + (background.G * ba * (1 - sa))) / outA;
        var b = ((B * sa) + (background.B * ba * (1 - sa))) / outA;

        return new BasaltoColor(
            ToByte(r),
            ToByte(g),
            ToByte(b),
            ToByte(outA * 255.0));
    }

    /// <summary>
    /// Formats the color as <c>#RRGGBB</c> when opaque or <c>#RRGGBBAA</c> otherwise.
    /// </summary>
    /// <returns>The CSS-style hexadecimal representation.</returns>
    public string ToCssHex() => IsOpaque
        ? string.Create(CultureInfo.InvariantCulture, $"#{R:X2}{G:X2}{B:X2}")
        : string.Create(CultureInfo.InvariantCulture, $"#{R:X2}{G:X2}{B:X2}{A:X2}");

    /// <summary>
    /// Formats the color as <c>#AARRGGBB</c> (WPF/XAML order).
    /// </summary>
    /// <returns>The XAML-style hexadecimal representation.</returns>
    public string ToArgbHex() => string.Create(CultureInfo.InvariantCulture, $"#{A:X2}{R:X2}{G:X2}{B:X2}");

    private static double Linearize(byte channel)
    {
        var s = channel / 255.0;
        return s <= 0.04045 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
    }

    private static byte ToByte(double value)
    {
        var rounded = Math.Round(value, MidpointRounding.AwayFromZero);
        return (byte)Math.Clamp(rounded, 0, 255);
    }
}
