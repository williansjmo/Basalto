using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A modal dialog with title, content, optional confirm/cancel actions and Basalto theming.
/// </summary>
public partial class Dialog : IDisposable
{
    private const string DefaultInputId = "bsl-dialog";

    /// <summary>Gets or sets whether the dialog is open.</summary>
    [Parameter]
    public bool IsOpen { get; set; }

    /// <summary>Gets or sets the callback invoked when the open state changes.</summary>
    [Parameter]
    public EventCallback<bool> IsOpenChanged { get; set; }

    /// <summary>Gets or sets the dialog title.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Gets or sets the dialog content.</summary>
    [Parameter]
    public RenderFragment? Content { get; set; }

    /// <summary>Gets or sets the dialog body supplied as child content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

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

    /// <summary>Gets or sets whether the dialog can be dismissed by clicking the overlay.</summary>
    [Parameter]
    public bool Closable { get; set; } = true;

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => $"{DefaultInputId}-{_instanceId}";
    private static int _nextId;
    private int _instanceId;

    private string WrapperCssClass =>
        $"bsl-dialog-wrapper" + (IsOpen ? " bsl-dialog-wrapper--open" : "");

    private string OverlayCssClass =>
        $"bsl-dialog__overlay" + (IsOpen ? " bsl-dialog__overlay--open" : "");

    private string DialogCssClass =>
        $"bsl-dialog" + (IsOpen ? " bsl-dialog--open" : "");

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_instanceId == 0)
        {
            _instanceId = System.Threading.Interlocked.Increment(ref _nextId);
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

    private async Task OnOverlayClick()
    {
        if (!IsOpen || !Closable) return;
        await CloseAsync();
    }

    private async Task OnEscapeKey(KeyboardEventArgs e)
    {
        if (!IsOpen || e.Key != "Escape") return;
        await CloseAsync();
    }

    private async Task CloseAsync()
    {
        IsOpen = false;
        await IsOpenChanged.InvokeAsync(false);
    }

    /// <summary>Opens the dialog.</summary>
    public Task OpenAsync()
    {
        IsOpen = true;
        return IsOpenChanged.InvokeAsync(true);
    }

    /// <summary>Closes the dialog.</summary>
    public Task CloseDialogAsync() => CloseAsync();

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
