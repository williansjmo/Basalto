using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Renders and stacks the notifications published through <see cref="NotificationService"/>.
/// Place a single instance in the application layout.
/// </summary>
public partial class NotificationHost : IDisposable
{
    /// <summary>Gets or sets the notification service injected by the renderer.</summary>
    [Inject]
    public NotificationService Service { get; set; } = default!;

    private string HostCssClass => "bsl-notification-host bsl-notification-host--" + PositionModifier(Service.Position);

    private static string PositionModifier(NotificationPosition position) => position switch
    {
        NotificationPosition.TopLeft => "top-left",
        NotificationPosition.TopRight => "top-right",
        NotificationPosition.BottomLeft => "bottom-left",
        NotificationPosition.BottomRight => "bottom-right",
        _ => throw new ArgumentOutOfRangeException(nameof(position), position, "Unknown notification position."),
    };

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        Service.Changed += HandleChanged;
    }

    private void HandleChanged()
    {
        _ = InvokeAsync(StateHasChanged);
    }

    private Task HandleClosedAsync(NotificationMessage message, bool isOpen)
    {
        if (!isOpen)
        {
            Service.Remove(message);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Service.Changed -= HandleChanged;
        GC.SuppressFinalize(this);
    }
}
