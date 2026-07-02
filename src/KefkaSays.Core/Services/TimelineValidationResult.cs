namespace KefkaSays.Core.Services;

public sealed record TimelineValidationResult(bool IsValid, IReadOnlyList<string> Errors)
{
    public static TimelineValidationResult Success() => new(true, []);

    public static TimelineValidationResult Failure(IReadOnlyList<string> errors) => new(false, errors);
}
