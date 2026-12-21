using System.Collections.ObjectModel;
using System.Windows.Controls;
using Basalto.Wpf.Controls;

namespace Basalto.Gallery.Wpf.Demos;

public partial class DataGridDemo : UserControl
{
    private readonly ObservableCollection<OrderRow> _allRows;

    public DataGridDemo()
    {
        InitializeComponent();

        _allRows =
        [
            new("PED-1001", "Ana Torres", "Norte", 1250.50m),
            new("PED-1002", "Luis Méndez", "Centro", 890.00m),
            new("PED-1003", "Sofía Ramírez", "Sur", 2340.75m),
            new("PED-1004", "Carlos Ibáñez", "Norte", 450.25m),
            new("PED-1005", "Marta Soler", "Centro", 1780.00m),
            new("PED-1006", "Jorge Castillo", "Sur", 990.50m),
            new("PED-1007", "Elena Navarro", "Norte", 3200.00m),
            new("PED-1008", "Pedro Gómez", "Centro", 670.25m),
            new("PED-1009", "Lucía Ortega", "Sur", 1450.75m),
            new("PED-1010", "Diego Ruiz", "Norte", 2100.00m),
            new("PED-1011", "Carmen Vega", "Centro", 780.50m),
            new("PED-1012", "Andrés Molina", "Sur", 1990.25m),
        ];

        Grid.ItemsSource = _allRows.Take(5).ToList();
        Grid.PageSize = 5;
        Grid.TotalCount = _allRows.Count;
        UpdatePageInfo();
    }

    private void PreviousPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (Grid.CurrentPage > 0)
        {
            Grid.CurrentPage--;
            RefreshPage();
        }
    }

    private void NextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        int lastPage = (int)Math.Ceiling(_allRows.Count / (double)Grid.PageSize) - 1;
        if (Grid.CurrentPage < lastPage)
        {
            Grid.CurrentPage++;
            RefreshPage();
        }
    }

    private void RefreshPage()
    {
        Grid.ItemsSource = _allRows
            .Skip(Grid.CurrentPage * Grid.PageSize)
            .Take(Grid.PageSize)
            .ToList();
        UpdatePageInfo();
    }

    private void UpdatePageInfo()
    {
        int lastPage = (int)Math.Ceiling(_allRows.Count / (double)Grid.PageSize);
        PageInfo.Text = $"Página {Grid.CurrentPage + 1} de {lastPage}";
    }

    private sealed record OrderRow(string Id, string Customer, string Region, decimal Amount);
}
