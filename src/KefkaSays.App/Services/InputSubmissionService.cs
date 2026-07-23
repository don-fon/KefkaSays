using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.Services;

public sealed class InputSubmissionService
{
    private readonly InputCoordinator _coordinator;
    private readonly IFightClock _clock;
    private readonly SessionLogWriter _logWriter;

    public InputSubmissionService(InputCoordinator coordinator, IFightClock clock, SessionLogWriter logWriter)
    {
        _coordinator = coordinator;
        _clock = clock;
        _logWriter = logWriter;
    }

    public FightState State => _coordinator.State;

    public InputConfig? CurrentInput => _coordinator.CurrentInput;

    public TimeSpan LogicalTime => _clock.LogicalTime;

    public event EventHandler? SubmissionCompleted;

    public async Task<InputSubmissionResult> SubmitAsync(InputSide side, InputSource source)
    {
        await _logWriter.WriteAsync(
            source == InputSource.Keyboard ? "RawHotkey" : "MouseClick",
            _clock.LogicalTime,
            _clock.State,
            new { side, source });

        var result = _coordinator.SubmitInput(side, source);
        if (result.Accepted)
        {
            await _logWriter.WriteAcceptedInputAsync(result.Input!, _clock.State);
        }
        else
        {
            await _logWriter.WriteAsync(
                "InputRejected",
                _clock.LogicalTime,
                _clock.State,
                new { side, source, result.RejectionReason });
        }

        SubmissionCompleted?.Invoke(this, EventArgs.Empty);
        return result;
    }

    public async Task<InputSubmissionResult> SubmitMouseAsync(string inputId, InputSide side)
    {
        await _logWriter.WriteAsync(
            "MouseClick",
            _clock.LogicalTime,
            _clock.State,
            new { side, source = InputSource.Mouse, inputId });

        var result = _coordinator.SubmitMouseInput(inputId, side);
        if (result.Accepted)
        {
            await _logWriter.WriteAcceptedInputAsync(result.Input!, _clock.State);
        }
        else
        {
            await _logWriter.WriteAsync(
                "InputRejected",
                _clock.LogicalTime,
                _clock.State,
                new { side, source = InputSource.Mouse, inputId, result.RejectionReason });
        }

        SubmissionCompleted?.Invoke(this, EventArgs.Empty);
        return result;
    }

    public async Task ResetAsync(AutoResetReason reason)
    {
        await _logWriter.WriteAsync(
            "AutoReset",
            _clock.LogicalTime,
            _clock.State,
            new { reason });

        _coordinator.Reset();
        SubmissionCompleted?.Invoke(this, EventArgs.Empty);
    }
}
