using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class OutputRuleEvaluatorTests
{
    [Fact]
    public void OutputsEvaluateMapAndConditionalRules()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var evaluator = new OutputRuleEvaluator(config);
        var state = StateWith(
            ("chaos1-truth", "true"),
            ("chaos1-duration", "short"),
            ("chaos2-truth", "false"));

        Assert.Equal(["Mechanic", "Truth true", "First true"], Evaluate(config, evaluator, "output-0109", state));
    }

    [Fact]
    public void MissingInputPromptUsesMechanicTitleAndOptionText()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var evaluator = new OutputRuleEvaluator(config);

        var lines = Evaluate(config, evaluator, "output-0118", new FightState());

        Assert.Equal("Missing base", lines[0]);
        Assert.Equal("缺少输入：Grand Cross 1（true / false）", lines[1]);
        Assert.Equal(OutputLineKind.Normal, EvaluateItems(config, evaluator, "output-0118", new FightState())[0].Kind);
        Assert.Equal(OutputLineKind.Diagnostic, EvaluateItems(config, evaluator, "output-0118", new FightState())[1].Kind);
    }

    [Fact]
    public void ComboMapEvaluatesAcceptedInputCombination()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.Outputs.Add(new OutputConfig
        {
            Id = "combo-output",
            At = "01:30.000",
            Rules =
            [
                new OutputRuleConfig
                {
                    Type = "comboMap",
                    Inputs = ["chaos1-truth", "chaos1-duration"],
                    Map = new Dictionary<string, string>
                    {
                        ["true|short"] = "true short",
                        ["true|long"] = "true long",
                        ["false|short"] = "false short",
                        ["false|long"] = "false long"
                    }
                }
            ]
        });
        var evaluator = new OutputRuleEvaluator(config);
        var state = StateWith(("chaos1-truth", "false"), ("chaos1-duration", "long"));

        Assert.Equal(["false long"], Evaluate(config, evaluator, "combo-output", state));
    }

    [Fact]
    public void ComboMapMissingInputUsesFirstMissingPrompt()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.Outputs.Add(new OutputConfig
        {
            Id = "combo-output",
            At = "01:30.000",
            Rules =
            [
                new OutputRuleConfig
                {
                    Type = "comboMap",
                    Inputs = ["chaos1-truth", "chaos1-duration"],
                    Map = new Dictionary<string, string>
                    {
                        ["true|short"] = "true short",
                        ["true|long"] = "true long",
                        ["false|short"] = "false short",
                        ["false|long"] = "false long"
                    }
                }
            ]
        });
        var evaluator = new OutputRuleEvaluator(config);
        var state = StateWith(("chaos1-truth", "true"));

        var lines = Evaluate(config, evaluator, "combo-output", state);

        Assert.Contains("Grand Cross 1", lines[0]);
        Assert.Contains("short / long", lines[0]);
        Assert.Equal(OutputLineKind.Diagnostic, EvaluateItems(config, evaluator, "combo-output", state)[0].Kind);
    }

    [Fact]
    public void OutputLifecycleShowsProgressAndTriggersOnce()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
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
    public void OutputLifecycleTriggersAtConfiguredTtsCountdown()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config = config with { Tts = config.Tts with { CountdownSeconds = 6 } };
        var tracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));

        var beforeTrigger = tracker.GetVisibleOutputs(TimelineTime.Parse("01:02.900"), state).Single(output => output.OutputId == "output-0109");
        var atTrigger = tracker.GetVisibleOutputs(TimelineTime.Parse("01:03.000"), state).Single(output => output.OutputId == "output-0109");
        var afterTrigger = tracker.GetVisibleOutputs(TimelineTime.Parse("01:03.100"), state).Single(output => output.OutputId == "output-0109");

        Assert.False(beforeTrigger.Triggered);
        Assert.True(atTrigger.Triggered);
        Assert.False(afterTrigger.Triggered);
    }

    [Fact]
    public void OutputLifecycleLimitsVisibleOutputsByPhasePriority()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var tracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));

        var outputs = tracker.GetVisibleOutputs(TimelineTime.Parse("01:48.500"), state);

        Assert.Equal(2, outputs.Count);
        Assert.DoesNotContain(outputs, output => output.OutputId == "output-0147");
        Assert.Equal(DisplayPhase.Current, outputs.Single(output => output.OutputId == "output-0148").Phase);
        Assert.Equal(DisplayPhase.Upcoming, outputs.Single(output => output.OutputId == "output-0152").Phase);
    }

    [Fact]
    public void OutputLifecycleExposesConfiguredBuffIcons()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.BuffIcons["acceleration-bomb"] = "Assets/Buffs/acceleration-bomb.png";
        config.Outputs.Single(output => output.Id == "output-0109").Buffs.Add("acceleration-bomb");
        var tracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var state = StateWith(("chaos1-truth", "true"), ("chaos1-duration", "short"));

        var outputs = tracker.GetVisibleOutputs(TimelineTime.Parse("01:05.000"), state);

        var buff = Assert.Single(outputs.Single(output => output.OutputId == "output-0109").Buffs);
        Assert.Equal("acceleration-bomb", buff.Id);
        Assert.Equal("Assets/Buffs/acceleration-bomb.png", buff.IconPath);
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

    private static IReadOnlyList<OutputLine> EvaluateItems(
        TimelineConfig config,
        OutputRuleEvaluator evaluator,
        string outputId,
        FightState state)
    {
        var output = config.Outputs.Single(item => item.Id == outputId);
        return evaluator.Evaluate(output, state).LineItems;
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
}
