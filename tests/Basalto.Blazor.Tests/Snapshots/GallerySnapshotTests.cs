using Basalto.Gallery.Blazor.Components.Pages;
using Bunit;

namespace Basalto.Blazor.Tests.Snapshots;

public sealed class GallerySnapshotTests
{
    [Fact]
    public void Home_Render_MatchesSnapshot()
    {
        using var context = new BunitContext();
        var cut = context.Render<Home>();

        SnapshotAssert.Matches("gallery-home.html", cut.Markup);
    }

    [Fact]
    public void ControlPage_WithKnownSlug_MatchesSnapshot()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<ControlPage>(parameters => parameters
            .Add(component => component.Slug, "button"));

        SnapshotAssert.Matches("gallery-control-button.html", cut.Markup);
    }

    [Theory]
    [InlineData("text-box", "gallery-control-text-box.html")]
    [InlineData("check-box", "gallery-control-check-box.html")]
    [InlineData("radio-button", "gallery-control-radio-button.html")]
    [InlineData("toggle-switch", "gallery-control-toggle-switch.html")]
    [InlineData("combo-box", "gallery-control-combo-box.html")]
    [InlineData("data-grid", "gallery-control-data-grid.html")]
    [InlineData("card", "gallery-control-card.html")]
    [InlineData("badge", "gallery-control-badge.html")]
    [InlineData("progress-bar", "gallery-control-progress-bar.html")]
    [InlineData("progress-ring", "gallery-control-progress-ring.html")]
    [InlineData("info-bar", "gallery-control-info-bar.html")]
    public void ControlPage_WithDemoSlug_MatchesSnapshot(string slug, string snapshotFileName)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<ControlPage>(parameters => parameters
            .Add(component => component.Slug, slug));

        SnapshotAssert.Matches(snapshotFileName, cut.Markup);
    }

    [Fact]
    public void ControlPage_WithUnknownSlug_MatchesSnapshot()
    {
        using var context = new BunitContext();
        var cut = context.Render<ControlPage>(parameters => parameters
            .Add(component => component.Slug, "desconocido"));

        SnapshotAssert.Matches("gallery-control-not-found.html", cut.Markup);
    }
}
