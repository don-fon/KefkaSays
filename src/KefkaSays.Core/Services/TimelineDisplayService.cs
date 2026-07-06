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
        var idleKeepAfter = TimeSpan.FromSeconds(_config.Display.MechanicIdleKeepAfterSeconds);
        var activeInputId = activeInput?.Id;

        return _config.Mechanics
            .Where(mechanic => string.Equals(mechanic.Region, region, StringComparison.OrdinalIgnoreCase))
            .Select(mechanic => CreateVisibleCard(mechanic, logicalTime, state, activeInputId, showBefore, keepAfter, idleKeepAfter))
            .Where(card => card is not null)
            .Select(card => card!)
            .OrderByDescending(card => card.IsActive)
            .ThenBy(card => GetDisplayPriority(card.Phase))
            .ThenBy(card => Math.Abs((card.DisplayTime - logicalTime).TotalMilliseconds))
            .ThenBy(card => card.DisplayTime)
            .Take(_config.Display.MaxCardsPerRegion)
            .OrderBy(card => card.DisplayTime)
            .ToList();
    }

    private MechanicCardState? CreateVisibleCard(
        MechanicConfig mechanic,
        TimeSpan logicalTime,
        FightState state,
        string? activeInputId,
        TimeSpan showBefore,
        TimeSpan keepAfter,
        TimeSpan idleKeepAfter)
    {
        var start = mechanic.Start is null ? TimelineTime.Parse(mechanic.At!) : TimelineTime.Parse(mechanic.Start);
        var resolve = mechanic.Resolve is null ? start : TimelineTime.Parse(mechanic.Resolve);
        var visibleStart = start - showBefore;
        var hasPendingEnabledInput = HasPendingEnabledInput(mechanic, state, logicalTime);
        var visibleEnd = GetVisibleEnd(mechanic, state, resolve, keepAfter + idleKeepAfter);

        if (logicalTime < visibleStart || (logicalTime > visibleEnd && !hasPendingEnabledInput))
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
            GetPhase(start, resolve, logicalTime, hasPendingEnabledInput),
            logicalTime >= resolve && !hasPendingEnabledInput,
            inputs.Any(input => input.IsActive),
            GetBuffs(mechanic),
            inputs);
    }

    private IReadOnlyList<MechanicBuffIconState> GetBuffs(MechanicConfig mechanic)
    {
        return mechanic.Buffs
            .Where(buffId => _config.BuffIcons.ContainsKey(buffId))
            .Select(buffId => new MechanicBuffIconState(buffId, _config.BuffIcons[buffId]))
            .ToList();
    }

    private static DisplayPhase GetPhase(
        TimeSpan start,
        TimeSpan resolve,
        TimeSpan logicalTime,
        bool hasPendingEnabledInput)
    {
        if (logicalTime < start)
        {
            return DisplayPhase.Upcoming;
        }

        return logicalTime < resolve || hasPendingEnabledInput
            ? DisplayPhase.Current
            : DisplayPhase.Past;
    }

    private static int GetDisplayPriority(DisplayPhase phase) => phase switch
    {
        DisplayPhase.Current => 0,
        DisplayPhase.Upcoming => 1,
        DisplayPhase.Past => 2,
        _ => 3
    };

    private static bool HasPendingEnabledInput(MechanicConfig mechanic, FightState state, TimeSpan logicalTime)
    {
        return mechanic.Inputs.Any(input =>
            !state.HasInput(input.Id) &&
            TimelineTime.Parse(input.EnableAt) <= logicalTime);
    }

    private static TimeSpan GetVisibleEnd(
        MechanicConfig mechanic,
        FightState state,
        TimeSpan resolve,
        TimeSpan keepAfter)
    {
        var lastCompletion = mechanic.Inputs
            .Select(input => state.Inputs.TryGetValue(input.Id, out var accepted)
                ? accepted.LogicalTime
                : (TimeSpan?)null)
            .Where(completion => completion is not null && completion.Value > resolve)
            .Select(completion => completion!.Value)
            .DefaultIfEmpty(resolve)
            .Max();

        return lastCompletion + keepAfter;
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
