using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class TimelineDisplayServiceTests
{
    [Fact]
    public void CastProgressAdvancesFromStartToResolve()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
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
    public void RegionCanShowPreviousAndNextMechanicCardsTogether()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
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
    public void VisibleMechanicCardsExposeUpcomingCurrentAndPastPhases()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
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
    public void ResolvedMechanicWithPendingEnabledInputRemainsCurrent()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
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
    public void ActivePostResolveInputCardIsRetainedWhenRegionHasTooManyVisibleMechanics()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
        var service = new TimelineDisplayService(config);
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(15)));

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(40),
            state,
            activeInput: config.Inputs.First(input => input.Id == "chaos1-duration"));

        Assert.Equal(2, cards.Count);
        var retained = cards.Single(card => card.MechanicId == "chaos-grand-cross-1");
        Assert.Equal(DisplayPhase.Current, retained.Phase);
        Assert.True(retained.IsActive);
        Assert.Contains(retained.Inputs, input => input.InputId == "chaos1-duration" && input.IsActive);
    }

    [Fact]
    public void PendingEnabledInputCardRemainsVisibleAfterNormalRetentionWhileTimeAdvances()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
        var service = new TimelineDisplayService(config);
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(15)));

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(80),
            state,
            activeInput: config.Inputs.First(input => input.Id == "chaos1-duration"));

        var retained = cards.Single(card => card.MechanicId == "chaos-grand-cross-1");
        Assert.Equal(DisplayPhase.Current, retained.Phase);
        Assert.False(retained.IsResolved);
        Assert.Contains(retained.Inputs, input => input.InputId == "chaos1-duration" && input.IsActive);
    }

    [Fact]
    public void LatePostResolveInputCompletionExtendsMechanicRetention()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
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
    public void PastMechanicCanLingerBeyondNormalKeepWhenRegionHasSpace()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
        config = config with
        {
            Display = config.Display with
            {
                MechanicIdleKeepAfterSeconds = 20
            }
        };
        var service = new TimelineDisplayService(config);
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(15)));
        state.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(19)));

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(28),
            state,
            activeInput: null);

        Assert.Contains(cards, card => card.MechanicId == "chaos-grand-cross-1" && card.Phase == DisplayPhase.Past);
        Assert.True(cards.Count <= config.Display.MaxCardsPerRegion);
    }

    [Fact]
    public void ExtraLingeringPastMechanicIsDroppedWhenRegionIsCrowded()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
        config = config with
        {
            Display = config.Display with
            {
                MechanicIdleKeepAfterSeconds = 20
            }
        };
        var service = new TimelineDisplayService(config);
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(15)));
        state.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(19)));
        state.Accept(new AcceptedInput("chaos2-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(25)));

        var cards = service.GetVisibleMechanicCards(
            "chaos",
            TimeSpan.FromSeconds(32),
            state,
            activeInput: null);

        Assert.Equal(config.Display.MaxCardsPerRegion, cards.Count);
        Assert.DoesNotContain(cards, card => card.MechanicId == "chaos-grand-cross-1");
        Assert.Contains(cards, card => card.MechanicId == "chaos-grand-cross-2");
        Assert.Contains(cards, card => card.MechanicId == "chaos-grand-cross-3");
    }

    [Fact]
    public void CompletedInputRowsExposeSelectedSide()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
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
    public void VisibleMechanicCardsExposeConfiguredBuffIcons()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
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
}
