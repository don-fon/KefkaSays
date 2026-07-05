using System.IO;
using KefkaSays.App.ViewModels;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.Tests;

public sealed class OutputRegionViewModelTests
{
    [Fact]
    public async Task RefreshExposesAllVisibleOutputsWhenWindowsOverlap()
    {
        var config = await new TimelineConfigLoader().LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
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
    public async Task RefreshExposesPhaseStylesForOverlappingOutputs()
    {
        var config = await new TimelineConfigLoader().LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("chaos2-truth", "false", InputSide.Right, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("exdeath1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("exdeath1-element", "fire", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("exdeath2-truth", "false", InputSide.Right, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("kefka-thunder", "true", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("kefka-ice", "false", InputSide.Right, InputSource.Mouse, TimeSpan.Zero));
        var clock = CreateRunningClockAt(config, "01:48.500");
        var viewModel = new OutputRegionViewModel(
            new OutputLifecycleTracker(config, new OutputRuleEvaluator(config)),
            state,
            clock);

        Assert.Equal("Past", viewModel.VisibleOutputs.Single(output => output.OutputId == "output-0147").PhaseStyle);
        Assert.Equal("Current", viewModel.VisibleOutputs.Single(output => output.OutputId == "output-0148").PhaseStyle);
        Assert.Equal("Upcoming", viewModel.VisibleOutputs.Single(output => output.OutputId == "output-0152").PhaseStyle);
    }

    [Fact]
    public async Task RefreshExposesConfiguredOutputBuffIcons()
    {
        var config = await new TimelineConfigLoader().LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
        config.BuffIcons["加速度炸弹"] = "Assets/Buffs/加速度炸弹.png";
        config.Outputs.Single(output => output.Id == "output-0109").Buffs.Add("加速度炸弹");
        var state = new FightState();
        state.Accept(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        state.Accept(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.Zero));
        var clock = CreateRunningClockAt(config, "01:05.000");
        var viewModel = new OutputRegionViewModel(
            new OutputLifecycleTracker(config, new OutputRuleEvaluator(config)),
            state,
            clock);

        var buff = Assert.Single(viewModel.VisibleOutputs.Single(output => output.OutputId == "output-0109").Buffs);
        Assert.Equal("加速度炸弹", buff.BuffId);
        Assert.EndsWith(Path.Combine("Assets", "Buffs", "加速度炸弹.png"), buff.IconPath);
    }

    private static FightClock CreateRunningClockAt(TimelineConfig config, string logicalTime)
    {
        var manualClock = new ManualMonotonicClock();
        var clock = new FightClock(manualClock, TimelineTime.Parse(config.Clock.InitialTime), config.Sync.CorrectionSpeedPerSecond);
        clock.Start();
        manualClock.Advance(TimelineTime.Parse(logicalTime) - TimelineTime.Parse(config.Clock.InitialTime));
        return clock;
    }

    private static string FindRepoFile(params string[] pathParts)
    {
        var candidate = Path.Combine(new[] { FindRepoDirectory() }.Concat(pathParts).ToArray());
        if (!File.Exists(candidate))
        {
            throw new FileNotFoundException($"Could not find {candidate}.");
        }

        return candidate;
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
