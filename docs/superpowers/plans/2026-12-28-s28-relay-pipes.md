---
title: "S28 Relay.Pipes: Implementation Plan"
type: plan
solution: Relay
status: draft
created: 2026-12-28
---

# S28 Relay.Pipes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **BLOCKED: do not execute before Libs S5.1 (Relay adopts Prim) closes** (owner, 2026-12-28). Task 1 starts with the check.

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
- Commit gate: `dotnet test Relay.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`, 0 failures.

## Review Focus

1. Another process already serves the same pipe name with a different instance limit: the sink keeps retrying, exposes `LastError`, and serves once the name is free. (Task 3)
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
| `tests/Relay.Tests/Pipes/PipeTestSupport.cs` | `Entry40`, raw client, raw server, `WaitUntil` |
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

- [ ] **Step 1: Check the assumptions of the spec, § Assumptions about S5.1**

Run: `grep -n '"Prim"' Directory.Packages.props src/Relay/Relay.csproj`, then the commit gate.
Expected: Prim is pinned in the first file and referenced in the second; the gate passes. Also confirm that `SpscRing<T>` still has `TryPublish(in T)`, `TryConsume(out T)`, `TryConsumeBatch(Span<T>)` and `Dispose()`, that `IClock.NowTicks` exists, and that the members of `DispatchSink<T>` are unchanged. Anything different: stop and report to the owner.

- [ ] **Step 2: Create the project**

Copy the shape of `src/Relay.Sinks.Http/Relay.Sinks.Http.csproj`, with name, namespace and `PackageId` `Relay.Pipes`, a `Description`, `InternalsVisibleTo` `Relay.Tests`, a `ProjectReference` to Relay, and `PackageReference`s to `Prim` and to `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`PrivateAssets="All"`; add `PackageVersion` `3.3.4`). Both API files start with `#nullable enable`. Add the project to `Relay.sln` in the `src` folder and to the `ProjectReference`s of `Relay.Tests`.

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
- [ ] **Step 5: Implement `PipeHandshake`** with `BinaryPrimitives` for the little-endian `int32`.
- [ ] **Step 6: Run the tests again, then the commit gate.** Expected: PASS.
- [ ] **Step 7: Commit** `feat(S28): add the Relay.Pipes project and handshake (S28 Task 1)`

### Task 2: Broadcast to connected clients

**Files:**
- Create: `src/Relay.Pipes/PipeSlot.cs`, `src/Relay.Pipes/PipeBroadcastSink.cs`, `tests/Relay.Tests/Pipes/PipeTestSupport.cs`
- Test: `tests/Relay.Tests/Pipes/PipeBroadcastSinkTests.cs`

**Interfaces:**
- Consumes: `PipeHandshake`.
- Produces:
  - `PipeBroadcastSink<T>` as in the spec.
  - `internal sealed class PipeSlot<T> where T : unmanaged` with `PipeSlot(string pipeName, int index, int ringCapacity, int maxClients)`, `bool Accepting`, `long DroppedRingFull`, `long Discarded`, `Exception? LastError`, `bool TryPublish(in T item)` (counts a full ring), `void Start()`, `void BeginStop()`, `void Cancel()`, `bool Join(TimeSpan limit)`, `void FreeRing()`.
  - Test helpers: `[StructLayout(LayoutKind.Sequential, Size = 40)] struct Entry40 { public long Value; }`; `RawPipeClient(string name)` with `Connect()`, `byte[] ReadExactly(int count)` and `Dispose()`; `RawPipeServer(string name)` with `Accept()`, `Write(ReadOnlySpan<byte>)` and `Dispose()`; `WaitUntil(Func<bool> condition, int timeoutMs = 5_000)`, which fails the test at the deadline.

- [ ] **Step 1: Write the test helpers and the failing tests**

| Test | Assertions |
|---|---|
| `Connect_FirstBytes_AreHandshake` | `ReadExactly(8)` passes `PipeHandshake.IsValid(…, 64)` |
| `Enqueue_TwoClients_BothReceiveSameSequence` | 1,000 items; both read 0..999 in order |
| `Enqueue_40BytePayload_RoundTrips` | `Entry40` values are equal; the handshake says 40 |
| `Enqueue_NoClientNoNext_CountsDrop` | after 3 items `DroppedNoClient == 3`, `IsHealthy` is true |
| `Enqueue_NoClientWithNext_GoesToNext` | `Next` receives 3, `DroppedNoClient == 0`, `IsHealthy` is false |
| `Enqueue_OneStalledClient_OtherReceivesAll` | ring 16; client A never reads. Publish in steps, waiting for B to read each one, until `DroppedRingFull > 0`. B has every item; the drops belong to one slot; `Next` received 0 |
| `Enqueue_AllClientsFull_GoesToNext` | one stalled client; `Next` received exactly `DroppedRingFull` items |
| `Connect_ClientBeyondMax_ServedAfterSlotFrees` | `maxClients: 1`; dispose client 1; client 2 then gets a handshake |
| `IsHealthy_BeforeStart_IsFalse` | false |
| `Ctor_InvalidArguments_Throw` | empty name; `maxClients` 0 and 255; capacity 3 |

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~PipeBroadcastSinkTests"`. Expected: build error, type not found.
- [ ] **Step 3: Implement `PipeSlot<T>`** by the spec, § Slot thread. Fixed values: output buffer 65,536 bytes; staging buffer 256 items, pinned; idle cadence 10 spins of `SpinWait(20)`, 5 yields, then `Sleep(1)`; thread name `relay-pipe-<pipeName>-<index>`, `BelowNormal`, background. Cancellation uses one `CancellationTokenSource` per slot. The result of a `ValueTask` is taken directly when `IsCompleted`, else through `AsTask().GetAwaiter().GetResult()`.

Opening the gate has one correct order:

```csharp
DiscardRing();                       // counts leftovers
Volatile.Write(ref _accepting, 1);
Interlocked.MemoryBarrier();
if (Volatile.Read(ref _stopping) != 0) Volatile.Write(ref _accepting, 0);
```

- [ ] **Step 4: Implement `PipeBroadcastSink<T>`** by the spec, § Producer path and § Health. `Accept` calls `TryPublish` on **every** accepting slot, without a short circuit. When no slot is accepting and `Next` is null it adds one to `DroppedNoClient`. A second `Start` does nothing; `Start` after `Stop` throws `InvalidOperationException`.
- [ ] **Step 5: Run the tests, then the commit gate.** Expected: PASS.
- [ ] **Step 6: Add the public members to `PublicAPI.Unshipped.txt`.** Build with `-warnaserror`. Expected: no `RS0016`.
- [ ] **Step 7: Commit** `feat(S28): add PipeBroadcastSink (S28 Task 2)`

### Task 3: Sink disconnects, failures and stop

**Files:**
- Modify: `src/Relay.Pipes/PipeSlot.cs`, `src/Relay.Pipes/PipeBroadcastSink.cs`
- Test: `tests/Relay.Tests/Pipes/PipeBroadcastSinkLifecycleTests.cs`

**Interfaces:**
- Consumes: everything Task 2 produces.
- Produces: no new member; the lifecycle rules of the spec, § Ring lifetime and § Stop.

- [ ] **Step 1: Write the failing tests**

| Test | Assertions |
|---|---|
| `IdleClient_Closes_SlotIsFreed` | no item published; dispose the client; `ConnectedClients` becomes 0 |
| `Disconnect_LeftoverItems_CountedAndNotSentToNextClient` | client 1 stalls with a full ring and leaves; `DiscardedOnDisconnect > 0` before any new client; client 2 then receives only the new items |
| `AbandonedClients_DoNotDelayLiveClient` | `maxClients: 1` and busy; 5 clients connect and leave; free the slot; a live client gets its handshake within 2 s |
| `Stop_BlockedWrite_ReturnsWithinLimit` | stalled client; `Stop(200)` returns in under 2 s |
| `Stop_WaitingForClient_ReturnsAtOnce` | `Stop()` returns in under 1 s |
| `Stop_ReadingClient_ReceivesRemainingItems` | publish 100, `Stop()`; the client reads all 100 |
| `Stop_RacingConnect_LeavesNothingAccepting` | 200 rounds of connect and `Stop(100)` at the same time; each ends with `ConnectedClients == 0` and `IsHealthy` false |
| `Stop_ThenNextStops_WithStalledClient_Ends` | `Next` is a `SpscQueueSink<Entry64>` test subclass; stop the sink, then `Next`; `Next.Stop(2_000)` returns in under 1 s |
| `Enqueue_AfterStop_GoesToNext` | `Next` receives the item |
| `UnusablePath_ProcessSurvives` | Linux only (a file-local `FactAttribute`, as `WindowsFactAttribute` in `ReceiverSharedMemoryRouteTests.cs`): pipe name `/nonexistent-relay/p`; `LastError` becomes non-null; `Stop()` returns |
| `NameHeldByOtherServer_ServesAfterRelease` | a `RawPipeServer` with one instance holds the name; `LastError` is set; dispose it; a client gets the sink's handshake |
| `StopAndDispose_Repeated_DoNotThrow` | `Stop` twice, `Dispose` twice, `Dispose` without `Start`, `Dispose` without `Stop` |
| `ConnectDisconnect_WhilePublishing_Survives` | 100 rounds with a publishing thread; `ConnectedClients` ends at 0; `LastError` is null, an `IOException` or a `SocketException` |

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~PipeBroadcastSinkLifecycleTests"`. Expected: failures for the rules Task 2 did not need. Record which tests already pass.
- [ ] **Step 3: Implement the missing rules.** One 1-byte `ReadAsync` stays pending per connection, and any completion ends the connection. A create or accept error waits 1 s; a handshake error does not wait. The loop catches every exception. `Stop` sets every stop flag, then clears every `accepting`, then joins against one shared deadline of `drainTimeoutMs`, cancels, and joins for 1 s more in total. `Dispose` calls `FreeRing` only for slots whose `Join` returned true.
- [ ] **Step 4: Run the tests 5 times in a row, then the commit gate.** Expected: PASS every time.
- [ ] **Step 5: Commit** `feat(S28): harden PipeBroadcastSink lifecycle (S28 Task 3)`

### Task 4: Reconnecting reader

**Files:**
- Create: `src/Relay.Pipes/ReconnectDelay.cs`, `src/Relay.Pipes/PipeReaderState.cs`, `src/Relay.Pipes/ReconnectingPipeReader.cs`
- Test: `tests/Relay.Tests/Pipes/ReconnectDelayTests.cs`, `tests/Relay.Tests/Pipes/ReconnectingPipeReaderTests.cs`

**Interfaces:**
- Consumes: `PipeHandshake`, `RawPipeServer`, `WaitUntil`, `Entry40`.
- Produces: `ReconnectingPipeReader<T>` and `PipeReaderState` as in the spec; `internal struct ReconnectDelay` with `ReconnectDelay(int initialMs, int maxMs)`, `int NextMs()` and `void Reset()`.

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
| `ServerRestart_ReconnectsAndContinues` | items from both servers arrive; `State` passes through `Connecting` |
| `PartialRecord_AtDisconnect_IsDiscarded` | the server sends 1.5 records and closes; the next server sends one; exactly 2 whole records are read |
| `RecordSplitAcrossWrites_IsReassembled` | one record in two writes is read once, equal |
| `BadHandshake_IsRejectedCountedAndRetried` | wrong magic, version and size in turn: `HandshakeRejects == 3`; then a good server works |
| `RawStructServer_WithoutHandshake_DeliversNothing` | the server sends 64-byte records; `HandshakeRejects >= 1`; `TryRead` is false |
| `SilentServer_HandshakeTimesOut` | `connectTimeoutMs: 200`; the server accepts and sends nothing; `ConsecutiveFailures >= 1` |
| `Backoff_WaitsForClock` | `ManualClock`; no server until the first failure, then a server starts; no connection within 300 ms; after `Advance` of 500 ms in ticks it connects |
| `RingFull_AppliesBackPressure_NoLoss` | ring 16; 10,000 items; a slow consumer reads all in order |
| `Stop_DuringBackoffWithFrozenClock_Returns` | `Stop()` returns in under 2 s; `State` is `Stopped` |
| `StopAndDispose_WithFullRing_DoNotThrow` | items already in the ring are readable after `Stop`; `Dispose` twice |
| `UnusablePath_ProcessSurvives` | Linux only, as in Task 3; `LastError` is set |
| `Ctor_InvalidArguments_Throw` | empty name; `initialBackoffMs` 0; `initialBackoffMs` above `maxBackoffMs`; `connectTimeoutMs` 0 |

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~Reconnect"`. Expected: build error, types not found.
- [ ] **Step 3: Implement `ReconnectDelay`, then `ReconnectingPipeReader<T>`** by the spec, § Reader thread. Fixed values: staging buffer 256 items; clock poll every 10 ms on the stop signal; stop join 2 s; thread `relay-pipe-reader-<pipeName>`, background. The handshake read uses a linked `CancellationTokenSource` with `CancelAfter(connectTimeoutMs)`. `Start` follows the rules of the sink.
- [ ] **Step 4: Run the tests 5 times in a row, then the commit gate.** Expected: PASS every time.
- [ ] **Step 5: Update `PublicAPI.Unshipped.txt`,** build with `-warnaserror`. Expected: no `RS0016`.
- [ ] **Step 6: Commit** `feat(S28): add ReconnectingPipeReader (S28 Task 4)`

### Task 5: Both ends together, allocation and benchmark

**Files:**
- Create: `tests/Relay.Tests/Pipes/PipeEndToEndTests.cs`, `benchmarks/Relay.Benchmarks/Sinks/PipeBroadcastSinkBenchmarks.cs`
- Modify: `benchmarks/Relay.Benchmarks/Relay.Benchmarks.csproj` (reference `Relay.Pipes`)

**Interfaces:**
- Consumes: `PipeBroadcastSink<T>`, `ReconnectingPipeReader<T>`.
- Produces: the evidence for the leaf's exit.

- [ ] **Step 1: Write the tests**

| Test | Assertions |
|---|---|
| `TwoReaders_ReceiveSameSequence` | 10,000 items, both equal |
| `SinkRestart_ReadersReconnect` | dispose the sink, start a new one on the same name; both readers receive new items |
| `Enqueue_WithTwoClients_AllocatesZero` | warm up, then 10,000 `Enqueue`: `GC.GetAllocatedBytesForCurrentThread` difference is 0 |
| `TryRead_AllocatesZero` | the same for 10,000 `TryRead` |

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~PipeEndToEndTests"`. Expected: PASS. A failure is a defect of Task 2, 3 or 4: fix it there, in its own commit.
- [ ] **Step 3: Write the benchmark:** `[MemoryDiagnoser]`, `[Params(0, 1, 4)] int Clients`, one method `Enqueue()` with `Entry64`. Each client is drained by its own thread.
- [ ] **Step 4: Smoke run.** `dotnet run -c Release --project benchmarks/Relay.Benchmarks -- --filter "*PipeBroadcastSink*" --job dry --inProcess`. Expected: 3 cases, no error. Do not store the numbers.
- [ ] **Step 5: Prove the exit.** `git diff --stat origin/develop -- src/Relay`. Expected: no output.
- [ ] **Step 6: Commit** `test(S28): cover both pipe ends and add the benchmark (S28 Task 5)`

### Task 6: Documentation

**Files:**
- Modify: `docs/architecture-decisions.md`, `docs/TOPOLOGY.md`, `README.md`, `CLAUDE.md`, `docs/roadmap.md`
- Create: `changelog.d/<branch-slug>.md`

**Interfaces:**
- Consumes: the final public surface.
- Produces: nothing for later tasks.

- [ ] **Step 1: ADR.** Next free number, in the format of the file: `Relay.Pipes` accepts payloads that are not a multiple of 64 bytes. Reason, limit on `Next` and scope come from the spec, § Payload size. Add a pointer to it at the end of ADR-4.
- [ ] **Step 2: Reference docs.** TOPOLOGY: assembly tree, dependency lines and the tier table (warm). README: project table, and one usage example with a sink, a reader, the stop order and the live-only rule. `CLAUDE.md`: § Tier, because the hot scope is no longer all of `src/`, and one row for the sink in § Concrete Sinks.
- [ ] **Step 3: Pending items.** In the S28 row keep the four owner items: Windows validation, official baselines, tag, feed publish. Windows validation covers buffer size, all slots busy, cancellation, a client that leaves during accept, and a reader under another account.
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
