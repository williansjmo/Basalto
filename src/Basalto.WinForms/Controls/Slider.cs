using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A slider for selecting a numeric value within a range, styled with Basalto colors.
/// </summary>
[ToolboxItem(true)]
[Description("A slider for selecting a numeric value within a range, styled with Basalto colors.")]
public class Slider : Control
{
    private readonly TrackBar _trackBar = new();
    private double _minimum;
    private double _maximum = 100;
    private double _step = 1;
    private double _value;

    /// <summary>Gets or sets the current value.</summary>
    [Description("Gets or sets the current value.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Value
    {
        get => _value;
        set
        {
            value = Math.Clamp(value, _minimum, _maximum);
            if (_value != value)
            {
                _value = value;
                _trackBar.Value = (int)Math.Round(value);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the minimum value.</summary>
    [Description("Gets or sets the minimum value.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Minimum
    {
        get => _minimum;
        set
        {
            if (_minimum != value)
            {
                _minimum = value;
                _trackBar.Minimum = (int)Math.Round(value);
                Value = Value;
            }
        }
    }

    /// <summary>Gets or sets the maximum value.</summary>
    [Description("Gets or sets the maximum value.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Maximum
    {
        get => _maximum;
        set
        {
            if (_maximum != value)
            {
                _maximum = value;
                _trackBar.Maximum = (int)Math.Round(value);
                Value = Value;
            }
        }
    }

    /// <summary>Gets or sets the step increment.</summary>
    [Description("Gets or sets the step increment.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Step
    {
        get => _step;
        set
        {
            if (_step != value)
            {
                _step = value;
                _trackBar.TickFrequency = (int)Math.Round(value);
            }
        }
    }

    /// <summary>Gets or sets whether the slider is stacked vertically.</summary>
    [Description("Gets or sets whether the slider is stacked vertically.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Vertical
    {
        get => _trackBar.Orientation == Orientation.Vertical;
        set => _trackBar.Orientation = value ? Orientation.Vertical : Orientation.Horizontal;
    }

    /// <summary>Gets or sets whether the slider is disabled.</summary>
    [Description("Gets or sets whether the slider is disabled.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsDisabled
    {
        get => !Enabled;
        set
        {
            Enabled = !value;
            _trackBar.Enabled = !value;
            Invalidate();
        }
    }

    /// <summary>Initializes a new instance of the <see cref="Slider"/> class.</summary>
    public Slider()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        MinimumSize = new Size(150, 40);
        Size = new Size(300, 40);

        _trackBar.Minimum = 0;
        _trackBar.Maximum = 100;
        _trackBar.TickFrequency = 1;
        _trackBar.Value = 0;
        _trackBar.ValueChanged += (_, _) =>
        {
            _value = _trackBar.Value;
            Invalidate();
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(_trackBar, 0, 0);

        // Track visual line drawn in OnPaint over the control surface
        Controls.Add(layout);

        UpdateLayout();
        EnabledChanged += (_, _) => Invalidate();
    }

    private void UpdateLayout()
    {
        _trackBar.Height = Vertical ? 200 : 40;
        _trackBar.Width = Vertical ? 40 : 200;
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
        var backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        var borderColor = enabled ? BasaltoTheme.BorderControl : BasaltoTheme.BorderHairline;

        using var path = CreateRoundedRectanglePath(bounds, 10);
        using var brush = new SolidBrush(backColor);
        using var pen = new Pen(borderColor, 1);
        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);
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
}
