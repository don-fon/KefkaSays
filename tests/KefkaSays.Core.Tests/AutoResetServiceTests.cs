using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class AutoResetServiceTests
{
    [Fact]
    public void RunningPastTimelineEndRequestsCompletionReset()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var service = new AutoResetService(config);
        var state = StartedStateWithInputs(("chaos1-truth", TimeSpan.FromSeconds(15)), ("chaos1-duration", TimeSpan.FromSeconds(19)), ("chaos2-truth", TimeSpan.FromSeconds(25)));

        var decision = service.Evaluate(
            TimeSpan.FromSeconds(118),
            TimeSpan.FromSeconds(118),
            ClockState.Running,
            state);

        Assert.True(decision.ShouldReset);
        Assert.Equal(AutoResetReason.TimelineComplete, decision.Reason);
    }

    [Fact]
    public void TimelineCompleteResetIncludesIdleMechanicRetention()
    {
        var config = TestTimelineConfigFactory.CreateTimelineDisplayConfig() with
        {
            Display = TestTimelineConfigFactory.CreateTimelineDisplayConfig().Display with
            {
                MechanicIdleKeepAfterSeconds = 20
            },
            Outputs = []
        };
        var service = new AutoResetService(config);
        var state = StartedStateWithInputs(("first", TimeSpan.FromSeconds(15)), ("second", TimeSpan.FromSeconds(16)), ("third", TimeSpan.FromSeconds(17)));

        var beforeIdleEnd = service.Evaluate(
            TimeSpan.FromSeconds(75),
            TimeSpan.FromSeconds(75),
            ClockState.Running,
            state);
        var afterIdleEnd = service.Evaluate(
            TimeSpan.FromSeconds(77),
            TimeSpan.FromSeconds(77),
            ClockState.Running,
            state);

        Assert.False(beforeIdleEnd.ShouldReset);
        Assert.True(afterIdleEnd.ShouldReset);
        Assert.Equal(AutoResetReason.TimelineComplete, afterIdleEnd.Reason);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void OneOrTwoInputsIdlePastThirtySecondsRequestsEarlyInputReset(int inputCount)
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var service = new AutoResetService(config);
        var state = new FightState();
        for (var index = 0; index < inputCount; index++)
        {
            state.Accept(new AcceptedInput($"input-{index}", "value", InputSide.Left, InputSource.Keyboard, TimeSpan.FromSeconds(15 + index)));
        }

        Assert.False(service.Evaluate(
            TimeSpan.FromSeconds(17),
            TimeSpan.FromSeconds(100),
            ClockState.Running,
            state).ShouldReset);

        var decision = service.Evaluate(
            TimeSpan.FromSeconds(17),
            TimeSpan.FromSeconds(131),
            ClockState.Running,
            state);

        Assert.True(decision.ShouldReset);
        Assert.Equal(AutoResetReason.EarlyInputIdle, decision.Reason);
    }

    [Fact]
    public void EarlyInputIdleUsesMonotonicTimeWhenLogicalTimeIsHeld()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var service = new AutoResetService(config);
        var state = StartedStateWithInputs(("first", TimeSpan.FromSeconds(15)));

        var before = service.Evaluate(
            TimeSpan.FromSeconds(24),
            TimeSpan.FromSeconds(200),
            ClockState.Running,
            state);
        var after = service.Evaluate(
            TimeSpan.FromSeconds(24),
            TimeSpan.FromSeconds(231),
            ClockState.Running,
            state);

        Assert.False(before.ShouldReset);
        Assert.True(after.ShouldReset);
        Assert.Equal(AutoResetReason.EarlyInputIdle, after.Reason);
    }

    [Fact]
    public void ThreeInputsDoNotRequestEarlyInputReset()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var service = new AutoResetService(config);
        var state = StartedStateWithInputs(
            ("first", TimeSpan.FromSeconds(15)),
            ("second", TimeSpan.FromSeconds(16)),
            ("third", TimeSpan.FromSeconds(17)));

        var decision = service.Evaluate(
            TimeSpan.FromSeconds(60),
            TimeSpan.FromSeconds(60),
            ClockState.Running,
            state);

        Assert.False(decision.ShouldReset);
    }

    [Fact]
    public void ArmedClockDoesNotRequestReset()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var service = new AutoResetService(config);
        var state = StartedStateWithInputs(("first", TimeSpan.FromSeconds(15)));

        var decision = service.Evaluate(
            TimeSpan.FromSeconds(60),
            TimeSpan.FromSeconds(60),
            ClockState.Armed,
            state);

        Assert.False(decision.ShouldReset);
    }

    private static FightState StartedStateWithInputs(params (string Id, TimeSpan LogicalTime)[] inputs)
    {
        var state = new FightState();
        foreach (var input in inputs)
        {
            state.Accept(new AcceptedInput(input.Id, "value", InputSide.Left, InputSource.Keyboard, input.LogicalTime));
        }

        return state;
    }
}
