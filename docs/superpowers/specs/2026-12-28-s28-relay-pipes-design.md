---
title: "S28 Relay.Pipes: Design"
type: spec
solution: Relay
status: draft
created: 2026-12-28
---

# S28 Relay.Pipes: Design

A new add-on assembly, `Relay.Pipes`, with two public types: `PipeBroadcastSink<T>` sends every item to up to N named-pipe clients, and `ReconnectingPipeReader<T>` reads such a stream and survives server restarts.

Roadmap leaf: S28 in the [Relay roadmap](../../roadmap.md). It implements row S3.1 of the Libs roadmap (Libs framework v1 design, § 5.3.4, in the Libs repository).

## Intent

Wave has two hand-written copies of the server (`BroadcastPublisher`, `BroadcastQuotePublisher`) and two of the reader (`PipeTickSource`, `PipeQuoteSource`). Each copy owns its ring, thread, reconnect loop and drop counter. One typed pair in Relay replaces the shared part; Wave keeps only the mapping from its domain types to the wire struct.

The current server accepts one client per pipe. The new sink accepts several, and a slow client must not affect the others.

## Scope of this leaf

The owner ruled on 2026-12-28: **design only for now**. This spec and its plan are written; no product code is written until Libs S5.1 (Relay adopts Prim) closes. S5.1 may change this design; the points it can touch are listed in [Revisit when S5.1 closes](#revisit-when-s51-closes).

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
- Prim, or any other dependency, reaching the `Relay` package.
- Hosted CI turning red, or the hosted release publishing a package that cannot restore.

## Constraints

| Constraint | Source |
|---|---|
| Dependencies: `Relay` and `Prim` only | Libs design § 5.3.4 and § 5.6; the Prim dependency is owner-approved (O7) |
| Target `net9.0`, C# 13, `Nullable` on, `ImplicitUsings` off | Relay `CLAUDE.md` |
| Tier high-perf, warm | Libs design § 5.3.4 |
| `SpscRingBuffer<T>` is `internal` to Relay | Use Prim's public `SpscRing<T>` |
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
                      └──x  │ slot 2: no client, accepting │            │  TryRead(out T)           │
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
    public int  ConnectedClients { get; }
    public long DroppedRingFull { get; }            // sum over all slots
    public long GetDroppedRingFull(int slot);
    public Exception? LastError { get; }

    public void Start();
    public void Stop(int drainTimeoutMs = 5_000);

    public override bool IsHealthy { get; }         // ConnectedClients > 0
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

1. `DispatchSink<T>.Enqueue` reads `IsHealthy`. With no client it goes straight to `Next`.
2. `Accept` visits each slot. It skips a slot that is not accepting, and calls `TryPublish` on the others. A full ring adds one to that slot's drop counter.
3. `Accept` returns `true` when at least one slot took the item.

| Situation | Result |
|---|---|
| No client | Item goes to `Next`; without `Next` it is dropped and not counted |
| Some clients full, at least one took it | Dropped and counted for the full ones; `Next` does **not** see it |
| All connected clients full | Counted for each one; item goes to `Next` |

Single producer, as in every SPSC sink of Relay.

### Slot thread

One background thread per slot, `BelowNormal`, named `relay-pipe-<pipeName>-<slot>`.

```
create server stream ─> wait for client ─> write handshake ─> empty ring ─> accepting = true
        ^                                                                          │
        │                                                                          v
        └── dispose stream <── accepting = false <── client gone or I/O error <── drain batches
```

- **Stream options:** `PipeDirection.InOut`, byte mode, `PipeOptions.Asynchronous`, `maxNumberOfServerInstances = maxClients`. Asynchronous mode is what makes a blocked accept or write cancellable; disposing the handle under a blocked synchronous call is not a reliable way out.
- **Drain:** `TryConsumeBatch` into a pinned staging buffer of up to 256 items, then one `WriteAsync` of the whole batch with the stop token. The thread takes the result inline when it completed synchronously, and blocks on it otherwise.
- **Idle:** spin, yield, then `Sleep(1)`, the cadence of the core sinks.
- **Dead client while idle:** a write is the only other way to notice a dead client, so on a quiet symbol a dead client would hold its slot for a long time. The slot keeps one 1-byte `ReadAsync` pending per connection. The client never writes, so any completion of that read means the connection is over.
- **Create or accept failure:** record `LastError`, wait 1 s on the stop signal, try again. A slot thread never ends because of an I/O error.

### Ring lifetime

A ring is native memory. Freeing it while the producer can still publish is a use-after-free. So:

- Rings are allocated in the constructor and freed only in `Dispose`, never on a disconnect.
- Items left in the ring after a disconnect are emptied by the slot thread, the only consumer, before the next client is accepted.
- An `Enqueue` call that read `accepting = true` just before the disconnect may publish after that emptying. The next client can then receive **at most one** stale item. This is documented, not prevented: preventing it needs a producer handshake on every item.
- `Dispose` requires that the producer has stopped, as for every Relay sink.
- If a slot thread does not end after cancellation and a second join, its ring is **not** freed. A leak at shutdown is better than a crash.

### Stop

1. `accepting = false` on every slot, so a late `Enqueue` goes to `Next`.
2. Slots with a client drain their ring until it is empty or `drainTimeoutMs` ends. Slots waiting for a client are cancelled at once.
3. At the deadline the stop token cancels every blocked write; then join.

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

Any `unmanaged` `T` is accepted. ADR-4 (multiple of 64 bytes) guards the hot-path rings of the core, and its check runs only in the `SpscQueueSink` and `MpscQueueSink` constructors. Wave's `QuoteSnapshot` has 40 bytes; padding it to 64 would add 60% to every write to save some false sharing on a warm path. The XML docs recommend a multiple of 64 when the rate is high.

### Reader thread

1. Connect with `connectTimeoutMs`, `PipeDirection.InOut`, asynchronous mode.
2. Read the 8-byte handshake, also within `connectTimeoutMs`. This limit is needed: on Linux a client can connect while all slots are taken, and then waits in the socket backlog with no data.
3. Bad magic, version or size: add one to `HandshakeRejects`, close, back off, retry. The server may be upgraded later, so this is not terminal.
4. Read into a staging buffer. Publish all whole records to the ring and keep the partial tail for the next read. On disconnect, discard the partial tail.
5. Ring full: wait for the consumer (back-pressure). Loss therefore happens and is counted in one place, the server slot.

Records already in the reader's ring stay readable after a disconnect and after `Stop`, until `Dispose`.

**Backoff:** every attempt after the first waits, including the one right after a disconnect, so a server that accepts and drops cannot cause a tight loop. The wait starts at `initialBackoffMs`, doubles on each failure, is capped at `maxBackoffMs`, and is reset by a successful handshake. The due time comes from `IClock.NowTicks`; the thread checks it every 10 ms on the stop signal, so `ManualClock` controls it in tests. The connect and handshake limits use real time, because the operating system call does.

### Allocation

- `Enqueue` and `TryRead`: zero bytes.
- I/O threads: a small task object only when an operation does not complete at once. In a throwaway Linux probe, 20,000 writes of 64 B allocated 1,800 bytes in total. This number is indicative, not a baseline.

## Build, packaging and CI

| Topic | Decision | Reason |
|---|---|---|
| Projects | `src/Relay.Pipes/`, `tests/Relay.Pipes.Tests/` | ADR-10: add-on sinks are separate assemblies |
| `Relay.sln` | The two projects are **not** in it | Hosted CI and `release.yml` build and pack the whole solution, and cannot reach the local feed that holds Prim |
| Solution file | None. `dotnet test tests/Relay.Pipes.Tests/Relay.Pipes.Tests.csproj` builds all | A second `.sln` at the root breaks the `dotnet build` of `release.yml`, which names no solution |
| Feed | A `NuGet.config` in `src/Relay.Pipes/`, with source mapping, named by `RestoreConfigFile` in both projects | A root file would point hosted CI to a path that does not exist there |
| Prim pin | `[0.1.0]`, with lock files | Same pin as Metrics, Journal and Reply; Wave would otherwise get a version conflict |
| Version | Own `<Version>`, first `0.1.0` | `Directory.Build.props` stamps 1.2.0 on every project |
| Release | Manual `dotnet pack` and push to the local feed by the owner | Same as the other libraries on the local feed |
| Path tiers | `hot` lists the three existing `src/` projects; `warm` gets `src/Relay.Pipes/` | `hot` wins over `warm` on overlap, so today's `src/` entry would make the add-on hot |
| ADR | New ADR in Relay: the add-on may depend on Prim, the core may not | Required by the Libs design § 5.6 |

## Tests

Real pipes, xUnit, no mocks. Pipe names are unique per test.

| Area | Cases |
|---|---|
| Fan-out | N clients receive the same sequence; client N+1 gets no handshake and connects after a slot is free |
| Isolation | One client that never reads: the other receives everything; drops are counted only for the stalled slot |
| `Next` | No client; one full client among two; all clients full |
| Lifecycle | Dead idle client frees its slot; stop with a blocked write ends within the limit; stop while waiting for a client; dispose without start |
| Stale data | Items left by client 1 do not reach client 2 |
| Handshake | Wrong magic, version and size are rejected, counted and retried |
| Reader | Server restart; reader started before the server; partial record discarded; backoff sequence with `ManualClock`; full ring applies back-pressure |
| Payload | 40-byte and 64-byte structs |
| Allocation | Zero bytes for `Enqueue` with connected clients and for `TryRead` |

Exit "Relay BDN unchanged": the diff of `src/Relay` is empty, and the owner's official run confirms it.

## Pending outside the cloud session

These need the owner's machine or Windows, and are recorded in the S28 roadmap row:

- Windows validation. .NET named pipes on Linux run over Unix sockets, so buffer sizes, the all-slots-busy behaviour and cancellation must be checked on Windows.
- Official benchmark baselines.
- Tag and feed publish.

## Revisit when S5.1 closes

- The Prim pin.
- The rule in Relay's `CLAUDE.md` about zero production dependencies, and with it the scope of the new ADR.
- Whether hosted CI can restore Prim. If it can, the two projects may join `Relay.sln`.

## Decided by whom

- **Owner:** approach A; design only until S5.1 closes.
- **Shown to the owner with approach A, no objection raised:** health and `Next` rules, handshake, any `T` size, Prim pin.
- **Author's calls, open to correction:** `maxClients` default 4; backoff 500 ms to 5 s; duplex pipe to detect dead clients; one possible stale item; no solution file; own version line.
- **Left to the builder:** internal class split, staging buffer size, test helpers.
