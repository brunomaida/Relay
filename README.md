---
title: "Relay"
type: readme
solution: Relay
created: 2026-04-23
---

# Relay

**Composable fallback dispatch sinkline for `unmanaged` structs — .NET 9 / C# 13**

Zero allocation on the hot path. No locks. No LINQ. No `async`. Each item is delivered to the first healthy backend in the chain; on failure, it falls through to the next sink automatically.

- **Automatic fallback chain** — `DispatchSink<T>` delivers to the first healthy backend; on any failure it forwards to `Next` automatically, no producer involvement
- **Zero allocation steady state** — POH buffers allocated once at construction; `Enqueue` costs ~32 cycles, no heap allocation on the hot path
- **No locks, no `async`** — `Volatile` + `Interlocked` only; consumer threads run synchronous loops; `async`/`await` never enters dispatch or consume
- **Shutdown drain** — when a fallback queue sink stops, it offers its backlog to a predecessor that is healthy and still running (`Prev`); whatever it refuses goes to the fallback's own backend
- **Typed + packet hierarchies** — `DispatchSink<T>` for `T : unmanaged` fixed structs; `PacketSink` for variable-length `ReadOnlySpan<byte>` payloads; `SerializeSink<T>` bridges both zero-copy
- **Lock-free SPSC and MPSC rings** — 128-byte padded counters; `HeadCache` eliminates cross-core volatile reads under producer contention
- **Fluent builder** — `RelayBuilder` / `SinkChainBuilder` wire `Next` + `Prev`, broadcast branches (`MultiSink`), conditional gates (`FilterSink`), and fork/audit patterns (`ForkSink`)
- **One production dependency** — `src/Relay` references only `Prim`, which itself references only the BCL; restore needs `GITHUB_PACKAGES_TOKEN` with `read:packages`

---

## Overview

Relay is an infrastructure library for building composable, resilient dispatch sinklines over blittable (`T : unmanaged`) data. The core abstraction is `DispatchSink<T>`: a node that tries to deliver an item to its local backend, and on any failure — including transient I/O errors, connection drops, or capacity limits — forwards the item to the next sink in the chain.
A parallel hierarchy, `PacketSink`, handles variable-length `ReadOnlySpan<byte>` payloads with the same fallback semantics. `SerializeSink<T>` bridges the two trees zero-copy via `MemoryMarshal.AsBytes`.

Pipelines are assembled with a fluent builder (`RelayBuilder` for typed chains, `SinkChainBuilder` for packet chains) and require no external orchestrator. Each sink manages its own health, recovery, and backpressure. The producer calls a single method (`Enqueue`) at whatever rate it needs; the library handles the rest.

**Intended use cases:**

- High-frequency event recording (market data, telemetry, sensor feeds)
- Resilient structured log sinks that survive I/O outages without losing records
- Tiered persistence: fast local storage → remote TCP receiver → RAM buffer → drop
- Fan-out broadcast to multiple independent consumers (file + network simultaneously)
- Conditional routing / filtering before delivery
- HTTP batch delivery to observability backends (Seq, custom CLEF endpoints)

---

## How It Works

```
Producer
   │
   ▼
[Sink 1 — IsHealthy? → Accept(item)]
   │ failure (IsHealthy=false OR Accept=false)
   ▼
[Sink 2 — IsHealthy? → Accept(item)]
   │ failure
   ▼
[Sink N — last resort, e.g. MemorySink]
   │ failure (ring full)
   ▼
 silent drop
```

**`Enqueue` is the only public entry point.** It is always synchronous from the producer's perspective. `SpscQueueSink<T>` subclasses buffer items in a lock-free SPSC ring and drain them on a dedicated consumer thread — the producer never blocks waiting for I/O.

**Start and shutdown:** `Start()` starts one sink, never the chain: start every queue sink you wire, fallbacks included, or its ring fills and nothing reads it. At shutdown, stop the producers first, then stop and dispose the sinks from last to first. Exception: stop a `PipeBroadcastSink<T>` before its `Next`.

**Shutdown drain:** while the pipeline runs, a fallback queue sink writes its items to its own backend, even after the failed sink recovers. During `Stop` it keeps writing; on a flush deadline it offers the items still in its ring to its predecessor, if that one is healthy and running, and goes back to its own backend at the first refusal. Items still in the ring at the `Stop` deadline are lost. `MemorySink` never drains on its own: call `DrainTo`. If the target's ring fills, refused items go back to the memory sink: the typed one loses their order, and either one can drop them when it is full.

Full type hierarchy, ring-buffer internals, builder operators, and recommended topologies: [`docs/TOPOLOGY.md`](docs/TOPOLOGY.md).

---

## Project Structure

| Project | Layer | Description |
|---|---|---|
| `src/Relay` | Library | Core sinkline: typed + packet sinks, builders, ring buffers, native memory |
| `src/Relay.Sinks.Http` | Library | `HttpBatchSink` — HTTP POST with circuit breaker, built on `BatchSink` |
| `src/Relay.Sinks.Observability` | Library | `SeqSink` — CLEF-over-HTTP to Seq, built on `HttpBatchSink` |
| `src/Relay.Pipes` | Library | `PipeBroadcastSink<T>` — named-pipe broadcast to N clients; `ReconnectingPipeReader<T>` — reader that reconnects by itself |
| `tests/Relay.Tests` | Tests | xUnit tests per concern (chain, SPSC, MPSC, multi-broadcast, shutdown drain, HTTP batch) |
| `benchmarks/Relay.Benchmarks` | Benchmarks | BenchmarkDotNet micro-benchmarks; run with `--inProcess` |

**Source layout inside `src/Relay`:**

| File / Folder | Role |
|---|---|
| `DispatchSink<T>` | Abstract typed base — `Enqueue` hot path, `IsHealthy` / `Accept` contract |
| `SpscQueueSink<T>` | Abstract SPSC async base — ring + consumer thread + shutdown drain |
| `MpscQueueSink<T>` | Abstract MPSC async base — multi-producer ring + consumer thread |
| `MultiSink<T>` / `Multi2Sink<T,TC1,TC2>` | Broadcast to N typed children |
| `ForkSink<T>` | Propagate-after-accept: primary + continuation to `Next` |
| `FilterSink<T>` | Conditional gate — silently consumes non-matching items |
| `NullSink<T>` | No-op terminal typed sink |
| `SerializeSink<T>` | Bridge: typed `T` → `PacketSink` via `MemoryMarshal.AsBytes` |
| `PacketSink` | Abstract byte-payload base — same fallback semantics as typed tree |
| `SpscQueueSink` | Abstract non-generic SPSC base for byte payloads |
| `MpscQueueSink` | Abstract non-generic MPSC base for byte payloads |
| `ForkSink` / `MultiSink` / `Multi2PacketSink<TC1,TC2>` / `FilterSink` / `NullSink` | Packet-hierarchy counterparts; `Multi2PacketSink` is the CRTP 2-child variant |
| `BatchSink` | POH scratch accumulator; flushes on fill or interval; `OnFlush` hook |
| `Sinks/FileStreamSink<T>` | Binary append to `FileStream`, POH buffer, backoff recovery |
| `Sinks/TcpSink<T>` | TCP send, POH buffer, reconnect with exponential backoff |
| `Sinks/MmfSink<T>` | Memory-mapped file write, capacity-only failure mode |
| `Sinks/MemorySink<T>` | Native memory ring, last-resort typed sink, `DrainTo` on recovery |
| `Sinks/FileSink` | Byte append to `FileStream`, optional file header, backoff recovery |
| `Sinks/RotatingFileSink` | Like `FileSink` with size + date rotation and file-count cleanup |
| `Sinks/NamedPipeSink` | Length-prefixed named-pipe client (Input2Log compatible) |
| `Sinks/UdpSink` | UDP datagrams, one datagram per enqueued payload |
| `Sinks/UnixSocketSink` | Unix domain socket client, 4-byte BE length prefix (linux/macos only) |
| `Sinks/TcpSink` | Length-framed TCP (packet hierarchy) |
| `Sinks/MemorySink` | Native memory linear buffer, last-resort packet sink |
| `Sinks/SharedMemorySpscSink` | Synchronous MMF ring (Log2 wire protocol), Windows-only, single producer; `SharedMemorySink` is its `[Obsolete]` compat alias |
| `PacketCallback<TState>` | Zero-alloc delegate for `ReadOnlySpan<byte>` callbacks (TState avoids closure capture) |
| `PacketReceiver` | Abstract receiver base — passive, driven by caller's `Poll()` loop; optional `Next` forward-chain |
| `Receivers/UdpReceiver<TState>` | Non-blocking UDP receive (`Socket.Poll(0, SelectRead)` + `stackalloc 1432B`) — hot path |
| `Receivers/TcpReceiver<TState>` | TCP frame receive — non-blocking at frame boundaries; management-plane (mid-frame may block on segmentation) |
| `Receivers/NamedPipeReceiver<TState>` | Synchronous named-pipe receive — management-plane |
| `Receivers/SharedMemorySpscReceiver<TState>` | Windows-only SPSC MMF ring consumer (Log2 wire protocol) — hot path |
| `Prim.Buffers.SpscRing<T>` | Lock-free SPSC ring with 128-byte padded head/tail |
| `Prim.Buffers.MpscRing<T>` | Lock-free MPSC ring (Log2 FIX #18 layout) |
| `Buffers/SpscByteRingBuffer` | Length-prefixed SPSC byte ring |
| `Buffers/MpscByteRingBuffer` | Length-prefixed MPSC byte ring with publish-bit header |
| `Builder/RelayBuilder` + `SinkChain<T,THead>` | Fluent typed chain assembly |
| `Builder/SinkChainBuilder` + `SinkChain<THead>` | Fluent packet chain assembly |
| `Builder/RelayBuilder.From*` | Factories: `From` (UDP), `FromTcp`, `FromSharedMemory`, `FromNamedPipe` |
| `Memory/RelayMemory` | `PreFault` + `VirtualLock` on ring buffer pages |
| `Prim.Buffers.NativeBuffer` | Aligned, zeroed native allocation; tracks outstanding bytes |
| `Memory/LazyNativeBuffer` | Internal allocation, not resident until written, for `MemorySink<T>`; Relay's only `NativeMemory.*` call site (ADR-7, ADR-11) |
| `Prim.Time.HfClock` | `Stopwatch.GetTimestamp()` wrapper — never `DateTime.UtcNow` |
| `Internal/SinkConstraints` | DEBUG assertion: `T` must be cache-line-aligned |

---

## Getting Started

**Prerequisites:** .NET 9 SDK.

```bash
git clone https://github.com/brunomaida/Relay.git
cd Relay
dotnet build
dotnet test tests/Relay.Tests
```

**Struct requirements (typed tree):** `T` must be `unmanaged` and a positive multiple of 64 bytes (64, 128, 192, 256, …). In DEBUG builds, `SinkConstraints.AssertCacheLineAligned<T>()` enforces this at construction time. Exception: `Relay.Pipes` takes any `unmanaged` size (ADR-13).

```csharp
[StructLayout(LayoutKind.Explicit, Size = 64)]
public unsafe struct LogEntry
{
    [FieldOffset(0)]  public long  TimestampTicks;
    [FieldOffset(8)]  public int   Level;
    [FieldOffset(12)] public int   Code;
    [FieldOffset(16)] public fixed char Message[24]; // 24 chars = 48 bytes
}
```

---

## Use Cases & Examples

### 1 — Structured Log Sink (File with memory fallback)

Binary log records written to a local file. If the file system fails, records accumulate in native memory until you move them back with `DrainTo`. Records still in memory when it is disposed are lost. `DrainTo` uses `Enqueue`, so when the backlog is larger than the free space of the file sink's ring, refused records return to the memory sink and lose their order; if the file sink's consumer has crashed (`IsConsuming` is false), skip `DrainTo`, because it would not return.

```csharp
using System.Diagnostics;
using Relay;
using Relay.Builder;
using Relay.Sinks;

var memory = new MemorySink<LogEntry>();  // last-resort ring while file is down

var head = RelayBuilder
    .Start<LogEntry, FileStreamSink<LogEntry>>(
        new FileStreamSink<LogEntry>("/var/log/app.bin"))
    .To(memory)
    .Build();

head.Start();                             // spawns consumer thread

var entry = new LogEntry
{
    TimestampTicks = Stopwatch.GetTimestamp(),
    Level          = 2,
    Code           = 1001,
};
head.Enqueue(in entry);                   // ~32 cycles, zero alloc

// Shutdown, on the producer thread after its last Enqueue
if (head.IsConsuming) memory.DrainTo(head); // stops while the file is still down
head.Stop(drainTimeoutMs: 5_000);
head.Dispose();
memory.Dispose();
```

---

### 2 — Tiered Persistence (File → MMF → Memory)

Three-tier fallback: fast append log, then a fixed-size memory-mapped snapshot, then native memory ring as the ultimate sink.

```csharp
var mmf = new MmfSink<MarketTick>("/data/ticks.mmf", maxBytes: 512 * 1024 * 1024);

var head = RelayBuilder
    .Start<MarketTick, FileStreamSink<MarketTick>>(
        new FileStreamSink<MarketTick>("/data/ticks.bin"))
    .To(mmf)
    .To(new MemorySink<MarketTick>())
    .Build();

head.Start();
mmf.Start();                              // each queue sink needs its own Start
head.Enqueue(in tick);
```

`MmfSink` never throws `IOException` — its failure mode is capacity exhaustion, at which point items fall to the memory ring.

---

### 3 — Remote TCP Dispatcher (Primary → Backup → Memory)

Items delivered to a primary TCP receiver first. On disconnect, the SPSC ring absorbs the burst while reconnection retries with exponential backoff (1 s → 30 s). After recovery, new items go to the primary again; the backup sends the items it already holds.

```csharp
var backup = new TcpSink<TradeEvent>("backup-engine.internal", port: 9090);

var head = RelayBuilder
    .Start<TradeEvent, TcpSink<TradeEvent>>(
        new TcpSink<TradeEvent>("risk-engine.internal", port: 9090))
    .To(backup)
    .To(new MemorySink<TradeEvent>())
    .Build();

head.Start();
backup.Start();
head.Enqueue(in tradeEvent);
```

Each `TcpSink<T>` runs its own consumer thread. The producer is never blocked by a reconnect attempt.

---

### 4 — Multi Broadcast (File + TCP simultaneously)

Every item is delivered to **all children**, regardless of individual child health. `MultiSink` is broadcast, not redundancy — a child that is unhealthy silently misses items.

```csharp
var file = new FileStreamSink<SensorReading>("/data/sensors.bin");
var tcp  = new TcpSink<SensorReading>("dashboard.local", 9200);

var head = RelayBuilder
    .Start<SensorReading, MultiSink<SensorReading>>(
        new MultiSink<SensorReading>(file, tcp))
    .To(new MemorySink<SensorReading>())   // fallback when ALL children are unhealthy
    .Build();

file.Start();                             // MultiSink has no thread: start its children
tcp.Start();
head.Enqueue(in reading);
```

**Performance-critical variant:** when both children are `sealed` types, prefer `Multi2Sink<T,TC1,TC2>` — the JIT devirtualizes both `Enqueue` calls, saving ~6 cycles.

```csharp
var multi = new Multi2Sink<SensorReading, FileStreamSink<SensorReading>, TcpSink<SensorReading>>(
    new FileStreamSink<SensorReading>("/data/sensors.bin"),
    new TcpSink<SensorReading>("dashboard.local", 9200));
```

---

### 5 — Conditional Routing / Filtering

Only route items matching a predicate. Items that do not match are silently consumed — they do **not** propagate to `Next`. This is intentional: a filtered item is not an error.

```csharp
// Only persist ERROR-level entries to the slow file sink
var errorSink = new FileStreamSink<LogEntry>("/var/log/errors.bin");

var head = RelayBuilder
    .Start<LogEntry, FilterSink<LogEntry>>(
        new FilterSink<LogEntry>(e => e.Level >= 3, errorSink))
    .Build();

errorSink.Start();
head.Enqueue(in entry);   // INFO entries are discarded; ERROR entries go to file
```

---

### 6 — Custom Backend (extend `SpscQueueSink<T>`)

Implement your own backend — a database writer, a message queue producer, a WebSocket dispatcher — by subclassing `SpscQueueSink<T>` and overriding four methods.

```csharp
using Relay;
using Relay.Sinks;

public sealed class CustomSink<T> : SpscQueueSink<T> where T : unmanaged
{
    public CustomSink()
        : base(ringCapacity: 8_192, flushIntervalMs: 100, pipeName: "custom") { }

    protected override unsafe void WriteToBackend(in T item) { /* write item */ }
    protected override void FlushBackend()                   { /* flush */      }
    protected override void TryRecoverBackend()              { _healthy = true; }
    protected override void DisposeBackend()                 { /* cleanup */    }
}
```

Wire it into a chain like any other sink:

```csharp
var fallback = new FileStreamSink<MetricSample>("/data/metrics-fallback.bin");

var head = RelayBuilder
    .Start<MetricSample, CustomSink<MetricSample>>(new CustomSink<MetricSample>())
    .To(fallback)
    .Build();

head.Start();
fallback.Start();
```

---

### 7 — NullSink Terminal

Use `NullSink<T>` as a guaranteed-healthy terminal to prevent silent drops in chains where you want explicit no-op behaviour rather than a missing `Next`.

```csharp
var head = RelayBuilder
    .Start<TradeEvent, FileStreamSink<TradeEvent>>(
        new FileStreamSink<TradeEvent>("/data/trades.bin"))
    .To(NullSink<TradeEvent>.Instance)    // singleton, zero allocation
    .Build();
```

---

### 8 — HTTP Observability Sink (Seq via CLEF)

Byte payloads (CLEF-encoded JSON lines, produced externally) batched and POSTed to a Seq server. The circuit breaker prevents cascade failures on Seq outage.

```csharp
using Relay.Builder;
using Relay.Sinks;
using Relay.Sinks.Observability.Seq;

var http = new HttpClient();
var seq  = new SeqSink(http, serverUrl: "http://seq:5341", apiKey: "my-key");

var chain = SinkChainBuilder
    .StartSpsc(seq)
    .To(new MemorySink())              // buffer during breaker-open window
    .Head;

seq.Start();
seq.Enqueue(clefLine);                 // ReadOnlySpan<byte>, zero alloc publish
```

---

### 9 — Named-Pipe Broadcast with a Reconnecting Reader

One producer sends each record to every connected client. A slow or dead client costs only its own slot. Delivery is live only: a client receives what is published while it is connected.

```csharp
using Relay.Builder;
using Relay.Pipes;

// Server process
var ticks = new PipeBroadcastSink<Tick>("ticks", ringCapacity: 4_096, maxClients: 4);
var head  = RelayBuilder.Start<Tick, PipeBroadcastSink<Tick>>(ticks)
    .To(fallback)                      // items that no client took
    .Build();

ticks.Start();
fallback.Start();                      // each queue sink needs its own Start
head.Enqueue(in tick);                 // never waits for a client

// Stop order: the producer, then the pipe sink, then its Next
ticks.Stop();
fallback.Dispose();
ticks.Dispose();

// Client process
using var reader = new ReconnectingPipeReader<Tick>("ticks", ringCapacity: 4_096);
reader.Start();
while (running)
{
    if (reader.TryRead(out Tick t)) Handle(in t);
    else Thread.Sleep(1);
}
```

---

## Pipeline Topologies

The `Enqueue` / `Poll` hot paths short-circuit on health and fall through to `Next`
automatically — no producer involvement required.

---

### Simple

#### 1. Single sink

```
  Producer
     │
     ▼
  ┌──────────────────┐
  │  FileStreamSink  │
  └──────────────────┘
    (no Next — silent drop on failure)
```

```csharp
var head = RelayBuilder
    .StartSpsc<Tick, FileStreamSink<Tick>>(fileSink)
    .Build();
```

---

#### 2. Serial fallback — depth 2

Items delivered to the first healthy sink. On failure, fall through to the next.

```
  Producer
     │
     ▼
  ┌──────────────────┐  fail   ┌─────────────┐
  │  FileStreamSink  │────────▶│   TcpSink   │──▶ (drop)
  └──────────────────┘         └─────────────┘
```

```csharp
var head = RelayBuilder
    .StartSpsc<Tick, FileStreamSink<Tick>>(fileSink)
    .To(tcpSink)
    .Build();
```

---

#### 3. Serial fallback — depth 3

Classic tiered persistence: fast local file → remote TCP → native memory ring.

```
  Producer
     │
     ▼
  ┌──────────────────┐  fail   ┌─────────────┐  fail   ┌──────────────┐
  │  FileStreamSink  │────────▶│   TcpSink   │────────▶│  MemorySink  │
  └──────────────────┘         └─────────────┘         └──────────────┘
```

```csharp
var head = RelayBuilder
    .StartSpsc<Tick, FileStreamSink<Tick>>(fileSink)
    .To(tcpSink)
    .To(memorySink)
    .Build();
```

---

### Intermediate

#### 4. Broadcast — `MultiSink`

Every item goes to **all** children regardless of individual health. `Next` is reached
only when all children are unhealthy simultaneously.

```
  Producer
     │
     ▼
  ┌─────────────┐────▶ ┌──────────────────┐
  │  MultiSink  │      │  FileStreamSink  │
  └─────────────┘      └──────────────────┘
        │
        └────▶ ┌─────────────┐
               │   TcpSink   │
               └─────────────┘
  (all unhealthy → Next or drop)
```

```csharp
var head = RelayBuilder
    .Start<Tick, MultiSink<Tick>>(
        new MultiSink<Tick>(fileSink, tcpSink))
    .Build();
```

---

#### 5. Broadcast — `Multi2Sink` (CRTP, 2 sealed children)

Same semantics as `MultiSink` but the JIT devirtualizes both `Enqueue` calls when `TC1`
and `TC2` are sealed types, saving ~6 cycles per dispatch.

```
  Producer
     │
     ▼
  ┌──────────────────────┐────▶ ┌──────────────────┐  (sealed TC1)
  │  Multi2Sink<T,F,C>   │      │  FileStreamSink  │
  └──────────────────────┘      └──────────────────┘
        │
        └────▶ ┌─────────────┐  (sealed TC2)
               │   TcpSink   │
               └─────────────┘
  JIT devirtualizes both calls — ~6c saved vs array MultiSink
```

```csharp
var multi = new Multi2Sink<Tick, FileStreamSink<Tick>, TcpSink<Tick>>(
    fileSink, tcpSink);

var head = RelayBuilder
    .Start<Tick, Multi2Sink<Tick, FileStreamSink<Tick>, TcpSink<Tick>>>(multi)
    .Build();
```

---

#### 6. Fork / audit — `ForkSink`

Every item reaches the audit sink (via `Accept`) **and** propagates to `Next`
(`PropagateAfterAccept = true`). Both deliveries are synchronous on the producer thread.

```
  Producer
     │
     ▼
  ┌─────────────┐────▶ ┌──────────────────┐
  │  ForkSink   │      │   MemorySink     │  (audit — receives every item)
  └─────────────┘      └──────────────────┘
        │
        │ PropagateAfterAccept = true
        ▼
  ┌──────────────────┐
  │  FileStreamSink  │  (main delivery chain)
  └──────────────────┘
```

```csharp
var head = RelayBuilder
    .Start<Tick, ForkSink<Tick>>(new ForkSink<Tick>(memorySink))
    .To(fileSink)
    .Build();
```

---

#### 7. Conditional gate — `FilterSink`

Items that fail the predicate are **silently consumed** — they do not propagate to `Next`.
This is intentional: a filtered item is not an error.

```
  Producer
     │
     ▼
  ┌──────────────────────┐  pred true   ┌──────────────────┐
  │     FilterSink       │─────────────▶│  FileStreamSink  │
  │   (price > 0)        │              └──────────────────┘
  └──────────────────────┘
        │
        pred false
        │
      (silent drop — does not reach Next)
```

```csharp
var head = RelayBuilder
    .Start<Tick, FilterSink<Tick>>(
        new FilterSink<Tick>(t => t.Price > 0, fileSink))
    .Build();
```

---

### Complex

#### 8. Selective fallback — `FilterSink` as conditional fallback

All items go to `FileStreamSink`. On failure, only high-priority items fall through to
`TcpSink`; the rest are silently discarded. Use `.When().To()` on the builder.

```
  Producer
     │
     ▼
  ┌──────────────────┐
  │  FileStreamSink  │──(healthy)──▶ (deliver)
  └──────────────────┘
        │ fail
        ▼
  ┌───────────────────────┐  pred true   ┌─────────────┐
  │      FilterSink       │─────────────▶│   TcpSink   │
  │  (priority == High)   │              └─────────────┘
  └───────────────────────┘
        │
        pred false ──▶ (drop — low priority discarded on file failure)
```

```csharp
var head = RelayBuilder
    .StartSpsc<Tick, FileStreamSink<Tick>>(fileSink)
    .When(t => t.Priority == Priority.High)
    .To(tcpSink)
    .Build();
```

---

#### 9. Broadcast with per-branch fallback

Each broadcast branch is an independent fallback chain. Build each branch first, then
pass the branch heads as children to `MultiSink`.

```
  Producer
     │
     ▼
  ┌─────────────┐────▶ ┌──────────────────┐  fail   ┌──────────────┐
  │  MultiSink  │      │  FileStreamSink  │────────▶│  MemorySink  │
  └─────────────┘      └──────────────────┘         └──────────────┘
        │
        └────▶ ┌─────────────┐  fail   ┌──────────────┐
               │   TcpSink   │────────▶│  MemorySink  │
               └─────────────┘         └──────────────┘
```

```csharp
var fileBranch = RelayBuilder
    .StartSpsc<Tick, FileStreamSink<Tick>>(fileSink)
    .To(new MemorySink<Tick>())
    .Build();

var tcpBranch = RelayBuilder
    .StartSpsc<Tick, TcpSink<Tick>>(tcpSink)
    .To(new MemorySink<Tick>())
    .Build();

var head = RelayBuilder
    .Start<Tick, MultiSink<Tick>>(new MultiSink<Tick>(fileBranch, tcpBranch))
    .Build();
```

---

#### 10. Audit + broadcast — `ForkSink` + `MultiSink`

Every item is recorded in the audit ring, then broadcast to both file and TCP. The fork
is the head; its `Next` is the `MultiSink`.

```
  Producer
     │
     ▼
  ┌─────────────┐────▶ ┌──────────────────┐
  │  ForkSink   │      │   MemorySink     │  (audit ring — every item)
  └─────────────┘      └──────────────────┘
        │
        │ propagates
        ▼
  ┌─────────────┐────▶ ┌──────────────────┐
  │  MultiSink  │      │  FileStreamSink  │
  └─────────────┘      └──────────────────┘
        │
        └────▶ ┌─────────────┐
               │   TcpSink   │
               └─────────────┘
```

```csharp
var multi = new MultiSink<Tick>(fileSink, tcpSink);

var head = RelayBuilder
    .Start<Tick, ForkSink<Tick>>(new ForkSink<Tick>(auditSink))
    .To(multi)
    .Build();
```

---

#### 11. Full production sinkline

Gate → audit → broadcast with per-branch fallback. Build inside-out: branches first,
then multi, then fork, then filter.

```
  Producer
     │
     ▼
  ┌──────────────────────┐
  │     FilterSink       │──(false)──▶ (drop)
  │   (price > 0)        │
  └──────────────────────┘
        │ true
        ▼
  ┌─────────────┐────▶ ┌──────────────────┐
  │  ForkSink   │      │   MemorySink     │  (audit ring)
  └─────────────┘      └──────────────────┘
        │ propagates
        ▼
  ┌─────────────┐────▶ ┌──────────────────┐  fail   ┌──────────────┐
  │  MultiSink  │      │  FileStreamSink  │────────▶│  MemorySink  │
  └─────────────┘      └──────────────────┘         └──────────────┘
        │
        └────▶ ┌─────────────┐  fail   ┌──────────────┐
               │   TcpSink   │────────▶│  MemorySink  │
               └─────────────┘         └──────────────┘
```

```csharp
// Build inner chains first (inside-out)
var fileBranch = RelayBuilder
    .StartSpsc<Tick, FileStreamSink<Tick>>(fileSink)
    .To(new MemorySink<Tick>()).Build();

var tcpBranch = RelayBuilder
    .StartSpsc<Tick, TcpSink<Tick>>(tcpSink)
    .To(new MemorySink<Tick>()).Build();

var multi = new MultiSink<Tick>(fileBranch, tcpBranch);
var fork  = new ForkSink<Tick>(auditSink);

var forkChain = RelayBuilder
    .Start<Tick, ForkSink<Tick>>(fork)
    .To(multi)
    .Build();

var head = new FilterSink<Tick>(t => t.Price > 0, forkChain);
```

---

### Input Layer — Receivers

`PacketReceiver` subclasses are **passive** — the caller's coordination loop drives them
by calling `Poll()`. Each `Poll()` attempts a non-blocking receive; if a frame arrives,
it invokes `callback(state, frame)` (caller inline processing) and optionally forwards
the frame to `Next` (a `PacketSink` chain).

#### 12. Receive and process inline (callback only)

The simplest pattern: frame consumed entirely in the callback. No sink forward.

```
  [UDP :9090]
       │
       ▼
  ┌──────────────────────┐
  │  UdpReceiver<TState> │  stackalloc 1 432 B — MTU-safe, zero GC
  └──────────────────────┘
       │  Poll()
       ▼
  callback(state, frame)    ← caller processes inline
  (Next == null — frame not forwarded)
```

```csharp
var recv = RelayBuilder.From(
    local:    new IPEndPoint(IPAddress.Any, 9090),
    state:    engine,
    callback: static (eng, frame) => eng.HandlePacket(frame));

// Coordination loop (single thread — no lock needed)
while (running) recv.Poll();
```

---

#### 13. Receive, process, and persist

Callback for inline processing plus `Next` forward to a `PacketSink` fallback chain for
durable storage. Both paths execute synchronously per `Poll()` call.

```
  [UDP :9090]
       │
       ▼
  ┌──────────────────────┐
  │  UdpReceiver<TState> │  Next = head of sink chain
  └──────────────────────┘
       │  Poll()
       ├──▶ callback(state, frame)   ← caller inline processing
       │
       └──▶ Next.Enqueue(frame)
                  │
                  ▼
            ┌──────────────────┐  fail   ┌──────────────┐
            │   FileSink       │────────▶│  MemorySink  │
            └──────────────────┘         └──────────────┘
```

```csharp
var sinkChain = SinkChainBuilder
    .StartSpsc(new FileSink("/data/frames.bin"))
    .To(new MemorySink())
    .Head;

sinkChain.Start();

var recv = RelayBuilder.From(
    local:    new IPEndPoint(IPAddress.Any, 9090),
    state:    engine,
    callback: static (eng, frame) => eng.HandlePacket(frame),
    next:     sinkChain);

while (running) recv.Poll();
```

---

#### 14. Multi-protocol input → shared sink chain

Two receivers (different transports) both forward to the same sink chain. Safe when both
are polled from the same coordination thread (single producer to the sink).
Use `MpscQueueSink` as the head if receivers run on separate threads.

```
  [UDP :9090]              [SharedMemory "feed"]
       │                           │
       ▼                           ▼
  ┌────────────────┐    ┌───────────────────────────┐
  │  UdpReceiver   │    │  SharedMemorySpscReceiver  │
  └────────────────┘    └───────────────────────────┘
       │                           │
       │  Next = sinkChain         │  Next = sinkChain (same instance)
       └───────────────────────────┘
                    │
                    ▼ Next.Enqueue(frame)
              ┌─────────────────────┐  fail   ┌──────────────┐
              │  RotatingFileSink   │────────▶│  MemorySink  │
              └─────────────────────┘         └──────────────┘
```

```csharp
var sinkChain = SinkChainBuilder
    .StartSpsc(new RotatingFileSink("/data/frames", maxBytes: 256 * 1024 * 1024))
    .To(new MemorySink())
    .Head;

sinkChain.Start();

var udpRecv = RelayBuilder.From(
    new IPEndPoint(IPAddress.Any, 9090), engine,
    static (eng, frame) => eng.HandleUdp(frame),
    next: sinkChain);

var shmRecv = RelayBuilder.FromSharedMemory(
    "feed", engine,
    static (eng, frame) => eng.HandleShm(frame),
    next: sinkChain);

// Single coordination thread — both receivers share the SPSC sink safely
while (running) { udpRecv.Poll(); shmRecv.Poll(); }
```

---

## Key Concepts

| Concept | Detail |
|---|---|
| **`T : unmanaged`** | Every typed pipeline is bound to a blittable struct. No boxing, no GC pressure. |
| **`IsHealthy` gate** | Checked on every `Enqueue` call (~7 c when healthy). If false, `Accept` is skipped and `Next` is called directly. `_healthy` is written only by the consumer thread. |
| **`PropagateAfterAccept`** | `protected readonly bool` field (default `false`). When `true`, `Enqueue` continues to `Next` after a successful local `Accept` — fork/audit pattern. `ForkSink<T>` sets it to `true`; all others leave it `false`. |
| **SPSC ring** | Lock-free single-producer / single-consumer ring. Head and tail are 128-byte padded (`PaddedLong`) to prevent false sharing. `TryPublish` costs ~25 c. |
| **MPSC ring** | Lock-free multi-producer ring (Log2 FIX #18). Three isolated `PaddedLong` counters (`_claimedTail`, `_headCache`, `_head`) eliminate false sharing under producer contention. |
| **Consumer thread** | Each `SpscQueueSink<T>` / `SpscQueueSink` subclass spawns one background thread (`relay-<name>`). The thread spins → yields → sleeps on idle and flushes on a configurable interval. |
| **Shutdown drain** | On a flush deadline during `Stop`, the fallback sink offers the items left in its ring to `Prev` via `TryDrainToPrev` until `Prev` refuses one, then goes back to its own backend. Items left at the `Stop` deadline are lost. It never runs before `Stop`. |
| **BatchSink** | POH-pinned scratch buffer that accumulates byte payloads from the SPSC ring and calls `OnFlush` when full or on the flush interval. Base for `HttpBatchSink`. |
| **Circuit breaker** | `HttpBatchSink` opens the breaker after `cbFailures` consecutive HTTP failures, dropping batches for `cbOpenDurationMs` before probing again. |
| **POH buffer** | `GC.AllocateArray<byte>(size, pinned: true)` — allocated once, never moved by the GC, safe for native I/O. |
| **`HfClock`** | All timestamps use `Stopwatch.GetTimestamp()`. `DateTime.UtcNow` is never used on any hot path. |
| **Cache-line alignment** | `sizeof(T)` must be a positive multiple of 64B so adjacent ring slots never share a cache line. Enforced in DEBUG by `SinkConstraints.AssertCacheLineAligned<T>()`. Exception: `Relay.Pipes` takes any `unmanaged` size (ADR-13). |
| **One production dependency** | `src/Relay` references only `Prim` (pinned exactly, ADR-11). `Relay.Sinks.Http` / `Relay.Sinks.Observability` add only inbox `System.Net.Http`; `Relay.Pipes` adds only inbox `System.IO.Pipes`. Tests use xUnit 2.9.2 and FluentAssertions 6.12.1. |

---

## Architecture

Two parallel, type-safe hierarchies share the same fallback semantics: `DispatchSink<T>` for fixed-layout `T : unmanaged` payloads, and `PacketSink` for variable-length `ReadOnlySpan<byte>` payloads. `SerializeSink<T>` bridges the two zero-copy. Concrete pipes (`FileStreamSink<T>`, `TcpSink<T>`, `MmfSink<T>`, `MemorySink<T>` and their `PacketSink` counterparts) plug into either tree; `RelayBuilder` / `SinkChainBuilder` wire them into a chain.

<!-- Source: docs/TOPOLOGY.md, section "# Relay Library — Topology" (fenced block at line 10, "TYPE HIERARCHY") -->

```
================================================================================
                         TYPE HIERARCHY
================================================================================

  DispatchSink<T>  (abstract, T : unmanaged)
       │
       │  Next: DispatchSink<T>?      ← set by SinkChain.To()
       │  IsHealthy: bool             ← abstract; consumer thread writes, producer reads
       │  PropagateAfterAccept: bool  ← protected readonly field (ctor param, default false)
       │  Enqueue(in T)               ← sealed hot path: (IsHealthy && Accept) then Next or return
       │  Accept(in T): bool          ← abstract; returns false to trigger fallback
       │  Flush() / Dispose()         ← abstract lifecycle
       │
       ├── SpscQueueSink<T>  (abstract)
       │       │  _ring: SpscRing<T>             ← SPSC lock-free, native memory (Prim)
       │       │  _healthy: volatile bool        ← consumer thread only
       │       │  Prev: DispatchSink<T>?         ← set by SinkChain.To() on fallback nodes
       │       │  IsHealthy => _healthy && !_ring.IsFull
       │       │  Accept   => _ring.TryPublish(item)
       │       │  Start() / Stop(ms)             ← spawns / joins consumer thread
       │       │  IsConsuming / ConsumerException
       │       │
       │       ├── FileStreamSink<T>  (sealed)  ← FileStream + POH write buffer
       │       ├── TcpSink<T>         (sealed)  ← TcpClient + POH send buffer
       │       └── MmfSink<T>         (sealed)  ← MemoryMappedViewAccessor
       │
       ├── MpscQueueSink<T>  (abstract)
       │       │  _ring: MpscRing<T>             ← MPSC lock-free (Log2 FIX #18 layout, Prim)
       │       │  Prev: DispatchSink<T>?
       │       │  (same lifecycle API as SpscQueueSink<T>)
       │
       ├── MultiSink<T>      (sealed)  ← broadcast to DispatchSink<T>[] children
       ├── Multi2Sink<T, TC1, TC2>  (sealed)  ← CRTP 2-child, JIT devirtualizes
       ├── ForkSink<T>       (sealed)  ← primary + Next propagation (propagate-after-accept)
       ├── FilterSink<T>     (sealed)  ← conditional gate + downstream sink
       ├── NullSink<T>       (sealed)  ← singleton no-op sink
       └── SerializeSink<T>  (sealed)  ← bridge: typed T → PacketSink (MemoryMarshal.AsBytes)

  MemorySink<T>  (unsealed)  ← direct subclass of DispatchSink<T>
       │  _buffer: T* (NativeMemory.AllocZeroed)
       │  _head / _tail: long  ← single-threaded, not SPSC ring
       │  IsHealthy => _tail - _head < _capacity
       │  Accept   => native pointer write
       │  DrainTo(DispatchSink<T>) ← called externally on recovery

  ─────────────────────────────────────────────────────────────────────────────
  PacketSink  (abstract, byte payloads)
       │
       │  Next: PacketSink?
       │  IsHealthy: bool
       │  Enqueue(ReadOnlySpan<byte>)  ← hot path: IsHealthy && Accept || Next?.Enqueue
       │  Accept(ReadOnlySpan<byte>): bool
       │  Flush() / Dispose()
       │
       ├── SpscQueueSink  (abstract, non-generic)
       │       │  _ring: SpscByteRingBuffer      ← lock-free length-prefixed SPSC ring
       │       │  _healthy: volatile bool
       │       │  Prev: PacketSink?              ← drain-to-prev at shutdown
       │       │
       │       ├── FileSink          (sealed)  ← byte append to FileStream, POH buffer
       │       ├── RotatingFileSink  (sealed)  ← size + date rotation, max-file cleanup
       │       ├── NamedPipeSink     (sealed)  ← length-prefixed named-pipe client
       │       ├── UdpSink           (sealed)  ← UDP datagrams
       │       ├── TcpSink           (sealed)  ← length-framed TCP, POH send buffer
       │       ├── UnixSocketSink    (sealed)  ← Unix domain socket client, 4-byte BE length prefix (linux/macos)
       │       └── BatchSink  (abstract)
       │               │  _scratch: byte[] POH  ← accumulates payloads per batch
       │               │  OversizedDropCount    ← observable counter
       │               │  OnFlush(ReadOnlySpan<byte>)  ← abstract; receives full batch
       │               │
       │               └── HttpBatchSink  (abstract)
       │                       │  circuit breaker (cbFailures + cbOpenDurationMs)
       │                       │  HttpFailureCount / BreakerOpenCount / DroppedBatchCount
       │                       │
       │                       └── SeqSink  (sealed)  ← CLEF/HTTP → Seq /api/events/raw
       │
       ├── MpscQueueSink  (abstract, non-generic)
       │       │  _ring: MpscByteRingBuffer
       │       │  (same lifecycle API as SpscQueueSink)
       │
       ├── ForkSink    (sealed, non-generic)  ← primary + Next propagation
       ├── MultiSink   (sealed, non-generic)  ← broadcast to PacketSink[] children
       ├── Multi2PacketSink<TC1, TC2>  (sealed)  ← CRTP 2-child broadcast, JIT devirtualizes
       ├── FilterSink  (sealed, non-generic)  ← conditional gate
       └── NullSink    (singleton)            ← NullSink.Instance

  MemorySink  (unsealed, non-generic)  ← direct subclass of PacketSink
       │  Native memory fill-once buffer, linear layout with 4-byte BE headers
       │  DrainTo(PacketSink) ← called externally on recovery

  SharedMemorySpscSink  (unsealed, Windows-only)  ← synchronous PacketSink, Log2 MMF wire protocol
       │  Named MemoryMappedFile ring (128-byte header + data area)
       │  No consumer thread — writes synchronously on producer thread
       │  SharedMemorySink (sealed, [Obsolete]) = compat shim deriving from it (Sinks/_Compat)

  ─────────────────────────────────────────────────────────────────────────────
  PacketCallback<TState>  (delegate, namespace Relay)
       delegate void PacketCallback<TState>(TState state, ReadOnlySpan<byte> frame)
       Zero-alloc span callback. Sidesteps the C# restriction on Action<ReadOnlySpan<byte>>.
       Static-lambda dispatch eliminates closure allocation.

  PacketReceiver  (abstract, namespace Relay)
       │  Next: PacketSink?     ← optional forward-chain; item forwarded after callback
       │  Poll(): bool          ← caller-driven; true = frame delivered to callback
       │  Dispose()
       │  No consumer thread — the caller's loop drives Poll()
       │
       ├── UdpReceiver<TState>              (sealed)  ← non-blocking Poll() via Socket.Poll(0);
       │                                              stackalloc byte[1432] per call (MTU-safe)
       ├── TcpReceiver<TState>              (sealed)  ← Accept() once; Poll() per frame;
       │                                              length-framed [4B BE][payload]
       ├── SharedMemorySpscReceiver<TState> (sealed, unsafe, Windows-only)
       │                                             SPSC ring consumer matching SharedMemorySpscSink
       │                                             wire format; SHM_MAGIC validation on ctor
       └── NamedPipeReceiver<TState>        (sealed)  ← WaitForConnection() once; Poll() per frame;
                                                       same wire format as TcpReceiver
```

See [`docs/TOPOLOGY.md`](docs/TOPOLOGY.md) for the full dependency graph, thread model, assembly graph, and additional diagrams.

---

## Performance

All measurements: Intel i9-12900K, hot caches, Release build.

### Cycle budget

| Operation | Cycles |
|---|---|
| `IsHealthy` check (SPSC sink, healthy) | ~7c |
| `TryPublish` (SPSC ring, not full) | ~25c |
| Successful `Enqueue` (chain depth 1) | ~32c |
| Fallback hop to SPSC `Next` (unhealthy) | +4c per hop |
| `Volatile.Write` (mfence, x64) | ~15c |
| Virtual call (predicted, branch target buffer) | ~3c |

### Steady-state guarantees

| Metric | Value |
|---|---|
| Heap allocations (hot path) | 0 — all buffers POH-pinned at construction |
| GC roots in ring slots | 0 — `T : unmanaged` only |
| Locks on hot path | 0 — `Volatile` + `Interlocked.CompareExchange` only |
| `async`/`await` on hot path | 0 — consumer threads are synchronous |

---

## Development

**Build & test:**

```bash
dotnet build
dotnet test tests/Relay.Tests
```

**Branch workflow:**

| Prefix | Use |
|---|---|
| `feature/<yyMMdd>-<slug>` | New functionality |
| `fix/<yyMMdd>-<slug>` | Bug fixes |
| `refactor/<yyMMdd>-<slug>` | Restructuring without behaviour change |

Base all branches off `develop`. Merge back to `develop` when stable.

**Commit convention:** Conventional Commits in English (`feat:`, `fix:`, `refactor:`, `chore:`, `docs:`, `test:`).

---

## Resumo (PT-BR)

**Relay** é uma biblioteca de infraestrutura para construir sinklines de despacho com fallback automático em .NET 9. Duas hierarquias paralelas cobrem os casos de uso principais:

- **`DispatchSink<T>`** — payloads tipados (`T : unmanaged`). Zero alocação no estado estável. `Enqueue(in item)` custa ~32 ciclos em um i9-12900K com caches quentes.
- **`PacketSink`** — payloads de comprimento variável (`ReadOnlySpan<byte>`). Mesma semântica de fallback. `SerializeSink<T>` faz a ponte entre as duas árvores via `MemoryMarshal.AsBytes` sem cópia.

O produtor chama um único método — `Enqueue` — e a biblioteca cuida do roteamento: entrega ao primeiro backend saudável da cadeia, e em caso de falha (I/O, desconexão, capacidade esgotada), encaminha automaticamente ao próximo sink. Cada queue sink precisa do próprio `Start()`, inclusive os de fallback. No shutdown, o fallback segue gravando e, no prazo de flush, oferece os itens que restaram no ring ao antecessor, se este estiver saudável e rodando; o que ele recusar vai para o próprio backend (mecanismo `Prev` drain).

**Sinks concretos (tipados):** `FileStreamSink<T>`, `TcpSink<T>`, `MmfSink<T>`, `MemorySink<T>`

**Sinks concretos (packet):** `FileSink`, `RotatingFileSink`, `NamedPipeSink`, `UdpSink`, `UnixSocketSink`, `TcpSink`, `MemorySink`, `SharedMemorySpscSink`, `SeqSink` (CLEF/HTTP via `BatchSink` → `HttpBatchSink`)

**Casos de uso principais:**
- Gravação de eventos de alta frequência em arquivo binário com fallback em RAM
- Sink de log estruturado resiliente a falhas de disco ou rede
- Dispatcher TCP primário + secundário + ring nativo como última camada
- Fan-out broadcast para múltiplos consumidores simultâneos (`MultiSink`, `Multi2Sink`, `Multi2PacketSink`)
- Filtro condicional antes da entrega (`FilterSink`)
- Envio batch de eventos CLEF para Seq com circuit breaker (`SeqSink`)

**Garantias de desempenho:** zero alocação em steady state, sem `lock`/`Monitor`, sem `async`/`await` no caminho quente.

<!-- doc-links:auto -->
## Related

- [Docs index](docs/_index.md)


<!-- BENCH:BEGIN -->
### Performance (latest run: 2026-06-12, env c15f4501)

| benchId | Mean | Alloc B/op | Δ |
|---|---|---|---|
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 18.88 ms | 135.98 KB | new |
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 100000)` | 3.68 ms | 136.01 KB | new |

_Full history: [docs/reports/bench-history/bench-history.md](docs/reports/bench-history/bench-history.md)_
<!-- BENCH:END -->
