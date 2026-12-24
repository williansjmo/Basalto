namespace Basalto.Gallery.Shared;

public sealed record GalleryControl(
    int Number,
    string Name,
    string Slug,
    string Summary,
    string Milestone);

public sealed record GalleryTheme(string Value, string Label);

public static class GalleryCatalog
{
    public static IReadOnlyList<GalleryControl> Controls { get; } =
    [
        new(1, "Button", "button", "Botón de acción con variantes, énfasis y estados de interacción.", "M1"),
        new(2, "IconButton", "icon-button", "Botón compacto con un icono vectorial y nombre accesible obligatorio.", "M1"),
        new(3, "ToggleButton", "toggle-button", "Botón con estado alternable para opciones simples o agrupadas.", "M1"),
        new(4, "TextBox", "text-box", "Campo de texto con etiqueta, ayuda, validación y estados de error.", "M1"),
        new(5, "CheckBox", "check-box", "Casilla de selección booleana con estado indeterminado opcional.", "M1"),
        new(6, "RadioButton", "radio-button", "Opción excluyente dentro de un grupo con navegación por flechas.", "M1"),
        new(7, "ToggleSwitch", "toggle-switch", "Interruptor booleano para activar o desactivar ajustes.", "M1"),
        new(8, "ComboBox", "combo-box", "Selector desplegable con teclado, búsqueda y lista virtualizable.", "M1"),
        new(9, "Card", "card", "Contenedor agrupado para contenido y acciones relacionadas.", "M1"),
        new(10, "Badge", "badge", "Etiqueta breve de estado, categoría o conteo.", "M1"),
        new(11, "ProgressBar", "progress-bar", "Indicador lineal de progreso determinado o indeterminado.", "M1"),
        new(12, "ProgressRing", "progress-ring", "Indicador circular de progreso determinado o indeterminado.", "M1"),
        new(13, "InfoBar", "info-bar", "Mensaje en línea con severidad y acción opcional.", "M1"),
        new(14, "DataGrid", "data-grid", "Tabla de datos de solo lectura con paginación, ordenación y virtualización.", "M1"),
        new(15, "Chart", "chart", "Gráfico cartesiano de líneas, áreas, columnas y barras.", "M1"),
        new(16, "DonutChart", "donut-chart", "Gráfico de anillo con leyenda, porcentajes y resumen accesible.", "M1"),
        new(17, "Sparkline", "sparkline", "Mini gráfico de líneas, áreas o columnas sin ejes.", "M1"),
        new(18, "DatePicker", "date-picker", "Selector de fecha con calendario mensual, enlace bidireccional y validación.", "v2"),
        new(19, "Tabs", "tabs", "Barra de pestañas con indicador activo y contenido por pestaña.", "v2"),
        new(20, "TreeView", "tree-view", "Árbol navegable con expansión de nodos y selección única.", "v2"),
        new(21, "TimePicker", "time-picker", "Selector de hora con controles de incremento y selección única.", "v2"),
        new(22, "ColorPicker", "color-picker", "Selector de color con paleta, matiz y entrada hexadecimal.", "v2"),
        new(23, "Slider", "slider", "Deslizador de valor numérico con rango, paso y orientación.", "v2"),
        new(24, "Rating", "rating", "Valoración con estrellas y selección de valor numérico.", "v2"),
        new(25, "FileInput", "file-input", "Selector de archivo con zona de drop y visualización del nombre.", "v2"),
        new(26, "Dialog", "dialog", "Diálogo modal con título, contenido y acciones de confirmar/cancelar.", "v2"),
        new(27, "Notification", "notification", "Notificación toast con auto-cierre y acciones.", "v2"),
    ];

    public static IReadOnlyList<GalleryTheme> Themes { get; } =
    [
        new("system", "Sistema"),
        new("light", "Claro"),
        new("dark", "Oscuro"),
        new("high-contrast", "Alto contraste"),
    ];

    public static GalleryControl? Find(string? slug) =>
        Controls.FirstOrDefault(control =>
            string.Equals(control.Slug, slug, StringComparison.OrdinalIgnoreCase));

    public static string NormalizeTheme(string? value)
    {
        string? match = Themes
            .FirstOrDefault(theme => string.Equals(theme.Value, value, StringComparison.OrdinalIgnoreCase))
            ?.Value;
        return match ?? "system";
    }
}
