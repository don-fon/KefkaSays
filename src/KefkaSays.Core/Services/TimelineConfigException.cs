namespace KefkaSays.Core.Services;

public sealed class TimelineConfigException : Exception
{
    public TimelineConfigException(string message)
        : base(message)
    {
    }
}
