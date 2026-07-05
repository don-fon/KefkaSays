using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class FightClockInputCoordinatorTests
{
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
    public void FirstEarlyInputFastForwardsToInputAnchor()
    {
        var (clock, coordinator, _) = CreateCoordinator(CreateConfig(
            Mechanic(
                "first-mechanic",
                "00:20.000",
                "00:30.000",
                Input("first", 1, "00:20.000", earlyEnableSeconds: 5))));

        var result = coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);

        Assert.True(result.Accepted);
        Assert.Equal(ClockState.Running, clock.State);
        Assert.Equal(TimeSpan.FromSeconds(20), clock.LogicalTime);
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
        var (_, coordinator, manualTime) = CreateCoordinator(CreateConfig(
            Mechanic(
                "starter",
                "00:10.000",
                "00:15.000",
                Input("first", 1, "00:10.000", earlyEnableSeconds: 5)),
            Mechanic(
                "start-opened",
                "00:20.000",
                "00:30.000",
                Input("second", 2, "00:20.000"))));

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(17));

        var result = coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        Assert.True(result.Accepted);
        Assert.Equal(TimeSpan.FromMilliseconds(-500), result.ScheduledCorrection);
    }

    [Fact]
    public void MechanicStartInputDoesNotCorrectBeforeMechanicResolve()
    {
        var (_, coordinator, manualTime) = CreateCoordinator(CreateConfig(
            Mechanic(
                "starter",
                "00:10.000",
                "00:15.000",
                Input("first", 1, "00:10.000", earlyEnableSeconds: 5)),
            Mechanic(
                "start-opened",
                "00:20.000",
                "00:30.000",
                Input("second", 2, "00:20.000"))));

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(14));

        var result = coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        Assert.True(result.Accepted);
        Assert.Null(result.ScheduledCorrection);
    }

    [Fact]
    public void PostStartInputKeepsConfiguredDelayWindow()
    {
        var (_, coordinator, manualTime) = CreateCoordinator(CreateConfig(
            Mechanic(
                "starter",
                "00:10.000",
                "00:15.000",
                Input("first", 1, "00:10.000", earlyEnableSeconds: 5)),
            Mechanic(
                "post-start",
                "00:20.000",
                "00:30.000",
                Input("second", 2, "00:30.000"))));

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(24));

        var result = coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        Assert.True(result.Accepted);
        Assert.Null(result.ScheduledCorrection);
    }

    [Fact]
    public void LaterEarlyInputFastForwardsToInputAnchor()
    {
        var (clock, coordinator, manualTime) = CreateCoordinator(CreateConfig(
            Mechanic(
                "starter",
                "00:10.000",
                "00:15.000",
                Input("first", 1, "00:10.000", earlyEnableSeconds: 5)),
            Mechanic(
                "early-second",
                "00:25.000",
                "00:35.000",
                Input("second", 2, "00:25.000", earlyEnableSeconds: 5))));

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(8));

        var result = coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);

        Assert.True(result.Accepted);
        Assert.Equal(TimeSpan.FromSeconds(25), clock.LogicalTime);
        Assert.Equal(TimeSpan.FromSeconds(2), result.ScheduledCorrection);
    }

    [Fact]
    public void MissingMechanicStartInputHoldsClockAfterMechanicResolve()
    {
        var (clock, coordinator, manualTime) = CreateCoordinator(CreateConfig(
            Mechanic(
                "starter",
                "00:10.000",
                "00:15.000",
                Input("first", 1, "00:10.000", earlyEnableSeconds: 5)),
            Mechanic(
                "start-opened",
                "00:20.000",
                "00:30.000",
                Input("second", 2, "00:20.000"))));

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(16));
        coordinator.DelayClockForMissingCurrentInput();
        var held = clock.LogicalTime;

        manualTime.Advance(TimeSpan.FromSeconds(5));

        Assert.Equal(held, clock.LogicalTime);
    }

    [Fact]
    public void HeldClockResumesAfterMissingInputIsSubmitted()
    {
        var (clock, coordinator, manualTime) = CreateCoordinator(CreateConfig(
            Mechanic(
                "starter",
                "00:10.000",
                "00:15.000",
                Input("first", 1, "00:10.000", earlyEnableSeconds: 5)),
            Mechanic(
                "start-opened",
                "00:20.000",
                "00:30.000",
                Input("second", 2, "00:20.000"))));

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(16));
        coordinator.DelayClockForMissingCurrentInput();
        var held = clock.LogicalTime;

        coordinator.SubmitInput(InputSide.Left, InputSource.Mouse);
        manualTime.Advance(TimeSpan.FromSeconds(1));

        Assert.True(clock.LogicalTime > held);
    }

    [Fact]
    public void MissingPostStartInputHoldsClockAfterConfiguredDelayWindow()
    {
        var (clock, coordinator, manualTime) = CreateCoordinator(CreateConfig(
            Mechanic(
                "starter",
                "00:10.000",
                "00:15.000",
                Input("first", 1, "00:10.000", earlyEnableSeconds: 5)),
            Mechanic(
                "post-start",
                "00:20.000",
                "00:30.000",
                Input("second", 2, "00:30.000"))));

        coordinator.SubmitInput(InputSide.Left, InputSource.Keyboard);
        manualTime.Advance(TimeSpan.FromSeconds(20));
        coordinator.DelayClockForMissingCurrentInput();
        var beforeDelayEnd = clock.LogicalTime;
        manualTime.Advance(TimeSpan.FromSeconds(1));
        Assert.True(clock.LogicalTime > beforeDelayEnd);

        manualTime.Advance(TimeSpan.FromSeconds(5));
        coordinator.DelayClockForMissingCurrentInput();
        var held = clock.LogicalTime;
        manualTime.Advance(TimeSpan.FromSeconds(1));

        Assert.Equal(held, clock.LogicalTime);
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
        var result = CreateCoordinator(CreateConfig(
            Input("chaos1-truth", 1, "00:10.000", earlyEnableSeconds: 5),
            Input("exdeath1-truth", 2, "00:15.000", earlyEnableSeconds: 5),
            Input("exdeath1-element", 3, "00:15.000", earlyEnableSeconds: 5)));
        return await Task.FromResult(result);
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
        return CreateConfig(
            Mechanic(
                "test-mechanic",
                "00:10.000",
                "00:40.000",
                inputs));
    }

    private static TimelineConfig CreateConfig(params MechanicConfig[] mechanics)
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
            Mechanics = mechanics.ToList()
        };
    }

    private static MechanicConfig Mechanic(
        string id,
        string start,
        string resolve,
        params InputConfig[] inputs)
    {
        return new MechanicConfig
        {
            Id = id,
            Region = "test",
            Title = "Test Mechanic",
            Start = start,
            Resolve = resolve,
            Inputs = inputs.ToList()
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

}
