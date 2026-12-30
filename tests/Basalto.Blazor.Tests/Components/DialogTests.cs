using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class DialogTests
{
    [Fact]
    public void Render_Default_IsClosed()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Dialog>();

        var wrapper = cut.Find(".bsl-dialog-wrapper");
        Assert.DoesNotContain("bsl-dialog-wrapper--open", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_IsOpen_AddsOpenClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Dialog>(p => p
            .Add(x => x.IsOpen, true));

        Assert.Contains("bsl-dialog-wrapper--open", cut.Find(".bsl-dialog-wrapper").GetAttribute("class"));
        Assert.Contains("bsl-dialog--open", cut.Find(".bsl-dialog").GetAttribute("class"));
    }

    [Fact]
    public void Render_TitleAndContent_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Dialog>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Title, "Confirmar")
            .Add(x => x.Content, "<p>¿Estás seguro?</p>"));

        Assert.Contains("Confirmar", cut.Markup);
        Assert.Contains("¿Estás seguro?", cut.Markup);
    }

    [Fact]
    public void Render_ClosableTrue_RendersCloseButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Dialog>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Closable, true));

        Assert.Contains("bsl-dialog__close", cut.Markup);
    }

    [Fact]
    public void Render_ConfirmAndCancelButtons_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Dialog>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.ConfirmText, "Aceptar")
            .Add(x => x.CancelText, "Cancelar"));

        Assert.Contains("Aceptar", cut.Markup);
        Assert.Contains("Cancelar", cut.Markup);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Dialog>(p => p
            .Add(x => x.IsOpen, true)
            .AddUnmatched("aria-label", "Diálogo"));

        Assert.Equal("Diálogo", cut.Find(".bsl-dialog-wrapper").GetAttribute("aria-label"));
    }
}
