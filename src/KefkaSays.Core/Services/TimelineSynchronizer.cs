using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class TimelineSynchronizer
{
    private readonly TimelineConfig _config;
    private readonly IReadOnlyDictionary<string, InputSyncWindow> _syncWindows;
    private TimeSpan _totalCorrection;

    public TimelineSynchronizer(TimelineConfig config)
    {
        _config = config;
        _syncWindows = BuildSyncWindows(config);
    }

    public TimeSpan CalculateCorrection(InputConfig input, int earliestOrderForEnableAt, TimeSpan observedLogicalTime)
    {
        if (!_config.Sync.Enabled || input.Order != earliestOrderForEnableAt)
        {
            return TimeSpan.Zero;
        }

        var syncWindow = _syncWindows[input.Id];
        if (observedLogicalTime < syncWindow.Anchor)
        {
            return TimeSpan.Zero;
        }

        if (observedLogicalTime >= syncWindow.Anchor && observedLogicalTime <= syncWindow.LatestExpected)
        {
            return TimeSpan.Zero;
        }

        var desired = syncWindow.LatestExpected - observedLogicalTime;

        var clamped = Clamp(
            desired,
            TimeSpan.FromSeconds(-_config.Sync.MaxCorrectionPerInputSeconds),
            TimeSpan.FromSeconds(_config.Sync.MaxCorrectionPerInputSeconds));

        var remainingPositive = TimeSpan.FromSeconds(_config.Sync.MaxTotalCorrectionSeconds) - _totalCorrection;
        var remainingNegative = TimeSpan.FromSeconds(-_config.Sync.MaxTotalCorrectionSeconds) - _totalCorrection;
        clamped = Clamp(clamped, remainingNegative, remainingPositive);
        _totalCorrection += clamped;
        return clamped;
    }

    public bool IsInputOverdue(InputConfig input, TimeSpan observedLogicalTime)
    {
        return _syncWindows.TryGetValue(input.Id, out var syncWindow) &&
            observedLogicalTime > syncWindow.LatestExpected;
    }

    public TimeSpan GetSyncAnchor(InputConfig input) => _syncWindows[input.Id].Anchor;

    public void Reset()
    {
        _totalCorrection = TimeSpan.Zero;
    }

    private static TimeSpan Clamp(TimeSpan value, TimeSpan min, TimeSpan max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    private static IReadOnlyDictionary<string, InputSyncWindow> BuildSyncWindows(TimelineConfig config)
    {
        return config.Mechanics
            .SelectMany(mechanic => mechanic.Inputs.Select(input =>
            {
                var anchor = TimelineTime.Parse(input.EnableAt);
                var latestExpected = GetLatestExpectedTime(config, mechanic, anchor);
                return KeyValuePair.Create(input.Id, new InputSyncWindow(anchor, latestExpected));
            }))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.OrdinalIgnoreCase);
    }

    private static TimeSpan GetLatestExpectedTime(TimelineConfig config, MechanicConfig mechanic, TimeSpan anchor)
    {
        if (mechanic.Start is not null &&
            TimelineTime.Parse(mechanic.Start) == anchor &&
            mechanic.Resolve is not null)
        {
            return TimelineTime.Parse(mechanic.Resolve);
        }

        return anchor + TimeSpan.FromSeconds(config.Sync.MaxInputDelaySeconds);
    }

    private sealed record InputSyncWindow(TimeSpan Anchor, TimeSpan LatestExpected);
}
