using System.Windows;
using Basalto.Gallery.Shared;

namespace Basalto.Gallery.Wpf;

public partial class MainWindow : Window
{
    private static readonly ThemeOption[] ThemeOptions =
    [
        new("Claro", "/Basalto.Wpf;component/Themes/Generated/Light.xaml"),
        new("Oscuro", "/Basalto.Wpf;component/Themes/Generated/Dark.xaml"),
        new("Alto contraste", "/Basalto.Wpf;component/Themes/Generated/HighContrast.xaml"),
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
        SelectedMeta.Text = $"Control {control.Number} · Planificado para {control.Milestone}";
        SelectedSummary.Text = control.Summary;
    }

    private sealed record ThemeOption(string Label, string Source);
}
