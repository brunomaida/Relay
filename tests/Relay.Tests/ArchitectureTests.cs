using System;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Xunit;

namespace Relay.Tests;

/// <summary>Dependency rules of Relay: Prim is the only package, and Relay defines no type that Prim ships.</summary>
public sealed class ArchitectureTests
{
    private static readonly Assembly s_relay = typeof(DispatchSink<>).Assembly;

    private static readonly string[] MovedToPrim =
        ["HfClock", "ThreadAffinity", "SpscRingBuffer", "MpscRingBuffer", "PaddedLong", "NativeBuffer"];

    [Fact]
    public void Relay_DefinesNoTypeThatPrimShips() =>
        s_relay.GetTypes().Select(t => t.Name.Split('`')[0]).Should().NotIntersectWith(MovedToPrim);

    [Fact]
    public void Relay_ReferencesOnlyTheBclAndPrim() =>
        s_relay.GetReferencedAssemblies().Select(a => a.Name!)
            .Where(n => !n.StartsWith("System.", StringComparison.Ordinal)
                     && !n.StartsWith("Microsoft.Win32.", StringComparison.Ordinal))
            .Should().BeEquivalentTo("Prim");
}
