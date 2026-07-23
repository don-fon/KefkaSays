using System.Text.Json;
using System.Text.Json.Serialization;

namespace KefkaSays.Core.Models;

public sealed record TimelineConfig
{
    public ClockConfig Clock { get; init; } = new();
    public HotkeyConfig Hotkeys { get; init; } = new();
    public SyncConfig Sync { get; init; } = new();
    public DisplayConfig Display { get; init; } = new();
    public Dictionary<string, RegionConfig> Regions { get; init; } = [];
    public List<MechanicConfig> Mechanics { get; init; } = [];
    public List<OutputConfig> Outputs { get; init; } = [];
    public Dictionary<string, string> BuffIcons { get; init; } = [];
    public TtsConfig Tts { get; init; } = new();
    public GameTextConfig GameText { get; init; } = new();
    public Dictionary<string, JsonElement> Images { get; init; } = [];

    [JsonIgnore]
    public IEnumerable<InputConfig> Inputs => Mechanics.SelectMany(mechanic => mechanic.Inputs);
}

public sealed record ClockConfig
{
    public string InitialTime { get; init; } = "";
    public int RefreshIntervalMs { get; init; }
}

public sealed record HotkeyConfig
{
    public string Left { get; init; } = "";
    public string Right { get; init; } = "";
}

public sealed record SyncConfig
{
    public bool Enabled { get; init; }
    public double MaxInputDelaySeconds { get; init; }
}

public sealed record DisplayConfig
{
    public double OverlayWidth { get; init; } = 532;
    public double OverlayHeight { get; init; } = 560;
    public double OverlayOpacity { get; init; } = 1;
    public double MechanicShowBeforeSeconds { get; init; }
    public double MechanicKeepAfterSeconds { get; init; }
    public double MechanicIdleKeepAfterSeconds { get; init; }
    public double OutputShowBeforeSeconds { get; init; }
    public double OutputKeepAfterSeconds { get; init; }
    public int MaxCardsPerRegion { get; init; }
}

public sealed record RegionConfig
{
    public string Title { get; init; } = "";
    public string Position { get; init; } = "";
}

public sealed record MechanicConfig
{
    public string Id { get; init; } = "";
    public string Region { get; init; } = "";
    public string Title { get; init; } = "";
    public string? Start { get; init; }
    public string? Resolve { get; init; }
    public string? At { get; init; }
    public List<string> Buffs { get; init; } = [];
    public List<InputConfig> Inputs { get; init; } = [];
}

public sealed record InputConfig
{
    public string Id { get; init; } = "";
    public int Order { get; init; }
    public string EnableAt { get; init; } = "";
    public double EarlyEnableSeconds { get; init; }
    public InputOption Left { get; init; } = new();
    public InputOption Right { get; init; } = new();

    [JsonIgnore]
    public string DisplayText => $"{Left.Text} / {Right.Text}";
}

public sealed record InputOption
{
    public string Value { get; init; } = "";
    public string Text { get; init; } = "";
}

public sealed record OutputConfig
{
    public string Id { get; init; } = "";
    public string? At { get; init; }
    public string? Start { get; init; }
    public string? Resolve { get; init; }
    public string Title { get; init; } = "";
    public List<string> Buffs { get; init; } = [];
    public List<OutputRuleConfig> Rules { get; init; } = [];
}

public sealed record OutputRuleConfig
{
    public string Type { get; init; } = "";
    public string? Input { get; init; }
    public List<string> Inputs { get; init; } = [];
    public string? Condition { get; init; }
    [JsonPropertyName("equals")]
    public string? EqualsValue { get; init; }
    public string? Then { get; init; }
    public string? Else { get; init; }
    public string? Text { get; init; }
    public Dictionary<string, string> Map { get; init; } = [];
}

public sealed record TtsConfig
{
    public bool Enabled { get; init; }
    public int CountdownSeconds { get; init; }
    public int Volume { get; init; } = 100;
    public int RepeatCount { get; init; } = 1;
    public double RepeatIntervalSeconds { get; init; }
    public List<string> ExcludedOutputIds { get; init; } = [];
}

public sealed record GameTextConfig
{
    public bool Enabled { get; init; }
    public bool SplitLines { get; init; }
    public List<GameTextOperationConfig> Operations { get; init; } = [];
    public List<string> ExcludedOutputIds { get; init; } = [];
}

public sealed record GameTextOperationConfig
{
    public string Type { get; init; } = "";
    public string? Key { get; init; }
    public string? Text { get; init; }
    public int DelayMs { get; init; }
}
