using Basalto.Core.Validation;

namespace Basalto.Core.Data;

/// <summary>Resultado de intentar confirmar una edición de celda.</summary>
public enum CellEditResult
{
    /// <summary>La edición se confirmó y se aplicó al origen de datos.</summary>
    Committed,

    /// <summary>La edición fue cancelada por el usuario o por el consumidor.</summary>
    Cancelled,

    /// <summary>La edición falló la validación y no se confirmó.</summary>
    ValidationError,
}

/// <summary>Interfaz para editar una celda individual del grid.</summary>
/// <typeparam name="TItem">Tipo del elemento de fila.</typeparam>
/// <typeparam name="TValue">Tipo del valor de la celda.</typeparam>
public interface IGridDataEditor<TItem, TValue>
{
    /// <summary>Inicia la edición de una celda.</summary>
    /// <param name="context">Contexto de edición con el valor actual y metadatos de la celda.</param>
    /// <returns>Contexto actualizado con estado <see cref="CellEditState.Editing"/>.</returns>
    DataGridCellEditContext<TItem, TValue> BeginEdit(DataGridCellEditContext<TItem, TValue> context);

    /// <summary>Confirma la edición con el valor propuesto.</summary>
    /// <param name="context">Contexto de edición con el valor propuesto.</param>
    /// <returns>Resultado de la confirmación.</returns>
    CellEditResult CommitEdit(DataGridCellEditContext<TItem, TValue> context);

    /// <summary>Cancela la edición y descarta el valor propuesto.</summary>
    /// <param name="context">Contexto de edición actual.</param>
    /// <returns>Contexto restaurado con estado <see cref="CellEditState.Cancelled"/>.</returns>
    DataGridCellEditContext<TItem, TValue> CancelEdit(DataGridCellEditContext<TItem, TValue> context);

    /// <summary>Valida el valor propuesto antes de confirmar.</summary>
    /// <param name="context">Contexto de edición con el valor propuesto.</param>
    /// <returns>Lista de errores de validación, vacía si el valor es válido.</returns>
    IReadOnlyList<ValidationError> Validate(DataGridCellEditContext<TItem, TValue> context);
}
