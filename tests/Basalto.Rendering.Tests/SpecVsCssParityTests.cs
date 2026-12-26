using System.Text.Json;
using Basalto.Rendering;
using Xunit;

namespace Basalto.Rendering.Tests;

public sealed class SpecVsCssParityTests
{
    private static readonly string CssPath =
        Path.Combine(RepoRoot, "src", "Basalto.Blazor", "wwwroot", "basalto.css");

    private static readonly string RazorCssPath =
        Path.Combine(RepoRoot, "src", "Basalto.Razor", "wwwroot", "basalto.css");

    private static readonly JsonDocumentOptions JsonOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static string RepoRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void BlazorAndRazorCss_AreIdentical()
    {
        var blazorCss = File.ReadAllText(CssPath).Replace("\r\n", "\n", StringComparison.Ordinal);
        var razorCss = File.ReadAllText(RazorCssPath).Replace("\r\n", "\n", StringComparison.Ordinal);

        Assert.Equal(blazorCss, razorCss);
    }

    [Fact]
    public void EveryVisualSpecRadius_MatchesCssVariable()
    {
        var css = File.ReadAllText(CssPath);

        foreach (var (name, spec) in VisualSpecs.All)
        {
            if (spec.Radius is not { IsReference: true } radiusRef)
            {
                continue;
            }

            var tokenPath = radiusRef.Reference;
            if (string.IsNullOrEmpty(tokenPath) || !tokenPath.StartsWith("radius.", StringComparison.Ordinal))
            {
                continue;
            }

            var cssVar = $"--bsl-{tokenPath.Replace('.', '-')}";
            Assert.True(css.Contains(cssVar),
                $"CSS variable '{cssVar}' for radius token '{tokenPath}' not found in basalto.css.");
        }
    }
}
