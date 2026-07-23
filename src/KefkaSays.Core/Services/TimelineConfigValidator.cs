using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class TimelineConfigValidator
{
    private static readonly HashSet<string> KnownRuleTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "map",
        "conditionalMap",
        "comboMap",
        "literal"
    };

    private static readonly HashSet<string> KnownGameTextKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "Enter",
        "Escape",
        "Tab",
        "Space",
        "Backspace",
        "Delete",
        "Left",
        "Up",
        "Right",
        "Down"
    };

    public TimelineValidationResult Validate(TimelineConfig config)
    {
        var errors = new List<string>();

        Require(config.Clock is not null, "clock is required.", errors);
        Require(config.Hotkeys is not null, "hotkeys is required.", errors);
        Require(config.Sync is not null, "sync is required.", errors);
        Require(config.Display is not null, "display is required.", errors);
        Require(config.Regions.Count > 0, "regions are required.", errors);
        Require(config.Mechanics.Count > 0, "mechanics are required.", errors);
        Require(config.Outputs.Count > 0, "outputs are required.", errors);

        ValidateClock(config, errors);
        ValidateDisplay(config, errors);
        ValidateBuffIcons(config, errors);
        ValidateMechanics(config, errors);
        ValidateOutputs(config, errors);
        ValidateTts(config, errors);
        ValidateGameText(config, errors);

        return errors.Count == 0
            ? TimelineValidationResult.Success()
            : TimelineValidationResult.Failure(errors);
    }

    public void ValidateOrThrow(TimelineConfig config)
    {
        var result = Validate(config);
        if (!result.IsValid)
        {
            throw new TimelineConfigException(string.Join(Environment.NewLine, result.Errors));
        }
    }

    private static void ValidateClock(TimelineConfig config, List<string> errors)
    {
        if (!TimelineTime.TryParse(config.Clock.InitialTime, out _))
        {
            errors.Add("clock.initialTime must use mm:ss.fff format.");
        }

        Require(config.Clock.RefreshIntervalMs > 0, "clock.refreshIntervalMs must be positive.", errors);
    }

    private static void ValidateDisplay(TimelineConfig config, List<string> errors)
    {
        Require(config.Display.OverlayWidth > 0, "display.overlayWidth must be positive.", errors);
        Require(config.Display.OverlayHeight > 0, "display.overlayHeight must be positive.", errors);
        Require(config.Display.OverlayOpacity is >= 0 and <= 1, "display.overlayOpacity must be between 0 and 1.", errors);
        Require(config.Display.MechanicShowBeforeSeconds >= 0, "display.mechanicShowBeforeSeconds cannot be negative.", errors);
        Require(config.Display.MechanicKeepAfterSeconds >= 0, "display.mechanicKeepAfterSeconds cannot be negative.", errors);
        Require(config.Display.MechanicIdleKeepAfterSeconds >= 0, "display.mechanicIdleKeepAfterSeconds cannot be negative.", errors);
        Require(config.Display.OutputShowBeforeSeconds >= 0, "display.outputShowBeforeSeconds cannot be negative.", errors);
        Require(config.Display.OutputKeepAfterSeconds >= 0, "display.outputKeepAfterSeconds cannot be negative.", errors);
        Require(config.Display.MaxCardsPerRegion > 0, "display.maxCardsPerRegion must be positive.", errors);
    }

    private static void ValidateMechanics(TimelineConfig config, List<string> errors)
    {
        var mechanicIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var inputIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var orders = new HashSet<int>();

        foreach (var mechanic in config.Mechanics)
        {
            Require(!string.IsNullOrWhiteSpace(mechanic.Id), "mechanic id is required.", errors);
            if (!mechanicIds.Add(mechanic.Id))
            {
                errors.Add($"Duplicate mechanic id '{mechanic.Id}'.");
            }

            if (!config.Regions.ContainsKey(mechanic.Region))
            {
                errors.Add($"Mechanic '{mechanic.Id}' uses unknown region '{mechanic.Region}'.");
            }

            ValidateMechanicTime(mechanic, errors);
            ValidateMechanicBuffs(mechanic, config.BuffIcons, errors);

            foreach (var input in mechanic.Inputs)
            {
                Require(!string.IsNullOrWhiteSpace(input.Id), $"Mechanic '{mechanic.Id}' has an input without id.", errors);
                if (!inputIds.Add(input.Id))
                {
                    errors.Add($"Duplicate input id '{input.Id}'.");
                }

                if (input.Order <= 0 || !orders.Add(input.Order))
                {
                    errors.Add($"Input '{input.Id}' order must be unique and positive.");
                }

            if (!TimelineTime.TryParse(input.EnableAt, out _))
                {
                    errors.Add($"Input '{input.Id}' enableAt must use mm:ss.fff format.");
                }

                Require(!string.IsNullOrWhiteSpace(input.Left.Value), $"Input '{input.Id}' left value is required.", errors);
                Require(!string.IsNullOrWhiteSpace(input.Right.Value), $"Input '{input.Id}' right value is required.", errors);
                Require(!string.IsNullOrWhiteSpace(input.Left.Text), $"Input '{input.Id}' left text is required.", errors);
                Require(!string.IsNullOrWhiteSpace(input.Right.Text), $"Input '{input.Id}' right text is required.", errors);
            }
        }
    }

    private static void ValidateBuffIcons(TimelineConfig config, List<string> errors)
    {
        foreach (var (buffId, iconPath) in config.BuffIcons)
        {
            Require(!string.IsNullOrWhiteSpace(buffId), "buffIcons contains an empty buff id.", errors);
            Require(!string.IsNullOrWhiteSpace(iconPath), $"Buff icon '{buffId}' path is required.", errors);
            if (!string.IsNullOrWhiteSpace(iconPath) && Path.IsPathRooted(iconPath))
            {
                errors.Add($"Buff icon '{buffId}' path must be relative.");
            }
        }
    }

    private static void ValidateMechanicBuffs(
        MechanicConfig mechanic,
        IReadOnlyDictionary<string, string> buffIcons,
        List<string> errors)
    {
        foreach (var buffId in mechanic.Buffs)
        {
            if (string.IsNullOrWhiteSpace(buffId))
            {
                errors.Add($"Mechanic '{mechanic.Id}' has an empty buff icon reference.");
                continue;
            }

            if (!buffIcons.ContainsKey(buffId))
            {
                errors.Add($"Mechanic '{mechanic.Id}' references unknown buff icon '{buffId}'.");
            }
        }
    }

    private static void ValidateMechanicTime(MechanicConfig mechanic, List<string> errors)
    {
        if (mechanic.At is not null)
        {
            if (!TimelineTime.TryParse(mechanic.At, out _))
            {
                errors.Add($"Mechanic '{mechanic.Id}' at must use mm:ss.fff format.");
            }

            return;
        }

        if (!TimelineTime.TryParse(mechanic.Start, out var start) || !TimelineTime.TryParse(mechanic.Resolve, out var resolve))
        {
            errors.Add($"Mechanic '{mechanic.Id}' must provide valid start/resolve or at time.");
            return;
        }

        if (resolve <= start)
        {
            errors.Add($"Mechanic '{mechanic.Id}' resolve must be after start.");
        }
    }

    private static void ValidateOutputs(TimelineConfig config, List<string> errors)
    {
        var inputs = new Dictionary<string, InputConfig>(StringComparer.OrdinalIgnoreCase);
        foreach (var input in config.Inputs)
        {
            inputs.TryAdd(input.Id, input);
        }
        var outputIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var output in config.Outputs)
        {
            Require(!string.IsNullOrWhiteSpace(output.Id), "output id is required.", errors);
            if (!outputIds.Add(output.Id))
            {
                errors.Add($"Duplicate output id '{output.Id}'.");
            }

            ValidateOutputTime(output, errors);

            foreach (var rule in output.Rules)
            {
                ValidateRule(output.Id, rule, inputs, errors);
            }

            ValidateOutputBuffs(output, config.BuffIcons, errors);
        }
    }

    private static void ValidateTts(TimelineConfig config, List<string> errors)
    {
        Require(config.Tts.CountdownSeconds >= 0, "tts.countdownSeconds cannot be negative.", errors);
        Require(config.Tts.Volume is >= 0 and <= 100, "tts.volume must be between 0 and 100.", errors);
        Require(config.Tts.RepeatCount > 0, "tts.repeatCount must be positive.", errors);
        Require(config.Tts.RepeatIntervalSeconds >= 0, "tts.repeatIntervalSeconds cannot be negative.", errors);

        var outputIds = config.Outputs
            .Select(output => output.Id)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var outputId in config.Tts.ExcludedOutputIds)
        {
            if (string.IsNullOrWhiteSpace(outputId))
            {
                errors.Add("tts.excludedOutputIds contains an empty output id.");
                continue;
            }

            if (!outputIds.Contains(outputId))
            {
                errors.Add($"tts.excludedOutputIds references unknown output id '{outputId}'.");
            }
        }
    }

    private static void ValidateGameText(TimelineConfig config, List<string> errors)
    {
        var outputIds = config.Outputs
            .Select(output => output.Id)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var outputId in config.GameText.ExcludedOutputIds)
        {
            if (string.IsNullOrWhiteSpace(outputId))
            {
                errors.Add("gameText.excludedOutputIds contains an empty output id.");
                continue;
            }

            if (!outputIds.Contains(outputId))
            {
                errors.Add($"gameText.excludedOutputIds references unknown output id '{outputId}'.");
            }
        }

        foreach (var operation in config.GameText.Operations)
        {
            if (operation.Type.Equals("key", StringComparison.OrdinalIgnoreCase))
            {
                Require(!string.IsNullOrWhiteSpace(operation.Key), "gameText key operation key is required.", errors);
                if (!string.IsNullOrWhiteSpace(operation.Key) && !KnownGameTextKeys.Contains(operation.Key))
                {
                    errors.Add($"gameText key operation has unsupported key '{operation.Key}'.");
                }

                continue;
            }

            if (operation.Type.Equals("text", StringComparison.OrdinalIgnoreCase))
            {
                Require(operation.Text is not null, "gameText text operation text is required.", errors);
                continue;
            }

            if (operation.Type.Equals("delay", StringComparison.OrdinalIgnoreCase))
            {
                Require(operation.DelayMs >= 0, "gameText delay operation delayMs cannot be negative.", errors);
                continue;
            }

            errors.Add($"gameText has unknown operation type '{operation.Type}'.");
        }
    }

    private static void ValidateOutputTime(OutputConfig output, List<string> errors)
    {
        var hasAt = !string.IsNullOrWhiteSpace(output.At);
        var hasStartOrResolve = !string.IsNullOrWhiteSpace(output.Start) || !string.IsNullOrWhiteSpace(output.Resolve);
        if (hasAt == hasStartOrResolve)
        {
            errors.Add($"Output '{output.Id}' must provide either at or start/resolve time.");
            return;
        }

        if (hasAt)
        {
            if (!TimelineTime.TryParse(output.At, out _))
            {
                errors.Add($"Output '{output.Id}' at must use mm:ss.fff format.");
            }

            return;
        }

        if (!TimelineTime.TryParse(output.Start, out var start) || !TimelineTime.TryParse(output.Resolve, out var resolve))
        {
            errors.Add($"Output '{output.Id}' start/resolve must use mm:ss.fff format.");
            return;
        }

        if (resolve <= start)
        {
            errors.Add($"Output '{output.Id}' resolve must be after start.");
        }

    }

    private static void ValidateOutputBuffs(
        OutputConfig output,
        IReadOnlyDictionary<string, string> buffIcons,
        List<string> errors)
    {
        foreach (var buffId in output.Buffs)
        {
            if (string.IsNullOrWhiteSpace(buffId))
            {
                errors.Add($"Output '{output.Id}' has an empty buff icon reference.");
                continue;
            }

            if (!buffIcons.ContainsKey(buffId))
            {
                errors.Add($"Output '{output.Id}' references unknown buff icon '{buffId}'.");
            }
        }
    }

    private static void ValidateRule(
        string outputId,
        OutputRuleConfig rule,
        IReadOnlyDictionary<string, InputConfig> inputs,
        List<string> errors)
    {
        if (!KnownRuleTypes.Contains(rule.Type))
        {
            errors.Add($"Output '{outputId}' has unknown rule type '{rule.Type}'.");
            return;
        }

        if (rule.Type.Equals("literal", StringComparison.OrdinalIgnoreCase))
        {
            Require(!string.IsNullOrWhiteSpace(rule.Text), $"Output '{outputId}' literal rule text is required.", errors);
            return;
        }

        if (rule.Type.Equals("map", StringComparison.OrdinalIgnoreCase))
        {
            ValidateInputReference(outputId, rule.Input, inputs, errors);
            ValidateMapCoverage(outputId, rule.Input, rule.Map, inputs, errors);
            return;
        }

        if (rule.Type.Equals("comboMap", StringComparison.OrdinalIgnoreCase))
        {
            ValidateComboMap(outputId, rule, inputs, errors);
            return;
        }

        ValidateInputReference(outputId, rule.Condition, inputs, errors);
        ValidateInputReference(outputId, rule.Then, inputs, errors);
        ValidateInputReference(outputId, rule.Else, inputs, errors);
        ValidateMapCoverage(outputId, rule.Then, rule.Map, inputs, errors);
        ValidateMapCoverage(outputId, rule.Else, rule.Map, inputs, errors);
        Require(!string.IsNullOrWhiteSpace(rule.EqualsValue), $"Output '{outputId}' conditionalMap equals is required.", errors);
    }

    private static void ValidateComboMap(
        string outputId,
        OutputRuleConfig rule,
        IReadOnlyDictionary<string, InputConfig> inputs,
        List<string> errors)
    {
        if (rule.Inputs.Count == 0)
        {
            errors.Add($"Output '{outputId}' comboMap inputs are required.");
            return;
        }

        var referencedInputs = new List<InputConfig>();
        foreach (var inputId in rule.Inputs)
        {
            if (string.IsNullOrWhiteSpace(inputId))
            {
                errors.Add($"Output '{outputId}' has an empty comboMap input reference.");
                continue;
            }

            if (!inputs.TryGetValue(inputId, out var input))
            {
                errors.Add($"Output '{outputId}' references unknown input id '{inputId}'.");
                continue;
            }

            referencedInputs.Add(input);
        }

        if (referencedInputs.Count != rule.Inputs.Count)
        {
            return;
        }

        foreach (var key in BuildCombinationKeys(referencedInputs))
        {
            if (!rule.Map.ContainsKey(key))
            {
                errors.Add($"Output '{outputId}' comboMap missing key '{key}'.");
            }
        }
    }

    private static IEnumerable<string> BuildCombinationKeys(IReadOnlyList<InputConfig> inputs)
    {
        IEnumerable<IReadOnlyList<string>> combinations = [[]];
        foreach (var input in inputs)
        {
            combinations = combinations.SelectMany(existing => new[]
            {
                existing.Concat([input.Left.Value]).ToList(),
                existing.Concat([input.Right.Value]).ToList()
            });
        }

        return combinations.Select(values => string.Join("|", values));
    }

    private static void ValidateInputReference(
        string outputId,
        string? inputId,
        IReadOnlyDictionary<string, InputConfig> inputs,
        List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(inputId))
        {
            errors.Add($"Output '{outputId}' has an empty input reference.");
            return;
        }

        if (!inputs.ContainsKey(inputId))
        {
            errors.Add($"Output '{outputId}' references unknown input id '{inputId}'.");
        }
    }

    private static void ValidateMapCoverage(
        string outputId,
        string? inputId,
        IReadOnlyDictionary<string, string> map,
        IReadOnlyDictionary<string, InputConfig> inputs,
        List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(inputId) || !inputs.TryGetValue(inputId, out var input))
        {
            return;
        }

        if (!map.ContainsKey(input.Left.Value))
        {
            errors.Add($"Output '{outputId}' map missing value '{input.Left.Value}' for input '{inputId}'.");
        }

        if (!map.ContainsKey(input.Right.Value))
        {
            errors.Add($"Output '{outputId}' map missing value '{input.Right.Value}' for input '{inputId}'.");
        }
    }

    private static void Require(bool condition, string error, List<string> errors)
    {
        if (!condition)
        {
            errors.Add(error);
        }
    }
}
