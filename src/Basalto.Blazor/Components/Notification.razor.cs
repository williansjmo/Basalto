using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// A notification toast with severity styling, title, message, optional actions, auto-dismiss and Basalto theming.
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

    /// <summary>Gets or sets the notification severity. Defaults to <see cref="InfoBarSeverity.Informational"/>.</summary>
    [Parameter]
    public InfoBarSeverity Severity { get; set; } = InfoBarSeverity.Informational;

    /// <summary>Gets or sets the notification title.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Gets or sets the notification message.</summary>
    [Parameter]
    public string? Message { get; set; }

    /// <summary>Gets or sets the confirm button label.</summary>
    [Parameter]
    public string? ConfirmText { get; set; } = "Aceptar";

    /// <summary>Gets or sets the callback invoked when the confirm button is clicked.</summary>
    [Parameter]
    public EventCallback<bool> OnConfirm { get; set; }

    /// <summary>Gets or sets the cancel button label.</summary>
    [Parameter]
    public string? CancelText { get; set; } = "Cancelar";

    /// <summary>Gets or sets the callback invoked when the cancel button is clicked.</summary>
    [Parameter]
    public EventCallback<bool> OnCancel { get; set; }

    /// <summary>Gets or sets whether the notification can be dismissed with the close button.</summary>
    [Parameter]
    public bool Closable { get; set; } = true;

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds. A value of zero or less keeps the notification open.</summary>
    [Parameter]
    public int Timeout { get; set; } = 5000;

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => $"{DefaultInputId}-{_instanceId}";
    private static int _nextId;
    private int _instanceId;
    private CancellationTokenSource? _timerCts;
    private bool _dismissed;
    private bool _wasOpen;
    private bool _pointerOver;
    private int _lastTimeout;

    private string WrapperCssClass =>
        "bsl-notification-wrapper" + (IsOpen ? " bsl-notification-wrapper--open" : "");

    private string BodyCssClass => "bsl-notification__body bsl-notification__body--" + SeverityModifier(Severity);

    private string Role => Severity == InfoBarSeverity.Error ? "alert" : "status";

    private string AriaLive => Severity == InfoBarSeverity.Error ? "assertive" : "polite";

    private bool HasContent => !string.IsNullOrEmpty(Title) || !string.IsNullOrEmpty(Message);

    /// <summary>Gets a value indicating whether at least one action button is visible.</summary>
    public bool HasActions => ShowConfirm || ShowCancel;

    private bool ShowConfirm => !string.IsNullOrEmpty(ConfirmText);

    private bool ShowCancel => !string.IsNullOrEmpty(CancelText);

    private IconData SeverityIcon => Severity switch
    {
        InfoBarSeverity.Informational => IconCatalog.Info,
        InfoBarSeverity.Success => IconCatalog.Check,
        InfoBarSeverity.Warning => IconCatalog.Warning,
        InfoBarSeverity.Error => IconCatalog.Error,
        _ => throw new ArgumentOutOfRangeException(nameof(Severity), Severity, "Unknown notification severity."),
    };

    private static string SeverityModifier(InfoBarSeverity severity) => severity switch
    {
        InfoBarSeverity.Informational => "informational",
        InfoBarSeverity.Success => "success",
        InfoBarSeverity.Warning => "warning",
        InfoBarSeverity.Error => "error",
        _ => throw new ArgumentOutOfRangeException(nameof(severity), severity, "Unknown notification severity."),
    };

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_instanceId == 0)
        {
            _instanceId = System.Threading.Interlocked.Increment(ref _nextId);
        }

        if (IsOpen)
        {
            if (!_wasOpen)
            {
                _dismissed = false;
                _pointerOver = false;
                _lastTimeout = Timeout;
                StartTimer();
            }
            else if (Timeout != _lastTimeout)
            {
                _lastTimeout = Timeout;
                StartTimer();
            }
        }
        else
        {
            CancelTimer();
        }

        _wasOpen = IsOpen;
    }

    private void StartTimer()
    {
        CancelTimer();
        if (!IsOpen || _dismissed || _pointerOver || Timeout <= 0)
        {
            return;
        }

        var cts = new CancellationTokenSource();
        _timerCts = cts;
        _ = AutoDismissAsync(Timeout, cts.Token);
    }

    private void CancelTimer()
    {
        if (_timerCts is null)
        {
            return;
        }

        _timerCts.Cancel();
        _timerCts.Dispose();
        _timerCts = null;
    }

    private async Task AutoDismissAsync(int timeout, CancellationToken token)
    {
        try
        {
            await Task.Delay(timeout, token);
        }
        catch (TaskCanceledException)
        {
            return;
        }

        if (token.IsCancellationRequested)
        {
            return;
        }

        await InvokeAsync(async () =>
        {
            if (IsOpen && !_pointerOver)
            {
                await CloseAsync();
            }
        });
    }

    private void HandleMouseEnter()
    {
        _pointerOver = true;
        CancelTimer();
    }

    private void HandleMouseLeave()
    {
        _pointerOver = false;
        if (IsOpen && !_dismissed)
        {
            StartTimer();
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
        CancelTimer();
        IsOpen = false;
        _wasOpen = false;
        await IsOpenChanged.InvokeAsync(false);
    }

    /// <summary>Opens the notification and restarts the auto-dismiss timer.</summary>
    public Task OpenAsync()
    {
        _dismissed = false;
        _pointerOver = false;
        IsOpen = true;
        _wasOpen = true;
        _lastTimeout = Timeout;
        StartTimer();
        StateHasChanged();
        return IsOpenChanged.InvokeAsync(true);
    }

    /// <summary>Closes the notification.</summary>
    public Task CloseDialogAsync() => CloseAsync();

    /// <inheritdoc />
    public void Dispose()
    {
        _dismissed = true;
        CancelTimer();
        GC.SuppressFinalize(this);
    }
}
