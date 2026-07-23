namespace KefkaSays.Core.Models;

public enum AutoResetReason
{
    None,
    TimelineComplete,
    EarlyInputIdle,
    Manual
}

public sealed record AutoResetDecision(
    bool ShouldReset,
    AutoResetReason Reason)
{
    public static AutoResetDecision NoReset { get; } = new(false, AutoResetReason.None);
}
