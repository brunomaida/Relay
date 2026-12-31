namespace Relay.Pipes;

/// <summary>Where a <see cref="ReconnectingPipeReader{T}"/> stands.</summary>
public enum PipeReaderState
{
    /// <summary>Created and not started.</summary>
    Idle,

    /// <summary>Without a server: connecting, reading the handshake, or waiting before the next attempt.</summary>
    Connecting,

    /// <summary>The handshake was valid and records are read.</summary>
    Connected,

    /// <summary>Stopped for good. Records already received stay readable until the reader is disposed.</summary>
    Stopped
}
