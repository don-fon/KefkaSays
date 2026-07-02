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
    public async Task MissingMapEntryFailsValidation()
    {
        var json = await File.ReadAllTextAsync(FindRepoFile("Config", "timeline.jsonc"));
        json = ReplaceFirst(json, "\"false\": \"鐪煎姩\"", "\"not-false\": \"鐪煎姩\"");
        var config = _loader.LoadFromString(json);

        var result = _validator.Validate(config);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("map missing value 'false'"));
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
}
