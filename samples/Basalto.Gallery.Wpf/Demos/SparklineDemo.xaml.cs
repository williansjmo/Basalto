using System.Windows.Controls;
using Basalto.Wpf.Controls;

namespace Basalto.Gallery.Wpf.Demos;

public partial class SparklineDemo : UserControl
{
    public SparklineDemo()
    {
        InitializeComponent();

        double[] values = [4, 7, 3, 9, 6, 8, 5, 10, 7, 4, 6, 8];

        LineSpark.Values = values;
        AreaSpark.Values = values;
        ColumnSpark.Values = values;
    }
}
