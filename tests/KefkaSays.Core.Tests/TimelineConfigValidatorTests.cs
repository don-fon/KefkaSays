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
        Assert.Equal("00:15.000", config.Clock.InitialTime);
        Assert.Contains("version", await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc")));
    }

    [Fact]
    public async Task DuplicateInputIdsFailValidation()
    {
        var json = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        json = ReplaceFirst(json, "\"id\": \"chaos2-truth\"", "\"id\": \"chaos1-truth\"");
        var config = _loader.LoadFromString(json);

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("Duplicate input id 'chaos1-truth'"));
    }

    [Fact]
    public async Task UnknownOutputInputReferenceFailsValidation()
    {
        var json = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        json = ReplaceFirst(json, "\"input\": \"chaos1-truth\"", "\"input\": \"missing-input\"");
        var config = _loader.LoadFromString(json);

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("unknown input id 'missing-input'"));
    }

    [Fact]
    public async Task UnknownMechanicBuffIconReferenceFailsValidation()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
        var mechanic = config.Mechanics.Single(item => item.Id == "chaos-grand-cross-1");
        mechanic.Buffs.Clear();
        mechanic.Buffs.Add("missing-buff");

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("unknown buff icon 'missing-buff'"));
    }

    [Fact]
    public async Task UnknownOutputBuffIconReferenceFailsValidation()
    {
        var json = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        json = ReplaceFirst(json, "\"id\": \"output-0104\",", "\"id\": \"output-0104\",\n      \"buffs\": [\"missing-buff\"],");
        var config = _loader.LoadFromString(json);

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("unknown buff icon 'missing-buff'"));
    }

    [Fact]
    public async Task AbsoluteBuffIconPathFailsValidation()
    {
        var json = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        json = ReplaceFirst(json, "\"tts\":", "\"buffIcons\": { \"test-buff\": \"C:/tmp/test.png\" },\n  \"tts\":");
        var config = _loader.LoadFromString(json);

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("path must be relative"));
    }

    [Fact]
    public async Task MissingMapEntryFailsValidation()
    {
        var json = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        json = ReplaceFirst(json, "\"false\": \"眼动\"", "\"not-false\": \"眼动\"");
        var config = _loader.LoadFromString(json);

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("map missing value 'false'"));
    }

    [Fact]
    public async Task OfficialTimelineConfigContainsReadableChineseAndNoMojibake()
    {
        var configText = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        var config = _loader.LoadFromString(configText);

        Assert.Contains("艾克斯迪司", configText);
        Assert.Contains("卡欧斯", configText);
        Assert.Contains("凯夫卡", configText);
        Assert.Contains("雷出 · 闲静", configText);
        Assert.Contains("钢铁", configText);
        Assert.All(CollectUserFacingText(config), AssertReadableText);
    }

    [Fact]
    public async Task OfficialTimelineConfigContainsCorrectedEvents()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));

        Assert.Contains(config.Mechanics, mechanic =>
            mechanic.Id == "kefka-noisy-soul-strike" &&
            mechanic.Start == "00:00.000" &&
            mechanic.Resolve == "00:05.000");
        Assert.Contains(config.Mechanics, mechanic =>
            mechanic.Id == "chaos-grand-cross-3" &&
            mechanic.Start == "00:39.000" &&
            mechanic.Resolve == "00:48.000");
        Assert.Contains(config.Mechanics, mechanic =>
            mechanic.Id == "kefka-magic-release" &&
            mechanic.Start == "01:41.000" &&
            mechanic.Resolve == "01:48.000");
        Assert.DoesNotContain(config.Mechanics, mechanic => mechanic.At is not null && mechanic.Inputs.Count == 0);
    }

    [Fact]
    public async Task OfficialTimelineConfigUsesExtendedOutputWindow()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));

        Assert.Equal(10, config.Display.OutputShowBeforeSeconds);
        Assert.Equal(5, config.Display.OutputKeepAfterSeconds);
    }

    [Fact]
    public async Task OfficialTimelineConfigContainsInstantEventOutputs()
    {
        var config = await _loader.LoadAsync(FindRepoFile("Config", "timeline.jsonc"));
        var outputIds = config.Outputs.Select(output => output.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains("output-0104", outputIds);
        Assert.Contains("output-0129", outputIds);
        Assert.Contains("output-0147", outputIds);
        Assert.Contains("output-0152", outputIds);
        Assert.Contains("output-0153", outputIds);
        Assert.Contains("output-0158", outputIds);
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

    private static string ReplaceFirst(string value, string oldValue, string newValue)
    {
        var index = value.IndexOf(oldValue, StringComparison.Ordinal);
        Assert.True(index >= 0, $"Could not find '{oldValue}'.");
        return value.Remove(index, oldValue.Length).Insert(index, newValue);
    }

    private static IEnumerable<string> CollectUserFacingText(Core.Models.TimelineConfig config)
    {
        yield return config.Name;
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

    private static void AssertReadableText(string text)
    {
        string[] mojibakeMarkers = ["鐪", "鍋", "鑹", "鍑", "閻", "閸", "閼", "闁", "锟", "�"];
        Assert.All(mojibakeMarkers, marker => Assert.DoesNotContain(marker, text));
    }
}
