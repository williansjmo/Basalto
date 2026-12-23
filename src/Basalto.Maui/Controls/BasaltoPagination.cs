using System.Globalization;
using Basalto.Core.Controls;
using Basalto.Core.Data;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace Basalto.Maui.Controls;

/// <summary>
/// Reusable pagination control with first/previous/next/last buttons, numbered pages with ellipsis,
/// configurable page-size selector and a "Mostrando X–Y de Z" summary. Used as the footer of
/// <see cref="DataGrid"/> and available for independent use.
/// </summary>
public class BasaltoPagination : ContentView
{
    /// <summary>Identifies the <see cref="PageIndex"/> bindable property.</summary>
    public static readonly BindableProperty PageIndexProperty = BindableProperty.Create(
        nameof(PageIndex),
        typeof(int),
        typeof(BasaltoPagination),
        0,
        BindingMode.TwoWay,
        propertyChanged: OnPageIndexChanged);

    /// <summary>Identifies the <see cref="PageSize"/> bindable property.</summary>
    public static readonly BindableProperty PageSizeProperty = BindableProperty.Create(
        nameof(PageSize),
        typeof(int),
        typeof(BasaltoPagination),
        PaginationState.DefaultPageSize,
        BindingMode.TwoWay,
        propertyChanged: OnPageSizeChanged);

    /// <summary>Identifies the <see cref="TotalCount"/> bindable property.</summary>
    public static readonly BindableProperty TotalCountProperty = BindableProperty.Create(
        nameof(TotalCount),
        typeof(int?),
        typeof(BasaltoPagination),
        null,
        propertyChanged: OnTotalCountChanged);

    /// <summary>Identifies the <see cref="MaxVisiblePages"/> bindable property.</summary>
    public static readonly BindableProperty MaxVisiblePagesProperty = BindableProperty.Create(
        nameof(MaxVisiblePages),
        typeof(int),
        typeof(BasaltoPagination),
        PaginationState.DefaultMaxVisiblePages,
        propertyChanged: OnMaxVisiblePagesChanged);

    /// <summary>Identifies the <see cref="PageSizeOptions"/> bindable property.</summary>
    public static readonly BindableProperty PageSizeOptionsProperty = BindableProperty.Create(
        nameof(PageSizeOptions),
        typeof(IReadOnlyList<int>),
        typeof(BasaltoPagination),
        null,
        propertyChanged: OnRefreshPropertyChanged);

    /// <summary>Identifies the <see cref="HasNextPage"/> bindable property.</summary>
    public static readonly BindableProperty HasNextPageProperty = BindableProperty.Create(
        nameof(HasNextPage),
        typeof(bool?),
        typeof(BasaltoPagination),
        null,
        propertyChanged: OnRefreshPropertyChanged);

    /// <summary>Identifies the <see cref="ShowPageSizeSelector"/> bindable property.</summary>
    public static readonly BindableProperty ShowPageSizeSelectorProperty = BindableProperty.Create(
        nameof(ShowPageSizeSelector),
        typeof(bool),
        typeof(BasaltoPagination),
        true,
        propertyChanged: OnRefreshPropertyChanged);

    /// <summary>Identifies the <see cref="ShowSummary"/> bindable property.</summary>
    public static readonly BindableProperty ShowSummaryProperty = BindableProperty.Create(
        nameof(ShowSummary),
        typeof(bool),
        typeof(BasaltoPagination),
        true,
        propertyChanged: OnRefreshPropertyChanged);

    /// <summary>Identifies the <see cref="NavigationLabel"/> bindable property.</summary>
    public static readonly BindableProperty NavigationLabelProperty = BindableProperty.Create(
        nameof(NavigationLabel),
        typeof(string),
        typeof(BasaltoPagination),
        "Paginación",
        propertyChanged: OnRefreshPropertyChanged);

    /// <summary>Identifies the <see cref="PageSizeLabel"/> bindable property.</summary>
    public static readonly BindableProperty PageSizeLabelProperty = BindableProperty.Create(
        nameof(PageSizeLabel),
        typeof(string),
        typeof(BasaltoPagination),
        "Filas por página",
        propertyChanged: OnRefreshPropertyChanged);

    private static readonly int[] DefaultPageSizeOptions = [10, 25, 50, 100];

    private readonly VerticalStackLayout _root = new() { Spacing = 8 };
    private List<int> _pageSizeOptions = [.. DefaultPageSizeOptions];
    private bool _updating;
    private bool _refreshing;

    /// <summary>Initializes a new instance of the <see cref="BasaltoPagination"/> class.</summary>
    public BasaltoPagination()
    {
        Content = _root;
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Raised when the user navigates to another page.</summary>
    public event EventHandler<PaginationChangedEventArgs>? PageChanged;

    /// <summary>Raised when the user selects another page size. The page index resets to zero.</summary>
    public event EventHandler<PaginationChangedEventArgs>? PageSizeChanged;

    /// <summary>Gets or sets the zero-based current page index.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is negative.</exception>
    public int PageIndex
    {
        get => (int)GetValue(PageIndexProperty);
        set => SetValue(PageIndexProperty, value);
    }

    /// <summary>Gets or sets the number of rows per page. Defaults to 25.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not positive.</exception>
    public int PageSize
    {
        get => (int)GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the total number of rows, or <see langword="null"/> when unknown. The summary and numbered pages
    /// are hidden when unknown.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is negative.</exception>
    public int? TotalCount
    {
        get => (int?)GetValue(TotalCountProperty);
        set => SetValue(TotalCountProperty, value);
    }

    /// <summary>Gets or sets the maximum number of visible page entries (pages plus ellipsis markers). Defaults to 7; minimum is 5.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is below <see cref="PaginationState.MinimumMaxVisiblePages"/>.</exception>
    public int MaxVisiblePages
    {
        get => (int)GetValue(MaxVisiblePagesProperty);
        set => SetValue(MaxVisiblePagesProperty, value);
    }

    /// <summary>Gets or sets the page sizes offered by the selector. Defaults to 10, 25, 50 and 100. The current page size is always included.</summary>
    public IReadOnlyList<int>? PageSizeOptions
    {
        get => (IReadOnlyList<int>?)GetValue(PageSizeOptionsProperty);
        set => SetValue(PageSizeOptionsProperty, value);
    }

    /// <summary>
    /// Gets or sets an explicit next-page availability used when <see cref="TotalCount"/> is unknown. When
    /// <see langword="null"/>, availability is derived from <see cref="TotalCount"/>.
    /// </summary>
    public bool? HasNextPage
    {
        get => (bool?)GetValue(HasNextPageProperty);
        set => SetValue(HasNextPageProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the page-size selector is shown. Defaults to <see langword="true"/>.</summary>
    public bool ShowPageSizeSelector
    {
        get => (bool)GetValue(ShowPageSizeSelectorProperty);
        set => SetValue(ShowPageSizeSelectorProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the range summary is shown. Defaults to <see langword="true"/>.</summary>
    public bool ShowSummary
    {
        get => (bool)GetValue(ShowSummaryProperty);
        set => SetValue(ShowSummaryProperty, value);
    }

    /// <summary>Gets or sets the accessible label of the navigation region. Defaults to <c>Paginación</c>.</summary>
    public string NavigationLabel
    {
        get => (string)GetValue(NavigationLabelProperty);
        set => SetValue(NavigationLabelProperty, value);
    }

    /// <summary>Gets or sets the visible label of the page-size selector. Defaults to <c>Filas por página</c>.</summary>
    public string PageSizeLabel
    {
        get => (string)GetValue(PageSizeLabelProperty);
        set => SetValue(PageSizeLabelProperty, value);
    }

    internal void ApplyConfiguration(PaginationState state, bool? hasNextPage, IReadOnlyList<int>? pageSizeOptions)
    {
        ArgumentNullException.ThrowIfNull(state);
        _updating = true;
        try
        {
            if (PageIndex != state.PageIndex)
            {
                PageIndex = state.PageIndex;
            }

            if (PageSize != state.PageSize)
            {
                PageSize = state.PageSize;
            }

            if (TotalCount != state.TotalCount)
            {
                TotalCount = state.TotalCount;
            }

            if (MaxVisiblePages != state.MaxVisiblePages)
            {
                MaxVisiblePages = state.MaxVisiblePages;
            }

            if (!ReferenceEquals(PageSizeOptions, pageSizeOptions))
            {
                PageSizeOptions = pageSizeOptions;
            }

            if (HasNextPage != hasNextPage)
            {
                HasNextPage = hasNextPage;
            }
        }
        finally
        {
            _updating = false;
        }

        Refresh();
    }

    private void ApplyTheme() => Refresh();

    private void Refresh()
    {
        if (_refreshing)
        {
            return;
        }

        _refreshing = true;
        try
        {
            var state = new PaginationState(PageIndex, PageSize, TotalCount, MaxVisiblePages);
            if (state.PageIndex != PageIndex)
            {
                _updating = true;
                try
                {
                    PageIndex = state.PageIndex;
                }
                finally
                {
                    _updating = false;
                }
            }

            _pageSizeOptions = BuildPageSizeOptions(PageSizeOptions, state.PageSize);
            SemanticProperties.SetDescription(this, NavigationLabel);

            _root.Children.Clear();
            if (ShowSummary && state.TotalCount.HasValue)
            {
                _root.Children.Add(new Label
                {
                    Text = $"Mostrando {state.FirstItemNumber}\u2013{state.LastItemNumber} de {state.TotalCount}",
                    FontSize = 12,
                    TextColor = ThemeColors.OnSurfaceSecondary,
                });
            }

            var controls = new FlexLayout
            {
                Direction = FlexDirection.Row,
                Wrap = FlexWrap.Wrap,
                AlignItems = FlexAlignItems.Center,
                JustifyContent = FlexJustify.Start,
            };

            if (ShowPageSizeSelector)
            {
                controls.Children.Add(BuildPageSizeSelector(state.PageSize));
            }

            bool canPrevious = state.CanGoPrevious;
            bool canNext = HasNextPage ?? state.CanGoNext;
            bool canGoLast = state.CanGoNext;

            controls.Children.Add(CreateNavigationButton("«", "Primera página", canPrevious, () => NavigateTo(0)));
            controls.Children.Add(CreateNavigationButton("‹", "Página anterior", canPrevious, () => NavigateTo(state.PageIndex - 1)));

            foreach (int? entry in state.VisiblePages)
            {
                if (entry is int pageIndex)
                {
                    controls.Children.Add(pageIndex == state.PageIndex
                        ? CreateCurrentPage(pageIndex)
                        : CreatePageButton(pageIndex));
                }
                else
                {
                    controls.Children.Add(CreateEllipsis());
                }
            }

            controls.Children.Add(CreateNavigationButton("›", "Página siguiente", canNext, () => NavigateTo(state.PageIndex + 1)));
            controls.Children.Add(CreateNavigationButton("»", "Última página", canGoLast, () => NavigateTo(state.LastPageIndex ?? state.PageIndex)));

            _root.Children.Add(controls);
        }
        finally
        {
            _refreshing = false;
        }
    }

    private View BuildPageSizeSelector(int currentPageSize)
    {
        var picker = new Picker
        {
            ItemsSource = _pageSizeOptions.Select(static size => size.ToString(CultureInfo.InvariantCulture)).ToList(),
            SelectedIndex = _pageSizeOptions.IndexOf(currentPageSize),
            WidthRequest = 76,
            HeightRequest = 32,
            FontSize = 12,
            TextColor = ThemeColors.OnSurfacePrimary,
            BackgroundColor = ThemeColors.SurfaceRaised,
            Title = PageSizeLabel,
        };
        SemanticProperties.SetDescription(picker, PageSizeLabel);
        picker.SelectedIndexChanged += OnPageSizePickerChanged;

        var stack = new HorizontalStackLayout
        {
            Spacing = 6,
            Margin = new Thickness(0, 0, 12, 4),
            VerticalOptions = LayoutOptions.Center,
        };
        stack.Children.Add(new Label
        {
            Text = PageSizeLabel,
            FontSize = 12,
            TextColor = ThemeColors.OnSurfaceSecondary,
            VerticalTextAlignment = TextAlignment.Center,
        });
        stack.Children.Add(picker);
        return stack;
    }

    private static Button CreateNavigationButton(string glyph, string description, bool enabled, Action onClick)
    {
        var button = new Button
        {
            Text = glyph,
            Variant = ButtonVariant.Outline,
            Size = ButtonSize.Small,
            IsEnabled = enabled,
            Opacity = enabled ? 1 : 0.4,
            MinimumWidthRequest = 32,
            Padding = new Thickness(8, 4),
            Margin = new Thickness(0, 0, 4, 4),
        };
        SemanticProperties.SetDescription(button, description);
        button.Clicked += (_, _) => onClick();
        return button;
    }

    private Button CreatePageButton(int pageIndex)
    {
        var button = new Button
        {
            Text = (pageIndex + 1).ToString(CultureInfo.InvariantCulture),
            Variant = ButtonVariant.Ghost,
            Size = ButtonSize.Small,
            MinimumWidthRequest = 32,
            Padding = new Thickness(8, 4),
            Margin = new Thickness(0, 0, 4, 4),
        };
        SemanticProperties.SetDescription(button, $"Página {pageIndex + 1}");
        button.Clicked += (_, _) => NavigateTo(pageIndex);
        return button;
    }

    private View CreateCurrentPage(int pageIndex)
    {
        string text = (pageIndex + 1).ToString(CultureInfo.InvariantCulture);
        var current = new Border
        {
            BackgroundColor = ThemeColors.AccentContainer,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 6 },
            Padding = new Thickness(10, 6),
            Margin = new Thickness(0, 0, 4, 4),
            Content = new Label
            {
                Text = text,
                TextColor = ThemeColors.AccentOnContainer,
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                VerticalTextAlignment = TextAlignment.Center,
            },
        };
        SemanticProperties.SetDescription(current, $"Página {pageIndex + 1}, actual");
        return current;
    }

    private static View CreateEllipsis()
    {
        var ellipsis = new Label
        {
            Text = "\u2026",
            FontSize = 12,
            WidthRequest = 24,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            TextColor = ThemeColors.OnSurfaceSecondary,
            Margin = new Thickness(0, 0, 4, 4),
        };
        SemanticProperties.SetDescription(ellipsis, "Páginas intermedias");
        return ellipsis;
    }

    private void NavigateTo(int pageIndex)
    {
        if (_updating)
        {
            return;
        }

        var current = new PaginationState(PageIndex, PageSize, TotalCount, MaxVisiblePages);
        PaginationState next = current.GoToPage(pageIndex);
        if (next.PageIndex == current.PageIndex)
        {
            return;
        }

        _updating = true;
        try
        {
            PageIndex = next.PageIndex;
        }
        finally
        {
            _updating = false;
        }

        Refresh();
        PageChanged?.Invoke(this, new PaginationChangedEventArgs(next.PageIndex, next.PageSize));
    }

    private void OnPageSizePickerChanged(object? sender, EventArgs e)
    {
        if (_updating || sender is not Picker picker)
        {
            return;
        }

        int selectedIndex = picker.SelectedIndex;
        if (selectedIndex < 0 || selectedIndex >= _pageSizeOptions.Count)
        {
            return;
        }

        int size = _pageSizeOptions[selectedIndex];
        if (size == PageSize)
        {
            return;
        }

        var current = new PaginationState(PageIndex, PageSize, TotalCount, MaxVisiblePages);
        PaginationState next = current.WithPageSize(size);
        _updating = true;
        try
        {
            PageSize = next.PageSize;
            PageIndex = next.PageIndex;
        }
        finally
        {
            _updating = false;
        }

        Refresh();
        PageSizeChanged?.Invoke(this, new PaginationChangedEventArgs(next.PageIndex, next.PageSize));
    }

    private static List<int> BuildPageSizeOptions(IReadOnlyList<int>? configured, int currentPageSize)
    {
        IEnumerable<int> source = configured ?? DefaultPageSizeOptions;
        var sizes = new List<int>();
        foreach (int candidate in source)
        {
            if (candidate <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(PageSizeOptions),
                    candidate,
                    "Page size options must be greater than zero.");
            }

            if (!sizes.Contains(candidate))
            {
                sizes.Add(candidate);
            }
        }

        if (!sizes.Contains(currentPageSize))
        {
            sizes.Add(currentPageSize);
        }

        sizes.Sort();
        return sizes;
    }

    private static void OnPageIndexChanged(BindableObject bindable, object oldValue, object newValue)
    {
        int value = (int)newValue;
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageIndex), value, "Page index must be zero or greater.");
        }

        RefreshIfActive((BasaltoPagination)bindable);
    }

    private static void OnPageSizeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        int value = (int)newValue;
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), value, "Page size must be greater than zero.");
        }

        RefreshIfActive((BasaltoPagination)bindable);
    }

    private static void OnTotalCountChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (newValue is int total && total < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(TotalCount), total, "Total count cannot be negative.");
        }

        RefreshIfActive((BasaltoPagination)bindable);
    }

    private static void OnMaxVisiblePagesChanged(BindableObject bindable, object oldValue, object newValue)
    {
        int value = (int)newValue;
        if (value < PaginationState.MinimumMaxVisiblePages)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaxVisiblePages),
                value,
                $"At least {PaginationState.MinimumMaxVisiblePages} visible page entries are required.");
        }

        RefreshIfActive((BasaltoPagination)bindable);
    }

    private static void OnRefreshPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        RefreshIfActive((BasaltoPagination)bindable);
    }

    private static void RefreshIfActive(BasaltoPagination pagination)
    {
        if (!pagination._updating)
        {
            pagination.Refresh();
        }
    }
}

/// <summary>
/// Event data raised when the page index or page size changes in <see cref="BasaltoPagination"/>.
/// </summary>
public sealed class PaginationChangedEventArgs : EventArgs
{
    /// <summary>Initializes a new instance of the <see cref="PaginationChangedEventArgs"/> class.</summary>
    /// <param name="pageIndex">New zero-based page index.</param>
    /// <param name="pageSize">New number of rows per page.</param>
    public PaginationChangedEventArgs(int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
    }

    /// <summary>Gets the new zero-based page index.</summary>
    public int PageIndex { get; }

    /// <summary>Gets the new number of rows per page.</summary>
    public int PageSize { get; }
}
