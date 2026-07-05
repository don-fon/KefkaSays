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

        var pastCards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(20),
            state,
            activeInput: null);

        Assert.Equal(DisplayPhase.Past, pastCards.Single(card => card.MechanicId == "chaos-grand-cross-1").Phase);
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
