using Basalto.Blazor.Components;
using Basalto.Core.Controls;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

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

    [Fact]
    public void Render_ErrorSeverity_AddsModifierIconAndAlertRole()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Severity, InfoBarSeverity.Error)
            .Add(x => x.Title, "Error"));

        var body = cut.Find(".bsl-notification__body");
        Assert.Contains("bsl-notification__body--error", body.GetAttribute("class"));
        Assert.Equal("alert", body.GetAttribute("role"));
        Assert.Equal("assertive", body.GetAttribute("aria-live"));
        Assert.Single(cut.FindAll(".bsl-notification__icon"));
    }

    [Fact]
    public void Render_Default_ShowsDefaultActionLabels()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true));

        Assert.Equal("Aceptar", cut.Find(".bsl-notification__button--action").TextContent);
        Assert.Equal("Cancelar", cut.Find(".bsl-notification__button--cancel").TextContent);
    }

    [Fact]
    public void Render_EmptyActionLabels_HidesActions()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Title, "Aviso")
            .Add(x => x.ConfirmText, null)
            .Add(x => x.CancelText, null));

        Assert.Empty(cut.FindAll(".bsl-notification__actions"));
    }

    [Fact]
    public void Render_ConfirmTextWithoutCallback_ShowsConfirmButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Title, "Aviso")
            .Add(x => x.ConfirmText, "Reintentar")
            .Add(x => x.CancelText, ""));

        Assert.Contains("Reintentar", cut.Find(".bsl-notification__button--action").TextContent);
        Assert.Empty(cut.FindAll(".bsl-notification__button--cancel"));
    }

    [Fact]
    public void Render_ClosableFalse_HidesCloseButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.Closable, false));

        Assert.Empty(cut.FindAll(".bsl-notification__close"));
    }

    [Fact]
    public void ClickConfirm_InvokesCallbackAndRequestsClose()
    {
        using var context = new BunitContext();
        bool? confirmed = null;
        bool? open = null;

        var cut = context.Render<Basalto.Blazor.Components.Notification>(p => p
            .Add(x => x.IsOpen, true)
            .Add(x => x.ConfirmText, "Aceptar")
            .Add(x => x.OnConfirm, value => confirmed = value)
            .Add(x => x.IsOpenChanged, value => open = value));

        cut.Find(".bsl-notification__button--action").Click();

        Assert.True(confirmed);
        Assert.False(open);
    }

    [Fact]
    public void Host_ServiceNotifyAndCloseAll_RendersAndRemovesToasts()
    {
        using var context = new BunitContext();
        var service = new NotificationService();
        context.Services.AddSingleton(service);
        var cut = context.Render<Basalto.Blazor.Components.NotificationHost>();

        service.Notify(new NotificationMessage
        {
            Title = "Toast uno",
            Severity = InfoBarSeverity.Success,
            Timeout = 0,
        });
        service.Notify(new NotificationMessage
        {
            Title = "Toast dos",
            Severity = InfoBarSeverity.Warning,
            Timeout = 0,
        });

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll(".bsl-notification__body").Count));
        Assert.Contains("bsl-notification__body--success", cut.Markup);
        Assert.Contains("bsl-notification__body--warning", cut.Markup);
        Assert.Empty(cut.FindAll(".bsl-notification__actions"));

        service.CloseAll();

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".bsl-notification__body")));
    }

    [Fact]
    public void Host_Position_UsesModifierClass()
    {
        using var context = new BunitContext();
        var service = new NotificationService { Position = NotificationPosition.BottomLeft };
        context.Services.AddSingleton(service);

        var cut = context.Render<Basalto.Blazor.Components.NotificationHost>();

        Assert.Contains("bsl-notification-host--bottom-left", cut.Find(".bsl-notification-host").GetAttribute("class"));
    }

    [Fact]
    public void Service_ToastWidth_ClampsToMinimumAndUpdatesHost()
    {
        using var context = new BunitContext();
        var service = new NotificationService { ToastWidth = 100 };
        Assert.Equal(240, service.ToastWidth);

        service.ToastWidth = 420;
        context.Services.AddSingleton(service);

        var cut = context.Render<Basalto.Blazor.Components.NotificationHost>();

        var host = cut.Find(".bsl-notification-host");
        Assert.Contains("--bsl-notification-max-width: 420px", host.GetAttribute("style"));
    }
}
