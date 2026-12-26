using System.Text.Json;
using Basalto.Core.Theming;
using Basalto.Rendering;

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
        IReadOnlyList<AuditRule> auditRules,
        IReadOnlyList<VisualSpec> visualSpecs,
        IReadOnlySet<string> validTokenPaths)
    {
        Primitives = primitives;
        Semantics = semantics;
        Components = components;
        AuditRules = auditRules;
        VisualSpecs = visualSpecs;
        ValidTokenPaths = validTokenPaths;
    }

    public IReadOnlyList<TokenEntry> Primitives { get; }

    public IReadOnlyList<SemanticThemeSource> Semantics { get; }

    public IReadOnlyList<TokenEntry> Components { get; }

    public IReadOnlyList<AuditRule> AuditRules { get; }

    /// <summary>Gets the parsed visual component specifications from <c>themes/visual/components/*.json</c>.</summary>
    public IReadOnlyList<VisualSpec> VisualSpecs { get; }

    /// <summary>Gets every token path that visual spec references may resolve against.</summary>
    public IReadOnlySet<string> ValidTokenPaths { get; }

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

        var validTokenPaths = BuildValidTokenPaths(primitives, semantics, components);
        s_validatedPaths = validTokenPaths;
        var visualSpecs = LoadVisualSpecs(Path.Combine(themesDirectory, "visual", "components"), validTokenPaths);

        return new ThemeSource(primitives, semantics, components, auditRules, visualSpecs, validTokenPaths);
    }

    private static IReadOnlySet<string> BuildValidTokenPaths(
        IReadOnlyList<TokenEntry> primitives,
        IReadOnlyList<SemanticThemeSource> semantics,
        IReadOnlyList<TokenEntry> components)
    {
        var paths = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in primitives)
        {
            paths.Add(entry.Path);
        }

        foreach (var theme in semantics)
        {
            foreach (var entry in theme.Entries)
            {
                if (entry.Path.StartsWith("color.", StringComparison.Ordinal))
                {
                    paths.Add(entry.Path);
                }
            }
        }

        foreach (var entry in components)
        {
            paths.Add(entry.Path);
        }

        return paths;
    }

    private static IReadOnlyList<VisualSpec> LoadVisualSpecs(string directory, IReadOnlySet<string> validTokenPaths)
    {
        if (!Directory.Exists(directory))
        {
            return Array.Empty<VisualSpec>();
        }

        var specs = new List<VisualSpec>();
        foreach (var file in Directory.GetFiles(directory, "*.json", SearchOption.TopDirectoryOnly).OrderBy(static p => p, StringComparer.Ordinal))
        {
            using var document = ReadDocument(file);
            specs.Add(ParseVisualSpec(document.RootElement, validTokenPaths));
        }

        return specs;
    }

    private static VisualSpec ParseVisualSpec(JsonElement root, IReadOnlySet<string> validTokenPaths)
    {
        var name = GetRequiredString(root, "name");
        var spec = new VisualSpec { Name = name };

        if (root.TryGetProperty("radius", out var radiusEl))
        {
            spec.Radius = ParseToken(radiusEl, name);
        }

        if (root.TryGetProperty("borderWidth", out var borderWidthEl))
        {
            spec.BorderWidth = ParseNumber(borderWidthEl, name);
        }

        if (root.TryGetProperty("borderToken", out var borderTokenEl))
        {
            spec.BorderToken = ParseToken(borderTokenEl, name);
        }

        if (root.TryGetProperty("focusRing", out var focusRingEl))
        {
            spec.FocusRing = ParseFocusRing(focusRingEl, name);
        }

        if (root.TryGetProperty("parts", out var partsEl))
        {
            spec.Parts = ParseParts(partsEl, name);
        }

        if (root.TryGetProperty("icon", out var iconEl))
        {
            spec.Icon = ParseIconPart(iconEl, name);
        }

        if (root.TryGetProperty("states", out var statesEl))
        {
            spec.States = ParseStates(statesEl, name);
        }

        if (root.TryGetProperty("variants", out var variantsEl))
        {
            spec.Variants = ParseVariants(variantsEl, name);
        }

        if (root.TryGetProperty("motion", out var motionEl))
        {
            spec.Motion = ParseMotion(motionEl, name);
        }

        if (root.TryGetProperty("sizes", out var sizesEl))
        {
            spec.Sizes = ParseSizes(sizesEl, name);
        }

        return spec;
    }

    private static IReadOnlyDictionary<string, SizeSpec> ParseSizes(JsonElement sizes, string specName)
    {
        var result = new Dictionary<string, SizeSpec>(StringComparer.Ordinal);
        foreach (var size in new[] { "sm", "md", "lg" })
        {
            if (sizes.TryGetProperty(size, out var sizeEl))
            {
                result[size] = ParseSize(sizeEl, specName);
            }
        }

        return result;
    }

    private static SizeSpec ParseSize(JsonElement size, string specName)
    {
        var result = new SizeSpec();
        if (size.TryGetProperty("height", out var h)) result.Height = ParseNumber(h, specName);
        if (size.TryGetProperty("minHeight", out var mh)) result.MinHeight = ParseNumber(mh, specName);
        if (size.TryGetProperty("paddingInline", out var pi)) result.PaddingInline = ParseNumber(pi, specName);
        if (size.TryGetProperty("paddingBlock", out var pb)) result.PaddingBlock = ParseNumber(pb, specName);
        if (size.TryGetProperty("fontSize", out var fs)) result.FontSize = ParseToken(fs, specName);
        if (size.TryGetProperty("fontWeight", out var fw)) result.FontWeight = ParseNumber(fw, specName);
        if (size.TryGetProperty("lineHeight", out var lh)) result.LineHeight = ParseToken(lh, specName);
        if (size.TryGetProperty("iconSize", out var isz)) result.IconSize = ParseNumber(isz, specName);
        if (size.TryGetProperty("gap", out var gap)) result.Gap = ParseNumber(gap, specName);
        if (size.TryGetProperty("trackHeight", out var th)) result.TrackHeight = ParseNumber(th, specName);
        if (size.TryGetProperty("trackWidth", out var tw)) result.TrackWidth = ParseNumber(tw, specName);
        if (size.TryGetProperty("thumbSize", out var ts)) result.ThumbSize = ParseNumber(ts, specName);
        return result;
    }

    private static FocusRingSpec ParseFocusRing(JsonElement focusRing, string specName)
    {
        var result = new FocusRingSpec();
        if (focusRing.TryGetProperty("width", out var w)) result.Width = ParseToken(w, specName);
        if (focusRing.TryGetProperty("offset", out var o)) result.Offset = ParseToken(o, specName);
        if (focusRing.TryGetProperty("token", out var t)) result.Token = ParseToken(t, specName);
        return result;
    }

    private static PartsSpec ParseParts(JsonElement parts, string specName)
    {
        var result = new PartsSpec();
        if (parts.TryGetProperty("label", out var label)) result.Label = ParseTextPart(label, specName);
        if (parts.TryGetProperty("field", out var field)) result.Field = ParseFieldPart(field, specName);
        if (parts.TryGetProperty("icon", out var icon)) result.Icon = ParseIconPart(icon, specName);
        if (parts.TryGetProperty("helper", out var helper)) result.Helper = ParseTextPart(helper, specName);
        if (parts.TryGetProperty("error", out var error)) result.Error = ParseTextPart(error, specName);
        if (parts.TryGetProperty("counter", out var counter)) result.Counter = ParseTextPart(counter, specName);
        return result;
    }

    private static TextPart ParseTextPart(JsonElement part, string specName)
    {
        var result = new TextPart();
        if (part.TryGetProperty("fontSize", out var fs)) result.FontSize = ParseToken(fs, specName);
        if (part.TryGetProperty("fontWeight", out var fw)) result.FontWeight = ParseNumber(fw, specName);
        if (part.TryGetProperty("lineHeight", out var lh)) result.LineHeight = ParseToken(lh, specName);
        if (part.TryGetProperty("color", out var c)) result.Color = ParseToken(c, specName);
        if (part.TryGetProperty("opacity", out var op)) result.Opacity = ParseNumber(op, specName);
        return result;
    }

    private static FieldPart ParseFieldPart(JsonElement field, string specName)
    {
        var result = new FieldPart();
        if (field.TryGetProperty("surface", out var s)) result.Surface = ParseToken(s, specName);
        if (field.TryGetProperty("border", out var b)) result.Border = ParseToken(b, specName);
        if (field.TryGetProperty("borderWidth", out var bw)) result.BorderWidth = ParseNumber(bw, specName);
        if (field.TryGetProperty("radius", out var r)) result.Radius = ParseToken(r, specName);
        if (field.TryGetProperty("paddingInline", out var pi)) result.PaddingInline = ParseNumber(pi, specName);
        if (field.TryGetProperty("paddingBlock", out var pb)) result.PaddingBlock = ParseNumber(pb, specName);
        return result;
    }

    private static IconPart ParseIconPart(JsonElement icon, string specName)
    {
        var result = new IconPart { Size = 16, Stroke = 2 };
        if (icon.TryGetProperty("name", out var nameEl))
        {
            result.Name = nameEl.ValueKind == JsonValueKind.Null ? null : nameEl.GetString();
        }

        if (icon.TryGetProperty("size", out var sz)) result.Size = ParseNumber(sz, specName) ?? 16;
        if (icon.TryGetProperty("stroke", out var st)) result.Stroke = ParseNumber(st, specName) ?? 2;
        if (icon.TryGetProperty("color", out var c)) result.Color = ParseToken(c, specName);
        if (icon.TryGetProperty("opacity", out var op)) result.Opacity = ParseNumber(op, specName);
        return result;
    }

    private static IReadOnlyDictionary<VisualState, StateSpec> ParseStates(JsonElement states, string specName)
    {
        var result = new Dictionary<VisualState, StateSpec>(11);
        foreach (var property in states.EnumerateObject())
        {
            var state = ParseState(property.Name, specName);
            result[state] = ParseStateSpec(property.Value, specName);
        }

        return result;
    }

    private static VisualState ParseState(string state, string specName)
    {
        return state switch
        {
            "default" => VisualState.Default,
            "hover" => VisualState.Hover,
            "pressed" => VisualState.Pressed,
            "focusVisible" => VisualState.FocusVisible,
            "disabled" => VisualState.Disabled,
            "readOnly" => VisualState.ReadOnly,
            "error" => VisualState.Error,
            "checked" => VisualState.Checked,
            "indeterminate" => VisualState.Indeterminate,
            "selected" => VisualState.Selected,
            "loading" => VisualState.Loading,
            _ => throw new InvalidDataException($"Unknown visual state '{state}' in visual spec '{specName}'.")
        };
    }

    private static StateSpec ParseStateSpec(JsonElement state, string specName)
    {
        var result = new StateSpec();
        if (state.TryGetProperty("surface", out var s)) result.Surface = ParseToken(s, specName);
        if (state.TryGetProperty("border", out var b)) result.Border = ParseToken(b, specName);
        if (state.TryGetProperty("borderWidth", out var bw)) result.BorderWidth = ParseNumber(bw, specName);
        if (state.TryGetProperty("radius", out var r)) result.Radius = ParseToken(r, specName);
        if (state.TryGetProperty("label", out var l)) result.Label = ParseToken(l, specName);
        if (state.TryGetProperty("stateLayer", out var sl)) result.StateLayer = ParseStateLayer(sl, specName);
        if (state.TryGetProperty("stateContent", out var sc)) result.StateContent = ParseToken(sc, specName);
        if (state.TryGetProperty("shadow", out var sh)) result.Shadow = ParseToken(sh, specName);
        if (state.TryGetProperty("opacity", out var op)) result.Opacity = ParseNumber(op, specName);
        return result;
    }

    private static VisualStateLayer ParseStateLayer(JsonElement layer, string specName)
    {
        if (layer.ValueKind != JsonValueKind.String)
        {
            throw new InvalidDataException($"stateLayer in visual spec '{specName}' must be a string.");
        }

        return layer.GetString()! switch
        {
            "none" => VisualStateLayer.None,
            "hover" => VisualStateLayer.Hover,
            "pressed" => VisualStateLayer.Pressed,
            "focus" => VisualStateLayer.Focus,
            "dragged" => VisualStateLayer.Dragged,
            "disabledContainer" => VisualStateLayer.DisabledContainer,
            var other => throw new InvalidDataException($"Unknown stateLayer '{other}' in visual spec '{specName}'.")
        };
    }

    private static IReadOnlyDictionary<string, VariantSpec> ParseVariants(JsonElement variants, string specName)
    {
        var result = new Dictionary<string, VariantSpec>(StringComparer.Ordinal);
        foreach (var property in variants.EnumerateObject())
        {
            var variant = new VariantSpec();
            if (property.Value.TryGetProperty("states", out var statesEl))
            {
                variant.States = ParseStates(statesEl, specName);
            }

            result[property.Name] = variant;
        }

        return result;
    }

    private static MotionSpec ParseMotion(JsonElement motion, string specName)
    {
        var result = new MotionSpec();
        if (motion.TryGetProperty("duration", out var d)) result.Duration = ParseToken(d, specName);
        if (motion.TryGetProperty("ease", out var e)) result.Ease = ParseToken(e, specName);
        return result;
    }

    private static TokenRef ParseToken(JsonElement element, string specName)
    {
        var token = element.ValueKind switch
        {
            JsonValueKind.String => new TokenRef(element.GetString()!),
            JsonValueKind.Number => TokenRef.FromNumber(element.GetDouble()),
            _ => throw new InvalidDataException($"Token value in visual spec '{specName}' must be a string or number.")
        };

        ValidateTokenReference(token, specName);
        return token;
    }

    private static double? ParseNumber(JsonElement element, string specName)
    {
        if (element.ValueKind == JsonValueKind.Number)
        {
            return element.GetDouble();
        }

        if (element.ValueKind == JsonValueKind.String)
        {
            var token = new TokenRef(element.GetString()!);
            ValidateTokenReference(token, specName);
            // A numeric field expressed as a token reference is kept as a reference; the resolver turns it
            // into a number at style-resolution time.
            return null;
        }

        return null;
    }

    private static void ValidateTokenReference(TokenRef token, string specName)
    {
        if (!token.IsReference)
        {
            return;
        }

        var reference = token.Reference!;
        // Validated against the full set of known paths at load time; the concrete resolver is per-theme.
        if (!s_validatedPaths.Contains(reference))
        {
            throw new InvalidDataException($"Unknown token reference '{{{reference}}}' in visual spec '{specName}'.");
        }
    }

    private static IReadOnlySet<string> s_validatedPaths = new HashSet<string>(StringComparer.Ordinal);

    private static string GetRequiredString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var prop) || prop.ValueKind != JsonValueKind.String)
        {
            throw new InvalidDataException($"Visual spec requires string property '{propertyName}'.");
        }

        return prop.GetString()!;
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
