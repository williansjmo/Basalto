using Basalto.Core.Selection;

namespace Basalto.Core.Tests.Selection;

public sealed class ClipboardFormatterTests
{
    [Fact]
    public void Format_JoinsRowsWithCrLfAndFieldsWithTabs()
    {
        string text = ClipboardFormatter.Format(
            new[]
            {
                new[] { "Name", "Age", "City" },
                new[] { "Ana", "34", "Madrid" },
                new[] { "Luis", "28", "Bogotá" },
            });

        Assert.Equal("Name\tAge\tCity\r\nAna\t34\tMadrid\r\nLuis\t28\tBogotá", text);
    }

    [Fact]
    public void Format_NullCellsBecomeEmptyFields()
    {
        string text = ClipboardFormatter.Format(
            new[]
            {
                new string?[] { null, "a", null },
                new string?[] { "", " ", null },
            });

        Assert.Equal("\ta\t\r\n\t \t", text);
    }

    [Fact]
    public void Format_EscapesTabsLineBreaksAndQuotes()
    {
        string text = ClipboardFormatter.Format(
            new[]
            {
                new[] { "plain", "has\ttab", "has\"quote", "line\nbreak", "cr\rlf" },
            });

        Assert.Equal("plain\t\"has\ttab\"\t\"has\"\"quote\"\t\"line\nbreak\"\t\"cr\rlf\"", text);
    }

    [Fact]
    public void Format_EmptyRows_ReturnsEmptyString()
    {
        Assert.Equal(string.Empty, ClipboardFormatter.Format(Array.Empty<string[]>()));
        Assert.Equal(string.Empty, ClipboardFormatter.Format(new[] { Array.Empty<string>() }));
        Assert.Equal("\r\n", ClipboardFormatter.Format(new[] { Array.Empty<string>(), Array.Empty<string>() }));
    }

    [Fact]
    public void Format_NullRowsOrRowEntries_Throw()
    {
        Assert.Equal(
            "rows",
            Assert.Throws<ArgumentNullException>(() => ClipboardFormatter.Format(null!)).ParamName);
        Assert.Equal(
            "rows",
            Assert.Throws<ArgumentNullException>(
                () => ClipboardFormatter.Format(new IEnumerable<string?>[] { null! })).ParamName);
    }

    [Fact]
    public void FormatRow_FormatsSingleRowWithoutLineSeparator()
    {
        Assert.Equal("a\t\"b\tc\"\td", ClipboardFormatter.FormatRow(new[] { "a", "b\tc", "d" }));
        Assert.Equal(string.Empty, ClipboardFormatter.FormatRow(Array.Empty<string?>()));
        Assert.Equal(
            "fields",
            Assert.Throws<ArgumentNullException>(() => ClipboardFormatter.FormatRow(null!)).ParamName);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("simple", "simple")]
    [InlineData("with space", "with space")]
    [InlineData("  padded  ", "  padded  ")]
    [InlineData("tab\there", "\"tab\there\"")]
    [InlineData("line\nfeed", "\"line\nfeed\"")]
    [InlineData("carriage\rreturn", "\"carriage\rreturn\"")]
    [InlineData("say \"hi\"", "\"say \"\"hi\"\"\"")]
    [InlineData("\"", "\"\"\"\"")]
    public void FormatField_EscapesOnlyWhenRequired(string? value, string expected)
    {
        Assert.Equal(expected, ClipboardFormatter.FormatField(value));
    }

    [Fact]
    public void Constants_ExposeTsvDelimiterAndLineSeparator()
    {
        Assert.Equal('\t', ClipboardFormatter.Delimiter);
        Assert.Equal("\r\n", ClipboardFormatter.LineSeparator);
    }
}
