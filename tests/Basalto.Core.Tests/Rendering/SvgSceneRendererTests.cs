using System.Globalization;
using Basalto.Core.Charts;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Rendering;

public sealed class SvgSceneRendererTests
{
    [Fact]
    public void Render_SimpleScene_ProducesExactSvg()
    {
        RenderScene scene = new(
            new SceneSize(80, 40),
            [
                new SceneRectangle(
                    new SceneRect(2.5, 3, 10, 20.5),
                    fillToken: "chart.series.1",
                    fillOpacity: 0.5,
                    cornerRadius: 2),
                new SceneText("A & B", new ScenePoint(5, 6), 14, "color.onSurface.primary"),
            ],
            title: "T",
            description: "D");

        string svg = SvgSceneRenderer.Render(scene, "chart1");

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"80\" height=\"40\" viewBox=\"0 0 80 40\" role=\"img\" aria-labelledby=\"chart1-title chart1-desc\">"
                + "<title id=\"chart1-title\">T</title><desc id=\"chart1-desc\">D</desc>"
                + "<rect x=\"2.5\" y=\"3\" width=\"10\" height=\"20.5\" rx=\"2\" fill=\"var(--bsl-chart-series-1)\" fill-opacity=\"0.5\"/>"
                + "<text x=\"5\" y=\"6\" font-size=\"14\" fill=\"var(--bsl-color-on-surface-primary)\">A &amp; B</text>"
                + "</svg>",
            svg);
    }

    [Fact]
    public void Render_WithoutIdPrefix_OmitsIdsAndAriaReferences()
    {
        RenderScene scene = new(
            new SceneSize(10, 10),
            [],
            title: "Title",
            description: "Description");

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\" viewBox=\"0 0 10 10\" role=\"img\">"
                + "<title>Title</title><desc>Description</desc></svg>",
            svg);
    }

    [Fact]
    public void Render_OnlyDescription_WithIdPrefix_UsesAriaDescribedBy()
    {
        RenderScene scene = new(new SceneSize(10, 10), [], description: "Only description");

        string svg = SvgSceneRenderer.Render(scene, "p");

        Assert.Contains("aria-describedby=\"p-desc\"", svg);
        Assert.Contains("<desc id=\"p-desc\">Only description</desc>", svg);
        Assert.DoesNotContain("aria-labelledby", svg);
        Assert.DoesNotContain("<title", svg);
    }

    [Fact]
    public void Render_OnlyTitle_WithIdPrefix_UsesAriaLabelledBy()
    {
        RenderScene scene = new(new SceneSize(10, 10), [], title: "Chart");

        string svg = SvgSceneRenderer.Render(scene, "p");

        Assert.Contains("aria-labelledby=\"p-title\"", svg);
        Assert.Contains("<title id=\"p-title\">Chart</title>", svg);
        Assert.DoesNotContain("aria-describedby", svg);
        Assert.DoesNotContain("<desc", svg);
    }

    [Fact]
    public void Render_EmptyScene_HasSelfClosingRoot()
    {
        string svg = SvgSceneRenderer.Render(new RenderScene(new SceneSize(1.25, 2.5), []));

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1.25\" height=\"2.5\" viewBox=\"0 0 1.25 2.5\" role=\"img\"></svg>",
            svg);
    }

    [Fact]
    public void Render_EscapesTextInTitleDescriptionNodesAndLabels()
    {
        RenderScene scene = new(
            new SceneSize(40, 20),
            [
                new SceneRectangle(new SceneRect(0, 0, 1, 1), title: "<box & \"quote\" 'x'>"),
                new SceneText("1 < 2 & 3 > 2", new ScenePoint(0, 0), 10, "color.onSurface.primary", title: "'hint'"),
            ],
            title: "T <1> & \"q\" 'a'",
            description: "D <&>");

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Contains("<title>T &lt;1&gt; &amp; &quot;q&quot; &#39;a&#39;</title>", svg);
        Assert.Contains("<desc>D &lt;&amp;&gt;</desc>", svg);
        Assert.Contains("<rect x=\"0\" y=\"0\" width=\"1\" height=\"1\" fill=\"none\"><title>&lt;box &amp; &quot;quote&quot; &#39;x&#39;&gt;</title></rect>", svg);
        Assert.Contains("<title>&#39;hint&#39;</title>1 &lt; 2 &amp; 3 &gt; 2</text>", svg);
    }

    [Fact]
    public void Render_Rectangle_OmitsFillOpacityWhenOpaqueAndOmitsRadiusWhenZero()
    {
        RenderScene scene = new(
            new SceneSize(40, 20),
            [
                new SceneRectangle(new SceneRect(1, 2, 30, 4), fillToken: "color.border.subtle"),
                new SceneRectangle(new SceneRect(1, 2, 30, 4), fillToken: "color.border.subtle", stroke: new SceneStroke("color.border.strong", 1)),
            ]);

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Contains("<rect x=\"1\" y=\"2\" width=\"30\" height=\"4\" fill=\"var(--bsl-color-border-subtle)\"/>", svg);
        Assert.Contains("<rect x=\"1\" y=\"2\" width=\"30\" height=\"4\" fill=\"var(--bsl-color-border-subtle)\" stroke=\"var(--bsl-color-border-strong)\" stroke-width=\"1\"/>", svg);
        Assert.DoesNotContain("rx=", svg);
        Assert.DoesNotContain("fill-opacity", svg);
    }

    [Fact]
    public void Render_Line_EmitsStrokeAttributesAndDashPattern()
    {
        SceneStroke stroke = new("color.accent.default", 1.5, opacity: 0.75, dashPattern: [2, 4.5]);
        RenderScene scene = new(
            new SceneSize(100, 100),
            [
                new SceneLine(new ScenePoint(0, 1), new ScenePoint(20.12345, 30), stroke, "Slope"),
                new SceneLine(new ScenePoint(1, 2), new ScenePoint(3, 4), new SceneStroke("color.border.subtle", 1)),
            ]);

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Contains(
            "<line x1=\"0\" y1=\"1\" x2=\"20.123\" y2=\"30\" stroke=\"var(--bsl-color-accent-default)\" stroke-width=\"1.5\" stroke-opacity=\"0.75\" stroke-dasharray=\"2 4.5\"><title>Slope</title></line>",
            svg);
        Assert.Contains(
            "<line x1=\"1\" y1=\"2\" x2=\"3\" y2=\"4\" stroke=\"var(--bsl-color-border-subtle)\" stroke-width=\"1\"/>",
            svg);
    }

    [Fact]
    public void Render_Polyline_OpenAndClosedVariants()
    {
        ScenePoint[] points = [new ScenePoint(0, 0), new ScenePoint(5.5, 5), new ScenePoint(10, 0)];
        RenderScene scene = new(
            new SceneSize(100, 100),
            [
                new ScenePolyline(points, new SceneStroke("chart.series.1", 2), fillToken: "chart.series.1", fillOpacity: 0.25),
                new ScenePolyline(points, new SceneStroke("chart.series.2", 2), fillToken: "chart.series.2", fillOpacity: 0.18, isClosed: true, title: "Area"),
                new ScenePolyline(points, isClosed: true),
            ]);

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Contains(
            "<polyline points=\"0,0 5.5,5 10,0\" fill=\"none\" stroke=\"var(--bsl-chart-series-1)\" stroke-width=\"2\"/>",
            svg);
        Assert.Contains(
            "<polygon points=\"0,0 5.5,5 10,0\" fill=\"var(--bsl-chart-series-2)\" fill-opacity=\"0.18\" stroke=\"var(--bsl-chart-series-2)\" stroke-width=\"2\"><title>Area</title></polygon>",
            svg);
        Assert.Contains("<polygon points=\"0,0 5.5,5 10,0\" fill=\"none\"/>", svg);
    }

    [Fact]
    public void Render_Circle_EmitsCenterRadiusFillAndStroke()
    {
        RenderScene scene = new(
            new SceneSize(100, 100),
            [
                new SceneCircle(new ScenePoint(12, 13), 2.5, fillToken: "chart.series.3", stroke: new SceneStroke("color.border.strong", 1), title: "Point"),
                new SceneCircle(new ScenePoint(0, 0), 1),
            ]);

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Contains(
            "<circle cx=\"12\" cy=\"13\" r=\"2.5\" fill=\"var(--bsl-chart-series-3)\" stroke=\"var(--bsl-color-border-strong)\" stroke-width=\"1\"><title>Point</title></circle>",
            svg);
        Assert.Contains("<circle cx=\"0\" cy=\"0\" r=\"1\" fill=\"none\"/>", svg);
    }

    [Fact]
    public void Render_Text_EmitsTypographyAndAnchorAttributes()
    {
        RenderScene scene = new(
            new SceneSize(100, 100),
            [
                new SceneText("A", new ScenePoint(1, 2), 12, "color.onSurface.secondary"),
                new SceneText("B", new ScenePoint(1, 2), 12, "color.onSurface.primary", SceneTextAnchor.Middle, SceneTextBaseline.Middle, SceneFontWeight.Medium),
                new SceneText("C", new ScenePoint(1, 2), 12, "color.onSurface.primary", SceneTextAnchor.End, SceneTextBaseline.Alphabetic, SceneFontWeight.SemiBold),
                new SceneText("D", new ScenePoint(1, 2), 12, "color.onSurface.primary", SceneTextAnchor.Start, SceneTextBaseline.Middle, SceneFontWeight.Bold, "Tip"),
            ]);

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Contains("<text x=\"1\" y=\"2\" font-size=\"12\" fill=\"var(--bsl-color-on-surface-secondary)\">A</text>", svg);
        Assert.Contains(
            "<text x=\"1\" y=\"2\" font-size=\"12\" fill=\"var(--bsl-color-on-surface-primary)\" font-weight=\"500\" text-anchor=\"middle\" dominant-baseline=\"middle\">B</text>",
            svg);
        Assert.Contains(
            "<text x=\"1\" y=\"2\" font-size=\"12\" fill=\"var(--bsl-color-on-surface-primary)\" font-weight=\"600\" text-anchor=\"end\">C</text>",
            svg);
        Assert.Contains(
            "<text x=\"1\" y=\"2\" font-size=\"12\" fill=\"var(--bsl-color-on-surface-primary)\" font-weight=\"700\" dominant-baseline=\"middle\"><title>Tip</title>D</text>",
            svg);
    }

    [Fact]
    public void Render_FormatsNumbersWithThreeDecimalsAndTreatsNegativeZeroAsZero()
    {
        RenderScene scene = new(
            new SceneSize(10.0004, 20.0006),
            [new SceneCircle(new ScenePoint(-0.0001, 1.23456), 0.0004)]);

        string svg = SvgSceneRenderer.Render(scene);

        Assert.Contains("width=\"10\" height=\"20.001\"", svg);
        Assert.Contains("cx=\"0\" cy=\"1.235\" r=\"0\"", svg);
    }

    [Fact]
    public void Render_IsCultureIndependent()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            RenderScene scene = new(
                new SceneSize(80.5, 40.25),
                [new SceneText("1,5", new ScenePoint(2.5, 3.5), 12.5, "color.onSurface.primary")],
                title: "1,5");

            string svg = SvgSceneRenderer.Render(scene);

            Assert.Contains("width=\"80.5\" height=\"40.25\"", svg);
            Assert.Contains("x=\"2.5\" y=\"3.5\" font-size=\"12.5\"", svg);
            Assert.Contains(">1,5</text>", svg);
            Assert.Contains("<title>1,5</title>", svg);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("1chart")]
    [InlineData("chart id")]
    [InlineData("chart/id")]
    [InlineData("chart:id")]
    [InlineData(" gráfico")]
    public void Render_InvalidIdPrefix_ThrowsArgumentException(string idPrefix)
    {
        RenderScene scene = new(new SceneSize(10, 10), []);

        ArgumentException exception = Assert.Throws<ArgumentException>(() => SvgSceneRenderer.Render(scene, idPrefix));
        Assert.Equal("idPrefix", exception.ParamName);
    }

    [Fact]
    public void Render_AcceptsUnderscoreLeadingIdPrefix()
    {
        RenderScene scene = new(new SceneSize(10, 10), [], title: "T");

        string svg = SvgSceneRenderer.Render(scene, "_a-b.c");

        Assert.Contains("aria-labelledby=\"_a-b.c-title\"", svg);
        Assert.Contains("<title id=\"_a-b.c-title\">T</title>", svg);
    }

    [Fact]
    public void Render_NullScene_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => SvgSceneRenderer.Render(null!));
        Assert.Equal("scene", exception.ParamName);
    }

    [Fact]
    public void Render_UnknownNodeType_ThrowsNotSupportedException()
    {
        RenderScene scene = new(new SceneSize(10, 10), [new UnknownNode()]);

        NotSupportedException exception = Assert.Throws<NotSupportedException>(() => SvgSceneRenderer.Render(scene));

        Assert.Contains("UnknownNode", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_ChartScene_EmitsCssVariableReferencesAndAccessibleMetadata()
    {
        ChartModel model = new(
            [
                new ChartSeries("Revenue", [new ChartPoint(0, 10), new ChartPoint(1, 25)]),
                new ChartSeries("Costs", [new ChartPoint(0, 8), new ChartPoint(1, 18)]),
            ],
            ChartKind.Line,
            title: "Finances");
        ChartLayout layout = ChartLayout.Create(model, 480, 320);
        RenderScene scene = ChartSceneBuilder.Build(layout);

        string svg = SvgSceneRenderer.Render(scene, "finances");

        Assert.StartsWith("<svg xmlns=\"http://www.w3.org/2000/svg\"", svg, StringComparison.Ordinal);
        Assert.Contains("aria-labelledby=\"finances-title finances-desc\"", svg);
        Assert.Contains("<title id=\"finances-title\">Finances</title>", svg);
        Assert.Contains("<desc id=\"finances-desc\">", svg);
        Assert.Contains("var(--bsl-chart-series-1)", svg);
        Assert.Contains("var(--bsl-chart-series-2)", svg);
        Assert.Contains("var(--bsl-color-border-subtle)", svg);
        Assert.Contains("var(--bsl-color-on-surface-primary)", svg);
        Assert.DoesNotContain("NaN", svg, StringComparison.Ordinal);
        Assert.DoesNotContain("Infinity", svg, StringComparison.Ordinal);
    }

    private sealed class UnknownNode : SceneNode
    {
        public UnknownNode()
            : base("Unknown")
        {
        }
    }
}
