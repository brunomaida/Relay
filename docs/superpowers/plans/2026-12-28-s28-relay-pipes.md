---
title: "S28 Relay.Pipes: Implementation Plan"
type: plan
solution: Relay
status: approved
created: 2026-12-28
---

# S28 Relay.Pipes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Unblocked 2026-12-30:** Relay S29 (Prim adoption) is merged and the owner approved the implementation. It was held for Libs S5.1 (owner, 2026-12-28).

**Goal:** Add the `Relay.Pipes` assembly: `PipeBroadcastSink<T>` sends items to up to N named-pipe clients, and `ReconnectingPipeReader<T>` reads them and reconnects by itself.

**Architecture:** The sink owns N fixed slots; each has its own Prim `SpscRing<T>` and thread. The reader owns one I/O thread that fills a ring for `TryRead`. An 8-byte handshake opens each connection; raw structs follow.

**Tech Stack:** .NET 9, C# 13, `System.IO.Pipes`, Prim, xUnit, FluentAssertions, BenchmarkDotNet.

**Spec:** [S28 design](../specs/2026-12-28-s28-relay-pipes-design.md). Read it with this plan: it holds the reasons and the exact public surface.

## Global Constraints

- The diff of `src/Relay` stays empty.
- Dependencies: `Relay` and `Prim` only. The Prim version is the one S5.1 left in `Directory.Packages.props`.
- `net9.0`, `LangVersion` 13, `Nullable` enabled, `ImplicitUsings` disabled, `AllowUnsafeBlocks` true.
- Public types and signatures exactly as in the spec, § Public surface.
- `Enqueue` and `TryRead` allocate zero bytes.
- XML docs on every public member; files under 200 lines where possible; no mocking framework.
- Pipe names in tests are unique and short (`"rp-" + Guid.NewGuid().ToString("N")[..8]`), because Linux limits the socket path length.
- Every wait in a test has a deadline of at most 5 s; no fixed sleep decides a result.
- Commits: `feat(S28): … (S28 Task N)`, with no AI attribution.
- An implementer gets only its own task text, so each task repeats the rules it needs.
- Commit gate: `dotnet test Relay.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`, 0 failures.

## Review Focus

1. Another server in the same process (on Windows, in any process) already holds the pipe name: the sink keeps retrying, exposes `LastError`, and serves once the name is free. (Task 3)
2. `Stop` or `Dispose` called twice, or `Dispose` without `Stop`: no exception and no double free. (Tasks 3 and 4)
3. The reader meets a server that sends raw structs without a handshake, as Wave does today: rejected and counted, never delivered as data. (Task 4)
4. `Stop` during a backoff while the injected clock never advances: returns within 2 s. (Task 4)
5. A client connects and leaves many times while the producer publishes: no crash, and `ConnectedClients` returns to 0. (Task 3)

## Context

Wave has two hand-written pipe servers and two readers. This leaf gives Relay one typed pair. Wave's own migration is a separate leaf in its repository.

Reuses: `DispatchSink<T>` and the builder from Relay; `SpscRing<T>`, `IClock`, `SystemClock`, `ManualClock` and `HfClock` from Prim; the project layout of `src/Relay.Sinks.Http`.
ADRs: ADR-4 (this leaf adds an exception), ADR-10, and the Prim ADR that S5.1 adds.
Out of scope: Wave migration; `NamedPipeSink` and `NamedPipeReceiver`; the stop-order loop in `SpscQueueSink.TryDrainToPrev`, which stays a documented rule.

## Design: Architecture & Flows

New parts are inside `Relay.Pipes`; the neighbours do not change.

### Topology

```
┌───────────────┐        ┌──────────────────────────────────────────┐        ┌─────────┐
│ Relay         │◀───────│ Relay.Pipes  [NEW]                       │───────▶│ Prim    │
│ DispatchSink  │        │                                          │        │ SpscRing│
└───────────────┘        │ PipeBroadcastSink ──▶ PipeSlot × N       │        │ IClock  │
                         │ ReconnectingPipeReader ──▶ ReconnectDelay│        └─────────┘
                         │ PipeHandshake (used by both ends)        │
                         └──────────────────────────────────────────┘
```

### Slot states

```
Listening ──client──▶ Handshake ──ok──▶ Accepting ──client gone / error──▶ Listening
    │                     │ fail: retry at once                               ▲
    └── create/accept error: wait 1 s ────────────────────────────────────────┘
any state ──stop──▶ Ended (ring emptied and counted)
```

### Reader states

```
Idle ──Start──▶ Connecting ──handshake ok──▶ Connected ──disconnect──▶ Connecting
                    │  ▲                                                (after backoff)
                    └──┘ failure: wait 500 ms, doubled up to 5 s
any state ──Stop──▶ Stopped
```

## File Structure

| File | Responsibility |
|---|---|
| `src/Relay.Pipes/Relay.Pipes.csproj` | Project |
| `src/Relay.Pipes/PipeHandshake.cs` | Write and check the 8 bytes |
| `src/Relay.Pipes/PipeBroadcastSink.cs` | Public sink: fan-out, health, counters, lifecycle |
| `src/Relay.Pipes/PipeSlot.cs` | One client: ring, thread, pipe |
| `src/Relay.Pipes/ReconnectDelay.cs` | Backoff arithmetic, no I/O |
| `src/Relay.Pipes/PipeReaderState.cs` | Enum |
| `src/Relay.Pipes/ReconnectingPipeReader.cs` | Public reader |
| `src/Relay.Pipes/PublicAPI.Shipped.txt`, `PublicAPI.Unshipped.txt` | API snapshot |
| `tests/Relay.Tests/Pipes/PipeTestSupport.cs` | `Entry40`, raw client, raw server, `WaitUntil`, `StallClient` |
| `tests/Relay.Tests/Pipes/*Tests.cs` | One file per task concern |

---

### Task 1: Project and handshake

**Files:**
- Create: `src/Relay.Pipes/Relay.Pipes.csproj`, `src/Relay.Pipes/PipeHandshake.cs`, `src/Relay.Pipes/PublicAPI.Shipped.txt`, `src/Relay.Pipes/PublicAPI.Unshipped.txt`
- Modify: `Relay.sln`, `Directory.Packages.props`, `.claude/config/path-tiers.json`, `tests/Relay.Tests/Relay.Tests.csproj`
- Test: `tests/Relay.Tests/Pipes/PipeHandshakeTests.cs`

**Interfaces:**
- Consumes: nothing.
- Produces: `internal static class PipeHandshake` with `const int Size = 8`, `static void Write(Span<byte> destination, int itemSize)`, `static bool IsValid(ReadOnlySpan<byte> source, int itemSize)`.

- [ ] **Step 1: Update the branch and check what S5.1 left**

Bring the branch up to date with `origin/develop` first.

Run: `grep -n '"Prim"' Directory.Packages.props src/Relay/Relay.csproj`, then the commit gate.
Expected: Prim is pinned in the first file and referenced in the second; the gate passes. Also confirm that `SpscRing<T>` still has `TryPublish(in T)`, `TryConsume(out T)`, `TryConsumeBatch(Span<T>)` and `Dispose()`, that `IClock.NowTicks`, `SystemClock.Instance` and `ManualClock.Advance(long)` exist, and that the members of `DispatchSink<T>` are unchanged. Anything different: stop and report to the owner.

- [ ] **Step 2: Create the project**

Copy the shape of `src/Relay.Sinks.Http/Relay.Sinks.Http.csproj`, with name, namespace and `PackageId` `Relay.Pipes`, a `Description`, `InternalsVisibleTo` `Relay.Tests`, `net9.0`, `LangVersion` 13, `Nullable` enabled, `ImplicitUsings` disabled, `AllowUnsafeBlocks` true, a `ProjectReference` to Relay, and `PackageReference`s to `Prim` and to `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`PrivateAssets="All"`; add the `PackageVersion` that Prim's `Directory.Packages.props` uses, `4.14.0` today). Both API files start with `#nullable enable`. Add the project to `Relay.sln` in the `src` folder and to the `ProjectReference`s of `Relay.Tests`.

In `path-tiers.json` replace `hot: ["src/"]` with `["src/Relay/", "src/Relay.Sinks.Http/", "src/Relay.Sinks.Observability/"]` and set `warm` to `["src/Relay.Pipes/"]`.

- [ ] **Step 3: Write the failing tests**

```csharp
[Fact] public void Write_Layout_MatchesSpec()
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
```

- [ ] **Step 4: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~PipeHandshakeTests"`. Expected: build error, `PipeHandshake` not found.
- [ ] **Step 5: Implement `PipeHandshake`:** ASCII `RLP`, version byte 1, then `itemSize`, with `BinaryPrimitives` for the little-endian `int32`.
- [ ] **Step 6: Run the tests again, then the commit gate.** Expected: PASS.
- [ ] **Step 7: Commit** `feat(S28): add the Relay.Pipes project and handshake (S28 Task 1)`

### Task 2: Broadcast to connected clients

**Files:**
- Create: `src/Relay.Pipes/PipeSlot.cs`, `src/Relay.Pipes/PipeBroadcastSink.cs`, `tests/Relay.Tests/Pipes/PipeTestSupport.cs`
- Modify: `src/Relay.Pipes/PublicAPI.Unshipped.txt`
- Test: `tests/Relay.Tests/Pipes/PipeBroadcastSinkTests.cs`

**Interfaces:**
- Consumes: `PipeHandshake.Size`, `Write(Span<byte>, int)`, `IsValid(ReadOnlySpan<byte>, int)`.
- Produces, internal: `sealed class PipeSlot<T> where T : unmanaged` with `PipeSlot(string pipeName, int index, int ringCapacity, int maxClients)`, `bool Accepting`, `long DroppedRingFull`, `long Discarded`, `Exception? LastError`, `bool TryPublish(in T item)`, `void Start()`, `bool TryOpen()`, `void BeginStop()`, `void Cancel()`, `bool Join(TimeSpan limit)` (true when there is no thread), `void FreeRing()`.
- Produces, test helpers: `[StructLayout(LayoutKind.Sequential, Size = 40)] struct Entry40 { public long Value; }`; `RawPipeClient(string name)` with `Connect(int timeoutMs = 5_000)`, `byte[] ReadExactly(int count, int timeoutMs = 5_000)`, `Dispose()`, opened `InOut` and asynchronous; `RawPipeServer(string name)` with `Accept()`, `Write(ReadOnlySpan<byte>)`, `Dispose()`; `WaitUntil(Func<bool> condition, int timeoutMs = 5_000)`, which fails the test at the deadline; `StallClient(sink)`, which publishes in groups of 16 until `DroppedRingFull` grows, then checks that the ring is still full after 5 ms, and only then checks again after 100 ms. If either check fails, it goes back to publishing. "Still full" means that one more publish adds one drop. A single burst is not a stall: it only means that the producer outran the thread. With the 100 ms pause after every burst the helper needs about 6 s, more than the 5 s limit of a wait; with the 5 ms check first, about 0.4 s (Linux probe).
- Produces, public:

```csharp
public sealed class PipeBroadcastSink<T> : DispatchSink<T> where T : unmanaged
{
    public PipeBroadcastSink(string pipeName, int ringCapacity, int maxClients = 4); // maxClients 1..254
    public int  MaxClients { get; }
    public int  ConnectedClients { get; }      // slots with Accepting
    public long DroppedRingFull { get; }       // sum over all slots
    public long GetDroppedRingFull(int slot);
    public long DroppedNoClient { get; }
    public long DiscardedOnDisconnect { get; } // sum of Discarded
    public Exception? LastError { get; }       // most recent of any slot
    public void Start();                       // second call: no-op; after Stop: InvalidOperationException
    public void Stop(int drainTimeoutMs = 5_000);
    public override bool IsHealthy { get; }
    protected override bool Accept(in T item);
    public override void Flush();              // no-op
    public override void Dispose();
}
```

**Test rules:** pipe names are `"rp-" + Guid.NewGuid().ToString("N")[..8]`. Every wait has a deadline of at most 5 s; no fixed sleep decides a result. The handshake is sent **before** the slot accepts items, so a test publishes only after `WaitUntil(() => sink.ConnectedClients == n)`. Rings hold at least 1,024 items for 1,000 published and 16,384 for 10,000, unless the test wants a full ring.

- [ ] **Step 1: Write the test helpers and the failing tests**

| Test | Assertions |
|---|---|
| `Connect_FirstBytes_AreHandshake` | `ReadExactly(8)` passes `PipeHandshake.IsValid(…, 64)` |
| `Enqueue_TwoClients_BothReceiveSameSequence` | 1,000 items; both read 0..999 in order |
| `Enqueue_40BytePayload_RoundTrips` | `Entry40` values are equal; the handshake says 40 |
| `Enqueue_NoClientNoNext_CountsDrop` | after 3 items `DroppedNoClient == 3`, `IsHealthy` is true |
| `Enqueue_NoClientWithNext_GoesToNext` | `Next` receives 3, `DroppedNoClient == 0`, `IsHealthy` is false |
| `Enqueue_OneStalledClient_OtherReceivesAll` | ring 16; client A never reads. Publish one item, wait until B read it, repeat until `DroppedRingFull > 0`: paced like this, only A's ring can fill. B has every item; all drops belong to one slot; `Next` received 0 |
| `Enqueue_AllClientsFull_GoesToNext` | one client that never reads, ring 16; `StallClient`; `Next` received exactly `DroppedRingFull` items |
| `IsHealthy_BeforeStart_IsFalse` | false, with and without `Next` |
| `Start_AfterStop_Throws` | `InvalidOperationException` |
| `Ctor_InvalidArguments_Throw` | empty name; `maxClients` 0 and 255; capacity 3 |

`Next` is set with `RelayBuilder.Start<T, PipeBroadcastSink<T>>(sink).To(next).Build()`.

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~PipeBroadcastSinkTests"`. Expected: build error, type not found.
- [ ] **Step 3: Implement `PipeSlot<T>`.** This task delivers the connection loop on the success path and a plain stop; Task 3 adds the failure rules.
  - Ring: Prim `SpscRing<T>`, created in the constructor. `TryPublish` adds one to `DroppedRingFull` when the ring is full.
  - Thread: background, `BelowNormal`, named `relay-pipe-<pipeName>-<index>`.
  - Stream: `NamedPipeServerStream`, `InOut`, byte mode, `PipeOptions.Asynchronous`, `maxNumberOfServerInstances = maxClients`, output buffer 65,536 bytes, input buffer 0.
  - Loop: wait for a client, write the 8-byte handshake, open the gate, drain. When the client is gone, close the gate, call `Disconnect()` and wait again on the same stream.
  - Drain: `TryConsumeBatch` into a pinned staging buffer of 256 items, then one `WriteAsync` of the whole batch with the slot's token. When empty: 10 times `SpinWait(20)`, 5 times `Yield`, then `Sleep(1)`.
  - Asynchronous calls: use the `ValueTask` result directly when `IsCompleted`, else `AsTask().GetAwaiter().GetResult()`. One `CancellationTokenSource` per slot.
  - Gate: one `int _state` with `Closed`, `Accepting` and `Stopping`. `TryOpen()` empties the ring into `Discarded`, then returns `Interlocked.CompareExchange(ref _state, Accepting, Closed) == Closed`. When the client is gone, a compare-exchange from `Accepting` to `Closed`. `BeginStop()` is `Interlocked.Exchange(ref _state, Stopping)`. `Accepting` is `Volatile.Read(ref _state) == Accepting`.
  - Exceptions: the loop catches every exception, stores it in `LastError` and starts over; one that leaves the thread ends the process, and on Linux `SocketException` is not an `IOException`. An `OperationCanceledException` after `BeginStop` is not stored; the thread then ends.

- [ ] **Step 4: Implement `PipeBroadcastSink<T>`**
  - `Accept` calls `TryPublish` on **every** accepting slot, without a short circuit, and returns true when at least one took the item. When no slot is accepting and `Next` is null, it adds one to `DroppedNoClient`.
  - `IsHealthy` is false before `Start` and once `Stop` begins. Between them it is true when a slot is accepting **or** `Next` is null. The second case exists because `Enqueue` skips `Accept` on an unhealthy sink, and the drop would not be counted.
  - `Stop` sets the stop flag, calls `BeginStop` and `Cancel` on every slot and joins them for up to 1 s; Task 3 adds the drain.
  - XML docs state: single producer; stop order producer, then this sink, then `Next`; nothing is kept while no client is connected; a new client may receive at most one stale item; `T` should be a multiple of 64 bytes at high rates, and another size cannot use a typed queue sink as `Next`; without `Next` the sink reports healthy with no client, so a `MultiSink` branch needs its own `Next`.
- [ ] **Step 5: Run the tests, then the commit gate.** Expected: PASS.
- [ ] **Step 6: List the public members in `PublicAPI.Unshipped.txt`.** Run `dotnet build src/Relay.Pipes -c Release -warnaserror`. Expected: no `RS0016`.
- [ ] **Step 7: Commit** `feat(S28): add PipeBroadcastSink (S28 Task 2)`

### Task 3: Sink disconnects, failures and stop

**Files:**
- Modify: `src/Relay.Pipes/PipeSlot.cs`, `src/Relay.Pipes/PipeBroadcastSink.cs`
- Test: `tests/Relay.Tests/Pipes/PipeBroadcastSinkLifecycleTests.cs`

**Interfaces:**
- Consumes: `PipeSlot<T>`, `PipeBroadcastSink<T>`, `RawPipeClient`, `RawPipeServer`, `WaitUntil`, `Entry40`, `StallClient(sink)` (returns only when the client's pipe and the slot's ring are both full and stay full; its full contract is in Task 2, Interfaces), all in the files above and in `tests/Relay.Tests/Pipes/PipeTestSupport.cs`.
- Produces: no new member.

**Test rules:** pipe names are `"rp-" + Guid.NewGuid().ToString("N")[..8]`. Every wait has a deadline of at most 5 s; no fixed sleep decides a result. The handshake is sent **before** the slot accepts items, so a test publishes only after `WaitUntil(() => sink.ConnectedClients == n)`. Rings hold at least 1,024 items for 1,000 published and 16,384 for 10,000, unless the test wants a full ring. "Linux only" means a file-local `FactAttribute` that sets `Skip`, as `WindowsFactAttribute` in `tests/Relay.Tests/SwanRoutes/ReceiverSharedMemoryRouteTests.cs`.

- [ ] **Step 1: Write the failing tests**

| Test | Assertions |
|---|---|
| `IdleClient_Closes_SlotIsFreed` | no item published; dispose the client; `ConnectedClients` becomes 0 |
| `Connect_ClientBeyondMax_ServedAfterSlotFrees` | `maxClients: 2`, both busy. Client 3 connects and reads on its own task: no handshake within 300 ms; free one slot; the handshake arrives |
| `QueuedClient_SurvivesOnlySlotFreed` | Linux only; `maxClients: 1`; client 2 queues while client 1 is connected; client 1 leaves; client 2 gets its handshake |
| `AbandonedClients_DoNotDelayLiveClient` | Linux only; `maxClients: 2`, both busy; 5 clients connect and leave; a live client queues; free one slot; it gets its handshake within 2 s |
| `Disconnect_LeftoverItems_CountedAndNotSentToNextClient` | `StallClient` on client 1, which then leaves; `DiscardedOnDisconnect > 0` before any new client; client 2 then receives only the new items |
| `Stop_BlockedWrite_ReturnsWithinLimit` | `StallClient`; `Stop(200)` takes at least 150 ms (a timed join can return slightly early) and returns in under 2 s; `DiscardedOnDisconnect > 0` |
| `Stop_WaitingForClient_ReturnsAtOnce` | `Stop()` returns in under 1 s; `LastError` is null |
| `Stop_ReadingClient_ReceivesRemainingItems` | publish 100, `Stop()`; the client reads all 100; `LastError` is null |
| `Slot_TryOpenAfterBeginStop_ReturnsFalse` | on a `PipeSlot<Entry64>` that is not started, no threads: `TryOpen()` is true and `Accepting` is true; on a second one, `BeginStop()` first: `TryOpen()` is false and `Accepting` is false |
| `Stop_ThenNextStops_WithStalledClient_Ends` | `Next` is a `SpscQueueSink<Entry64>` test subclass set through the builder, ring of 4,096 items, `flushIntervalMs: 1`, whose `WriteToBackend` waits on a `ManualResetEventSlim`; `StallClient`; publish until `Next` has accepted at least 20 more items, because its thread takes the first ones out of the ring; `sink.Stop(200)`; release the backend; `Next.Stop(2_000)`, timed; assert under 1 s only after both sinks have stopped, because a failed assertion that unwinds while the thread of `Next` still runs would free its ring under it |
| `Enqueue_AfterStop_GoesToNext` | `Next` receives the item |
| `UnusablePath_ProcessSurvives` | Linux only; pipe name `/nonexistent-relay/p`; `LastError` becomes non-null; `Stop()` returns |
| `NameHeldByOtherServer_ServesAfterRelease` | a `RawPipeServer` with one instance holds the name; `LastError` is set; dispose it; a client gets the sink's handshake |
| `StopAndDispose_Repeated_DoNotThrow` | `Stop` twice, `Dispose` twice, `Dispose` without `Start`, `Dispose` without `Stop` |
| `ConnectDisconnect_WhilePublishing_Survives` | 100 rounds with a publishing thread; `ConnectedClients` ends at 0; the sink still serves a new client |

A stop during the handshake write has no test of its own: 8 bytes always fit the pipe buffer, so the state cannot be held. `Slot_TryOpenAfterBeginStop_ReturnsFalse` covers the step that follows it.

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~PipeBroadcastSinkLifecycleTests"`. Expected: failures for the missing rules. Record which tests already pass.
- [ ] **Step 3: Implement the rules**
  - **Dead client:** one 1-byte `ReadAsync` stays pending per connection. The client never writes, so any completion ends the connection. The read has a token source of its own per connection, linked to the slot's. At any end of a connection, a failed handshake write included: cancel it, wait for the read, ignore its result and exception, then `Disconnect()`. Without the cancel, a failed write with a peer that is still open would block the slot for good.
  - **Stream reuse:** after `Disconnect()` the slot waits again on the same stream. It disposes the stream and creates a new one only after an accept error or a failed `Disconnect()`. On a stop it disposes the stream **without** `Disconnect()`, which on Windows discards data the client has not read.
  - **Waits:** after a create or accept error, dispose, wait 1 s on the stop signal, create again. After a failed handshake write, accept again at once.
  - **Leftovers:** the ring is emptied into `Discarded` right after a disconnect, before the gate opens, and when the thread ends. A batch whose write failed or was cancelled counts too.
  - **`BeginStop`:** when the old state was not `Accepting`, cancel the slot at once. An accepting slot keeps draining until its ring is empty.
  - **`Stop`:** `BeginStop` on every slot; join all against one shared deadline of `drainTimeoutMs`, while accepting slots drain; `Cancel` the rest; join for 1 s more in total; return even if a thread is stuck.
  - **`Dispose`:** `Stop`, then `FreeRing` only for slots whose `Join` returned true. A leaked ring is better than a use-after-free.
- [ ] **Step 4: Prove the stop-order test can fail.** In `Stop_ThenNextStops_WithStalledClient_Ends`, swap the order: release the backend, `Next.Stop(2_000)`, timed, then `sink.Stop(200)`, then the assertion. The backend must be free first, otherwise it causes the wait and the step proves nothing. Expected: `Next.Stop(2_000)` uses its full 2,000 ms and the test fails. If it passes, the client is not stalled: fix the helper. Restore the order.
- [ ] **Step 5: Run the tests 5 times in a row, then the commit gate.** Expected: PASS every time.
- [ ] **Step 6: Commit** `feat(S28): harden PipeBroadcastSink lifecycle (S28 Task 3)`

### Task 4: Reconnecting reader

**Files:**
- Create: `src/Relay.Pipes/ReconnectDelay.cs`, `src/Relay.Pipes/PipeReaderState.cs`, `src/Relay.Pipes/ReconnectingPipeReader.cs`
- Modify: `src/Relay.Pipes/PublicAPI.Unshipped.txt`
- Test: `tests/Relay.Tests/Pipes/ReconnectDelayTests.cs`, `tests/Relay.Tests/Pipes/ReconnectingPipeReaderTests.cs`

**Interfaces:**
- Consumes: `PipeHandshake.Size`, `Write(Span<byte>, int)`, `IsValid(ReadOnlySpan<byte>, int)`; `RawPipeServer`, `WaitUntil`, `Entry40` from `tests/Relay.Tests/Pipes/PipeTestSupport.cs`; Prim `IClock`, `ManualClock`, `HfClock.Frequency`.
- Produces, internal: `struct ReconnectDelay` with `ReconnectDelay(int initialMs, int maxMs)`, `int NextMs()`, `void Reset()`.
- Produces, public:

```csharp
public enum PipeReaderState { Idle, Connecting, Connected, Stopped }

public sealed class ReconnectingPipeReader<T> : IDisposable where T : unmanaged
{
    public ReconnectingPipeReader(string pipeName, int ringCapacity, IClock? clock = null,
        int initialBackoffMs = 500, int maxBackoffMs = 5_000, int connectTimeoutMs = 2_000); // null clock: SystemClock.Instance
    public PipeReaderState State { get; }
    public int  ConsecutiveFailures { get; }   // reset by a valid handshake
    public long HandshakeRejects { get; }
    public Exception? LastError { get; }
    public void Start();                       // second call: no-op; after Stop: InvalidOperationException
    public bool TryRead(out T item);           // single consumer thread
    public void Stop();
    public void Dispose();
}
```

**Test rules:** pipe names are `"rp-" + Guid.NewGuid().ToString("N")[..8]`. Every wait has a deadline of at most 5 s; no fixed sleep decides a result. "Linux only" means a file-local `FactAttribute` that sets `Skip`, as `WindowsFactAttribute` in `tests/Relay.Tests/SwanRoutes/ReceiverSharedMemoryRouteTests.cs`.

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact] public void NextMs_DoublesUpToMax_AndResets()
{
    var d = new ReconnectDelay(500, 5_000);
    new[] { d.NextMs(), d.NextMs(), d.NextMs(), d.NextMs(), d.NextMs(), d.NextMs() }
        .Should().Equal(500, 1_000, 2_000, 4_000, 5_000, 5_000);
    d.Reset();
    d.NextMs().Should().Be(500);
}
```

| Test | Assertions |
|---|---|
| `TryRead_AfterHandshake_ReturnsItemsInOrder` | 1,000 items equal; `State` is `Connected`; `ConsecutiveFailures == 0` |
| `Start_BeforeServer_ConnectsLater` | server created after the first failure; the item arrives |
| `ServerRestart_ReconnectsAndContinues` | items from both servers arrive; `State` is `Connecting` in between |
| `PartialRecord_AtDisconnect_IsDiscarded` | the server sends 1.5 records and closes; the next server sends one; exactly 2 whole records are read |
| `RecordSplitAcrossWrites_IsReassembled` | one record in two writes is read once, equal |
| `BadHandshake_IsRejectedCountedAndRetried` | wrong magic, version and size in turn: `HandshakeRejects == 3`; then a good server works |
| `RawStructServer_WithoutHandshake_DeliversNothing` | the server sends 64-byte records; `HandshakeRejects >= 1`; `TryRead` is false |
| `SilentServer_HandshakeTimesOut` | `connectTimeoutMs: 200`; the server accepts and sends nothing; `ConsecutiveFailures >= 1` |
| `Backoff_WaitsForClock` | `ManualClock`, `connectTimeoutMs: 200`; no server until the first failure, then one starts; no connection within 300 ms; after advancing 500 ms in ticks it connects |
| `Backoff_ResetByHandshake` | `ManualClock`, `connectTimeoutMs: 200`; two failures (500, then 1,000 ms), connect, server closes; advancing 500 ms is enough to reconnect |
| `RingFull_AppliesBackPressure_NoLoss` | ring 16; 10,000 items; a slow consumer reads all in order |
| `Stop_DuringBackoffWithFrozenClock_Returns` | `Stop()` returns in under 2 s; `State` is `Stopped` |
| `Stop_WhileConnected_LeavesNoError` | `LastError` is null |
| `StopAndDispose_WithFullRing_DoNotThrow` | items already in the ring are readable after `Stop`; `Dispose` twice |
| `UnusablePath_ProcessSurvives` | Linux only; pipe name `/nonexistent-relay/p`; `LastError` is set |
| `Ctor_InvalidArguments_Throw` | empty name; `initialBackoffMs` 0; `initialBackoffMs` above `maxBackoffMs`; `connectTimeoutMs` 0 |

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~Reconnect"`. Expected: build error, types not found.
- [ ] **Step 3: Implement `ReconnectDelay`, then `ReconnectingPipeReader<T>`**
  - **Thread:** background, named `relay-pipe-reader-<pipeName>`; one `CancellationTokenSource` for the stop.
  - **Connect:** `NamedPipeClientStream`, `InOut` (the server detects a dead client through its own read), `PipeOptions.Asynchronous`, limit `connectTimeoutMs`.
  - **Handshake:** read 8 bytes within `connectTimeoutMs`, through a linked source with `CancelAfter`. On Linux a client can connect while all slots are busy and then receives nothing. An invalid handshake adds one to `HandshakeRejects` and counts as a failure.
  - **Read:** staging buffer of 256 items; publish whole records to the ring and move the partial tail to the front. Discard the tail on a disconnect.
  - **Ring full:** retry with `Sleep(1)` while watching the stop signal. Never drop.
  - **Backoff:** wait before every attempt except the first, also after a disconnect. Due time = `clock.NowTicks` + delay in ticks; check it every 10 ms on the stop signal. Compute the due time **before** publishing `State` and `ConsecutiveFailures`; a test that sees them may advance the clock at once. A valid handshake resets the delay and `ConsecutiveFailures`.
  - **Exceptions:** catch every one, store it in `LastError`, back off. A cancellation after the stop flag is not stored.
  - **Stop:** cancel and join for up to 2 s. `Dispose` frees the ring only if the thread ended or never started.
  - XML docs state: one consumer thread; `TryRead` must have stopped before `Dispose`; items stay readable after `Stop`; items published while disconnected are lost.
- [ ] **Step 4: Run the tests 5 times in a row, then the commit gate.** Expected: PASS every time.
- [ ] **Step 5: List the public members in `PublicAPI.Unshipped.txt`.** Run `dotnet build src/Relay.Pipes -c Release -warnaserror`. Expected: no `RS0016`.
- [ ] **Step 6: Commit** `feat(S28): add ReconnectingPipeReader (S28 Task 4)`

### Task 5: Both ends together, allocation and benchmark

**Files:**
- Create: `tests/Relay.Tests/Pipes/PipeEndToEndTests.cs`, `benchmarks/Relay.Benchmarks/Sinks/PipeBroadcastSinkBenchmarks.cs`
- Modify: `benchmarks/Relay.Benchmarks/Relay.Benchmarks.csproj` (reference `Relay.Pipes`)

**Interfaces:**
- Consumes: `PipeBroadcastSink<T>(string pipeName, int ringCapacity, int maxClients = 4)` with `Start`, `Stop`, `ConnectedClients`, `DroppedRingFull`; `ReconnectingPipeReader<T>(string pipeName, int ringCapacity, …)` with `Start`, `TryRead(out T)`, `State`; `WaitUntil` from `tests/Relay.Tests/Pipes/PipeTestSupport.cs`.
- Produces: the evidence for the leaf's exit.

**Test rules:** pipe names are `"rp-" + Guid.NewGuid().ToString("N")[..8]`. Every wait has a deadline of at most 5 s; no fixed sleep decides a result. The handshake is sent **before** the slot accepts items, so a test publishes only after `WaitUntil(() => sink.ConnectedClients == n)`. Rings hold at least 1,024 items for 1,000 published and 16,384 for 10,000, unless the test wants a full ring. The reader's `State == Connected` is not enough: it is set before the slot accepts.

- [ ] **Step 1: Write the tests**

| Test | Assertions |
|---|---|
| `TwoReaders_ReceiveSameSequence` | 10,000 items, both equal |
| `SinkRestart_ReadersReconnect` | dispose the sink, start a new one on the same name; both readers receive new items |
| `Enqueue_WithTwoClients_AllocatesZero` | warm up, then 10,000 `Enqueue`: `GC.GetAllocatedBytesForCurrentThread` difference is 0 |
| `TryRead_AllocatesZero` | the same for 10,000 `TryRead` |

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~PipeEndToEndTests"`. Expected: PASS. A failure is a defect of an earlier task: fix it in its own commit.
- [ ] **Step 3: Write the benchmark.** `[MemoryDiagnoser]`, `[Params(0, 1, 4)] int Clients`, `Entry64`, ring 65,536, each client drained by its own thread. One method publishes 32,768 items with `OperationsPerInvoke = 32_768`. `[GlobalSetup]` waits until `ConnectedClients == Clients`. `[IterationSetup]` waits until the clients have read everything. `[GlobalCleanup]` throws if `DroppedRingFull` is not 0. An unpaced loop would measure the full-ring path instead.
- [ ] **Step 4: Smoke run.** `dotnet run -c Release --project benchmarks/Relay.Benchmarks -- --filter "*PipeBroadcastSink*" --job dry --inProcess`. Expected: 3 cases, no error. Do not store the numbers.
- [ ] **Step 5: Prove the exit.** `git diff --stat origin/develop...HEAD -- src/Relay`. Expected: no output.
- [ ] **Step 6: Commit** `test(S28): cover both pipe ends and add the benchmark (S28 Task 5)`

### Task 6: Documentation

**Files:**
- Modify: `docs/architecture-decisions.md`, `docs/TOPOLOGY.md`, `README.md`, `CLAUDE.md`, `docs/roadmap.md`, and what the rebuild regenerates (`docs/roadmap.data.json`, `docs/_index.md`)
- Create: `changelog.d/<branch-slug>.md`

**Interfaces:**
- Consumes: the final public surface.
- Produces: nothing for later tasks.

- [ ] **Step 1: ADR.** Next free number, in the format of the file: `Relay.Pipes` accepts payloads that are not a multiple of 64 bytes. Reason: Wave's `QuoteSnapshot` has 40 bytes, and padding it to 64 adds 60% to every pipe write to avoid some false sharing on a warm path. Limit: such a `T` cannot use a typed queue sink as `Next`, whose constructor rejects it. Scope: `Relay.Pipes` only. Add a pointer to it at the end of ADR-4.
- [ ] **Step 2: Reference docs.** TOPOLOGY: assembly tree, dependency lines and the tier table (warm). README: project table, and one usage example with a sink, a reader, the stop order and the live-only rule. `CLAUDE.md`: § Tier, because the hot scope is no longer all of `src/`, and one row for the sink in § Concrete Sinks.
- [ ] **Step 3: Pending items.** In the S28 row keep the four owner items: Windows validation, official baselines, tag, feed publish. Windows validation covers buffer size, all slots busy, cancellation, `Disconnect()` and stream reuse, a client that leaves during accept, a name held by another process, and a reader under another account.
- [ ] **Step 4: Changelog fragment** through the `changelog-draft` skill.
- [ ] **Step 5: Rebuild** with `python ~/.claude/design/_build_proto.py .`, run the commit gate, and check that every relative link in the changed files resolves. Expected: gate passes, no dead link.
- [ ] **Step 6: Commit** `docs(S28): document Relay.Pipes (S28 Task 6)`

---

## Model Routing

| Step | Role | Tier | Model | Rationale |
|---|---|---|---|---|
| 1 | gen | Standard | Workhorse | The assumption check needs judgment |
| 2, 3 | gen | Architectural | Architect | Native memory lifetime and cross-thread stop: the hardest part |
| 4 | gen | Standard | Workhorse | One thread and a clear state machine |
| 5, 6 | gen | Standard | Workhorse | Tests, benchmark and prose |
| 1-6 (per-task review) | review | Architectural | Architect | `adversarial-reviewer` after each task |
| Pre-merge review | review | Architectural | Architect | Whole branch; verifier ≥ generator |

Executor: none — every task writes tests, concurrent code or prose.

> [!DECISION] gh-issue-gate
> Issue-worthy: **No** — the work is already tracked by Relay S28 and Libs S3.1.

> [!DECISION] phase-intake
> Classification: **macro** `S28` in the new group **P11 Named-Pipe Fan-out**, target **Unreleased**.
> Current tree (relevant slice): P10 › S27 Linux Cloud Benchmark Reference (done); P11 › S28 (this leaf).
> Fork of an existing row? **No**.
> - **Option A**: `S28` as reserved (recommended)
> - **Option B**: another place in the tree, named by the owner

> [!DECISION] execution
> Method: Default **Subagent-driven**, Native only by reviewer note. Execution starts only after Libs S5.1 closes.
