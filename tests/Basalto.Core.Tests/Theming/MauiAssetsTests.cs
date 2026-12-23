using System.Xml.Linq;

namespace Basalto.Core.Tests.Theming;

public sealed class MauiAssetsTests
{
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2009/xaml";

    [Theory]
    [InlineData("Light.xaml")]
    [InlineData("Dark.xaml")]
    [InlineData("HighContrast.xaml")]
    public void GeneratedMauiDictionary_DefinesPaletteAndSharedNumericTokens(string fileName)
    {
        string directory = Path.Combine(FindRepositoryRoot(), "src", "Basalto.Maui", "Resources", "Styles", "Generated");
        string path = Path.Combine(directory, fileName);
        Assert.True(File.Exists(path), $"Missing generated MAUI dictionary: {path}");

        XDocument document = XDocument.Load(path);
        XElement root = Assert.IsType<XElement>(document.Root);
        Assert.Equal("ResourceDictionary", root.Name.LocalName);
        string expectedClass = "Basalto.Maui.Resources.Styles.Generated." + Path.GetFileNameWithoutExtension(fileName);
        Assert.Equal(expectedClass, (string?)root.Attribute(Xaml + "Class"));

        HashSet<string> keys = root.Elements()
            .Select(element => (string?)element.Attribute(Xaml + "Key"))
            .Where(key => key is not null)
            .Select(key => key!)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Contains("BasaltoColorSurfaceBase", keys);
        Assert.Contains("BasaltoColorOnSurfacePrimary", keys);
        Assert.Contains("BasaltoColorAccentDefault", keys);
        Assert.Contains("BasaltoColorOnAccent", keys);
        Assert.Contains("BasaltoColorDataSeries8", keys);
        Assert.Contains("BasaltoRadiusMd", keys);
        Assert.Contains("BasaltoButtonHeightMd", keys);
        Assert.Contains("BasaltoGridRowHeight", keys);
        Assert.Contains("BasaltoChartStrokeWidth", keys);

        XElement surfaceBase = Assert.Single(root.Elements(), element =>
            string.Equals((string?)element.Attribute(Xaml + "Key"), "BasaltoColorSurfaceBase", StringComparison.Ordinal));
        Assert.Equal("Color", surfaceBase.Name.LocalName);
        Assert.Matches("^#[0-9A-Fa-f]{6}$", surfaceBase.Value);

        XElement radius = Assert.Single(root.Elements(), element =>
            string.Equals((string?)element.Attribute(Xaml + "Key"), "BasaltoRadiusMd", StringComparison.Ordinal));
        Assert.Equal("Double", radius.Name.LocalName);
        Assert.True(double.TryParse(radius.Value, System.Globalization.CultureInfo.InvariantCulture, out double parsed));
        Assert.Equal(10, parsed);

        string codeBehindPath = path + ".cs";
        Assert.True(File.Exists(codeBehindPath), $"Missing generated MAUI code-behind: {codeBehindPath}");
        string codeBehind = File.ReadAllText(codeBehindPath);
        string className = Path.GetFileNameWithoutExtension(fileName);
        Assert.Contains($"public partial class {className}", codeBehind, StringComparison.Ordinal);
        Assert.Contains("InitializeComponent();", codeBehind, StringComparison.Ordinal);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Basalto.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate the repository root (Basalto.slnx).");
    }
}
