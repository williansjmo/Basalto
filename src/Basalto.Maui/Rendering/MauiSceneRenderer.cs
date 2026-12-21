using Basalto.Core.Rendering;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Rendering;

/// <summary>
/// Draws immutable Basalto render scenes (<see cref="RenderScene"/>) onto a MAUI <see cref="ICanvas"/>.
/// </summary>
internal static class MauiSceneRenderer
{
    /// <summary>Draws every node of <paramref name="scene"/> in order using the active Basalto theme tokens.</summary>
    /// <param name="canvas">Target MAUI Graphics canvas.</param>
    /// <param name="scene">Scene to render.</param>
    public static void Draw(ICanvas canvas, RenderScene scene)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(scene);

        var surface = new MauiCanvas(canvas);
        foreach (SceneNode node in scene.Nodes)
        {
            switch (node)
            {
                case SceneRectangle rectangle:
                    surface.DrawRectangle(rectangle);
                    break;
                case SceneLine line:
                    surface.DrawLine(line);
                    break;
                case ScenePolyline polyline:
                    surface.DrawPolyline(polyline);
                    break;
                case SceneCircle circle:
                    surface.DrawCircle(circle);
                    break;
                case SceneText text:
                    surface.DrawText(text);
                    break;
                default:
                    throw new NotSupportedException($"MAUI rendering does not support scene node type '{node.GetType().Name}'.");
            }
        }
    }

    private sealed class MauiCanvas : IBasaltoCanvas
    {
        private readonly ICanvas _canvas;

        public MauiCanvas(ICanvas canvas)
        {
            _canvas = canvas;
        }

        public void DrawRectangle(SceneRectangle rectangle)
        {
            float x = (float)rectangle.Bounds.X;
            float y = (float)rectangle.Bounds.Y;
            float width = (float)rectangle.Bounds.Width;
            float height = (float)rectangle.Bounds.Height;
            float radius = (float)rectangle.CornerRadius;

            if (rectangle.FillToken is not null)
            {
                _canvas.FillColor = BasaltoTheme.ToColor(BasaltoTheme.ResolveColor(rectangle.FillToken), rectangle.FillOpacity);
                if (radius > 0)
                {
                    _canvas.FillRoundedRectangle(x, y, width, height, radius);
                }
                else
                {
                    _canvas.FillRectangle(x, y, width, height);
                }
            }

            if (rectangle.Stroke is not null)
            {
                ApplyStroke(rectangle.Stroke);
                if (radius > 0)
                {
                    _canvas.DrawRoundedRectangle(x, y, width, height, radius);
                }
                else
                {
                    _canvas.DrawRectangle(x, y, width, height);
                }
            }
        }

        public void DrawLine(SceneLine line)
        {
            ApplyStroke(line.Stroke);
            _canvas.DrawLine((float)line.Start.X, (float)line.Start.Y, (float)line.End.X, (float)line.End.Y);
        }

        public void DrawPolyline(ScenePolyline polyline)
        {
            if (polyline.Points.Count == 0)
            {
                return;
            }

            var path = new PathF();
            path.MoveTo((float)polyline.Points[0].X, (float)polyline.Points[0].Y);
            for (int i = 1; i < polyline.Points.Count; i++)
            {
                path.LineTo((float)polyline.Points[i].X, (float)polyline.Points[i].Y);
            }

            if (polyline.IsClosed)
            {
                path.Close();
            }

            if (polyline.IsClosed && polyline.FillToken is not null)
            {
                _canvas.FillColor = BasaltoTheme.ToColor(BasaltoTheme.ResolveColor(polyline.FillToken), polyline.FillOpacity);
                _canvas.FillPath(path, WindingMode.NonZero);
            }

            if (polyline.Stroke is not null)
            {
                ApplyStroke(polyline.Stroke);
                _canvas.DrawPath(path);
            }
        }

        public void DrawCircle(SceneCircle circle)
        {
            float x = (float)(circle.Center.X - circle.Radius);
            float y = (float)(circle.Center.Y - circle.Radius);
            float size = (float)(circle.Radius * 2);

            if (circle.FillToken is not null)
            {
                _canvas.FillColor = BasaltoTheme.ToColor(BasaltoTheme.ResolveColor(circle.FillToken), circle.FillOpacity);
                _canvas.FillEllipse(x, y, size, size);
            }

            if (circle.Stroke is not null)
            {
                ApplyStroke(circle.Stroke);
                _canvas.DrawEllipse(x, y, size, size);
            }
        }

        public void DrawText(SceneText text)
        {
            IFont font = text.Weight is SceneFontWeight.Bold or SceneFontWeight.SemiBold ? Microsoft.Maui.Graphics.Font.DefaultBold : Microsoft.Maui.Graphics.Font.Default;
            var fontSize = (float)text.FontSize;
            _canvas.Font = font;
            _canvas.FontSize = fontSize;
            _canvas.FontColor = BasaltoTheme.ToColor(BasaltoTheme.ResolveColor(text.ColorToken));

            SizeF measured = _canvas.GetStringSize(text.Text, font, fontSize);
            float width = Math.Max(measured.Width, 1f) + 2f;
            float height = measured.Height > 0 ? measured.Height : fontSize * 1.25f;
            float anchorX = (float)text.Position.X;
            float anchorY = (float)text.Position.Y;

            HorizontalAlignment alignment = text.Anchor switch
            {
                SceneTextAnchor.Middle => HorizontalAlignment.Center,
                SceneTextAnchor.End => HorizontalAlignment.Right,
                _ => HorizontalAlignment.Left,
            };
            float left = alignment switch
            {
                HorizontalAlignment.Center => anchorX - (width / 2f),
                HorizontalAlignment.Right => anchorX - width,
                _ => anchorX,
            };
            float top = text.Baseline == SceneTextBaseline.Middle ? anchorY - (height / 2f) : anchorY - (height * 0.8f);

            _canvas.DrawString(text.Text, left, top, width, height, alignment, VerticalAlignment.Center, TextFlow.OverflowBounds, 0f);
        }

        private void ApplyStroke(SceneStroke stroke)
        {
            _canvas.StrokeColor = BasaltoTheme.ToColor(BasaltoTheme.ResolveColor(stroke.ColorToken), stroke.Opacity);
            _canvas.StrokeSize = (float)stroke.Width;
            _canvas.StrokeLineCap = LineCap.Round;
            _canvas.StrokeLineJoin = LineJoin.Round;
            _canvas.StrokeDashPattern = stroke.IsDashed
                ? stroke.DashPattern.Select(static value => (float)value).ToArray()
                : [];
        }
    }
}
