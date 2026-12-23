using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A rating control with star-based input, accessible keyboard handling and Basalto theming.
/// </summary>
public partial class Rating : IDisposable
{
    private const string DefaultInputId = "bsl-rating";

    /// <summary>Gets or sets the current rating value (0 to <see cref="Max"/>).</summary>
    [Parameter]
    public double Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the value changes.</summary>
    [Parameter]
    public EventCallback<double> ValueChanged { get; set; }

    /// <summary>Gets or sets the maximum number of stars.</summary>
    [Parameter]
    public int Max { get; set; } = 5;

    /// <summary>Gets or sets the visual density.</summary>
    [Parameter]
    public RatingSize Size { get; set; } = RatingSize.Medium;

    /// <summary>Gets or sets whether the rating is read-only.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>Gets or sets whether the rating is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => $"{DefaultInputId}-{_instanceId}";
    private static int _nextId;
    private int _instanceId;

    private string WrapperCssClass =>
        $"bsl-rating" + (Disabled ? " bsl-rating--disabled" : "");

    private bool IsInteractive => !Disabled && !ReadOnly;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_instanceId == 0)
        {
            _instanceId = System.Threading.Interlocked.Increment(ref _nextId);
        }

        Value = Math.Clamp(Value, 0, Max);
    }

    private bool IsStarFilled(int starIndex) => Value >= starIndex;

    private bool IsStarHalf(int starIndex) => Value > starIndex - 1 && Value < starIndex;

    private async Task SetValueAsync(double value)
    {
        if (!IsInteractive)
        {
            return;
        }

        value = Math.Clamp(value, 0, Max);
        if (Value != value)
        {
            Value = value;
            await ValueChanged.InvokeAsync(Value);
        }
    }

    private async Task OnStarClick(int starIndex) => await SetValueAsync(starIndex);

    private async Task OnStarHoverEnter(int starIndex)
    {
        if (!IsInteractive)
        {
            return;
        }

        Value = starIndex;
        await ValueChanged.InvokeAsync(Value);
    }

    private async Task OnStarHoverLeave()
    {
        if (!IsInteractive)
        {
            return;
        }

        Value = Value;
        await ValueChanged.InvokeAsync(Value);
    }

    private async Task OnKeyDown(KeyboardEventArgs e)
    {
        if (!IsInteractive)
        {
            return;
        }

        var delta = e.Key switch
        {
            "ArrowRight" => 1,
            "ArrowLeft" => -1,
            "Home" => -Value,
            "End" => Max - Value,
            _ => 0,
        };

        if (delta != 0)
        {
            await SetValueAsync(Value + delta);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
