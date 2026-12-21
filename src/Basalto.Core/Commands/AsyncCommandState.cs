using System.Runtime.ExceptionServices;

namespace Basalto.Core.Commands;

/// <summary>
/// Headless state of an asynchronous command: external can-execute condition, single-flight execution
/// (reentrancy protection), cooperative cancellation, last error and cancellation outcome.
/// Platform command wrappers (for example <c>ICommand</c>, WinForms or MAUI commands) bind
/// <see cref="CanExecute"/>, <see cref="IsExecuting"/> and <see cref="LastError"/> to their surface.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="CanExecute"/> is <see langword="false"/> while an execution is in flight. The optional
/// predicate passed to the constructor is evaluated live; call <see cref="RefreshCanExecute"/> when the
/// host knows its inputs changed so <see cref="CanExecuteChanged"/> subscribers are notified.
/// </para>
/// <para>
/// <see cref="ExecuteAsync"/> runs one action at a time: calls made while executing or when
/// <see cref="CanExecute"/> is <see langword="false"/> return <see langword="false"/> without invoking the action.
/// Action exceptions are stored in <see cref="LastError"/> and not rethrown. Cancellation requested through
/// <see cref="Cancel"/> completes cleanly with <see cref="WasCanceled"/> set. Cancellation of the caller's
/// token is rethrown after restoring the settled state.
/// </para>
/// </remarks>
public sealed class AsyncCommandState
{
    private readonly object _gate = new();
    private readonly Func<bool>? _canExecute;
    private CancellationTokenSource? _currentCts;
    private bool _isExecuting;
    private bool _lastCanExecute;
    private Exception? _lastError;
    private bool _wasCanceled;

    /// <summary>
    /// Initializes a new command state.
    /// </summary>
    /// <param name="canExecute">Optional live predicate that determines whether the command may run when idle.</param>
    public AsyncCommandState(Func<bool>? canExecute = null)
    {
        _canExecute = canExecute;
        _lastCanExecute = canExecute?.Invoke() ?? true;
    }

    /// <summary>
    /// Raised after any observable state change: execution start or completion, last error, cancellation outcome
    /// or reported <see cref="CanExecute"/> changes.
    /// </summary>
    public event EventHandler? StateChanged;

    /// <summary>
    /// Raised when the value reported by <see cref="CanExecute"/> changes because execution starts or ends,
    /// or because <see cref="RefreshCanExecute"/> observed a change in the can-execute condition.
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Gets a value indicating whether the command may currently run: the state is idle and the optional
    /// can-execute predicate (when present) returns <see langword="true"/>.
    /// </summary>
    public bool CanExecute
    {
        get
        {
            lock (_gate)
            {
                return !_isExecuting && (_canExecute?.Invoke() ?? true);
            }
        }
    }

    /// <summary>Gets a value indicating whether an action is currently executing.</summary>
    public bool IsExecuting
    {
        get
        {
            lock (_gate)
            {
                return _isExecuting;
            }
        }
    }

    /// <summary>Gets the exception thrown by the last execution, or <see langword="null"/> when it succeeded or was canceled.</summary>
    public Exception? LastError
    {
        get
        {
            lock (_gate)
            {
                return _lastError;
            }
        }
    }

    /// <summary>Gets a value indicating whether the last execution ended through cancellation.</summary>
    public bool WasCanceled
    {
        get
        {
            lock (_gate)
            {
                return _wasCanceled;
            }
        }
    }

    /// <summary>Gets a value indicating whether the last execution failed with an exception.</summary>
    public bool IsFaulted => LastError is not null;

    /// <summary>
    /// Executes <paramref name="execute"/> once if the command can run, guarding against reentrancy.
    /// </summary>
    /// <param name="execute">Asynchronous action to invoke with the cancellation token for this execution.</param>
    /// <param name="cancellationToken">Caller token; cancelling it cancels the action and rethrows the cancellation after cleanup.</param>
    /// <returns>
    /// <see langword="true"/> when the action was invoked (regardless of its eventual success, failure or cancellation);
    /// <see langword="false"/> when the call was ignored because the command was already executing or could not execute.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="execute"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Rethrown when <paramref name="cancellationToken"/> was canceled during execution.</exception>
    public async Task<bool> ExecuteAsync(
        Func<CancellationToken, Task> execute,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(execute);
        CancellationTokenSource cts;

        lock (_gate)
        {
            if (_isExecuting || !(_canExecute?.Invoke() ?? true))
            {
                return false;
            }

            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _currentCts = cts;
            _isExecuting = true;
            _lastError = null;
            _wasCanceled = false;
            _lastCanExecute = false;
        }

        try
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
        catch
        {
            lock (_gate)
            {
                if (ReferenceEquals(_currentCts, cts))
                {
                    _currentCts = null;
                }

                _isExecuting = false;
                _lastError = null;
                _wasCanceled = false;
                _lastCanExecute = _canExecute?.Invoke() ?? true;
            }

            cts.Dispose();
            throw;
        }

        Exception? error = null;
        bool canceled = false;
        OperationCanceledException? callerCanceled = null;

        try
        {
            await execute(cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (cancellationToken.IsCancellationRequested)
        {
            canceled = true;
            callerCanceled = ex;
        }
        catch (OperationCanceledException)
        {
            canceled = true;
        }
        catch (Exception ex)
        {
            error = ex;
        }
        finally
        {
            bool canChanged;
            lock (_gate)
            {
                if (ReferenceEquals(_currentCts, cts))
                {
                    _currentCts = null;
                }

                _isExecuting = false;
                _lastError = error;
                _wasCanceled = canceled;
                bool canNow = _canExecute?.Invoke() ?? true;
                canChanged = canNow != _lastCanExecute;
                _lastCanExecute = canNow;
            }

            cts.Dispose();
            StateChanged?.Invoke(this, EventArgs.Empty);
            if (canChanged)
            {
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        if (callerCanceled is not null)
        {
            ExceptionDispatchInfo.Capture(callerCanceled).Throw();
        }

        return true;
    }

    /// <summary>
    /// Requests cooperative cancellation of the in-flight execution.
    /// </summary>
    /// <returns><see langword="true"/> when an execution was in flight and cancellation was signaled; otherwise <see langword="false"/>.</returns>
    public bool Cancel()
    {
        CancellationTokenSource? cts;
        lock (_gate)
        {
            if (!_isExecuting || _currentCts is null)
            {
                return false;
            }

            cts = _currentCts;
        }

        try
        {
            cts.Cancel();
            return true;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    /// <summary>
    /// Re-evaluates the can-execute condition and raises <see cref="CanExecuteChanged"/> and
    /// <see cref="StateChanged"/> when the reported value differs from the last one.
    /// </summary>
    public void RefreshCanExecute()
    {
        bool canNow;
        lock (_gate)
        {
            canNow = !_isExecuting && (_canExecute?.Invoke() ?? true);
            if (canNow == _lastCanExecute)
            {
                return;
            }

            _lastCanExecute = canNow;
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Clears <see cref="LastError"/> and <see cref="WasCanceled"/> and raises <see cref="StateChanged"/> when either changed.
    /// </summary>
    public void Reset()
    {
        bool changed;
        lock (_gate)
        {
            changed = _lastError is not null || _wasCanceled;
            _lastError = null;
            _wasCanceled = false;
        }

        if (changed)
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
