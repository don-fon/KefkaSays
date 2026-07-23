## ADDED Requirements

### Requirement: Official outputs use an extended visibility window
The official timeline configuration SHALL display output entries from at least 10 seconds before their target time until at least 5 seconds after their target time.

#### Scenario: Output appears ten seconds early
- **WHEN** logical time is exactly 10 seconds before an official output target time
- **THEN** that output can be visible in the output region

#### Scenario: Output remains five seconds after target
- **WHEN** logical time is exactly 5 seconds after an official output target time
- **THEN** that output can remain visible in the output region


### Requirement: Non-cast judgement events display in output region
Official non-cast judgement events SHALL be configured as bottom-right output entries using literal output text.

#### Scenario: Allagan field judgement appears as output
- **WHEN** the official timeline reaches the `01:04.000` judgement event
- **THEN** the output region can display `亚拉戈领域 / 超越死亡`

#### Scenario: Compression judgement appears with decision output
- **WHEN** the official timeline reaches the `01:09.000` compression judgement event
- **THEN** the output region can display `压缩水 / 叉形闪电 / 加速度炸弹` along with the configured decision output lines

#### Scenario: Instant water judgement appears as output
- **WHEN** the official timeline reaches the `01:52.000` judgement event
- **THEN** the output region can display `混沌之水判定`
