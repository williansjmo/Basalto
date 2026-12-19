using System.Windows.Controls;
using Basalto.Wpf.Controls;

namespace Basalto.Gallery.Wpf.Demos;

public partial class ChartDemo : UserControl
{
    public ChartDemo()
    {
        InitializeComponent();

        LineChart.Series =
        [
            new ChartSeries
            {
                Name = "2024",
                Points =
                [
                    new ChartPoint { X = 1, Y = 65 },
                    new ChartPoint { X = 2, Y = 59 },
                    new ChartPoint { X = 3, Y = 80 },
                    new ChartPoint { X = 4, Y = 81 },
                    new ChartPoint { X = 5, Y = 56 },
                    new ChartPoint { X = 6, Y = 72 },
                ],
            },
            new ChartSeries
            {
                Name = "2023",
                Points =
                [
                    new ChartPoint { X = 1, Y = 28 },
                    new ChartPoint { X = 2, Y = 48 },
                    new ChartPoint { X = 3, Y = 40 },
                    new ChartPoint { X = 4, Y = 19 },
                    new ChartPoint { X = 5, Y = 86 },
                    new ChartPoint { X = 6, Y = 27 },
                ],
            },
        ];

        ColumnChart.Series =
        [
            new ChartSeries
            {
                Name = "Ingresos",
                Points =
                [
                    new ChartPoint { X = 1, Y = 120 },
                    new ChartPoint { X = 2, Y = 190 },
                    new ChartPoint { X = 3, Y = 300 },
                    new ChartPoint { X = 4, Y = 250 },
                ],
            },
        ];
    }
}
