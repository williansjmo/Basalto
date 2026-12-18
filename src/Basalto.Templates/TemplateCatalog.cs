namespace Basalto.Templates;

/// <summary>
/// Describes a project template shipped in the <c>Basalto.Templates</c> package.
/// </summary>
/// <param name="ShortName">The <c>dotnet new</c> short name.</param>
/// <param name="DisplayName">The human-readable template name.</param>
/// <param name="PackageId">The Basalto package referenced by generated projects.</param>
/// <param name="TemplateDirectory">The template folder inside the package content.</param>
public sealed record TemplateDescriptor(
    string ShortName,
    string DisplayName,
    string PackageId,
    string TemplateDirectory);

/// <summary>
/// Lists the project templates shipped by Basalto.
/// </summary>
public static class TemplateCatalog
{
    /// <summary>
    /// Gets every template included in the package.
    /// </summary>
    public static IReadOnlyList<TemplateDescriptor> All { get; } =
    [
        new("basalto-blazor", "Basalto Blazor Web App", "Basalto.Blazor", "basalto-blazor"),
        new("basalto-razor", "Basalto Razor Pages App", "Basalto.Razor", "basalto-razor"),
        new("basalto-wpf", "Basalto WPF App", "Basalto.Wpf", "basalto-wpf"),
    ];
}
