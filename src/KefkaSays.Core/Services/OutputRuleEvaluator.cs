using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class OutputRuleEvaluator
{
    private readonly IReadOnlyDictionary<string, InputMetadata> _inputs;

    public OutputRuleEvaluator(TimelineConfig config)
    {
        _inputs = config.Mechanics
            .SelectMany(mechanic => mechanic.Inputs.Select(input => new InputMetadata(mechanic.Title, input)))
            .ToDictionary(metadata => metadata.Input.Id, StringComparer.OrdinalIgnoreCase);
    }

    public OutputEvaluation Evaluate(OutputConfig output, FightState state)
    {
        var lines = new List<string>();
        foreach (var rule in output.Rules)
        {
            lines.Add(Evaluate(rule, state));
        }

        return new OutputEvaluation(lines);
    }

    private string Evaluate(OutputRuleConfig rule, FightState state)
    {
        if (rule.Type.Equals("literal", StringComparison.OrdinalIgnoreCase))
        {
            return rule.Text ?? "";
        }

        if (rule.Type.Equals("map", StringComparison.OrdinalIgnoreCase))
        {
            return EvaluateMap(rule.Input!, rule.Map, state);
        }

        if (rule.Type.Equals("comboMap", StringComparison.OrdinalIgnoreCase))
        {
            return EvaluateComboMap(rule.Inputs, rule.Map, state);
        }

        if (!state.Inputs.TryGetValue(rule.Condition!, out var condition))
        {
            return MissingPrompt(rule.Condition!);
        }

        var selectedInputId = string.Equals(condition.Value, rule.EqualsValue, StringComparison.OrdinalIgnoreCase)
            ? rule.Then!
            : rule.Else!;

        return EvaluateMap(selectedInputId, rule.Map, state);
    }

    private string EvaluateMap(string inputId, IReadOnlyDictionary<string, string> map, FightState state)
    {
        if (!state.Inputs.TryGetValue(inputId, out var input))
        {
            return MissingPrompt(inputId);
        }

        return map.TryGetValue(input.Value, out var text)
            ? text
            : MissingPrompt(inputId);
    }

    private string EvaluateComboMap(IReadOnlyList<string> inputIds, IReadOnlyDictionary<string, string> map, FightState state)
    {
        var values = new List<string>(inputIds.Count);
        foreach (var inputId in inputIds)
        {
            if (!state.Inputs.TryGetValue(inputId, out var input))
            {
                return MissingPrompt(inputId);
            }

            values.Add(input.Value);
        }

        var key = string.Join("|", values);
        return map.TryGetValue(key, out var text)
            ? text
            : $"Missing combo map: {key}";
    }

    private string MissingPrompt(string inputId)
    {
        if (!_inputs.TryGetValue(inputId, out var metadata))
        {
            return $"Missing input: {inputId}";
        }

        return $"缺少输入：{metadata.MechanicTitle}（{metadata.Input.DisplayText}）";
    }

    private sealed record InputMetadata(string MechanicTitle, InputConfig Input);
}
