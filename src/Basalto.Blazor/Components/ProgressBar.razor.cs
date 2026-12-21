using System.Globalization;
using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Linear progress indicator with accessible <c>role="progressbar"</c> semantics, determinate and indeterminate modes and sizes.
/// </summary>
public partial class ProgressBar
{
    /// <summary>Gets or sets the current value. <see langword="null"/> renders an indeterminate progress bar.</summary>
    [Parameter]
    public double? Value { get; set; }

    /// <summary>Gets or sets the minimum value of the range. Defaults to 0.</summary>
    [Parameter]
    public double Min { get; set; }

    /// <summary>Gets or sets the maximum value of the range. Defaults to 100.</summary>
    [Parameter]
    public double Max { get; set; } = 100;

    /// <summary>Gets or sets the visual density. Defaults to <see cref="ProgressBarSize.Medium"/>.</summary>
    [Parameter]
    public ProgressBarSize Size { get; set; } = ProgressBarSize.Medium;

    /// <summary>Gets or sets an optional visible label rendered above the bar and linked with <c>aria-labelledby</c>.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets the native <c>id</c> of the rendered label. If omitted, a unique id is generated per instance.</summary>
    [Parameter]
    public string? LabelId { get; set; }

    /// <summary>Gets or sets an optional human-readable value text exposed as <c>aria-valuetext</c>.</summary>
    [Parameter]
    public string? ValueText { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the element with <c>role="progressbar"</c>.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private static int _globalId;
    private readonly int _uniqueId = Interlocked.Increment(ref _globalId);

    private string ResolvedLabelId => LabelId ?? $"bsl-progressbar-{_uniqueId}-label";

    private bool IsIndeterminate => Value is null;

    private double? Percent => Value is double value
        ? Math.Clamp((value - Min) / (Max - Min) * 100d, 0d, 100d)
        : null;

    private string? AriaLabelledBy => string.IsNullOrEmpty(Label) ? null : ResolvedLabelId;

    private string AriaValueMin => Min.ToString(CultureInfo.InvariantCulture);

    private string AriaValueMax => Max.ToString(CultureInfo.InvariantCulture);

    private string? AriaValueNow => Value is double value
        ? Math.Clamp(value, Min, Max).ToString(CultureInfo.InvariantCulture)
        : null;

    private string CssBarClass => ClassMerge.Merge(
        $"bsl-progressbar bsl-progressbar--{SizeModifier(Size)}{(IsIndeterminate ? " bsl-progressbar--indeterminate" : string.Empty)}",
        AdditionalAttributes);

    private string? IndicatorStyle => Percent is double percent
        ? $"width: {percent.ToString("0.###", CultureInfo.InvariantCulture)}%;"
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

    private static string SizeModifier(ProgressBarSize size) => size switch
    {
        ProgressBarSize.Small => "sm",
        ProgressBarSize.Medium => "md",
        ProgressBarSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown progress bar size."),
    };
}
