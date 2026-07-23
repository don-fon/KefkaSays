using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class InputCoordinator
{
    private readonly IFightClock _clock;
    private readonly TimelineSynchronizer _synchronizer;
    private readonly FightState _state;
    private readonly IReadOnlyDictionary<int, InputConfig> _inputsByOrder;

    public InputCoordinator(TimelineConfig config, IFightClock clock, TimelineSynchronizer synchronizer, FightState? state = null)
    {
        _clock = clock;
        _synchronizer = synchronizer;
        _state = state ?? new FightState();
        _inputsByOrder = config.Inputs.ToDictionary(input => input.Order);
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

        if (isFirstInput)
        {
            _clock.Start();
            FastForwardEarlyInput(input, logicalTime);
        }
        else
        {
            FastForwardEarlyInput(input, logicalTime);
        }

        _clock.ReleaseHold();
        return InputSubmissionResult.AcceptedResult(accepted);
    }

    public InputSubmissionResult SubmitMouseInput(string inputId, InputSide side)
    {
        if (string.IsNullOrWhiteSpace(inputId))
        {
            return InputSubmissionResult.Rejected("Input id is required.");
        }

        if (_state.HasInput(inputId))
        {
            return ReplaceCompletedMouseInput(inputId, side);
        }

        var current = CurrentInput;
        if (current is null ||
            !string.Equals(current.Id, inputId, StringComparison.OrdinalIgnoreCase))
        {
            return InputSubmissionResult.Rejected($"Input '{inputId}' is not the current input.");
        }

        return SubmitInput(side, InputSource.Mouse);
    }

    private InputSubmissionResult ReplaceCompletedMouseInput(string inputId, InputSide side)
    {
        var input = _inputsByOrder.Values.FirstOrDefault(item =>
            string.Equals(item.Id, inputId, StringComparison.OrdinalIgnoreCase));
        if (input is null)
        {
            return InputSubmissionResult.Rejected($"Unknown input '{inputId}'.");
        }

        var option = side == InputSide.Left ? input.Left : input.Right;
        var accepted = new AcceptedInput(input.Id, option.Value, side, InputSource.Mouse, _clock.LogicalTime);
        _state.Accept(accepted);
        return InputSubmissionResult.AcceptedResult(accepted);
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

    public void Reset()
    {
        _state.Reset();
        _clock.Reset();
    }

    private static TimeSpan GetAvailableAt(InputConfig input)
    {
        var enableAt = TimelineTime.Parse(input.EnableAt);
        var earlyWindow = TimeSpan.FromSeconds(Math.Max(0, input.EarlyEnableSeconds));
        return enableAt - earlyWindow;
    }
}
