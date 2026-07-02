using System.Text.Json;
using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class SessionReplayService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly TimelineConfigLoader _loader = new();

    public async Task<ReplayResult> ReplayAsync(string sessionDirectory, CancellationToken cancellationToken = default)
    {
        var config = await _loader.LoadAsync(Path.Combine(sessionDirectory, "config.snapshot.jsonc"), cancellationToken);
        var state = new FightState();
        var events = new List<SessionLogEvent>();

        foreach (var line in await File.ReadAllLinesAsync(Path.Combine(sessionDirectory, "session.jsonl"), cancellationToken))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var logEvent = JsonSerializer.Deserialize<SessionLogEvent>(line, JsonOptions);
            if (logEvent is null)
            {
                continue;
            }

            events.Add(logEvent);
            if (logEvent.EventType == "InputAccepted")
            {
                var payload = logEvent.Payload.Deserialize<AcceptedInputLogPayload>(JsonOptions)!;
                state.Accept(new AcceptedInput(
                    payload.InputId,
                    payload.Value,
                    payload.Side,
                    payload.Source,
                    TimeSpan.FromMilliseconds(payload.LogicalTimeMs)));
            }
        }

        var evaluator = new OutputRuleEvaluator(config);
        var outputs = config.Outputs.ToDictionary(
            output => output.Id,
            output => evaluator.Evaluate(output, state).Lines,
            StringComparer.OrdinalIgnoreCase);
        return new ReplayResult(config, state, outputs, events);
    }
}

public sealed record ReplayResult(
    TimelineConfig Config,
    FightState FinalState,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Outputs,
    IReadOnlyList<SessionLogEvent> Events);
