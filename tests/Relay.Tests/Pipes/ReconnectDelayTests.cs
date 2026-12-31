using System.Linq;
using FluentAssertions;
using Relay.Pipes;
using Xunit;

namespace Relay.Tests.Pipes;

/// <summary>The delay sequence between two connection attempts.</summary>
public sealed class ReconnectDelayTests
{
    [Fact]
    public void NextMs_DoublesUpToMax_AndResets()
    {
        var d = new ReconnectDelay(500, 5_000);
        new[] { d.NextMs(), d.NextMs(), d.NextMs(), d.NextMs(), d.NextMs(), d.NextMs() }
            .Should().Equal(500, 1_000, 2_000, 4_000, 5_000, 5_000);
        d.Reset();
        d.NextMs().Should().Be(500);
    }

    [Fact]
    public void NextMs_LargestMax_DoesNotOverflow()
    {
        var d = new ReconnectDelay(1_500_000_000, int.MaxValue);
        Enumerable.Range(0, 3).Select(_ => d.NextMs()).Should().Equal(1_500_000_000, int.MaxValue, int.MaxValue);
    }
}
