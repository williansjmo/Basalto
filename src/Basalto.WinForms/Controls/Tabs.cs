using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A tab bar with an active tab indicator, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A tab bar with an active tab indicator, painted with Basalto styling.")]
public class Tabs : Control
{
    private readonly IList<string> _items = [];
    private string? _selectedValue;
    private bool _isVertical;

    /// <summary>Gets the tab labels.</summary>
    [Description("Gets the tab labels.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public IList<string> Items => _items;

    /// <summary>Gets or sets the active tab label.</summary>
    [Description("Gets or sets the active tab label.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? SelectedValue
    {
        get => _selectedValue;
        set
        {
            if (_selectedValue != value)
            {
                _selectedValue = value;
                UpdateSelectedIndex();
                Invalidate();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>Gets the zero-based index of the active tab.</summary>
    [Description("Gets the zero-based index of the active tab.")]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get
        {
            if (_items.Count == 0 || string.IsNullOrEmpty(_selectedValue))
            {
                return -1;
            }

            for (var i = 0; i < _items.Count; i++)
            {
                if (string.Equals(_items[i], _selectedValue, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }
    }

    /// <summary>Gets or sets whether the tabs are stacked vertically.</summary>
    [Description("Gets or sets whether the tabs are stacked vertically.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsVertical
    {
        get => _isVertical;
        set
        {
            if (_isVertical != value)
            {
                _isVertical = value;
                Invalidate();
            }
        }
    }

    /// <summary>Raised when the active tab changes.</summary>
    [Description("Raised when the active tab changes.")]
    public event EventHandler? SelectionChanged;

    /// <summary>Initializes a new instance of the <see cref="Tabs"/> class.</summary>
    public Tabs()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        Size = new Size(260, 40);

        ((INotifyCollectionChanged)_items).CollectionChanged += (_, _) =>
        {
            if (string.IsNullOrEmpty(_selectedValue) && _items.Count > 0)
            {
                SelectedValue = _items[0];
            }
            else if (!Contains(_selectedValue))
            {
                SelectedValue = null;
            }

            Invalidate();
        };
    }

    private bool Contains(string? value) => value is not null && _items.Contains(value);

    private void UpdateSelectedIndex()
    {
        // SelectedValue is the source of truth; nothing else to do here.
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

        if (_items.Count == 0)
        {
            return;
        }

        var tabHeight = _isVertical ? 36 : 40;
        var count = _items.Count;
        var selectedIndex = SelectedIndex;

        for (var i = 0; i < count; i++)
        {
            var label = _items[i];
            var isSelected = string.Equals(label, _selectedValue, StringComparison.Ordinal);

            Rectangle tabRect;
            if (_isVertical)
            {
                tabRect = new Rectangle(bounds.X, bounds.Y + i * tabHeight, bounds.Width, tabHeight);
            }
            else
            {
                var tabWidth = bounds.Width / count;
                tabRect = new Rectangle(bounds.X + i * tabWidth, bounds.Y, tabWidth, tabHeight);
            }

            tabRect.Inflate(-2, -2);

            var tabBack = isSelected ? BasaltoTheme.SelectionContainer : backColor;
            var tabFore = isSelected ? BasaltoTheme.SelectionOnContainer
                : (enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled);
            var tabBorder = isSelected ? BasaltoTheme.BorderControl : borderColor;

            using var tabPath = CreateRoundedRectanglePath(tabRect, 6);
            using var tabBrush = new SolidBrush(tabBack);
            using var tabPen = new Pen(tabBorder, isSelected ? 2 : 1);
            graphics.FillPath(tabBrush, tabPath);
            graphics.DrawPath(tabPen, tabPath);

            var textSize = TextRenderer.MeasureText(label, Font);
            var textPoint = new Point(
                tabRect.X + (tabRect.Width - textSize.Width) / 2,
                tabRect.Y + (tabRect.Height - textSize.Height) / 2);
            TextRenderer.DrawText(graphics, label, Font, textPoint, tabFore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);

        if (!Enabled || _items.Count == 0)
        {
            return;
        }

        var tabHeight = _isVertical ? 36 : 40;
        var index = _isVertical ? e.Y / tabHeight : e.X * _items.Count / Width;
        if (index < 0) index = 0;
        if (index >= _items.Count) index = _items.Count - 1;

        SelectedValue = _items[index];
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Invalidate();
    }
}
