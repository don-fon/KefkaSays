# KefkaSays Product Specification

## Goal

KefkaSays is a Windows desktop floating overlay for a fixed FFXIV combat timeline. It does not read game memory, network traffic, or combat logs. Runtime behavior is based only on:

- a configured fixed timeline,
- player input through keyboard or mouse,
- internal output rules.

The first version must support global PageUp/PageDown input while the game has focus, mouse selection in mechanic windows, current/upcoming mechanic display, continuous cast and output progress bars, saved player observations, calculated action outputs, timeline activation on first valid input, limited later time correction, complete session logs, virtual-time testing, and future extension points for system TTS and small images.

## Technology

- C#
- .NET 10
- WPF
- CommunityToolkit.Mvvm
- System.Text.Json
- Win32 `WH_KEYBOARD_LL`

Project target:

```xml
<TargetFramework>net10.0-windows</TargetFramework>
<UseWPF>true</UseWPF>
```

Business logic, timeline handling, input coordination, logging, replay, and output rules must not depend on concrete WPF controls.

## Window Layout

The UI uses four floating windows:

- `ExdeathWindow`: top left, mechanic display and inputs for 艾克斯迪司.
- `ChaosWindow`: top right, mechanic display and inputs for 卡欧斯.
- `KefkaWindow`: bottom left, mechanic display and inputs for 凯夫卡.
- `OutputWindow`: bottom right, final action output only.

Common window traits:

- borderless,
- transparent or semi-transparent,
- always on top,
- hidden from taskbar,
- does not steal game focus,
- draggable and lockable,
- multi-monitor and DPI aware.

The output window is fully mouse-transparent. Mechanic windows support mouse clicks on option buttons; in normal play, non-button transparent areas should not interfere with game interaction.

## Mechanic Regions

Each boss region shows:

- current mechanic title,
- current cast/progress bar,
- next upcoming mechanic,
- available input options,
- recorded input result,
- currently active input row.

Input rows do not have separate labels. The option text is the description, for example `真 / 假`, `火 / 水`, or `短 / 长`. Input rows that are not currently active are dimmed and disabled.

## Output Region

The output region shows only the player action conclusion. It must not show boss names, mechanic source, skill name, condition evaluation, raw input history, or exact decimal countdowns.

Examples:

```text
雷出 · 闲静
眼静
```

```text
钢铁
```

All countdown and near-time cues use continuous progress bars, not segmented square blocks.

## Visual Behavior

Mechanic progress is communicated through continuous bar fill, color, border intensity, slight card scale, short resolve flash, and lower opacity after resolve. Text states such as `准备`, `即将判定`, and `马上` are not displayed.

Output progress starts at `display.outputShowBeforeSeconds`, shrinks from full to empty, flashes/highlights at target time, then remains visible for `display.outputKeepAfterSeconds` while fading.

Pure visual parameters stay in code or styles, not in timeline configuration. Examples include progress colors, animation thresholds, pulse speed, border thickness, font size, fade animation, and card scale ratio.

## Input

Keyboard defaults:

- `PageUp`: current input row left option.
- `PageDown`: current input row right option.

The low-level keyboard hook must:

- not intercept keys,
- not record keys other than PageUp/PageDown,
- filter long-press auto-repeat,
- not update UI directly,
- not write files directly,
- emit only a lightweight input event.

Mouse clicks and keyboard hotkeys share the same business entry point:

```csharp
SubmitInput(InputSide side, InputSource source);

public enum InputSource
{
    Keyboard,
    Mouse
}
```

Both sources must run identical order checks, state persistence, timeline activation, time correction, logging, and UI refresh behavior.

## Timeline Start

On program start or reset:

- logical time is `00:15.000`,
- clock state is `Armed`,
- the timeline is frozen.

The first valid input sequence is:

1. read current logical time as `00:15.000`,
2. save input,
3. record input log,
4. start the timer,
5. refresh current input and UI.

Invalid clicks, repeated key events, and locked input must not start the timeline.

## Input Order

The global input order is:

| order | theoretical time | region | input | left | right |
| ---: | ---: | --- | --- | --- | --- |
| 1 | 00:10 | 卡欧斯 | 大十字1真假 | 真 | 假 |
| 2 | 00:15 | 艾克斯迪司 | 第一次真假 | 真 | 假 |
| 3 | 00:15 | 艾克斯迪司 | 第一次属性 | 火 | 水 |
| 4 | 00:19 | 卡欧斯 | 大十字1时长 | 短 | 长 |
| 5 | 00:25 | 卡欧斯 | 大十字2真假 | 真 | 假 |
| 6 | 00:30 | 艾克斯迪司 | 第二次真假 | 真 | 假 |
| 7 | 01:12 | 凯夫卡 | 劈啪啪暴雷真假 | 真 | 假 |
| 8 | 01:30 | 凯夫卡 | 扩大大冰封真假 | 真 | 假 |

The current input item is the incomplete item with the smallest `order` that is already enabled. Player observations can be 0 to 10 seconds late. Late inputs remain accepted; the app must not auto-skip or infer missing inputs.

## Configuration

All mechanics and outputs are stored in `Config/timeline.jsonc`.

Each input `id` is globally unique and is used as runtime state key, output rule reference key, undo target, log identifier, and test identifier.

Input item shape:

```jsonc
{
  "id": "chaos1-truth",
  "order": 1,
  "enableAt": "00:10.000",
  "left": { "value": "true", "text": "真" },
  "right": { "value": "false", "text": "假" }
}
```

Input items do not contain `label`. Display text is generated from left/right option text.

Cast mechanic shape:

```jsonc
{
  "id": "chaos-grand-cross-1",
  "region": "chaos",
  "title": "大十字1",
  "start": "00:10.000",
  "resolve": "00:19.000",
  "inputs": []
}
```

Instant mechanic shape:

```jsonc
{
  "id": "curse-howl-1",
  "region": "chaos",
  "title": "诅咒之嚎",
  "at": "01:18.000",
  "inputs": []
}
```

Top-level configuration shape:

```jsonc
{
  "version": 1,
  "name": "凯夫卡时间轴",
  "clock": {
    "initialTime": "00:15.000",
    "startMode": "FirstValidInput",
    "refreshIntervalMs": 50
  },
  "hotkeys": {
    "left": "PageUp",
    "right": "PageDown"
  },
  "sync": {
    "enabled": true,
    "maxInputDelaySeconds": 10,
    "maxCorrectionPerInputSeconds": 0.5,
    "maxTotalCorrectionSeconds": 2.0,
    "correctionSpeedPerSecond": 0.25
  },
  "display": {
    "mechanicShowBeforeSeconds": 3,
    "mechanicKeepAfterSeconds": 2,
    "outputShowBeforeSeconds": 5,
    "outputKeepAfterSeconds": 3,
    "maxCardsPerRegion": 2
  },
  "regions": {
    "exdeath": { "title": "艾克斯迪司", "position": "TopLeft" },
    "chaos": { "title": "卡欧斯", "position": "TopRight" },
    "kefka": { "title": "凯夫卡", "position": "BottomLeft" },
    "output": { "position": "BottomRight" }
  },
  "mechanics": [],
  "outputs": [],
  "tts": {
    "enabled": false,
    "countdownSeconds": 3
  },
  "images": {}
}
```

## Timeline Synchronization

The clock is an estimate started by player input. For a later input with anchor time `anchorTime`, accepted observation delay is `[anchorTime, anchorTime + 10s]`. Inputs inside that window do not correct the clock.

When outside the reasonable window:

- a single input corrects at most 0.5 seconds,
- total correction is clamped to +/- 2 seconds,
- correction is applied smoothly,
- logical time never moves backward,
- first input only starts the clock and does not correct,
- multiple inputs with the same `enableAt` use only the earliest order item as a sync anchor.

## Output Rules

Supported output rule types:

- `map`,
- `conditionalMap`,
- `literal`.

`map` example:

```jsonc
{
  "type": "map",
  "input": "chaos1-truth",
  "map": {
    "true": "眼静",
    "false": "眼动"
  }
}
```

`conditionalMap` example:

```jsonc
{
  "type": "conditionalMap",
  "condition": "chaos1-duration",
  "equals": "short",
  "then": "chaos1-truth",
  "else": "chaos2-truth",
  "map": {
    "true": "雷出 · 闲静",
    "false": "水出 · 闲动"
  }
}
```

`literal` example:

```jsonc
{
  "type": "literal",
  "text": "集合"
}
```

Output config does not include `missing`. Missing referenced values are handled uniformly by the program:

```text
缺少输入：大十字1（真 / 假）
```

The prompt is generated from the owning mechanic title and the input option text. A rule that references a nonexistent input id is a configuration error and must block startup validation.

Core output rules:

- `01:09`: if `chaos1-duration == short`, use `chaos1-truth`, otherwise use `chaos2-truth`; `true -> 雷出 · 闲静`, `false -> 水出 · 闲动`. Also map `chaos1-truth` to `眼静`/`眼动`.
- `01:18`: map `chaos1-truth` to `人前`/`人后`.
- `01:24`: if `exdeath1-element == fire`, use `exdeath1-truth`, otherwise use `exdeath2-truth`; `true -> 钢铁`, `false -> 月环`.
- `01:34`: if `chaos1-duration == long`, use `chaos1-truth`, otherwise use `chaos2-truth`; `true -> 雷出 · 闲静`, `false -> 水出 · 闲动`. Also map `chaos2-truth` to `眼静`/`眼动`.
- `01:42`: map `chaos2-truth` to `人前`/`人后`.
- `01:48`: display `kefka-thunder` and `kefka-ice` truth values; also if `exdeath1-element == water`, use `exdeath1-truth`, otherwise use `exdeath2-truth`; `true -> 月环`, `false -> 钢铁`.

## Logging and Replay

Each run creates:

```text
Logs/Sessions/<session-id>/
├─ session.jsonl
├─ config.snapshot.jsonc
└─ Screenshots/
```

`session.jsonl` is the only state and event record. It records session start/end, configuration load and validation, raw PageUp/PageDown events, mouse clicks, input accept/reject/undo, clock start/pause/resume/reset, sync calculation/application, mechanic display state changes, output calculation/display/trigger, TTS/image status, unhandled exceptions, and periodic state snapshots.

Every log event includes at least:

- `sequence`,
- `eventType`,
- `utcTime`,
- `monotonicMs`,
- `timelineMs`,
- `clockState`,
- `payload`.

Normal exit writes final `StateSnapshot`, then `SessionEnded`, then flushes and closes. Exceptions write `UnhandledException` with current state snapshot in payload and flush immediately.

Do not create separate `final-state.json` or `crash.json`. Keep `config.snapshot.jsonc` so old sessions can be replayed after config changes. Only PageUp/PageDown and internal app events are logged; other keyboard input is not logged.

## Testing

Testing must cover:

- core logic unit tests,
- WPF controls and bindings,
- small UI automation coverage,
- replay tests.

The core must allow replacing real time with virtual time and jumping directly to any timeline point.

Required test cases:

- initial freeze at `00:15`,
- first valid input starts the clock,
- keyboard and mouse produce identical business results,
- input order is enforced,
- long key press does not submit repeatedly,
- output rule combinations are correct,
- missing-input prompts are generated correctly,
- time correction limits and smoothing are correct,
- each output triggers once,
- reset clears state and freezes again,
- logs can reconstruct final inputs and output results,
- official `timeline.jsonc` always passes validation.

## Planned Structure

```text
Models/
├─ TimelineConfig.cs
├─ MechanicConfig.cs
├─ InputConfig.cs
├─ OutputConfig.cs
├─ FightState.cs
└─ SessionLogEvent.cs

Services/
├─ TimelineConfigLoader.cs
├─ TimelineConfigValidator.cs
├─ FightClock.cs
├─ TimelineEngine.cs
├─ InputCoordinator.cs
├─ GlobalInputService.cs
├─ TimelineSynchronizer.cs
├─ OutputRuleEvaluator.cs
├─ SessionLogWriter.cs
├─ SessionReplayService.cs
├─ TtsService.cs
└─ ImageCacheService.cs

ViewModels/
├─ MechanicRegionViewModel.cs
├─ MechanicCardViewModel.cs
├─ InputFieldViewModel.cs
├─ OutputRegionViewModel.cs
└─ SettingsViewModel.cs

Views/
├─ ExdeathWindow.xaml
├─ ChaosWindow.xaml
├─ KefkaWindow.xaml
├─ OutputWindow.xaml
└─ SettingsWindow.xaml

Themes/
├─ Colors.xaml
├─ MechanicStyles.xaml
├─ InputStyles.xaml
└─ OutputStyles.xaml

Config/
└─ timeline.jsonc

Assets/
└─ Images/

Logs/
└─ Sessions/

Tests/
├─ UnitTests/
├─ WpfTests/
├─ UiTests/
└─ ReplayTests/
```

## Version 1 Scope

Version 1 includes four WPF overlay windows, one `timeline.jsonc`, config load/validation, initial `00:15` freeze, PageUp/PageDown global input, mouse input, first-input timeline start, input order management, continuous mechanic and output progress bars, visual state cues, output rule evaluation, generated missing-input prompts, limited time correction, reset and undo, complete session logs, config snapshots, virtual-time test mode, replay, and core automated tests.

Future scope includes TTS, small images, multi-monitor layout editing, a config editor, and a richer replay UI.
