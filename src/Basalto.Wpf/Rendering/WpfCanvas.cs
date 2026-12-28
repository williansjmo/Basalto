using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Rendering;

namespace Basalto.Wpf.Rendering;

/// <summary>
/// Implementación de <see cref="IBasaltoCanvas"/> para WPF que dibuja los nodos de una
/// <see cref="RenderScene"/> en un <see cref="DrawingContext"/>. Los colores se resuelven
/// contra la paleta semántica del tema activo mediante un <see cref="StyleResolver"/>.
/// </summary>
public sealed class WpfCanvas : IBasaltoCanvas
{
    private readonly DrawingContext _context;
    private readonly StyleResolver _resolver;

    /// <summary>
    /// Inicializa un nuevo lienzo WPF.
    /// </summary>
    /// <param name="context">Contexto de dibujo de WPF de destino.</param>
    /// <param name="resolver">Resolutor de estilos que traduce referencias de token a colores concretos.</param>
    public WpfCanvas(DrawingContext context, StyleResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resolver);
        _context = context;
        _resolver = resolver;
    }

    /// <summary>Dibuja un rectángulo rellenado y/o con borde.</summary>
    public void DrawRectangle(SceneRectangle rectangle)
    {
        var bounds = rectangle.Bounds;
        var radius = Math.Min(rectangle.CornerRadius, Math.Min(bounds.Width, bounds.Height) / 2.0);
        var geometry = new RectangleGeometry(
            new Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height),
            Math.Max(0, radius),
            Math.Max(0, radius));
        geometry.Freeze();

        var fill = ResolveFill(rectangle.FillToken, rectangle.FillOpacity);
        var pen = rectangle.Stroke is { } stroke ? CreatePen(stroke) : null;

        _context.DrawGeometry(fill, pen, geometry);
    }

    /// <summary>Dibuja un segmento de línea recta.</summary>
    public void DrawLine(SceneLine line)
    {
        if (line.Stroke is { } stroke)
        {
            var pen = CreatePen(stroke);
            if (pen is not null)
            {
                _context.DrawLine(
                    pen,
                    new Point(line.Start.X, line.Start.Y),
                    new Point(line.End.X, line.End.Y));
            }
        }
    }

    /// <summary>Dibuja una polilínea abierta o un polígono cerrado.</summary>
    public void DrawPolyline(ScenePolyline polyline)
    {
        if (polyline.Points.Count == 0)
        {
            return;
        }

        var geometry = new PathGeometry();
        var figure = new PathFigure
        {
            StartPoint = new Point(polyline.Points[0].X, polyline.Points[0].Y),
            IsClosed = polyline.IsClosed,
            IsFilled = polyline.IsClosed,
        };

        foreach (var point in polyline.Points.Skip(1))
        {
            figure.Segments.Add(new LineSegment(new Point(point.X, point.Y), true));
        }

        geometry.Figures.Add(figure);
        geometry.Freeze();

        var fill = polyline.IsClosed ? ResolveFill(polyline.FillToken, polyline.FillOpacity) : null;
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

    /// <summary>Dibuja una línea de texto respetando el anclaje horizontal y vertical.</summary>
    public void DrawText(SceneText text)
    {
        var color = _resolver.ResolveColor(TokenRef.FromReference(text.ColorToken));
        if (color is null)
        {
            return;
        }

        var brush = CreateBrush(color.Value, 1.0);
        var formattedText = new FormattedText(
            text.Text,
            CultureInfo.CurrentUICulture,
            FlowDirection.LeftToRight,
            new Typeface(
                new FontFamily("Segoe UI"),
                FontStyles.Normal,
                GetFontWeight(text.Weight),
                FontStretches.Normal),
            text.FontSize,
            brush,
            1.0);

        var x = text.Anchor switch
        {
            SceneTextAnchor.Middle => text.Position.X - (formattedText.Width / 2.0),
            SceneTextAnchor.End => text.Position.X - formattedText.Width,
            _ => text.Position.X,
        };
        var y = text.Baseline == SceneTextBaseline.Middle
            ? text.Position.Y - (formattedText.Height / 2.0)
            : text.Position.Y - formattedText.Baseline;

        _context.DrawText(formattedText, new Point(x, y));
    }

    private SolidColorBrush? ResolveFill(string? token, double opacity)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var color = _resolver.ResolveColor(TokenRef.FromReference(token));
        return color is null ? null : CreateBrush(color.Value, opacity);
    }

    private Pen? CreatePen(SceneStroke stroke)
    {
        var color = _resolver.ResolveColor(TokenRef.FromReference(stroke.ColorToken));
        if (color is null)
        {
            return null;
        }

        var brush = CreateBrush(color.Value, stroke.Opacity);
        var pen = new Pen(brush, stroke.Width)
        {
            LineJoin = PenLineJoin.Round,
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
        };

        if (stroke.IsDashed && stroke.DashPattern.Count > 0)
        {
            pen.DashStyle = new DashStyle(stroke.DashPattern.Select(static d => d).ToArray(), 0);
        }

        pen.Freeze();
        return pen;
    }

    private static SolidColorBrush CreateBrush(Basalto.Core.Theming.BasaltoColor color, double opacity)
    {
        var alpha = (byte)Math.Clamp(Math.Round(color.A * opacity), 0, 255);
        var brush = new SolidColorBrush(Color.FromArgb(alpha, color.R, color.G, color.B));
        brush.Freeze();
        return brush;
    }

    private static FontWeight GetFontWeight(SceneFontWeight weight) =>
        weight switch
        {
            SceneFontWeight.Medium => FontWeights.Medium,
            SceneFontWeight.SemiBold => FontWeights.SemiBold,
            SceneFontWeight.Bold => FontWeights.Bold,
            _ => FontWeights.Normal,
        };
}
