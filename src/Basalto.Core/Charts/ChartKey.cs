namespace Basalto.Core.Charts;

/// <summary>
/// Keys interpreted by <see cref="ChartKeyboardNavigator"/> to move the active chart point.
/// </summary>
public enum ChartKey
{
    /// <summary>Moves to the previous point in the current series.</summary>
    Left,

    /// <summary>Moves to the next point in the current series.</summary>
    Right,

    /// <summary>Moves to the previous series, keeping the point index when possible.</summary>
    Up,

    /// <summary>Moves to the next series, keeping the point index when possible.</summary>
    Down,

    /// <summary>Moves to the first point of the current series.</summary>
    Home,

    /// <summary>Moves to the last point of the current series.</summary>
    End,
}
