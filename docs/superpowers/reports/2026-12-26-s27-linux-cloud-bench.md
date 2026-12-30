---
title: "Implementation Report — s27-linux-cloud-bench"
type: report
solution: Relay
status: implemented
created: 2026-12-26
---

# Implementation Report — s27-linux-cloud-bench

- **Branch:** `chore/261225-s27-linux-cloud-bench`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-25 22:38 → 2026-12-26 09:02
- **Status:** `final`
- **Gerado em:** 2026-12-26 09:02

## Resumo

Linux cloud benchmark reference (S27): two `linux-cloud` rounds, 207 cases each, of `develop` at `5a28711`, and its [report](../../reports/2026-12-26-s27-linux-cloud-bench.md).

## Solicitação & Spec

### Solicitação original

---
title: "S27 Linux Cloud Benchmark Reference: Request"
type: text-spec
solution: Relay
created: 2026-12-26
---

### S27 Linux Cloud Benchmark Reference: Request

Filed on 2026-12-26, after the measurement. The request covered six repositories; this copy serves Relay.

#### Request (verbatim, 2026-12-25)

> Gostaria de rodar em paralelo, para atualizar os benchmarks (testes e bdns) dos repos anexos (menos claude-config) para medição no ambiente Linux do claude cloud para 2a referência além da minha máquina Windows local. Estruture o plano para isso antes de executar.

The owner then approved the plan with these choices: one cloud session per repository; the commit gate plus the performance test categories; the bench history header may show the Linux environment until the next Windows ingest; push of the benchmark branches.

Plan: [s27-linux-cloud-bench](../plans/2026-12-25-s27-linux-cloud-bench.md)

## Mudanças

### Added (70)

- `changelog.d/chore-261225-s27-linux-cloud-bench.md` (+14/-0, doc)
- `docs/reports/2026-12-26-s27-linux-cloud-bench.md` (+544/-0, doc)
- `docs/reports/bench-history/runs/20261225T224939Z-Relay.Benchmarks.ByteEnqueueBenchmarks-5a28711-b0487762.json` (+159/-0, doc)
- `docs/reports/bench-history/runs/20261225T230758Z-Relay.Benchmarks.ByteRingBufferBenchmarks-5a28711-09ddea3e.json` (+635/-0, doc)
- `docs/reports/bench-history/runs/20261225T231022Z-Relay.Benchmarks.EnqueueBenchmarks-5a28711-526dd208.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261225T231130Z-Relay.Benchmarks.FilterSinkBenchmarks-5a28711-8296370f.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261225T231803Z-Relay.Benchmarks.MpscBenchmarks-5a28711-620bd30f.json` (+227/-0, doc)
- `docs/reports/bench-history/runs/20261225T232437Z-Relay.Benchmarks.MpscByteContentionBenchmarks-5a28711-dae36658.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261225T234848Z-Relay.Benchmarks.MpscByteRingBufferBenchmarks-5a28711-e63d4c56.json` (+839/-0, doc)
- `docs/reports/bench-history/runs/20261225T235309Z-Relay.Benchmarks.MpscContentionBenchmarks-5a28711-6be97ebd.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T002431Z-Relay.Benchmarks.MpscSlotLayoutBenchmarks-5a28711-568d3872.json` (+295/-0, doc)
- `docs/reports/bench-history/runs/20261226T002509Z-Relay.Benchmarks.MultiEnqueueBenchmarks-5a28711-49efcdbb.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T002637Z-Relay.Benchmarks.MultiIsHealthyBenchmarks-5a28711-92098ef0.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T002831Z-Relay.Benchmarks.PropagateBenchmarks-5a28711-ff113654.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T003436Z-Relay.Benchmarks.QueuePipeThroughputBenchmarks-5a28711-de880f82.json` (+227/-0, doc)
- `docs/reports/bench-history/runs/20261226T004044Z-Relay.Benchmarks.RingBufferBenchmarks-5a28711-18d10d8b.json` (+227/-0, doc)
- `docs/reports/bench-history/runs/20261226T004106Z-Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark-5a28711-e9959dfb.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T004113Z-Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark-5a28711-f01eb3b1.json` (+74/-0, doc)
- `docs/reports/bench-history/runs/20261226T004135Z-Relay.Benchmarks.PacketSinks.ChainBenchmark-5a28711-4b08b64c.json` (+74/-0, doc)
- `docs/reports/bench-history/runs/20261226T004147Z-Relay.Benchmarks.PacketSinks.FileSinkBenchmark-5a28711-954339cd.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T004410Z-Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks-5a28711-bb8d6c38.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T004935Z-Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks-5a28711-ebf3f757.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T005200Z-Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks-5a28711-9e32614a.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T005245Z-Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks-5a28711-151591d8.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T005456Z-Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks-5a28711-698e4734.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T005711Z-Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks-5a28711-a299633e.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T005718Z-Relay.Benchmarks.PacketSinks.TcpSinkBenchmark-5a28711-96fc2e09.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T005733Z-Relay.Benchmarks.Receivers.UdpReceiverBenchmark-5a28711-6eda3724.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T005819Z-Relay.Benchmarks.Sinks.BatchSinkBenchmarks-5a28711-5019e155.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T005823Z-Relay.Benchmarks.Sinks.MmfSinkBenchmarks-5a28711-6d552716.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T005910Z-Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks-5a28711-ff5a9192.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T005950Z-Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks-5a28711-69a7b51b.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T010836Z-Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks-5a28711-4de07091.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T010920Z-Relay.Benchmarks.Sinks.UdpSinkBenchmarks-5a28711-fbb92965.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T011120Z-Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks-5a28711-c5f6132e.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T011539Z-Relay.Benchmarks.ByteEnqueueBenchmarks-5a28711-4d341e2b.json` (+159/-0, doc)
- `docs/reports/bench-history/runs/20261226T013432Z-Relay.Benchmarks.ByteRingBufferBenchmarks-5a28711-2be292a1.json` (+635/-0, doc)
- `docs/reports/bench-history/runs/20261226T013657Z-Relay.Benchmarks.EnqueueBenchmarks-5a28711-f0d88a5c.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T013813Z-Relay.Benchmarks.FilterSinkBenchmarks-5a28711-6701e7d4.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T014435Z-Relay.Benchmarks.MpscBenchmarks-5a28711-589f8158.json` (+227/-0, doc)
- `docs/reports/bench-history/runs/20261226T015117Z-Relay.Benchmarks.MpscByteContentionBenchmarks-5a28711-d14ec00b.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T021330Z-Relay.Benchmarks.MpscByteRingBufferBenchmarks-5a28711-e719191a.json` (+839/-0, doc)
- `docs/reports/bench-history/runs/20261226T021834Z-Relay.Benchmarks.MpscContentionBenchmarks-5a28711-5f6cdbd2.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T024645Z-Relay.Benchmarks.MpscSlotLayoutBenchmarks-5a28711-d167e55a.json` (+295/-0, doc)
- `docs/reports/bench-history/runs/20261226T024801Z-Relay.Benchmarks.MultiEnqueueBenchmarks-5a28711-386654f5.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T024934Z-Relay.Benchmarks.MultiIsHealthyBenchmarks-5a28711-e312e2ef.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T025253Z-Relay.Benchmarks.PropagateBenchmarks-5a28711-0705ae2a.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T030013Z-Relay.Benchmarks.QueuePipeThroughputBenchmarks-5a28711-907c906a.json` (+227/-0, doc)
- `docs/reports/bench-history/runs/20261226T030747Z-Relay.Benchmarks.RingBufferBenchmarks-5a28711-5234532b.json` (+227/-0, doc)
- `docs/reports/bench-history/runs/20261226T030820Z-Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark-5a28711-da5ac040.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T030826Z-Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark-5a28711-c90935bf.json` (+74/-0, doc)
- `docs/reports/bench-history/runs/20261226T030914Z-Relay.Benchmarks.PacketSinks.ChainBenchmark-5a28711-b696ca54.json` (+74/-0, doc)
- `docs/reports/bench-history/runs/20261226T030920Z-Relay.Benchmarks.PacketSinks.FileSinkBenchmark-5a28711-18560683.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T031030Z-Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks-5a28711-4021b212.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T031451Z-Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks-5a28711-98ba03ee.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T031540Z-Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks-5a28711-3dc56880.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T031622Z-Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks-5a28711-4357642e.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T031815Z-Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks-5a28711-de5f30e5.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T031959Z-Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks-5a28711-98b8b719.json` (+91/-0, doc)
- `docs/reports/bench-history/runs/20261226T032006Z-Relay.Benchmarks.PacketSinks.TcpSinkBenchmark-5a28711-abf6f5ff.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T032020Z-Relay.Benchmarks.Receivers.UdpReceiverBenchmark-5a28711-e0be75a9.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T032151Z-Relay.Benchmarks.Sinks.BatchSinkBenchmarks-5a28711-3448f10f.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261226T032154Z-Relay.Benchmarks.Sinks.MmfSinkBenchmarks-5a28711-c860e291.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T032249Z-Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks-5a28711-812f0186.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T032338Z-Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks-5a28711-0c272fe7.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T032648Z-Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks-5a28711-3919d0f8.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T032748Z-Relay.Benchmarks.Sinks.UdpSinkBenchmarks-5a28711-51fcf7dc.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261226T032942Z-Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks-5a28711-9a5a262a.json` (+57/-0, doc)
- `docs/superpowers/plans/2026-12-25-s27-linux-cloud-bench.md` (+86/-0, doc)
- `docs/text-specs/2026-12-25-s27-linux-cloud-bench.md` (+18/-0, doc)

### Changed (7)

- `docs/_index.md` (+5/-4, doc)
- `docs/bench-methodology.md` (+22/-1, doc)
- `docs/reports/bench-history/bench-history.json` (+11526/-6, doc)
- `docs/reports/bench-history/bench-history.md` (+751/-3, doc)
- `docs/roadmap.config.json` (+7/-0, doc)
- `docs/roadmap.data.json` (+65/-7, doc)
- `docs/roadmap.md` (+1/-0, doc)

### Changelog fragment

**chore/261225-s27-linux-cloud-bench — 2026-12-26:**
- Linux cloud benchmark reference (S27): two `linux-cloud` rounds, 207 cases each, of `develop` at `5a28711`, and its [report](../../reports/2026-12-26-s27-linux-cloud-bench.md).
- `docs/bench-methodology.md` v2 adds the non-gated `linux-cloud` tag; the Windows gate is unchanged.
- N/A: data and docs only, no source change. The measured Linux numbers are in the report.

## Arquivos tocados

### doc (77)

- [`changelog.d/chore-261225-s27-linux-cloud-bench.md`](../../../changelog.d/chore-261225-s27-linux-cloud-bench.md) — A (+14/-0)
- [`docs/_index.md`](../../_index.md) — M (+5/-4)
- [`docs/bench-methodology.md`](../../bench-methodology.md) — M (+22/-1)
- [`docs/reports/2026-12-26-s27-linux-cloud-bench.md`](../../reports/2026-12-26-s27-linux-cloud-bench.md) — A (+544/-0)
- [`docs/reports/bench-history/bench-history.json`](../../reports/bench-history/bench-history.json) — M (+11526/-6)
- [`docs/reports/bench-history/bench-history.md`](../../reports/bench-history/bench-history.md) — M (+751/-3)
- [`docs/reports/bench-history/runs/20261225T224939Z-Relay.Benchmarks.ByteEnqueueBenchmarks-5a28711-b0487762.json`](../../reports/bench-history/runs/20261225T224939Z-Relay.Benchmarks.ByteEnqueueBenchmarks-5a28711-b0487762.json) — A (+159/-0)
- [`docs/reports/bench-history/runs/20261225T230758Z-Relay.Benchmarks.ByteRingBufferBenchmarks-5a28711-09ddea3e.json`](../../reports/bench-history/runs/20261225T230758Z-Relay.Benchmarks.ByteRingBufferBenchmarks-5a28711-09ddea3e.json) — A (+635/-0)
- [`docs/reports/bench-history/runs/20261225T231022Z-Relay.Benchmarks.EnqueueBenchmarks-5a28711-526dd208.json`](../../reports/bench-history/runs/20261225T231022Z-Relay.Benchmarks.EnqueueBenchmarks-5a28711-526dd208.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261225T231130Z-Relay.Benchmarks.FilterSinkBenchmarks-5a28711-8296370f.json`](../../reports/bench-history/runs/20261225T231130Z-Relay.Benchmarks.FilterSinkBenchmarks-5a28711-8296370f.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261225T231803Z-Relay.Benchmarks.MpscBenchmarks-5a28711-620bd30f.json`](../../reports/bench-history/runs/20261225T231803Z-Relay.Benchmarks.MpscBenchmarks-5a28711-620bd30f.json) — A (+227/-0)
- [`docs/reports/bench-history/runs/20261225T232437Z-Relay.Benchmarks.MpscByteContentionBenchmarks-5a28711-dae36658.json`](../../reports/bench-history/runs/20261225T232437Z-Relay.Benchmarks.MpscByteContentionBenchmarks-5a28711-dae36658.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261225T234848Z-Relay.Benchmarks.MpscByteRingBufferBenchmarks-5a28711-e63d4c56.json`](../../reports/bench-history/runs/20261225T234848Z-Relay.Benchmarks.MpscByteRingBufferBenchmarks-5a28711-e63d4c56.json) — A (+839/-0)
- [`docs/reports/bench-history/runs/20261225T235309Z-Relay.Benchmarks.MpscContentionBenchmarks-5a28711-6be97ebd.json`](../../reports/bench-history/runs/20261225T235309Z-Relay.Benchmarks.MpscContentionBenchmarks-5a28711-6be97ebd.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T002431Z-Relay.Benchmarks.MpscSlotLayoutBenchmarks-5a28711-568d3872.json`](../../reports/bench-history/runs/20261226T002431Z-Relay.Benchmarks.MpscSlotLayoutBenchmarks-5a28711-568d3872.json) — A (+295/-0)
- [`docs/reports/bench-history/runs/20261226T002509Z-Relay.Benchmarks.MultiEnqueueBenchmarks-5a28711-49efcdbb.json`](../../reports/bench-history/runs/20261226T002509Z-Relay.Benchmarks.MultiEnqueueBenchmarks-5a28711-49efcdbb.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T002637Z-Relay.Benchmarks.MultiIsHealthyBenchmarks-5a28711-92098ef0.json`](../../reports/bench-history/runs/20261226T002637Z-Relay.Benchmarks.MultiIsHealthyBenchmarks-5a28711-92098ef0.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T002831Z-Relay.Benchmarks.PropagateBenchmarks-5a28711-ff113654.json`](../../reports/bench-history/runs/20261226T002831Z-Relay.Benchmarks.PropagateBenchmarks-5a28711-ff113654.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T003436Z-Relay.Benchmarks.QueuePipeThroughputBenchmarks-5a28711-de880f82.json`](../../reports/bench-history/runs/20261226T003436Z-Relay.Benchmarks.QueuePipeThroughputBenchmarks-5a28711-de880f82.json) — A (+227/-0)
- [`docs/reports/bench-history/runs/20261226T004044Z-Relay.Benchmarks.RingBufferBenchmarks-5a28711-18d10d8b.json`](../../reports/bench-history/runs/20261226T004044Z-Relay.Benchmarks.RingBufferBenchmarks-5a28711-18d10d8b.json) — A (+227/-0)
- [`docs/reports/bench-history/runs/20261226T004106Z-Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark-5a28711-e9959dfb.json`](../../reports/bench-history/runs/20261226T004106Z-Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark-5a28711-e9959dfb.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T004113Z-Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark-5a28711-f01eb3b1.json`](../../reports/bench-history/runs/20261226T004113Z-Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark-5a28711-f01eb3b1.json) — A (+74/-0)
- [`docs/reports/bench-history/runs/20261226T004135Z-Relay.Benchmarks.PacketSinks.ChainBenchmark-5a28711-4b08b64c.json`](../../reports/bench-history/runs/20261226T004135Z-Relay.Benchmarks.PacketSinks.ChainBenchmark-5a28711-4b08b64c.json) — A (+74/-0)
- [`docs/reports/bench-history/runs/20261226T004147Z-Relay.Benchmarks.PacketSinks.FileSinkBenchmark-5a28711-954339cd.json`](../../reports/bench-history/runs/20261226T004147Z-Relay.Benchmarks.PacketSinks.FileSinkBenchmark-5a28711-954339cd.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T004410Z-Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks-5a28711-bb8d6c38.json`](../../reports/bench-history/runs/20261226T004410Z-Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks-5a28711-bb8d6c38.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T004935Z-Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks-5a28711-ebf3f757.json`](../../reports/bench-history/runs/20261226T004935Z-Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks-5a28711-ebf3f757.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T005200Z-Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks-5a28711-9e32614a.json`](../../reports/bench-history/runs/20261226T005200Z-Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks-5a28711-9e32614a.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T005245Z-Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks-5a28711-151591d8.json`](../../reports/bench-history/runs/20261226T005245Z-Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks-5a28711-151591d8.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T005456Z-Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks-5a28711-698e4734.json`](../../reports/bench-history/runs/20261226T005456Z-Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks-5a28711-698e4734.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T005711Z-Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks-5a28711-a299633e.json`](../../reports/bench-history/runs/20261226T005711Z-Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks-5a28711-a299633e.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T005718Z-Relay.Benchmarks.PacketSinks.TcpSinkBenchmark-5a28711-96fc2e09.json`](../../reports/bench-history/runs/20261226T005718Z-Relay.Benchmarks.PacketSinks.TcpSinkBenchmark-5a28711-96fc2e09.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T005733Z-Relay.Benchmarks.Receivers.UdpReceiverBenchmark-5a28711-6eda3724.json`](../../reports/bench-history/runs/20261226T005733Z-Relay.Benchmarks.Receivers.UdpReceiverBenchmark-5a28711-6eda3724.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T005819Z-Relay.Benchmarks.Sinks.BatchSinkBenchmarks-5a28711-5019e155.json`](../../reports/bench-history/runs/20261226T005819Z-Relay.Benchmarks.Sinks.BatchSinkBenchmarks-5a28711-5019e155.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T005823Z-Relay.Benchmarks.Sinks.MmfSinkBenchmarks-5a28711-6d552716.json`](../../reports/bench-history/runs/20261226T005823Z-Relay.Benchmarks.Sinks.MmfSinkBenchmarks-5a28711-6d552716.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T005910Z-Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks-5a28711-ff5a9192.json`](../../reports/bench-history/runs/20261226T005910Z-Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks-5a28711-ff5a9192.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T005950Z-Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks-5a28711-69a7b51b.json`](../../reports/bench-history/runs/20261226T005950Z-Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks-5a28711-69a7b51b.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T010836Z-Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks-5a28711-4de07091.json`](../../reports/bench-history/runs/20261226T010836Z-Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks-5a28711-4de07091.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T010920Z-Relay.Benchmarks.Sinks.UdpSinkBenchmarks-5a28711-fbb92965.json`](../../reports/bench-history/runs/20261226T010920Z-Relay.Benchmarks.Sinks.UdpSinkBenchmarks-5a28711-fbb92965.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T011120Z-Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks-5a28711-c5f6132e.json`](../../reports/bench-history/runs/20261226T011120Z-Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks-5a28711-c5f6132e.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T011539Z-Relay.Benchmarks.ByteEnqueueBenchmarks-5a28711-4d341e2b.json`](../../reports/bench-history/runs/20261226T011539Z-Relay.Benchmarks.ByteEnqueueBenchmarks-5a28711-4d341e2b.json) — A (+159/-0)
- [`docs/reports/bench-history/runs/20261226T013432Z-Relay.Benchmarks.ByteRingBufferBenchmarks-5a28711-2be292a1.json`](../../reports/bench-history/runs/20261226T013432Z-Relay.Benchmarks.ByteRingBufferBenchmarks-5a28711-2be292a1.json) — A (+635/-0)
- [`docs/reports/bench-history/runs/20261226T013657Z-Relay.Benchmarks.EnqueueBenchmarks-5a28711-f0d88a5c.json`](../../reports/bench-history/runs/20261226T013657Z-Relay.Benchmarks.EnqueueBenchmarks-5a28711-f0d88a5c.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T013813Z-Relay.Benchmarks.FilterSinkBenchmarks-5a28711-6701e7d4.json`](../../reports/bench-history/runs/20261226T013813Z-Relay.Benchmarks.FilterSinkBenchmarks-5a28711-6701e7d4.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T014435Z-Relay.Benchmarks.MpscBenchmarks-5a28711-589f8158.json`](../../reports/bench-history/runs/20261226T014435Z-Relay.Benchmarks.MpscBenchmarks-5a28711-589f8158.json) — A (+227/-0)
- [`docs/reports/bench-history/runs/20261226T015117Z-Relay.Benchmarks.MpscByteContentionBenchmarks-5a28711-d14ec00b.json`](../../reports/bench-history/runs/20261226T015117Z-Relay.Benchmarks.MpscByteContentionBenchmarks-5a28711-d14ec00b.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T021330Z-Relay.Benchmarks.MpscByteRingBufferBenchmarks-5a28711-e719191a.json`](../../reports/bench-history/runs/20261226T021330Z-Relay.Benchmarks.MpscByteRingBufferBenchmarks-5a28711-e719191a.json) — A (+839/-0)
- [`docs/reports/bench-history/runs/20261226T021834Z-Relay.Benchmarks.MpscContentionBenchmarks-5a28711-5f6cdbd2.json`](../../reports/bench-history/runs/20261226T021834Z-Relay.Benchmarks.MpscContentionBenchmarks-5a28711-5f6cdbd2.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T024645Z-Relay.Benchmarks.MpscSlotLayoutBenchmarks-5a28711-d167e55a.json`](../../reports/bench-history/runs/20261226T024645Z-Relay.Benchmarks.MpscSlotLayoutBenchmarks-5a28711-d167e55a.json) — A (+295/-0)
- [`docs/reports/bench-history/runs/20261226T024801Z-Relay.Benchmarks.MultiEnqueueBenchmarks-5a28711-386654f5.json`](../../reports/bench-history/runs/20261226T024801Z-Relay.Benchmarks.MultiEnqueueBenchmarks-5a28711-386654f5.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T024934Z-Relay.Benchmarks.MultiIsHealthyBenchmarks-5a28711-e312e2ef.json`](../../reports/bench-history/runs/20261226T024934Z-Relay.Benchmarks.MultiIsHealthyBenchmarks-5a28711-e312e2ef.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T025253Z-Relay.Benchmarks.PropagateBenchmarks-5a28711-0705ae2a.json`](../../reports/bench-history/runs/20261226T025253Z-Relay.Benchmarks.PropagateBenchmarks-5a28711-0705ae2a.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T030013Z-Relay.Benchmarks.QueuePipeThroughputBenchmarks-5a28711-907c906a.json`](../../reports/bench-history/runs/20261226T030013Z-Relay.Benchmarks.QueuePipeThroughputBenchmarks-5a28711-907c906a.json) — A (+227/-0)
- [`docs/reports/bench-history/runs/20261226T030747Z-Relay.Benchmarks.RingBufferBenchmarks-5a28711-5234532b.json`](../../reports/bench-history/runs/20261226T030747Z-Relay.Benchmarks.RingBufferBenchmarks-5a28711-5234532b.json) — A (+227/-0)
- [`docs/reports/bench-history/runs/20261226T030820Z-Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark-5a28711-da5ac040.json`](../../reports/bench-history/runs/20261226T030820Z-Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark-5a28711-da5ac040.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T030826Z-Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark-5a28711-c90935bf.json`](../../reports/bench-history/runs/20261226T030826Z-Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark-5a28711-c90935bf.json) — A (+74/-0)
- [`docs/reports/bench-history/runs/20261226T030914Z-Relay.Benchmarks.PacketSinks.ChainBenchmark-5a28711-b696ca54.json`](../../reports/bench-history/runs/20261226T030914Z-Relay.Benchmarks.PacketSinks.ChainBenchmark-5a28711-b696ca54.json) — A (+74/-0)
- [`docs/reports/bench-history/runs/20261226T030920Z-Relay.Benchmarks.PacketSinks.FileSinkBenchmark-5a28711-18560683.json`](../../reports/bench-history/runs/20261226T030920Z-Relay.Benchmarks.PacketSinks.FileSinkBenchmark-5a28711-18560683.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T031030Z-Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks-5a28711-4021b212.json`](../../reports/bench-history/runs/20261226T031030Z-Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks-5a28711-4021b212.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T031451Z-Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks-5a28711-98ba03ee.json`](../../reports/bench-history/runs/20261226T031451Z-Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks-5a28711-98ba03ee.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T031540Z-Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks-5a28711-3dc56880.json`](../../reports/bench-history/runs/20261226T031540Z-Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks-5a28711-3dc56880.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T031622Z-Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks-5a28711-4357642e.json`](../../reports/bench-history/runs/20261226T031622Z-Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks-5a28711-4357642e.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T031815Z-Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks-5a28711-de5f30e5.json`](../../reports/bench-history/runs/20261226T031815Z-Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks-5a28711-de5f30e5.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T031959Z-Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks-5a28711-98b8b719.json`](../../reports/bench-history/runs/20261226T031959Z-Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks-5a28711-98b8b719.json) — A (+91/-0)
- [`docs/reports/bench-history/runs/20261226T032006Z-Relay.Benchmarks.PacketSinks.TcpSinkBenchmark-5a28711-abf6f5ff.json`](../../reports/bench-history/runs/20261226T032006Z-Relay.Benchmarks.PacketSinks.TcpSinkBenchmark-5a28711-abf6f5ff.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T032020Z-Relay.Benchmarks.Receivers.UdpReceiverBenchmark-5a28711-e0be75a9.json`](../../reports/bench-history/runs/20261226T032020Z-Relay.Benchmarks.Receivers.UdpReceiverBenchmark-5a28711-e0be75a9.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T032151Z-Relay.Benchmarks.Sinks.BatchSinkBenchmarks-5a28711-3448f10f.json`](../../reports/bench-history/runs/20261226T032151Z-Relay.Benchmarks.Sinks.BatchSinkBenchmarks-5a28711-3448f10f.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261226T032154Z-Relay.Benchmarks.Sinks.MmfSinkBenchmarks-5a28711-c860e291.json`](../../reports/bench-history/runs/20261226T032154Z-Relay.Benchmarks.Sinks.MmfSinkBenchmarks-5a28711-c860e291.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T032249Z-Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks-5a28711-812f0186.json`](../../reports/bench-history/runs/20261226T032249Z-Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks-5a28711-812f0186.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T032338Z-Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks-5a28711-0c272fe7.json`](../../reports/bench-history/runs/20261226T032338Z-Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks-5a28711-0c272fe7.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T032648Z-Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks-5a28711-3919d0f8.json`](../../reports/bench-history/runs/20261226T032648Z-Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks-5a28711-3919d0f8.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T032748Z-Relay.Benchmarks.Sinks.UdpSinkBenchmarks-5a28711-51fcf7dc.json`](../../reports/bench-history/runs/20261226T032748Z-Relay.Benchmarks.Sinks.UdpSinkBenchmarks-5a28711-51fcf7dc.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261226T032942Z-Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks-5a28711-9a5a262a.json`](../../reports/bench-history/runs/20261226T032942Z-Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks-5a28711-9a5a262a.json) — A (+57/-0)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+7/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+65/-7)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)
- [`docs/superpowers/plans/2026-12-25-s27-linux-cloud-bench.md`](../plans/2026-12-25-s27-linux-cloud-bench.md) — A (+86/-0)
- [`docs/text-specs/2026-12-25-s27-linux-cloud-bench.md`](../../text-specs/2026-12-25-s27-linux-cloud-bench.md) — A (+18/-0)

## Testes

_Sem testes adicionados ou modificados no range._

## Commits ↔ changelog

- **chore/261225-s27-linux-cloud-bench — 2026-12-26:** Linux cloud benchmark reference (S27): two `linux-cloud` rounds, 207 cases each, of `develop` at `5a28711`, and its [report](../../reports/2026-12-26-s27-linux-cloud-bench.md).
  - [`0c9c631`](https://github.com/brunomaida/Relay/commit/0c9c631acd2de2be7a807e35cbae4fca3f00aeac) docs(roadmap): register S27 linux cloud benchmark leaf
  - [`8ae4c57`](https://github.com/brunomaida/Relay/commit/8ae4c57d27851a186275914e6bb3d37a3124e7fd) docs(bench): add non-gated linux-cloud reference to the methodology
  - [`13a940c`](https://github.com/brunomaida/Relay/commit/13a940c4e9f22c8163ed65ac56669ec86e682969) docs(bench): pin the linux-cloud knobs and host description
  - [`ba67d20`](https://github.com/brunomaida/Relay/commit/ba67d206c4dc3bd13fe5ec7f79e1438029e24b8e) test(bench): archive linux-cloud round A1
  - [`8d2d0e4`](https://github.com/brunomaida/Relay/commit/8d2d0e4875a8610838443658383c19ad1fb55991) test(bench): archive linux-cloud round A2
  - [`ab7c13a`](https://github.com/brunomaida/Relay/commit/ab7c13add6aaee6e341d9cf3271a52f966070505) docs(bench): report the linux-cloud reference (S27 Task 1)
  - [`1535bc2`](https://github.com/brunomaida/Relay/commit/1535bc22ad5814e2630516397236199fdd8583ca) chore: regenerate docs index and roadmap data
  - [`2a06552`](https://github.com/brunomaida/Relay/commit/2a06552e89f2a9ebb888bba4cd6db8dded0da788) docs(bench): correct the S27 report and the linux-cloud archive rule
  - [`bd5dde7`](https://github.com/brunomaida/Relay/commit/bd5dde7986f3830f90779c1cbc41286f0fb9319d) docs(bench): state what the allocation data proves and give S27 its own phase
  - [`e1a2662`](https://github.com/brunomaida/Relay/commit/e1a266216b53eec62a6097183672368783fdaa6c) docs(bench): record the process check between the A1 parts (S27)
  - [`de7fcfc`](https://github.com/brunomaida/Relay/commit/de7fcfce7cd65f452d82bebd2dd7f977c2567409) docs(S27): commit the plan and request, align the fragment (S27 Task 2)
  - [`8355201`](https://github.com/brunomaida/Relay/commit/835520136ff28e021985b0893e543cd73ca7b3aa) chore: regenerate docs index and roadmap data
  - [`67aead7`](https://github.com/brunomaida/Relay/commit/67aead755b758727553f7dc2f4aeb21fb4c7be95) docs(S27): apply the review findings (S27 Task 2)
  - [`2d88c46`](https://github.com/brunomaida/Relay/commit/2d88c4607cccb3ef856d58a24c3f0d693b0b00ec) chore: regenerate docs index and roadmap data
  - [`d6c00fe`](https://github.com/brunomaida/Relay/commit/d6c00fe3f671cdb444316eaaa6029f09f4efea0f) docs(S27): align the plan and roadmap row with the sibling repositories (S27 Task 2)
  - [`d69cb61`](https://github.com/brunomaida/Relay/commit/d69cb61d3eeae7661bef5362fb0119fb143c6e88) chore: regenerate docs index and roadmap data
  - [`3858fd3`](https://github.com/brunomaida/Relay/commit/3858fd3efe20574edcb1d7cfce60e4f2069481cd) docs(S27): record the owner's design spec waiver (S27 Task 2)
- **chore/261225-s27-linux-cloud-bench — 2026-12-26:** `docs/bench-methodology.md` v2 adds the non-gated `linux-cloud` tag; the Windows gate is unchanged.
  - [`0c9c631`](https://github.com/brunomaida/Relay/commit/0c9c631acd2de2be7a807e35cbae4fca3f00aeac) docs(roadmap): register S27 linux cloud benchmark leaf
  - [`8ae4c57`](https://github.com/brunomaida/Relay/commit/8ae4c57d27851a186275914e6bb3d37a3124e7fd) docs(bench): add non-gated linux-cloud reference to the methodology
  - [`13a940c`](https://github.com/brunomaida/Relay/commit/13a940c4e9f22c8163ed65ac56669ec86e682969) docs(bench): pin the linux-cloud knobs and host description
  - [`ba67d20`](https://github.com/brunomaida/Relay/commit/ba67d206c4dc3bd13fe5ec7f79e1438029e24b8e) test(bench): archive linux-cloud round A1
  - [`8d2d0e4`](https://github.com/brunomaida/Relay/commit/8d2d0e4875a8610838443658383c19ad1fb55991) test(bench): archive linux-cloud round A2
  - [`ab7c13a`](https://github.com/brunomaida/Relay/commit/ab7c13add6aaee6e341d9cf3271a52f966070505) docs(bench): report the linux-cloud reference (S27 Task 1)
  - [`1535bc2`](https://github.com/brunomaida/Relay/commit/1535bc22ad5814e2630516397236199fdd8583ca) chore: regenerate docs index and roadmap data
  - [`2a06552`](https://github.com/brunomaida/Relay/commit/2a06552e89f2a9ebb888bba4cd6db8dded0da788) docs(bench): correct the S27 report and the linux-cloud archive rule
  - [`bd5dde7`](https://github.com/brunomaida/Relay/commit/bd5dde7986f3830f90779c1cbc41286f0fb9319d) docs(bench): state what the allocation data proves and give S27 its own phase
  - [`e1a2662`](https://github.com/brunomaida/Relay/commit/e1a266216b53eec62a6097183672368783fdaa6c) docs(bench): record the process check between the A1 parts (S27)
  - [`de7fcfc`](https://github.com/brunomaida/Relay/commit/de7fcfce7cd65f452d82bebd2dd7f977c2567409) docs(S27): commit the plan and request, align the fragment (S27 Task 2)
  - [`8355201`](https://github.com/brunomaida/Relay/commit/835520136ff28e021985b0893e543cd73ca7b3aa) chore: regenerate docs index and roadmap data
  - [`67aead7`](https://github.com/brunomaida/Relay/commit/67aead755b758727553f7dc2f4aeb21fb4c7be95) docs(S27): apply the review findings (S27 Task 2)
  - [`2d88c46`](https://github.com/brunomaida/Relay/commit/2d88c4607cccb3ef856d58a24c3f0d693b0b00ec) chore: regenerate docs index and roadmap data
  - [`d6c00fe`](https://github.com/brunomaida/Relay/commit/d6c00fe3f671cdb444316eaaa6029f09f4efea0f) docs(S27): align the plan and roadmap row with the sibling repositories (S27 Task 2)
  - [`d69cb61`](https://github.com/brunomaida/Relay/commit/d69cb61d3eeae7661bef5362fb0119fb143c6e88) chore: regenerate docs index and roadmap data
  - [`3858fd3`](https://github.com/brunomaida/Relay/commit/3858fd3efe20574edcb1d7cfce60e4f2069481cd) docs(S27): record the owner's design spec waiver (S27 Task 2)
- **chore/261225-s27-linux-cloud-bench — 2026-12-26:** N/A: data and docs only, no source change. The measured Linux numbers are in the report.
  - [`0c9c631`](https://github.com/brunomaida/Relay/commit/0c9c631acd2de2be7a807e35cbae4fca3f00aeac) docs(roadmap): register S27 linux cloud benchmark leaf
  - [`8ae4c57`](https://github.com/brunomaida/Relay/commit/8ae4c57d27851a186275914e6bb3d37a3124e7fd) docs(bench): add non-gated linux-cloud reference to the methodology
  - [`13a940c`](https://github.com/brunomaida/Relay/commit/13a940c4e9f22c8163ed65ac56669ec86e682969) docs(bench): pin the linux-cloud knobs and host description
  - [`ba67d20`](https://github.com/brunomaida/Relay/commit/ba67d206c4dc3bd13fe5ec7f79e1438029e24b8e) test(bench): archive linux-cloud round A1
  - [`8d2d0e4`](https://github.com/brunomaida/Relay/commit/8d2d0e4875a8610838443658383c19ad1fb55991) test(bench): archive linux-cloud round A2
  - [`ab7c13a`](https://github.com/brunomaida/Relay/commit/ab7c13add6aaee6e341d9cf3271a52f966070505) docs(bench): report the linux-cloud reference (S27 Task 1)
  - [`1535bc2`](https://github.com/brunomaida/Relay/commit/1535bc22ad5814e2630516397236199fdd8583ca) chore: regenerate docs index and roadmap data
  - [`2a06552`](https://github.com/brunomaida/Relay/commit/2a06552e89f2a9ebb888bba4cd6db8dded0da788) docs(bench): correct the S27 report and the linux-cloud archive rule
  - [`bd5dde7`](https://github.com/brunomaida/Relay/commit/bd5dde7986f3830f90779c1cbc41286f0fb9319d) docs(bench): state what the allocation data proves and give S27 its own phase
  - [`e1a2662`](https://github.com/brunomaida/Relay/commit/e1a266216b53eec62a6097183672368783fdaa6c) docs(bench): record the process check between the A1 parts (S27)
  - [`de7fcfc`](https://github.com/brunomaida/Relay/commit/de7fcfce7cd65f452d82bebd2dd7f977c2567409) docs(S27): commit the plan and request, align the fragment (S27 Task 2)
  - [`8355201`](https://github.com/brunomaida/Relay/commit/835520136ff28e021985b0893e543cd73ca7b3aa) chore: regenerate docs index and roadmap data
  - [`67aead7`](https://github.com/brunomaida/Relay/commit/67aead755b758727553f7dc2f4aeb21fb4c7be95) docs(S27): apply the review findings (S27 Task 2)
  - [`2d88c46`](https://github.com/brunomaida/Relay/commit/2d88c4607cccb3ef856d58a24c3f0d693b0b00ec) chore: regenerate docs index and roadmap data
  - [`d6c00fe`](https://github.com/brunomaida/Relay/commit/d6c00fe3f671cdb444316eaaa6029f09f4efea0f) docs(S27): align the plan and roadmap row with the sibling repositories (S27 Task 2)
  - [`d69cb61`](https://github.com/brunomaida/Relay/commit/d69cb61d3eeae7661bef5362fb0119fb143c6e88) chore: regenerate docs index and roadmap data
  - [`3858fd3`](https://github.com/brunomaida/Relay/commit/3858fd3efe20574edcb1d7cfce60e4f2069481cd) docs(S27): record the owner's design spec waiver (S27 Task 2)

### Todos os commits

- [`0c9c631`](https://github.com/brunomaida/Relay/commit/0c9c631acd2de2be7a807e35cbae4fca3f00aeac) docs(roadmap): register S27 linux cloud benchmark leaf
- [`8ae4c57`](https://github.com/brunomaida/Relay/commit/8ae4c57d27851a186275914e6bb3d37a3124e7fd) docs(bench): add non-gated linux-cloud reference to the methodology
- [`13a940c`](https://github.com/brunomaida/Relay/commit/13a940c4e9f22c8163ed65ac56669ec86e682969) docs(bench): pin the linux-cloud knobs and host description
- [`ba67d20`](https://github.com/brunomaida/Relay/commit/ba67d206c4dc3bd13fe5ec7f79e1438029e24b8e) test(bench): archive linux-cloud round A1
- [`8d2d0e4`](https://github.com/brunomaida/Relay/commit/8d2d0e4875a8610838443658383c19ad1fb55991) test(bench): archive linux-cloud round A2
- [`ab7c13a`](https://github.com/brunomaida/Relay/commit/ab7c13add6aaee6e341d9cf3271a52f966070505) docs(bench): report the linux-cloud reference (S27 Task 1)
- [`1535bc2`](https://github.com/brunomaida/Relay/commit/1535bc22ad5814e2630516397236199fdd8583ca) chore: regenerate docs index and roadmap data
- [`2a06552`](https://github.com/brunomaida/Relay/commit/2a06552e89f2a9ebb888bba4cd6db8dded0da788) docs(bench): correct the S27 report and the linux-cloud archive rule
- [`bd5dde7`](https://github.com/brunomaida/Relay/commit/bd5dde7986f3830f90779c1cbc41286f0fb9319d) docs(bench): state what the allocation data proves and give S27 its own phase
- [`e1a2662`](https://github.com/brunomaida/Relay/commit/e1a266216b53eec62a6097183672368783fdaa6c) docs(bench): record the process check between the A1 parts (S27)
- [`de7fcfc`](https://github.com/brunomaida/Relay/commit/de7fcfce7cd65f452d82bebd2dd7f977c2567409) docs(S27): commit the plan and request, align the fragment (S27 Task 2)
- [`8355201`](https://github.com/brunomaida/Relay/commit/835520136ff28e021985b0893e543cd73ca7b3aa) chore: regenerate docs index and roadmap data
- [`67aead7`](https://github.com/brunomaida/Relay/commit/67aead755b758727553f7dc2f4aeb21fb4c7be95) docs(S27): apply the review findings (S27 Task 2)
- [`2d88c46`](https://github.com/brunomaida/Relay/commit/2d88c4607cccb3ef856d58a24c3f0d693b0b00ec) chore: regenerate docs index and roadmap data
- [`d6c00fe`](https://github.com/brunomaida/Relay/commit/d6c00fe3f671cdb444316eaaa6029f09f4efea0f) docs(S27): align the plan and roadmap row with the sibling repositories (S27 Task 2)
- [`d69cb61`](https://github.com/brunomaida/Relay/commit/d69cb61d3eeae7661bef5362fb0119fb143c6e88) chore: regenerate docs index and roadmap data
- [`3858fd3`](https://github.com/brunomaida/Relay/commit/3858fd3efe20574edcb1d7cfce60e4f2069481cd) docs(S27): record the owner's design spec waiver (S27 Task 2)

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
