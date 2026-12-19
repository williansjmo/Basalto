using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Basalto.Core.Controls;
using Basalto.Core.Data;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A read-only data grid with pagination, sorting and selection.
/// </summary>
[TemplatePart(Name = "PART_DataGrid", Type = typeof(DataGrid))]
public class DataGrid : System.Windows.Controls.DataGrid
{
    static DataGrid()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DataGrid), new FrameworkPropertyMetadata(typeof(DataGrid)));
    }

    /// <summary>Gets or sets the page size.</summary>
    public int PageSize
    {
        get => (int)GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    /// <summary>Identifies the <see cref="PageSize"/> dependency property.</summary>
    public static readonly DependencyProperty PageSizeProperty =
        DependencyProperty.Register(nameof(PageSize), typeof(int), typeof(DataGrid),
            new FrameworkPropertyMetadata(25, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the current page index (zero-based).</summary>
    public int CurrentPage
    {
        get => (int)GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    /// <summary>Identifies the <see cref="CurrentPage"/> dependency property.</summary>
    public static readonly DependencyProperty CurrentPageProperty =
        DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(DataGrid),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender, OnCurrentPageChanged));

    private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DataGrid grid)
        {
            grid.RefreshPagination();
        }
    }

    /// <summary>Gets or sets the total count of items (for pagination).</summary>
    public int? TotalCount
    {
        get => (int?)GetValue(TotalCountProperty);
        set => SetValue(TotalCountProperty, value);
    }

    /// <summary>Identifies the <see cref="TotalCount"/> dependency property.</summary>
    public static readonly DependencyProperty TotalCountProperty =
        DependencyProperty.Register(nameof(TotalCount), typeof(int?), typeof(DataGrid),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the accessible label for the grid.</summary>
    public string? AriaLabel
    {
        get => (string?)GetValue(AriaLabelProperty);
        set => SetValue(AriaLabelProperty, value);
    }

    /// <summary>Identifies the <see cref="AriaLabel"/> dependency property.</summary>
    public static readonly DependencyProperty AriaLabelProperty =
        DependencyProperty.Register(nameof(AriaLabel), typeof(string), typeof(DataGrid),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    private void RefreshPagination()
    {
        // TODO: Implement pagination logic
    }
}
