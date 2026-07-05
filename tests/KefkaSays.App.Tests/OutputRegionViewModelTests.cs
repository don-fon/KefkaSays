using System.IO;
using KefkaSays.App.ViewModels;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.Tests;

public sealed class OutputRegionViewModelTests
{
    [Fact]
    public void RefreshExposesAllVisibleOutputsWhenWindowsOverlap()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));
        var clock = CreateRunningClockAt(config, "01:05.000");
        var viewModel = new OutputRegionViewModel(
            new OutputLifecycleTracker(config, new OutputRuleEvaluator(config)),
            state,
            clock);

        Assert.Contains(viewModel.VisibleOutputs, output => output.OutputId == "output-0104");
        Assert.Contains(viewModel.VisibleOutputs, output => output.OutputId == "output-0109");
        Assert.True(viewModel.VisibleOutputs.Count >= 2);
        Assert.All(viewModel.VisibleOutputs, output => Assert.InRange(output.Progress, 0, 1));
    }

    [Fact]
    public void RefreshLimitsOverlappingOutputsByPhasePriority()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));
        var clock = CreateRunningClockAt(config, "01:48.500");
        var viewModel = new OutputRegionViewModel(
            new OutputLifecycleTracker(config, new OutputRuleEvaluator(config)),
            state,
            clock);

        Assert.Equal(2, viewModel.VisibleOutputs.Count);
        Assert.DoesNotContain(viewModel.VisibleOutputs, output => output.OutputId == "output-0147");
        Assert.Equal("Current", viewModel.VisibleOutputs.Single(output => output.OutputId == "output-0148").PhaseStyle);
        Assert.Equal("Upcoming", viewModel.VisibleOutputs.Single(output => output.OutputId == "output-0152").PhaseStyle);
    }

    [Fact]
    public void RefreshExposesConfiguredOutputBuffIcons()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.BuffIcons["acceleration-bomb"] = "Assets/Buffs/acceleration-bomb.png";
        config.Outputs.Single(output => output.Id == "output-0109").Buffs.Add("acceleration-bomb");
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));
        var clock = CreateRunningClockAt(config, "01:05.000");
        var viewModel = new OutputRegionViewModel(
            new OutputLifecycleTracker(config, new OutputRuleEvaluator(config)),
            state,
            clock);

        var buff = Assert.Single(viewModel.VisibleOutputs.Single(output => output.OutputId == "output-0109").Buffs);
        Assert.Equal("acceleration-bomb", buff.BuffId);
        Assert.EndsWith(Path.Combine("Assets", "Buffs", "acceleration-bomb.png"), buff.IconPath);
    }

    private static FightState StateWith(params (string Id, string Value)[] inputs)
    {
        var state = new FightState();
        foreach (var input in inputs)
        {
            state.Accept(new AcceptedInput(input.Id, input.Value, InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        }

        return state;
    }

    private static FightClock CreateRunningClockAt(TimelineConfig config, string logicalTime)
    {
        var manualClock = new ManualMonotonicClock();
        var clock = new FightClock(manualClock, TimelineTime.Parse(config.Clock.InitialTime), config.Sync.CorrectionSpeedPerSecond);
        clock.Start();
        manualClock.Advance(TimelineTime.Parse(logicalTime) - TimelineTime.Parse(config.Clock.InitialTime));
        return clock;
    }
}
