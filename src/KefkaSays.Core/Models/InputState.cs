namespace KefkaSays.Core.Models;

public enum InputSide
{
    Left,
    Right
}

public enum InputSource
{
    Keyboard,
    Mouse
}

public sealed record AcceptedInput(
    string InputId,
    string Value,
    InputSide Side,
    InputSource Source,
    TimeSpan LogicalTime);

public sealed record InputSubmissionResult(
    bool Accepted,
    string? RejectionReason,
    AcceptedInput? Input)
{
    public static InputSubmissionResult Rejected(string reason) => new(false, reason, null);

    public static InputSubmissionResult AcceptedResult(AcceptedInput input) =>
        new(true, null, input);
}

public sealed class FightState
{
    private readonly Dictionary<string, AcceptedInput> _inputs = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, AcceptedInput> Inputs => _inputs;

    public bool HasStarted { get; private set; }

    public void Accept(AcceptedInput input)
    {
        _inputs[input.InputId] = input;
        HasStarted = true;
    }

    public bool HasInput(string inputId) => _inputs.ContainsKey(inputId);

    public void Reset()
    {
        _inputs.Clear();
        HasStarted = false;
    }
}
