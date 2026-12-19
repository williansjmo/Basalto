using Basalto.Core.Controls;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class InfoBarTests
{
    [Fact]
    public void Render_Default_RendersInformationalStatus()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p.AddChildContent("Actualización disponible"));

        var bar = cut.Find(".bsl-infobar");
        Assert.Contains("bsl-infobar--informational", bar.GetAttribute("class"));
        Assert.Equal("status", bar.GetAttribute("role"));
        Assert.Equal("polite", bar.GetAttribute("aria-live"));
        Assert.Equal("Actualización disponible", cut.Find(".bsl-infobar__message").TextContent);
        var icon = cut.Find("svg.bsl-icon");
        Assert.Equal("true", icon.GetAttribute("aria-hidden"));
    }

    [Theory]
    [InlineData(InfoBarSeverity.Informational, "bsl-infobar--informational", "status", "polite")]
    [InlineData(InfoBarSeverity.Success, "bsl-infobar--success", "status", "polite")]
    [InlineData(InfoBarSeverity.Warning, "bsl-infobar--warning", "status", "polite")]
    [InlineData(InfoBarSeverity.Error, "bsl-infobar--error", "alert", "assertive")]
    public void Render_Severity_AppliesClassAndSemantics(
        InfoBarSeverity severity,
        string expectedClass,
        string expectedRole,
        string expectedLive)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p
            .Add(x => x.Severity, severity)
            .AddChildContent("Mensaje"));

        var bar = cut.Find(".bsl-infobar");
        Assert.Contains(expectedClass, bar.GetAttribute("class"));
        Assert.Equal(expectedRole, bar.GetAttribute("role"));
        Assert.Equal(expectedLive, bar.GetAttribute("aria-live"));
    }

    [Fact]
    public void Render_WithTitleAndMessage_RendersBoth()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p
            .Add(x => x.Title, "Aviso")
            .AddChildContent("Detalle del aviso"));

        Assert.Equal("Aviso", cut.Find(".bsl-infobar__title").TextContent);
        Assert.Equal("Detalle del aviso", cut.Find(".bsl-infobar__message").TextContent);
    }

    [Fact]
    public async Task Render_WithActionText_RendersButtonAndInvokesCallback()
    {
        using var context = new BunitContext();
        var actions = 0;

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p
            .Add(x => x.ActionText, "Reintentar")
            .Add(x => x.OnAction, EventCallback.Factory.Create<MouseEventArgs>(this, _ => actions++))
            .AddChildContent("Error de conexión"));

        var action = cut.Find(".bsl-infobar__action");
        Assert.Equal("Reintentar", action.TextContent);
        await action.ClickAsync(new MouseEventArgs());
        Assert.Equal(1, actions);
    }

    [Fact]
    public void Render_WithoutActionText_OmitsActionButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p.AddChildContent("Mensaje"));

        Assert.Empty(cut.FindAll(".bsl-infobar__action"));
    }

    [Fact]
    public async Task Render_Dismissible_RendersButtonAndInvokesCallback()
    {
        using var context = new BunitContext();
        var dismissals = 0;

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p
            .Add(x => x.Dismissible, true)
            .Add(x => x.OnDismiss, EventCallback.Factory.Create<MouseEventArgs>(this, _ => dismissals++))
            .AddChildContent("Mensaje"));

        var dismiss = cut.Find(".bsl-infobar__dismiss");
        Assert.Equal("Cerrar", dismiss.GetAttribute("aria-label"));
        Assert.NotNull(dismiss.QuerySelector("svg.bsl-icon"));
        await dismiss.ClickAsync(new MouseEventArgs());
        Assert.Equal(1, dismissals);
    }

    [Fact]
    public void Render_NotDismissible_OmitsDismissButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p.AddChildContent("Mensaje"));

        Assert.Empty(cut.FindAll(".bsl-infobar__dismiss"));
    }

    [Fact]
    public void Render_CustomDismissLabel_SetsAriaLabel()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p
            .Add(x => x.Dismissible, true)
            .Add(x => x.DismissLabel, "Descartar aviso")
            .AddChildContent("Mensaje"));

        Assert.Equal("Descartar aviso", cut.Find(".bsl-infobar__dismiss").GetAttribute("aria-label"));
    }

    [Fact]
    public void Render_AdditionalAttributesAndClass_AreApplied()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.InfoBar>(p => p
            .AddUnmatched("id", "aviso-1")
            .AddUnmatched("class", "mi-clase")
            .AddChildContent("Mensaje"));

        var bar = cut.Find(".bsl-infobar");
        Assert.Equal("aviso-1", bar.GetAttribute("id"));
        Assert.Contains("mi-clase", bar.GetAttribute("class"));
    }
}
