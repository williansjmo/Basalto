using System.Text.Json;
using Basalto.Core.Theming;

namespace Basalto.ThemeCompiler;

/// <summary>A single flattened token value.</summary>
internal readonly record struct TokenValue(string RawText, double? Number, string? Text)
{
    public bool IsNumber => Number.HasValue;

    public bool IsString => Text is not null;
}

/// <summary>An ordered token entry.</summary>
internal sealed record TokenEntry(string Path, TokenValue Value);

/// <summary>A semantic theme file (light, dark or high contrast).</summary>
internal sealed record SemanticThemeSource(string Name, ThemeVariant Variant, IReadOnlyList<TokenEntry> Entries);

/// <summary>A contrast audit rule declared in <c>themes/audit.json</c>.</summary>
internal sealed record AuditRule(string Foreground, string Background, double Minimum);

/// <summary>All theme inputs loaded from <c>themes/*.json</c>.</summary>
internal sealed class ThemeSource
{
    private ThemeSource(
        IReadOnlyList<TokenEntry> primitives,
        IReadOnlyList<SemanticThemeSource> semantics,
        IReadOnlyList<TokenEntry> components,
        IReadOnlyList<AuditRule> auditRules)
    {
        Primitives = primitives;
        Semantics = semantics;
        Components = components;
        AuditRules = auditRules;
    }

    public IReadOnlyList<TokenEntry> Primitives { get; }

    public IReadOnlyList<SemanticThemeSource> Semantics { get; }

    public IReadOnlyList<TokenEntry> Components { get; }

    public IReadOnlyList<AuditRule> AuditRules { get; }

    public static ThemeSource Load(string themesDirectory)
    {
        var primitives = Flatten(ReadDocument(Path.Combine(themesDirectory, "primitives.json")));
        var components = Flatten(ReadDocument(Path.Combine(themesDirectory, "components.json")));

        var semantics = new List<SemanticThemeSource>
        {
            new("light", ThemeVariant.Light, Flatten(ReadDocument(Path.Combine(themesDirectory, "semantic.light.json")))),
            new("dark", ThemeVariant.Dark, Flatten(ReadDocument(Path.Combine(themesDirectory, "semantic.dark.json")))),
            new("high-contrast", ThemeVariant.HighContrast, Flatten(ReadDocument(Path.Combine(themesDirectory, "semantic.highcontrast.json")))),
        };

        var auditRules = ReadAuditRules(Path.Combine(themesDirectory, "audit.json"));
        return new ThemeSource(primitives, semantics, components, auditRules);
    }

    public static JsonDocument ReadDocument(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Required theme file not found: {path}", path);
        }

        return JsonDocument.Parse(
            File.ReadAllText(path),
            new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
            });
    }

    private static List<TokenEntry> Flatten(JsonDocument document)
    {
        using (document)
        {
            var entries = new List<TokenEntry>();
            FlattenElement(document.RootElement, string.Empty, entries);
            return entries;
        }
    }

    private static void FlattenElement(JsonElement element, string prefix, List<TokenEntry> entries)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var path = prefix.Length == 0 ? property.Name : prefix + "." + property.Name;
                    FlattenElement(property.Value, path, entries);
                }

                break;

            case JsonValueKind.String:
                entries.Add(new TokenEntry(prefix, new TokenValue(element.GetString()!, null, element.GetString())));
                break;

            case JsonValueKind.Number:
                entries.Add(new TokenEntry(prefix, new TokenValue(element.GetRawText(), element.GetDouble(), null)));
                break;

            default:
                throw new InvalidDataException(
                    $"Token '{prefix}' has unsupported JSON kind '{element.ValueKind}'. Only strings, numbers and objects are allowed.");
        }
    }

    private static List<AuditRule> ReadAuditRules(string path)
    {
        using var document = ReadDocument(path);
        var rules = new List<AuditRule>();
        foreach (var pair in document.RootElement.GetProperty("pairs").EnumerateArray())
        {
            var foreground = pair.GetProperty("foreground").GetString()!;
            var background = pair.GetProperty("background").GetString()!;
            var category = pair.GetProperty("minimum").GetString()!;
            rules.Add(new AuditRule(foreground, background, Contrast.MinimumFor(category)));
        }

        return rules;
    }
}

/// <summary>Resolves <c>{path}</c> references and detects missing or cyclic references.</summary>
internal sealed class TokenResolver
{
    private readonly Dictionary<string, TokenValue> _primitives;
    private readonly Dictionary<string, TokenValue> _semantics;

    public TokenResolver(IReadOnlyList<TokenEntry> primitives, IReadOnlyList<TokenEntry> semantics)
    {
        _primitives = primitives.ToDictionary(entry => entry.Path, entry => entry.Value, StringComparer.Ordinal);
        _semantics = semantics.ToDictionary(entry => entry.Path, entry => entry.Value, StringComparer.Ordinal);
    }

    public bool IsPrimitive(string path) => _primitives.ContainsKey(path);

    public bool IsSemantic(string path) => _semantics.ContainsKey(path);

    public TokenValue GetPrimitive(string path)
    {
        if (!_primitives.TryGetValue(path, out var value))
        {
            throw new InvalidDataException($"Unknown primitive token '{path}'.");
        }

        return value;
    }

    public BasaltoColor ResolveColor(string path)
    {
        var stack = new HashSet<string>(StringComparer.Ordinal);
        return ResolveColorCore(path, stack);
    }

    /// <summary>
    /// Resolves a semantic color to its CSS value: references become <c>var(--bsl-...)</c>
    /// so overrides of primitive or semantic custom properties cascade, literals are canonicalized.
    /// </summary>
    public string ResolveCssValue(TokenEntry entry)
    {
        if (entry.Value.Text is { } text && TokenPaths.TryGetReference(text, out var reference))
        {
            _ = ResolveColorCore(entry.Path, new HashSet<string>(StringComparer.Ordinal));
            return TokenPaths.CssVarRef(reference);
        }

        return ResolveColorCore(entry.Path, new HashSet<string>(StringComparer.Ordinal)).ToCssHex();
    }

    private BasaltoColor ResolveColorCore(string path, HashSet<string> stack)
    {
        if (!stack.Add(path))
        {
            throw new InvalidDataException($"Cyclic token reference detected at '{path}'.");
        }

        TokenValue value;
        if (_semantics.TryGetValue(path, out var semanticValue))
        {
            value = semanticValue;
        }
        else if (_primitives.TryGetValue(path, out var primitiveValue))
        {
            value = primitiveValue;
        }
        else
        {
            throw new InvalidDataException($"Unknown color token '{path}'.");
        }

        if (!value.IsString)
        {
            throw new InvalidDataException($"Token '{path}' must be a color string but is a number.");
        }

        var text = value.Text!;
        if (TokenPaths.TryGetReference(text, out var reference))
        {
            try
            {
                return ResolveColorCore(reference, stack);
            }
            finally
            {
                stack.Remove(path);
            }
        }

        try
        {
            return BasaltoColor.FromHex(text);
        }
        catch (FormatException ex)
        {
            throw new InvalidDataException($"Token '{path}' has invalid color value '{text}': {ex.Message}", ex);
        }
    }
}
