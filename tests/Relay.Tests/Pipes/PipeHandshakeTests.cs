using System;
using FluentAssertions;
using Relay.Pipes;
using Xunit;

namespace Relay.Tests.Pipes;

/// <summary>Wire layout of the 8-byte handshake that opens every pipe connection.</summary>
public sealed class PipeHandshakeTests
{
    [Fact]
    public void Write_Layout_MatchesSpec()
    {
        Span<byte> b = stackalloc byte[PipeHandshake.Size];
        PipeHandshake.Write(b, 40);
        b.ToArray().Should().Equal((byte)'R', (byte)'L', (byte)'P', 1, 40, 0, 0, 0);
    }

    [Theory]
    [InlineData(0, 0xFF)] // magic
    [InlineData(3, 2)]    // version
    [InlineData(4, 64)]   // size
    public void IsValid_OneByteChanged_ReturnsFalse(int index, byte value)
    {
        Span<byte> b = stackalloc byte[PipeHandshake.Size];
        PipeHandshake.Write(b, 40);
        PipeHandshake.IsValid(b, 40).Should().BeTrue();
        b[index] = value;
        PipeHandshake.IsValid(b, 40).Should().BeFalse();
    }
}
