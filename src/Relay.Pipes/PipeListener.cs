using System;
using System.Diagnostics.CodeAnalysis;
using System.IO.Pipes;
using System.Threading;

namespace Relay.Pipes;

/// <summary>The server stream of one slot. It is created on demand and serves one client after another.</summary>
/// <remarks>
/// The stream is kept between clients: on Linux, disposing the last instance of a name resets every queued client.
/// It is replaced only after a failed accept or a failed disconnect. No member throws: failures go to
/// <paramref name="onError"/>. Used by the slot thread only.
/// </remarks>
internal sealed class PipeListener(string pipeName, int maxClients, Action<Exception> onError, CancellationToken stop) : IDisposable
{
    private const int OutputBufferLen = 65_536; // the default 0 makes every Windows write wait for the client

    private NamedPipeServerStream? _stream;

    /// <summary>Waits for the next client. False when the pipe could not be created, the accept failed, or on a stop.</summary>
    public bool TryAccept([NotNullWhen(true)] out NamedPipeServerStream? client)
    {
        client = null;
        try
        {
            _stream ??= new NamedPipeServerStream(
                pipeName, PipeDirection.InOut, maxClients, PipeTransmissionMode.Byte, PipeOptions.Asynchronous,
                inBufferSize: 0, outBufferSize: OutputBufferLen);
            _stream.WaitForConnectionAsync(stop).GetAwaiter().GetResult();
            client = _stream;
            return true;
        }
        catch (Exception ex)
        {
            onError(ex);
            Dispose();
            return false;
        }
    }

    /// <summary>Makes the stream ready for the next client. On Windows this discards what the client has not read.</summary>
    public void Disconnect()
    {
        try
        {
            _stream?.Disconnect();
        }
        catch (Exception ex)
        {
            onError(ex);
            Dispose();
        }
    }

    /// <summary>Closes the stream. What was written stays readable for the client.</summary>
    public void Dispose()
    {
        try { _stream?.Dispose(); }
        catch (Exception ex) { onError(ex); }
        _stream = null;
    }
}
