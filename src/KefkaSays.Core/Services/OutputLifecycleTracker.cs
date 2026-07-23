using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class OutputLifecycleTracker
{
    private readonly TimelineConfig _config;
    private readonly OutputRuleEvaluator _evaluator;
    private readonly HashSet<string> _triggered = new(StringComparer.OrdinalIgnoreCase);

    public OutputLifecycleTracker(TimelineConfig config, OutputRuleEvaluator evaluator)
    {
        _config = config;
        _evaluator = evaluator;
    }

    public IReadOnlyList<OutputDisplayState> GetVisibleOutputs(TimeSpan logicalTime, FightState state)
    {
        var visible = new List<OutputDisplayState>();
        foreach (var output in _config.Outputs)
        {
            var display = output.At is not null
                ? CreateInstantOutput(output, logicalTime, state)
                : CreateSpanOutput(output, logicalTime, state);
            if (display is not null)
            {
                visible.Add(display);
            }
        }

        return visible
            .OrderBy(output => GetDisplayPriority(output.Phase))
            .ThenBy(output => Math.Abs((output.TargetTime - logicalTime).TotalMilliseconds))
            .ThenBy(output => output.TargetTime)
            .Take(_config.Display.MaxCardsPerRegion)
            .OrderBy(output => output.TargetTime)
            .ToList();
    }

    public void Reset() => _triggered.Clear();

    private OutputDisplayState? CreateInstantOutput(OutputConfig output, TimeSpan logicalTime, FightState state)
    {
        var target = TimelineTime.Parse(output.At!);
        var showAt = target - TimeSpan.FromSeconds(_config.Display.OutputShowBeforeSeconds);
        var hideAt = target + TimeSpan.FromSeconds(_config.Display.OutputKeepAfterSeconds);
        if (logicalTime < showAt || logicalTime > hideAt)
        {
            return null;
        }

        var triggeredNow = false;
        if (logicalTime >= GetTtsTriggerTime(target) && _triggered.Add(output.Id))
        {
            triggeredNow = true;
        }

        return new OutputDisplayState(
            output.Id,
            output.Title,
            false,
            null,
            target,
            CalculateCountdownProgress(logicalTime, showAt, target),
            GetInstantPhase(logicalTime, target),
            triggeredNow,
            GetBuffs(output),
            _evaluator.Evaluate(output, state).LineItems);
    }

    private OutputDisplayState? CreateSpanOutput(OutputConfig output, TimeSpan logicalTime, FightState state)
    {
        var start = TimelineTime.Parse(output.Start!);
        var resolve = TimelineTime.Parse(output.Resolve!);
        var showAt = start - TimeSpan.FromSeconds(_config.Display.OutputShowBeforeSeconds);
        var hideAt = resolve + TimeSpan.FromSeconds(_config.Display.OutputKeepAfterSeconds);
        if (logicalTime < showAt || logicalTime > hideAt)
        {
            return null;
        }

        var triggeredNow = false;
        if (logicalTime >= GetTtsTriggerTime(resolve) && _triggered.Add(output.Id))
        {
            triggeredNow = true;
        }

        return new OutputDisplayState(
            output.Id,
            output.Title,
            true,
            start,
            resolve,
            CalculateSpanProgress(logicalTime, start, resolve),
            GetSpanPhase(logicalTime, start, resolve),
            triggeredNow,
            GetBuffs(output),
            _evaluator.Evaluate(output, state).LineItems);
    }

    private IReadOnlyList<OutputBuffIconState> GetBuffs(OutputConfig output)
    {
        return output.Buffs
            .Where(buffId => _config.BuffIcons.ContainsKey(buffId))
            .Select(buffId => new OutputBuffIconState(buffId, _config.BuffIcons[buffId]))
            .ToList();
    }

    private TimeSpan GetTtsTriggerTime(TimeSpan target) =>
        target - TimeSpan.FromSeconds(_config.Tts.CountdownSeconds);

    private static DisplayPhase GetInstantPhase(TimeSpan logicalTime, TimeSpan target)
    {
        if (logicalTime < target)
        {
            return DisplayPhase.Upcoming;
        }

        return logicalTime < target + TimeSpan.FromSeconds(1)
            ? DisplayPhase.Current
            : DisplayPhase.Past;
    }

    private static int GetDisplayPriority(DisplayPhase phase) => phase switch
    {
        DisplayPhase.Current => 0,
        DisplayPhase.Upcoming => 1,
        DisplayPhase.Past => 2,
        _ => 3
    };

    private static DisplayPhase GetSpanPhase(TimeSpan logicalTime, TimeSpan start, TimeSpan resolve)
    {
        if (logicalTime < start)
        {
            return DisplayPhase.Upcoming;
        }

        return logicalTime < resolve
            ? DisplayPhase.Current
            : DisplayPhase.Past;
    }

    private static double CalculateCountdownProgress(TimeSpan logicalTime, TimeSpan showAt, TimeSpan target)
    {
        if (logicalTime >= target)
        {
            return 0;
        }

        var total = (target - showAt).TotalMilliseconds;
        if (total <= 0)
        {
            return 0;
        }

        return Math.Clamp((target - logicalTime).TotalMilliseconds / total, 0, 1);
    }

    private static double CalculateSpanProgress(TimeSpan logicalTime, TimeSpan start, TimeSpan resolve)
    {
        if (logicalTime <= start)
        {
            return 0;
        }

        if (logicalTime >= resolve)
        {
            return 1;
        }

        var total = (resolve - start).TotalMilliseconds;
        if (total <= 0)
        {
            return 1;
        }

        return Math.Clamp((logicalTime - start).TotalMilliseconds / total, 0, 1);
    }
}
