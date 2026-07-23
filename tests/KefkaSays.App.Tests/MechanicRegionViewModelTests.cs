using System.IO;
using KefkaSays.App.Services;
using KefkaSays.App.ViewModels;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.Tests;

public sealed class MechanicRegionViewModelTests
{
    [Fact]
    public async Task OnlyActiveRegionCanSubmitCurrentInput()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);
            var exdeath = new MechanicRegionViewModel(config, "exdeath", service);

            var activeInput = Assert.Single(
                chaos.Cards.SelectMany(card => card.Inputs),
                input => input.IsActive);

            Assert.True(chaos.HasActiveInput);
            Assert.False(exdeath.HasActiveInput);
            Assert.Equal("true", activeInput.LeftButtonText);
            Assert.Equal("false", activeInput.RightButtonText);
            Assert.True(activeInput.SubmitLeftCommand.CanExecute(null));
            Assert.DoesNotContain(
                exdeath.Cards.SelectMany(card => card.Inputs),
                input => input.IsActive);
        }
    }

    [Fact]
    public async Task ActiveInputRowIsHighlightedWithoutSelectedOption()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);
            var exdeath = new MechanicRegionViewModel(config, "exdeath", service);

            var activeInput = Assert.Single(
                chaos.Cards.SelectMany(card => card.Inputs),
                input => input.InputId == "chaos1-truth");

            Assert.True(activeInput.IsActive);
            Assert.True(activeInput.IsHighlighted);
            Assert.False(activeInput.IsLeftSelected);
            Assert.False(activeInput.IsRightSelected);
            Assert.Equal("", activeInput.LeftOptionState);
            Assert.Equal("", activeInput.RightOptionState);
            Assert.DoesNotContain(
                exdeath.Cards.SelectMany(card => card.Inputs),
                input => input.IsHighlighted);
        }
    }

    [Fact]
    public async Task SelectedLeftOptionUsesSelectedStateAfterSubmission()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);
            var activeInput = Assert.Single(
                chaos.Cards.SelectMany(card => card.Inputs),
                input => input.IsActive);

            await activeInput.SubmitLeftCommand.ExecuteAsync(null);

            var completedInput = chaos.Cards.SelectMany(card => card.Inputs).Single(input => input.InputId == "chaos1-truth");
            Assert.False(completedInput.IsActive);
            Assert.False(completedInput.IsHighlighted);
            Assert.True(completedInput.CanSubmit);
            Assert.True(completedInput.SubmitLeftCommand.CanExecute(null));
            Assert.True(completedInput.SubmitRightCommand.CanExecute(null));
            Assert.True(completedInput.IsLeftSelected);
            Assert.False(completedInput.IsRightSelected);
            Assert.Equal("Selected", completedInput.LeftOptionState);
            Assert.Equal("", completedInput.RightOptionState);
            Assert.Equal("true", service.State.Inputs["chaos1-truth"].Value);
        }
    }

    [Fact]
    public async Task SelectedRightOptionUsesSelectedStateAfterSubmission()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);
            var activeInput = Assert.Single(
                chaos.Cards.SelectMany(card => card.Inputs),
                input => input.IsActive);

            await activeInput.SubmitRightCommand.ExecuteAsync(null);

            var completedInput = chaos.Cards.SelectMany(card => card.Inputs).Single(input => input.InputId == "chaos1-truth");
            Assert.False(completedInput.IsLeftSelected);
            Assert.True(completedInput.IsRightSelected);
            Assert.Equal("", completedInput.LeftOptionState);
            Assert.Equal("Selected", completedInput.RightOptionState);
            Assert.Equal("false", service.State.Inputs["chaos1-truth"].Value);
        }
    }

    [Fact]
    public async Task CompletedInputRowCanBeChangedByMouseCommand()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);
            var activeInput = Assert.Single(
                chaos.Cards.SelectMany(card => card.Inputs),
                input => input.IsActive);

            await activeInput.SubmitLeftCommand.ExecuteAsync(null);

            var completedInput = chaos.Cards.SelectMany(card => card.Inputs).Single(input => input.InputId == "chaos1-truth");
            Assert.True(completedInput.CanSubmit);

            await completedInput.SubmitRightCommand.ExecuteAsync(null);

            completedInput = chaos.Cards.SelectMany(card => card.Inputs).Single(input => input.InputId == "chaos1-truth");
            Assert.False(completedInput.IsLeftSelected);
            Assert.True(completedInput.IsRightSelected);
            Assert.Equal("", completedInput.LeftOptionState);
            Assert.Equal("Selected", completedInput.RightOptionState);
            Assert.Equal("false", service.State.Inputs["chaos1-truth"].Value);
        }
    }

    [Fact]
    public async Task RefreshKeepsExistingButtonViewModelsWhenCardStructureIsUnchanged()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);
            var originalCard = chaos.Cards[0];
            var originalInput = originalCard.Inputs[0];

            chaos.Refresh();

            Assert.Same(originalCard, chaos.Cards[0]);
            Assert.Same(originalInput, chaos.Cards[0].Inputs[0]);
        }
    }

    [Fact]
    public async Task RegionCanExposeMultipleMechanicCards()
    {
        var (config, service, writer) = await CreateServicesAsync(TimeSpan.FromSeconds(18));
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);

            Assert.Collection(
                chaos.Cards,
                first => Assert.Equal("chaos-grand-cross-1", first.MechanicId),
                second => Assert.Equal("chaos-grand-cross-2", second.MechanicId));
        }
    }

    [Fact]
    public async Task MechanicCardExposesConfiguredBuffIcons()
    {
        var (config, service, writer) = await CreateServicesAsync(TimeSpan.FromSeconds(18));
        await using (writer)
        {
            config.BuffIcons["acceleration-bomb"] = "Assets/Buffs/acceleration-bomb.png";
            config.Mechanics.Single(mechanic => mechanic.Id == "chaos-grand-cross-1").Buffs.Add("acceleration-bomb");

            var chaos = new MechanicRegionViewModel(config, "chaos", service);

            var buff = Assert.Single(chaos.Cards[0].Buffs, item => item.BuffId == "acceleration-bomb");
            Assert.Equal("acceleration-bomb", buff.BuffId);
            Assert.EndsWith(Path.Combine("Assets", "Buffs", "acceleration-bomb.png"), buff.IconPath);
        }
    }

    [Fact]
    public async Task SurvivingLowerCardKeepsItsSlotWhenUpperCardDisappears()
    {
        var (config, service, writer, manualClock) = await CreateServicesWithManualClockAsync(TimeSpan.FromSeconds(18));
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);

            Assert.Equal("chaos-grand-cross-1", chaos.Cards[0].MechanicId);
            Assert.Equal("Current", chaos.Cards[0].PhaseStyle);
            Assert.Equal("chaos-grand-cross-2", chaos.Cards[1].MechanicId);
            Assert.Equal("Upcoming", chaos.Cards[1].PhaseStyle);

            manualClock.Advance(TimeSpan.FromSeconds(10));
            chaos.Refresh();

            Assert.Equal("chaos-grand-cross-1", chaos.Cards[0].MechanicId);
            Assert.Equal("Current", chaos.Cards[0].PhaseStyle);
            Assert.False(chaos.Cards[0].IsResolved);
            Assert.Equal("chaos-grand-cross-2", chaos.Cards[1].MechanicId);

            service.State.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(28)));
            service.State.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.FromSeconds(28)));

            manualClock.Advance(TimeSpan.FromSeconds(9));
            chaos.Refresh();

            Assert.NotEqual("chaos-grand-cross-2", chaos.Cards[0].MechanicId);
            Assert.Equal("chaos-grand-cross-2", chaos.Cards[1].MechanicId);
            Assert.False(chaos.Cards[1].IsPlaceholder);
        }
    }

    private static async Task<(TimelineConfig Config, InputSubmissionService Service, SessionLogWriter Writer)> CreateServicesAsync(
        TimeSpan? logicalTime = null)
    {
        var (config, service, writer, _) = await CreateServicesWithManualClockAsync(logicalTime);
        return (config, service, writer);
    }

    private static async Task<(TimelineConfig Config, InputSubmissionService Service, SessionLogWriter Writer, ManualMonotonicClock ManualClock)> CreateServicesWithManualClockAsync(
        TimeSpan? logicalTime = null)
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig();
        var manualClock = new ManualMonotonicClock();
        var clock = new FightClock(manualClock, TimelineTime.Parse(config.Clock.InitialTime));
        if (logicalTime is not null)
        {
            clock.Start();
            manualClock.Advance(logicalTime.Value - TimelineTime.Parse(config.Clock.InitialTime));
        }

        var coordinator = new InputCoordinator(config, clock, new TimelineSynchronizer(config));
        var sessionsRoot = CreateTestSessionsRoot();
        var configPath = Path.Combine(sessionsRoot, "timeline.jsonc");
        await File.WriteAllTextAsync(configPath, "{}");
        var writer = await SessionLogWriter.CreateAsync(sessionsRoot, configPath);
        return (config, new InputSubmissionService(coordinator, clock, writer), writer, manualClock);
    }

    private static string CreateTestSessionsRoot()
    {
        var root = Path.Combine(FindRepoDirectory(), "Logs", "TestSessions", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static string FindRepoDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "KefkaSays.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException($"Could not find repo from {AppContext.BaseDirectory}.");
    }
}
