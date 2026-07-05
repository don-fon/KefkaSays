using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class TimelineDisplayService
{
    private readonly TimelineConfig _config;

    public TimelineDisplayService(TimelineConfig config)
    {
        _config = config;
    }

    public IReadOnlyList<MechanicCardState> GetVisibleMechanicCards(
        string region,
        TimeSpan logicalTime,
        FightState state,
        InputConfig? activeInput)
    {
        var showBefore = TimeSpan.FromSeconds(_config.Display.MechanicShowBeforeSeconds);
        var keepAfter = TimeSpan.FromSeconds(_config.Display.MechanicKeepAfterSeconds);
        var activeInputId = activeInput?.Id;

        return _config.Mechanics
            .Where(mechanic => string.Equals(mechanic.Region, region, StringComparison.OrdinalIgnoreCase))
            .Select(mechanic => CreateVisibleCard(mechanic, logicalTime, state, activeInputId, showBefore, keepAfter))
            .Where(card => card is not null)
            .Select(card => card!)
            .OrderBy(card => Math.Abs((card.DisplayTime - logicalTime).TotalMilliseconds))
            .ThenBy(card => card.DisplayTime)
            .Take(_config.Display.MaxCardsPerRegion)
            .OrderBy(card => card.DisplayTime)
            .ToList();
    }

    private static MechanicCardState? CreateVisibleCard(
        MechanicConfig mechanic,
        TimeSpan logicalTime,
        FightState state,
        string? activeInputId,
        TimeSpan showBefore,
        TimeSpan keepAfter)
    {
        var start = mechanic.Start is null ? TimelineTime.Parse(mechanic.At!) : TimelineTime.Parse(mechanic.Start);
        var resolve = mechanic.Resolve is null ? start : TimelineTime.Parse(mechanic.Resolve);
        var visibleStart = start - showBefore;
        var visibleEnd = resolve + keepAfter;

        if (logicalTime < visibleStart || logicalTime > visibleEnd)
        {
            return null;
        }

        var progress = CalculateProgress(start, resolve, logicalTime);
        var inputs = mechanic.Inputs
            .Select(input =>
            {
                state.Inputs.TryGetValue(input.Id, out var accepted);
                var isActive = string.Equals(activeInputId, input.Id, StringComparison.OrdinalIgnoreCase);
                return new InputRowState(
                    input.Id,
                    input.Left.Text,
                    input.Right.Text,
                    accepted?.Value,
                    accepted?.Side,
                    isActive,
                    accepted is not null);
            })
            .ToList();

        return new MechanicCardState(
            mechanic.Id,
            mechanic.Region,
            mechanic.Title,
            start,
            progress,
            GetPhase(start, resolve, logicalTime),
            logicalTime >= resolve,
            inputs.Any(input => input.IsActive),
            inputs);
    }

    private static DisplayPhase GetPhase(TimeSpan start, TimeSpan resolve, TimeSpan logicalTime)
    {
        if (logicalTime < start)
        {
            return DisplayPhase.Upcoming;
        }

        return logicalTime < resolve
            ? DisplayPhase.Current
            : DisplayPhase.Past;
    }

    private static double CalculateProgress(TimeSpan start, TimeSpan resolve, TimeSpan logicalTime)
    {
        if (logicalTime <= start)
        {
            return 0;
        }

        if (logicalTime >= resolve)
        {
            return 100;
        }

        var duration = (resolve - start).TotalMilliseconds;
        if (duration <= 0)
        {
            return logicalTime >= start ? 100 : 0;
        }

        return Math.Clamp((logicalTime - start).TotalMilliseconds / duration * 100, 0, 100);
    }
}
