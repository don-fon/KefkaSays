using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class InputCoordinator
{
    private readonly TimelineConfig _config;
    private readonly IFightClock _clock;
    private readonly TimelineSynchronizer _synchronizer;
    private readonly FightState _state;
    private readonly IReadOnlyDictionary<int, InputConfig> _inputsByOrder;
    private readonly IReadOnlyDictionary<string, int> _earliestOrderByEnableAt;

    public InputCoordinator(TimelineConfig config, IFightClock clock, TimelineSynchronizer synchronizer, FightState? state = null)
    {
        _config = config;
        _clock = clock;
        _synchronizer = synchronizer;
        _state = state ?? new FightState();
        _inputsByOrder = config.Inputs.ToDictionary(input => input.Order);
        _earliestOrderByEnableAt = config.Inputs
            .GroupBy(input => input.EnableAt, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Min(input => input.Order), StringComparer.OrdinalIgnoreCase);
    }

    public FightState State => _state;

    public InputConfig? CurrentInput
    {
        get
        {
            var logicalTime = _clock.LogicalTime;
            return _inputsByOrder.Values
                .Where(input => !_state.HasInput(input.Id))
                .Where(input => GetAvailableAt(input) <= logicalTime)
                .OrderBy(input => input.Order)
                .FirstOrDefault();
        }
    }

    public InputSubmissionResult SubmitInput(InputSide side, InputSource source)
    {
        var input = CurrentInput;
        if (input is null)
        {
            return InputSubmissionResult.Rejected("No enabled input is currently active.");
        }

        var logicalTime = _clock.LogicalTime;
        var option = side == InputSide.Left ? input.Left : input.Right;
        var accepted = new AcceptedInput(input.Id, option.Value, side, source, logicalTime);
        var isFirstInput = !_state.HasStarted;

        _state.Accept(accepted);

        TimeSpan? correction = null;
        if (isFirstInput)
        {
            _clock.Start();
            FastForwardEarlyInput(input, logicalTime);
        }
        else
        {
            if (FastForwardEarlyInput(input, logicalTime))
            {
                correction = _synchronizer.GetSyncAnchor(input) - logicalTime;
            }
            else
            {
                var calculated = _synchronizer.CalculateCorrection(input, _earliestOrderByEnableAt[input.EnableAt], logicalTime);
                if (calculated != TimeSpan.Zero)
                {
                    _clock.ScheduleCorrection(calculated);
                    correction = calculated;
                }
            }
        }

        _clock.ReleaseHold();
        return InputSubmissionResult.AcceptedResult(accepted, correction);
    }

    private bool FastForwardEarlyInput(InputConfig input, TimeSpan observedLogicalTime)
    {
        var anchor = _synchronizer.GetSyncAnchor(input);
        if (observedLogicalTime >= anchor)
        {
            return false;
        }

        _clock.ReleaseHold();
        _clock.FastForwardTo(anchor);
        return true;
    }

    public void DelayClockForMissingCurrentInput()
    {
        if (_clock.State != ClockState.Running)
        {
            return;
        }

        var input = CurrentInput;
        if (input is null)
        {
            _clock.ReleaseHold();
            return;
        }

        var logicalTime = _clock.LogicalTime;
        if (_synchronizer.IsInputOverdue(input, logicalTime))
        {
            _clock.HoldAt(logicalTime);
        }
        else
        {
            _clock.ReleaseHold();
        }
    }

    public void Reset()
    {
        _state.Reset();
        _synchronizer.Reset();
        _clock.Reset();
    }

    private static TimeSpan GetAvailableAt(InputConfig input)
    {
        var enableAt = TimelineTime.Parse(input.EnableAt);
        var earlyWindow = TimeSpan.FromSeconds(Math.Max(0, input.EarlyEnableSeconds));
        return enableAt - earlyWindow;
    }
}
