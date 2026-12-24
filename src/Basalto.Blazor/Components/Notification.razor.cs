using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A notification toast with title, message, optional actions and Basalto theming.
/// </summary>
public partial class Notification : IDisposable
{
    private const string DefaultInputId = "bsl-notification";

    /// <summary>Gets or sets whether the notification is visible.</summary>
    [Parameter]
    public bool IsOpen { get; set; }

    /// <summary>Gets or sets the callback invoked when the open state changes.</summary>
    [Parameter]
    public EventCallback<bool> IsOpenChanged { get; set; }

    /// <summary>Gets or sets the notification title.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Gets or sets the notification message.</summary>
    [Parameter]
    public string? Message { get; set; }

    /// <summary>Gets or sets the confirm button label.</summary>
    [Parameter]
    public string? ConfirmText { get; set; }

    /// <summary>Gets or sets the callback invoked when the confirm button is clicked.</summary>
    [Parameter]
    public EventCallback<bool> OnConfirm { get; set; }

    /// <summary>Gets or sets the cancel button label.</summary>
    [Parameter]
    public string? CancelText { get; set; }

    /// <summary>Gets or sets the callback invoked when the cancel button is clicked.</summary>
    [Parameter]
    public EventCallback<bool> OnCancel { get; set; }

    /// <summary>Gets or sets whether the notification can be dismissed.</summary>
    [Parameter]
    public bool Closable { get; set; } = true;

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds.</summary>
    [Parameter]
    public int Timeout { get; set; } = 5000;

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => $"{DefaultInputId}-{_instanceId}";
    private static int _nextId;
    private int _instanceId;

    private string WrapperCssClass =>
        $"bsl-notification-wrapper" + (IsOpen ? " bsl-notification-wrapper--open" : "");

    private bool _dismissed;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_instanceId == 0)
        {
            _instanceId = System.Threading.Interlocked.Increment(ref _nextId);
        }

        if (IsOpen && !_dismissed)
        {
            _ = AutoDismissAsync();
        }
    }

    private async Task AutoDismissAsync()
    {
        await Task.Delay(Timeout);
        if (IsOpen && Closable)
        {
            await CloseAsync();
        }
    }

    private async Task OnConfirmClick()
    {
        if (!IsOpen) return;
        await OnConfirm.InvokeAsync(true);
        await CloseAsync();
    }

    private async Task OnCancelClick()
    {
        if (!IsOpen) return;
        await OnCancel.InvokeAsync(false);
        await CloseAsync();
    }

    private async Task OnCloseClick()
    {
        if (!IsOpen || !Closable) return;
        await CloseAsync();
    }

    private async Task CloseAsync()
    {
        if (_dismissed) return;
        _dismissed = true;
        IsOpen = false;
        await IsOpenChanged.InvokeAsync(false);
    }

    /// <summary>Opens the notification.</summary>
    public Task OpenAsync()
    {
        IsOpen = true;
        _dismissed = false;
        _ = AutoDismissAsync();
        return IsOpenChanged.InvokeAsync(true);
    }

    /// <summary>Closes the notification.</summary>
    public Task CloseDialogAsync() => CloseAsync();

    /// <inheritdoc />
    public void Dispose()
    {
        _dismissed = true;
    }
}
