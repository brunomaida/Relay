# Implementation Report — s30-queue-sink-shutdown

- **Branch:** `fix/261230-s30-queue-sink-shutdown`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-28 22:20 → 2026-12-30 12:53
- **Status:** `final`
- **Gerado em:** 2026-12-30 12:53

## Resumo

Queue sinks (typed and packet, SPSC and MPSC): the shutdown drain to `Prev` could run forever when `Prev` was full or a `ForkSink`, because refused items came back through `Prev.Next`. `Stop` then timed out, and in the typed sinks `Dispose` freed the native ring under the live consumer: an uncatchable `AccessViolationException`. Present in the published 1.2.0. The drain now ends at the first refusal or at the `Stop` deadline.

## Mudanças

### Added (5)

- `changelog.d/docs-261228-s28-relay-pipes-design.md` (+11/-0, doc)
- `changelog.d/fix-261230-s30-queue-sink-shutdown.md` (+20/-0, doc)
- `docs/superpowers/plans/2026-12-28-s28-relay-pipes.md` (+425/-0, doc)
- `docs/superpowers/specs/2026-12-28-s28-relay-pipes-design.md` (+301/-0, test)
- `tests/Relay.Tests/QueueSinkShutdownTests.cs` (+371/-0, test)

### Changed (28)

- `CLAUDE.md` (+7/-7, doc)
- `README.md` (+41/-21, doc)
- `docs/TOPOLOGY.md` (+28/-17, doc)
- `docs/_index.md` (+6/-5, doc)
- `docs/roadmap.config.json` (+9/-1, doc)
- `docs/roadmap.data.json` (+79/-10, doc)
- `docs/roadmap.md` (+2/-0, doc)
- `src/Relay.Sinks.Http/HttpBatchSink.cs` (+4/-0, src)
- `src/Relay/BatchSink.cs` (+3/-0, src)
- `src/Relay/Builder/SinkChain.Packet.cs` (+1/-1, src)
- `src/Relay/Builder/SinkChain.cs` (+1/-1, src)
- `src/Relay/DispatchSink.cs` (+6/-0, src)
- `src/Relay/FilterSink.Packet.cs` (+3/-0, src)
- `src/Relay/FilterSink.cs` (+3/-0, src)
- `src/Relay/MpscQueueSink.Packet.cs` (+19/-13, src)
- `src/Relay/MpscQueueSink.cs` (+24/-16, src)
- `src/Relay/MultiSink.Packet.cs` (+6/-0, src)
- `src/Relay/MultiSink.cs` (+6/-0, src)
- `src/Relay/PacketSink.cs` (+6/-0, src)
- `src/Relay/SerializeSink.cs` (+4/-0, src)
- `src/Relay/Sinks/MemorySink.Packet.cs` (+3/-0, src)
- `src/Relay/Sinks/MemorySink.cs` (+3/-0, src)
- `src/Relay/Sinks/SharedMemorySpscSink.cs` (+3/-0, src)
- `src/Relay/SpscQueueSink.Packet.cs` (+17/-11, src)
- `src/Relay/SpscQueueSink.cs` (+23/-15, src)
- `tests/Relay.Tests/Sinks/Http/HttpBatchSinkTests.cs` (+29/-2, test)
- `tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs` (+5/-5, test)
- `tests/Relay.Tests/SwanRoutes/ReceiverRouteTests.cs` (+2/-2, test)

### Changelog fragment

**fix/261230-s30-queue-sink-shutdown — 2026-12-30:**
- Queue sinks (typed and packet, SPSC and MPSC): the shutdown drain to `Prev` could run forever when `Prev` was full or a `ForkSink`, because refused items came back through `Prev.Next`. `Stop` then timed out, and in the typed sinks `Dispose` freed the native ring under the live consumer: an uncatchable `AccessViolationException`. Present in the published 1.2.0. The drain now ends at the first refusal or at the `Stop` deadline.
- Typed queue sinks: `Dispose` keeps the native ring while the consumer thread is alive; a later `Dispose` frees it.
- The backlog of a fallback was lost when `Prev` had already stopped, or was a `MultiSink`, `Multi2Sink`, `MemorySink` or `HttpBatchSink`/`SeqSink` whose last request failed. The fallback now writes those items to its own backend.
- An exception from the final `FlushBackend` or `DisposeBackend` ended the process. It now goes to `ConsumerException`, and `DisposeBackend` always runs.
- At shutdown a fallback no longer moves its backlog into a `ForkSink`, `MultiSink`, `Multi2Sink`, `Multi2PacketSink`, `MemorySink` or `SharedMemorySpscSink` predecessor.
- `README.md`, `docs/TOPOLOGY.md`: the `Prev` drain runs at shutdown only, never on recovery; every queue sink needs its own `Start()`; producers stop first, then the sinks from last to first. Examples 1, 2, 3, 4 and 6 fixed; `DrainTo` limits stated.
- N/A: `Enqueue` and `Accept` are unchanged; the change is on the shutdown path of the consumer thread only.

## Arquivos tocados

### src (18)

- [`src/Relay.Sinks.Http/HttpBatchSink.cs`](../../../src/Relay.Sinks.Http/HttpBatchSink.cs) — M (+4/-0)
- [`src/Relay/BatchSink.cs`](../../../src/Relay/BatchSink.cs) — M (+3/-0)
- [`src/Relay/Builder/SinkChain.Packet.cs`](../../../src/Relay/Builder/SinkChain.Packet.cs) — M (+1/-1)
- [`src/Relay/Builder/SinkChain.cs`](../../../src/Relay/Builder/SinkChain.cs) — M (+1/-1)
- [`src/Relay/DispatchSink.cs`](../../../src/Relay/DispatchSink.cs) — M (+6/-0)
- [`src/Relay/FilterSink.Packet.cs`](../../../src/Relay/FilterSink.Packet.cs) — M (+3/-0)
- [`src/Relay/FilterSink.cs`](../../../src/Relay/FilterSink.cs) — M (+3/-0)
- [`src/Relay/MpscQueueSink.Packet.cs`](../../../src/Relay/MpscQueueSink.Packet.cs) — M (+19/-13)
- [`src/Relay/MpscQueueSink.cs`](../../../src/Relay/MpscQueueSink.cs) — M (+24/-16)
- [`src/Relay/MultiSink.Packet.cs`](../../../src/Relay/MultiSink.Packet.cs) — M (+6/-0)
- [`src/Relay/MultiSink.cs`](../../../src/Relay/MultiSink.cs) — M (+6/-0)
- [`src/Relay/PacketSink.cs`](../../../src/Relay/PacketSink.cs) — M (+6/-0)
- [`src/Relay/SerializeSink.cs`](../../../src/Relay/SerializeSink.cs) — M (+4/-0)
- [`src/Relay/Sinks/MemorySink.Packet.cs`](../../../src/Relay/Sinks/MemorySink.Packet.cs) — M (+3/-0)
- [`src/Relay/Sinks/MemorySink.cs`](../../../src/Relay/Sinks/MemorySink.cs) — M (+3/-0)
- [`src/Relay/Sinks/SharedMemorySpscSink.cs`](../../../src/Relay/Sinks/SharedMemorySpscSink.cs) — M (+3/-0)
- [`src/Relay/SpscQueueSink.Packet.cs`](../../../src/Relay/SpscQueueSink.Packet.cs) — M (+17/-11)
- [`src/Relay/SpscQueueSink.cs`](../../../src/Relay/SpscQueueSink.cs) — M (+23/-15)

### test (5)

- [`docs/superpowers/specs/2026-12-28-s28-relay-pipes-design.md`](../specs/2026-12-28-s28-relay-pipes-design.md) — A (+301/-0)
- [`tests/Relay.Tests/QueueSinkShutdownTests.cs`](../../../tests/Relay.Tests/QueueSinkShutdownTests.cs) — A (+371/-0)
- [`tests/Relay.Tests/Sinks/Http/HttpBatchSinkTests.cs`](../../../tests/Relay.Tests/Sinks/Http/HttpBatchSinkTests.cs) — M (+29/-2)
- [`tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs) — M (+5/-5)
- [`tests/Relay.Tests/SwanRoutes/ReceiverRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ReceiverRouteTests.cs) — M (+2/-2)

### doc (10)

- [`CLAUDE.md`](../../../CLAUDE.md) — M (+7/-7)
- [`README.md`](../../../README.md) — M (+41/-21)
- [`changelog.d/docs-261228-s28-relay-pipes-design.md`](../../../changelog.d/docs-261228-s28-relay-pipes-design.md) — A (+11/-0)
- [`changelog.d/fix-261230-s30-queue-sink-shutdown.md`](../../../changelog.d/fix-261230-s30-queue-sink-shutdown.md) — A (+20/-0)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — M (+28/-17)
- [`docs/_index.md`](../../_index.md) — M (+6/-5)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+9/-1)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+79/-10)
- [`docs/roadmap.md`](../../roadmap.md) — M (+2/-0)
- [`docs/superpowers/plans/2026-12-28-s28-relay-pipes.md`](../plans/2026-12-28-s28-relay-pipes.md) — A (+425/-0)

## Arquitetura impactada

**`docs/TOPOLOGY.md` diff:**

```diff
diff --git a/docs/TOPOLOGY.md b/docs/TOPOLOGY.md
index cecbdd4..aed4755 100644
--- a/docs/TOPOLOGY.md
+++ b/docs/TOPOLOGY.md
@@ -65,7 +65,7 @@ created: 2026-06-11
        ├── SpscQueueSink  (abstract, non-generic)
        │       │  _ring: SpscByteRingBuffer      ← lock-free length-prefixed SPSC ring
        │       │  _healthy: volatile bool
-       │       │  Prev: PacketSink?              ← drain-to-prev on recovery
+       │       │  Prev: PacketSink?              ← drain-to-prev at shutdown
        │       │
        │       ├── FileSink          (sealed)  ← byte append to FileStream, POH buffer
        │       ├── RotatingFileSink  (sealed)  ← size + date rotation, max-file cleanup
@@ -315,7 +315,7 @@ created: 2026-06-11
                                      │    on flush deadline:           │
                                      │      FlushBackend()             │
                                      │      TryRecoverBackend()        │
-                                     │      TryDrainToPrev()           │
+                                     │      TryDrainToPrev() (stopping)│
                                      └─────────────────────────────────┘
                                             │         │
                                      catch(Exception) │
@@ -323,6 +323,8 @@ created: 2026-06-11
                                        _healthy stays false
                                             │
                                      finally: FlushBackend, DisposeBackend
+                                       (each guarded: an exception goes to
+                                        ConsumerException, never off the thread)
 
   ShouldKeepDraining():
     _running = true    → continue
@@ -335,6 +337,9 @@ created: 2026-06-11
     _running = false
     _thread.Join(timeout)
 
+  Dispose(): Stop(), then free the native ring only if the consumer thread has ended.
+    A thread that outlived the Join keeps its ring; a later Dispose() frees it.
+
   (SpscQueueSink non-generic follows the same loop; WriteToBackend receives ReadOnlySpan<byte>)
 
 
@@ -364,7 +369,7 @@ created: 2026-06-11
 
 
 ================================================================================
-                         RECOVERY — Prev DRAIN
+                         SHUTDOWN — Prev DRAIN
 ================================================================================
 
   Setup (by SinkChain.To):
@@ -372,21 +377,27 @@ created: 2026-06-11
          │
          └─ p2 is SpscQueueSink<T> / MpscQueueSink<T>? → p2.Prev = p1
 
-  Runtime: TryDrainToPrev() called on flush interval by p2's consumer thread:
+  Shutdown: after p2.Stop(), p2's consumer thread calls TryDrainToPrev() on the flush deadline.
+  While p2 runs it is a no-op: p1's ring already has a producer.
 
   [p2 consumer thread]
        │
-       ├─ p2.Prev (= p1) healthy?  → drain ring back to p1
-       │      while ring.TryConsume(out item):
-       │          if !p1.IsHealthy: break
-       │          p1.Enqueue(item)          ← items routed upstream
-       │
-       └─ p1 still unhealthy → skip (items remain in p2's ring)
-
-  Use case:
-    p1 = FileStreamSink<T> (primary, was broken)
-    p2 = MemorySink<T> (fallback, accumulated items during p1 outage)
-    On p1 recovery → p2 drains back to p1 → normal path resumes
+       └─ while before the Stop deadline and ring.TryConsume(out item):
+              p1.TryDrainIn(item)?          ← never routes to p1.Next (= p2)
+                 true  → p1 owns the item
+                 false → WriteToBackend(item), back to the consume loop
+
+  TryDrainIn by p1 type:
+    queue sink (SPSC / MPSC)    healthy, consumer running, ring not full
+    FilterSink, SerializeSink   asks the downstream / target sink
+    BatchSink, HttpBatchSink    also false for an oversized payload or a failing endpoint
+    ForkSink, Multi*, Memory*,
+    SharedMemorySpscSink        false: no confirmed delivery (p2 writes the item itself)
+    other sinks
```

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 20

**Arquivos:**
- [`tests/Relay.Tests/QueueSinkShutdownTests.cs`](../../../tests/Relay.Tests/QueueSinkShutdownTests.cs)
- [`tests/Relay.Tests/Sinks/Http/HttpBatchSinkTests.cs`](../../../tests/Relay.Tests/Sinks/Http/HttpBatchSinkTests.cs)
- [`tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs)
- [`tests/Relay.Tests/SwanRoutes/ReceiverRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ReceiverRouteTests.cs)

## Commits ↔ changelog

- **fix/261230-s30-queue-sink-shutdown — 2026-12-30:** Queue sinks (typed and packet, SPSC and MPSC): the shutdown drain to `Prev` could run forever when `Prev` was full or a `ForkSink`, because refused items came back through `Prev.Next`. `Stop` then timed out, and in the typed sinks `Dispose` freed the native ring under the live consumer: an uncatchable `AccessViolationException`. Present in the published 1.2.0. The drain now ends at the first refusal or at the `Stop` deadline.
  - [`02fc49d`](https://github.com/brunomaida/Relay/commit/02fc49d9b9be646363d432848fcf5cf1f669fe03) docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
  - [`46e6afd`](https://github.com/brunomaida/Relay/commit/46e6afd2f76dc3e83b107a7d4160b3359ebc08e8) fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
  - [`0568044`](https://github.com/brunomaida/Relay/commit/0568044e1e62e1ab7d46f2393956875092f28236) docs(S30): describe the shutdown-only drain and start every queue sink
  - [`8ec58d1`](https://github.com/brunomaida/Relay/commit/8ec58d11ce1870f25b26e3d6e2870107caec898f) fix(S30): keep the backlog when the predecessor would drop it, and correct the drain docs
  - [`c684156`](https://github.com/brunomaida/Relay/commit/c6841564aab5d2e8dbd3269c916d483b7134eed6) fix(S30): keep the drain out of an HTTP sink whose endpoint still fails
- **fix/261230-s30-queue-sink-shutdown — 2026-12-30:** Typed queue sinks: `Dispose` keeps the native ring while the consumer thread is alive; a later `Dispose` frees it.
  - [`02fc49d`](https://github.com/brunomaida/Relay/commit/02fc49d9b9be646363d432848fcf5cf1f669fe03) docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
  - [`46e6afd`](https://github.com/brunomaida/Relay/commit/46e6afd2f76dc3e83b107a7d4160b3359ebc08e8) fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
  - [`0568044`](https://github.com/brunomaida/Relay/commit/0568044e1e62e1ab7d46f2393956875092f28236) docs(S30): describe the shutdown-only drain and start every queue sink
- **fix/261230-s30-queue-sink-shutdown — 2026-12-30:** The backlog of a fallback was lost when `Prev` had already stopped, or was a `MultiSink`, `Multi2Sink`, `MemorySink` or `HttpBatchSink`/`SeqSink` whose last request failed. The fallback now writes those items to its own backend.
  - [`8ec58d1`](https://github.com/brunomaida/Relay/commit/8ec58d11ce1870f25b26e3d6e2870107caec898f) fix(S30): keep the backlog when the predecessor would drop it, and correct the drain docs
  - [`c684156`](https://github.com/brunomaida/Relay/commit/c6841564aab5d2e8dbd3269c916d483b7134eed6) fix(S30): keep the drain out of an HTTP sink whose endpoint still fails
- **fix/261230-s30-queue-sink-shutdown — 2026-12-30:** An exception from the final `FlushBackend` or `DisposeBackend` ended the process. It now goes to `ConsumerException`, and `DisposeBackend` always runs.
  - [`06fd430`](https://github.com/brunomaida/Relay/commit/06fd4306533901e27f91a90edc13e069cba9927d) docs(S28): reserve the Relay.Pipes leaf
  - [`437ac79`](https://github.com/brunomaida/Relay/commit/437ac798ce4a8ff08341f41a2f60474c6ae3dfb9) docs(S28): draft the Relay.Pipes design
  - [`e7473f4`](https://github.com/brunomaida/Relay/commit/e7473f42a2bcd405afbe73eb6039841d0f1528bc) docs(S28): rework the design against post-S5.1 Relay and the review findings
  - [`de0bbf6`](https://github.com/brunomaida/Relay/commit/de0bbf6851b2a2ed6009818f8809df56781bf889) docs(S28): apply the second review round
  - [`39bd768`](https://github.com/brunomaida/Relay/commit/39bd768b600fcd0d6ac2cdfe2f892c6ab08e4cef) docs(S28): draft the Relay.Pipes implementation plan
  - [`acef013`](https://github.com/brunomaida/Relay/commit/acef013169a770e6b5af3495051596c3494c99a5) docs(S28): rework the plan after the adversarial review
  - [`0e20798`](https://github.com/brunomaida/Relay/commit/0e2079875e174ad59b9c9b42efa88c0fb5af316f) docs(S28): apply the second plan review round
  - [`3b16fc4`](https://github.com/brunomaida/Relay/commit/3b16fc416a3bf31029dcee6280aecc70cf5c4409) docs(S28): apply the third plan review round
  - [`6566cc5`](https://github.com/brunomaida/Relay/commit/6566cc556e1bc527292011fd799ae3c6e1a96ab3) docs(S28): mark the plan approved
  - [`1514fff`](https://github.com/brunomaida/Relay/commit/1514fffdc24b44f5f86299d6a10043eb8ede3ec9) docs: changelog fragment for docs-261228-s28-relay-pipes-design
  - [`ca780f1`](https://github.com/brunomaida/Relay/commit/ca780f13d0380f92dbdeaa8091242cdcadb32096) chore: regenerate docs index and roadmap data
  - [`c2a8316`](https://github.com/brunomaida/Relay/commit/c2a831655a93ed3b979af16bc7b2437ad79c0872) docs(S28): apply the whole-branch review findings to the plan
  - [`7348de0`](https://github.com/brunomaida/Relay/commit/7348de01c894755ee0058e47fb5c7c0513084c3f) Merge branch 'docs/261228-s28-relay-pipes-design' into develop
  - [`02fc49d`](https://github.com/brunomaida/Relay/commit/02fc49d9b9be646363d432848fcf5cf1f669fe03) docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
  - [`46e6afd`](https://github.com/brunomaida/Relay/commit/46e6afd2f76dc3e83b107a7d4160b3359ebc08e8) fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
  - [`0568044`](https://github.com/brunomaida/Relay/commit/0568044e1e62e1ab7d46f2393956875092f28236) docs(S30): describe the shutdown-only drain and start every queue sink
  - [`8ec58d1`](https://github.com/brunomaida/Relay/commit/8ec58d11ce1870f25b26e3d6e2870107caec898f) fix(S30): keep the backlog when the predecessor would drop it, and correct the drain docs
  - [`c684156`](https://github.com/brunomaida/Relay/commit/c6841564aab5d2e8dbd3269c916d483b7134eed6) fix(S30): keep the drain out of an HTTP sink whose endpoint still fails
- **fix/261230-s30-queue-sink-shutdown — 2026-12-30:** At shutdown a fallback no longer moves its backlog into a `ForkSink`, `MultiSink`, `Multi2Sink`, `Multi2PacketSink`, `MemorySink` or `SharedMemorySpscSink` predecessor.
  - [`7348de0`](https://github.com/brunomaida/Relay/commit/7348de01c894755ee0058e47fb5c7c0513084c3f) Merge branch 'docs/261228-s28-relay-pipes-design' into develop
  - [`02fc49d`](https://github.com/brunomaida/Relay/commit/02fc49d9b9be646363d432848fcf5cf1f669fe03) docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
  - [`46e6afd`](https://github.com/brunomaida/Relay/commit/46e6afd2f76dc3e83b107a7d4160b3359ebc08e8) fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
  - [`0568044`](https://github.com/brunomaida/Relay/commit/0568044e1e62e1ab7d46f2393956875092f28236) docs(S30): describe the shutdown-only drain and start every queue sink
  - [`8ec58d1`](https://github.com/brunomaida/Relay/commit/8ec58d11ce1870f25b26e3d6e2870107caec898f) fix(S30): keep the backlog when the predecessor would drop it, and correct the drain docs
- **fix/261230-s30-queue-sink-shutdown — 2026-12-30:** `README.md`, `docs/TOPOLOGY.md`: the `Prev` drain runs at shutdown only, never on recovery; every queue sink needs its own `Start()`; producers stop first, then the sinks from last to first. Examples 1, 2, 3, 4 and 6 fixed; `DrainTo` limits stated.
  - [`06fd430`](https://github.com/brunomaida/Relay/commit/06fd4306533901e27f91a90edc13e069cba9927d) docs(S28): reserve the Relay.Pipes leaf
  - [`437ac79`](https://github.com/brunomaida/Relay/commit/437ac798ce4a8ff08341f41a2f60474c6ae3dfb9) docs(S28): draft the Relay.Pipes design
  - [`e7473f4`](https://github.com/brunomaida/Relay/commit/e7473f42a2bcd405afbe73eb6039841d0f1528bc) docs(S28): rework the design against post-S5.1 Relay and the review findings
  - [`de0bbf6`](https://github.com/brunomaida/Relay/commit/de0bbf6851b2a2ed6009818f8809df56781bf889) docs(S28): apply the second review round
  - [`39bd768`](https://github.com/brunomaida/Relay/commit/39bd768b600fcd0d6ac2cdfe2f892c6ab08e4cef) docs(S28): draft the Relay.Pipes implementation plan
  - [`acef013`](https://github.com/brunomaida/Relay/commit/acef013169a770e6b5af3495051596c3494c99a5) docs(S28): rework the plan after the adversarial review
  - [`0e20798`](https://github.com/brunomaida/Relay/commit/0e2079875e174ad59b9c9b42efa88c0fb5af316f) docs(S28): apply the second plan review round
  - [`3b16fc4`](https://github.com/brunomaida/Relay/commit/3b16fc416a3bf31029dcee6280aecc70cf5c4409) docs(S28): apply the third plan review round
  - [`6566cc5`](https://github.com/brunomaida/Relay/commit/6566cc556e1bc527292011fd799ae3c6e1a96ab3) docs(S28): mark the plan approved
  - [`1514fff`](https://github.com/brunomaida/Relay/commit/1514fffdc24b44f5f86299d6a10043eb8ede3ec9) docs: changelog fragment for docs-261228-s28-relay-pipes-design
  - [`ca780f1`](https://github.com/brunomaida/Relay/commit/ca780f13d0380f92dbdeaa8091242cdcadb32096) chore: regenerate docs index and roadmap data
  - [`c2a8316`](https://github.com/brunomaida/Relay/commit/c2a831655a93ed3b979af16bc7b2437ad79c0872) docs(S28): apply the whole-branch review findings to the plan
  - [`7348de0`](https://github.com/brunomaida/Relay/commit/7348de01c894755ee0058e47fb5c7c0513084c3f) Merge branch 'docs/261228-s28-relay-pipes-design' into develop
  - [`02fc49d`](https://github.com/brunomaida/Relay/commit/02fc49d9b9be646363d432848fcf5cf1f669fe03) docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
  - [`46e6afd`](https://github.com/brunomaida/Relay/commit/46e6afd2f76dc3e83b107a7d4160b3359ebc08e8) fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
  - [`0568044`](https://github.com/brunomaida/Relay/commit/0568044e1e62e1ab7d46f2393956875092f28236) docs(S30): describe the shutdown-only drain and start every queue sink
  - [`8ec58d1`](https://github.com/brunomaida/Relay/commit/8ec58d11ce1870f25b26e3d6e2870107caec898f) fix(S30): keep the backlog when the predecessor would drop it, and correct the drain docs
  - [`c684156`](https://github.com/brunomaida/Relay/commit/c6841564aab5d2e8dbd3269c916d483b7134eed6) fix(S30): keep the drain out of an HTTP sink whose endpoint still fails
- **fix/261230-s30-queue-sink-shutdown — 2026-12-30:** N/A: `Enqueue` and `Accept` are unchanged; the change is on the shutdown path of the consumer thread only.
  - [`02fc49d`](https://github.com/brunomaida/Relay/commit/02fc49d9b9be646363d432848fcf5cf1f669fe03) docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
  - [`46e6afd`](https://github.com/brunomaida/Relay/commit/46e6afd2f76dc3e83b107a7d4160b3359ebc08e8) fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
  - [`0568044`](https://github.com/brunomaida/Relay/commit/0568044e1e62e1ab7d46f2393956875092f28236) docs(S30): describe the shutdown-only drain and start every queue sink

### Todos os commits

- [`06fd430`](https://github.com/brunomaida/Relay/commit/06fd4306533901e27f91a90edc13e069cba9927d) docs(S28): reserve the Relay.Pipes leaf
- [`437ac79`](https://github.com/brunomaida/Relay/commit/437ac798ce4a8ff08341f41a2f60474c6ae3dfb9) docs(S28): draft the Relay.Pipes design
- [`e7473f4`](https://github.com/brunomaida/Relay/commit/e7473f42a2bcd405afbe73eb6039841d0f1528bc) docs(S28): rework the design against post-S5.1 Relay and the review findings
- [`de0bbf6`](https://github.com/brunomaida/Relay/commit/de0bbf6851b2a2ed6009818f8809df56781bf889) docs(S28): apply the second review round
- [`39bd768`](https://github.com/brunomaida/Relay/commit/39bd768b600fcd0d6ac2cdfe2f892c6ab08e4cef) docs(S28): draft the Relay.Pipes implementation plan
- [`acef013`](https://github.com/brunomaida/Relay/commit/acef013169a770e6b5af3495051596c3494c99a5) docs(S28): rework the plan after the adversarial review
- [`0e20798`](https://github.com/brunomaida/Relay/commit/0e2079875e174ad59b9c9b42efa88c0fb5af316f) docs(S28): apply the second plan review round
- [`3b16fc4`](https://github.com/brunomaida/Relay/commit/3b16fc416a3bf31029dcee6280aecc70cf5c4409) docs(S28): apply the third plan review round
- [`6566cc5`](https://github.com/brunomaida/Relay/commit/6566cc556e1bc527292011fd799ae3c6e1a96ab3) docs(S28): mark the plan approved
- [`1514fff`](https://github.com/brunomaida/Relay/commit/1514fffdc24b44f5f86299d6a10043eb8ede3ec9) docs: changelog fragment for docs-261228-s28-relay-pipes-design
- [`ca780f1`](https://github.com/brunomaida/Relay/commit/ca780f13d0380f92dbdeaa8091242cdcadb32096) chore: regenerate docs index and roadmap data
- [`c2a8316`](https://github.com/brunomaida/Relay/commit/c2a831655a93ed3b979af16bc7b2437ad79c0872) docs(S28): apply the whole-branch review findings to the plan
- [`7348de0`](https://github.com/brunomaida/Relay/commit/7348de01c894755ee0058e47fb5c7c0513084c3f) Merge branch 'docs/261228-s28-relay-pipes-design' into develop
- [`02fc49d`](https://github.com/brunomaida/Relay/commit/02fc49d9b9be646363d432848fcf5cf1f669fe03) docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
- [`46e6afd`](https://github.com/brunomaida/Relay/commit/46e6afd2f76dc3e83b107a7d4160b3359ebc08e8) fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
- [`0568044`](https://github.com/brunomaida/Relay/commit/0568044e1e62e1ab7d46f2393956875092f28236) docs(S30): describe the shutdown-only drain and start every queue sink
- [`8ec58d1`](https://github.com/brunomaida/Relay/commit/8ec58d11ce1870f25b26e3d6e2870107caec898f) fix(S30): keep the backlog when the predecessor would drop it, and correct the drain docs
- [`c684156`](https://github.com/brunomaida/Relay/commit/c6841564aab5d2e8dbd3269c916d483b7134eed6) fix(S30): keep the drain out of an HTTP sink whose endpoint still fails

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
