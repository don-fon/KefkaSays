namespace KefkaSays.Core.Models;

public sealed record OutputEvaluation(IReadOnlyList<string> Lines);

public sealed record OutputDisplayState(
    string OutputId,
    TimeSpan TargetTime,
    double Progress,
    bool Triggered,
    IReadOnlyList<string> Lines);
