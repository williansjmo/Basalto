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
    private readonly SplitContainer _splitContainer;
    private readonly Panel _leftPanel;
    private readonly Panel _leftHeaderPanel;
    private readonly Panel _themePanel;
    private readonly Panel _rightPanel;
    private readonly Panel _rightHeaderPanel;
    private readonly ListBox _controlList;
    private readonly Panel _demoPanel;
    private readonly Label _leftTitleLabel;
    private readonly Label _leftSubtitleLabel;
    private readonly Label _themeLabel;
    private readonly Label _titleLabel;
    private readonly Label _summaryLabel;
    private readonly System.Windows.Forms.ComboBox _themeSelector;
    private Label _tabsStatusLabel = new();
    private string? _currentSlug;

    /// <summary>Initializes a new instance of the <see cref="MainForm"/> class.</summary>
    public MainForm()
    {
        Text = "Galería de Basalto - WinForms";
        Size = new Size(1100, 750);
        MinimumSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = BasaltoTheme.SurfaceBase;

        _splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            FixedPanel = FixedPanel.Panel1,
            SplitterWidth = 1,
            BackColor = BasaltoTheme.BorderHairline,
        };

        // Left panel - control list
        _leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = BasaltoTheme.SurfaceRaised,
        };

        _leftHeaderPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 88,
            Padding = new Padding(16, 16, 16, 8),
            BackColor = BasaltoTheme.SurfaceRaised,
        };

        _leftTitleLabel = new Label
        {
            Text = "Basalto",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            AutoSize = true,
            Location = new Point(0, 0),
        };

        _leftSubtitleLabel = new Label
        {
            Text = "Galería de controles WinForms",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
            Location = new Point(0, 36),
        };

        _leftHeaderPanel.Controls.Add(_leftSubtitleLabel);
        _leftHeaderPanel.Controls.Add(_leftTitleLabel);

        _themePanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 76,
            Padding = new Padding(16, 8, 16, 12),
            BackColor = BasaltoTheme.SurfaceRaised,
        };

        _themeLabel = new Label
        {
            Text = "Tema",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
            Location = new Point(0, 0),
        };

        _themeSelector = new System.Windows.Forms.ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = BasaltoTheme.SurfaceBase,
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            Location = new Point(0, 24),
            Width = 220,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };
        _themeSelector.Items.AddRange(["Claro", "Oscuro", "Alto contraste"]);
        _themeSelector.SelectedIndex = 0;
        _themeSelector.SelectedIndexChanged += ThemeSelector_SelectedIndexChanged;

        _themePanel.Controls.Add(_themeSelector);
        _themePanel.Controls.Add(_themeLabel);

        _controlList = new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = BasaltoTheme.SurfaceRaised,
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10),
            ItemHeight = 28,
            IntegralHeight = false,
            DrawMode = DrawMode.OwnerDrawFixed,
        };
        _controlList.Items.AddRange(GalleryCatalog.Controls.ToArray());
        _controlList.DisplayMember = nameof(GalleryControl.Name);
        _controlList.DrawItem += ControlList_DrawItem;
        _controlList.SelectedIndexChanged += ControlList_SelectedIndexChanged;

        _leftPanel.Controls.Add(_controlList);
        _leftPanel.Controls.Add(_themePanel);
        _leftPanel.Controls.Add(_leftHeaderPanel);

        // Right panel - demo area
        _rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = BasaltoTheme.SurfaceBase,
            AutoScroll = true,
        };

        _rightHeaderPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 104,
            Padding = new Padding(32, 24, 32, 8),
            BackColor = BasaltoTheme.SurfaceBase,
        };

        _titleLabel = new Label
        {
            Text = "Selecciona un control",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            AutoSize = true,
            Location = new Point(0, 0),
        };

        _summaryLabel = new Label
        {
            Text = string.Empty,
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
            MaximumSize = new Size(700, 0),
            Location = new Point(0, 42),
        };

        _rightHeaderPanel.Controls.Add(_summaryLabel);
        _rightHeaderPanel.Controls.Add(_titleLabel);

        _demoPanel = new Panel
        {
            Location = new Point(32, 112),
            Size = new Size(700, 400),
            BackColor = BasaltoTheme.SurfaceBase,
        };

        _rightPanel.Controls.Add(_demoPanel);
        _rightPanel.Controls.Add(_rightHeaderPanel);

        _splitContainer.Panel1.Controls.Add(_leftPanel);
        _splitContainer.Panel2.Controls.Add(_rightPanel);
        Controls.Add(_splitContainer);

        // Select first control
        if (_controlList.Items.Count > 0)
        {
            _controlList.SelectedIndex = 0;
        }
    }

    /// <inheritdoc />
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_splitContainer.Width > 700)
        {
            _splitContainer.Panel1MinSize = 200;
            _splitContainer.Panel2MinSize = 300;
            _splitContainer.SplitterDistance = 270;
        }
    }

    private void ControlList_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0)
        {
            return;
        }

        bool selected = (e.State & DrawItemState.Selected) != 0;
        bool hovered = (e.State & DrawItemState.HotLight) != 0;
        Color back = selected
            ? BasaltoTheme.SelectionContainer
            : hovered ? BasaltoTheme.SurfaceSunken : BasaltoTheme.SurfaceRaised;
        Color fore = selected ? BasaltoTheme.SelectionOnContainer : BasaltoTheme.OnSurfacePrimary;
        using (var brush = new SolidBrush(back))
        {
            e.Graphics.FillRectangle(brush, e.Bounds);
        }

        string text = LookupItemText(e.Index);
        TextRenderer.DrawText(
            e.Graphics,
            text,
            e.Font ?? _controlList.Font,
            new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
            fore,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    private string LookupItemText(int index)
    {
        if (index >= 0 && index < _controlList.Items.Count && _controlList.Items[index] is GalleryControl control)
        {
            return control.Name;
        }

        return string.Empty;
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
        ApplyChromeTheme();
        if (!string.IsNullOrEmpty(_currentSlug))
        {
            ShowDemo(_currentSlug);
        }
    }

    private void ApplyChromeTheme()
    {
        BackColor = BasaltoTheme.SurfaceBase;
        _splitContainer.BackColor = BasaltoTheme.BorderHairline;
        _leftPanel.BackColor = BasaltoTheme.SurfaceRaised;
        _leftHeaderPanel.BackColor = BasaltoTheme.SurfaceRaised;
        _leftTitleLabel.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _leftSubtitleLabel.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        _themePanel.BackColor = BasaltoTheme.SurfaceRaised;
        _themeLabel.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        _themeSelector.BackColor = BasaltoTheme.SurfaceBase;
        _themeSelector.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _controlList.BackColor = BasaltoTheme.SurfaceRaised;
        _controlList.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _rightPanel.BackColor = BasaltoTheme.SurfaceBase;
        _rightHeaderPanel.BackColor = BasaltoTheme.SurfaceBase;
        _titleLabel.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _summaryLabel.ForeColor = BasaltoTheme.OnSurfaceSecondary;
        _demoPanel.BackColor = BasaltoTheme.SurfaceBase;
        _controlList.Invalidate();
    }

    private void ClearDemo()
    {
        while (_demoPanel.Controls.Count > 0)
        {
            Control old = _demoPanel.Controls[0];
            _demoPanel.Controls.RemoveAt(0);
            old.Dispose();
        }
    }

    private void ShowDemo(string slug)
    {
        _currentSlug = slug;
        ClearDemo();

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
        ApplyDemoBackColor(demo);
        _demoPanel.Controls.Add(demo);
        _demoPanel.Size = new Size(Math.Max(demo.Width, 400), Math.Max(demo.Height, 80));
        _rightPanel.AutoScrollMinSize = new Size(_demoPanel.Right + 32, _demoPanel.Bottom + 32);
        _rightPanel.Invalidate();
    }

    private static void ApplyDemoBackColor(Control control)
    {
        Type type = control.GetType();
        if (type.Namespace == "System.Windows.Forms")
        {
            if (control is Panel or FlowLayoutPanel or TableLayoutPanel)
            {
                control.BackColor = BasaltoTheme.SurfaceBase;
            }

            if (control is Label label && label.ForeColor == SystemColors.ControlText)
            {
                label.ForeColor = BasaltoTheme.OnSurfaceSecondary;
            }
        }

        foreach (Control child in control.Controls)
        {
            ApplyDemoBackColor(child);
        }
    }

    private Control CreateButtonDemo()
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            MaximumSize = new Size(700, 0),
        };

        panel.Controls.AddRange(
        [
            new Basalto.WinForms.Controls.Button { Text = "Primary", Variant = ButtonVariant.Primary },
            new Basalto.WinForms.Controls.Button { Text = "Secondary", Variant = ButtonVariant.Secondary },
            new Basalto.WinForms.Controls.Button { Text = "Outline", Variant = ButtonVariant.Outline },
            new Basalto.WinForms.Controls.Button { Text = "Ghost", Variant = ButtonVariant.Ghost },
            new Basalto.WinForms.Controls.Button { Text = "Danger", Variant = ButtonVariant.Danger },
            new Basalto.WinForms.Controls.Button { Text = "Loading", IsLoading = true },
            new Basalto.WinForms.Controls.Button { Text = "Disabled", Enabled = false },
            new Basalto.WinForms.Controls.Button { Text = "Small", ButtonSizeMode = Core.Controls.ButtonSize.Small },
            new Basalto.WinForms.Controls.Button { Text = "Large", ButtonSizeMode = Core.Controls.ButtonSize.Large },
        ]);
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
        var bus = new Basalto.WinForms.Controls.ToggleButton { Text = "Cargando", IsLoading = true };
        var small = new Basalto.WinForms.Controls.ToggleButton { Text = "Pequeño", ButtonSizeMode = Core.Controls.ButtonSize.Small };
        var large = new Basalto.WinForms.Controls.ToggleButton { Text = "Grande", ButtonSizeMode = Core.Controls.ButtonSize.Large };

        panel.Controls.AddRange([uncheckedBtn, checkedBtn, disabledBtn, bus, small, large]);
        return panel;
    }

    private Control CreateTextBoxDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.TextBox { Label = "Nombre", Placeholder = "Escribe tu nombre", HelperText = "Como aparece en tu documento.", Width = 320 };
        var error = new Basalto.WinForms.Controls.TextBox { Label = "Correo", ErrorText = "Introduce un correo válido.", Width = 320 };
        var required = new Basalto.WinForms.Controls.TextBox { Label = "Empresa", Required = true, Width = 320 };
        var readOnly = new Basalto.WinForms.Controls.TextBox { Label = "Solo lectura", Text = "Valor fijo", IsReadOnly = true, Width = 320 };
        var disabled = new Basalto.WinForms.Controls.TextBox { Label = "Desactivado", Text = "No editable", Enabled = false, Width = 320 };
        var small = new Basalto.WinForms.Controls.TextBox { Label = "Pequeño", TextBoxSizeMode = Core.Controls.TextBoxSize.Small, Width = 320 };

        panel.Controls.AddRange([normal, error, required, readOnly, disabled, small]);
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
        var checkedDisabled = new Basalto.WinForms.Controls.ToggleSwitch { Label = "Marcado deshabilitado", IsChecked = true, Enabled = false };
        var small = new Basalto.WinForms.Controls.ToggleSwitch { Label = "Pequeño", ToggleSwitchSizeMode = Core.Controls.ToggleSwitchSize.Small, IsChecked = true };
        var large = new Basalto.WinForms.Controls.ToggleSwitch { Label = "Grande", ToggleSwitchSizeMode = Core.Controls.ToggleSwitchSize.Large, IsChecked = true };

        panel.Controls.AddRange([off, on, disabled, checkedDisabled, small, large]);
        return panel;
    }

    private Control CreateComboBoxDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.ComboBox { Label = "Plan", Width = 280 };
        normal.Items.AddRange(["Básico", "Estándar", "Premium"]);
        normal.SelectedIndex = 1;

        var withHelper = new Basalto.WinForms.Controls.ComboBox { Label = "Región", HelperText = "Puedes cambiarlo más tarde.", Width = 280 };
        withHelper.Items.AddRange(["Norte", "Centro", "Sur"]);

        var required = new Basalto.WinForms.Controls.ComboBox { Label = "Categoría", Required = true, Width = 280 };
        required.Items.AddRange(["A", "B", "C"]);

        var error = new Basalto.WinForms.Controls.ComboBox { Label = "Campo con error", ErrorText = "Selecciona una opción.", Width = 280 };
        error.Items.AddRange(["Opción 1", "Opción 2"]);

        var readOnly = new Basalto.WinForms.Controls.ComboBox { Label = "Solo lectura", IsReadOnly = true, Width = 280 };
        readOnly.Items.AddRange(["Fijo"]);
        readOnly.SelectedIndex = 0;

        var disabled = new Basalto.WinForms.Controls.ComboBox { Label = "Desactivado", Enabled = false, Width = 280 };
        disabled.Items.AddRange(["Bloqueado"]);

        panel.Controls.AddRange([normal, withHelper, required, error, readOnly, disabled]);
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

        var progress25 = new Basalto.WinForms.Controls.ProgressBar { Value = 25, Width = 320 };
        var progress60 = new Basalto.WinForms.Controls.ProgressBar { Value = 60, Width = 320 };
        var progress100 = new Basalto.WinForms.Controls.ProgressBar { Value = 100, Width = 320 };
        var indeterminate = new Basalto.WinForms.Controls.ProgressBar { IsIndeterminate = true, Width = 320 };

        panel.Controls.AddRange([progress25, progress60, progress100, indeterminate]);
        return panel;
    }

    private Control CreateProgressRingDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };

        var small = new Basalto.WinForms.Controls.ProgressRing { IsIndeterminate = true, ProgressRingSizeMode = Core.Controls.ProgressRingSize.Small };
        var medium = new Basalto.WinForms.Controls.ProgressRing { IsIndeterminate = true };
        var large = new Basalto.WinForms.Controls.ProgressRing { IsIndeterminate = true, ProgressRingSizeMode = Core.Controls.ProgressRingSize.Large };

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
        var grid = new Basalto.WinForms.Controls.DataGrid
        {
            Size = new Size(640, 276),
            PageSize = 5,
            TotalCount = 12,
        };
        grid.Columns.Add("Id", "Pedido");
        grid.Columns.Add("Customer", "Cliente");
        grid.Columns.Add("Region", "Región");
        grid.Columns.Add("Amount", "Importe");

        grid.Rows.Add("PED-1001", "Ana Torres", "Norte", "1250.50");
        grid.Rows.Add("PED-1002", "Luis Méndez", "Centro", "890.00");
        grid.Rows.Add("PED-1003", "Sofía Ramírez", "Sur", "2340.75");
        grid.Rows.Add("PED-1004", "Carlos Ibáñez", "Norte", "450.25");
        grid.Rows.Add("PED-1005", "Marta Soler", "Centro", "1780.00");
        grid.Rows.Add("PED-1006", "Diego Navarro", "Norte", "610.00");
        grid.Rows.Add("PED-1007", "Lucía Ortega", "Sur", "1980.40");
        grid.Rows.Add("PED-1008", "Pablo Gil", "Centro", "720.15");
        grid.Rows.Add("PED-1009", "Elena Castro", "Norte", "1450.90");
        grid.Rows.Add("PED-1010", "Raúl Peña", "Sur", "335.00");
        grid.Rows.Add("PED-1011", "Inés Vargas", "Centro", "2210.60");
        grid.Rows.Add("PED-1012", "Hugo Reyes", "Norte", "980.30");
        grid.Rows[0].Selected = true;

        return grid;
    }

    private Control CreateChartDemo()
    {
        var chart = new Basalto.WinForms.Controls.Chart
        {
            Size = new Size(620, 320),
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
                new ChartSeries
                {
                    Name = "2025",
                    Points =
                    [
                        new ChartPoint { X = 1, Y = 48 },
                        new ChartPoint { X = 2, Y = 68 },
                        new ChartPoint { X = 3, Y = 74 },
                        new ChartPoint { X = 4, Y = 90 },
                        new ChartPoint { X = 5, Y = 77 },
                        new ChartPoint { X = 6, Y = 84 },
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

        var normal = new Basalto.WinForms.Controls.DatePicker { Label = "Fecha", Placeholder = "Seleccionar fecha", Width = 280 };
        var withHelper = new Basalto.WinForms.Controls.DatePicker { Label = "Nacimiento", HelperText = "Formato DD/MM/AAAA", IsRequired = true, Width = 280 };
        var error = new Basalto.WinForms.Controls.DatePicker { Label = "Entrega", ErrorText = "Esta fecha es obligatoria.", Width = 280 };
        var readOnly = new Basalto.WinForms.Controls.DatePicker { Label = "Solo lectura", Value = new DateTime(2026, 12, 1), IsReadOnly = true, Width = 280 };
        var disabled = new Basalto.WinForms.Controls.DatePicker { Label = "Desactivado", Enabled = false, Width = 280 };
        var small = new Basalto.WinForms.Controls.DatePicker { Label = "Pequeño", SizeMode = DatePickerSize.Small, Width = 280 };
        var large = new Basalto.WinForms.Controls.DatePicker { Label = "Grande", SizeMode = DatePickerSize.Large, Width = 280 };

        panel.Controls.AddRange([normal, withHelper, error, readOnly, disabled, small, large]);
        return panel;
    }

    private Control CreateTabsDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var tabs = new Basalto.WinForms.Controls.Tabs
        {
            Size = new Size(360, 44),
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

        var tree = new Basalto.WinForms.Controls.TreeView { Size = new Size(320, 220) };
        var root = tree.AddRoot("Raíz");
        var childA = root.Nodes.Add("Proyecto A");
        childA.Nodes.Add("Diseño");
        childA.Nodes.Add("Desarrollo");
        var childB = root.Nodes.Add("Proyecto B");
        childB.Nodes.Add("Pruebas");
        childB.Nodes.Add("Despliegue");
        root.Expand();
        tree.SelectedNode = childA;

        panel.Controls.Add(tree);
        return panel;
    }

    private Control CreateTimePickerDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.TimePicker { Label = "Hora", SizeMode = TimePickerSize.Medium, Width = 220 };
        var withHelper = new Basalto.WinForms.Controls.TimePicker { Label = "Cita", HelperText = "Formato HH:mm", IsRequired = true, Width = 220 };
        var error = new Basalto.WinForms.Controls.TimePicker { Label = "Entrega", ErrorText = "Selecciona una hora válida.", Width = 220 };
        var readOnly = new Basalto.WinForms.Controls.TimePicker { Label = "Solo lectura", IsReadOnly = true, Value = new TimeSpan(9, 0, 0), Width = 220 };
        var disabled = new Basalto.WinForms.Controls.TimePicker { Label = "Desactivado", Enabled = false, Width = 220 };
        var small = new Basalto.WinForms.Controls.TimePicker { Label = "Pequeño", SizeMode = TimePickerSize.Small, Width = 220 };
        var large = new Basalto.WinForms.Controls.TimePicker { Label = "Grande", SizeMode = TimePickerSize.Large, Width = 220 };

        panel.Controls.AddRange([normal, withHelper, error, readOnly, disabled, small, large]);
        return panel;
    }

    private Control CreateColorPickerDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.ColorPicker { Label = "Color", Value = "#2D5BFF", Width = 400 };
        var withHelper = new Basalto.WinForms.Controls.ColorPicker { Label = "Acento", HelperText = "Formato #RRGGBB", IsRequired = true, Value = "#1E46E0", Width = 400 };
        var error = new Basalto.WinForms.Controls.ColorPicker { Label = "Error", ErrorText = "Color no válido.", Width = 400 };
        var readOnly = new Basalto.WinForms.Controls.ColorPicker { Label = "Solo lectura", Value = "#0F1F5E", IsReadOnly = true, Width = 400 };
        var disabled = new Basalto.WinForms.Controls.ColorPicker { Label = "Desactivado", Value = "#9DB4FF", Enabled = false, Width = 400 };

        panel.Controls.AddRange([normal, withHelper, error, readOnly, disabled]);
        return panel;
    }

    private Control CreateSliderDemo()
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
        };

        var horizontal = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
        };
        horizontal.Controls.Add(new Basalto.WinForms.Controls.Slider { Minimum = 0, Maximum = 100, Value = 50, Width = 360 });
        horizontal.Controls.Add(new Basalto.WinForms.Controls.Slider { Minimum = -20, Maximum = 50, Value = 21, Step = 1, Width = 360 });
        horizontal.Controls.Add(new Basalto.WinForms.Controls.Slider { Value = 75, Enabled = false, Width = 360 });

        var vertical = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };
        vertical.Controls.Add(new Basalto.WinForms.Controls.Slider { Vertical = true, Size = new Size(64, 150), Value = 60 });
        vertical.Controls.Add(new Basalto.WinForms.Controls.Slider { Vertical = true, Size = new Size(64, 150), Value = 30, Enabled = false });

        panel.Controls.Add(horizontal);
        panel.Controls.Add(vertical);
        return panel;
    }

    private Control CreateRatingDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.Rating { Value = 3.5 };
        var small = new Basalto.WinForms.Controls.Rating { Value = 4, SizeMode = RatingSize.Small };
        var large = new Basalto.WinForms.Controls.Rating { Value = 2, SizeMode = RatingSize.Large };
        var readOnly = new Basalto.WinForms.Controls.Rating { Value = 5, ReadOnly = true };
        var disabled = new Basalto.WinForms.Controls.Rating { Value = 2, Enabled = false };

        panel.Controls.AddRange([normal, small, large, readOnly, disabled]);
        return panel;
    }

    private Control CreateFileInputDemo()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

        var normal = new Basalto.WinForms.Controls.FileInput { Label = "Archivo", Placeholder = "Seleccionar archivo", Width = 420 };
        var withHelper = new Basalto.WinForms.Controls.FileInput { Label = "Documento", HelperText = "Formatos admitidos: PDF, imagen", IsRequired = true, Width = 420 };
        var error = new Basalto.WinForms.Controls.FileInput { Label = "Entrada", ErrorText = "Selecciona un archivo válido.", Width = 420 };
        var readOnly = new Basalto.WinForms.Controls.FileInput { Label = "Solo lectura", Value = "documento.pdf", IsReadOnly = true, Width = 420 };
        var disabled = new Basalto.WinForms.Controls.FileInput { Label = "Desactivado", Value = "archivo.pdf", Enabled = false, Width = 420 };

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

        var status = new Label
        {
            Text = "Resultado: ninguno",
            ForeColor = BasaltoTheme.OnSurfaceSecondary,
            AutoSize = true,
        };

        NotificationService? service = null;
        NotificationService GetService()
        {
            Form form = FindForm() ?? throw new InvalidOperationException("La galería debe estar dentro de un formulario.");
            return service ??= new NotificationService(form);
        }

        var showSuccess = new Basalto.WinForms.Controls.Button { Text = "Mostrar notificación", Width = 200 };
        showSuccess.Click += (_, _) =>
        {
            status.Text = "Resultado: ninguno";
            GetService().Notify(new NotificationMessage
            {
                Title = "Operación completada",
                Message = "La operación se ha completado con éxito.",
                Severity = InfoBarSeverity.Success,
                Timeout = 5000,
            });
        };

        var showError = new Basalto.WinForms.Controls.Button { Text = "Notificación de error", Width = 200 };
        showError.Click += (_, _) =>
        {
            status.Text = "Resultado: ninguno";
            GetService().Notify(new NotificationMessage
            {
                Title = "Error",
                Message = "No se pudo completar la operación. Inténtalo de nuevo.",
                Severity = InfoBarSeverity.Error,
                Timeout = 5000,
            });
        };

        var showWarning = new Basalto.WinForms.Controls.Button { Text = "Notificación de aviso", Width = 200 };
        showWarning.Click += (_, _) =>
        {
            status.Text = "Resultado: ninguno";
            GetService().Notify(new NotificationMessage
            {
                Title = "Atención",
                Message = "Quedan pocos créditos disponibles en tu plan.",
                Severity = InfoBarSeverity.Warning,
                Timeout = 5000,
            });
        };

        var showAction = new Basalto.WinForms.Controls.Button { Text = "Notificación con acciones", Width = 200 };
        showAction.Click += (_, _) =>
        {
            status.Text = "Resultado: ninguno";
            GetService().Notify(new NotificationMessage
            {
                Title = "Cambios sin guardar",
                Message = "¿Quieres guardar los cambios antes de salir?",
                Severity = InfoBarSeverity.Informational,
                Timeout = 0,
                ConfirmText = "Guardar",
                CancelText = "Descartar",
                OnConfirm = (_, value) => status.Text = $"Resultado: {(value ? "Confirmado" : "Cancelado")}",
                OnCancel = (_, value) => status.Text = $"Resultado: {(value ? "Confirmado" : "Cancelado")}",
            });
        };

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            MaximumSize = new Size(430, 0),
        };
        buttons.Controls.AddRange([showSuccess, showError, showWarning, showAction]);

        panel.Controls.AddRange([buttons, status]);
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
