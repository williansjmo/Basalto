using System.Linq;
using System.Windows;
using System.Windows.Media;
using Basalto.Core.Rendering;

namespace Basalto.Wpf.Rendering;

/// <summary>
/// Implementación de <see cref="IBasaltoCanvas"/> para WPF que dibuja los nodos de una
/// <see cref="RenderScene"/> en un <see cref="DrawingContext"/>. Los colores se resuelven
/// contra la paleta semántica del <see cref="Basalto.Core.Theming.Theme"/> activo.
/// </summary>
public sealed class WpfCanvas : IBasaltoCanvas
{
    private readonly DrawingContext _context;
    private readonly Basalto.Core.Theming.Theme _theme;
    private readonly Basalto.Rendering.StyleResolver _resolver;

    /// <summary>
    /// Inicializa un lienzo WPF.
    /// </summary>
    /// <param name="context">Contexto de dibujo de WPF destino.</param>
    /// <param name="theme">Tema activo para resolver los tokens de color.</param>
    public WpfCanvas(DrawingContext context, Basalto.Core.Theming.Theme theme)
    {
        _context = context;
        _theme = theme;
        _resolver = new Basalto.Rendering.StyleResolver(theme);
    }

    /// <summary>Dibuja un rectángulo rellenado y/o con borde.</summary>
    public void DrawRectangle(SceneRectangle rectangle)
    {
        var geometry = new RectangleGeometry(
            new Rect(rectangle.Bounds.X, rectangle.Bounds.Y, rectangle.Bounds.Width, rectangle.Bounds.Height));

        if (rectangle.CornerRadius > 0)
        {
            geometry.RadiusX = rectangle.CornerRadius;
            geometry.RadiusY = rectangle.CornerRadius;
        }

        geometry.Freeze();

        var fill = ResolveFill(rectangle.FillToken, rectangle.FillOpacity);
        var pen = rectangle.Stroke is { } stroke ? CreatePen(stroke) : null;

        _context.DrawGeometry(fill, pen, geometry);
    }

    /// <summary>Dibuja un segmento de línea.</summary>
    public void DrawLine(SceneLine line)
    {
        var geometry = new LineGeometry(
            new Point(line.Start.X, line.Start.Y),
            new Point(line.End.X, line.End.Y));
        geometry.Freeze();

        if (line.Stroke is { } stroke)
        {
            var pen = CreatePen(stroke);
            if (pen is not null)
            {
                _context.DrawGeometry(null, pen, geometry);
            }
        }
    }

    /// <summary>Dibuja una polilínea abierta o un polígono cerrado.</summary>
    public void DrawPolyline(ScenePolyline polyline)
    {
        var geometry = new PathGeometry();
        var figure = new PathFigure
        {
            StartPoint = new Point(polyline.Points[0].X, polyline.Points[0].Y),
            IsClosed = polyline.IsClosed,
        };

        foreach (var point in polyline.Points.Skip(1))
        {
            figure.Segments.Add(new LineSegment(new Point(point.X, point.Y), true));
        }

        geometry.Figures.Add(figure);
        geometry.Freeze();

        var fill = ResolveFill(polyline.FillToken, polyline.FillOpacity);
        var pen = polyline.Stroke is { } stroke ? CreatePen(stroke) : null;

        _context.DrawGeometry(fill, pen, geometry);
    }

    /// <summary>Dibuja un círculo.</summary>
    public void DrawCircle(SceneCircle circle)
    {
        var geometry = new EllipseGeometry(
            new Point(circle.Center.X, circle.Center.Y),
            circle.Radius,
            circle.Radius);
        geometry.Freeze();

        var fill = ResolveFill(circle.FillToken, circle.FillOpacity);
        var pen = circle.Stroke is { } stroke ? CreatePen(stroke) : null;

        _context.DrawGeometry(fill, pen, geometry);
    }

    /// <summary>Dibuja una línea de texto.</summary>
    public void DrawText(SceneText text)
    {
        var color = ResolveColor(text.ColorToken);
        var brush = color is { } c
            ? new SolidColorBrush(c.ToWpfColor()) { Opacity = c.A / 255.0 }
            : Brushes.Transparent;
        brush.Freeze();

        var formattedText = new FormattedText(
            text.Text,
            System.Globalization.CultureInfo.InvariantCulture,
            GetFlowDirection(text.Anchor),
            new Typeface(
                new FontFamily("Segoe UI"),
                GetFontStyle(text.Weight),
                GetFontWeight(text.Weight),
                FontStretches.Normal),
            text.FontSize,
            brush,
            96.0);

        var point = GetAnchorPoint(text);
        _context.DrawText(formattedText, point);
    }

    private SolidColorBrush? ResolveFill(string? token, double opacity)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var color = ResolveColor(token);
        if (color is null)
        {
            return null;
        }

        var wpfColor = color.Value.ToWpfColor();
        if (opacity < 1.0)
        {
            wpfColor = Color.FromArgb((byte)(wpfColor.A * opacity), wpfColor.R, wpfColor.G, wpfColor.B);
        }

        return new SolidColorBrush(wpfColor) { Opacity = 1.0 };
    }

    private Pen? CreatePen(SceneStroke stroke)
    {
        var color = ResolveColor(stroke.ColorToken);
        if (color is null)
        {
            return null;
        }

        var wpfColor = color.Value.ToWpfColor();
        if (stroke.Opacity < 1.0)
        {
            wpfColor = Color.FromArgb((byte)(wpfColor.A * stroke.Opacity), wpfColor.R, wpfColor.G, wpfColor.B);
        }

        var pen = new Pen(new SolidColorBrush(wpfColor) { Opacity = 1.0 }, stroke.Width)
        {
            LineJoin = PenLineJoin.Round,
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
        };

        if (stroke.IsDashed && stroke.DashPattern.Count > 0)
        {
            pen.DashStyle = new DashStyle(stroke.DashPattern.Select(d => d).ToArray(), 0);
        }

        pen.Freeze();
        return pen;
    }

    private Basalto.Core.Theming.BasaltoColor? ResolveColor(string token)
    {
        if (string.Equals(token, "transparent", System.StringComparison.OrdinalIgnoreCase)
            || string.Equals(token, "none", System.StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return _resolver.ResolveColor(Basalto.Rendering.TokenRef.FromReference(token));
    }

    private static FlowDirection GetFlowDirection(SceneTextAnchor anchor) =>
        anchor switch
        {
            SceneTextAnchor.End => FlowDirection.RightToLeft,
            _ => FlowDirection.LeftToRight,
        };

    private static FontStyle GetFontStyle(Basalto.Core.Rendering.SceneFontWeight weight) => FontStyles.Normal;

    private static FontWeight GetFontWeight(Basalto.Core.Rendering.SceneFontWeight weight) =>
        weight switch
        {
            Basalto.Core.Rendering.SceneFontWeight.Medium => FontWeights.Medium,
            Basalto.Core.Rendering.SceneFontWeight.SemiBold => FontWeights.SemiBold,
            Basalto.Core.Rendering.SceneFontWeight.Bold => FontWeights.Bold,
            _ => FontWeights.Normal,
        };

    private static Point GetAnchorPoint(SceneText text) =>
        new(text.Position.X, text.Position.Y);
}

internal static class BasaltoColorWpfExtensions
{
    /// <summary>Convierte un <see cref="Basalto.Core.Theming.BasaltoColor"/> a <see cref="Color"/> de WPF.</summary>
    public static Color ToWpfColor(this Basalto.Core.Theming.BasaltoColor color) =>
        Color.FromArgb(color.A, color.R, color.G, color.B);
}
