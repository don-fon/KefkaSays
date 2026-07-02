using System.Diagnostics;
using System.Text.Json;
using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class SessionLogWriter : IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly StreamWriter _writer;
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private long _sequence;

    private SessionLogWriter(string sessionDirectory, StreamWriter writer)
    {
        SessionDirectory = sessionDirectory;
        _writer = writer;
    }

    public string SessionDirectory { get; }

    public string SessionLogPath => Path.Combine(SessionDirectory, "session.jsonl");

    public static async Task<SessionLogWriter> CreateAsync(
        string sessionsRoot,
        string configPath,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(sessionsRoot);
        var sessionDirectory = Path.Combine(
            sessionsRoot,
            DateTimeOffset.UtcNow.ToString("yyyyMMddTHHmmssfffZ"));
        Directory.CreateDirectory(sessionDirectory);
        Directory.CreateDirectory(Path.Combine(sessionDirectory, "Screenshots"));
        File.Copy(configPath, Path.Combine(sessionDirectory, "config.snapshot.jsonc"), overwrite: false);

        var stream = new FileStream(Path.Combine(sessionDirectory, "session.jsonl"), FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite);
        var writer = new SessionLogWriter(sessionDirectory, new StreamWriter(stream));
        await writer.WriteAsync("SessionStarted", TimeSpan.Zero, ClockState.Armed, new { }, cancellationToken);
        return writer;
    }

    public Task WriteAcceptedInputAsync(AcceptedInput input, ClockState clockState, CancellationToken cancellationToken = default)
    {
        var payload = new AcceptedInputLogPayload(
            input.InputId,
            input.Value,
            input.Side,
            input.Source,
            (long)input.LogicalTime.TotalMilliseconds);
        return WriteAsync("InputAccepted", input.LogicalTime, clockState, payload, cancellationToken);
    }

    public Task WriteStateSnapshotAsync(FightState state, TimeSpan timeline, ClockState clockState, CancellationToken cancellationToken = default)
    {
        var payload = new StateSnapshotPayload(state.Inputs.ToDictionary(pair => pair.Key, pair => pair.Value.Value));
        return WriteAsync("StateSnapshot", timeline, clockState, payload, cancellationToken);
    }

    public Task WriteSessionEndedAsync(TimeSpan timeline, ClockState clockState, CancellationToken cancellationToken = default) =>
        WriteAsync("SessionEnded", timeline, clockState, new { }, cancellationToken);

    public async Task WriteUnhandledExceptionAsync(Exception exception, FightState state, TimeSpan timeline, ClockState clockState, CancellationToken cancellationToken = default)
    {
        await WriteAsync(
            "UnhandledException",
            timeline,
            clockState,
            new
            {
                exception = exception.ToString(),
                state = state.Inputs.ToDictionary(pair => pair.Key, pair => pair.Value.Value)
            },
            cancellationToken);
        await _writer.FlushAsync(cancellationToken);
    }

    public async Task WriteAsync(
        string eventType,
        TimeSpan timeline,
        ClockState clockState,
        object payload,
        CancellationToken cancellationToken = default)
    {
        var payloadElement = JsonSerializer.SerializeToElement(payload, JsonOptions);
        var logEvent = new SessionLogEvent(
            ++_sequence,
            eventType,
            DateTimeOffset.UtcNow,
            _stopwatch.ElapsedMilliseconds,
            (long)timeline.TotalMilliseconds,
            clockState,
            payloadElement);

        await _writer.WriteLineAsync(JsonSerializer.Serialize(logEvent, JsonOptions).AsMemory(), cancellationToken);
        if (eventType is "SessionStarted" or "InputAccepted" or "SessionEnded")
        {
            await _writer.FlushAsync(cancellationToken);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _writer.FlushAsync();
        await _writer.DisposeAsync();
    }
}
