using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Basalto.Core.Charts;
using Basalto.Core.Controls;
using Basalto.Core.Theming;
using Basalto.Gallery.Shared;
using Basalto.Maui;
using Basalto.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using BButton = Basalto.Maui.Controls.Button;
using BCheckBox = Basalto.Maui.Controls.CheckBox;
using BProgressBar = Basalto.Maui.Controls.ProgressBar;
using BRadioButton = Basalto.Maui.Controls.RadioButton;
using MauiButton = Microsoft.Maui.Controls.Button;
using MauiColor = Microsoft.Maui.Graphics.Color;

namespace Basalto.Gallery.Maui;

public sealed class MainPage : ContentPage
{
    private readonly Grid _root = new();
    private readonly Border _sidebar;
    private readonly Label _brandLabel;
    private readonly Label _subtitleLabel;
    private readonly Label _themeLabel;
    private readonly Border _compactBar;
    private readonly Picker _compactControlPicker;
    private readonly Picker _compactThemePicker;
    private readonly Label _titleLabel;
    private readonly Label _metaLabel;
    private readonly Label _summaryLabel;
    private readonly Picker _themePicker;
    private readonly VerticalStackLayout _navStack;
    private readonly ScrollView _contentScroll;
    private readonly ContentView _demoHost;
    private readonly Dictionary<string, MauiButton> _navButtons = new(StringComparer.Ordinal);
    private GalleryControl _selected = GalleryCatalog.Controls[0];
    private bool _compact;
    private bool _compactLayoutApplied;
    private bool _syncingSelectors;
    private bool _syncingThemes;
    private NotificationService? _notifications;

    public MainPage()
    {
        Title = "Galería de Basalto";

        _brandLabel = new Label
        {
            Text = "Basalto",
            FontSize = 24,
            FontAttributes = FontAttributes.Bold,
        };
        _subtitleLabel = new Label
        {
            Text = "Galería de controles .NET MAUI",
            FontSize = 13,
        };
        _themeLabel = new Label
        {
            Text = "Tema",
            FontSize = 12,
        };
        _themePicker = new Picker
        {
            FontSize = 14,
        };
        _navStack = new VerticalStackLayout
        {
            Spacing = 4,
        };

        var sidebarContent = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto),
            },
            RowSpacing = 12,
        };
        sidebarContent.Add(Column(4, _brandLabel, _subtitleLabel), 0, 0);
        sidebarContent.Add(new ScrollView { Content = _navStack }, 0, 1);
        sidebarContent.Add(Column(4, _themeLabel, _themePicker), 0, 2);

        _sidebar = new Border
        {
            Padding = new Thickness(16),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 0 },
            Content = sidebarContent,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill,
        };

        _titleLabel = new Label
        {
            FontSize = 26,
            FontAttributes = FontAttributes.Bold,
        };
        _metaLabel = new Label
        {
            FontSize = 13,
        };
        _summaryLabel = new Label
        {
            FontSize = 15,
            LineBreakMode = LineBreakMode.WordWrap,
        };
        _demoHost = new ContentView
        {
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Start,
        };

        _contentScroll = new ScrollView
        {
            Content = Column(16,
                _titleLabel,
                _metaLabel,
                _summaryLabel,
                _demoHost),
            Padding = new Thickness(16),
        };

        var compactBrand = new Label
        {
            Text = "Basalto",
            FontSize = 18,
            FontAttributes = FontAttributes.Bold,
            VerticalTextAlignment = TextAlignment.Center,
        };
        _compactControlPicker = new Picker
        {
            FontSize = 14,
            HorizontalOptions = LayoutOptions.Fill,
        };
        _compactThemePicker = new Picker
        {
            FontSize = 13,
            MaximumWidthRequest = 112,
        };
        var compactRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 8,
        };
        compactRow.Add(compactBrand, 0, 0);
        compactRow.Add(_compactControlPicker, 1, 0);
        compactRow.Add(_compactThemePicker, 2, 0);
        _compactBar = new Border
        {
            Padding = new Thickness(12, 6),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 0 },
            Content = compactRow,
            IsVisible = false,
        };
        _root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        _root.RowDefinitions.Add(new RowDefinition(GridLength.Star));
        _root.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(260)));
        _root.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        Grid.SetRowSpan(_sidebar, 2);
        _root.Add(_sidebar, 0, 0);
        Grid.SetRowSpan(_contentScroll, 2);
        _root.Add(_contentScroll, 1, 0);
        Grid.SetColumnSpan(_compactBar, 2);
        _root.Add(_compactBar, 0, 0);
        Content = _root;

        BuildNavigation();
        string[] controlNames = GalleryCatalog.Controls.Select(control => control.Name).ToList().ToArray();
        string[] themeLabels = GalleryCatalog.Themes.Select(theme => theme.Label).ToList().ToArray();
        string initialThemeValue = GalleryCatalog.NormalizeTheme(GalleryLaunchOptions.ThemeValue);
        int initialThemeIndex = 0;
        for (int i = 0; i < GalleryCatalog.Themes.Count; i++)
        {
            if (string.Equals(GalleryCatalog.Themes[i].Value, initialThemeValue, StringComparison.OrdinalIgnoreCase))
            {
                initialThemeIndex = i;
                break;
            }
        }

        _themePicker.ItemsSource = themeLabels.ToList();
        _themePicker.SelectedIndex = initialThemeIndex;
        _themePicker.SelectedIndexChanged += OnThemePickerChanged;
        _compactControlPicker.ItemsSource = controlNames.ToList();
        _compactControlPicker.SelectedIndex = 0;
        _compactControlPicker.SelectedIndexChanged += OnCompactControlPickerChanged;
        _compactThemePicker.ItemsSource = themeLabels.ToList();
        _compactThemePicker.SelectedIndex = initialThemeIndex;
        _compactThemePicker.SelectedIndexChanged += OnThemePickerChanged;

        BasaltoTheme.Current = ResolveTheme(initialThemeValue);
        ApplyTheme();
        SelectControl(GalleryCatalog.Find(GalleryLaunchOptions.ControlSlug) ?? GalleryCatalog.Controls[0]);
    }

    private static Theme ResolveTheme(string value) => value switch
    {
        "dark" => ThemeCatalog.Dark,
        "high-contrast" => ThemeCatalog.HighContrast,
        "light" => ThemeCatalog.Light,
        _ => Application.Current?.RequestedTheme == AppTheme.Dark
            ? ThemeCatalog.Dark
            : ThemeCatalog.Light,
    };

    /// <inheritdoc />
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        bool compact = width > 0 && width < 720;
        if (_compactLayoutApplied && compact == _compact)
        {
            return;
        }

        _compact = compact;
        _compactLayoutApplied = true;
        ApplyLayoutMode();
    }

    private void ApplyLayoutMode()
    {
        if (_compact)
        {
            _sidebar.IsVisible = false;
            _compactBar.IsVisible = true;
            _root.ColumnDefinitions[0].Width = GridLength.Star;
            _root.ColumnDefinitions[1].Width = 0;
            Grid.SetRow(_compactBar, 0);
            Grid.SetColumn(_compactBar, 0);
            Grid.SetColumnSpan(_compactBar, 2);
            Grid.SetRow(_contentScroll, 1);
            Grid.SetColumn(_contentScroll, 0);
            Grid.SetColumnSpan(_contentScroll, 2);
            Grid.SetRowSpan(_contentScroll, 1);
            _contentScroll.Padding = new Thickness(16, 12);
            _contentScroll.BackgroundColor = Token("color.surface.base");
        }
        else
        {
            _sidebar.IsVisible = true;
            _compactBar.IsVisible = false;
            _root.ColumnDefinitions[0].Width = new GridLength(260);
            _root.ColumnDefinitions[1].Width = GridLength.Star;
            Grid.SetRow(_sidebar, 0);
            Grid.SetColumn(_sidebar, 0);
            Grid.SetColumnSpan(_sidebar, 1);
            Grid.SetRowSpan(_sidebar, 2);
            Grid.SetRow(_contentScroll, 0);
            Grid.SetColumn(_contentScroll, 1);
            Grid.SetColumnSpan(_contentScroll, 1);
            Grid.SetRowSpan(_contentScroll, 2);
            _contentScroll.Padding = new Thickness(32, 24);
            _contentScroll.BackgroundColor = Token("color.surface.base");
        }
    }

    private void OnCompactControlPickerChanged(object? sender, EventArgs e)
    {
        if (_syncingSelectors || _compactControlPicker.SelectedIndex < 0 || _compactControlPicker.SelectedIndex >= GalleryCatalog.Controls.Count)
        {
            return;
        }

        SelectControl(GalleryCatalog.Controls[_compactControlPicker.SelectedIndex]);
    }

    private static MauiColor Token(string token) => BasaltoTheme.ResolveToken(token);

    private static Label Text(string value, double fontSize = 14, bool bold = false) => new()
    {
        Text = value,
        FontSize = fontSize,
        FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
        TextColor = Token("color.onSurface.primary"),
    };

    private static Label Caption(string value) => new()
    {
        Text = value,
        FontSize = 12,
        TextColor = Token("color.onSurface.secondary"),
    };

    private static VerticalStackLayout Column(double spacing, params View[] children)
    {
        var stack = new VerticalStackLayout { Spacing = spacing };
        foreach (View child in children)
        {
            stack.Children.Add(child);
        }

        return stack;
    }

    private static FlexLayout Wrap(double spacing, params View[] children)
    {
        var layout = new FlexLayout
        {
            Direction = FlexDirection.Row,
            Wrap = FlexWrap.Wrap,
            AlignItems = FlexAlignItems.Center,
            JustifyContent = FlexJustify.Start,
        };

        foreach (View child in children)
        {
            child.Margin = new Thickness(0, 0, spacing, spacing);
            layout.Children.Add(child);
        }

        return layout;
    }

    private void BuildNavigation()
    {
        foreach (GalleryControl control in GalleryCatalog.Controls)
        {
            GalleryControl captured = control;
            var button = new MauiButton
            {
                Text = control.Name,
                FontSize = 14,
                CornerRadius = 6,
                Padding = new Thickness(10, 6),
                MinimumHeightRequest = 0,
                HorizontalOptions = LayoutOptions.Fill,
            };
            button.Clicked += (_, _) => SelectControl(captured);
            _navButtons[control.Slug] = button;
            _navStack.Children.Add(button);
        }
    }

    private void ApplyTheme()
    {
        MauiColor surfaceBase = Token("color.surface.base");
        BackgroundColor = surfaceBase;
        _root.BackgroundColor = surfaceBase;
        _sidebar.BackgroundColor = Token("color.surface.raised");
        _sidebar.Stroke = new SolidColorBrush(Token("color.border.subtle"));
        _contentScroll.BackgroundColor = surfaceBase;

        _brandLabel.TextColor = Token("color.onSurface.primary");
        _subtitleLabel.TextColor = Token("color.onSurface.secondary");
        _themeLabel.TextColor = Token("color.onSurface.secondary");
        _themePicker.TextColor = Token("color.onSurface.primary");
        _themePicker.TitleColor = Token("color.onSurface.secondary");
        _themePicker.BackgroundColor = surfaceBase;
        _compactBar.BackgroundColor = Token("color.surface.raised");
        _compactBar.Stroke = new SolidColorBrush(Token("color.border.subtle"));
        if (_compactBar.Content is Grid compactGrid)
        {
            foreach (IView child in compactGrid.Children)
            {
                if (child is Label label)
                {
                    label.TextColor = Token("color.onSurface.primary");
                }
                else if (child is Picker picker)
                {
                    picker.TextColor = Token("color.onSurface.primary");
                    picker.TitleColor = Token("color.onSurface.secondary");
                    picker.BackgroundColor = surfaceBase;
                }
            }
        }

        _titleLabel.TextColor = Token("color.onSurface.primary");
        _metaLabel.TextColor = Token("color.onSurface.secondary");
        _summaryLabel.TextColor = Token("color.onSurface.primary");

        UpdateNavigationColors();
    }

    private void UpdateNavigationColors()
    {
        foreach (GalleryControl control in GalleryCatalog.Controls)
        {
            if (!_navButtons.TryGetValue(control.Slug, out MauiButton? button))
            {
                continue;
            }

            bool selected = string.Equals(control.Slug, _selected.Slug, StringComparison.Ordinal);
            button.BackgroundColor = selected ? Token("color.surface.sunken") : Colors.Transparent;
            button.TextColor = selected
                ? Token("color.onSurface.primary")
                : Token("color.onSurface.secondary");
            button.FontAttributes = selected ? FontAttributes.Bold : FontAttributes.None;
            button.BorderColor = selected ? Token("color.border.subtle") : Colors.Transparent;
            button.BorderWidth = selected ? 1 : 0;
        }
    }

    private void OnThemePickerChanged(object? sender, EventArgs e)
    {
        if (_syncingThemes)
        {
            return;
        }

        Picker? source = sender as Picker;
        int index = source?.SelectedIndex ?? -1;
        if (index < 0 || index >= GalleryCatalog.Themes.Count)
        {
            return;
        }

        _syncingThemes = true;
        _themePicker.SelectedIndex = index;
        _compactThemePicker.SelectedIndex = index;
        _syncingThemes = false;

        string value = GalleryCatalog.Themes[index].Value;
        BasaltoTheme.Current = ResolveTheme(value);
        ApplyTheme();
        ShowDemo(_selected);
    }

    private void SelectControl(GalleryControl control)
    {
        _selected = control;
        _titleLabel.Text = control.Name;
        _metaLabel.Text = $"Control {control.Number} · {control.Milestone}";
        _summaryLabel.Text = control.Summary;
        _syncingSelectors = true;
        for (int i = 0; i < GalleryCatalog.Controls.Count; i++)
        {
            if (ReferenceEquals(GalleryCatalog.Controls[i], control))
            {
                _compactControlPicker.SelectedIndex = i;
                break;
            }
        }
        _syncingSelectors = false;
        UpdateNavigationColors();
        ShowDemo(control);
    }

    private void ShowDemo(GalleryControl control)
    {
        _demoHost.Content = control.Slug switch
        {
            "button" => CreateButtonDemo(),
            "icon-button" => CreateIconButtonDemo(),
            "toggle-button" => CreateToggleButtonDemo(),
            "text-box" => CreateTextBoxDemo(),
            "check-box" => CreateCheckBoxDemo(),
            "radio-button" => CreateRadioButtonDemo(),
            "toggle-switch" => CreateToggleSwitchDemo(),
            "combo-box" => CreateComboBoxDemo(),
            "card" => CreateCardDemo(),
            "badge" => CreateBadgeDemo(),
            "progress-bar" => CreateProgressBarDemo(),
            "progress-ring" => CreateProgressRingDemo(),
            "info-bar" => CreateInfoBarDemo(),
            "data-grid" => CreateDataGridDemo(),
            "chart" => CreateChartDemo(),
            "donut-chart" => CreateDonutChartDemo(),
            "sparkline" => CreateSparklineDemo(),
            "date-picker" => CreateDatePickerDemo(),
            "tabs" => CreateTabsDemo(),
            "tree-view" => CreateTreeViewDemo(),
            "time-picker" => CreateTimePickerDemo(),
            "color-picker" => CreateColorPickerDemo(),
            "slider" => CreateSliderDemo(),
            "rating" => CreateRatingDemo(),
            "file-input" => CreateFileInputDemo(),
            "dialog" => CreateDialogDemo(),
            "notification" => CreateNotificationDemo(),
            _ => Text("Demo no disponible todavía."),
        };
    }

    private View CreateButtonDemo() => Column(16,
        Wrap(12,
            new BButton { Text = "Primary", Variant = ButtonVariant.Primary },
            new BButton { Text = "Secondary", Variant = ButtonVariant.Secondary },
            new BButton { Text = "Outline", Variant = ButtonVariant.Outline },
            new BButton { Text = "Ghost", Variant = ButtonVariant.Ghost },
            new BButton { Text = "Danger", Variant = ButtonVariant.Danger },
            new BButton { Text = "Loading", IsLoading = true },
            new BButton { Text = "Disabled", IsEnabled = false }),
        Wrap(12,
            new BButton
            {
                Text = "Con icono",
                Icon = new FontImageSource
                {
                    Glyph = "✓",
                    Size = 16,
                    Color = Token("color.onAccent"),
                },
            },
            new BButton { Text = "Pequeño", Size = ButtonSize.Small },
            new BButton { Text = "Grande", Size = ButtonSize.Large }));

    private View CreateIconButtonDemo() => Wrap(12,
        new IconButton
        {
            Label = "Cerrar",
            Variant = ButtonVariant.Ghost,
            Icon = new FontImageSource
            {
                Glyph = "✕",
                Size = 18,
                Color = Token("color.onSurface.primary"),
            },
        },
        new IconButton
        {
            Label = "Menú",
            Variant = ButtonVariant.Outline,
            Icon = new FontImageSource
            {
                Glyph = "☰",
                Size = 18,
                Color = Token("color.onSurface.primary"),
            },
        },
        new IconButton
        {
            Label = "Buscar",
            Variant = ButtonVariant.Secondary,
            Icon = new FontImageSource
            {
                Glyph = "⌕",
                Size = 18,
                Color = Token("color.onSurface.primary"),
            },
        });

    private View CreateToggleButtonDemo() => Wrap(12,
        new ToggleButton { Text = "Negrita" },
        new ToggleButton { Text = "Cursiva", IsChecked = true },
        new ToggleButton { Text = "Subrayado", IsChecked = true, IsEnabled = false },
        new ToggleButton { Text = "Cargando", IsLoading = true },
        new ToggleButton { Text = "Pequeño", Size = ButtonSize.Small },
        new ToggleButton { Text = "Grande", Size = ButtonSize.Large });

    private View CreateTextBoxDemo() => Column(14,
        new TextBox
        {
            Label = "Nombre",
            Placeholder = "Tu nombre",
            HelperText = "Como aparece en tu documento.",
            MaximumWidthRequest = 360,
        },
        new TextBox
        {
            Label = "Correo",
            Text = "correo",
            ErrorText = "Introduce un correo válido.",
            HasError = true,
            MaximumWidthRequest = 360,
        },
        new TextBox
        {
            Label = "Solo lectura",
            Text = "Valor fijo",
            IsReadOnly = true,
            MaximumWidthRequest = 360,
        },
        new TextBox
        {
            Label = "Requerido",
            Required = true,
            Size = TextBoxSize.Small,
            MaximumWidthRequest = 360,
        },
        new TextBox
        {
            Label = "Desactivado",
            Text = "No editable",
            IsEnabled = false,
            MaximumWidthRequest = 360,
        },
        new TextBox
        {
            Label = "Grande",
            Size = TextBoxSize.Large,
            MaximumWidthRequest = 360,
        });

    private View CreateCheckBoxDemo() => Column(10,
        new BCheckBox { Label = "No marcado" },
        new BCheckBox { Label = "Marcado", IsChecked = true },
        new BCheckBox { Label = "Indeterminado", IsChecked = null },
        new BCheckBox { Label = "Deshabilitado", IsEnabled = false });

    private View CreateRadioButtonDemo() => Column(10,
        new BRadioButton { Label = "Opción A", GroupName = "plan", IsChecked = true },
        new BRadioButton { Label = "Opción B", GroupName = "plan" },
        new BRadioButton { Label = "Opción C", GroupName = "plan" },
        new BRadioButton { Label = "Deshabilitado", GroupName = "plan", IsEnabled = false });

    private View CreateToggleSwitchDemo() => Column(24,
        Column(8,
            Text("Estados", 16, true),
            new ToggleSwitch { Label = "Notificaciones desactivadas" },
            new ToggleSwitch { Label = "Notificaciones activadas", IsChecked = true },
            new ToggleSwitch { Label = "Deshabilitado", IsEnabled = false },
            new ToggleSwitch { Label = "Marcado deshabilitado", IsChecked = true, IsEnabled = false }),
        Column(8,
            Text("Tamaños", 16, true),
            new ToggleSwitch { Label = "Pequeño", Size = ToggleSwitchSize.Small, IsChecked = true },
            new ToggleSwitch { Label = "Mediano", Size = ToggleSwitchSize.Medium, IsChecked = true },
            new ToggleSwitch { Label = "Grande", Size = ToggleSwitchSize.Large, IsChecked = true }),
        Column(8,
            Text("Sin etiqueta", 16, true),
            new HorizontalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    new ToggleSwitch(),
                    new ToggleSwitch { IsChecked = true },
                },
            }));

    private View CreateComboBoxDemo() => Column(14,
        new ComboBox
        {
            Label = "Plan",
            Placeholder = "Selecciona un plan",
            ItemsSource = new List<string> { "Básico", "Estándar", "Premium" },
            SelectedIndex = 1,
            MaximumWidthRequest = 360,
        },
        new ComboBox
        {
            Label = "Región",
            Placeholder = "Selecciona una región",
            ItemsSource = new List<string> { "Norte", "Centro", "Sur" },
            HelperText = "Puedes cambiarlo más tarde.",
            MaximumWidthRequest = 360,
        },
        new ComboBox
        {
            Label = "Categoría",
            Required = true,
            ItemsSource = new List<string> { "A", "B", "C" },
            MaximumWidthRequest = 360,
        },
        new ComboBox
        {
            Label = "Campo con error",
            ItemsSource = new List<string> { "Opción 1", "Opción 2" },
            ErrorText = "Selecciona una opción.",
            HasError = true,
            MaximumWidthRequest = 360,
        },
        new ComboBox
        {
            Label = "Solo lectura",
            IsReadOnly = true,
            ItemsSource = new List<string> { "Fijo" },
            SelectedIndex = 0,
            MaximumWidthRequest = 360,
        },
        new ComboBox
        {
            Label = "Desactivado",
            IsEnabled = false,
            ItemsSource = new List<string> { "Bloqueado" },
            MaximumWidthRequest = 360,
        });

    private View CreateCardDemo() => Column(16,
        new Card
        {
            Title = "Bienvenido",
            Footer = "Actualizado hoy",
            MaximumWidthRequest = 460,
            Body = new Label
            {
                Text = "Este es el contenido de la tarjeta.",
                FontSize = 14,
                TextColor = Token("color.onSurface.secondary"),
            },
        },
        new Card
        {
            Title = "Configuración",
            Footer = "Cuenta",
            IsElevated = true,
            MaximumWidthRequest = 460,
            Body = new Label
            {
                Text = "Gestiona las preferencias de tu cuenta.",
                FontSize = 14,
                TextColor = Token("color.onSurface.secondary"),
            },
        });

    private View CreateBadgeDemo() => Column(12,
        Wrap(8,
            new Badge { Text = "Neutral", Tone = BadgeTone.Neutral },
            new Badge { Text = "Accent", Tone = BadgeTone.Accent },
            new Badge { Text = "Success", Tone = BadgeTone.Success },
            new Badge { Text = "Warning", Tone = BadgeTone.Warning },
            new Badge { Text = "Danger", Tone = BadgeTone.Danger },
            new Badge { Text = "Info", Tone = BadgeTone.Info }),
        Wrap(8,
            new Badge { Text = "Pequeño", Size = BadgeSize.Small },
            new Badge { Text = "Mediano", Size = BadgeSize.Medium },
            new Badge { Text = "Grande", Size = BadgeSize.Large }));

    private View CreateProgressBarDemo() => Column(14,
        Caption("Determinado"),
        new BProgressBar { Value = 25, MaximumWidthRequest = 320 },
        new BProgressBar { Value = 60, MaximumWidthRequest = 320 },
        new BProgressBar { Value = 100, MaximumWidthRequest = 320 },
        Caption("Indeterminado"),
        new BProgressBar { IsIndeterminate = true, Size = ProgressBarSize.Large, MaximumWidthRequest = 320 });

    private View CreateProgressRingDemo() => Wrap(20,
        new ProgressRing { Value = 35, Size = ProgressRingSize.Small },
        new ProgressRing { Value = 65 },
        new ProgressRing { Value = 100, Size = ProgressRingSize.Large },
        new ProgressRing { IsIndeterminate = true });

    private View CreateInfoBarDemo() => Column(10,
        new InfoBar
        {
            Severity = InfoBarSeverity.Informational,
            Title = "Información",
            Message = "Hay una nueva versión disponible.",
            MaximumWidthRequest = 520,
        },
        new InfoBar
        {
            Severity = InfoBarSeverity.Success,
            Title = "Éxito",
            Message = "Los cambios se guardaron correctamente.",
            MaximumWidthRequest = 520,
        },
        new InfoBar
        {
            Severity = InfoBarSeverity.Warning,
            Title = "Advertencia",
            Message = "Tu sesión caducará en 5 minutos.",
            MaximumWidthRequest = 520,
        },
        new InfoBar
        {
            Severity = InfoBarSeverity.Error,
            Title = "Error",
            Message = "No se pudo conectar con el servidor.",
            MaximumWidthRequest = 520,
        },
        new InfoBar
        {
            Severity = InfoBarSeverity.Informational,
            Message = "Este mensaje se puede cerrar.",
            IsDismissible = true,
            MaximumWidthRequest = 520,
        });

    private View CreateDataGridDemo()
    {
        ObservableCollection<OrderRow> orders =
        [
            new("PED-1001", "Ana Torres", "Norte", 1250.50m),
            new("PED-1002", "Luis Méndez", "Centro", 890.00m),
            new("PED-1003", "Sofía Ramírez", "Sur", 2340.75m),
            new("PED-1004", "Carlos Ibáñez", "Norte", 450.25m),
            new("PED-1005", "Marta Soler", "Centro", 1780.00m),
            new("PED-1006", "Diego Vargas", "Sur", 620.00m),
        ];

        DataGridColumn[] columns =
        [
            new DataGridColumn
            {
                Key = nameof(OrderRow.Id),
                Header = "Pedido",
                TextSelector = item => ((OrderRow)item!).Id,
            },
            new DataGridColumn
            {
                Key = nameof(OrderRow.Customer),
                Header = "Cliente",
                TextSelector = item => ((OrderRow)item!).Customer,
            },
            new DataGridColumn
            {
                Key = nameof(OrderRow.Region),
                Header = "Región",
                TextSelector = item => ((OrderRow)item!).Region,
            },
            new DataGridColumn
            {
                Key = nameof(OrderRow.Amount),
                Header = "Importe",
                TextSelector = item => ((OrderRow)item!).Amount.ToString("N2", CultureInfo.InvariantCulture),
                SortKeySelector = item => ((OrderRow)item!).Amount,
            },
        ];

        string[] customers = ["Ana Torres", "Luis Méndez", "Sofía Ramírez", "Carlos Ibáñez", "Marta Soler", "Diego Vargas"];
        string[] regions = ["Norte", "Centro", "Sur"];
        var manyOrders = new List<OrderRow>(120);
        for (int i = 0; i < 120; i++)
        {
            manyOrders.Add(new OrderRow(
                $"PED-{2000 + i}",
                customers[i % customers.Length],
                regions[i % regions.Length],
                (i + 1) * 37.50m));
        }

        var paged = new DataGrid
        {
            ItemsSource = orders,
            Columns = columns,
            PageSize = 3,
            AriaLabel = "Pedidos de ejemplo",
            MaximumWidthRequest = 620,
        };

        int added = 0;
        BButton addOrder = new()
        {
            Text = "Añadir pedido",
            Variant = ButtonVariant.Outline,
            Size = ButtonSize.Small,
            HorizontalOptions = LayoutOptions.Start,
        };
        addOrder.Clicked += (_, _) =>
        {
            added++;
            orders.Add(new OrderRow(
                $"PED-{3000 + added}",
                customers[(added + 2) % customers.Length],
                regions[added % regions.Length],
                500m + added * 12.25m));
        };

        var virtualized = new DataGrid
        {
            ItemsSource = manyOrders,
            Columns = columns,
            PageSize = 100,
            Virtualize = true,
            RowHeight = 36,
            RowHeightSelector = item => ((OrderRow)item!).Amount >= 2000m ? 60 : 36,
            MaxVisibleRows = 5,
            Overscan = 2,
            AriaLabel = "Pedidos con virtualización de altura variable",
            MaximumWidthRequest = 620,
        };

        return new VerticalStackLayout
        {
            Spacing = 20,
            Children =
            {
                Column(
                    12,
                    Caption("ItemsSource con ObservableCollection<OrderRow>: añadir un pedido actualiza la página actual sin reasignar la propiedad."),
                    paged,
                    addOrder),
                Column(
                    20,
                    Caption("Virtualización con RowHeightSelector: 100 filas por página, ventana de 5 + 2 de sobremuestreo e importes altos con fila más alta."),
                    virtualized),
            },
        };
    }

    private View CreateChartDemo() => Column(20,
        new Chart
        {
            Title = "Ventas mensuales",
            Kind = ChartKind.Line,
            MaximumWidthRequest = 560,
            HeightRequest = 280,
            Series =
            [
                new ChartSeries("2024",
                [
                    new ChartPoint(1, 65),
                    new ChartPoint(2, 59),
                    new ChartPoint(3, 80),
                    new ChartPoint(4, 81),
                    new ChartPoint(5, 56),
                    new ChartPoint(6, 72),
                ]),
                new ChartSeries("2023",
                [
                    new ChartPoint(1, 28),
                    new ChartPoint(2, 48),
                    new ChartPoint(3, 40),
                    new ChartPoint(4, 19),
                    new ChartPoint(5, 86),
                    new ChartPoint(6, 27),
                ]),
            ],
        },
        new Chart
        {
            Title = "Ingresos por trimestre",
            Kind = ChartKind.Column,
            MaximumWidthRequest = 560,
            HeightRequest = 260,
            Series =
            [
                new ChartSeries("Ingresos",
                [
                    new ChartPoint(1, 120),
                    new ChartPoint(2, 190),
                    new ChartPoint(3, 300),
                    new ChartPoint(4, 250),
                ]),
            ],
        });

    private View CreateDonutChartDemo() => Wrap(20,
        new DonutChart
        {
            Title = "Cuota de mercado 2024",
            Slices =
            [
                new DonutSlice("Producto A", 45),
                new DonutSlice("Producto B", 25),
                new DonutSlice("Producto C", 18),
                new DonutSlice("Otros", 12),
            ],
        },
        new DonutChart
        {
            Title = "Canales",
            InnerRadiusRatio = 0.5,
            GapDegrees = 4,
            Slices =
            [
                new DonutSlice("Web", 40),
                new DonutSlice("Móvil", 35),
                new DonutSlice("Tienda", 25),
            ],
        });

    private View CreateSparklineDemo() => Column(20,
        Caption("Línea"),
        new Sparkline
        {
            Kind = SparklineKind.Line,
            Values = [4, 7, 3, 9, 6, 8, 5, 10, 7, 4, 6, 8],
        },
        Caption("Área"),
        new Sparkline
        {
            Kind = SparklineKind.Area,
            Values = [4, 7, 3, 9, 6, 8, 5, 10, 7, 4, 6, 8],
        },
        Caption("Columnas"),
        new Sparkline
        {
            Kind = SparklineKind.Column,
            Values = [4, 7, 3, 9, 6, 8, 5, 10, 7, 4, 6, 8],
        });

    private View CreateDatePickerDemo() => Column(14,
        new Basalto.Maui.Controls.DatePicker
        {
            Label = "Fecha",
            Placeholder = "Seleccionar fecha",
            MaximumWidthRequest = 360,
        },
        new Basalto.Maui.Controls.DatePicker
        {
            Label = "Nacimiento",
            HelperText = "Formato DD/MM/AAAA",
            Required = true,
            MaximumWidthRequest = 360,
        },
        new Basalto.Maui.Controls.DatePicker
        {
            Label = "Entrega",
            ErrorText = "Esta fecha es obligatoria.",
            MaximumWidthRequest = 360,
        },
        new Basalto.Maui.Controls.DatePicker
        {
            Label = "Solo lectura",
            Value = new DateTime(2026, 12, 1),
            IsReadOnly = true,
            MaximumWidthRequest = 360,
        },
        new Basalto.Maui.Controls.DatePicker
        {
            Label = "Desactivado",
            IsEnabled = false,
            MaximumWidthRequest = 360,
        },
        new Basalto.Maui.Controls.DatePicker
        {
            Label = "Pequeño",
            Size = DatePickerSize.Small,
            MaximumWidthRequest = 360,
        },
        new Basalto.Maui.Controls.DatePicker
        {
            Label = "Grande",
            Size = DatePickerSize.Large,
            MaximumWidthRequest = 360,
        });

    private View CreateColorPickerDemo()
    {
        var cp = new Basalto.Maui.Controls.ColorPicker
        {
            Color = "#2D5BFF",
            Label = "Color",
            MaximumWidthRequest = 420,
        };
        var status = new Label
        {
            Text = "Color: #2D5BFF",
            TextColor = Token("color.onSurface.secondary"),
        };
        cp.ColorChanged += (_, c) => { status.Text = $"Color: {c ?? "ninguno"}"; };

        return Column(14,
            cp,
            status,
            new Basalto.Maui.Controls.ColorPicker
            {
                Label = "Acento",
                HelperText = "Formato #RRGGBB",
                Required = true,
                Color = "#1E46E0",
                MaximumWidthRequest = 420,
            },
            new Basalto.Maui.Controls.ColorPicker
            {
                Label = "Error",
                ErrorText = "Color no válido.",
                MaximumWidthRequest = 420,
            },
            new Basalto.Maui.Controls.ColorPicker
            {
                Label = "Solo lectura",
                Color = "#0F1F5E",
                IsReadOnly = true,
                MaximumWidthRequest = 420,
            },
            new Basalto.Maui.Controls.ColorPicker
            {
                Label = "Desactivado",
                Color = "#9DB4FF",
                IsEnabled = false,
                MaximumWidthRequest = 420,
            });
    }

    private View CreateTreeViewDemo()
    {
        var root = new TreeNode<string> { Key = "root", Label = "Raíz", IsExpanded = true };
        var childA = root.AddChild("child-1", "Proyecto A");
        childA.AddChild("child-1-1", "Diseño");
        childA.AddChild("child-1-2", "Desarrollo");
        var childB = root.AddChild("child-2", "Proyecto B");
        childB.AddChild("child-2-1", "Pruebas");
        childB.AddChild("child-2-2", "Despliegue");
        var archive = new TreeNode<string> { Key = "archive", Label = "Archivo", IsExpanded = false };
        archive.AddChild("archive-1", "2025");
        archive.AddChild("archive-2", "2024");

        var tree = new Basalto.Maui.Controls.TreeView
        {
            Items = new List<TreeNode<string>> { root, archive },
            SelectedKey = "child-1",
            MaximumWidthRequest = 320,
        };

        var status = new Label
        {
            Text = "Nodo seleccionado: child-1",
            TextColor = Token("color.onSurface.secondary"),
        };
        tree.SelectedKeyChanged += (_, key) =>
        {
            status.Text = $"Nodo seleccionado: {key ?? "ninguno"}";
        };

        var disabledTree = new Basalto.Maui.Controls.TreeView
        {
            Items = new List<TreeNode<string>>
            {
                new TreeNode<string> { Key = "disabled-root", Label = "Deshabilitado", IsExpanded = true },
            },
            IsEnabled = false,
            MaximumWidthRequest = 320,
        };

        return Column(14, tree, status, disabledTree);
    }

    private View CreateTimePickerDemo()
    {
        var timePicker = new Basalto.Maui.Controls.TimePicker
        {
            Label = "Hora",
            Placeholder = "Seleccionar hora",
            MaximumWidthRequest = 340,
        };
        var status = new Label
        {
            Text = "Hora: ninguno",
            TextColor = Token("color.onSurface.secondary"),
        };
        timePicker.TimeChanged += (_, time) =>
        {
            status.Text = $"Hora: {time?.ToString(@"hh\:mm") ?? "ninguno"}";
        };

        return Column(14,
            timePicker,
            status,
            new Basalto.Maui.Controls.TimePicker
            {
                Label = "Cita",
                HelperText = "Formato HH:mm",
                Required = true,
                Time = new TimeSpan(9, 0, 0),
                MaximumWidthRequest = 340,
            },
            new Basalto.Maui.Controls.TimePicker
            {
                Label = "Entrega",
                ErrorText = "Selecciona una hora válida.",
                MaximumWidthRequest = 340,
            },
            new Basalto.Maui.Controls.TimePicker
            {
                Label = "Solo lectura",
                Time = new TimeSpan(9, 0, 0),
                IsReadOnly = true,
                MaximumWidthRequest = 340,
            },
            new Basalto.Maui.Controls.TimePicker
            {
                Label = "Desactivado",
                IsEnabled = false,
                MaximumWidthRequest = 340,
            },
            new Basalto.Maui.Controls.TimePicker
            {
                Label = "Pequeño",
                Size = TimePickerSize.Small,
                MaximumWidthRequest = 340,
            },
            new Basalto.Maui.Controls.TimePicker
            {
                Label = "Grande",
                Size = TimePickerSize.Large,
                MaximumWidthRequest = 340,
            });
    }

    private View CreateSliderDemo()
    {
        var slider = new Basalto.Maui.Controls.Slider
        {
            Value = 50,
            Minimum = 0,
            Maximum = 100,
            MaximumWidthRequest = 360,
        };
        var status = new Label
        {
            Text = "Valor: 50.00",
            TextColor = Token("color.onSurface.secondary"),
        };
        slider.ValueChanged += (_, v) => { status.Text = $"Valor: {v:F2}"; };

        return Column(20,
            Column(14,
                slider,
                status,
                new Basalto.Maui.Controls.Slider
                {
                    Minimum = -20,
                    Maximum = 50,
                    Value = 21,
                    MaximumWidthRequest = 360,
                },
                new Basalto.Maui.Controls.Slider
                {
                    Value = 75,
                    IsEnabled = false,
                    MaximumWidthRequest = 360,
                }),
            new HorizontalStackLayout
            {
                Spacing = 24,
                Children =
                {
                    new Basalto.Maui.Controls.Slider
                    {
                        Vertical = true,
                        Value = 60,
                        MaximumWidthRequest = 80,
                        HeightRequest = 220,
                    },
                    new Basalto.Maui.Controls.Slider
                    {
                        Vertical = true,
                        Value = 30,
                        IsEnabled = false,
                        MaximumWidthRequest = 80,
                        HeightRequest = 220,
                    },
                },
            });
    }

    private View CreateFileInputDemo()
    {
        var fileInput = new Basalto.Maui.Controls.FileInput
        {
            Label = "Archivo",
            Placeholder = "Seleccionar archivo",
            MaximumWidthRequest = 420,
        };
        var status = new Label
        {
            Text = "Archivo: ninguno",
            TextColor = Token("color.onSurface.secondary"),
        };
        fileInput.ValueChanged += (_, v) => { status.Text = $"Archivo: {v ?? "ninguno"}"; };

        return Column(14,
            fileInput,
            status,
            new Basalto.Maui.Controls.FileInput
            {
                Label = "Documento",
                HelperText = "Formatos admitidos: PDF, imagen",
                Required = true,
                MaximumWidthRequest = 420,
            },
            new Basalto.Maui.Controls.FileInput
            {
                Label = "Entrada",
                ErrorText = "Selecciona un archivo válido.",
                MaximumWidthRequest = 420,
            },
            new Basalto.Maui.Controls.FileInput
            {
                Label = "Solo lectura",
                Value = "documento.pdf",
                IsReadOnly = true,
                MaximumWidthRequest = 420,
            },
            new Basalto.Maui.Controls.FileInput
            {
                Label = "Desactivado",
                Value = "archivo.pdf",
                IsEnabled = false,
                MaximumWidthRequest = 420,
            });
    }

    private View CreateRatingDemo()
    {
        var rating = new Basalto.Maui.Controls.Rating
        {
            Value = 3.5,
            MaximumWidthRequest = 240,
        };
        var status = new Label
        {
            Text = "Valor: 3.5",
            TextColor = Token("color.onSurface.secondary"),
        };
        rating.ValueChanged += (_, v) => { status.Text = $"Valor: {v:F1}"; };

        return Column(14,
            rating,
            status,
            new Basalto.Maui.Controls.Rating { Value = 4, Size = RatingSize.Small },
            new Basalto.Maui.Controls.Rating { Value = 2, Size = RatingSize.Large },
            new Basalto.Maui.Controls.Rating { Value = 5, IsReadOnly = true },
            new Basalto.Maui.Controls.Rating { Value = 2, IsEnabled = false });
    }

    private View CreateDialogDemo()
    {
        var dialog = new Basalto.Maui.Controls.Dialog
        {
            Title = "Diálogo de prueba",
            Content = new Label { Text = "¿Está seguro de que desea continuar?", TextColor = Token("color.onSurface.primary") },
            ConfirmText = "Aceptar",
            CancelText = "Cancelar",
            IsOpen = false,
        };
        var status = new Label
        {
            Text = "Resultado: ninguno",
            TextColor = Token("color.onSurface.secondary"),
        };
        dialog.ValueChanged += (_, v) => { status.Text = $"Resultado: {v}"; };
        var openButton = new BButton { Text = "Abrir diálogo", MaximumWidthRequest = 200 };
        openButton.Clicked += (_, _) => { dialog.IsOpen = true; };

        return Column(14, dialog, status, openButton);
    }

    private View CreateNotificationDemo()
    {
        var notification = new Basalto.Maui.Controls.Notification
        {
            Title = "Operación completada",
            Message = "La operación se ha completado con éxito.",
            Severity = InfoBarSeverity.Success,
            ConfirmText = "Aceptar",
            CancelText = "Cerrar",
            Timeout = 600000,
            IsOpen = false,
        };
        var status = new Label
        {
            Text = "Resultado: ninguno",
            TextColor = Token("color.onSurface.secondary"),
        };
        notification.OnConfirm += (_, value) => status.Text = $"Resultado: {value}";
        notification.OnCancel += (_, value) => status.Text = $"Resultado: {value}";
        var openButton = new BButton { Text = "Mostrar notificación", MaximumWidthRequest = 220 };
        openButton.Clicked += (_, _) =>
        {
            status.Text = "Resultado: ninguno";
            notification.IsOpen = true;
        };

        var service = _notifications ??= new NotificationService(this);
        var toastButton = new BButton { Text = "Mostrar toast flotante", MaximumWidthRequest = 240 };
        toastButton.Clicked += (_, _) =>
        {
            service.Notify(new NotificationMessage
            {
                Title = "Cambios guardados",
                Message = "La configuración se ha guardado correctamente.",
                Severity = InfoBarSeverity.Success,
                Timeout = 5000,
            });
        };
        var actionToastButton = new BButton
        {
            Text = "Mostrar toast con acciones",
            Variant = ButtonVariant.Outline,
            MaximumWidthRequest = 280,
        };
        actionToastButton.Clicked += (_, _) =>
        {
            service.Notify(new NotificationMessage
            {
                Title = "Cambios sin guardar",
                Message = "¿Quieres guardar los cambios antes de salir?",
                Severity = InfoBarSeverity.Warning,
                Timeout = 0,
                ConfirmText = "Guardar",
                CancelText = "Descartar",
                OnConfirm = (_, value) => status.Text = $"Resultado: {(value ? "Guardado" : "Cancelado")}",
                OnCancel = (_, value) => status.Text = $"Resultado: {(value ? "Guardado" : "Descartado")}",
            });
        };
        var closeAllButton = new BButton
        {
            Text = "Cerrar todos",
            Variant = ButtonVariant.Ghost,
            MaximumWidthRequest = 200,
        };
        closeAllButton.Clicked += (_, _) => service.CloseAll();

        return Column(14, notification, status, openButton, toastButton, actionToastButton, closeAllButton);
    }

    private View CreateTabsDemo()
    {
        var tabs = new Basalto.Maui.Controls.Tabs
        {
            Items = new List<string> { "Perfil", "Configuración", "Facturación" },
            SelectedValue = "Perfil",
            MaximumWidthRequest = 340,
        };
        var status = new Label
        {
            Text = "Pestaña activa: Perfil",
            TextColor = Token("color.onSurface.secondary"),
        };
        tabs.SelectionChanged += (_, _) =>
        {
            status.Text = $"Pestaña activa: {tabs.SelectedValue}";
        };

        return Column(14, tabs, status);
    }

    private sealed record OrderRow(string Id, string Customer, string Region, decimal Amount);
}
