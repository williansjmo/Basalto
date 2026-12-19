using System.Globalization;
using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Circular progress indicator rendered as inline SVG with accessible <c>role="progressbar"</c> semantics, determinate and indeterminate modes.
/// </summary>
public partial class ProgressRing
{
    /// <summary>Gets or sets the current value. <see langword="null"/> renders an indeterminate spinning ring.</summary>
    [Parameter]
    public double? Value { get; set; }

    /// <summary>Gets or sets the minimum value of the range. Defaults to 0.</summary>
    [Parameter]
    public double Min { get; set; }

    /// <summary>Gets or sets the maximum value of the range. Defaults to 100.</summary>
    [Parameter]
    public double Max { get; set; } = 100;

    /// <summary>Gets or sets the ring diameter. Defaults to <see cref="ProgressRingSize.Medium"/>.</summary>
    [Parameter]
    public ProgressRingSize Size { get; set; } = ProgressRingSize.Medium;

    /// <summary>Gets or sets the accessible name applied as <c>aria-label</c>.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets an optional human-readable value text exposed as <c>aria-valuetext</c>.</summary>
    [Parameter]
    public string? ValueText { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element with <c>role="progressbar"</c>.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private bool IsIndeterminate => Value is null;

    private double? Percent => Value is double value
        ? Math.Clamp((value - Min) / (Max - Min) * 100d, 0d, 100d)
        : null;

    private string AriaValueMin => Min.ToString(CultureInfo.InvariantCulture);

    private string AriaValueMax => Max.ToString(CultureInfo.InvariantCulture);

    private string? AriaValueNow => Value is double value
        ? Math.Clamp(value, Min, Max).ToString(CultureInfo.InvariantCulture)
        : null;

    private string CssClass => ClassMerge.Merge(
        $"bsl-progressring bsl-progressring--{SizeModifier(Size)}{(IsIndeterminate ? " bsl-progressring--indeterminate" : string.Empty)}",
        AdditionalAttributes);

    private string? IndicatorStyle => Percent is double percent
        ? $"stroke-dashoffset: {(100d - percent).ToString("0.###", CultureInfo.InvariantCulture)};"
        : null;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!double.IsFinite(Min) || !double.IsFinite(Max) || Max <= Min)
        {
            throw new ArgumentOutOfRangeException(nameof(Max), "Max must be finite and greater than Min.");
        }

        if (Value is double value && !double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(Value), "Value must be finite or null.");
        }
    }

    private static string SizeModifier(ProgressRingSize size) => size switch
    {
        ProgressRingSize.Small => "sm",
        ProgressRingSize.Medium => "md",
        ProgressRingSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown progress ring size."),
    };
}
