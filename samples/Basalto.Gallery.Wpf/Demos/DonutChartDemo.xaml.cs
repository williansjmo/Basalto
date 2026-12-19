using System.Windows.Controls;
using Basalto.Wpf.Controls;

namespace Basalto.Gallery.Wpf.Demos;

public partial class DonutChartDemo : UserControl
{
    public DonutChartDemo()
    {
        InitializeComponent();

        MarketChart.Slices =
        [
            new DonutSlice { Label = "Producto A", Value = 45 },
            new DonutSlice { Label = "Producto B", Value = 25 },
            new DonutSlice { Label = "Producto C", Value = 18 },
            new DonutSlice { Label = "Otros", Value = 12 },
        ];

        GapChart.Slices =
        [
            new DonutSlice { Label = "Web", Value = 40 },
            new DonutSlice { Label = "Móvil", Value = 35 },
            new DonutSlice { Label = "Tienda", Value = 25 },
        ];
    }
}
