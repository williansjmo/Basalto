namespace Basalto.Core.Motion;

/// <summary>
/// Whether animations should play or be reduced to their final value.
/// </summary>
public enum MotionPreference
{
    /// <summary>Animations play normally.</summary>
    Full,

    /// <summary>Animations are skipped and resolve immediately to their final value (CSS <c>prefers-reduced-motion: reduce</c>).</summary>
    Reduced,
}
