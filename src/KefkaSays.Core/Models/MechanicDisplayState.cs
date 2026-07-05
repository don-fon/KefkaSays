namespace KefkaSays.Core.Models;

public sealed record MechanicCardState(
    string MechanicId,
    string Region,
    string Title,
    TimeSpan DisplayTime,
    double Progress,
    DisplayPhase Phase,
    bool IsResolved,
    bool IsActive,
    IReadOnlyList<MechanicBuffIconState> Buffs,
    IReadOnlyList<InputRowState> Inputs);

public sealed record MechanicBuffIconState(
    string Id,
    string IconPath);

public sealed record InputRowState(
    string InputId,
    string LeftText,
    string RightText,
    string? RecordedValue,
    InputSide? SelectedSide,
    bool IsActive,
    bool IsCompleted);
