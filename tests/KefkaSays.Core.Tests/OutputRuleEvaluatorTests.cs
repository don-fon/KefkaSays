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

        Assert.Equal(["雷出 · 闲静", "眼静"], Evaluate(config, evaluator, "output-0109", state));
        Assert.Equal(["人前"], Evaluate(config, evaluator, "output-0118", state));
        Assert.Equal(["钢铁"], Evaluate(config, evaluator, "output-0124", state));
        Assert.Equal(["水出 · 闲动", "眼动"], Evaluate(config, evaluator, "output-0134", state));
        Assert.Equal(["人后"], Evaluate(config, evaluator, "output-0142", state));
        Assert.Equal(["眼静", "眼动", "钢铁"], Evaluate(config, evaluator, "output-0148", state));
    }

    [Fact]
    public async Task MissingInputPromptUsesMechanicTitleAndOptionText()
    {
        var config = await LoadConfigAsync();
        var evaluator = new OutputRuleEvaluator(config);

        var lines = Evaluate(config, evaluator, "output-0118", new FightState());

        Assert.Single(lines);
        Assert.Contains("缺少输入", lines[0]);
        Assert.Contains("大十字1", lines[0]);
        Assert.Contains("真 / 假", lines[0]);
        Assert.DoesNotContain("鐪", lines[0]);
    }

    [Fact]
    public async Task OutputLifecycleShowsProgressAndTriggersOnce()
    {
        var config = await LoadConfigAsync();
        var tracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));

        var before = tracker.GetVisibleOutputs(TimelineTime.Parse("01:06.500"), state).Single(output => output.OutputId == "output-0109");
        var firstAtTarget = tracker.GetVisibleOutputs(TimelineTime.Parse("01:09.000"), state).Single(output => output.OutputId == "output-0109");
        var secondAtTarget = tracker.GetVisibleOutputs(TimelineTime.Parse("01:09.100"), state).Single(output => output.OutputId == "output-0109");

        Assert.InRange(before.Progress, 0.4, 0.6);
        Assert.Equal(0, firstAtTarget.Progress);
        Assert.True(firstAtTarget.Triggered);
        Assert.False(secondAtTarget.Triggered);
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
