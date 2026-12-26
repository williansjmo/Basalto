using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Basalto.Core.Tests.Theming;

public sealed class WpfAssetsTests
{
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";

    private static readonly string[] ThemeFiles = ["Light.xaml", "Dark.xaml", "HighContrast.xaml"];

    private static readonly Regex ResourceReference = new(
        @"\{(?:Dynamic|Static)Resource\s+(Basalto[A-Za-z0-9]+)\}",
        RegexOptions.CultureInvariant);

    [Theory]
    [InlineData("Light.xaml")]
    [InlineData("Dark.xaml")]
    [InlineData("HighContrast.xaml")]
    public void GeneratedWpfDictionary_DefinesSemanticComponentAndShapeTokens(string fileName)
    {
        XDocument document = XDocument.Load(GeneratedThemePath(fileName));
        XElement root = Assert.IsType<XElement>(document.Root);
        Assert.Equal("ResourceDictionary", root.Name.LocalName);

        List<XElement> elements = root.Elements().ToList();
        List<string> keys = elements
            .Select(element => (string?)element.Attribute(Xaml + "Key"))
            .Where(key => key is not null)
            .Select(key => key!)
            .ToList();
        Assert.Equal(keys.Count, keys.Distinct(StringComparer.Ordinal).Count());

        HashSet<string> keySet = keys.ToHashSet(StringComparer.Ordinal);
        Assert.Contains("BasaltoColorSurfaceBase", keySet);
        Assert.Contains("BasaltoBrushSurfaceBase", keySet);
        Assert.Contains("BasaltoBrushToggleswitchTrackOff", keySet);
        Assert.Contains("BasaltoBrushToggleswitchThumb", keySet);
        Assert.Contains("BasaltoFontSizeBody", keySet);
        Assert.Contains("BasaltoCornerRadiusMd", keySet);
        Assert.Contains("BasaltoButtonPaddingMd", keySet);

        XElement fontSize = FindByKey(elements, "BasaltoFontSizeBody");
        Assert.Equal("Double", fontSize.Name.LocalName);
        Assert.Equal(14d, double.Parse(fontSize.Value, CultureInfo.InvariantCulture));

        XElement thickness = FindByKey(elements, "BasaltoButtonPaddingMd");
        Assert.Equal("Thickness", thickness.Name.LocalName);
        Assert.Equal("16", (string?)thickness.Attribute("Left"));
        Assert.Equal("16", (string?)thickness.Attribute("Right"));
        Assert.Equal("0", (string?)thickness.Attribute("Top"));
        Assert.Equal("0", (string?)thickness.Attribute("Bottom"));

        XElement cornerRadius = FindByKey(elements, "BasaltoCornerRadiusMd");
        Assert.Equal("CornerRadius", cornerRadius.Name.LocalName);
        Assert.Equal(10d, double.Parse(cornerRadius.Value, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ControlsDictionary_UsesDynamicResourcesThatResolveInEveryTheme()
    {
        string controlsPath = Path.Combine(FindRepositoryRoot(), "src", "Basalto.Wpf", "Themes", "Controls.xaml");
        string text = File.ReadAllText(controlsPath);

        XDocument controls = XDocument.Parse(text);
        HashSet<string> localKeys = controls.Root!.Elements()
            .Select(element => (string?)element.Attribute(Xaml + "Key"))
            .Where(key => key is not null)
            .Select(key => key!)
            .ToHashSet(StringComparer.Ordinal);

        // StaticResource cannot see sibling merged dictionaries at load time (Light.xaml + Controls.xaml),
        // but it can resolve keys defined earlier in this same dictionary (inline button/tab/slider styles).
        string[] invalidStatic = Regex.Matches(text, @"\{StaticResource\s+(Basalto[A-Za-z0-9]+)\}")
            .Select(match => match.Groups[1].Value)
            .Where(key => !localKeys.Contains(key))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        Assert.True(invalidStatic.Length == 0, $"StaticResource theme references found: {string.Join(", ", invalidStatic)}");

        HashSet<string> references = controls
            .Descendants()
            .SelectMany(element => element.Attributes())
            .SelectMany(attribute => ResourceReference.Matches(attribute.Value).Select(match => match.Groups[1].Value))
            .Where(key => !localKeys.Contains(key))
            .ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(references);

        foreach (string themeFile in ThemeFiles)
        {
            XDocument theme = XDocument.Load(GeneratedThemePath(themeFile));
            HashSet<string> keys = theme.Root!.Elements()
                .Select(element => (string?)element.Attribute(Xaml + "Key"))
                .Where(key => key is not null)
                .Select(key => key!)
                .ToHashSet(StringComparer.Ordinal);

            string[] missing = references.Where(reference => !keys.Contains(reference)).Order(StringComparer.Ordinal).ToArray();
            Assert.True(missing.Length == 0, $"{themeFile} is missing: {string.Join(", ", missing)}");
        }
    }

    [Fact]
    public void ControlsDictionary_TriggersAlwaysSpecifyAValue()
    {
        XDocument controls = XDocument.Load(
            Path.Combine(FindRepositoryRoot(), "src", "Basalto.Wpf", "Themes", "Controls.xaml"));

        string[] missingValue = controls
            .Descendants()
            .Where(element => element.Name.LocalName == "Trigger" && element.Attribute("Value") is null)
            .Select(element => (string?)element.Attribute("Property") ?? "(no property)")
            .ToArray();

        Assert.True(missingValue.Length == 0, $"Triggers without Value: {string.Join(", ", missingValue)}");
    }

    private static XElement FindByKey(IEnumerable<XElement> elements, string key) =>
        Assert.Single(elements, element => string.Equals((string?)element.Attribute(Xaml + "Key"), key, StringComparison.Ordinal));

    private static string GeneratedThemePath(string fileName) =>
        Path.Combine(FindRepositoryRoot(), "src", "Basalto.Wpf", "Themes", "Generated", fileName);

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
