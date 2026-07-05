using KefkaSays.Core.Models;

namespace KefkaSays.Core.Tests;

internal static class TestTimelineConfigFactory
{
    public static TimelineConfig CreateTimelineDisplayConfig()
    {
        var config = CreateBaseConfig();
        config.Mechanics.AddRange(
        [
            Mechanic(
                "chaos-grand-cross-1",
                "chaos",
                "Grand Cross 1",
                "00:10.000",
                "00:19.000",
                [
                    Input("chaos1-truth", 1, "00:10.000", "true", "false"),
                    Input("chaos1-duration", 4, "00:19.000", "short", "long")
                ]),
            Mechanic(
                "chaos-grand-cross-2",
                "chaos",
                "Grand Cross 2",
                "00:25.000",
                "00:34.000",
                [Input("chaos2-truth", 5, "00:25.000", "true", "false")]),
            Mechanic(
                "chaos-grand-cross-3",
                "chaos",
                "Grand Cross 3",
                "00:39.000",
                "00:48.000",
                [])
        ]);

        return config;
    }

    public static TimelineConfig CreateOutputConfig()
    {
        var config = CreateTimelineDisplayConfig();
        config.Outputs.AddRange(
        [
            Output(
                "output-0104",
                "01:04.000",
                [new OutputRuleConfig { Type = "literal", Text = "Event A" }]),
            Output(
                "output-0109",
                "01:09.000",
                [
                    new OutputRuleConfig { Type = "literal", Text = "Mechanic" },
                    new OutputRuleConfig
                    {
                        Type = "conditionalMap",
                        Condition = "chaos1-duration",
                        EqualsValue = "short",
                        Then = "chaos1-truth",
                        Else = "chaos2-truth",
                        Map = new Dictionary<string, string>
                        {
                            ["true"] = "Truth true",
                            ["false"] = "Truth false"
                        }
                    },
                    new OutputRuleConfig
                    {
                        Type = "map",
                        Input = "chaos1-truth",
                        Map = new Dictionary<string, string>
                        {
                            ["true"] = "First true",
                            ["false"] = "First false"
                        }
                    }
                ]),
            Output(
                "output-0118",
                "01:18.000",
                [
                    new OutputRuleConfig { Type = "literal", Text = "Missing base" },
                    new OutputRuleConfig
                    {
                        Type = "map",
                        Input = "chaos1-truth",
                        Map = new Dictionary<string, string>
                        {
                            ["true"] = "Front",
                            ["false"] = "Back"
                        }
                    }
                ]),
            Output(
                "output-0147",
                "01:47.000",
                [new OutputRuleConfig { Type = "literal", Text = "Past output" }]),
            Output(
                "output-0148",
                "01:48.000",
                [new OutputRuleConfig { Type = "literal", Text = "Current output" }]),
            Output(
                "output-0152",
                "01:52.000",
                [new OutputRuleConfig { Type = "literal", Text = "Upcoming output" }])
        ]);

        return config;
    }

    private static TimelineConfig CreateBaseConfig()
    {
        return new TimelineConfig
        {
            Version = 1,
            Name = "Test Timeline",
            Clock = new ClockConfig
            {
                InitialTime = "00:15.000",
                StartMode = "FirstValidInput",
                RefreshIntervalMs = 50
            },
            Hotkeys = new HotkeyConfig { Left = "PageUp", Right = "PageDown" },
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
                OutputShowBeforeSeconds = 10,
                OutputKeepAfterSeconds = 5,
                MaxCardsPerRegion = 2
            },
            Regions = new Dictionary<string, RegionConfig>
            {
                ["chaos"] = new() { Title = "Chaos", Position = "TopRight" },
                ["output"] = new() { Position = "BottomRight" }
            }
        };
    }

    private static MechanicConfig Mechanic(
        string id,
        string region,
        string title,
        string start,
        string resolve,
        List<InputConfig> inputs)
    {
        return new MechanicConfig
        {
            Id = id,
            Region = region,
            Title = title,
            Start = start,
            Resolve = resolve,
            Inputs = inputs
        };
    }

    private static InputConfig Input(
        string id,
        int order,
        string enableAt,
        string leftValue,
        string rightValue)
    {
        return new InputConfig
        {
            Id = id,
            Order = order,
            EnableAt = enableAt,
            EarlyEnableSeconds = 5,
            Left = new InputOption { Value = leftValue, Text = leftValue },
            Right = new InputOption { Value = rightValue, Text = rightValue }
        };
    }

    private static OutputConfig Output(string id, string at, List<OutputRuleConfig> rules)
    {
        return new OutputConfig
        {
            Id = id,
            At = at,
            Rules = rules
        };
    }
}
