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
            var target = TimelineTime.Parse(output.At);
            var showAt = target - TimeSpan.FromSeconds(_config.Display.OutputShowBeforeSeconds);
            var hideAt = target + TimeSpan.FromSeconds(_config.Display.OutputKeepAfterSeconds);
            if (logicalTime < showAt || logicalTime > hideAt)
            {
                continue;
            }

            var triggeredNow = false;
            if (logicalTime >= target && _triggered.Add(output.Id))
            {
                triggeredNow = true;
            }

            visible.Add(new OutputDisplayState(
                output.Id,
                target,
                CalculateProgress(logicalTime, showAt, target),
                GetPhase(logicalTime, target),
                triggeredNow,
                GetBuffs(output),
                _evaluator.Evaluate(output, state).Lines));
        }

        return visible;
    }

    public void Reset() => _triggered.Clear();

    private IReadOnlyList<OutputBuffIconState> GetBuffs(OutputConfig output)
    {
        return output.Buffs
            .Where(buffId => _config.BuffIcons.ContainsKey(buffId))
            .Select(buffId => new OutputBuffIconState(buffId, _config.BuffIcons[buffId]))
            .ToList();
    }

    private static DisplayPhase GetPhase(TimeSpan logicalTime, TimeSpan target)
    {
        if (logicalTime < target)
        {
            return DisplayPhase.Upcoming;
        }

        return logicalTime < target + TimeSpan.FromSeconds(1)
            ? DisplayPhase.Current
            : DisplayPhase.Past;
    }

    private static double CalculateProgress(TimeSpan logicalTime, TimeSpan showAt, TimeSpan target)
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
}
