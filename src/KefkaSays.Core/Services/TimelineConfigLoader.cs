using System.Text.Json;
using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class TimelineConfigLoader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        AllowTrailingCommas = true,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    public async Task<TimelineConfig> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        await using var stream = File.OpenRead(path);
        var config = await JsonSerializer.DeserializeAsync<TimelineConfig>(stream, SerializerOptions, cancellationToken);
        return config ?? throw new TimelineConfigException("Timeline config is empty.");
    }

    public TimelineConfig LoadFromString(string jsonc)
    {
        var config = JsonSerializer.Deserialize<TimelineConfig>(jsonc, SerializerOptions);
        return config ?? throw new TimelineConfigException("Timeline config is empty.");
    }
}
