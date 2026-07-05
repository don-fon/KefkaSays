using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class TimelineDisplayServiceTests
{
    private readonly TimelineConfigLoader _loader = new();

    [Fact]
    public async Task CastProgressAdvancesFromStartToResolve()
    {
        var config = await LoadConfigAsync();
        var service = new TimelineDisplayService(config);
        var state = new FightState();

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(14.5),
            state,
            activeInput: null);

        var card = Assert.Single(cards);
        Assert.Equal("chaos-grand-cross-1", card.MechanicId);
        Assert.Equal(50, card.Progress, precision: 1);
        Assert.Equal(DisplayPhase.Current, card.Phase);
        Assert.False(card.IsResolved);
    }

    [Fact]
    public async Task RegionCanShowPreviousAndNextMechanicCardsTogether()
    {
        var config = await LoadConfigAsync();
        var service = new TimelineDisplayService(config);
        var state = new FightState();

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(18),
            state,
            activeInput: config.Inputs.First(input => input.Id == "chaos1-truth"));

        Assert.Collection(
            cards,
            first => Assert.Equal("chaos-grand-cross-1", first.MechanicId),
            second => Assert.Equal("chaos-grand-cross-2", second.MechanicId));
        Assert.Contains(cards[0].Inputs, input => input.InputId == "chaos1-truth" && input.IsActive);
    }

    [Fact]
    public async Task VisibleMechanicCardsExposeUpcomingCurrentAndPastPhases()
    {
        var config = await LoadConfigAsync();
        var service = new TimelineDisplayService(config);
        var state = new FightState();

        var mixedCards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(18),
            state,
            activeInput: null);

        Assert.Equal(DisplayPhase.Current, mixedCards.Single(card => card.MechanicId == "chaos-grand-cross-1").Phase);
        Assert.Equal(DisplayPhase.Upcoming, mixedCards.Single(card => card.MechanicId == "chaos-grand-cross-2").Phase);

        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(15)));
        state.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(19)));

        var pastCards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(20),
            state,
            activeInput: null);

        Assert.Equal(DisplayPhase.Past, pastCards.Single(card => card.MechanicId == "chaos-grand-cross-1").Phase);
    }

    [Fact]
    public async Task ResolvedMechanicWithPendingEnabledInputRemainsCurrent()
    {
        var config = await LoadConfigAsync();
        var service = new TimelineDisplayService(config);
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(15)));

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(20),
            state,
            activeInput: config.Inputs.First(input => input.Id == "chaos1-duration"));

        var card = cards.Single(card => card.MechanicId == "chaos-grand-cross-1");
        Assert.Equal(DisplayPhase.Current, card.Phase);
        Assert.False(card.IsResolved);
        Assert.True(card.IsActive);
    }

    [Fact]
    public async Task LatePostResolveInputCompletionExtendsMechanicRetention()
    {
        var config = await LoadConfigAsync();
        config = config with { Display = config.Display with { MaxCardsPerRegion = 3 } };
        var service = new TimelineDisplayService(config);
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(15)));
        state.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(28)));

        var retainedCards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(35),
            state,
            activeInput: null);

        Assert.Equal(DisplayPhase.Past, retainedCards.Single(card => card.MechanicId == "chaos-grand-cross-1").Phase);

        var expiredCards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(37),
            state,
            activeInput: null);

        Assert.DoesNotContain(expiredCards, card => card.MechanicId == "chaos-grand-cross-1");
    }

    [Fact]
    public async Task CompletedInputRowsExposeSelectedSide()
    {
        var config = await LoadConfigAsync();
        var service = new TimelineDisplayService(config);
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "false", InputSide.Right, InputSource.Mouse, TimeSpan.Zero));

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(18),
            state,
            activeInput: null);

        var input = cards.SelectMany(card => card.Inputs).Single(row => row.InputId == "chaos1-truth");
        Assert.True(input.IsCompleted);
        Assert.Equal(InputSide.Right, input.SelectedSide);
    }

    [Fact]
    public async Task VisibleMechanicCardsExposeConfiguredBuffIcons()
    {
        var config = await LoadConfigAsync();
        config.BuffIcons["acceleration-bomb"] = "Assets/Buffs/acceleration-bomb.png";
        config.Mechanics.Single(mechanic => mechanic.Id == "chaos-grand-cross-1").Buffs.Add("acceleration-bomb");
        var service = new TimelineDisplayService(config);
        var state = new FightState();

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(18),
            state,
            activeInput: null);

        var buff = Assert.Single(
            cards.Single(card => card.MechanicId == "chaos-grand-cross-1").Buffs,
            item => item.Id == "acceleration-bomb");
        Assert.Equal("acceleration-bomb", buff.Id);
        Assert.Equal("Assets/Buffs/acceleration-bomb.png", buff.IconPath);
    }

    private async Task<TimelineConfig> LoadConfigAsync()
    {
        return await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
    }

    private static string FindRepoFile(params string[] pathParts)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(new[] { directory.FullName }.Concat(pathParts).ToArray());
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not find {Path.Combine(pathParts)} from {AppContext.BaseDirectory}.");
    }
}
