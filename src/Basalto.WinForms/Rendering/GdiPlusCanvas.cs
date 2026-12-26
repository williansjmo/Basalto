using System.Drawing;
using System.Drawing.Drawing2D;
using Basalto.Core.Rendering;

namespace Basalto.WinForms.Rendering;

/// <summary>
/// Implementación de <see cref="IBasaltoCanvas"/> para Windows Forms que dibuja los nodos de una
/// <see cref="RenderScene"/> en un <see cref="Graphics"/> de GDI+. Los colores se resuelven contra
/// la paleta semántica del <see cref="Basalto.Core.Theming.Theme"/> activo.
/// </summary>
public sealed class GdiPlusCanvas : IBasaltoCanvas
{
    private readonly Graphics _graphics;
    private readonly Basalto.Core.Theming.Theme _theme;
    private readonly Basalto.Rendering.StyleResolver _resolver;

    /// <summary>
    /// Inicializa un lienzo GDI+.
    /// </summary>
    /// <param name="graphics">Contexto de gráficos de GDI+ destino.</param>
    /// <param name="theme">Tema activo para resolver los tokens de color.</param>
    public GdiPlusCanvas(Graphics graphics, Basalto.Core.Theming.Theme theme)
    {
        _graphics = graphics;
        _theme = theme;
        _resolver = new Basalto.Rendering.StyleResolver(theme);
    }

    /// <summary>Dibuja un rectángulo rellenado y/o con borde.</summary>
    public void DrawRectangle(SceneRectangle rectangle)
    {
        var bounds = rectangle.Bounds;
        var rect = new RectangleF((float)bounds.X, (float)bounds.Y, (float)bounds.Width, (float)bounds.Height);

        var fill = ResolveFill(rectangle.FillToken, rectangle.FillOpacity);
        if (fill is not null)
        {
            if (rectangle.CornerRadius > 0)
            {
                using var path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 180, 90);
                path.AddArc(rect.Right - (float)(rectangle.CornerRadius * 2), rect.Y, (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 270, 90);
                path.AddArc(rect.Right - (float)(rectangle.CornerRadius * 2), rect.Bottom - (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 0, 90);
                path.AddArc(rect.X, rect.Bottom - (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 90, 90);
                path.CloseFigure();
                _graphics.FillPath(fill, path);
            }
            else
            {
                _graphics.FillRectangle(fill, rect);
            }
        }

        if (rectangle.Stroke is { } stroke)
        {
            var pen = CreatePen(stroke);
            if (pen is not null)
            {
                if (rectangle.CornerRadius > 0)
                {
                    using var path = new GraphicsPath();
                    path.AddArc(rect.X, rect.Y, (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 180, 90);
                    path.AddArc(rect.Right - (float)(rectangle.CornerRadius * 2), rect.Y, (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 270, 90);
                    path.AddArc(rect.Right - (float)(rectangle.CornerRadius * 2), rect.Bottom - (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 0, 90);
                    path.AddArc(rect.X, rect.Bottom - (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), (float)(rectangle.CornerRadius * 2), 90, 90);
                    path.CloseFigure();
                    _graphics.DrawPath(pen, path);
                }
                else
                {
                    _graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                }
            }
        }
    }

    /// <summary>Dibuja un segmento de línea.</summary>
    public void DrawLine(SceneLine line)
    {
        if (line.Stroke is { } stroke)
        {
            var pen = CreatePen(stroke);
            if (pen is not null)
            {
                _graphics.DrawLine(pen, (float)line.Start.X, (float)line.Start.Y, (float)line.End.X, (float)line.End.Y);
            }
        }
    }

    /// <summary>Dibuja una polilínea abierta o un polígono cerrado.</summary>
    public void DrawPolyline(ScenePolyline polyline)
    {
        var points = polyline.Points.Select(p => new PointF((float)p.X, (float)p.Y)).ToArray();

        var fill = ResolveFill(polyline.FillToken, polyline.FillOpacity);
        if (fill is not null && polyline.IsClosed)
        {
            _graphics.FillPolygon(fill, points);
        }

        if (polyline.Stroke is { } stroke)
        {
            var pen = CreatePen(stroke);
            if (pen is not null)
            {
                if (polyline.IsClosed)
                {
                    _graphics.DrawPolygon(pen, points);
                }
                else
                {
                    _graphics.DrawLines(pen, points);
                }
            }
        }
    }

    /// <summary>Dibuja un círculo.</summary>
    public void DrawCircle(SceneCircle circle)
    {
        var bounds = new RectangleF(
            (float)(circle.Center.X - circle.Radius),
            (float)(circle.Center.Y - circle.Radius),
            (float)(circle.Radius * 2),
            (float)(circle.Radius * 2));

        var fill = ResolveFill(circle.FillToken, circle.FillOpacity);
        if (fill is not null)
        {
            _graphics.FillEllipse(fill, bounds);
        }

        if (circle.Stroke is { } stroke)
        {
            var pen = CreatePen(stroke);
            if (pen is not null)
            {
                _graphics.DrawEllipse(pen, bounds);
            }
        }
    }

    /// <summary>Dibuja una línea de texto.</summary>
    public void DrawText(SceneText text)
    {
        var color = ResolveColor(text.ColorToken);
        var brush = color is { } c
            ? new SolidBrush(c.ToGdiColor())
            : Brushes.Transparent;

        using var font = new Font(
            "Segoe UI",
            (float)text.FontSize,
            GetFontStyle(text.Weight));

        var format = new StringFormat
        {
            Alignment = GetAlignment(text.Anchor),
            LineAlignment = GetLineAlignment(text.Baseline),
        };

        var layoutRect = new RectangleF((float)text.Position.X, (float)text.Position.Y, 0, 0);
        _graphics.DrawString(text.Text, font, brush, layoutRect, format);
    }

    private Brush? ResolveFill(string? token, double opacity)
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

        var gdiColor = color.Value.ToGdiColor();
        if (opacity < 1.0)
        {
            gdiColor = Color.FromArgb((int)(gdiColor.A * opacity), gdiColor);
        }

        return new SolidBrush(gdiColor);
    }

    private Pen? CreatePen(SceneStroke stroke)
    {
        var color = ResolveColor(stroke.ColorToken);
        if (color is null)
        {
            return null;
        }

        var gdiColor = color.Value.ToGdiColor();
        if (stroke.Opacity < 1.0)
        {
            gdiColor = Color.FromArgb((int)(gdiColor.A * stroke.Opacity), gdiColor);
        }

        var pen = new Pen(gdiColor, (float)stroke.Width)
        {
            LineJoin = LineJoin.Round,
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };

        if (stroke.IsDashed && stroke.DashPattern.Count > 0)
        {
            pen.DashPattern = stroke.DashPattern.Select(d => (float)d).ToArray();
        }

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

    private static StringAlignment GetAlignment(SceneTextAnchor anchor) =>
        anchor switch
        {
            SceneTextAnchor.End => StringAlignment.Far,
            SceneTextAnchor.Middle => StringAlignment.Center,
            _ => StringAlignment.Near,
        };

    private static StringAlignment GetLineAlignment(SceneTextBaseline baseline) =>
        baseline switch
        {
            SceneTextBaseline.Middle => StringAlignment.Center,
            _ => StringAlignment.Near,
        };

    private static FontStyle GetFontStyle(Basalto.Core.Rendering.SceneFontWeight weight) =>
        weight switch
        {
            Basalto.Core.Rendering.SceneFontWeight.Bold => FontStyle.Bold,
            _ => FontStyle.Regular,
        };
}

internal static class BasaltoColorGdiExtensions
{
    /// <summary>Convierte un <see cref="Basalto.Core.Theming.BasaltoColor"/> a <see cref="Color"/> de GDI+.</summary>
    public static Color ToGdiColor(this Basalto.Core.Theming.BasaltoColor color) =>
        Color.FromArgb(color.A, color.R, color.G, color.B);
}
