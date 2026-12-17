namespace Basalto.ThemeCompiler;

/// <summary>Emits the small JSON manifest describing generated web assets.</summary>
internal static class ManifestGenerator
{
    public static string Generate() =>
        """
        {
          "schemaVersion": 1,
          "generator": "Basalto.ThemeCompiler",
          "cssFile": "basalto.css",
          "themes": [
            "light",
            "dark",
            "high-contrast",
            "system"
          ],
          "utilities": [
            "bsl-visually-hidden",
            "bsl-icon",
            "bsl-focusable"
          ],
          "ariaKeys": []
        }

        """;
}
