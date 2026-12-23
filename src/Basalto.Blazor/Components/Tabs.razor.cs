using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A tab bar with an active tab indicator and optional content area.
/// </summary>
public partial class Tabs : IDisposable
{
    /// <summary>Gets or sets the tabs to display, as <c>(Key, Label)</c> pairs.</summary>
    [Parameter]
    public IReadOnlyList<(string Key, string Label)> Items { get; set; } = [];

    /// <summary>Gets or sets the active tab key.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the active tab changes.</summary>
    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>Gets or sets the content rendered for the active tab, receiving its key.</summary>
    [Parameter]
    public RenderFragment<string>? Content { get; set; }

    /// <summary>Gets or sets whether the tabs are stacked vertically.</summary>
    [Parameter]
    public bool Vertical { get; set; }

    /// <summary>Gets or sets whether the tabs are disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string? ActiveValue => string.IsNullOrEmpty(Value) && Items.Count > 0 ? Items[0].Key : Value;

    private string WrapperCssClass =>
        $"bsl-tabs bsl-tabs--{(Vertical ? "vertical" : "horizontal")}" + (Disabled ? " bsl-tabs--disabled" : "");

    private string ListCssClass => Vertical ? "bsl-tabs__list--vertical" : "bsl-tabs__list";

    private string TabCssClass(string key)
    {
        var isActive = Equals(key, ActiveValue);
        return $"bsl-tabs__tab{(isActive ? " bsl-tabs__tab--active" : "")}" + (Disabled ? " bsl-tabs__tab--disabled" : "");
    }

    private async Task SelectAsync(string key)
    {
        if (Disabled || Equals(key, Value))
        {
            return;
        }

        await ValueChanged.InvokeAsync(key);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
