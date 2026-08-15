using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class TimelineConfigValidatorTests
{
    private readonly TimelineConfigLoader _loader = new();
    private readonly TimelineConfigValidator _validator = new();

    [Fact]
    public async Task OfficialTimelineConfigValidates()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));

        var result = _validator.Validate(config);

        Assert.True(result.IsValid, string.Join(Environment.NewLine, result.Errors));
        Assert.Equal("00:12.000", config.Clock.InitialTime);
        var configText = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        Assert.DoesNotContain("\"version\"", configText);
        Assert.DoesNotContain("\"name\"", configText);
    }

    [Fact]
    public void DuplicateInputIdsFailValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var mechanic = config.Mechanics.Single(item => item.Id == "chaos-grand-cross-2");
        mechanic.Inputs[0] = mechanic.Inputs[0] with { Id = "chaos1-truth" };

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("Duplicate input id 'chaos1-truth'"));
    }

    [Fact]
    public void UnknownOutputInputReferenceFailsValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var output = config.Outputs.Single(item => item.Id == "output-0109");
        output.Rules[2] = output.Rules[2] with { Input = "missing-input" };

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("unknown input id 'missing-input'"));
    }

    [Fact]
    public void UnknownMechanicBuffIconReferenceFailsValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var mechanic = config.Mechanics.Single(item => item.Id == "chaos-grand-cross-1");
        mechanic.Buffs.Add("missing-buff");

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("unknown buff icon 'missing-buff'"));
    }

    [Fact]
    public void UnknownOutputBuffIconReferenceFailsValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.Outputs.Single(item => item.Id == "output-0104").Buffs.Add("missing-buff");

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("unknown buff icon 'missing-buff'"));
    }

    [Fact]
    public void UnknownTtsExcludedOutputReferenceFailsValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.Tts.ExcludedOutputIds.Add("missing-output");

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("tts.excludedOutputIds references unknown output id 'missing-output'"));
    }

    [Theory]
    [InlineData(-1, 1, 0, "tts.volume must be between 0 and 100.")]
    [InlineData(101, 1, 0, "tts.volume must be between 0 and 100.")]
    [InlineData(100, 0, 0, "tts.repeatCount must be positive.")]
    [InlineData(100, 1, -0.1, "tts.repeatIntervalSeconds cannot be negative.")]
    public void InvalidTtsPlaybackSettingsFailValidation(
        int volume,
        int repeatCount,
        double repeatIntervalSeconds,
        string expectedError)
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig() with
        {
            Tts = new TtsConfig
            {
                Volume = volume,
                RepeatCount = repeatCount,
                RepeatIntervalSeconds = repeatIntervalSeconds
            }
        };

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains(expectedError));
    }

    [Theory]
    [InlineData("unknown", "gameText has unknown operation type 'unknown'.")]
    [InlineData("key", "gameText key operation key is required.")]
    [InlineData("text", "gameText text operation text is required.")]
    public void InvalidGameTextOperationsFailValidation(string type, string expectedError)
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig() with
        {
            GameText = new GameTextConfig
            {
                Operations =
                [
                    new GameTextOperationConfig { Type = type }
                ]
            }
        };

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains(expectedError));
    }

    [Fact]
    public void InvalidGameTextKeyAndDelayFailValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig() with
        {
            GameText = new GameTextConfig
            {
                Operations =
                [
                    new GameTextOperationConfig { Type = "key", Key = "F13" },
                    new GameTextOperationConfig { Type = "delay", DelayMs = -1 }
                ],
                ExcludedOutputIds = ["missing-output"]
            }
        };

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("gameText key operation has unsupported key 'F13'."));
        Assert.Contains(result.Errors, error => error.Contains("gameText delay operation delayMs cannot be negative."));
        Assert.Contains(result.Errors, error => error.Contains("gameText.excludedOutputIds references unknown output id 'missing-output'"));
    }

    [Theory]
    [InlineData(0, 560, 1, "display.overlayWidth must be positive.")]
    [InlineData(532, 0, 1, "display.overlayHeight must be positive.")]
    [InlineData(532, 560, -0.1, "display.overlayOpacity must be between 0 and 1.")]
    [InlineData(532, 560, 1.1, "display.overlayOpacity must be between 0 and 1.")]
    public void InvalidOverlayAppearanceSettingsFailValidation(
        double overlayWidth,
        double overlayHeight,
        double overlayOpacity,
        string expectedError)
    {
        var baseConfig = TestTimelineConfigFactory.CreateOutputConfig();
        var config = baseConfig with
        {
            Display = baseConfig.Display with
            {
                OverlayWidth = overlayWidth,
                OverlayHeight = overlayHeight,
                OverlayOpacity = overlayOpacity
            }
        };

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains(expectedError));
    }

    [Fact]
    public void AbsoluteBuffIconPathFailsValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.BuffIcons["test-buff"] = "C:/tmp/test.png";

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("path must be relative"));
    }

    [Fact]
    public void TitlelessOutputSpanCanValidate()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        config.BuffIcons["test-buff"] = "Assets/Buffs/test-buff.png";
        config.Outputs.Add(new OutputConfig
        {
            Id = "titleless-span",
            Start = "01:00.000",
            Resolve = "01:05.000",
            Title = "",
            Buffs = ["test-buff"],
            Rules =
            [
                new OutputRuleConfig { Type = "literal", Text = "Resolve" }
            ]
        });

        var result = _validator.Validate(config);

        Assert.True(result.IsValid, string.Join(Environment.NewLine, result.Errors));
    }

    [Fact]
    public void MissingMapEntryFailsValidation()
    {
        var config = TestTimelineConfigFactory.CreateOutputConfig();
        var output = config.Outputs.Single(item => item.Id == "output-0109");
        output.Rules[2].Map.Remove("false");

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("map missing value 'false'"));
    }

    [Fact]
    public void IncompleteComboMapFailsValidation()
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
                        ["false|short"] = "false short"
                    }
                }
            ]
        });

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("comboMap missing key 'false|long'"));
    }

    [Fact]
    public async Task OfficialTimelineConfigUserFacingTextHasNoReplacementCharacters()
    {
        var configText = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        var config = _loader.LoadFromString(configText);

        Assert.DoesNotContain("锟", configText);
        Assert.DoesNotContain("�", configText);
        Assert.All(CollectUserFacingText(config), text =>
        {
            Assert.DoesNotContain("锟", text);
            Assert.DoesNotContain("�", text);
        });
    }

    [Fact]
    public async Task OfficialTimelineConfigUsesExtendedOutputWindow()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));

        Assert.Equal(532, config.Display.OverlayWidth);
        Assert.Equal(560, config.Display.OverlayHeight);
        Assert.InRange(config.Display.OverlayOpacity, 0, 1);
        Assert.Equal(10, config.Display.OutputShowBeforeSeconds);
        Assert.Equal(5, config.Display.OutputKeepAfterSeconds);
    }

    [Fact]
    public async Task OfficialTimelineConfigContainsInstantEventOutputs()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
        var outputIds = config.Outputs.Select(output => output.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.DoesNotContain("output-0104", outputIds);
        Assert.DoesNotContain("output-0129", outputIds);
        Assert.Contains("output-0147", outputIds);
        Assert.Contains("output-0148-thunder-ice", outputIds);
        Assert.DoesNotContain("output-0152", outputIds);
        Assert.DoesNotContain("output-0153", outputIds);
        Assert.DoesNotContain("output-0158", outputIds);
    }

    [Fact]
    public async Task OfficialTimelineConfigEnablesTtsExceptThunderIceOutput()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));

        Assert.True(config.Tts.Enabled);
        Assert.Equal(10, config.Tts.CountdownSeconds);
        Assert.Equal(100, config.Tts.Volume);
        Assert.Equal(2, config.Tts.RepeatCount);
        Assert.Equal(1.0, config.Tts.RepeatIntervalSeconds);
        Assert.Contains("output-0148-thunder-ice", config.Tts.ExcludedOutputIds);
    }

    [Fact]
    public async Task OfficialTimelineConfigDefinesDisabledGameTextOutput()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));

        Assert.False(config.GameText.Enabled);
        Assert.True(config.GameText.SplitLines);
        Assert.Empty(config.GameText.ExcludedOutputIds);
        Assert.Contains(
            config.GameText.Operations,
            operation => operation.Type == "text" && operation.Text?.Contains("{text}", StringComparison.Ordinal) == true);
        Assert.True(config.GameText.Operations.Count(operation => operation.Type == "key" && operation.Key == "Enter") >= 2);
        Assert.All(
            config.GameText.Operations.Where(operation => operation.Type == "delay"),
            operation => Assert.True(operation.DelayMs >= 0));
    }

    private static IEnumerable<string> CollectUserFacingText(TimelineConfig config)
    {
        foreach (var region in config.Regions.Values)
        {
            yield return region.Title;
        }

        foreach (var mechanic in config.Mechanics)
        {
            yield return mechanic.Title;
            foreach (var input in mechanic.Inputs)
            {
                yield return input.Left.Text;
                yield return input.Right.Text;
            }
        }

        foreach (var output in config.Outputs)
        {
            foreach (var rule in output.Rules)
            {
                foreach (var text in rule.Map.Values)
                {
                    yield return text;
                }

                if (!string.IsNullOrWhiteSpace(rule.Text))
                {
                    yield return rule.Text;
                }
            }
        }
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
