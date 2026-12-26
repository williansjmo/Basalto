using System.Text;
using Basalto.Core.Theming;

namespace Basalto.ThemeCompiler;

internal static class Program
{
    private const string ThemesGeneratedPath = "src/Basalto.Core/Theming/Generated/BasaltoThemes.g.cs";
    private const string DesignTokensGeneratedPath = "src/Basalto.Core/Theming/Generated/DesignTokens.g.cs";
    private const string BlazorCssPath = "src/Basalto.Blazor/wwwroot/basalto.css";
    private const string RazorCssPath = "src/Basalto.Razor/wwwroot/basalto.css";
    private const string BlazorManifestPath = "src/Basalto.Blazor/wwwroot/basalto.manifest.json";
    private const string RazorManifestPath = "src/Basalto.Razor/wwwroot/basalto.manifest.json";
    private const string RenderingVisualSpecsPath = "src/Basalto.Rendering/Generated/VisualSpecs.g.cs";

    public static int Main(string[] args)
    {
        try
        {
            return Run(args);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException or ArgumentException)
        {
            Console.Error.WriteLine($"error: {ex.Message}");
            return 1;
        }
    }

    private static int Run(string[] args)
    {
        var verify = false;
        string? root = null;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--verify":
                    verify = true;
                    break;

                case "--root" when i + 1 < args.Length:
                    root = Path.GetFullPath(args[++i]);
                    break;

                case "--help" or "-h":
                    PrintUsage();
                    return 0;

                default:
                    Console.Error.WriteLine($"error: unknown argument '{args[i]}'.");
                    PrintUsage();
                    return 2;
            }
        }

        var repositoryRoot = root ?? FindRepositoryRoot();
        var source = ThemeSource.Load(Path.Combine(repositoryRoot, "themes"));

        var violations = AuditContrast(source);
        if (violations.Count > 0)
        {
            foreach (var violation in violations)
            {
                Console.Error.WriteLine("contrast: " + violation);
            }

            Console.Error.WriteLine($"error: {violations.Count} contrast audit violation(s). Generation aborted.");
            return 3;
        }

        var outputs = BuildOutputs(source);

        return verify ? VerifyOutputs(repositoryRoot, outputs) : WriteOutputs(repositoryRoot, outputs);
    }

    private static Dictionary<string, string> BuildOutputs(ThemeSource source)
    {
        var css = CssGenerator.Generate(source);
        var manifest = ManifestGenerator.Generate();
        var outputs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ThemesGeneratedPath] = CSharpGenerator.GenerateThemes(source),
            [DesignTokensGeneratedPath] = CSharpGenerator.GenerateDesignTokens(source),
            [BlazorCssPath] = css,
            [RazorCssPath] = css,
            [BlazorManifestPath] = manifest,
            [RazorManifestPath] = manifest,
        };

        foreach (var (path, content) in XamlGenerator.Generate(source))
        {
            outputs[path] = content;
        }

        foreach (var (path, content) in MauiXamlGenerator.Generate(source))
        {
            outputs[path] = content;
        }

        outputs[RenderingVisualSpecsPath] = VisualSpecsGenerator.Generate(source);

        return outputs;
    }

    private static List<string> AuditContrast(ThemeSource source)
    {
        var violations = new List<string>();
        foreach (var theme in source.Semantics)
        {
            var resolver = new TokenResolver(source.Primitives, theme.Entries);
            foreach (var rule in source.AuditRules)
            {
                var foreground = resolver.ResolveColor(rule.Foreground);
                var background = resolver.ResolveColor(rule.Background);
                var ratio = Contrast.Ratio(foreground, background);
                if (!Contrast.Meets(ratio, rule.Minimum))
                {
                    violations.Add(
                        $"{theme.Name}: {rule.Foreground} on {rule.Background} = {ratio.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}:1 (minimum {rule.Minimum.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)}:1)");
                }
            }
        }

        return violations;
    }

    private static int WriteOutputs(string repositoryRoot, Dictionary<string, string> outputs)
    {
        foreach (var (relativePath, content) in outputs)
        {
            var fullPath = Path.Combine(repositoryRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"wrote {relativePath}");
        }

        Console.WriteLine($"Theme compilation succeeded ({outputs.Count} files).");
        return 0;
    }

    private static int VerifyOutputs(string repositoryRoot, Dictionary<string, string> outputs)
    {
        var stale = new List<string>();
        foreach (var (relativePath, content) in outputs)
        {
            var fullPath = Path.Combine(repositoryRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(fullPath))
            {
                stale.Add($"{relativePath} (missing)");
                continue;
            }

            var existing = File.ReadAllText(fullPath).Replace("\r\n", "\n", StringComparison.Ordinal);
            if (!string.Equals(existing, content, StringComparison.Ordinal))
            {
                stale.Add($"{relativePath} (out of date)");
            }
        }

        if (stale.Count > 0)
        {
            foreach (var item in stale)
            {
                Console.Error.WriteLine($"verify: {item}");
            }

            Console.Error.WriteLine("Generated theme assets are stale. Run: dotnet run --project tools/Basalto.ThemeCompiler");
            return 1;
        }

        Console.WriteLine($"Theme outputs verified ({outputs.Count} files are up to date).");
        return 0;
    }

    private static string FindRepositoryRoot()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var directory = new DirectoryInfo(start);
            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "themes", "primitives.json")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }
        }

        throw new InvalidOperationException(
            "Could not locate the repository root (themes/primitives.json). Run from the repository or pass --root <path>.");
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage: Basalto.ThemeCompiler [--verify] [--root <path>]");
        Console.WriteLine();
        Console.WriteLine("  --verify      Check that generated files match themes/*.json without writing.");
        Console.WriteLine("  --root <path> Repository root containing themes/. Defaults to the nearest parent.");
    }
}
