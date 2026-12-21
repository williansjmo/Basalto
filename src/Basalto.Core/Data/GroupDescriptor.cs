namespace Basalto.Core.Data;

/// <summary>Dirección de agrupación.</summary>
public enum GroupDirection
{
    /// <summary>Agrupar en orden ascendente.</summary>
    Ascending,

    /// <summary>Agrupar en orden descendente.</summary>
    Descending,
}

/// <summary>Función de agregado para cálculos por grupo.</summary>
public enum AggregateFunction
{
    /// <summary>Número de ítems en el grupo.</summary>
    Count,

    /// <summary>Suma de valores numéricos.</summary>
    Sum,

    /// <summary>Promedio de valores numéricos.</summary>
    Avg,

    /// <summary>Valor mínimo.</summary>
    Min,

    /// <summary>Valor máximo.</summary>
    Max,
}

/// <summary>Descriptor de agrupación para una columna del grid.</summary>
public sealed class GroupDescriptor
{
    /// <summary>Clave de la columna por la cual agrupar.</summary>
    public required string ColumnKey { get; init; }

    /// <summary>Dirección de ordenación dentro del grupo.</summary>
    public required GroupDirection Direction { get; init; }

    /// <summary>Funciones de agregado a calcular para el grupo.</summary>
    public required IReadOnlyList<AggregateFunction> Aggregates { get; init; }
}

/// <summary>Grupo de filas con sus agregados calculados.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
public sealed class GridDataGroup<TItem>
{
    /// <summary>Clave de la columna de agrupación.</summary>
    public required string ColumnKey { get; init; }

    /// <summary>Valor clave del grupo (ej. "Norte" para la columna Región).</summary>
    public required object? KeyValue { get; init; }

    /// <summary>Ítems que pertenecen a este grupo.</summary>
    public required IReadOnlyList<TItem> Items { get; init; }

    /// <summary>Valores agregados calculados por función.</summary>
    public required IReadOnlyDictionary<string, object?> Aggregates { get; init; }

    /// <summary>Indica si el grupo está expandido (visible) o colapsado.</summary>
    public bool IsExpanded { get; set; } = true;
}

/// <summary>Resultado de aplicación de agrupación sobre un conjunto de ítems.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
public sealed class GridDataGroupResult<TItem>
{
    /// <summary>Grupos computados.</summary>
    public required IReadOnlyList<GridDataGroup<TItem>> Groups { get; init; }

    /// <summary>Número total de ítems en todos los grupos.</summary>
    public required int TotalCount { get; init; }

    /// <summary>Descriptores de agrupación que se aplicaron.</summary>
    public required IReadOnlyList<GroupDescriptor> AppliedGroups { get; init; }
}

/// <summary>Interfaz para aplicar agrupación sobre datos en memoria.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
public interface IGridDataGroup<TItem>
{
    /// <summary>Aplica los descriptores de agrupación sobre la colección de ítems.</summary>
    /// <param name="items">Ítems a agrupar.</param>
    /// <param name="groups">Descriptores de agrupación a aplicar.</param>
    /// <returns>Grupos computados y totales.</returns>
    GridDataGroupResult<TItem> Apply(IReadOnlyList<TItem> items, IReadOnlyList<GroupDescriptor> groups);
}
