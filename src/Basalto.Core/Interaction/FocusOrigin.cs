namespace Basalto.Core.Interaction;

/// <summary>
/// Input modality that moved focus to a control. Determines whether the focus ring is shown.
/// </summary>
public enum FocusOrigin
{
    /// <summary>Focus came from a pointer, touch or pen interaction.</summary>
    Pointer,

    /// <summary>Focus came from keyboard navigation or activation.</summary>
    Keyboard,

    /// <summary>Focus was moved programmatically or by the host framework.</summary>
    Programmatic,
}

/// <summary>
/// Rules that map a <see cref="FocusOrigin"/> to focus-ring visibility.
/// </summary>
public static class FocusOriginExtensions
{
    /// <summary>
    /// Returns whether focus acquired through <paramref name="origin"/> should show the focus ring.
    /// Only keyboard focus shows it, matching CSS <c>:focus-visible</c> for pointer and programmatic focus.
    /// </summary>
    /// <param name="origin">Origin of the focus change.</param>
    /// <returns><see langword="true"/> for <see cref="FocusOrigin.Keyboard"/>; otherwise <see langword="false"/>.</returns>
    public static bool ShowsFocusRing(this FocusOrigin origin) => origin == FocusOrigin.Keyboard;
}
