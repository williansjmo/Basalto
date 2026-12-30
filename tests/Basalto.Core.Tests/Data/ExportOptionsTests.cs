using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class ExportOptionsTests
{
    [Fact]
    public void Create_WithAllRequiredProperties_SetsProperties()
    {
        var options = new ExportOptions
        {
            Format = ExportFormat.Csv,
            Range = ExportRange.AllPages,
            ColumnKeys = ["id", "name", "email"],
            FileName = "reporte.csv",
            IncludeHeader = true,
            IncludeTotals = false,
        };

        Assert.Equal(ExportFormat.Csv, options.Format);
        Assert.Equal(ExportRange.AllPages, options.Range);
        Assert.Equal(["id", "name", "email"], options.ColumnKeys);
        Assert.Equal("reporte.csv", options.FileName);
        Assert.True(options.IncludeHeader);
        Assert.False(options.IncludeTotals);
    }

    [Theory]
    [InlineData(ExportFormat.Csv)]
    [InlineData(ExportFormat.Tsv)]
    [InlineData(ExportFormat.Xlsx)]
    [InlineData(ExportFormat.Pdf)]
    public void AllFormats_AreDefined(ExportFormat format)
    {
        Assert.True(Enum.IsDefined(typeof(ExportFormat), format));
    }

    [Theory]
    [InlineData(ExportRange.CurrentPage)]
    [InlineData(ExportRange.AllPages)]
    [InlineData(ExportRange.SelectedRows)]
    [InlineData(ExportRange.Filtered)]
    public void AllRanges_AreDefined(ExportRange range)
    {
        Assert.True(Enum.IsDefined(typeof(ExportRange), range));
    }

    [Fact]
    public void ExportResult_CreatesWithContent()
    {
        var result = new ExportResult
        {
            Content = [0x42, 0x4F, 0x47],
            FileName = "test.csv",
            ContentType = "text/csv",
            RowCount = 5,
        };

        Assert.Equal([0x42, 0x4F, 0x47], result.Content);
        Assert.Equal("test.csv", result.FileName);
        Assert.Equal("text/csv", result.ContentType);
        Assert.Equal(5, result.RowCount);
    }
}
