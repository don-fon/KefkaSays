namespace KefkaSays.Core.Models;

public enum OutputLineKind
{
    Normal,
    Diagnostic
}

public sealed record OutputLine(string Text, OutputLineKind Kind);

public sealed record OutputEvaluation(IReadOnlyList<OutputLine> LineItems)
{
    public IReadOnlyList<string> Lines => LineItems.Select(line => line.Text).ToList();
}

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
    IReadOnlyList<OutputLine> LineItems)
{
    public IReadOnlyList<string> Lines => LineItems.Select(line => line.Text).ToList();
}

public sealed record OutputBuffIconState(
    string Id,
    string IconPath);
