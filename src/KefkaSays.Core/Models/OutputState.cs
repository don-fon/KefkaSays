namespace KefkaSays.Core.Models;

public sealed record OutputEvaluation(IReadOnlyList<string> Lines);

public sealed record OutputDisplayState(
    string OutputId,
    TimeSpan TargetTime,
    double Progress,
    DisplayPhase Phase,
    bool Triggered,
    IReadOnlyList<string> Lines);
