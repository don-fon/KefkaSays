namespace KefkaSays.Core.Services;

public static class TimelineTime
{
    public static TimeSpan Parse(string value)
    {
        if (!TryParse(value, out var time))
        {
            throw new TimelineConfigException($"Invalid timeline time '{value}'. Expected mm:ss.fff.");
        }

        return time;
    }

    public static bool TryParse(string? value, out TimeSpan time)
    {
        time = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var parts = value.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var minutes))
        {
            return false;
        }

        var secondsParts = parts[1].Split('.');
        if (secondsParts.Length != 2 ||
            !int.TryParse(secondsParts[0], out var seconds) ||
            !int.TryParse(secondsParts[1], out var milliseconds) ||
            seconds < 0 ||
            seconds >= 60 ||
            secondsParts[1].Length != 3)
        {
            return false;
        }

        time = new TimeSpan(0, 0, minutes, seconds, milliseconds);
        return true;
    }
}
