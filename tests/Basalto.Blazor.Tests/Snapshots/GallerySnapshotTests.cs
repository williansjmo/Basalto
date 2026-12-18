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
        var cut = context.Render<ControlPage>(parameters => parameters
            .Add(component => component.Slug, "button"));

        SnapshotAssert.Matches("gallery-control-button.html", cut.Markup);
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
