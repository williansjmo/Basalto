using Basalto.Core.Validation;

namespace Basalto.Core.Data;

/// <summary>Estado de una edición de celda en el grid.</summary>
public enum CellEditState
{
    /// <summary>La celda no está en edición.</summary>
    Idle,

    /// <summary>El usuario está editando; el valor propuesto aún no se ha confirmado.</summary>
    Editing,

    /// <summary>La edición se confirmó y se aplicó al origen de datos.</summary>
    Committed,

    /// <summary>El usuario canceló la edición.</summary>
    Cancelled,

    /// <summary>El valor propuesto no pasó la validación.</summary>
    Error,
}

/// <summary>Contexto de edición de una celda expuesto al consumidor.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
/// <typeparam name="TValue">Tipo del valor de la celda.</typeparam>
public sealed class DataGridCellEditContext<TItem, TValue>
{
    /// <summary>Índice de fila en la página actual.</summary>
    public int RowIndex { get; init; }

    /// <summary>Índice de columna en la página actual.</summary>
    public int ColumnIndex { get; init; }

    /// <summary>Clave de la columna.</summary>
    public string ColumnKey { get; init; } = string.Empty;

    /// <summary>Elemento de fila asociado a la celda.</summary>
    public required TItem CurrentItem { get; init; }

    /// <summary>Valor actual del origen de datos.</summary>
    public TValue? CurrentValue { get; init; }

    /// <summary>Valor propuesto por el usuario durante la edición.</summary>
    public TValue? ProposedValue { get; set; }

    /// <summary>Estado actual de la edición.</summary>
    public CellEditState State { get; init; }

    /// <summary>Errores de validación, si los hay.</summary>
    public IReadOnlyList<ValidationError> Errors { get; init; } = [];
}

/// <summary>Argumentos del evento de finalización de edición de celda.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
/// <typeparam name="TValue">Tipo del valor de la celda.</typeparam>
public sealed class DataGridCellEditEndingEventArgs<TItem, TValue> : EventArgs
{
    /// <summary>Contexto de edición.</summary>
    public required DataGridCellEditContext<TItem, TValue> Context { get; init; }

    /// <summary>Cuando <see langword="true"/>, cancela la confirmación y deja la celda en edición.</summary>
    public bool Cancel { get; set; }
}

/// <summary>Argumentos del evento de edición de celda finalizada.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
/// <typeparam name="TValue">Tipo del valor de la celda.</typeparam>
public sealed class DataGridCellEditEndedEventArgs<TItem, TValue> : EventArgs
{
    /// <summary>Contexto de edición.</summary>
    public required DataGridCellEditContext<TItem, TValue> Context { get; init; }

    /// <summary><see langword="true"/> si la edición se confirmó; <see langword="false"/> si se canceló o falló la validación.</summary>
    public bool Committed { get; init; }
}

/// <summary>Habilita o deshabilita la edición de celdas en el grid.</summary>
public enum GridEditMode
{
    /// <summary>Solo lectura (comportamiento v1).</summary>
    None,

    /// <summary>Edición de una celda a la vez.</summary>
    Cell,
}

/// <summary>Argumentos del evento de solicitud de edición de celda.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
public sealed class DataGridCellEditRequestedEventArgs<TItem> : EventArgs
{
    /// <summary>Índice de fila en la página actual.</summary>
    public int RowIndex { get; init; }

    /// <summary>Índice de columna en la página actual.</summary>
    public int ColumnIndex { get; init; }

    /// <summary>Clave de la columna.</summary>
    public string ColumnKey { get; init; } = string.Empty;

    /// <summary>Valor actual del origen de datos.</summary>
    public object? CurrentValue { get; init; }
}
