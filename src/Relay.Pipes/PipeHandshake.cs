using System;
using System.Buffers.Binary;

namespace Relay.Pipes;

/// <summary>
/// The 8 bytes a server sends first on every connection: ASCII <c>RLP</c>, the protocol version, then the
/// record size as a little-endian <c>int32</c>. It rejects builds whose records differ in size, not in layout.
/// </summary>
internal static class PipeHandshake
{
    /// <summary>Length of the handshake in bytes.</summary>
    public const int Size = 8;

    private const byte Version    = 1;
    private const int  SizeOffset = 4;

    private static ReadOnlySpan<byte> Prefix => [(byte)'R', (byte)'L', (byte)'P', Version];

    /// <summary>Writes the handshake for records of <paramref name="itemSize"/> bytes.</summary>
    public static void Write(Span<byte> destination, int itemSize)
    {
        Prefix.CopyTo(destination);
        BinaryPrimitives.WriteInt32LittleEndian(destination[SizeOffset..], itemSize);
    }

    /// <summary>True when <paramref name="source"/> starts with a handshake for records of <paramref name="itemSize"/> bytes.</summary>
    public static bool IsValid(ReadOnlySpan<byte> source, int itemSize) =>
        source.Length >= Size
        && source.StartsWith(Prefix)
        && BinaryPrimitives.ReadInt32LittleEndian(source[SizeOffset..]) == itemSize;
}
