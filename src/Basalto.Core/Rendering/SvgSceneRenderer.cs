using System.Text;

namespace Basalto.Core.Rendering;

/// <summary>
/// Serializes a <see cref="RenderScene"/> to deterministic, inline-friendly SVG markup.
/// Colors are emitted as references to CSS custom properties (<c>var(--bsl-...)</c>) so the same
/// scene is recolored by the active Basalto theme, and optional accessible titles, descriptions
/// and per-node tooltips are preserved with XML escaping.
/// </summary>
public static class SvgSceneRenderer
{
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    /// <summary>
    /// Renders <paramref name="scene"/> as an SVG document fragment (an <c>&lt;svg&gt;</c> element)
    /// using invariant, culture-independent formatting.
    /// </summary>
    /// <param name="scene">Scene to serialize.</param>
    /// <param name="idPrefix">
    /// Optional non-empty identifier prefix used to give the <c>&lt;title&gt;</c> and <c>&lt;desc&gt;</c>
    /// elements unique ids and wire <c>aria-labelledby</c> (or <c>aria-describedby</c>) on the root.
    /// Must start with an ASCII letter or underscore and contain only ASCII letters, digits, hyphens,
    /// underscores and dots. Pass <see langword="null"/> (default) to omit ids and ARIA references.
    /// </param>
    /// <returns>The SVG markup, with no XML declaration or surrounding whitespace.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="scene"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="idPrefix"/> is not a valid identifier prefix.</exception>
    /// <exception cref="NotSupportedException">Thrown when the scene contains an unsupported node type.</exception>
    public static string Render(RenderScene scene, string? idPrefix = null)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ValidateIdPrefix(idPrefix);

        string? titleId = idPrefix is not null && scene.Title is not null ? idPrefix + "-title" : null;
        string? descriptionId = idPrefix is not null && scene.Description is not null ? idPrefix + "-desc" : null;

        StringBuilder builder = new(256);
        builder.Append("<svg");
        AppendAttribute(builder, "xmlns", SvgNamespace);
        AppendAttribute(builder, "width", SvgFormat.Number(scene.Size.Width));
        AppendAttribute(builder, "height", SvgFormat.Number(scene.Size.Height));
        AppendAttribute(
            builder,
            "viewBox",
            $"0 0 {SvgFormat.Number(scene.Size.Width)} {SvgFormat.Number(scene.Size.Height)}");
        AppendAttribute(builder, "role", "img");
        if (titleId is not null)
        {
            string labelledBy = descriptionId is null ? titleId : $"{titleId} {descriptionId}";
            AppendAttribute(builder, "aria-labelledby", SvgFormat.Escape(labelledBy));
        }
        else if (descriptionId is not null)
        {
            AppendAttribute(builder, "aria-describedby", SvgFormat.Escape(descriptionId));
        }

        builder.Append('>');
        if (scene.Title is not null)
        {
            builder.Append("<title");
            if (titleId is not null)
            {
                AppendAttribute(builder, "id", titleId);
            }

            builder.Append('>').Append(SvgFormat.Escape(scene.Title)).Append("</title>");
        }

        if (scene.Description is not null)
        {
            builder.Append("<desc");
            if (descriptionId is not null)
            {
                AppendAttribute(builder, "id", descriptionId);
            }

            builder.Append('>').Append(SvgFormat.Escape(scene.Description)).Append("</desc>");
        }

        foreach (SceneNode node in scene.Nodes)
        {
            AppendNode(builder, node);
        }

        builder.Append("</svg>");
        return builder.ToString();
    }

    private static void AppendNode(StringBuilder builder, SceneNode node)
    {
        switch (node)
        {
            case SceneRectangle rectangle:
                AppendRectangle(builder, rectangle);
                break;
            case SceneLine line:
                AppendLine(builder, line);
                break;
            case ScenePolyline polyline:
                AppendPolyline(builder, polyline);
                break;
            case SceneCircle circle:
                AppendCircle(builder, circle);
                break;
            case SceneText text:
                AppendText(builder, text);
                break;
            default:
                throw new NotSupportedException($"SVG rendering does not support scene node type '{node.GetType().Name}'.");
        }
    }

    private static void AppendRectangle(StringBuilder builder, SceneRectangle node)
    {
        builder.Append("<rect");
        AppendAttribute(builder, "x", SvgFormat.Number(node.Bounds.X));
        AppendAttribute(builder, "y", SvgFormat.Number(node.Bounds.Y));
        AppendAttribute(builder, "width", SvgFormat.Number(node.Bounds.Width));
        AppendAttribute(builder, "height", SvgFormat.Number(node.Bounds.Height));
        if (node.CornerRadius > 0)
        {
            AppendAttribute(builder, "rx", SvgFormat.Number(node.CornerRadius));
        }

        AppendFill(builder, node.FillToken, node.FillOpacity);
        if (node.Stroke is not null)
        {
            AppendStroke(builder, node.Stroke);
        }

        FinishShape(builder, "rect", node.Title);
    }

    private static void AppendLine(StringBuilder builder, SceneLine node)
    {
        builder.Append("<line");
        AppendAttribute(builder, "x1", SvgFormat.Number(node.Start.X));
        AppendAttribute(builder, "y1", SvgFormat.Number(node.Start.Y));
        AppendAttribute(builder, "x2", SvgFormat.Number(node.End.X));
        AppendAttribute(builder, "y2", SvgFormat.Number(node.End.Y));
        AppendStroke(builder, node.Stroke);
        FinishShape(builder, "line", node.Title);
    }

    private static void AppendPolyline(StringBuilder builder, ScenePolyline node)
    {
        string elementName = node.IsClosed ? "polygon" : "polyline";
        builder.Append('<').Append(elementName);
        AppendAttribute(builder, "points", FormatPoints(node.Points));
        if (node.IsClosed && node.FillToken is not null)
        {
            AppendAttribute(builder, "fill", CssTokenVariables.Reference(node.FillToken));
            if (node.FillOpacity != 1.0)
            {
                AppendAttribute(builder, "fill-opacity", SvgFormat.Number(node.FillOpacity));
            }
        }
        else
        {
            AppendAttribute(builder, "fill", "none");
        }

        if (node.Stroke is not null)
        {
            AppendStroke(builder, node.Stroke);
        }

        FinishShape(builder, elementName, node.Title);
    }

    private static void AppendCircle(StringBuilder builder, SceneCircle node)
    {
        builder.Append("<circle");
        AppendAttribute(builder, "cx", SvgFormat.Number(node.Center.X));
        AppendAttribute(builder, "cy", SvgFormat.Number(node.Center.Y));
        AppendAttribute(builder, "r", SvgFormat.Number(node.Radius));
        AppendFill(builder, node.FillToken, node.FillOpacity);
        if (node.Stroke is not null)
        {
            AppendStroke(builder, node.Stroke);
        }

        FinishShape(builder, "circle", node.Title);
    }

    private static void AppendText(StringBuilder builder, SceneText node)
    {
        builder.Append("<text");
        AppendAttribute(builder, "x", SvgFormat.Number(node.Position.X));
        AppendAttribute(builder, "y", SvgFormat.Number(node.Position.Y));
        AppendAttribute(builder, "font-size", SvgFormat.Number(node.FontSize));
        AppendAttribute(builder, "fill", CssTokenVariables.Reference(node.ColorToken));
        if (node.Weight != SceneFontWeight.Regular)
        {
            AppendAttribute(builder, "font-weight", WeightValue(node.Weight));
        }

        if (node.Anchor == SceneTextAnchor.Middle)
        {
            AppendAttribute(builder, "text-anchor", "middle");
        }
        else if (node.Anchor == SceneTextAnchor.End)
        {
            AppendAttribute(builder, "text-anchor", "end");
        }

        if (node.Baseline == SceneTextBaseline.Middle)
        {
            AppendAttribute(builder, "dominant-baseline", "middle");
        }

        builder.Append('>');
        if (node.Title is not null)
        {
            builder.Append("<title>").Append(SvgFormat.Escape(node.Title)).Append("</title>");
        }

        builder.Append(SvgFormat.Escape(node.Text)).Append("</text>");
    }

    private static void AppendFill(StringBuilder builder, string? fillToken, double fillOpacity)
    {
        if (fillToken is null)
        {
            AppendAttribute(builder, "fill", "none");
            return;
        }

        AppendAttribute(builder, "fill", CssTokenVariables.Reference(fillToken));
        if (fillOpacity != 1.0)
        {
            AppendAttribute(builder, "fill-opacity", SvgFormat.Number(fillOpacity));
        }
    }

    private static void AppendStroke(StringBuilder builder, SceneStroke stroke)
    {
        AppendAttribute(builder, "stroke", CssTokenVariables.Reference(stroke.ColorToken));
        AppendAttribute(builder, "stroke-width", SvgFormat.Number(stroke.Width));
        if (stroke.Opacity != 1.0)
        {
            AppendAttribute(builder, "stroke-opacity", SvgFormat.Number(stroke.Opacity));
        }

        if (stroke.IsDashed)
        {
            StringBuilder dashes = new();
            for (int i = 0; i < stroke.DashPattern.Count; i++)
            {
                if (i > 0)
                {
                    dashes.Append(' ');
                }

                dashes.Append(SvgFormat.Number(stroke.DashPattern[i]));
            }

            AppendAttribute(builder, "stroke-dasharray", dashes.ToString());
        }
    }

    private static void FinishShape(StringBuilder builder, string elementName, string? title)
    {
        if (title is null)
        {
            builder.Append("/>");
            return;
        }

        builder.Append("><title>").Append(SvgFormat.Escape(title)).Append("</title></").Append(elementName).Append('>');
    }

    private static string FormatPoints(IReadOnlyList<ScenePoint> points)
    {
        StringBuilder builder = new(points.Count * 12);
        for (int i = 0; i < points.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(' ');
            }

            builder.Append(SvgFormat.Number(points[i].X))
                .Append(',')
                .Append(SvgFormat.Number(points[i].Y));
        }

        return builder.ToString();
    }

    private static string WeightValue(SceneFontWeight weight) => weight switch
    {
        SceneFontWeight.Medium => "500",
        SceneFontWeight.SemiBold => "600",
        SceneFontWeight.Bold => "700",
        _ => "400",
    };

    private static void AppendAttribute(StringBuilder builder, string name, string value)
    {
        builder.Append(' ').Append(name).Append("=\"").Append(value).Append('"');
    }

    private static void ValidateIdPrefix(string? idPrefix)
    {
        if (idPrefix is null)
        {
            return;
        }

        if (idPrefix.Length == 0 || !(char.IsAsciiLetter(idPrefix[0]) || idPrefix[0] == '_'))
        {
            throw new ArgumentException("SVG id prefix must start with an ASCII letter or underscore.", nameof(idPrefix));
        }

        foreach (char character in idPrefix)
        {
            if (!(char.IsAsciiLetterOrDigit(character) || character is '-' or '_' or '.'))
            {
                throw new ArgumentException(
                    "SVG id prefix may contain only ASCII letters, digits, hyphens, underscores and dots.",
                    nameof(idPrefix));
            }
        }
    }
}
