using System.Text.Json;
using Basalto.Rendering;
using Xunit;

namespace Basalto.Rendering.Tests;

public sealed class SpecVsComponentsParityTests
{
    private static readonly JsonDocumentOptions JsonOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static string RepoRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void EveryVisualSpec_MatchesComponentMetrics_InComponentsJson()
    {
        using var document = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(RepoRoot, "themes", "components.json")),
            JsonOptions);

        var root = document.RootElement;

        foreach (var (componentName, spec) in VisualSpecs.All)
        {
            if (!root.TryGetProperty(componentName, out var componentEl))
            {
                continue;
            }

            // Compare radius when both define it.
            if (componentEl.TryGetProperty("radius", out var compRadiusEl)
                && compRadiusEl.ValueKind == JsonValueKind.String)
            {
                var compRadius = compRadiusEl.GetString()!;
                if (spec.Radius is TokenRef specRadius && specRadius.IsReference)
                {
                    var expected = "{" + specRadius.Reference + "}";
                    Assert.True(compRadius == expected,
                        $"Radius mismatch for '{componentName}': components.json={compRadius}, visual spec={expected}.");
                }
            }

            // Compare per-size height, paddingInline when both define them.
            if (componentEl.TryGetProperty("height", out var compHeightEl)
                && compHeightEl.ValueKind == JsonValueKind.Object)
            {
                foreach (var sizeEl in compHeightEl.EnumerateObject())
                {
                    var sizeKey = sizeEl.Name;
                    if (!spec.Sizes.TryGetValue(sizeKey, out var sizeSpec) || sizeSpec is null)
                    {
                        continue;
                    }

                    if (sizeEl.Value.ValueKind == JsonValueKind.Number
                        && sizeSpec.Height.HasValue)
                    {
                        var compHeight = sizeEl.Value.GetDouble();
                        var specHeight = sizeSpec.Height.Value;
                        Assert.True(Math.Abs(compHeight - specHeight) < 0.001,
                            $"Height mismatch for '{componentName}' size '{sizeKey}': {compHeight} vs {specHeight}.");
                    }

                    if (componentEl.TryGetProperty("paddingInline", out var compPaddingEl)
                        && compPaddingEl.ValueKind == JsonValueKind.Object
                        && compPaddingEl.TryGetProperty(sizeKey, out var compPaddingValueEl)
                        && compPaddingValueEl.ValueKind == JsonValueKind.Number
                        && sizeSpec.PaddingInline.HasValue)
                    {
                        var compPadding = compPaddingValueEl.GetDouble();
                        var specPadding = sizeSpec.PaddingInline.Value;
                        Assert.True(Math.Abs(compPadding - specPadding) < 0.001,
                            $"PaddingInline mismatch for '{componentName}' size '{sizeKey}': {compPadding} vs {specPadding}.");
                    }
                }
            }
        }
    }

    [Fact]
    public void EveryVisualSpecColorReference_ExistsInComponentsOrSemantics()
    {
        using var document = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(RepoRoot, "themes", "components.json")),
            JsonOptions);

        var root = document.RootElement;
        var componentTokenPaths = new HashSet<string?>(StringComparer.Ordinal);
        CollectTokenPaths(root, string.Empty, componentTokenPaths, includeAllLeaves: true);

        using var semanticDoc = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(RepoRoot, "themes", "semantic.light.json")),
            JsonOptions);
        CollectTokenPaths(semanticDoc.RootElement, string.Empty, componentTokenPaths, includeAllLeaves: true);

        using var primitivesDoc = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(RepoRoot, "themes", "primitives.json")),
            JsonOptions);
        CollectTokenPaths(primitivesDoc.RootElement, string.Empty, componentTokenPaths, includeAllLeaves: true);

        foreach (var (name, spec) in VisualSpecs.All)
        {
            foreach (var stateKvp in spec.States)
            {
                var state = stateKvp.Value;
                CheckTokenReference(state.Surface, name, componentTokenPaths);
                CheckTokenReference(state.Border, name, componentTokenPaths);
                CheckTokenReference(state.Label, name, componentTokenPaths);
                CheckTokenReference(state.StateContent, name, componentTokenPaths);
                CheckTokenReference(state.Shadow, name, componentTokenPaths);
            }

            if (spec.Radius is TokenRef radius) CheckTokenReference(radius, name, componentTokenPaths);
            if (spec.BorderToken is TokenRef borderToken) CheckTokenReference(borderToken, name, componentTokenPaths);

            foreach (var sizeKvp in spec.Sizes)
            {
                var size = sizeKvp.Value;
                if (size.FontSize is TokenRef fs) CheckTokenReference(fs, name, componentTokenPaths);
                if (size.LineHeight is TokenRef lh) CheckTokenReference(lh, name, componentTokenPaths);
            }

            if (spec.Parts.Field is { } field)
            {
                CheckTokenReference(field.Surface, name, componentTokenPaths);
                CheckTokenReference(field.Border, name, componentTokenPaths);
                CheckTokenReference(field.Radius, name, componentTokenPaths);
            }

            if (spec.Parts.Label is { } label) CheckTokenReference(label.Color, name, componentTokenPaths);
            if (spec.Parts.Helper is { } helper) CheckTokenReference(helper.Color, name, componentTokenPaths);
            if (spec.Parts.Error is { } error) CheckTokenReference(error.Color, name, componentTokenPaths);
            if (spec.Icon.Color is TokenRef iconColor) CheckTokenReference(iconColor, name, componentTokenPaths);

            if (spec.Motion.Duration is TokenRef duration && duration.IsReference)
            {
                Assert.Contains(duration.Reference, componentTokenPaths);
            }
            if (spec.Motion.Ease is TokenRef ease && ease.IsReference)
            {
                Assert.Contains(ease.Reference, componentTokenPaths);
            }
        }
    }

    private static void CollectTokenPaths(JsonElement element, string prefix, HashSet<string?> paths, bool includeAllLeaves = false)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var path = prefix.Length == 0 ? property.Name : prefix + "." + property.Name;
                    CollectTokenPaths(property.Value, path, paths, includeAllLeaves);
                }

                break;

            case JsonValueKind.String:
                var text = element.GetString()!;
                if (includeAllLeaves)
                {
                    paths.Add(prefix);
                }
                else if (text.Length > 2 && text[0] == '{' && text[^1] == '}')
                {
                    var reference = text[1..^1].Trim();
                    if (reference.Length > 0)
                    {
                        paths.Add(reference);
                    }
                }

                break;

            case JsonValueKind.Number:
                if (includeAllLeaves)
                {
                    paths.Add(prefix);
                }

                break;
        }
    }

    private static void CheckTokenReference(TokenRef? token, string componentName, HashSet<string?> knownPaths)
    {
        if (token is null || !token.Value.IsReference)
        {
            return;
        }

        var reference = token.Value.Reference!;
        Assert.Contains(reference, knownPaths);
    }
}
