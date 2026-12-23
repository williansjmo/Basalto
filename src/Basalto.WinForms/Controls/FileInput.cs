using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A file input with a browse button and file name display, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A file input with a browse button and file name display, painted with Basalto styling.")]
public class FileInput : Control
{
    private string? _value;
    private string? _label;
    private string? _helperText;
    private string? _errorText;
    private string _placeholder = "Seleccionar archivo";
    private bool _readOnly;
    private readonly Label _labelControl = new();
    private readonly Panel _displayPanel = new();
    private readonly Label _fileNameLabel = new();
    private readonly Button _browseButton = new();
    private readonly Label _helperControl = new();
    private readonly Label _errorControl = new();

    /// <summary>Gets or sets the selected file name.</summary>
    [Description("Gets or sets the selected file name.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Value
    {
        get => _value;
        set
        {
            if (_value != value)
            {
                _value = value;
                _fileNameLabel.Text = value ?? Placeholder;
                _fileNameLabel.ForeColor = value != null ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceSecondary;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the associated label text.</summary>
    [Description("Gets or sets the associated label text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Label
    {
        get => _label;
        set
        {
            if (_label != value)
            {
                _label = value;
                _labelControl.Text = value;
                _labelControl.Visible = !string.IsNullOrEmpty(value);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets optional helper text shown below the input.</summary>
    [Description("Gets or sets optional helper text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? HelperText
    {
        get => _helperText;
        set
        {
            if (_helperText != value)
            {
                _helperText = value;
                _helperControl.Text = value;
                _helperControl.Visible = !string.IsNullOrEmpty(value) && string.IsNullOrEmpty(_errorText);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets optional error text. When set, the input enters the error state.</summary>
    [Description("Gets or sets optional error text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ErrorText
    {
        get => _errorText;
        set
        {
            if (_errorText != value)
            {
                _errorText = value;
                _errorControl.Text = value;
                _errorControl.Visible = !string.IsNullOrEmpty(value);
                _helperControl.Visible = !string.IsNullOrEmpty(_helperText) && string.IsNullOrEmpty(value);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    [Description("Gets or sets the placeholder text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Placeholder
    {
        get => _placeholder;
        set
        {
            if (_placeholder != value)
            {
                _placeholder = value;
                _fileNameLabel.Text = string.IsNullOrEmpty(_value) ? _placeholder : _value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether a file is required.</summary>
    [Description("Gets or sets whether a file is required.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsRequired
    {
        get => _readOnly;
        set
        {
            if (_readOnly != value)
            {
                _readOnly = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the input is read-only.</summary>
    [Description("Gets or sets whether the input is read-only.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsReadOnly
    {
        get => _readOnly;
        set
        {
            if (_readOnly != value)
            {
                _readOnly = value;
                _browseButton.Enabled = !value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="FileInput"/> class.</summary>
    public FileInput()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        MinimumSize = new Size(300, 80);
        Size = new Size(400, 80);

        _labelControl.AutoSize = true;
        _labelControl.Font = new Font(Font, FontStyle.Bold);
        _labelControl.Visible = false;

        _fileNameLabel.AutoEllipsis = true;
        _fileNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        _fileNameLabel.Dock = DockStyle.Fill;
        _fileNameLabel.Text = Placeholder;
        _fileNameLabel.ForeColor = BasaltoTheme.OnSurfaceSecondary;

        _displayPanel.Dock = DockStyle.Fill;
        _displayPanel.Padding = new Padding(10, 0, 10, 0);
        _displayPanel.Controls.Add(_fileNameLabel);
        _displayPanel.BackColor = Color.Transparent;

        _browseButton.Text = "Examinar...";
        _browseButton.FlatStyle = FlatStyle.Flat;
        _browseButton.FlatAppearance.BorderSize = 0;
        _browseButton.Width = 80;
        _browseButton.Dock = DockStyle.Right;
        _browseButton.Cursor = Cursors.Hand;
        _browseButton.Click += (_, _) =>
        {
            if (!Enabled || _readOnly) return;
            using var dialog = new OpenFileDialog { Multiselect = false, CheckFileExists = true };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Value = dialog.FileName;
            }
        };

        _helperControl.AutoSize = true;
        _helperControl.Font = new Font(Font.FontFamily, 9f);
        _helperControl.Visible = false;

        _errorControl.AutoSize = true;
        _errorControl.Font = new Font(Font.FontFamily, 9f);
        _errorControl.Visible = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 5,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(_labelControl, 0, 0);

        var inputRow = new Panel { Dock = DockStyle.Fill, Height = 40, BackColor = Color.Transparent };
        inputRow.Controls.Add(_displayPanel);
        inputRow.Controls.Add(_browseButton);
        layout.Controls.Add(inputRow, 0, 1);
        layout.Controls.Add(_helperControl, 0, 2);
        layout.Controls.Add(_errorControl, 0, 3);

        Controls.Add(layout);

        UpdateLayout();
        EnabledChanged += (_, _) => Invalidate();
    }

    private void UpdateLayout()
    {
        _displayPanel.Height = 40;
        _browseButton.Height = 40;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        var enabled = Enabled;
        var hasError = !string.IsNullOrEmpty(_errorText);

        var backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        var borderColor = !enabled ? BasaltoTheme.BorderHairline : hasError ? BasaltoTheme.DangerDefault : BasaltoTheme.BorderControl;

        using var path = CreateRoundedRectanglePath(bounds, 10);
        using var brush = new SolidBrush(backColor);
        using var pen = new Pen(borderColor, hasError ? 2 : 1);
        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);

        if (_readOnly && enabled)
        {
            using var starBrush = new SolidBrush(BasaltoTheme.DangerDefault);
            graphics.FillPath(starBrush, CreateRoundedRectanglePath(new Rectangle(bounds.Right - 14, bounds.Top + 4, 6, 6), 2));
        }
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        _browseButton.Enabled = Enabled && !_readOnly;
        _labelControl.Enabled = Enabled;
        _helperControl.Enabled = Enabled;
        _errorControl.Enabled = Enabled;
        Invalidate();
    }
}
