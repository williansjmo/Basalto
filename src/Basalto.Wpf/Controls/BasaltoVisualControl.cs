using System.Windows;
using System.Windows.Controls;
using Basalto.Core.Rendering;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Wpf.Rendering;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Base class for Basalto visual controls that render their chrome through the shared display list
/// from <see cref="Basalto.Rendering"/>. The control owns a <see cref="RenderingSurface"/> behind
/// native interaction primitives and re-renders automatically when the control size or the active
/// <see cref="BasaltoTheme"/> changes.
/// </summary>
public abstract class BasaltoVisualControl : Panel
{
    private readonly RenderingSurface _surface = new();
    private Theme _theme;
    private StyleResolver _resolver;
    private bool _subscribed;

    /// <summary>
    /// Initializes a new instance of the <see cref="BasaltoVisualControl"/> class.
    /// </summary>
    protected BasaltoVisualControl()
    {
        _theme = BasaltoTheme.Current;
        _resolver = new StyleResolver(_theme);

        _surface.IsHitTestVisible = false;
        Children.Add(_surface);

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets the theme used for the current rendering pass.
    /// </summary>
    protected Theme CurrentTheme => _theme;

    /// <summary>
    /// Gets the style resolver for the current theme.
    /// </summary>
    protected StyleResolver Resolver => _resolver;

    /// <summary>
    /// Gets the rendering surface that paints the display list scene.
    /// </summary>
    protected RenderingSurface Surface => _surface;

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateScene();
    }

    /// <summary>
    /// Rebuilds and assigns the render scene for the current visual state, size and theme.
    /// </summary>
    protected abstract void UpdateScene();

    /// <summary>
    /// Resolves a visual spec into a <see cref="ResolvedStyle"/> for the current state and theme.
    /// </summary>
    /// <param name="spec">Visual spec to resolve.</param>
    /// <param name="state">Interaction state.</param>
    /// <param name="variant">Optional variant name.</param>
    /// <param name="size">Size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</param>
    /// <returns>A resolved style ready to be painted.</returns>
    protected ResolvedStyle ResolveStyle(VisualSpec spec, Basalto.Rendering.VisualState state, string? variant = null, string size = "md")
    {
        return Resolver.Resolve(spec, state, variant, size);
    }

    /// <summary>
    /// Builds a render scene using a visual builder and assigns it to the surface.
    /// </summary>
    /// <param name="spec">Visual spec to build.</param>
    /// <param name="state">Interaction state.</param>
    /// <param name="build">Action that builds the scene using the spec and style.</param>
    /// <param name="variant">Optional variant name.</param>
    /// <param name="size">Size key (<c>sm</c>, <c>md</c>, <c>lg</c>).</param>
    /// <returns>The resolved style used to build the scene.</returns>
    protected ResolvedStyle UpdateScene(
        VisualSpec spec,
        Basalto.Rendering.VisualState state,
        Func<VisualSpec, ResolvedStyle, double, double, RenderScene> build,
        string? variant = null,
        string size = "md")
    {
        var style = ResolveStyle(spec, state, variant, size);
        var width = RenderSize.Width > 0 ? RenderSize.Width : Math.Max(1, DesiredSize.Width);
        var height = RenderSize.Height > 0 ? RenderSize.Height : Math.Max(1, style.Height > 0 ? style.Height : DesiredSize.Height);
        var scene = build(spec, style, width, height);
        _surface.Scene = scene;
        _surface.Theme = _theme;
        return style;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (!_subscribed)
        {
            BasaltoTheme.ThemeChanged += OnThemeChanged;
            _subscribed = true;
        }

        if (!ReferenceEquals(_theme, BasaltoTheme.Current))
        {
            ApplyTheme();
        }
        else
        {
            UpdateScene();
        }
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_subscribed)
        {
            BasaltoTheme.ThemeChanged -= OnThemeChanged;
            _subscribed = false;
        }
    }

    private void OnThemeChanged(object? sender, EventArgs e)
    {
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        _theme = BasaltoTheme.Current;
        _resolver = new StyleResolver(_theme);
        UpdateScene();
    }
}
