using System.Linq;
using System.Threading;
using FluentAssertions;
using Relay.Pipes;
using Xunit;
using static Relay.Tests.Pipes.PipeTestSupport;

namespace Relay.Tests.Pipes;

/// <summary>Runs alone: the thread pool is shared by the whole process.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class PipePoolCollection
{
    public const string Name = "pipe-pool";
}

/// <summary>The use of the thread pool by <see cref="ReconnectingPipeReader{T}"/>.</summary>
[Collection(PipePoolCollection.Name)]
[Trait("Category", "Integration")]
public sealed class ReconnectingPipeReaderPoolTests
{
    [Fact]
    public void Connect_ManyAbsentServers_LeavesThePoolFree()
    {
        ThreadPool.GetMinThreads(out int minWorkers, out _);
        // Above the minimum the pool adds only one or two workers per second, so held workers would delay the item for seconds.
        var readers = Enumerable.Range(0, minWorkers + 12)
            .Select(_ => new ReconnectingPipeReader<Entry64>(NewPipeName(), 16, connectTimeoutMs: 30_000)).ToArray();
        try
        {
            foreach (var reader in readers) reader.Start();
            Thread.Sleep(200); // lets every reader begin to connect; too short could only hide a defect
            using var ran = new ManualResetEventSlim();

            ThreadPool.QueueUserWorkItem(_ => ran.Set());

            ran.Wait(2_000).Should().BeTrue("an absent server must not hold a pool worker");
        }
        finally
        {
            foreach (var reader in readers) reader.Dispose();
        }
    }
}
