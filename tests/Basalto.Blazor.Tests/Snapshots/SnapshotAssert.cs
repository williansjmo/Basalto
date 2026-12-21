using System.Text.RegularExpressions;

namespace Basalto.Blazor.Tests.Snapshots;

internal static class SnapshotAssert
{
    private static readonly Regex ElementReferencePattern = new("blazor:elementReference=\"[^\"]*\"", RegexOptions.Compiled);

    internal static void Matches(string snapshotFileName, string actualMarkup)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Snapshots", snapshotFileName);
        Assert.True(File.Exists(path), $"Missing snapshot file '{path}'.");

        string expected = Normalize(File.ReadAllText(path));
        string actual = Normalize(actualMarkup);
        Assert.Equal(expected, actual);
    }

    private static string Normalize(string markup) => ElementReferencePattern
        .Replace(markup, "blazor:elementReference=\"\"")
        .Replace("\r\n", "\n", StringComparison.Ordinal)
        .Replace('\r', '\n')
        .Trim();
}
