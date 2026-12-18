using System.Text.Json;
using System.Xml.Linq;
using Basalto.Templates;

namespace Basalto.Templates.Tests;

public sealed class TemplatePackTests
{
    [Fact]
    public void Catalog_ShortNamesAreUnique()
    {
        string[] shortNames = TemplateCatalog.All.Select(template => template.ShortName).ToArray();

        Assert.Equal(shortNames.Length, shortNames.Distinct(StringComparer.Ordinal).Count());
        Assert.Contains("basalto-blazor", shortNames);
        Assert.Contains("basalto-razor", shortNames);
        Assert.Contains("basalto-wpf", shortNames);
    }

    [Fact]
    public void Catalog_TemplateDirectoriesExist()
    {
        string templatesRoot = Path.Combine(FindRepositoryRoot(), "src", "Basalto.Templates", "templates");

        foreach (TemplateDescriptor descriptor in TemplateCatalog.All)
        {
            Assert.Equal(descriptor.TemplateDirectory, descriptor.ShortName);
            string directory = Path.Combine(templatesRoot, descriptor.TemplateDirectory);
            Assert.True(Directory.Exists(directory), $"Missing template directory '{directory}'.");
        }
    }

    [Fact]
    public void PackageProject_DeclaresTemplatePackMetadata()
    {
        string projectPath = Path.Combine(
            FindRepositoryRoot(),
            "src",
            "Basalto.Templates",
            "Basalto.Templates.csproj");
        XDocument project = XDocument.Load(projectPath);
        string text = project.ToString();

        Assert.Contains("<PackageType>Template</PackageType>", text, StringComparison.Ordinal);
        Assert.Equal("Basalto.Templates", ValueOf(project, "PackageId"));
        Assert.Equal("true", ValueOf(project, "IsPackable"));
        Assert.Equal("content", ValueOf(project, "ContentTargetFolders"));
        Assert.Equal("false", ValueOf(project, "IncludeBuildOutput"));
        Assert.Contains("templates\\**\\*", text, StringComparison.Ordinal);
    }

    [Fact]
    public void AllTemplates_HaveValidManifestPrimaryOutputAndPackageReference()
    {
        string root = FindRepositoryRoot();
        string templatesRoot = Path.Combine(root, "src", "Basalto.Templates", "templates");
        string repositoryVersion = ValueOf(XDocument.Load(Path.Combine(root, "Directory.Build.props")), "Version");

        foreach (TemplateDescriptor descriptor in TemplateCatalog.All)
        {
            string directory = Path.Combine(templatesRoot, descriptor.TemplateDirectory);
            string manifestPath = Path.Combine(directory, ".template.config", "template.json");
            Assert.True(File.Exists(manifestPath), $"Missing manifest '{manifestPath}'.");

            using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(manifestPath));
            JsonElement rootElement = manifest.RootElement;
            Assert.Equal(descriptor.ShortName, GetString(rootElement, "shortName"));
            Assert.Equal(descriptor.DisplayName, GetString(rootElement, "name"));
            Assert.False(string.IsNullOrWhiteSpace(GetString(rootElement, "identity")));

            string sourceName = GetString(rootElement, "sourceName");
            JsonElement primaryOutput = Assert.Single(rootElement.GetProperty("primaryOutputs").EnumerateArray());
            Assert.Equal($"{sourceName}.csproj", GetString(primaryOutput, "path"));

            string projectPath = Path.Combine(directory, $"{sourceName}.csproj");
            Assert.True(File.Exists(projectPath), $"Missing primary output '{projectPath}'.");

            string projectText = File.ReadAllText(projectPath);
            Assert.Contains(
                $"PackageReference Include=\"{descriptor.PackageId}\" Version=\"BASALTO_VERSION\"",
                projectText,
                StringComparison.Ordinal);

            JsonElement versionSymbol = rootElement.GetProperty("symbols").GetProperty("basaltoVersion");
            Assert.Equal("BASALTO_VERSION", GetString(versionSymbol, "replaces"));
            Assert.Equal(repositoryVersion, GetString(versionSymbol, "defaultValue"));

            string[] files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
            string[] versionTokens = files
                .Where(path => !string.Equals(path, manifestPath, StringComparison.OrdinalIgnoreCase))
                .Where(path => File.ReadAllText(path).Contains("BASALTO_VERSION", StringComparison.Ordinal))
                .ToArray();
            Assert.Equal([projectPath], versionTokens);
            Assert.DoesNotContain(
                files,
                path => path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
                    path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase));
        }
    }

    private static string GetString(JsonElement element, string propertyName)
    {
        Assert.True(element.TryGetProperty(propertyName, out JsonElement property), $"Missing '{propertyName}'.");
        Assert.Equal(JsonValueKind.String, property.ValueKind);
        return property.GetString()!;
    }

    private static string ValueOf(XDocument document, string propertyName) =>
        Assert.Single(document.Descendants(propertyName)).Value;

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

        throw new InvalidOperationException("Could not locate the repository root from the test output directory.");
    }
}
