namespace KefkaSays.Core.Models;

public sealed record OutputEvaluation(IReadOnlyList<string> Lines);

public sealed record OutputDisplayState(
    string OutputId,
    string Title,
    bool IsSpan,
    TimeSpan? StartTime,
    TimeSpan TargetTime,
    double Progress,
    DisplayPhase Phase,
    bool Triggered,
    IReadOnlyList<OutputBuffIconState> Buffs,
    IReadOnlyList<string> Lines);

public sealed record OutputBuffIconState(
    string Id,
    string IconPath);
