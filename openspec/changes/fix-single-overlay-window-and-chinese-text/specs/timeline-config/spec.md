## ADDED Requirements

### Requirement: Official configuration text is readable UTF-8 Chinese
The official `Config/timeline.jsonc` SHALL store user-facing Chinese text as readable UTF-8, not mojibake or replacement characters.

#### Scenario: Config contains no common mojibake markers
- **WHEN** the official timeline configuration is loaded
- **THEN** region titles, mechanic titles, input option text, and output rule text contain no common mojibake markers such as `鐪`, `鍋`, `鑹`, `鍑`, or `�`

#### Scenario: Config preserves expected domain labels
- **WHEN** the official timeline configuration is loaded
- **THEN** it contains readable labels such as `艾克斯迪司`, `卡欧斯`, `凯夫卡`, `真`, `假`, `雷出 · 闲静`, `水出 · 闲动`, `月环`, and `钢铁`
