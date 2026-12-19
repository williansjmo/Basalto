using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Surface container for grouped content and related actions, with optional title, body and footer slots.
/// </summary>
public partial class Card
{
    /// <summary>Gets or sets an optional card title rendered in the header area.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Gets or sets the main card content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Gets or sets an optional footer rendered after a top divider.</summary>
    [Parameter]
    public RenderFragment? Footer { get; set; }

    /// <summary>Gets or sets a value indicating whether the card uses elevation. Defaults to <see langword="true"/>.</summary>
    [Parameter]
    public bool Elevated { get; set; } = true;

    /// <summary>Gets or sets additional attributes rendered on the root card element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string CssClass => ClassMerge.Merge(
        Elevated ? "bsl-card" : "bsl-card bsl-card--flat",
        AdditionalAttributes);
}
