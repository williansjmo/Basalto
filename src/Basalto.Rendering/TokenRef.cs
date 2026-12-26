using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Basalto.Rendering;

/// <summary>
/// A value that is either a literal (number or text) or a token reference such as <c>{color.accent.default}</c>.
/// Token references are resolved against the active theme and design tokens by the style resolver.
/// </summary>
public readonly struct TokenRef
{
    /// <summary>
    /// Initializes a token reference from a raw JSON value text. A text starting with <c>{</c> and ending with
    /// <c>}</c> is treated as a token reference; anything that parses as a number is a number literal; otherwise
    /// it is a text literal (for example <c>transparent</c> or <c>none</c>).
    /// </summary>
    /// <param name="raw">Raw value text. Cannot be null.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="raw"/> is null.</exception>
    public TokenRef(string raw)
    {
        ArgumentNullException.ThrowIfNull(raw);
        Raw = raw;

        if (TryParseReference(raw, out var reference))
        {
            Kind = TokenRefKind.Reference;
            Reference = reference;
            Number = null;
        }
        else if (double.TryParse(raw, CultureInfo.InvariantCulture, out var number))
        {
            Kind = TokenRefKind.NumberLiteral;
            Reference = null;
            Number = number;
        }
        else
        {
            Kind = TokenRefKind.TextLiteral;
            Reference = null;
            Number = null;
        }
    }

    /// <summary>Gets the raw value text as written in the visual spec JSON.</summary>
    public string Raw { get; }

    /// <summary>Gets the kind of value.</summary>
    public TokenRefKind Kind { get; }

    /// <summary>Gets the referenced token path when <see cref="Kind"/> is <see cref="TokenRefKind.Reference"/>.</summary>
    public string? Reference { get; }

    /// <summary>Gets the numeric value when <see cref="Kind"/> is <see cref="TokenRefKind.NumberLiteral"/>.</summary>
    public double? Number { get; }

    /// <summary>Gets a value indicating whether this is a token reference.</summary>
    public bool IsReference => Kind == TokenRefKind.Reference;

    /// <summary>Gets a value indicating whether this is a number literal.</summary>
    public bool IsNumber => Kind == TokenRefKind.NumberLiteral;

    /// <summary>Gets a value indicating whether this is a text literal.</summary>
    public bool IsText => Kind == TokenRefKind.TextLiteral;

    /// <summary>Creates a token reference to the given token path.</summary>
    /// <param name="path">Token path, for example <c>color.accent.default</c>.</param>
    public static TokenRef FromReference(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return new($"{{{path}}}");
    }

    /// <summary>Creates a number literal token reference.</summary>
    /// <param name="value">Numeric value.</param>
    public static TokenRef FromNumber(double value) =>
        new(value.ToString("0.############", CultureInfo.InvariantCulture));

    /// <summary>Creates a text literal token reference.</summary>
    /// <param name="text">Literal text.</param>
    public static TokenRef FromText(string text) =>
        new(text ?? string.Empty);

    private static bool TryParseReference(string raw, [NotNullWhen(true)] out string? reference)
    {
        if (raw.Length > 2 && raw[0] == '{' && raw[^1] == '}')
        {
            reference = raw[1..^1].Trim();
            return reference.Length > 0;
        }

        reference = null;
        return false;
    }
}

/// <summary>Kind of a <see cref="TokenRef"/> value.</summary>
public enum TokenRefKind
{
    /// <summary>A token reference such as <c>{color.accent.default}</c>.</summary>
    Reference,

    /// <summary>A numeric literal.</summary>
    NumberLiteral,

    /// <summary>A text literal such as <c>transparent</c> or <c>none</c>.</summary>
    TextLiteral,
}
