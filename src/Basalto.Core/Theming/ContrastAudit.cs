namespace Basalto.Core.Theming;

/// <summary>WCAG requirement category for an audited color pair.</summary>
public enum ContrastRequirement
{
    /// <summary>Normal-size text (minimum 4.5:1).</summary>
    Text,

    /// <summary>Large text (minimum 3:1).</summary>
    LargeText,

    /// <summary>User-interface components and graphical objects (minimum 3:1).</summary>
    NonText,
}

/// <summary>A failed contrast check.</summary>
/// <param name="ThemeName">Theme that failed.</param>
/// <param name="Foreground">Foreground token role.</param>
/// <param name="Background">Background token role.</param>
/// <param name="Requirement">Requirement category.</param>
/// <param name="Ratio">Measured contrast ratio.</param>
/// <param name="Required">Minimum required ratio.</param>
public sealed record ContrastViolation(
    string ThemeName,
    string Foreground,
    string Background,
    ContrastRequirement Requirement,
    double Ratio,
    double Required);

/// <summary>
/// Audits semantic color pairs of a theme against WCAG 2.x AA minima.
/// Disabled content roles are intentionally excluded because WCAG 1.4.3/1.4.11 exempt inactive components.
/// </summary>
public static class ContrastAudit
{
    private sealed record Rule(
        string Foreground,
        string Background,
        ContrastRequirement Requirement,
        Func<SemanticPalette, BasaltoColor> SelectForeground,
        Func<SemanticPalette, BasaltoColor> SelectBackground);

    private static readonly (string Name, Func<SemanticPalette, BasaltoColor> Select)[] SurfaceForegrounds =
    [
        ("color.surface.base", palette => palette.SurfaceBase),
        ("color.surface.raised", palette => palette.SurfaceRaised),
        ("color.surface.sunken", palette => palette.SurfaceSunken),
    ];

    private static readonly (string Name, Func<SemanticPalette, BasaltoColor> Select)[] AccentFills =
    [
        ("color.accent.default", palette => palette.AccentDefault),
        ("color.accent.hover", palette => palette.AccentHover),
        ("color.accent.pressed", palette => palette.AccentPressed),
    ];

    private static readonly Rule[] Rules = BuildRules();

    /// <summary>Gets the minimum ratio for a requirement category.</summary>
    /// <param name="requirement">Requirement category.</param>
    /// <returns>The minimum contrast ratio.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for an undefined category.</exception>
    public static double MinimumFor(ContrastRequirement requirement) => requirement switch
    {
        ContrastRequirement.Text => Contrast.TextMinimum,
        ContrastRequirement.LargeText => Contrast.LargeTextMinimum,
        ContrastRequirement.NonText => Contrast.NonTextMinimum,
        _ => throw new ArgumentOutOfRangeException(nameof(requirement), requirement, "Unknown contrast requirement."),
    };

    /// <summary>
    /// Audits every default semantic pair of <paramref name="theme"/> and returns all violations.
    /// </summary>
    /// <param name="theme">Theme to audit.</param>
    /// <returns>The list of violations; empty when the theme passes.</returns>
    public static IReadOnlyList<ContrastViolation> Audit(Theme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        var violations = new List<ContrastViolation>();
        var palette = theme.Palette;
        foreach (var rule in Rules)
        {
            var foreground = rule.SelectForeground(palette);
            var background = rule.SelectBackground(palette);
            var ratio = Contrast.Ratio(foreground, background);
            var required = MinimumFor(rule.Requirement);
            if (!Contrast.Meets(ratio, required))
            {
                violations.Add(new ContrastViolation(
                    theme.Name,
                    rule.Foreground,
                    rule.Background,
                    rule.Requirement,
                    ratio,
                    required));
            }
        }

        return violations;
    }

    /// <summary>Audits all built-in themes and returns every violation.</summary>
    /// <returns>The list of violations across <see cref="ThemeCatalog.All"/>.</returns>
    public static IReadOnlyList<ContrastViolation> AuditAll()
    {
        var violations = new List<ContrastViolation>();
        foreach (var theme in ThemeCatalog.All)
        {
            violations.AddRange(Audit(theme));
        }

        return violations;
    }

    /// <summary>Gets the number of semantic color pairs checked per theme.</summary>
    public static int PairCount => Rules.Length;

    private static Rule[] BuildRules()
    {
        var rules = new List<Rule>();

        // Text on surfaces.
        foreach (var (foregroundName, foregroundSelect) in new (string, Func<SemanticPalette, BasaltoColor>)[]
        {
            ("color.onSurface.primary", palette => palette.OnSurfacePrimary),
            ("color.onSurface.secondary", palette => palette.OnSurfaceSecondary),
        })
        {
            foreach (var (backgroundName, backgroundSelect) in SurfaceForegrounds)
            {
                rules.Add(new Rule(foregroundName, backgroundName, ContrastRequirement.Text, foregroundSelect, backgroundSelect));
            }
        }

        // Text on accent fills and tonal accent containers.
        foreach (var (backgroundName, backgroundSelect) in AccentFills)
        {
            rules.Add(new Rule("color.onAccent", backgroundName, ContrastRequirement.Text, palette => palette.OnAccent, backgroundSelect));
        }

        rules.Add(new Rule("color.accent.onContainer", "color.accent.container", ContrastRequirement.Text, palette => palette.AccentOnContainer, palette => palette.AccentContainer));

        // Selection surface and indicator.
        rules.Add(new Rule("color.selection.onContainer", "color.selection.container", ContrastRequirement.Text, palette => palette.SelectionOnContainer, palette => palette.SelectionContainer));
        rules.Add(new Rule("color.selection.indicator", "color.surface.raised", ContrastRequirement.NonText, palette => palette.SelectionIndicator, palette => palette.SurfaceRaised));
        rules.Add(new Rule("color.selection.indicator", "color.selection.container", ContrastRequirement.NonText, palette => palette.SelectionIndicator, palette => palette.SelectionContainer));

        // Non-text contrast of focus ring and borders against surfaces.
        foreach (var (backgroundName, backgroundSelect) in SurfaceForegrounds)
        {
            rules.Add(new Rule("color.focus.ring", backgroundName, ContrastRequirement.NonText, palette => palette.FocusRing, backgroundSelect));
            rules.Add(new Rule("color.border.subtle", backgroundName, ContrastRequirement.NonText, palette => palette.BorderSubtle, backgroundSelect));
            rules.Add(new Rule("color.border.control", backgroundName, ContrastRequirement.NonText, palette => palette.BorderControl, backgroundSelect));
        }

        rules.Add(new Rule("color.border.strong", "color.surface.base", ContrastRequirement.NonText, palette => palette.BorderStrong, palette => palette.SurfaceBase));
        rules.Add(new Rule("color.border.strong", "color.surface.raised", ContrastRequirement.NonText, palette => palette.BorderStrong, palette => palette.SurfaceRaised));

        // Grid cell editing and validation states.
        rules.Add(new Rule("color.gridCellEditingBorder", "color.surface.raised", ContrastRequirement.NonText, palette => palette.GridCellEditingBorder, palette => palette.SurfaceRaised));
        rules.Add(new Rule("color.gridCellEditingBorder", "color.gridCellEditingBackground", ContrastRequirement.NonText, palette => palette.GridCellEditingBorder, palette => palette.GridCellEditingBackground));
        rules.Add(new Rule("color.gridCellErrorBorder", "color.surface.raised", ContrastRequirement.NonText, palette => palette.GridCellErrorBorder, palette => palette.SurfaceRaised));
        rules.Add(new Rule("color.gridCellErrorBorder", "color.gridCellEditingBackground", ContrastRequirement.NonText, palette => palette.GridCellErrorBorder, palette => palette.GridCellEditingBackground));
        rules.Add(new Rule("color.gridCellErrorText", "color.surface.raised", ContrastRequirement.Text, palette => palette.GridCellErrorText, palette => palette.SurfaceRaised));
        rules.Add(new Rule("color.gridCellErrorText", "color.gridCellEditingBackground", ContrastRequirement.Text, palette => palette.GridCellErrorText, palette => palette.GridCellEditingBackground));
        rules.Add(new Rule("color.gridCellErrorText", "color.danger.container", ContrastRequirement.Text, palette => palette.GridCellErrorText, palette => palette.DangerContainer));

        // Status roles.
        AddStatus(rules, "danger", palette => palette.DangerDefault, palette => palette.DangerOnDefault, palette => palette.DangerContainer, palette => palette.DangerOnContainer);
        AddStatus(rules, "success", palette => palette.SuccessDefault, palette => palette.SuccessOnDefault, palette => palette.SuccessContainer, palette => palette.SuccessOnContainer);
        AddStatus(rules, "warning", palette => palette.WarningDefault, palette => palette.WarningOnDefault, palette => palette.WarningContainer, palette => palette.WarningOnContainer);
        AddStatus(rules, "info", palette => palette.InfoDefault, palette => palette.InfoOnDefault, palette => palette.InfoContainer, palette => palette.InfoOnContainer);

        // Data series must reach 3:1 against base and raised surfaces.
        for (var index = 1; index <= 8; index++)
        {
            var seriesIndex = index;
            Func<SemanticPalette, BasaltoColor> seriesSelect = palette => palette.GetDataSeries(seriesIndex);
            var foregroundName = $"color.data.series.{seriesIndex}";
            rules.Add(new Rule(foregroundName, "color.surface.base", ContrastRequirement.NonText, seriesSelect, palette => palette.SurfaceBase));
            rules.Add(new Rule(foregroundName, "color.surface.raised", ContrastRequirement.NonText, seriesSelect, palette => palette.SurfaceRaised));
        }

        return [.. rules];
    }

    private static void AddStatus(
        List<Rule> rules,
        string name,
        Func<SemanticPalette, BasaltoColor> selectDefault,
        Func<SemanticPalette, BasaltoColor> selectOnDefault,
        Func<SemanticPalette, BasaltoColor> selectContainer,
        Func<SemanticPalette, BasaltoColor> selectOnContainer)
    {
        rules.Add(new Rule($"color.{name}.onDefault", $"color.{name}.default", ContrastRequirement.Text, selectOnDefault, selectDefault));
        rules.Add(new Rule($"color.{name}.onContainer", $"color.{name}.container", ContrastRequirement.Text, selectOnContainer, selectContainer));
    }
}
