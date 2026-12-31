namespace Relay.Pipes;

/// <summary>The wait before each reconnect: it starts at the initial value and doubles up to the maximum.</summary>
/// <remarks>A mutable struct: keep it in a field that is not <c>readonly</c>.</remarks>
internal struct ReconnectDelay
{
    private readonly int _initialMs;
    private readonly int _maxMs;

    private int _nextMs;

    /// <summary>Starts at <paramref name="initialMs"/>, which is not above <paramref name="maxMs"/>.</summary>
    public ReconnectDelay(int initialMs, int maxMs)
    {
        _initialMs = initialMs;
        _maxMs     = maxMs;
        _nextMs    = initialMs;
    }

    /// <summary>Returns the current delay and doubles it for the next call.</summary>
    public int NextMs()
    {
        int current = _nextMs;
        _nextMs = current > _maxMs / 2 ? _maxMs : current * 2; // compared before doubling: no overflow
        return current;
    }

    /// <summary>Starts again at the initial delay.</summary>
    public void Reset() => _nextMs = _initialMs;
}
