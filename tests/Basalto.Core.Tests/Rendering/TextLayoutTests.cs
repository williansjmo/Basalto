using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Rendering;

public sealed class TextLayoutTests
{
    private const double FontSize = 10;

    [Fact]
    public void MeasureWidth_ReturnsMeasurerValueAndForwardsArguments()
    {
        RecordingMeasurer measurer = new((text, _, _) => text.Length * 7.5);

        double width = TextLayout.MeasureWidth("abc", measurer, 12.5, SceneFontWeight.Bold);

        Assert.Equal(22.5, width);
        Assert.Single(measurer.Calls);
        Assert.Equal(("abc", 12.5, SceneFontWeight.Bold), measurer.Calls[0]);
    }

    [Fact]
    public void MeasureWidth_EmptyText_ReturnsZeroWithoutCallingMeasurer()
    {
        RecordingMeasurer measurer = new((_, _, _) => 100);

        Assert.Equal(0.0, TextLayout.MeasureWidth(string.Empty, measurer, FontSize));
        Assert.Empty(measurer.Calls);
    }

    [Fact]
    public void MeasureWidth_ThrowsWhenMeasurerReturnsInvalidWidth()
    {
        RecordingMeasurer nan = new((_, _, _) => double.NaN);
        RecordingMeasurer infinite = new((_, _, _) => double.PositiveInfinity);
        RecordingMeasurer negative = new((_, _, _) => -1);

        Assert.Throws<InvalidOperationException>(() => TextLayout.MeasureWidth("abc", nan, FontSize));
        Assert.Throws<InvalidOperationException>(() => TextLayout.MeasureWidth("abc", infinite, FontSize));
        Assert.Throws<InvalidOperationException>(() => TextLayout.MeasureWidth("abc", negative, FontSize));
    }

    [Fact]
    public void Truncate_WhenTextFits_ReturnsOriginalText()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        string result = TextLayout.Truncate("abc", 30, measurer, FontSize);

        Assert.Equal("abc", result);
        Assert.Single(measurer.Calls);
    }

    [Fact]
    public void Truncate_WhenTextDoesNotFit_ReturnsLongestPrefixAndEllipsis()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        string result = TextLayout.Truncate("abcdefghij", 55, measurer, FontSize);

        Assert.Equal("abcd\u2026", result);
    }

    [Fact]
    public void Truncate_TrimsTrailingWhitespaceBeforeEllipsis()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        string result = TextLayout.Truncate("hello world", 75, measurer, FontSize);

        Assert.Equal("hello\u2026", result);
    }

    [Fact]
    public void Truncate_WhenEllipsisDoesNotFit_ReturnsEmpty()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        Assert.Equal(string.Empty, TextLayout.Truncate("abcdef", 5, measurer, FontSize));
    }

    [Fact]
    public void Truncate_WhenNoPrefixFitsButEllipsisDoes_ReturnsEllipsis()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        Assert.Equal("\u2026", TextLayout.Truncate("ab", 10, measurer, FontSize));
    }

    [Fact]
    public void Truncate_WithEmptyEllipsis_TruncatesWithoutMarker()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        string result = TextLayout.Truncate("abcdefgh", 35, measurer, FontSize, ellipsis: string.Empty);

        Assert.Equal("abc", result);
    }

    [Fact]
    public void Truncate_EmptyText_ReturnsEmptyWithoutMeasuring()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        Assert.Equal(string.Empty, TextLayout.Truncate(string.Empty, 50, measurer, FontSize));
        Assert.Empty(measurer.Calls);
    }

    [Fact]
    public void Truncate_DoesNotSplitSurrogatePair()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        string result = TextLayout.Truncate("😀😀", 25, measurer, FontSize);

        Assert.Equal("\u2026", result);
    }

    [Fact]
    public void Truncate_ForwardsFontWeight()
    {
        RecordingMeasurer measurer = new((text, _, weight) => text.Length * (weight == SceneFontWeight.Bold ? 20 : 10));

        string result = TextLayout.Truncate("abcdef", 60, measurer, FontSize, SceneFontWeight.Bold);

        Assert.Equal("ab\u2026", result);
        Assert.All(measurer.Calls, call => Assert.Equal(SceneFontWeight.Bold, call.Weight));
    }

    [Fact]
    public void Truncate_RejectsLineBreaksInEllipsis()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => TextLayout.Truncate("abc", 50, CharacterMeasurer(), FontSize, ellipsis: ".\n"));

        Assert.Equal("ellipsis", exception.ParamName);
    }

    [Fact]
    public void Truncate_ValidatesArguments()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => TextLayout.Truncate(null!, 50, measurer, FontSize)).ParamName);
        Assert.Equal("measurer", Assert.Throws<ArgumentNullException>(() => TextLayout.Truncate("abc", 50, null!, FontSize)).ParamName);
        Assert.Equal("ellipsis", Assert.Throws<ArgumentNullException>(() => TextLayout.Truncate("abc", 50, measurer, FontSize, ellipsis: null!)).ParamName);
        Assert.Equal("maxWidth", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Truncate("abc", 0, measurer, FontSize)).ParamName);
        Assert.Equal("maxWidth", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Truncate("abc", -1, measurer, FontSize)).ParamName);
        Assert.Equal("maxWidth", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Truncate("abc", double.NaN, measurer, FontSize)).ParamName);
        Assert.Equal("maxWidth", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Truncate("abc", double.PositiveInfinity, measurer, FontSize)).ParamName);
        Assert.Equal("fontSize", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Truncate("abc", 50, measurer, 0)).ParamName);
        Assert.Equal("fontSize", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Truncate("abc", 50, measurer, double.NaN)).ParamName);
        Assert.Equal("weight", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Truncate("abc", 50, measurer, FontSize, (SceneFontWeight)99)).ParamName);
    }

    [Fact]
    public void Truncate_InvalidMeasurerWidth_ThrowsInvalidOperationException()
    {
        RecordingMeasurer measurer = new((_, _, _) => double.NaN);

        Assert.Throws<InvalidOperationException>(() => TextLayout.Truncate("abc", 50, measurer, FontSize));
    }

    [Fact]
    public void Wrap_WrapsOnWordBoundaries()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        IReadOnlyList<string> lines = TextLayout.Wrap("the quick brown fox", 90, measurer, FontSize);

        Assert.Equal(["the quick", "brown fox"], lines);
    }

    [Fact]
    public void Wrap_BreaksLongWordsIntoChunksAndContinuesLine()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        IReadOnlyList<string> lines = TextLayout.Wrap("abcdefghij z", 40, measurer, FontSize);

        Assert.Equal(["abcd", "efgh", "ij z"], lines);
    }

    [Fact]
    public void Wrap_PreservesExplicitLineBreaksAndCollapsesWhitespace()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        IReadOnlyList<string> lines = TextLayout.Wrap("one\r\n\r\ntwo   three\n", 100, measurer, FontSize);

        Assert.Equal(["one", string.Empty, "two three", string.Empty], lines);
    }

    [Fact]
    public void Wrap_WordExactlyFittingLine_StaysOnOwnLine()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        IReadOnlyList<string> lines = TextLayout.Wrap("abcde fghij", 50, measurer, FontSize);

        Assert.Equal(["abcde", "fghij"], lines);
    }

    [Fact]
    public void Wrap_SingleCharacterWiderThanMaxWidth_OccupiesOwnLine()
    {
        RecordingMeasurer measurer = new((text, _, _) => text.Length * 100.0);

        IReadOnlyList<string> lines = TextLayout.Wrap("a b", 50, measurer, FontSize);

        Assert.Equal(["a", "b"], lines);
    }

    [Fact]
    public void Wrap_DoesNotSplitSurrogatePair()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        IReadOnlyList<string> lines = TextLayout.Wrap("😀😀", 30, measurer, FontSize);

        Assert.Equal(["😀", "😀"], lines);
    }

    [Fact]
    public void Wrap_EmptyText_ReturnsEmptyReadOnlyList()
    {
        IReadOnlyList<string> lines = TextLayout.Wrap(string.Empty, 50, CharacterMeasurer(), FontSize);

        Assert.Empty(lines);
        Assert.IsAssignableFrom<IList<string>>(lines);
        Assert.Throws<NotSupportedException>(() => ((IList<string>)lines).Add("x"));
    }

    [Fact]
    public void Wrap_WhitespaceOnlyText_ReturnsSingleEmptyLine()
    {
        IReadOnlyList<string> lines = TextLayout.Wrap("   ", 50, CharacterMeasurer(), FontSize);

        Assert.Equal([string.Empty], lines);
    }

    [Fact]
    public void Wrap_ResultIsReadOnlyAndForwardsWeight()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        IReadOnlyList<string> lines = TextLayout.Wrap("alpha beta", 500, measurer, FontSize, SceneFontWeight.Medium);

        Assert.Equal(["alpha beta"], lines);
        Assert.All(measurer.Calls, call => Assert.Equal(SceneFontWeight.Medium, call.Weight));
        Assert.All(measurer.Calls, call => Assert.Equal(FontSize, call.FontSize));
        Assert.Throws<NotSupportedException>(() => ((IList<string>)lines).Add("x"));
    }

    [Fact]
    public void Wrap_ValidatesArguments()
    {
        RecordingMeasurer measurer = CharacterMeasurer();

        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => TextLayout.Wrap(null!, 50, measurer, FontSize)).ParamName);
        Assert.Equal("measurer", Assert.Throws<ArgumentNullException>(() => TextLayout.Wrap("abc", 50, null!, FontSize)).ParamName);
        Assert.Equal("maxWidth", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Wrap("abc", 0, measurer, FontSize)).ParamName);
        Assert.Equal("maxWidth", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Wrap("abc", double.NaN, measurer, FontSize)).ParamName);
        Assert.Equal("fontSize", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Wrap("abc", 50, measurer, -1)).ParamName);
        Assert.Equal("weight", Assert.Throws<ArgumentOutOfRangeException>(() => TextLayout.Wrap("abc", 50, measurer, FontSize, (SceneFontWeight)99)).ParamName);
    }

    [Fact]
    public void Wrap_InvalidMeasurerWidth_ThrowsInvalidOperationException()
    {
        RecordingMeasurer infinite = new((_, _, _) => double.PositiveInfinity);

        Assert.Throws<InvalidOperationException>(() => TextLayout.Wrap("abc", 50, infinite, FontSize));
    }

    private static RecordingMeasurer CharacterMeasurer() => new((text, fontSize, _) => text.Length * fontSize);

    private sealed class RecordingMeasurer(Func<string, double, SceneFontWeight, double> measure) : ITextMeasurer
    {
        public List<(string Text, double FontSize, SceneFontWeight Weight)> Calls { get; } = new();

        public double MeasureWidth(string text, double fontSize, SceneFontWeight weight)
        {
            Calls.Add((text, fontSize, weight));
            return measure(text, fontSize, weight);
        }
    }
}
