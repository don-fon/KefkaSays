using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class OutputRuleEvaluatorTests
{
    private readonly TimelineConfigLoader _loader = new();

    [Fact]
    public async Task OfficialOutputsEvaluateExpectedLines()
    {
        var config = await LoadConfigAsync();
        var evaluator = new OutputRuleEvaluator(config);
        var state = StateWith(
            ("chaos1-truth", "true"),
            ("chaos1-duration", "short"),
            ("chaos2-truth", "false"),
            ("exdeath1-truth", "true"),
            ("exdeath1-element", "fire"),
            ("exdeath2-truth", "false"),
            ("kefka-thunder", "true"),
            ("kefka-ice", "false"));

        Assert.Equal(["亚拉戈领域 / 超越死亡"], Evaluate(config, evaluator, "output-0104", state));
        Assert.Equal(["压缩水 / 叉形闪电 / 加速度炸弹", "雷出 · 闲静", "眼静"], Evaluate(config, evaluator, "output-0109", state));
        Assert.Equal(["诅咒之嚎", "人前"], Evaluate(config, evaluator, "output-0118", state));
        Assert.Equal(["混沌之火放置", "钢铁"], Evaluate(config, evaluator, "output-0124", state));
        Assert.Equal(["混沌之火判定"], Evaluate(config, evaluator, "output-0129", state));
        Assert.Equal(["压缩水 / 叉形闪电 / 加速度炸弹", "水出 · 闲动", "眼动"], Evaluate(config, evaluator, "output-0134", state));
        Assert.Equal(["诅咒之嚎", "人后"], Evaluate(config, evaluator, "output-0142", state));
        Assert.Equal(["混沌之水放置"], Evaluate(config, evaluator, "output-0147", state));
        Assert.Equal(["魔法放出", "劈啪啪暴雷 / 扩大大冰封预兆", "暴雷：真", "大冰封：假", "钢铁"], Evaluate(config, evaluator, "output-0148", state));
        Assert.Equal(["混沌之水判定"], Evaluate(config, evaluator, "output-0152", state));
        Assert.Equal(["劈啪啪暴雷 / 扩大大冰封判定"], Evaluate(config, evaluator, "output-0153", state));
        Assert.Equal(["制裁之光 / 扑腾腾究极"], Evaluate(config, evaluator, "output-0158", state));
    }

    [Fact]
    public async Task MissingInputPromptUsesMechanicTitleAndOptionText()
    {
        var config = await LoadConfigAsync();
        var evaluator = new OutputRuleEvaluator(config);

        var lines = Evaluate(config, evaluator, "output-0118", new FightState());

        Assert.Equal("诅咒之嚎", lines[0]);
        Assert.Equal("缺少输入：大十字1（真 / 假）", lines[1]);
    }

    [Fact]
    public async Task OutputLifecycleShowsProgressAndTriggersOnce()
    {
        var config = await LoadConfigAsync();
        var tracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));

        var atShowStart = tracker.GetVisibleOutputs(TimelineTime.Parse("00:59.000"), state).Single(output => output.OutputId == "output-0109");
        var before = tracker.GetVisibleOutputs(TimelineTime.Parse("01:06.500"), state).Single(output => output.OutputId == "output-0109");
        var firstAtTarget = tracker.GetVisibleOutputs(TimelineTime.Parse("01:09.000"), state).Single(output => output.OutputId == "output-0109");
        var afterTarget = tracker.GetVisibleOutputs(TimelineTime.Parse("01:14.000"), state).Single(output => output.OutputId == "output-0109");
        var secondAtTarget = tracker.GetVisibleOutputs(TimelineTime.Parse("01:09.100"), state).Single(output => output.OutputId == "output-0109");

        Assert.Equal(1, atShowStart.Progress);
        Assert.InRange(before.Progress, 0.2, 0.3);
        Assert.Equal(0, firstAtTarget.Progress);
        Assert.Equal(0, afterTarget.Progress);
        Assert.True(firstAtTarget.Triggered);
        Assert.False(secondAtTarget.Triggered);
    }

    [Fact]
    public async Task OutputLifecycleExposesUpcomingCurrentAndPastPhases()
    {
        var config = await LoadConfigAsync();
        var tracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var state = StateWith(
            ("chaos1-truth", "true"),
            ("chaos1-duration", "short"),
            ("chaos2-truth", "false"),
            ("exdeath1-truth", "true"),
            ("exdeath1-element", "fire"),
            ("exdeath2-truth", "false"),
            ("kefka-thunder", "true"),
            ("kefka-ice", "false"));

        var outputs = tracker.GetVisibleOutputs(TimelineTime.Parse("01:48.500"), state);

        Assert.Equal(DisplayPhase.Past, outputs.Single(output => output.OutputId == "output-0147").Phase);
        Assert.Equal(DisplayPhase.Current, outputs.Single(output => output.OutputId == "output-0148").Phase);
        Assert.Equal(DisplayPhase.Upcoming, outputs.Single(output => output.OutputId == "output-0152").Phase);
    }

    [Fact]
    public async Task OutputLifecycleExposesConfiguredBuffIcons()
    {
        var config = await LoadConfigAsync();
        config.BuffIcons["加速度炸弹"] = "Assets/Buffs/加速度炸弹.png";
        config.Outputs.Single(output => output.Id == "output-0109").Buffs.Add("加速度炸弹");
        var tracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));

        var outputs = tracker.GetVisibleOutputs(TimelineTime.Parse("01:05.000"), state);

        var buff = Assert.Single(outputs.Single(output => output.OutputId == "output-0109").Buffs);
        Assert.Equal("加速度炸弹", buff.Id);
        Assert.Equal("Assets/Buffs/加速度炸弹.png", buff.IconPath);
    }

    private static IReadOnlyList<string> Evaluate(
        TimelineConfig config,
        OutputRuleEvaluator evaluator,
        string outputId,
        FightState state)
    {
        var output = config.Outputs.Single(item => item.Id == outputId);
        return evaluator.Evaluate(output, state).Lines;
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

    private Task<TimelineConfig> LoadConfigAsync() => _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));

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
