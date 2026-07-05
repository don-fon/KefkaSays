using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class AutoResetService
{
    private static readonly TimeSpan EarlyInputIdleThreshold = TimeSpan.FromSeconds(30);
    private readonly TimelineConfig _config;
    private readonly TimeSpan _timelineResetAt;

    public AutoResetService(TimelineConfig config)
    {
        _config = config;
        _timelineResetAt = CalculateTimelineResetAt(config);
    }

    public AutoResetDecision Evaluate(TimeSpan logicalTime, ClockState clockState, FightState state)
    {
        if (clockState != ClockState.Running || !state.HasStarted)
        {
            return AutoResetDecision.NoReset;
        }

        if (logicalTime > _timelineResetAt)
        {
            return new AutoResetDecision(true, AutoResetReason.TimelineComplete);
        }

        var inputCount = state.Inputs.Count;
        if (inputCount is 1 or 2)
        {
            var latestInput = state.Inputs.Values.Max(input => input.LogicalTime);
            if (logicalTime - latestInput > EarlyInputIdleThreshold)
            {
                return new AutoResetDecision(true, AutoResetReason.EarlyInputIdle);
            }
        }

        return AutoResetDecision.NoReset;
    }

    private static TimeSpan CalculateTimelineResetAt(TimelineConfig config)
    {
        var mechanicEnd = config.Mechanics
            .Select(mechanic => mechanic.Resolve ?? mechanic.At ?? mechanic.Start)
            .Where(time => !string.IsNullOrWhiteSpace(time))
            .Select(time => TimelineTime.Parse(time!))
            .DefaultIfEmpty(TimelineTime.Parse(config.Clock.InitialTime))
            .Max() + TimeSpan.FromSeconds(config.Display.MechanicKeepAfterSeconds);

        var outputEnd = config.Outputs
            .Select(output => output.Resolve ?? output.At ?? output.Start)
            .Where(time => !string.IsNullOrWhiteSpace(time))
            .Select(time => TimelineTime.Parse(time!))
            .DefaultIfEmpty(TimelineTime.Parse(config.Clock.InitialTime))
            .Max() + TimeSpan.FromSeconds(config.Display.OutputKeepAfterSeconds);

        return mechanicEnd > outputEnd ? mechanicEnd : outputEnd;
    }
}
