namespace RedPandaUtils.Waiters;

/// <summary>
/// The functional contract that every waiter needs to implement.
/// </summary>
public interface IWaiter
{
    /// <summary>
    /// Awaits the specified interval, increasing on every subsequent call, with a maximum of one minute.
    /// </summary>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to interrupt the wait.</param>
    /// <returns>An awaitable <see cref="Task"/>.</returns>
    Task WaitAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Resets the waiter back to the original interval.
    /// </summary>
    void Reset();
}
