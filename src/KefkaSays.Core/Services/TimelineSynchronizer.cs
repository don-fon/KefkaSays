using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class TimelineSynchronizer
{
    private readonly IReadOnlyDictionary<string, TimeSpan> _anchors;

    public TimelineSynchronizer(TimelineConfig config)
    {
        _anchors = config.Inputs.ToDictionary(
            input => input.Id,
            input => TimelineTime.Parse(input.EnableAt),
            StringComparer.OrdinalIgnoreCase);
    }

    public TimeSpan GetSyncAnchor(InputConfig input) => _anchors[input.Id];
}
