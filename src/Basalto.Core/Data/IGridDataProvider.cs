namespace Basalto.Core.Data;

/// <summary>
/// Supplies one page of rows for a <see cref="GridDataEngine{TItem}"/>.
/// Implementations can be local (in memory) or remote (HTTP, database, cache).
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
public interface IGridDataProvider<TItem>
{
    /// <summary>
    /// Gets the requested page.
    /// </summary>
    /// <param name="request">Page index, page size and sort descriptors. Already validated by the engine.</param>
    /// <param name="cancellationToken">Token cancelled when the request is superseded or the caller cancels.</param>
    /// <returns>The page result.</returns>
    ValueTask<GridDataResult<TItem>> GetPageAsync(GridDataRequest request, CancellationToken cancellationToken = default);
}
