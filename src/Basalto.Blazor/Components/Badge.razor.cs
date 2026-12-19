using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Short status, category or count label rendered on a native <c>&lt;span&gt;</c> with semantic tones and sizes.
/// </summary>
public partial class Badge
{
    /// <summary>Gets or sets the semantic tone. Defaults to <see cref="BadgeTone.Neutral"/>.</summary>
    [Parameter]
    public BadgeTone Tone { get; set; } = BadgeTone.Neutral;

    /// <summary>Gets or sets the badge density. Defaults to <see cref="BadgeSize.Medium"/>.</summary>
    [Parameter]
    public BadgeSize Size { get; set; } = BadgeSize.Medium;

    /// <summary>Gets or sets the badge text or content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the native span element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string CssClass => ClassMerge.Merge(
        $"bsl-badge bsl-badge--{ToneModifier(Tone)} bsl-badge--{SizeModifier(Size)}",
        AdditionalAttributes);

    private static string ToneModifier(BadgeTone tone) => tone switch
    {
        BadgeTone.Neutral => "neutral",
        BadgeTone.Accent => "accent",
        BadgeTone.Success => "success",
        BadgeTone.Warning => "warning",
        BadgeTone.Danger => "danger",
        BadgeTone.Info => "info",
        _ => throw new ArgumentOutOfRangeException(nameof(tone), tone, "Unknown badge tone."),
    };

    private static string SizeModifier(BadgeSize size) => size switch
    {
        BadgeSize.Small => "sm",
        BadgeSize.Medium => "md",
        BadgeSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown badge size."),
    };
}
