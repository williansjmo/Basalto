namespace Basalto.Core.Data;

/// <summary>Operador de filtro para una columna del grid.</summary>
public enum FilterOperator
{
    /// <summary>Igualdad exacta.</summary>
    Equals,

    /// <summary>Desigualdad exacta.</summary>
    NotEquals,

    /// <summary>Mayor que.</summary>
    GreaterThan,

    /// <summary>Menor que.</summary>
    LessThan,

    /// <summary>Mayor o igual que.</summary>
    GreaterThanOrEqual,

    /// <summary>Menor o igual que.</summary>
    LessThanOrEqual,

    /// <summary>Contiene el valor (búsqueda de subcadena).</summary>
    Contains,

    /// <summary>Empieza por el valor.</summary>
    StartsWith,

    /// <summary>Termina con el valor.</summary>
    EndsWith,

    /// <summary>El valor es nulo.</summary>
    IsNull,

    /// <summary>El valor no es nulo.</summary>
    IsNotNull,

    /// <summary>El valor está en la lista de valores.</summary>
    In,

    /// <summary>El valor no está en la lista de valores.</summary>
    NotIn,

    /// <summary>El valor está entre dos límites (inclusive).</summary>
    Between,
}

/// <summary>Descriptor de filtro para una columna.</summary>
public sealed class FilterDescriptor
{
    /// <summary>Clave de la columna a filtrar.</summary>
    public required string ColumnKey { get; init; }

    /// <summary>Operador de comparación.</summary>
    public required FilterOperator Operator { get; init; }

    /// <summary>Valor de comparación.</summary>
    public required object? Value { get; init; }

    /// <summary>Segundo valor para operadores como <see cref="FilterOperator.Between"/>.</summary>
    public object? Value2 { get; init; }

    /// <summary>Tipo de datos de la columna, si se conoce.</summary>
    public Type? DataType { get; init; }
}

/// <summary>Resultado de aplicación de filtros sobre un conjunto de ítems.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
public sealed class GridDataFilterResult<TItem>
{
    /// <summary>Ítems que cumplen los filtros aplicados.</summary>
    public required IReadOnlyList<TItem> Items { get; init; }

    /// <summary>Número total de ítems que cumplen los filtros.</summary>
    public required int TotalCount { get; init; }

    /// <summary>Descriptores de filtro que se aplicaron.</summary>
    public required IReadOnlyList<FilterDescriptor> AppliedFilters { get; init; }
}

/// <summary>Interfaz para aplicar filtros sobre datos en memoria.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
public interface IGridDataFilter<TItem>
{
    /// <summary>Aplica los descriptores de filtro sobre la colección de ítems.</summary>
    /// <param name="items">Ítems a filtrar.</param>
    /// <param name="filters">Descriptores de filtro a aplicar.</param>
    /// <returns>Ítems filtrados y conteo total.</returns>
    GridDataFilterResult<TItem> Apply(IReadOnlyList<TItem> items, IReadOnlyList<FilterDescriptor> filters);
}
