using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class TimelineSynchronizer
{
    private readonly TimelineConfig _config;
    private TimeSpan _totalCorrection;

    public TimelineSynchronizer(TimelineConfig config)
    {
        _config = config;
    }

    public TimeSpan CalculateCorrection(InputConfig input, int earliestOrderForEnableAt, TimeSpan observedLogicalTime)
    {
        if (!_config.Sync.Enabled || input.Order != earliestOrderForEnableAt)
        {
            return TimeSpan.Zero;
        }

        var anchor = TimelineTime.Parse(input.EnableAt);
        var maxDelayEnd = anchor + TimeSpan.FromSeconds(_config.Sync.MaxInputDelaySeconds);
        if (observedLogicalTime >= anchor && observedLogicalTime <= maxDelayEnd)
        {
            return TimeSpan.Zero;
        }

        var desired = observedLogicalTime < anchor
            ? anchor - observedLogicalTime
            : maxDelayEnd - observedLogicalTime;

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
}
