using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class NotificationTests
{
    [Fact]
    public void Render_Default_IsClosed()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>();

        var wrapper = cut.Find(".bsl-notification-wrapper");
        Assert.DoesNotContain("bsl-notification-wrapper--open", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_IsOpen_AddsOpenClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true));

        Assert.Contains("bsl-notification-wrapper--open", cut.Find(".bsl-notification-wrapper").GetAttribute("class"));
    }

    [Fact]
    public void Render_TitleAndMessage_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Title, "Título")
            .Add(x => x.Message, "Mensaje de prueba"));

        Assert.Contains("Título", cut.Markup);
        Assert.Contains("Mensaje de prueba", cut.Markup);
    }

    [Fact]
    public void Render_ClosableTrue_RendersCloseButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Closable, true));

        Assert.Contains("bsl-notification__close", cut.Markup);
    }

    [Fact]
    public void Render_ConfirmAndCancelButtons_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.ConfirmText, "Aceptar")
            .Add(x => x.OnConfirm, _ => { })
            .Add(x => x.CancelText, "Cancelar")
            .Add(x => x.OnCancel, _ => { }));

        Assert.Contains("Aceptar", cut.Markup);
        Assert.Contains("Cancelar", cut.Markup);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .AddUnmatched("aria-label", "Notificación"));

        Assert.Equal("Notificación", cut.Find(".bsl-notification-wrapper").GetAttribute("aria-label"));
    }
}
