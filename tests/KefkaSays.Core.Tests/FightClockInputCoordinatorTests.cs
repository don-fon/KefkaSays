using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class FightClockInputCoordinatorTests
{
    private readonly TimelineConfigLoader _loader = new();

    [Fact]
    public async Task ClockStartsFrozenAtInitialTime()
    {
        var (clock, _, manualTime) = await CreateCoordinatorAsync();

        manualTime.Advance(TimeSpan.FromSeconds(30));

        Assert.Equal(ClockState.Armed, clock.State);
        Assert.Equal(TimeSpan.FromSeconds(15), clock.LogicalTime);
    }

    [Fact]
    public async Task FirstValidInputRecordsInitialTimeThenStartsClock()
    {
        var (clock, coordinator, manualTime) = await CreateCoordinatorAsync();

        var result = coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(2));

        Assert.True(result.Accepted);
        Assert.Equal("chaos1-truth", result.Input?.InputId);
        Assert.Equal(TimeSpan.FromSeconds(15), result.Input?.LogicalTime);
        Assert.Equal(ClockState.Running, clock.State);
        Assert.True(clock.LogicalTime >= TimeSpan.FromSeconds(17));
    }

    [Fact]
    public async Task KeyboardAndMouseUseEquivalentBusinessResult()
    {
        var (_, keyboardCoordinator, _) = await CreateCoordinatorAsync();
        var (_, mouseCoordinator, _) = await CreateCoordinatorAsync();

        var keyboard = keyboardCoordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        var mouse = mouseCoordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        Assert.True(keyboard.Accepted);
        Assert.True(mouse.Accepted);
        Assert.Equal(keyboard.Input?.InputId, mouse.Input?.InputId);
        Assert.Equal(keyboard.Input?.Value, mouse.Input?.Value);
        Assert.NotEqual(keyboard.Input?.Source, mouse.Input?.Source);
    }

    [Fact]
    public async Task InputOrderWaitsOnEarliestIncompleteEnabledInput()
    {
        var (_, coordinator, manualTime) = await CreateCoordinatorAsync();

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(60));

        Assert.Equal("exdeath1-truth", coordinator.CurrentInput?.Id);
    }

    [Fact]
    public async Task ResetClearsInputsAndFreezesAgain()
    {
        var (clock, coordinator, manualTime) = await CreateCoordinatorAsync();

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(3));
        coordinator.Reset();
        manualTime.Advance(TimeSpan.FromSeconds(3));

        Assert.Empty(coordinator.State.Inputs);
        Assert.Equal(ClockState.Armed, clock.State);
        Assert.Equal(TimeSpan.FromSeconds(15), clock.LogicalTime);
    }

    [Fact]
    public async Task LateInputCorrectionIsClamped()
    {
        var (_, coordinator, manualTime) = await CreateCoordinatorAsync();

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(20));

        var result = coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        Assert.True(result.Accepted);
        Assert.Equal(TimeSpan.FromMilliseconds(-500), result.ScheduledCorrection);
    }

    [Fact]
    public async Task SameEnableAtUsesEarliestOrderOnlyForSyncAnchor()
    {
        var (_, coordinator, manualTime) = await CreateCoordinatorAsync();

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(20));
        coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        var sameEnableAtResult = coordinator.SubmitInput(InputSide.Right, InputSource.Mouse);

        Assert.True(sameEnableAtResult.Accepted);
        Assert.Equal("exdeath1-element", sameEnableAtResult.Input?.InputId);
        Assert.Null(sameEnableAtResult.ScheduledCorrection);
    }

    [Fact]
    public void InputWithoutEarlyEnableSecondsWaitsUntilEnableAt()
    {
        var (clock, coordinator, _) = CreateCoordinator(CreateConfig(
            Input("first", 1, "00:20.000")));

        Assert.Equal(TimeSpan.FromSeconds(15), clock.LogicalTime);
        Assert.Null(coordinator.CurrentInput);
    }

    [Fact]
    public void InputWithEarlyEnableSecondsCanOpenBeforeEnableAt()
    {
        var (_, coordinator, _) = CreateCoordinator(CreateConfig(
            Input("first", 1, "00:20.000", earlyEnableSeconds: 5)));

        Assert.Equal("first", coordinator.CurrentInput?.Id);
    }

    [Fact]
    public void EarlyInputAvailabilityPreservesGlobalOrder()
    {
        var (_, coordinator, _) = CreateCoordinator(CreateConfig(
            Input("first", 1, "00:15.000"),
            Input("second", 2, "00:30.000", earlyEnableSeconds: 20)));

        Assert.Equal("first", coordinator.CurrentInput?.Id);
    }

    [Fact]
    public async Task SmoothCorrectionDoesNotMoveLogicalTimeBackward()
    {
        var (clock, coordinator, manualTime) = await CreateCoordinatorAsync();

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(20));
        coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        var before = clock.LogicalTime;
        manualTime.Advance(TimeSpan.FromMilliseconds(100));
        var after = clock.LogicalTime;

        Assert.True(after >= before);
    }

    private async Task<(FightClock Clock, InputCoordinator Coordinator, ManualMonotonicClock ManualTime)> CreateCoordinatorAsync()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
        var manualTime = new ManualMonotonicClock();
        var clock = new FightClock(
            manualTime,
            TimelineTime.Parse(config.Clock.InitialTime),
            config.Sync.CorrectionSpeedPerSecond);
        var coordinator = new InputCoordinator(config, clock, new TimelineSynchronizer(config));
        return (clock, coordinator, manualTime);
    }

    private static (FightClock Clock, InputCoordinator Coordinator, ManualMonotonicClock ManualTime) CreateCoordinator(TimelineConfig config)
    {
        var manualTime = new ManualMonotonicClock();
        var clock = new FightClock(
            manualTime,
            TimelineTime.Parse(config.Clock.InitialTime),
            config.Sync.CorrectionSpeedPerSecond);
        var coordinator = new InputCoordinator(config, clock, new TimelineSynchronizer(config));
        return (clock, coordinator, manualTime);
    }

    private static TimelineConfig CreateConfig(params InputConfig[] inputs)
    {
        return new TimelineConfig
        {
            Version = 1,
            Name = "Test",
            Clock = new ClockConfig
            {
                InitialTime = "00:15.000",
                StartMode = "FirstValidInput",
                RefreshIntervalMs = 50
            },
            Sync = new SyncConfig
            {
                Enabled = true,
                MaxInputDelaySeconds = 10,
                MaxCorrectionPerInputSeconds = 0.5,
                MaxTotalCorrectionSeconds = 2,
                CorrectionSpeedPerSecond = 0.25
            },
            Display = new DisplayConfig
            {
                MechanicShowBeforeSeconds = 8,
                MechanicKeepAfterSeconds = 8,
                OutputShowBeforeSeconds = 5,
                OutputKeepAfterSeconds = 3,
                MaxCardsPerRegion = 2
            },
            Regions = new Dictionary<string, RegionConfig>
            {
                ["test"] = new() { Title = "Test", Position = "TopLeft" }
            },
            Mechanics =
            [
                new MechanicConfig
                {
                    Id = "test-mechanic",
                    Region = "test",
                    Title = "Test Mechanic",
                    Start = "00:10.000",
                    Resolve = "00:40.000",
                    Inputs = inputs.ToList()
                }
            ]
        };
    }

    private static InputConfig Input(string id, int order, string enableAt, double earlyEnableSeconds = 0)
    {
        return new InputConfig
        {
            Id = id,
            Order = order,
            EnableAt = enableAt,
            EarlyEnableSeconds = earlyEnableSeconds,
            Left = new InputOption { Value = "left", Text = "Left" },
            Right = new InputOption { Value = "right", Text = "Right" }
        };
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
