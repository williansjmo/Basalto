using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class FileInputTests
{
    [Fact]
    public void Render_Default_RendersWrapper()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>();

        var wrapper = cut.Find(".bsl-fileinput-wrapper");
        Assert.Equal("bsl-fileinput-wrapper", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_Value_DisplaysFileName()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>(p => p
            .Add(x => x.Value, "documento.pdf"));

        Assert.Contains("documento.pdf", cut.Markup);
    }

    [Fact]
    public void Render_Accept_IsApplied()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>(p => p
            .Add(x => x.Accept, "image/*,.pdf"));

        var input = cut.Find("input[type=file]");
        Assert.Equal("image/*,.pdf", input.GetAttribute("accept"));
    }

    [Fact]
    public void Render_Multiple_IsApplied()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>(p => p
            .Add(x => x.Multiple, true));

        var input = cut.Find("input[type=file]");
        Assert.True(input.HasAttribute("multiple"));
    }

    [Fact]
    public void Render_Disabled_AddsDisabledClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>(p => p
            .Add(x => x.Disabled, true));

        Assert.Contains("bsl-fileinput--disabled", cut.Find(".bsl-fileinput-wrapper").GetAttribute("class"));
    }

    [Fact]
    public void Render_Label_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>(p => p
            .Add(x => x.Label, "Adjuntar archivo"));

        Assert.Contains("Adjuntar archivo", cut.Markup);
    }

    [Fact]
    public void Render_ErrorText_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>(p => p
            .Add(x => x.ErrorText, "Archivo inválido"));

        Assert.Contains("Archivo inválido", cut.Markup);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.FileInput>(p => p
            .AddUnmatched("aria-label", "Seleccionar archivo"));

        Assert.Equal("Seleccionar archivo", cut.Find(".bsl-fileinput-wrapper").GetAttribute("aria-label"));
    }
}
