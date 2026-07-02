using System.Text.Json;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Models;

public sealed record SessionLogEvent(
    long Sequence,
    string EventType,
    DateTimeOffset UtcTime,
    long MonotonicMs,
    long TimelineMs,
    ClockState ClockState,
    JsonElement Payload);

public sealed record AcceptedInputLogPayload(
    string InputId,
    string Value,
    InputSide Side,
    InputSource Source,
    long LogicalTimeMs);

public sealed record StateSnapshotPayload(IReadOnlyDictionary<string, string> Inputs);
