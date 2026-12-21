using System.Text;

namespace Basalto.Core.Rendering;

/// <summary>
/// A self-authored vector icon defined by a name, a square view box and SVG path data.
/// Paths use the standard SVG mini-language and are rendered with <c>currentColor</c> so they
/// follow text color, theme changes and forced-colors mode. The same path data can also be
/// converted to native geometry by platform renderers.
/// </summary>
public sealed class IconData
{
    private const string OutlineStrokeWidth = "2";

    /// <summary>
    /// Initializes an icon definition.
    /// </summary>
    /// <param name="name">
    /// Stable kebab-case identifier: starts with a lowercase ASCII letter and contains only
    /// lowercase ASCII letters, digits and single hyphens.
    /// </param>
    /// <param name="pathData">
    /// Non-empty SVG path data. Must start with a moveto command (<c>M</c> or <c>m</c>) and use
    /// only path command letters, numbers, separators, signs, decimal points and ASCII whitespace.
    /// </param>
    /// <param name="isFilled">
    /// <see langword="true"/> to fill the path with <c>currentColor</c>; <see langword="false"/>
    /// (default) to stroke it with round caps and joins.
    /// </param>
    /// <param name="viewBoxSize">Width and height of the square design grid. Must be finite and positive. Defaults to 24.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="name"/> or <paramref name="pathData"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the name or path data is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="viewBoxSize"/> is not finite/positive.</exception>
    public IconData(string name, string pathData, bool isFilled = false, double viewBoxSize = 24)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(pathData);
        ValidateName(name);
        ValidatePathData(pathData);
        if (!double.IsFinite(viewBoxSize) || viewBoxSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(viewBoxSize), viewBoxSize, "View box size must be finite and greater than zero.");
        }

        Name = name;
        PathData = pathData;
        IsFilled = isFilled;
        ViewBoxSize = viewBoxSize;
    }

    /// <summary>Gets the kebab-case icon identifier.</summary>
    public string Name { get; }

    /// <summary>Gets the SVG path data.</summary>
    public string PathData { get; }

    /// <summary>Gets a value indicating whether the icon is filled rather than stroked.</summary>
    public bool IsFilled { get; }

    /// <summary>Gets the width and height of the square view box.</summary>
    public double ViewBoxSize { get; }

    /// <summary>
    /// Renders the icon as a standalone inline SVG fragment using <c>currentColor</c>.
    /// Decorative icons (no label) are hidden from assistive technology; labeled icons expose
    /// <c>role="img"</c> and an <c>aria-label</c>.
    /// </summary>
    /// <param name="pixelSize">Rendered width and height in CSS pixels. Must be finite and positive.</param>
    /// <param name="label">Optional accessible label; decorative when null or omitted.</param>
    /// <returns>An SVG fragment with no XML declaration or surrounding whitespace.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="pixelSize"/> is not finite/positive.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="label"/> is empty or whitespace.</exception>
    public string ToSvg(double pixelSize, string? label = null)
    {
        if (!double.IsFinite(pixelSize) || pixelSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pixelSize), pixelSize, "Icon size must be finite and greater than zero.");
        }

        if (label is not null && string.IsNullOrWhiteSpace(label))
        {
            throw new ArgumentException("Icon label cannot be empty or whitespace when provided.", nameof(label));
        }

        string size = SvgFormat.Number(pixelSize);
        string viewBoxSize = SvgFormat.Number(ViewBoxSize);
        StringBuilder builder = new(256);
        builder.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 ")
            .Append(viewBoxSize)
            .Append(' ')
            .Append(viewBoxSize)
            .Append("\" width=\"")
            .Append(size)
            .Append("\" height=\"")
            .Append(size)
            .Append("\" class=\"bsl-icon\"");
        if (IsFilled)
        {
            builder.Append(" fill=\"currentColor\"");
        }
        else
        {
            builder.Append(" fill=\"none\" stroke=\"currentColor\" stroke-width=\"")
                .Append(OutlineStrokeWidth)
                .Append("\" stroke-linecap=\"round\" stroke-linejoin=\"round\"");
        }

        if (label is null)
        {
            builder.Append(" aria-hidden=\"true\"");
        }
        else
        {
            builder.Append(" role=\"img\" aria-label=\"")
                .Append(SvgFormat.Escape(label))
                .Append('"');
        }

        builder.Append("><path d=\"")
            .Append(PathData)
            .Append("\"/></svg>");
        return builder.ToString();
    }

    private static void ValidateName(string name)
    {
        if (name.Length == 0 || !char.IsAsciiLetterLower(name[0]))
        {
            throw new ArgumentException("Icon name must start with a lowercase ASCII letter.", nameof(name));
        }

        bool previousHyphen = false;
        foreach (char character in name)
        {
            if (character == '-')
            {
                if (previousHyphen)
                {
                    throw new ArgumentException("Icon name cannot contain consecutive hyphens or end with a hyphen.", nameof(name));
                }

                previousHyphen = true;
                continue;
            }

            if (!char.IsAsciiLetterLower(character) && !char.IsAsciiDigit(character))
            {
                throw new ArgumentException("Icon name may contain only lowercase ASCII letters, digits and single hyphens.", nameof(name));
            }

            previousHyphen = false;
        }

        if (previousHyphen)
        {
            throw new ArgumentException("Icon name cannot end with a hyphen.", nameof(name));
        }
    }

    private static void ValidatePathData(string pathData)
    {
        if (string.IsNullOrWhiteSpace(pathData))
        {
            throw new ArgumentException("Icon path data cannot be empty or whitespace.", nameof(pathData));
        }

        if (pathData[0] is not ('M' or 'm'))
        {
            throw new ArgumentException("Icon path data must start with a moveto command (M or m).", nameof(pathData));
        }

        bool hasNumber = false;
        foreach (char character in pathData)
        {
            if (character is 'M' or 'm' or 'Z' or 'z' or 'L' or 'l' or 'H' or 'h' or 'V' or 'v'
                or 'C' or 'c' or 'S' or 's' or 'Q' or 'q' or 'T' or 't' or 'A' or 'a')
            {
                continue;
            }

            if (char.IsAsciiDigit(character))
            {
                hasNumber = true;
                continue;
            }

            if (character is '.' or ',' or '-' or '+' or ' ' or '\t' or '\r' or '\n')
            {
                continue;
            }

            throw new ArgumentException(
                $"Icon path data contains unsupported character '{character}'.",
                nameof(pathData));
        }

        if (!hasNumber)
        {
            throw new ArgumentException("Icon path data must contain at least one coordinate.", nameof(pathData));
        }
    }
}
