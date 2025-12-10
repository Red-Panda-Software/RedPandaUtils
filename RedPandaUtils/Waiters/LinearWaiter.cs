namespace RedPandaUtils.Waiters;

/// <summary>
/// A waiter that takes a linear approach to the incremental backoff waiting whenever <see cref="IWaiter.WaitAsync"/>
/// is called. Originally starting at 1, the factor increases on every subsequent call, increasing the linear backoff.
/// As a safety precaution, a maximum of one minute will be set to avoid infinite waiting times.
/// </summary>
public class LinearWaiter : IWaiter
{
    private int _tries = 1;
    private readonly TimeSpan _interval;

    /// <summary>
    /// Creates a new instance of the class and initializes the internal fields of the class.
    /// </summary>
    /// <param name="interval">A <see cref="TimeSpan"/> representing the time to wait between intervals.</param>
    public LinearWaiter(TimeSpan interval)
    {
        _interval = interval;
    }

    /// <inheritdoc/>
    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        var interval = Math.Min(
            TimeSpan.FromMilliseconds(_tries++ * _interval.TotalMilliseconds).TotalMilliseconds,
            TimeSpan.FromMinutes(1).TotalMilliseconds
        );
        
        await Task.Delay(TimeSpan.FromMilliseconds(interval), cancellationToken);
    }

    /// <inheritdoc/>
    public void Reset()
    {
        _tries = 1;
    }
}
