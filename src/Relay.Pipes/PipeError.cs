using System;
using Prim.Time;

namespace Relay.Pipes;

/// <summary>A failure and the <see cref="HfClock"/> tick at which it was caught.</summary>
internal sealed record PipeError(Exception Exception, long Ticks);
