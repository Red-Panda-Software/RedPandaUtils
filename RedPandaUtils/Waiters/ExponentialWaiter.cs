namespace RedPandaUtils.Waiters;

/// <summary>
/// A waiter that takes a exponential approach to the incremental backoff waiting whenever <see cref="IWaiter.WaitAsync"/>
/// is called. Originally starting at 2, the factor doubles on every subsequent call, increasing the exponential backoff.
/// As a safety precaution, a maximum of one minute will be set to avoid infinite waiting times.
/// </summary>
public class ExponentialWaiter : IWaiter
{
    private int _factor = 2;
    private readonly TimeSpan _interval;

    /// <summary>
    /// Creates a new instance of the class and initializes the internal fields of the class.
    /// </summary>
    /// <param name="interval">A <see cref="TimeSpan"/> representing the time to wait between intervals.</param>
    public ExponentialWaiter(TimeSpan interval)
    {
        _interval = interval;
    }

    /// <inheritdoc/>
    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        var interval = Math.Min(
            TimeSpan.FromMilliseconds(_interval.TotalMilliseconds * _factor).TotalMilliseconds,
            TimeSpan.FromMinutes(1).TotalMilliseconds
        );

        _factor *= 2;
        
        await Task.Delay(TimeSpan.FromMilliseconds(interval), cancellationToken);
    }

    /// <inheritdoc/>
    public void Reset()
    {
        _factor = 2;
    }
}
