using Basalto.Core.Commands;

namespace Basalto.Core.Tests.Commands;

public sealed class AsyncCommandStateTests
{
    [Fact]
    public void Constructor_Defaults_ToIdleExecutableWithNoOutcome()
    {
        var state = new AsyncCommandState();

        Assert.True(state.CanExecute);
        Assert.False(state.IsExecuting);
        Assert.Null(state.LastError);
        Assert.False(state.WasCanceled);
        Assert.False(state.IsFaulted);
    }

    [Fact]
    public async Task ExecuteAsync_Success_TracksStateAndBlocksReentrancy()
    {
        var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls = 0;
        int stateEvents = 0;
        int canEvents = 0;
        var state = new AsyncCommandState(() => true);
        state.StateChanged += (sender, args) =>
        {
            Assert.Same(state, sender);
            Assert.Same(EventArgs.Empty, args);
            stateEvents++;
        };
        state.CanExecuteChanged += (sender, args) =>
        {
            Assert.Same(state, sender);
            Assert.Same(EventArgs.Empty, args);
            canEvents++;
        };

        Task<bool> first = state.ExecuteAsync(async _ =>
        {
            calls++;
            started.SetResult(true);
            await release.Task;
        });

        await started.Task;

        Assert.True(state.IsExecuting);
        Assert.False(state.CanExecute);
        Assert.Equal(1, stateEvents);
        Assert.Equal(1, canEvents);

        bool second = await state.ExecuteAsync(_ =>
        {
            calls++;
            return Task.CompletedTask;
        });

        Assert.False(second);
        Assert.Equal(1, calls);

        release.SetResult(true);
        Assert.True(await first);
        Assert.False(state.IsExecuting);
        Assert.True(state.CanExecute);
        Assert.Null(state.LastError);
        Assert.False(state.WasCanceled);
        Assert.False(state.IsFaulted);
        Assert.Equal(2, stateEvents);
        Assert.Equal(2, canEvents);
    }

    [Fact]
    public async Task ExecuteAsync_WhenPredicateFalse_ReturnsFalseWithoutInvokingOrRaising()
    {
        bool allowed = false;
        int calls = 0;
        int events = 0;
        var state = new AsyncCommandState(() => allowed);
        state.StateChanged += (_, _) => events++;
        state.CanExecuteChanged += (_, _) => events++;

        bool result = await state.ExecuteAsync(_ =>
        {
            calls++;
            return Task.CompletedTask;
        });

        Assert.False(result);
        Assert.Equal(0, calls);
        Assert.Equal(0, events);
        Assert.False(state.IsExecuting);
        Assert.False(state.CanExecute);
    }

    [Fact]
    public async Task ExecuteAsync_NullAction_ThrowsAndLeavesStateIdle()
    {
        var state = new AsyncCommandState();

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => state.ExecuteAsync(null!));

        Assert.Equal("execute", exception.ParamName);
        Assert.False(state.IsExecuting);
        Assert.True(state.CanExecute);
    }

    [Fact]
    public async Task ExecuteAsync_ActionFault_StoresErrorAndNextExecutionClearsIt()
    {
        var failure = new InvalidOperationException("boom");
        int calls = 0;
        int stateEvents = 0;
        var state = new AsyncCommandState();
        state.StateChanged += (_, _) => stateEvents++;

        bool first = await state.ExecuteAsync(_ =>
        {
            calls++;
            return Task.FromException(failure);
        });

        Assert.True(first);
        Assert.Equal(1, calls);
        Assert.Same(failure, state.LastError);
        Assert.True(state.IsFaulted);
        Assert.False(state.WasCanceled);
        Assert.False(state.IsExecuting);
        Assert.True(state.CanExecute);
        Assert.Equal(2, stateEvents);

        bool second = await state.ExecuteAsync(_ =>
        {
            calls++;
            return Task.CompletedTask;
        });

        Assert.True(second);
        Assert.Equal(2, calls);
        Assert.Null(state.LastError);
        Assert.False(state.IsFaulted);
        Assert.False(state.WasCanceled);
        Assert.Equal(4, stateEvents);
    }

    [Fact]
    public async Task Cancel_Cooperative_CancelsAndMarksCanceled()
    {
        var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var state = new AsyncCommandState();
        int stateEvents = 0;
        state.StateChanged += (_, _) => stateEvents++;

        Task<bool> run = state.ExecuteAsync(async token =>
        {
            started.SetResult(true);
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
        });

        await started.Task;

        Assert.True(state.Cancel());
        Assert.True(await run);
        Assert.False(state.IsExecuting);
        Assert.True(state.WasCanceled);
        Assert.Null(state.LastError);
        Assert.False(state.IsFaulted);
        Assert.True(state.CanExecute);
        Assert.False(state.Cancel());
        Assert.Equal(2, stateEvents);
    }

    [Fact]
    public void Cancel_WhenIdle_ReturnsFalse()
    {
        var state = new AsyncCommandState();

        Assert.False(state.Cancel());
    }

    [Fact]
    public async Task ExecuteAsync_SpontaneousOperationCanceled_MarksCanceledWithoutError()
    {
        var state = new AsyncCommandState();

        bool executed = await state.ExecuteAsync(_ => Task.FromCanceled(new CancellationToken(canceled: true)));

        Assert.True(executed);
        Assert.True(state.WasCanceled);
        Assert.Null(state.LastError);
        Assert.False(state.IsFaulted);
        Assert.False(state.IsExecuting);
    }

    [Fact]
    public async Task ExecuteAsync_CallerCancellation_RethrowsAfterRestoringState()
    {
        using var cts = new CancellationTokenSource();
        var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var state = new AsyncCommandState();
        int stateEvents = 0;
        state.StateChanged += (_, _) => stateEvents++;

        Task<bool> run = state.ExecuteAsync(
            async token =>
            {
                started.SetResult(true);
                await Task.Delay(Timeout.InfiniteTimeSpan, token);
            },
            cts.Token);

        await started.Task;
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);

        Assert.False(state.IsExecuting);
        Assert.True(state.WasCanceled);
        Assert.Null(state.LastError);
        Assert.False(state.IsFaulted);
        Assert.True(state.CanExecute);
        Assert.Equal(2, stateEvents);
    }

    [Fact]
    public async Task ExecuteAsync_PreCanceledCallerToken_RethrowsCanceledTask()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var state = new AsyncCommandState();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => state.ExecuteAsync(token => Task.FromCanceled(token), cts.Token));

        Assert.False(state.IsExecuting);
        Assert.True(state.WasCanceled);
        Assert.Null(state.LastError);
    }

    [Fact]
    public void RefreshCanExecute_RaisesOnlyWhenObservedValueChanges()
    {
        bool allowed = false;
        var state = new AsyncCommandState(() => allowed);
        int stateEvents = 0;
        int canEvents = 0;
        state.StateChanged += (_, _) => stateEvents++;
        state.CanExecuteChanged += (_, _) => canEvents++;

        allowed = true;
        Assert.True(state.CanExecute);
        Assert.Equal(0, stateEvents);

        state.RefreshCanExecute();
        Assert.Equal(1, stateEvents);
        Assert.Equal(1, canEvents);

        state.RefreshCanExecute();
        Assert.Equal(1, stateEvents);
        Assert.Equal(1, canEvents);

        allowed = false;
        state.RefreshCanExecute();
        Assert.Equal(2, stateEvents);
        Assert.Equal(2, canEvents);
        Assert.False(state.CanExecute);
    }

    [Fact]
    public async Task RefreshCanExecute_DuringExecution_StaysFalseAndRaisesOnCompletion()
    {
        bool allowed = true;
        var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var state = new AsyncCommandState(() => allowed);
        int canEvents = 0;
        state.CanExecuteChanged += (_, _) => canEvents++;

        Task<bool> run = state.ExecuteAsync(async _ =>
        {
            started.SetResult(true);
            await release.Task;
        });

        await started.Task;
        Assert.Equal(1, canEvents);

        state.RefreshCanExecute();
        Assert.False(state.CanExecute);
        Assert.Equal(1, canEvents);

        release.SetResult(true);
        Assert.True(await run);
        Assert.True(state.CanExecute);
        Assert.Equal(2, canEvents);
    }

    [Fact]
    public async Task ExecuteAsync_StartNotificationThrows_RollsBackAndDisposesExecution()
    {
        var state = new AsyncCommandState();
        int calls = 0;
        EventHandler throwing = (_, _) => throw new InvalidOperationException("listener failed");
        state.StateChanged += throwing;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => state.ExecuteAsync(_ =>
            {
                calls++;
                return Task.CompletedTask;
            }));

        Assert.Equal(0, calls);
        Assert.False(state.IsExecuting);
        Assert.True(state.CanExecute);
        Assert.Null(state.LastError);
        Assert.False(state.WasCanceled);

        state.StateChanged -= throwing;
        Assert.True(await state.ExecuteAsync(_ =>
        {
            calls++;
            return Task.CompletedTask;
        }));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Reset_ClearsErrorOrCancellationAndRaisesOnlyWhenChanged()
    {
        var faulted = new AsyncCommandState();
        await faulted.ExecuteAsync(_ => Task.FromException(new ApplicationException("fail")));
        int faultEvents = 0;
        faulted.StateChanged += (_, _) => faultEvents++;

        faulted.Reset();
        Assert.Null(faulted.LastError);
        Assert.False(faulted.IsFaulted);
        Assert.False(faulted.WasCanceled);
        Assert.Equal(1, faultEvents);

        faulted.Reset();
        Assert.Equal(1, faultEvents);

        var canceled = new AsyncCommandState();
        await canceled.ExecuteAsync(_ => Task.FromCanceled(new CancellationToken(canceled: true)));
        int cancelEvents = 0;
        canceled.StateChanged += (_, _) => cancelEvents++;

        canceled.Reset();
        Assert.False(canceled.WasCanceled);
        Assert.Equal(1, cancelEvents);

        canceled.Reset();
        Assert.Equal(1, cancelEvents);
    }
}
