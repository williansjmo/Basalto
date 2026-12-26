using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Basalto.Wpf.Controls.Primitives;

/// <summary>
/// A canvas that delegates its rendering to an external drawing callback.
/// </summary>
public sealed class PlotCanvas : Canvas
{
    /// <summary>Initializes a new instance of the <see cref="PlotCanvas"/> class.</summary>
    public PlotCanvas()
    {
        ClipToBounds = true;
        Background = Brushes.Transparent;
        SnapsToDevicePixels = true;
    }

    /// <summary>Gets or sets the callback invoked when the canvas renders.</summary>
    public Action<DrawingContext, Size>? RenderAction { get; set; }

    /// <summary>Requests a new render pass.</summary>
    public void Refresh() => InvalidateVisual();

    /// <inheritdoc />
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        RenderAction?.Invoke(dc, RenderSize);
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        InvalidateVisual();
    }
}
