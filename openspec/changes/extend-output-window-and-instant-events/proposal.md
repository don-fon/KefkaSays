## Why

Output prompts disappear too quickly for mechanics that need advance awareness. Non-cast judgement events such as `亚拉戈领域 / 超越死亡` and `压缩水 / 叉形闪电 / 加速度炸弹` should appear in the output region rather than only as mechanic cards.

## What Changes

- Extend the official output display window to show outputs from at least 10 seconds before target time through 5 seconds after target time.
- Add literal output rules for non-cast judgement events so they render in the bottom-right output region.
- Preserve existing decision outputs and missing-input behavior.
- Add tests for the extended official output window and instant-event output entries.

## Capabilities

### New Capabilities
- `extended-output-window`: Official output display timing covers each output from target minus 10 seconds through target plus 5 seconds.
- `instant-event-output-display`: Non-cast judgement events are represented as bottom-right output entries.

### Modified Capabilities
- None.

## Impact

- Affects official timeline configuration and output-focused tests.
- No WPF control changes are required because the output region already displays configured outputs.
