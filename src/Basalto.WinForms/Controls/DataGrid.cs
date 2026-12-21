using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A read-only data grid with pagination, sorting and selection.
/// </summary>
[ToolboxItem(true)]
[Description("A read-only data grid with pagination, sorting and selection.")]
public class DataGrid : DataGridView
{
    private int pageSize = 25;
    private int currentPage;
    private int? totalCount;

    /// <summary>Gets or sets the page size.</summary>
    [Description("Gets or sets the page size.")]
    [DefaultValue(25)]
    public int PageSize
    {
        get => pageSize;
        set
        {
            if (pageSize != value && value > 0)
            {
                pageSize = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the current page index (zero-based).</summary>
    [Description("Gets or sets the current page index (zero-based).")]
    [DefaultValue(0)]
    public int CurrentPage
    {
        get => currentPage;
        set
        {
            if (currentPage != value && value >= 0)
            {
                currentPage = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the total count of items (for pagination).</summary>
    [Description("Gets or sets the total count of items (for pagination).")]
    [DefaultValue(null)]
    public int? TotalCount
    {
        get => totalCount;
        set
        {
            if (totalCount != value)
            {
                totalCount = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="DataGrid"/> class.</summary>
    public DataGrid()
    {
        ReadOnly = true;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToOrderColumns = false;
        AllowUserToResizeColumns = true;
        AllowUserToResizeRows = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        AutoGenerateColumns = true;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        BorderStyle = BorderStyle.None;
        BackgroundColor = BasaltoTheme.SurfaceBase;
        GridColor = BasaltoTheme.BorderSubtle;
        ColumnHeadersDefaultCellStyle.BackColor = BasaltoTheme.SurfaceSunken;
        ColumnHeadersDefaultCellStyle.ForeColor = BasaltoTheme.OnSurfacePrimary;
        ColumnHeadersDefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
        DefaultCellStyle.BackColor = BasaltoTheme.SurfaceBase;
        DefaultCellStyle.ForeColor = BasaltoTheme.OnSurfacePrimary;
        DefaultCellStyle.SelectionBackColor = BasaltoTheme.AccentDefault;
        DefaultCellStyle.SelectionForeColor = BasaltoTheme.OnAccent;
        EnableHeadersVisualStyles = false;
        RowHeadersVisible = false;
    }
}
