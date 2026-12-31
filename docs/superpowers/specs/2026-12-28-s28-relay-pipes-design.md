---
title: "S28 Relay.Pipes: Design"
type: spec
solution: Relay
status: implemented
created: 2026-12-28
---

# S28 Relay.Pipes: Design

A new add-on assembly, `Relay.Pipes`, with two public types: `PipeBroadcastSink<T>` sends every item to up to N named-pipe clients, and `ReconnectingPipeReader<T>` reads such a stream and survives server restarts.

Roadmap leaf: S28 in the [Relay roadmap](../../roadmap.md). It implements row S3.1 of the Libs roadmap (Libs framework v1 design, § 5.3.4, in the Libs repository).

## Intent

Wave has two hand-written copies of the server (`BroadcastPublisher`, `BroadcastQuotePublisher`) and two of the reader (`PipeTickSource`, `PipeQuoteSource`). Each copy owns its ring, its thread and its connection loop; the servers also count drops. One typed pair in Relay replaces the shared part; Wave keeps only the mapping from its domain types to the wire struct.

The current server accepts one client per pipe. The new sink accepts several, and a slow client must not affect the others.

**Behaviour change for Wave (owner, 2026-12-28: live only).** Today the server keeps up to 65,536 items per pipe while no client is connected and delivers them on the next connection. The new sink keeps nothing: a client receives only what is published while it is connected. A ChartHost restart therefore leaves a gap in its live data.

## Scope of this leaf

The owner ruled on 2026-12-28: **design only for now**. No product code is written until Libs S5.1 (Relay adopts Prim) closes.

This design therefore targets **Relay as S5.1 leaves it**: the core already depends on Prim, its typed rings, clock and `NativeBuffer` come from Prim, and the feed, the Prim pin and the CI rule are already settled in the repository. S28 inherits those and decides none of them. The plan starts with a check of these assumptions; see [Assumptions about S5.1](#assumptions-about-s51).

## Goals

- N clients per pipe, N fixed at construction.
- The producer never blocks, never allocates and never throws because of a client.
- A stalled or dead client costs only its own slot.
- The reader reconnects without help after a server restart and never yields a torn record.
- Reconnect logic is testable with `ManualClock`, without real waits for the backoff.

## Non-goals

- Reliable delivery, replay or acknowledgement. The transport is lossy by design.
- Variable-length or `PacketSink` payloads. `NamedPipeSink` and `NamedPipeReceiver` in the core already cover framed bytes, and they stay unchanged.
- Remote pipes, authentication or encryption.
- Migrating Wave. That is a leaf in the Wave repository.
- Logging. The types expose state and counters; the consumer logs.

## Anti-goals

- A change in `src/Relay`. The diff of that directory for the implementation must be empty.
- A dependency other than Relay and Prim.

## Constraints

| Constraint | Source |
|---|---|
| Dependencies: `Relay` and `Prim` only | Libs design § 5.1; the Prim dependency is owner-approved (O7) |
| Target `net9.0`, C# 13, `Nullable` on, `ImplicitUsings` off | Relay `CLAUDE.md` |
| Tier high-perf, warm | Libs design § 5.1 |
| Rings come from Prim's public `SpscRing<T>` | S5.1 deletes `SpscRingBuffer<T>` |
| Exit: reconnect tests pass; Relay BDN unchanged | Libs roadmap S3.1 |

## Approaches

| | A. Slot = ring + thread | B. Rings per client, one I/O thread | C. One ring, one cursor per client |
|---|---|---|---|
| Producer cost | One publish per connected client | Same as A | One publish, any N |
| Slow client | Blocks only its own thread | Needs a pending-write state machine | Reader must detect that it was overwritten |
| Threads per pipe | N, blocked while no client is connected | 1 | N |
| Ring memory per pipe | N rings | N rings | 1 ring |
| New primitives | None | None | A broadcast ring that Prim does not have |
| Matches the Libs design | Yes | Yes | No (it asks for one SPSC ring per client) |

**Picked: A** (owner, 2026-12-28). It isolates clients by construction and is the closest to the code Wave runs today. B saves threads but moves the isolation into cancellation logic. C adds a new lock-free primitive for a warm path.

## Design

```
 producer thread                 PipeBroadcastSink<T>                        client process
┌──────────────┐   Accept   ┌──────────────────────────────┐            ┌───────────────────────────┐
│ Enqueue(in T)├──────┬────>│ slot 0: SpscRing ─> thread 0 ├── pipe ───>│ ReconnectingPipeReader<T> │
└──────────────┘      ├────>│ slot 1: SpscRing ─> thread 1 ├── pipe ───>│  I/O thread ─> SpscRing   │
                      └──x  │ slot 2: waiting for a client │            │  TryRead(out T)           │
   no slot took it          └──────────────────────────────┘            └───────────────────────────┘
        └──> Next (if set)
```

### Public surface

```csharp
namespace Relay.Pipes;

public sealed class PipeBroadcastSink<T> : DispatchSink<T> where T : unmanaged
{
    public PipeBroadcastSink(string pipeName, int ringCapacity, int maxClients = 4);

    public int  MaxClients { get; }
    public int  ConnectedClients { get; }           // slots with accepting = true
    public long DroppedRingFull { get; }            // sum over all slots
    public long GetDroppedRingFull(int slot);
    public long DroppedNoClient { get; }            // no client and no Next
    public long DiscardedOnDisconnect { get; }      // accepted, then lost with the client
    public Exception? LastError { get; }

    public void Start();
    public void Stop(int drainTimeoutMs = 5_000);

    public override bool IsHealthy { get; }         // see Health
    protected override bool Accept(in T item);
    public override void Flush();                   // no-op: each batch is written at once
    public override void Dispose();
}

public enum PipeReaderState { Idle, Connecting, Connected, Stopped }

public sealed class ReconnectingPipeReader<T> : IDisposable where T : unmanaged
{
    public ReconnectingPipeReader(
        string pipeName,
        int ringCapacity,
        IClock? clock = null,                       // null: SystemClock.Instance
        int initialBackoffMs = 500,
        int maxBackoffMs = 5_000,
        int connectTimeoutMs = 2_000);

    public PipeReaderState State { get; }
    public int  ConsecutiveFailures { get; }        // reset by a successful handshake
    public long HandshakeRejects { get; }
    public Exception? LastError { get; }

    public void Start();
    public bool TryRead(out T item);                // single consumer thread
    public void Stop();
    public void Dispose();
}
```

Argument checks: `pipeName` not empty; `ringCapacity` a positive power of two (Prim checks it); `maxClients` from 1 to 254, the Windows limit; `initialBackoffMs` at least 1 and not above `maxBackoffMs`; `connectTimeoutMs` at least 1. `ringCapacity` has no default because the ring is zeroed, and so committed, at construction: 65,536 items of 64 B are 4 MiB **per slot**.

`Start` runs once. A stopped instance is not restarted; create a new one.

### Producer path

1. `DispatchSink<T>.Enqueue` reads `IsHealthy`. When it is false the item goes straight to `Next`.
2. `Accept` visits each slot. It skips a slot that is not accepting, and calls `TryPublish` on the others. A full ring adds one to that slot's drop counter.
3. `Accept` returns `true` when at least one slot took the item.

| Situation | `Next` set | No `Next` |
|---|---|---|
| No client | Item goes to `Next` | Dropped, counted in `DroppedNoClient` |
| Some clients full, at least one took it | Counted for the full ones; `Next` does **not** see it | Same |
| All connected clients full | Counted for each one; item goes to `Next` | Counted for each one |

Single producer, as in every SPSC sink of Relay.

### Health

> As-built: see D1.

`IsHealthy` is false before `Start` and as soon as `Stop` begins. Between them it is true when at least one slot is accepting, **or when `Next` is null**.

- The second case exists only for counting. `Enqueue` is not virtual and skips `Accept` on an unhealthy sink, so a drop without a client could not be counted otherwise.
- Consequence: a sink without `Next` used as a branch of a `MultiSink` reports healthy with no client, so the fallback of the `MultiSink` does not run for it. Give that branch its own `Next`.

**Stop order: producer, then this sink, then `Next`.** When a queue sink stops, `TryDrainToPrev` offers its backlog to its predecessor while that one is healthy. If `Next` stops first, clients can get those items late, and a refused one counts in `DroppedRingFull`. Stopping this sink first makes it unhealthy, so it takes nothing back. The XML docs state this order and a test follows it. Before 1.2.1 (S30) the wrong order could also loop until the join limit; since then a refused item goes to the own backend of `Next`.

### Slot thread

One background thread per slot, `BelowNormal`, named `relay-pipe-<pipeName>-<slot>`.

```
create server stream ─> wait for client ─> write handshake ─> empty ring ─> accepting = true
        ^                                                                          │
        │                                                                          v
        └── Disconnect() <──── accepting = false <── client gone or I/O error <── drain batches
```

After a client leaves, the slot calls `Disconnect()` on its stream and waits for the next client on the same stream. Before `Disconnect()` it cancels the pending 1-byte read through a token of that connection and waits for it: after a failed write the peer may still hold its end open, and the read would never complete by itself. A failed handshake write takes the same path. The slot disposes the stream, and creates a new one, only after an accept error or when `Disconnect()` fails. On a stop it disposes the stream **without** `Disconnect()`, which on Windows discards data the client has not read yet. On Linux all instances of one name share a listening socket; when the last instance is disposed, that socket closes and every queued client is reset.

- **Stream options:** `PipeDirection.InOut`, byte mode, `PipeOptions.Asynchronous`, `maxNumberOfServerInstances = maxClients`, and an explicit output buffer of 64 KiB. The .NET default is 0, and on Windows a write to a pipe without a buffer waits for the client to read. Asynchronous mode is what makes a blocked accept or write cancellable; disposing the handle under a blocked synchronous call is not a reliable way out.
- **Drain:** `TryConsumeBatch` into a pinned staging buffer of up to 256 items, then one `WriteAsync` of the whole batch with the stop token. The thread takes the result inline when it completed synchronously, and blocks on it otherwise.
- **Idle:** spin, yield, then `Sleep(1)`, the cadence of the core sinks.
- **Dead client while idle:** a write is the only other way to notice a dead client, so on a quiet symbol a dead client would hold its slot for a long time. The slot keeps one 1-byte `ReadAsync` pending per connection. The client never writes, so any completion of that read means the connection is over.
- **Create or accept failure:** record `LastError`, wait 1 s on the stop signal, try again. Without the wait, a process with no free file descriptor would spin.
- **Handshake write failure:** accept the next client at once, without a wait. On Linux, clients that gave up stay in the accept queue; a wait for each would block a live client for minutes.
- **Exceptions:** the loop catches every exception, stores it in `LastError` and takes the matching path above. A cancellation caused by `Stop` is not an error and is not stored. A list of types is not safe: on Linux a create, accept or connect can throw `SocketException`, which is not an `IOException`, and an exception that leaves a thread ends the process.
- **Stop race:** the gate is one state field: closed, accepting or stopping. The slot opens it only with a compare-exchange from closed to accepting; `Stop` writes stopping with an exchange. A slot can therefore never open after `Stop` has reached it. In this document `accepting = true` means that state.

### Ring lifetime

> As-built: see D4.

A ring is native memory. Freeing it while the producer can still publish is a use-after-free. So:

- Rings are allocated in the constructor and freed only in `Dispose`, never on a disconnect.
- Items left in the ring are emptied by the slot thread, the only consumer, at three points: right after a disconnect, just before `accepting = true`, and when the thread ends. Each time they are added to `DiscardedOnDisconnect`, as is a batch whose write failed or was cancelled. A write that succeeded is never counted, even if the client did not read it. On Windows, a write that is blocked when the client leaves can end as a success (inferred from the hosted run of 2026-12-31, where the test timed out waiting for more than 256).
- An `Enqueue` call that read `accepting = true` just before the disconnect may publish after that emptying. The next client can then receive **at most one** stale item. This is documented, not prevented: preventing it needs a producer handshake on every item.
- `Dispose` requires that the producer has stopped, as for every Relay sink.
- If a slot thread does not end within the join limits of `Stop`, its ring is **not** freed. A leak at shutdown is better than a crash.

### Stop

1. Set the stop flag, then `accepting = false` on every slot. From here a late `Enqueue` goes to `Next`.
2. A slot that is waiting for a client, writing a handshake or waiting after a create failure is cancelled at once.
3. A slot with a client drains its ring until it is empty or `drainTimeoutMs` ends. At the deadline its blocked write is cancelled.
4. Join the threads. The limits are shared by all slots, not per slot: `drainTimeoutMs`, then 1 s after the cancellation. `Stop` returns after that even if a thread is stuck.

### Wire format

Per connection, server to client:

| Offset | Size | Content |
|---|---|---|
| 0 | 3 | ASCII `RLP` |
| 3 | 1 | Protocol version, `1` |
| 4 | 4 | `sizeof(T)`, little-endian `int32` |
| 8 | n × `sizeof(T)` | Raw structs, no per-item header |

The handshake costs 8 bytes per connection and nothing per item. It rejects two builds whose structs differ in size. It does **not** detect a changed layout of the same size.

It is not compatible with the pipes Wave has today, which send raw structs only. Wave must change both ends in the same release.

### Payload size

Any `unmanaged` `T` is accepted. This is an **exception to ADR-4**, which asks for a multiple of 64 bytes in every `DispatchSink<T>`, and S28 records it in its own ADR.

- Reason: Wave's `QuoteSnapshot` has 40 bytes. Padding it to 64 adds 60% to every pipe write, to avoid some false sharing on a warm path.
- Limit: such a `T` cannot use a typed `SpscQueueSink` or `MpscQueueSink` as `Next`, because their constructors reject it.
- The XML docs recommend a multiple of 64 when the rate is high.

### Reader thread

> As-built: see D2 and D3.

1. Connect with `connectTimeoutMs`, `PipeDirection.InOut`, asynchronous mode.
2. Read the 8-byte handshake, also within `connectTimeoutMs`. This limit is needed: on Linux a client can connect while all slots are taken, and then waits in the socket backlog with no data.
3. Bad magic, version or size: add one to `HandshakeRejects`, close, back off, retry. The server may be upgraded later, so this is not terminal.
4. Read into a staging buffer. Publish all whole records to the ring and keep the partial tail for the next read. On disconnect, discard the partial tail.
5. Ring full: wait for the consumer (back-pressure), also watching the stop signal. The reader itself never drops an item; loss happens on the server side.

Loss that no counter shows: bytes already in the operating system's pipe buffer when the connection ends, and items published while this client was away.

Records already in the reader's ring stay readable after a disconnect and after `Stop`, until `Dispose`.

**Stop and lifetime:** `Stop` cancels the pending connect or read and joins for up to 2 s. `TryRead` must have stopped before `Dispose`. If the thread did not end, the ring is not freed, as in the sink.

**Exceptions:** as in the slot thread, the loop catches every exception, stores it in `LastError` and backs off. A cancellation caused by `Stop` is not stored.

**Backoff:** every attempt after the first waits, including the one right after a disconnect, so a server that accepts and drops cannot cause a tight loop. The wait starts at `initialBackoffMs`, doubles on each failure, is capped at `maxBackoffMs`, and is reset by a successful handshake. The due time comes from `IClock.NowTicks`; the thread checks it every 10 ms on the stop signal, so `ManualClock` controls it in tests. The connect and handshake limits use real time, because the operating system call does.

### Allocation

- `Enqueue` and `TryRead`: zero bytes.
- I/O threads: a small task object only when an operation does not complete at once. In a throwaway Linux probe, 20,000 writes of 64 B allocated 1,800 bytes in total. This number is indicative, not a baseline.

## Build, packaging and CI

| Topic | Decision | Reason |
|---|---|---|
| Project | `src/Relay.Pipes/`, in `Relay.sln` | ADR-10: add-on sinks are separate assemblies. The commit gate and CI then cover it with no extra command |
| Tests | `tests/Relay.Tests/Pipes/` | The other two add-ons are tested there |
| Benchmark | One class in `benchmarks/Relay.Benchmarks/Sinks/`: `Enqueue` with 0, 1 and 4 clients | Needed for an official baseline |
| Prim | Version from `Directory.Packages.props`, as S5.1 leaves it | One pin per repository |
| Version | Relay's, from `Directory.Build.props` | Same as the other add-ons; one tag releases all. The Libs definition of done says new packages ship `1.0.0`; this differs on purpose |
| Public API snapshot | `PublicApiAnalyzers` with `PrivateAssets=all`, on `Relay.Pipes` | Libs rule A10 |
| Path tiers | `hot` lists the three existing `src/` projects; `warm` gets `src/Relay.Pipes/` | `hot` wins over `warm` on overlap, so today's `src/` entry would make the add-on hot |
| ADR | One: `Relay.Pipes` accepts payloads outside ADR-4 | The dependency on Prim is covered by the ADR of S5.1 |

## Tests

Real pipes, xUnit, no mocks. Pipe names are unique per test.

| Area | Cases |
|---|---|
| Fan-out | N clients receive the same sequence; client N+1 gets no handshake and connects after a slot is free |
| Isolation | One client that never reads: the other receives everything; drops are counted only for the stalled slot |
| `Next` | No client, with and without `Next`; one full client among two; all clients full; stop order with a queue sink as `Next` and a stalled client |
| Lifecycle | Dead idle client frees its slot; stop with a blocked write ends within the limit; stop while waiting for a client and during a handshake; no slot left accepting after a stop; dispose without start; an unusable pipe path does not end the process, for sink and reader |
| Stale data | Items left by client 1 do not reach client 2 and are counted as discarded |
| Abandoned clients | With all slots taken, several clients connect and leave; a live client then gets the next free slot without a wait per dead one |
| Handshake | Wrong magic, version and size are rejected, counted and retried |
| Reader | Server restart; reader started before the server; partial record discarded; backoff sequence with `ManualClock`; full ring applies back-pressure; stop and dispose with a full ring |
| Payload | 40-byte and 64-byte structs |
| Allocation | Zero bytes for `Enqueue` with connected clients and for `TryRead` |

Exit "Relay BDN unchanged": the diff of `src/Relay` is empty, and the owner's official run confirms it.

## Pending outside the cloud session

These need the owner's machine or Windows, and are recorded in the S28 roadmap row:

- Windows validation. .NET named pipes on Linux run over Unix sockets, so buffer sizes, the all-slots-busy behaviour and cancellation must be checked on Windows. Include a reader that runs under another account or elevation than the server: the default Windows pipe permissions may refuse the duplex open. Include also a client that leaves before its accept completes, which may surface as an accept error, `Disconnect()` and reuse of the stream, and a pipe name already held by another process. On Linux the last case is not detected: .NET enforces the instance limit only inside one process, and the newer server takes over the name.
- Official benchmark baselines.
- Tag and feed publish.

## Assumptions about S5.1

The plan checks these before the first line of code. If one is false, the design goes back to the owner.

- `Relay` references Prim, and `Directory.Packages.props` holds the pin.
- Prim still offers public `SpscRing<T>` with `TryPublish`, `TryConsume` and `TryConsumeBatch`, plus `IClock`, `SystemClock` and `ManualClock`.
- `Relay.sln` restores and passes its commit gate with Prim as a dependency.
- The shape of `DispatchSink<T>` is unchanged.

## Decided by whom

- **Owner:** approach A; design only until S5.1 closes; live only, with no backlog for an absent client.
- **Shown to the owner with approach A, no objection raised:** rules for a full client and `Next`, handshake, any `T` size.
- **Author's calls, open to correction:** `IsHealthy` true without `Next`; `maxClients` default 4; backoff 500 ms to 5 s; duplex pipe to detect dead clients; one possible stale item; shared version with Relay.
- **Left to the builder:** internal class split, staging buffer size, test helpers.

## As-built deviations

Merged into `develop` on 2026-12-31. Hosted CI at `e37d0bf`: Linux 401 passed and 25 skipped, Windows 435 passed and 17 skipped, 0 failed. Six pipe tests are Linux only, the abandoned-clients and unusable-path cases among them. The items under "Pending outside the cloud session" stay open in the S28 roadmap row.

| ID | Spec ref | Spec said | As built | Cause | Found by | Commit |
|---|---|---|---|---|---|---|
| D1 | § Health | The wrong stop order hands items back "without end" | Since 1.2.1 (S30) a refused item goes to the backend of `Next`; the order now avoids late items and extra drops. Paragraph corrected in place | snapshot-stale | impl, review | `12bde2a` |
| D2 | § Reader thread | `Stop` cancels the pending connect | The reader connects on its own thread in slices of up to 50 ms and checks the stop between them: `ConnectAsync` holds a pool worker for the whole limit. Cost: each slice without a server throws and catches a `TimeoutException`, about 40 per attempt at the default limit | review-finding | review | `e73f3ac`, `762ee5b` |
| D3 | § Reader thread | Connect with `connectTimeoutMs`; `Stop` joins for up to 2 s | On Linux, a connect against a full accept queue can pass both limits. `Stop` still returns; the ring is then not freed. Documented in the XML remarks | env-constraint | review | `e73f3ac` |
| D4 | § Ring lifetime | A batch whose write failed is counted | On Windows a write that is blocked when the client leaves can end as a success (inferred, not observed), and is then not counted. Paragraph extended in place | env-constraint | real-run | `b17d432`, `b506075` |

Outside this leaf, not fixed: the idle loop of the core queue sinks (`idleSpin++` in `src/Relay`) has no upper bound. By reading only, the counter wraps after about 25 days without items at a 1 ms sleep (about a year at the default Windows timer), and the thread then spins until it is positive again.
