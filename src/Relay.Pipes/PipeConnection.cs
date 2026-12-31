using System;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;

namespace Relay.Pipes;

/// <summary>One client on a server stream, from the accept to its end. It does not own the stream.</summary>
/// <remarks>
/// The client never writes, so one pending 1-byte read is the signal that it left: any completion ends the connection.
/// Without it a dead client would hold its slot until the next write. Used by the slot thread only.
/// </remarks>
internal sealed class PipeConnection : IDisposable
{
    private readonly NamedPipeServerStream   _stream;
    private readonly CancellationToken       _stop;
    private readonly CancellationTokenSource _readCts;
    private readonly Task                    _pendingRead;

    /// <summary>Starts watching the client. <paramref name="stop"/> cancels writes and the pending read.</summary>
    public PipeConnection(NamedPipeServerStream stream, CancellationToken stop)
    {
        _stream      = stream;
        _stop        = stop;
        _readCts     = CancellationTokenSource.CreateLinkedTokenSource(stop);
        _pendingRead = WatchClientAsync();
    }

    /// <summary>True once the client closed its end, or the stop cancelled the read.</summary>
    public bool ClientGone => _pendingRead.IsCompleted;

    /// <summary>Writes all <paramref name="bytes"/>. Blocks while the pipe is full, until the client reads or leaves, or the stop.</summary>
    public void Write(ReadOnlyMemory<byte> bytes)
    {
        ValueTask write = _stream.WriteAsync(bytes, _stop);
        if (write.IsCompleted) write.GetAwaiter().GetResult();
        else write.AsTask().GetAwaiter().GetResult();
    }

    /// <summary>
    /// Ends the pending read and waits for it, so that the stream can be disconnected and used again. The cancellation is
    /// needed: after a failed write the client may still hold its end open, and the read would never end by itself.
    /// </summary>
    public void Dispose()
    {
        _readCts.Cancel();
        try { _pendingRead.GetAwaiter().GetResult(); } catch { } // how the read ended says nothing more
        _readCts.Dispose();
    }

    // Async on purpose: a read that throws at the call also ends as a completed task.
    private async Task WatchClientAsync() =>
        await _stream.ReadAsync(new byte[1], _readCts.Token).ConfigureAwait(false);
}
