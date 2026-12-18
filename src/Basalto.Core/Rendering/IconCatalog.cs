using System.Diagnostics.CodeAnalysis;

namespace Basalto.Core.Rendering;

/// <summary>
/// Built-in, originally authored 24×24 outline icons shipped with Basalto. Names are stable
/// kebab-case identifiers used by controls and markup.
/// </summary>
public static class IconCatalog
{
    private static readonly IconData CheckIcon = new("check", "M5 12.5l4.5 4.5L19 7.5");
    private static readonly IconData CloseIcon = new("close", "M6 6l12 12M18 6L6 18");
    private static readonly IconData ChevronDownIcon = new("chevron-down", "M6 9l6 6 6-6");
    private static readonly IconData ChevronUpIcon = new("chevron-up", "M6 15l6-6 6 6");
    private static readonly IconData ChevronLeftIcon = new("chevron-left", "M15 6l-6 6 6 6");
    private static readonly IconData ChevronRightIcon = new("chevron-right", "M9 6l6 6-6 6");
    private static readonly IconData SearchIcon = new("search", "M10.5 4a6.5 6.5 0 1 0 0 13a6.5 6.5 0 1 0 0-13M15.5 15.5L20 20");
    private static readonly IconData InfoIcon = new("info", "M12 3a9 9 0 1 0 0 18a9 9 0 1 0 0-18M12 11L12 16M12 8L12.01 8");
    private static readonly IconData WarningIcon = new("warning", "M12 4l8.5 15h-17zM12 10L12 14M12 16.5L12.01 16.5");
    private static readonly IconData ErrorIcon = new("error", "M12 3a9 9 0 1 0 0 18a9 9 0 1 0 0-18M9 9l6 6M15 9l-6 6");
    private static readonly IconData MenuIcon = new("menu", "M4 7h16M4 12h16M4 17h16");
    private static readonly IconData PlusIcon = new("plus", "M12 5L12 19M5 12L19 12");
    private static readonly IconData MinusIcon = new("minus", "M5 12L19 12");
    private static readonly IconData MoreHorizontalIcon = new("more-horizontal", "M5 12L5.01 12M12 12L12.01 12M19 12L19.01 12");

    private static readonly IconData[] Icons =
    [
        CheckIcon,
        CloseIcon,
        ChevronDownIcon,
        ChevronUpIcon,
        ChevronLeftIcon,
        ChevronRightIcon,
        SearchIcon,
        InfoIcon,
        WarningIcon,
        ErrorIcon,
        MenuIcon,
        PlusIcon,
        MinusIcon,
        MoreHorizontalIcon,
    ];

    private static readonly IReadOnlyList<IconData> ReadOnlyIcons = Array.AsReadOnly(Icons);

    /// <summary>Gets all built-in icons in catalog order.</summary>
    public static IReadOnlyList<IconData> All => ReadOnlyIcons;

    /// <summary>Gets the checkmark icon.</summary>
    public static IconData Check => CheckIcon;

    /// <summary>Gets the close (dismiss) icon.</summary>
    public static IconData Close => CloseIcon;

    /// <summary>Gets the downward chevron icon.</summary>
    public static IconData ChevronDown => ChevronDownIcon;

    /// <summary>Gets the upward chevron icon.</summary>
    public static IconData ChevronUp => ChevronUpIcon;

    /// <summary>Gets the left chevron icon.</summary>
    public static IconData ChevronLeft => ChevronLeftIcon;

    /// <summary>Gets the right chevron icon.</summary>
    public static IconData ChevronRight => ChevronRightIcon;

    /// <summary>Gets the search (magnifier) icon.</summary>
    public static IconData Search => SearchIcon;

    /// <summary>Gets the information icon.</summary>
    public static IconData Info => InfoIcon;

    /// <summary>Gets the warning icon.</summary>
    public static IconData Warning => WarningIcon;

    /// <summary>Gets the error icon.</summary>
    public static IconData Error => ErrorIcon;

    /// <summary>Gets the menu (hamburger) icon.</summary>
    public static IconData Menu => MenuIcon;

    /// <summary>Gets the plus icon.</summary>
    public static IconData Plus => PlusIcon;

    /// <summary>Gets the minus icon.</summary>
    public static IconData Minus => MinusIcon;

    /// <summary>Gets the horizontal ellipsis (more) icon.</summary>
    public static IconData MoreHorizontal => MoreHorizontalIcon;

    /// <summary>
    /// Looks up a built-in icon by its stable name.
    /// </summary>
    /// <param name="name">Icon name.</param>
    /// <returns>The matching icon, or <see langword="null"/> when no built-in icon has that name.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="name"/> is null.</exception>
    public static IconData? Find(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        foreach (IconData icon in Icons)
        {
            if (string.Equals(icon.Name, name, StringComparison.Ordinal))
            {
                return icon;
            }
        }

        return null;
    }

    /// <summary>
    /// Tries to look up a built-in icon by its stable name.
    /// </summary>
    /// <param name="name">Icon name.</param>
    /// <param name="icon">Receives the matching icon when found; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the icon exists; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="name"/> is null.</exception>
    public static bool TryGet(string name, [NotNullWhen(true)] out IconData? icon)
    {
        icon = Find(name);
        return icon is not null;
    }
}
