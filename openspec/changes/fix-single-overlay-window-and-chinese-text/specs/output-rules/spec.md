## ADDED Requirements

### Requirement: Output text uses readable Chinese
The output evaluator and official output rules SHALL return readable Chinese strings for player-facing output.

#### Scenario: Official output strings are not mojibake
- **WHEN** official output rules are evaluated
- **THEN** returned lines contain readable Chinese and no common mojibake markers

#### Scenario: Missing input prompt is readable
- **WHEN** an output references a valid input id that has no submitted value
- **THEN** output text includes a readable prompt in the form `缺少输入：<mechanic title>（<left text> / <right text>）`
