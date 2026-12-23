using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A slider for selecting a numeric value within a range, with keyboard support.
/// </summary>
public partial class Slider : IDisposable
{
    private const string DefaultInputId = "bsl-slider";

    /// <summary>Gets or sets the current value.</summary>
    [Parameter]
    public double Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the value changes.</summary>
    [Parameter]
    public EventCallback<double> ValueChanged { get; set; }

    /// <summary>Gets or sets the minimum value.</summary>
    [Parameter]
    public double Min { get; set; } = 0;

    /// <summary>Gets or sets the maximum value.</summary>
    [Parameter]
    public double Max { get; set; } = 100;

    /// <summary>Gets or sets the step increment.</summary>
    [Parameter]
    public double Step { get; set; } = 1;

    /// <summary>Gets or sets whether the slider is stacked vertically.</summary>
    [Parameter]
    public bool Vertical { get; set; }

    /// <summary>Gets or sets whether the slider is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => $"{DefaultInputId}-{_instanceId}";
    private static int _nextId;
    private int _instanceId;

    private string WrapperCssClass =>
        $"bsl-slider bsl-slider--{(Vertical ? "vertical" : "horizontal")}" + (Disabled ? " bsl-slider--disabled" : "");

    private double Percent =>
        Max == Min ? 0 : Math.Clamp((Value - Min) / (Max - Min), 0, 1);

    private bool IsInteractive => !Disabled;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_instanceId == 0)
        {
            _instanceId = System.Threading.Interlocked.Increment(ref _nextId);
        }

        Value = Math.Clamp(Value, Min, Max);
    }

    private async Task SetValueFromPosition(double position)
    {
        if (!IsInteractive)
        {
            return;
        }

        var value = Min + position * (Max - Min);
        var stepped = Math.Round(value / Step) * Step;
        stepped = Math.Clamp(stepped, Min, Max);
        if (Value != stepped)
        {
            Value = stepped;
            await ValueChanged.InvokeAsync(Value);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
