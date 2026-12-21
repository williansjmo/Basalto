namespace Basalto.Core.Rendering;

/// <summary>
/// Platform text measurement contract used by <see cref="TextLayout"/> to fit labels, truncate with
/// ellipsis and wrap paragraphs. Implementations measure with the platform font stack; tests can use a
/// deterministic fake.
/// </summary>
public interface ITextMeasurer
{
    /// <summary>
    /// Measures the horizontal advance of a single line of text.
    /// </summary>
    /// <param name="text">Text to measure. Never null, may be empty.</param>
    /// <param name="fontSize">Font size in DIP, greater than zero.</param>
    /// <param name="weight">Font weight.</param>
    /// <returns>The non-negative, finite width in DIP.</returns>
    double MeasureWidth(string text, double fontSize, SceneFontWeight weight);
}
