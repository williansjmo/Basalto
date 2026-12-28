using System.Windows;
using Basalto.Core.Theming;
using Basalto.Gallery.Shared;
using Basalto.Gallery.Wpf.Demos;
using Basalto.Wpf;

namespace Basalto.Gallery.Wpf;

public partial class MainWindow : Window
{
    private static readonly ThemeOption[] ThemeOptions =
    [
        new("Claro", "/Basalto.Wpf;component/Themes/Generated/Light.xaml", ThemeCatalog.Light),
        new("Oscuro", "/Basalto.Wpf;component/Themes/Generated/Dark.xaml", ThemeCatalog.Dark),
        new("Alto contraste", "/Basalto.Wpf;component/Themes/Generated/HighContrast.xaml", ThemeCatalog.HighContrast),
    ];

    public MainWindow()
    {
        InitializeComponent();

        ThemeSelector.ItemsSource = ThemeOptions;
        ThemeSelector.SelectedIndex = 0;
        ThemeSelector.SelectionChanged += (_, _) => ApplyTheme();

        ControlList.ItemsSource = GalleryCatalog.Controls;
        ControlList.SelectionChanged += (_, _) => ShowSelectedControl();
        ControlList.SelectedIndex = 0;
    }

    private void ApplyTheme()
    {
        if (ThemeSelector.SelectedItem is not ThemeOption option || Application.Current is null)
        {
            return;
        }

        BasaltoTheme.Current = option.Theme;

        ResourceDictionary resources = Application.Current.Resources;
        resources.MergedDictionaries.Clear();
        resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri(option.Source, UriKind.Relative),
        });
    }

    private void ShowSelectedControl()
    {
        if (ControlList.SelectedItem is not GalleryControl control)
        {
            return;
        }

        SelectedName.Text = control.Name;
        SelectedMeta.Text = $"Control {control.Number}";
        SelectedSummary.Text = control.Summary;
        DemoHost.Content = CreateDemo(control.Slug);
    }

    private static object CreateDemo(string slug) => slug switch
    {
        "button" => new ButtonDemo(),
        "icon-button" => new IconButtonDemo(),
        "toggle-button" => new ToggleButtonDemo(),
        "text-box" => new TextBoxDemo(),
        "check-box" => new CheckBoxDemo(),
        "radio-button" => new RadioButtonDemo(),
        "toggle-switch" => new ToggleSwitchDemo(),
        "combo-box" => new ComboBoxDemo(),
        "card" => new CardDemo(),
        "badge" => new BadgeDemo(),
        "progress-bar" => new ProgressBarDemo(),
        "progress-ring" => new ProgressRingDemo(),
        "info-bar" => new InfoBarDemo(),
        "data-grid" => new DataGridDemo(),
        "chart" => new ChartDemo(),
        "donut-chart" => new DonutChartDemo(),
        "sparkline" => new SparklineDemo(),
        "date-picker" => new DatePickerDemo(),
        "tabs" => new TabsDemo(),
        "tree-view" => new TreeViewDemo(),
        "time-picker" => new TimePickerDemo(),
        "color-picker" => new ColorPickerDemo(),
        "slider" => new SliderDemo(),
        "rating" => new RatingDemo(),
        "file-input" => new FileInputDemo(),
        "dialog" => new DialogDemo(),
        "notification" => new NotificationDemo(),
        _ => new PlaceholderDemo(),
    };

    public sealed record ThemeOption(string Label, string Source, Theme Theme)
    {
        /// <inheritdoc />
        public override string ToString() => Label;
    }
}
