using Basalto.Core.Controls;
using Basalto.Core.Theming;
using Basalto.Gallery.Shared;
using Basalto.WinForms;
using Basalto.WinForms.Controls;

namespace Basalto.Gallery.WinForms;

/// <summary>
/// The main gallery window showing Basalto WinForms controls.
/// </summary>
public class MainForm : Form
{
    private readonly ListBox _controlList;
    private readonly Panel _demoPanel;
    private readonly Label _titleLabel;
    private readonly Label _summaryLabel;
    private Label _tabsStatusLabel = new();
    private readonly System.Windows.Forms.ComboBox _themeSelector;

    /// <summary>Initializes a new instance of the <see cref="MainForm"/> class.</summary>
    public MainForm()
    {
        Text = "Galería de Basalto - WinForms";
        Size = new Size(1100, 750);
        MinimumSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = BasaltoTheme.SurfaceBase;

        // Split container
        var splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 260,
            FixedPanel = FixedPanel.Panel1,
            BackColor = BasaltoTheme.SurfaceBase,
        };

        // Left panel - control list
        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            BackColor = BasaltoTheme.SurfaceRaised,
        };

        var titleLabel = new Label
        {
            Text = "Basalto",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            AutoSize = true,
            Location = new Point(16, 16),
        };

        var subtitleLabel = new Label
        {
            Text = "Galería de controles WinForms",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
            Location = new Point(16, 48),
        };

        _controlList = new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = BasaltoTheme.SurfaceRaised,
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10),
        };
        _controlList.Items.AddRange(GalleryCatalog.Controls.ToArray());
        _controlList.DisplayMember = null;
        _controlList.SelectedIndexChanged += ControlList_SelectedIndexChanged;

        var themeLabel = new Label
        {
            Text = "Tema",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
            Dock = DockStyle.Bottom,
        };

        _themeSelector = new System.Windows.Forms.ComboBox
        {
            Dock = DockStyle.Bottom,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = BasaltoTheme.SurfaceBase,
            ForeColor = BasaltoTheme.OnSurfacePrimary,
        };
        _themeSelector.Items.AddRange(["Claro", "Oscuro", "Alto contraste"]);
        _themeSelector.SelectedIndex = 0;
        _themeSelector.SelectedIndexChanged += ThemeSelector_SelectedIndexChanged;

        leftPanel.Controls.Add(_controlList);
        leftPanel.Controls.Add(_themeSelector);
        leftPanel.Controls.Add(themeLabel);
        leftPanel.Controls.Add(subtitleLabel);
        leftPanel.Controls.Add(titleLabel);

        // Right panel - demo area
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(32),
            BackColor = BasaltoTheme.SurfaceBase,
            AutoScroll = true,
        };

        _titleLabel = new Label
        {
            Text = "Selecciona un control",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            AutoSize = true,
            Location = new Point(32, 32),
        };

        _summaryLabel = new Label
        {
            Text = string.Empty,
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
            MaximumSize = new Size(700, 0),
            Location = new Point(32, 68),
        };

        _demoPanel = new Panel
        {
            Location = new Point(32, 110),
            Size = new Size(700, 500),
            BackColor = BasaltoTheme.SurfaceBase,
        };

        rightPanel.Controls.Add(_demoPanel);
        rightPanel.Controls.Add(_summaryLabel);
        rightPanel.Controls.Add(_titleLabel);

        splitContainer.Panel1.Controls.Add(leftPanel);
        splitContainer.Panel2.Controls.Add(rightPanel);
        Controls.Add(splitContainer);

        // Select first control
        if (_controlList.Items.Count > 0)
        {
            _controlList.SelectedIndex = 0;
        }
    }

    private void ControlList_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_controlList.SelectedItem is not GalleryControl control)
        {
            return;
        }

        _titleLabel.Text = control.Name;
        _summaryLabel.Text = control.Summary;
        ShowDemo(control.Slug);
    }

    private void ThemeSelector_SelectedIndexChanged(object? sender, EventArgs e)
    {
        Theme theme = _themeSelector.SelectedIndex switch
        {
            1 => ThemeCatalog.Dark,
            2 => ThemeCatalog.HighContrast,
            _ => ThemeCatalog.Light,
        };

        Basalto.WinForms.BasaltoTheme.Current = theme;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        BackColor = BasaltoTheme.SurfaceBase;
        foreach (Control control in Controls)
        {
            ApplyThemeRecursive(control);
        }
    }

    private void ApplyThemeRecursive(Control control)
    {
        control.BackColor = BasaltoTheme.SurfaceBase;
        control.ForeColor = BasaltoTheme.OnSurfacePrimary;

        foreach (Control child in control.Controls)
        {
            ApplyThemeRecursive(child);
        }

        control.Invalidate();
    }

    private void ShowDemo(string slug)
    {
        _demoPanel.Controls.Clear();

        Control demo = slug switch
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
            _ => CreatePlaceholderDemo(),
        };

        demo.Location = new Point(0, 0);
        demo.MaximumSize = new Size(700, 0);
        _demoPanel.Controls.Add(demo);
    }

    private Control CreateButtonDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };

        var primary = new Basalto.WinForms.Controls.Button { Text = "Primary", Variant = ButtonVariant.Primary };
        var secondary = new Basalto.WinForms.Controls.Button { Text = "Secondary", Variant = ButtonVariant.Secondary };
        var outline = new Basalto.WinForms.Controls.Button { Text = "Outline", Variant = ButtonVariant.Outline };
        var ghost = new Basalto.WinForms.Controls.Button { Text = "Ghost", Variant = ButtonVariant.Ghost };
        var danger = new Basalto.WinForms.Controls.Button { Text = "Danger", Variant = ButtonVariant.Danger };
        var loading = new Basalto.WinForms.Controls.Button { Text = "Loading", IsLoading = true };
        var disabled = new Basalto.WinForms.Controls.Button { Text = "Disabled", Enabled = false };

        panel.Controls.AddRange([primary, secondary, outline, ghost, danger, loading, disabled]);
        return panel;
    }

    private Control CreateIconButtonDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };

        var close = new Basalto.WinForms.Controls.IconButton { Label = "Cerrar", Variant = ButtonVariant.Ghost };
        var menu = new Basalto.WinForms.Controls.IconButton { Label = "Menú", Variant = ButtonVariant.Outline };
        var search = new Basalto.WinForms.Controls.IconButton { Label = "Buscar", Variant = ButtonVariant.Secondary };

        panel.Controls.AddRange([close, menu, search]);
        return panel;
    }

    private Control CreateToggleButtonDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };

        var uncheckedBtn = new Basalto.WinForms.Controls.ToggleButton { Text = "Negrita" };
        var checkedBtn = new Basalto.WinForms.Controls.ToggleButton { Text = "Cursiva", IsChecked = true };
        var disabledBtn = new Basalto.WinForms.Controls.ToggleButton { Text = "Subrayado", Enabled = false };

        panel.Controls.AddRange([uncheckedBtn, checkedBtn, disabledBtn]);
        return panel;
    }

    private Control CreateTextBoxDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.TextBox { Label = "Nombre", HelperText = "Como aparece en tu documento." };
        var error = new Basalto.WinForms.Controls.TextBox { Label = "Correo", ErrorText = "Introduce un correo válido." };
        var readOnly = new Basalto.WinForms.Controls.TextBox { Label = "Solo lectura", Text = "Valor fijo" };
        readOnly.ReadOnly = true;

        panel.Controls.AddRange([normal, error, readOnly]);
        return panel;
    }

    private Control CreateCheckBoxDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var uncheckedBox = new Basalto.WinForms.Controls.CheckBox { Text = "No marcado" };
        var checkedBox = new Basalto.WinForms.Controls.CheckBox { Text = "Marcado", Checked = true };
        var indeterminateBox = new Basalto.WinForms.Controls.CheckBox { Text = "Indeterminado", IsIndeterminate = true };
        var disabledBox = new Basalto.WinForms.Controls.CheckBox { Text = "Deshabilitado", Enabled = false };

        panel.Controls.AddRange([uncheckedBox, checkedBox, indeterminateBox, disabledBox]);
        return panel;
    }

    private Control CreateRadioButtonDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var optionA = new Basalto.WinForms.Controls.RadioButton { Text = "Opción A", Checked = true };
        var optionB = new Basalto.WinForms.Controls.RadioButton { Text = "Opción B" };
        var optionC = new Basalto.WinForms.Controls.RadioButton { Text = "Opción C" };
        var disabledOption = new Basalto.WinForms.Controls.RadioButton { Text = "Deshabilitado", Enabled = false };

        panel.Controls.AddRange([optionA, optionB, optionC, disabledOption]);
        return panel;
    }

    private Control CreateToggleSwitchDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var off = new Basalto.WinForms.Controls.ToggleSwitch { Label = "Notificaciones desactivadas" };
        var on = new Basalto.WinForms.Controls.ToggleSwitch { Label = "Notificaciones activadas", IsChecked = true };
        var disabled = new Basalto.WinForms.Controls.ToggleSwitch { Label = "Deshabilitado", Enabled = false };

        panel.Controls.AddRange([off, on, disabled]);
        return panel;
    }

    private Control CreateComboBoxDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.ComboBox { Label = "Plan" };
        normal.Items.AddRange(["Básico", "Estándar", "Premium"]);

        var withHelper = new Basalto.WinForms.Controls.ComboBox { Label = "Región", HelperText = "Puedes cambiarlo más tarde." };
        withHelper.Items.AddRange(["Norte", "Centro", "Sur"]);

        var error = new Basalto.WinForms.Controls.ComboBox { Label = "Campo con error", ErrorText = "Selecciona una opción." };

        panel.Controls.AddRange([normal, withHelper, error]);
        return panel;
    }

    private Control CreateCardDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var card = new Basalto.WinForms.Controls.Card { Title = "Bienvenido", Size = new Size(400, 120) };
        card.Controls.Add(new Label { Text = "Este es el contenido de la tarjeta.", ForeColor = BasaltoTheme.OnSurfaceSecondary, AutoSize = true, Location = new Point(16, 48) });

        var elevatedCard = new Basalto.WinForms.Controls.Card { Title = "Configuración", IsElevated = true, Size = new Size(400, 120) };
        elevatedCard.Controls.Add(new Label { Text = "Gestiona las preferencias de tu cuenta.", ForeColor = BasaltoTheme.OnSurfaceSecondary, AutoSize = true, Location = new Point(16, 48) });

        panel.Controls.AddRange([card, elevatedCard]);
        return panel;
    }

    private Control CreateBadgeDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };

        var neutral = new Basalto.WinForms.Controls.Badge { Text = "Neutral", Tone = BadgeTone.Neutral };
        var accent = new Basalto.WinForms.Controls.Badge { Text = "Accent", Tone = BadgeTone.Accent };
        var success = new Basalto.WinForms.Controls.Badge { Text = "Success", Tone = BadgeTone.Success };
        var warning = new Basalto.WinForms.Controls.Badge { Text = "Warning", Tone = BadgeTone.Warning };
        var danger = new Basalto.WinForms.Controls.Badge { Text = "Danger", Tone = BadgeTone.Danger };
        var info = new Basalto.WinForms.Controls.Badge { Text = "Info", Tone = BadgeTone.Info };

        panel.Controls.AddRange([neutral, accent, success, warning, danger, info]);
        return panel;
    }

    private Control CreateProgressBarDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var progress25 = new Basalto.WinForms.Controls.ProgressBar { Value = 25 };
        var progress60 = new Basalto.WinForms.Controls.ProgressBar { Value = 60 };
        var progress100 = new Basalto.WinForms.Controls.ProgressBar { Value = 100 };
        var indeterminate = new Basalto.WinForms.Controls.ProgressBar { IsIndeterminate = true };

        panel.Controls.AddRange([progress25, progress60, progress100, indeterminate]);
        return panel;
    }

    private Control CreateProgressRingDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };

        var small = new Basalto.WinForms.Controls.ProgressRing { IsIndeterminate = true, ProgressRingSizeMode = Basalto.Core.Controls.ProgressRingSize.Small };
        var medium = new Basalto.WinForms.Controls.ProgressRing { IsIndeterminate = true };
        var large = new Basalto.WinForms.Controls.ProgressRing { IsIndeterminate = true, ProgressRingSizeMode = Basalto.Core.Controls.ProgressRingSize.Large };

        panel.Controls.AddRange([small, medium, large]);
        return panel;
    }

    private Control CreateInfoBarDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var info = new Basalto.WinForms.Controls.InfoBar { Severity = InfoBarSeverity.Informational, Title = "Información", Message = "Hay una nueva versión disponible.", Size = new Size(500, 70) };
        var success = new Basalto.WinForms.Controls.InfoBar { Severity = InfoBarSeverity.Success, Title = "Éxito", Message = "Los cambios se guardaron correctamente.", Size = new Size(500, 70) };
        var warning = new Basalto.WinForms.Controls.InfoBar { Severity = InfoBarSeverity.Warning, Title = "Advertencia", Message = "Tu sesión caducará en 5 minutos.", Size = new Size(500, 70) };
        var error = new Basalto.WinForms.Controls.InfoBar { Severity = InfoBarSeverity.Error, Title = "Error", Message = "No se pudo conectar con el servidor.", Size = new Size(500, 70) };
        var dismissible = new Basalto.WinForms.Controls.InfoBar { Severity = InfoBarSeverity.Informational, Message = "Este mensaje se puede cerrar.", IsDismissible = true, Size = new Size(500, 70) };

        panel.Controls.AddRange([info, success, warning, error, dismissible]);
        return panel;
    }

    private Control CreateDataGridDemo()
    {
        var grid = new Basalto.WinForms.Controls.DataGrid { Size = new Size(600, 300) };
        grid.Columns.Add("Id", "Pedido");
        grid.Columns.Add("Customer", "Cliente");
        grid.Columns.Add("Region", "Región");
        grid.Columns.Add("Amount", "Importe");

        grid.Rows.Add("PED-1001", "Ana Torres", "Norte", "1250.50");
        grid.Rows.Add("PED-1002", "Luis Méndez", "Centro", "890.00");
        grid.Rows.Add("PED-1003", "Sofía Ramírez", "Sur", "2340.75");
        grid.Rows.Add("PED-1004", "Carlos Ibáñez", "Norte", "450.25");
        grid.Rows.Add("PED-1005", "Marta Soler", "Centro", "1780.00");

        return grid;
    }

    private Control CreateChartDemo()
    {
        var chart = new Basalto.WinForms.Controls.Chart
        {
            Size = new Size(600, 300),
            Title = "Ventas mensuales",
            Kind = Basalto.Core.Charts.ChartKind.Line,
            Series =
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
            ],
        };

        return chart;
    }

    private Control CreateDonutChartDemo()
    {
        var chart = new Basalto.WinForms.Controls.DonutChart
        {
            Size = new Size(300, 300),
            Title = "Cuota de mercado 2024",
            Slices =
            [
                new DonutSlice { Label = "Producto A", Value = 45 },
                new DonutSlice { Label = "Producto B", Value = 25 },
                new DonutSlice { Label = "Producto C", Value = 18 },
                new DonutSlice { Label = "Otros", Value = 12 },
            ],
        };

        return chart;
    }

    private Control CreateSparklineDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var line = new Basalto.WinForms.Controls.Sparkline
        {
            Kind = Basalto.Core.Charts.SparklineKind.Line,
            Values = [4, 7, 3, 9, 6, 8, 5, 10, 7, 4, 6, 8],
            Size = new Size(200, 50),
        };

        var area = new Basalto.WinForms.Controls.Sparkline
        {
            Kind = Basalto.Core.Charts.SparklineKind.Area,
            Values = [4, 7, 3, 9, 6, 8, 5, 10, 7, 4, 6, 8],
            Size = new Size(200, 50),
        };

        var column = new Basalto.WinForms.Controls.Sparkline
        {
            Kind = Basalto.Core.Charts.SparklineKind.Column,
            Values = [4, 7, 3, 9, 6, 8, 5, 10, 7, 4, 6, 8],
            Size = new Size(200, 50),
        };

        panel.Controls.AddRange([line, area, column]);
        return panel;
    }

    private Control CreateDatePickerDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.DatePicker { Label = "Fecha", Placeholder = "Seleccionar fecha" };
        var withHelper = new Basalto.WinForms.Controls.DatePicker { Label = "Nacimiento", HelperText = "Formato DD/MM/AAAA" };
        var error = new Basalto.WinForms.Controls.DatePicker { Label = "Entrega", ErrorText = "Esta fecha es obligatoria." };
        var readOnly = new Basalto.WinForms.Controls.DatePicker { Label = "Solo lectura", Enabled = false };
        var disabled = new Basalto.WinForms.Controls.DatePicker { Label = "Desactivado", Enabled = false };

        panel.Controls.AddRange([normal, withHelper, error, readOnly, disabled]);
        return panel;
    }

    private Control CreateTabsDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var tabs = new Basalto.WinForms.Controls.Tabs
        {
            Size = new Size(300, 44),
        };
        tabs.Items.Add("Perfil");
        tabs.Items.Add("Configuración");
        tabs.Items.Add("Facturación");
        tabs.SelectedValue = "Perfil";
        tabs.SelectionChanged += (_, _) =>
        {
            _tabsStatusLabel.Text = $"Pestaña activa: {tabs.SelectedValue}";
        };

        _tabsStatusLabel = new Label
        {
            Text = "Pestaña activa: Perfil",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
        };

        panel.Controls.AddRange([tabs, _tabsStatusLabel]);
        return panel;
    }

    private Control CreateTreeViewDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var tree = new Basalto.WinForms.Controls.TreeView { Size = new Size(300, 220) };
        var root = tree.AddRoot("Raíz");
        var childA = root.Nodes.Add("Proyecto A");
        childA.Nodes.Add("Diseño");
        childA.Nodes.Add("Desarrollo");
        var childB = root.Nodes.Add("Proyecto B");
        childB.Nodes.Add("Pruebas");
        childB.Nodes.Add("Despliegue");
        root.Expand();

        panel.Controls.Add(tree);
        return panel;
    }

    private Control CreateTimePickerDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.TimePicker { Label = "Hora", SizeMode = Basalto.Core.Controls.TimePickerSize.Medium };
        var withHelper = new Basalto.WinForms.Controls.TimePicker { Label = "Cita", HelperText = "Formato HH:mm" };
        var error = new Basalto.WinForms.Controls.TimePicker { Label = "Entrega", ErrorText = "Selecciona una hora válida." };
        var readOnly = new Basalto.WinForms.Controls.TimePicker { Label = "Solo lectura", IsReadOnly = true, Value = new TimeSpan(9, 0, 0) };
        var disabled = new Basalto.WinForms.Controls.TimePicker { Label = "Desactivado", Enabled = false };

        panel.Controls.AddRange([normal, withHelper, error, readOnly, disabled]);
        return panel;
    }

    private Control CreateColorPickerDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.ColorPicker { Label = "Color", Value = "#2D5BFF" };
        var withHelper = new Basalto.WinForms.Controls.ColorPicker { Label = "Acento", HelperText = "Formato #RRGGBB", Value = "#1E46E0" };
        var error = new Basalto.WinForms.Controls.ColorPicker { Label = "Error", ErrorText = "Color no válido." };
        var readOnly = new Basalto.WinForms.Controls.ColorPicker { Label = "Solo lectura", Value = "#0F1F5E", IsReadOnly = true };
        var disabled = new Basalto.WinForms.Controls.ColorPicker { Label = "Desactivado", Value = "#9DB4FF", Enabled = false };

        panel.Controls.AddRange([normal, withHelper, error, readOnly, disabled]);
        return panel;
    }

    private Control CreateSliderDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.Slider { Minimum = 0, Maximum = 100, Value = 50 };
        var ranged = new Basalto.WinForms.Controls.Slider { Minimum = -20, Maximum = 50, Value = 21, Step = 1 };
        var disabled = new Basalto.WinForms.Controls.Slider { Value = 75, Enabled = false };

        panel.Controls.AddRange([normal, ranged, disabled]);
        return panel;
    }

    private Control CreateRatingDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.Rating { Value = 3.5 };
        var small = new Basalto.WinForms.Controls.Rating { Value = 4, SizeMode = Basalto.Core.Controls.RatingSize.Small };
        var large = new Basalto.WinForms.Controls.Rating { Value = 2, SizeMode = Basalto.Core.Controls.RatingSize.Large };
        var readOnly = new Basalto.WinForms.Controls.Rating { Value = 5, ReadOnly = true };
        var disabled = new Basalto.WinForms.Controls.Rating { Value = 2, Enabled = false };

        panel.Controls.AddRange([normal, small, large, readOnly, disabled]);
        return panel;
    }

    private Control CreateFileInputDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.FileInput { Label = "Archivo", Placeholder = "Seleccionar archivo" };
        var withHelper = new Basalto.WinForms.Controls.FileInput { Label = "Documento", HelperText = "Formatos admitidos: PDF, imagen" };
        var error = new Basalto.WinForms.Controls.FileInput { Label = "Entrada", ErrorText = "Selecciona un archivo válido." };
        var readOnly = new Basalto.WinForms.Controls.FileInput { Label = "Solo lectura", Value = "documento.pdf", IsReadOnly = true };
        var disabled = new Basalto.WinForms.Controls.FileInput { Label = "Desactivado", Value = "archivo.pdf", Enabled = false };

        panel.Controls.AddRange([normal, withHelper, error, readOnly, disabled]);
        return panel;
    }

    private Control CreateDialogDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var status = new Label
        {
            Text = "Resultado: ninguno",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
        };

        var open = new Basalto.WinForms.Controls.Button { Text = "Abrir diálogo" };
        open.Click += (_, _) =>
        {
            using var dialog = CreateStyledDialog();
            status.Text = dialog.ShowDialog(this) == DialogResult.OK
                ? "Resultado: Aceptar"
                : "Resultado: Cancelar";
        };

        panel.Controls.AddRange([open, status]);
        return panel;
    }

    private Form CreateStyledDialog()
    {
        var dialog = new Form
        {
            Text = "Confirmar acción",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            BackColor = BasaltoTheme.SurfaceRaised,
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            ClientSize = new Size(380, 180),
            Padding = new Padding(24),
        };

        var message = new Label
        {
            Text = "¿Está seguro de que desea realizar esta acción?",
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 60,
        };

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 44,
            WrapContents = false,
        };

        var accept = new Basalto.WinForms.Controls.Button
        {
            Text = "Aceptar",
            Variant = ButtonVariant.Primary,
            Width = 96,
            DialogResult = DialogResult.OK,
        };

        var cancel = new Basalto.WinForms.Controls.Button
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Secondary,
            Width = 96,
            Margin = new Padding(0, 0, 8, 0),
            DialogResult = DialogResult.Cancel,
        };

        actions.Controls.AddRange([accept, cancel]);
        dialog.Controls.Add(message);
        dialog.Controls.Add(actions);
        dialog.AcceptButton = accept;
        dialog.CancelButton = cancel;

        return dialog;
    }

    private Control CreateNotificationDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var notification = new Basalto.WinForms.Controls.Notification
        {
            Title = "Operación completada",
            Message = "La operación se ha completado con éxito.",
            ConfirmText = "Aceptar",
            CancelText = "Cerrar",
            Size = new Size(380, 150),
            Timeout = 600000,
        };

        var status = new Label
        {
            Text = "Resultado: ninguno",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
        };

        notification.OnConfirm = (_, value) => status.Text = $"Resultado: {value}";
        notification.OnCancel = (_, value) => status.Text = $"Resultado: {value}";

        var open = new Basalto.WinForms.Controls.Button { Text = "Mostrar notificación" };
        open.Click += (_, _) =>
        {
            status.Text = "Resultado: ninguno";
            notification.IsOpen = true;
        };

        panel.Controls.AddRange([open, notification, status]);
        notification.IsOpen = true;
        return panel;
    }

    private Control CreatePlaceholderDemo()
    {
        return new Label
        {
            Text = "Demo no disponible todavía.",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
        };
    }
}
