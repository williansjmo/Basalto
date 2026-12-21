using Basalto.Blazor;
using Basalto.Core.Theming;
using Bunit;

namespace Basalto.Blazor.Tests;

public sealed class ThemeProviderTests
{
    private const string ThemeModulePath = "./_content/Basalto.Blazor/basalto.js";

    [Theory]
    [InlineData(ThemeVariant.Light, "light")]
    [InlineData(ThemeVariant.Dark, "dark")]
    [InlineData(ThemeVariant.HighContrast, "high-contrast")]
    [InlineData(ThemeVariant.System, "system")]
    public void Render_ImportsThemeModuleAndAppliesMappedTheme(ThemeVariant theme, string expected)
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule(ThemeModulePath);
        module.SetupVoid("setTheme", expected).SetVoidResult();

        var cut = context.Render<ThemeProvider>(parameters => parameters.Add(component => component.Theme, theme));

        Assert.Empty(cut.Markup);
        module.VerifyInvoke("setTheme", 1);
        JSRuntimeInvocation invocation = Assert.Single(module.Invocations["setTheme"]);
        Assert.Equal([expected], invocation.Arguments);
    }

    [Fact]
    public void Render_DefaultsToSystemTheme()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule(ThemeModulePath);
        module.SetupVoid("setTheme", "system").SetVoidResult();

        context.Render<ThemeProvider>();

        module.VerifyInvoke("setTheme", 1);
    }

    [Fact]
    public void ReRender_WithChangedTheme_UpdatesDocumentTheme()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule(ThemeModulePath);
        module.SetupVoid("setTheme", "light").SetVoidResult();
        module.SetupVoid("setTheme", "dark").SetVoidResult();

        var cut = context.Render<ThemeProvider>(parameters => parameters.Add(component => component.Theme, ThemeVariant.Light));
        cut.Render(parameters => parameters.Add(component => component.Theme, ThemeVariant.Dark));

        module.VerifyInvoke("setTheme", 2);
        Assert.Equal(
            ["light", "dark"],
            module.Invocations["setTheme"].Select(invocation => invocation.Arguments[0]));
    }
}
