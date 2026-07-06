using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class AutoResetService
{
    private static readonly TimeSpan EarlyInputIdleThreshold = TimeSpan.FromSeconds(30);
    private readonly TimelineConfig _config;
    private readonly TimeSpan _timelineResetAt;
    private int _trackedInputCount;
    private TimeSpan _trackedInputCountChangedAt;

    public AutoResetService(TimelineConfig config)
    {
        _config = config;
        _timelineResetAt = CalculateTimelineResetAt(config);
    }

    public AutoResetDecision Evaluate(
        TimeSpan logicalTime,
        TimeSpan monotonicTime,
        ClockState clockState,
        FightState state)
    {
        if (clockState != ClockState.Running || !state.HasStarted)
        {
            ResetEarlyInputTracker(monotonicTime);
            return AutoResetDecision.NoReset;
        }

        if (logicalTime > _timelineResetAt)
        {
            return new AutoResetDecision(true, AutoResetReason.TimelineComplete);
        }

        var inputCount = state.Inputs.Count;
        TrackInputCount(inputCount, monotonicTime);
        if (inputCount is 1 or 2)
        {
            if (monotonicTime - _trackedInputCountChangedAt > EarlyInputIdleThreshold)
            {
                return new AutoResetDecision(true, AutoResetReason.EarlyInputIdle);
            }
        }
        else if (inputCount == 0)
        {
            ResetEarlyInputTracker(monotonicTime);
        }

        return AutoResetDecision.NoReset;
    }

    private void TrackInputCount(int inputCount, TimeSpan monotonicTime)
    {
        if (_trackedInputCount == inputCount)
        {
            return;
        }

        _trackedInputCount = inputCount;
        _trackedInputCountChangedAt = monotonicTime;
    }

    private void ResetEarlyInputTracker(TimeSpan monotonicTime)
    {
        _trackedInputCount = 0;
        _trackedInputCountChangedAt = monotonicTime;
    }

    private static TimeSpan CalculateTimelineResetAt(TimelineConfig config)
    {
        var mechanicEnd = config.Mechanics
            .Select(mechanic => mechanic.Resolve ?? mechanic.At ?? mechanic.Start)
            .Where(time => !string.IsNullOrWhiteSpace(time))
            .Select(time => TimelineTime.Parse(time!))
            .DefaultIfEmpty(TimelineTime.Parse(config.Clock.InitialTime))
            .Max() + TimeSpan.FromSeconds(
                config.Display.MechanicKeepAfterSeconds +
                config.Display.MechanicIdleKeepAfterSeconds);

        var outputEnd = config.Outputs
            .Select(output => output.Resolve ?? output.At ?? output.Start)
            .Where(time => !string.IsNullOrWhiteSpace(time))
            .Select(time => TimelineTime.Parse(time!))
            .DefaultIfEmpty(TimelineTime.Parse(config.Clock.InitialTime))
            .Max() + TimeSpan.FromSeconds(config.Display.OutputKeepAfterSeconds);

        return mechanicEnd > outputEnd ? mechanicEnd : outputEnd;
    }
}
