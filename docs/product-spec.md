# Windows 游戏时间轴提示工具开发规格

## 1. 项目目标

开发一个 Windows 桌面悬浮应用，根据固定战斗时间轴展示机制，记录玩家观察结果，并在后续时间点计算需要执行的行动。

程序不读取游戏内存、网络数据或战斗日志，完全基于：

1. 配置文件中的固定时间轴。
2. 玩家通过键盘或鼠标提交的输入。
3. 程序内部的输出规则。

程序需要支持：

* 游戏处于焦点时接收全局快捷键。
* 鼠标点击界面选项。
* 展示当前和即将发生的机制。
* 展示机制读条进度。
* 保存玩家输入。
* 根据输入计算后续行动。
* 初始时间轴冻结在 `00:15`。
* 首次有效输入后启动时间轴。
* 后续输入对时间轴进行有限的小幅校正。
* 保存完整会话日志，便于测试和复盘。
* 后续支持系统 TTS 和小图片。

---

# 2. 技术选型

使用：

* C#
* .NET 10
* WPF
* CommunityToolkit.Mvvm
* System.Text.Json
* Win32 `WH_KEYBOARD_LL`

项目目标：

```xml
<TargetFramework>net10.0-windows</TargetFramework>
<UseWPF>true</UseWPF>
```

业务逻辑、时间轴、输入、日志和输出规则不得直接依赖具体 WPF 控件。

---

# 3. 界面布局

界面分为四个区域：

```text
┌──────────────────────────────────────────────┐
│                                              │
│  左上：艾克斯迪司             右上：卡欧斯   │
│  机制、进度、输入             机制、进度、输入│
│                                              │
│                                              │
│  左下：凯夫卡                 右下：最终输出 │
│  机制、进度、输入             行动和进度条   │
│                                              │
└──────────────────────────────────────────────┘
```

## 3.1 三个机制区域

三个 Boss 区域负责展示：

* 当前机制名称。
* 当前读条进度。
* 尚未开始的下一机制。
* 机制包含的输入选项。
* 已记录的输入结果。
* 当前激活的输入项。

区域位置：

```text
艾克斯迪司：左上
卡欧斯：右上
凯夫卡：左下
```

示例：

```text
卡欧斯

大十字1
████████████░░░░░░░░

[PageUp  真]    [PageDown  假]

[PageUp  短]    [PageDown  长]
```

输入项不需要额外的 `label`。选项文字本身已经能够表达输入含义：

```text
真 / 假
火 / 水
短 / 长
```

尚未轮到的输入行降低亮度并禁止响应。

## 3.2 最终输出区域

最终输出区域位于右下，只显示玩家需要执行的结论。

不显示：

* Boss 名称。
* 机制来源。
* 技能名称。
* 条件判断过程。
* 原始输入过程。
* 精确小数倒计时。

示例：

```text
████████████░░░░░░░░

雷出 · 闲静
眼静
```

或：

```text
████░░░░░░░░░░░░░░░░

钢铁
```

所有倒计时和时间接近提示统一使用连续进度条，不使用分段方格。

---

# 4. 视觉表现

## 4.1 机制进度条

读条机制使用连续进度条：

```text
████████████░░░░░░░░
```

机制状态通过以下视觉元素表达：

* 进度条长度。
* 进度条颜色。
* 卡片边框亮度。
* 卡片轻微缩放。
* 判定瞬间短暂闪亮。
* 判定后降低透明度。

界面不显示：

```text
准备
即将判定
马上
```

颜色阈值、动画参数、边框和脉冲逻辑由程序内置，不放入时间轴配置。

## 4.2 输出进度条

输出从全局配置规定的提前时间开始显示。

进度条从满逐渐缩短：

```text
刚显示：
████████████████████

接近目标：
██████░░░░░░░░░░░░░░

到达目标：
░░░░░░░░░░░░░░░░░░░░
```

到达输出时间时：

* 输出卡片短暂高亮。
* 行动文字轻微放大。
* 进度条归零。
* 输出按全局保留时间继续显示并渐隐。

---

# 5. 窗口设计

使用一个独立 WPF 悬浮窗口承载四个固定区域：

```text
OverlayShellWindow
├─ 左上：艾克斯迪司
├─ 右上：卡欧斯
├─ 左下：凯夫卡
└─ 右下：最终输出
```

四个区域在同一个窗口内连续相接，不使用四个自由浮动窗口。三个机制区域以机制卡列表展示内容，每个区域最多显示 `display.maxCardsPerRegion` 张卡，用于同时看到上一条机制和下一条机制。每张机制卡显示机制名称、读条进度，以及该机制自己的输入按钮；`真`、`假`、`火`、`水` 等选项文字直接显示在按钮上。

窗口共同属性：

* 无边框。
* 透明或半透明。
* 始终置顶。
* 不显示在任务栏。
* 不抢占游戏焦点。
* 支持拖动和锁定位置。
* 支持多显示器和 DPI 缩放。

最终输出区域不响应鼠标输入。

三个机制区域需要支持鼠标点击输入选项。正式运行时，只有按钮区域接收鼠标，其他透明区域不影响游戏操作。

---

# 6. 输入方式

玩家可以使用两种方式输入：

## 6.1 键盘

默认快捷键：

```text
PageUp   = 当前输入项左侧选项
PageDown = 当前输入项右侧选项
```

映射示例：

| 当前选项  | PageUp | PageDown |
| ----- | ------ | -------- |
| 真 / 假 | 真      | 假        |
| 火 / 水 | 火      | 水        |
| 短 / 长 | 短      | 长        |

使用 `WH_KEYBOARD_LL` 监听 PageUp 和 PageDown。

键盘 Hook：

* 不拦截按键。
* 不记录其他键。
* 过滤长按自动重复。
* 不直接更新 UI。
* 不直接写文件。
* 只发送一个轻量输入事件。

## 6.2 鼠标

玩家可以直接点击当前机制卡中的选项按钮。

按钮文字需要同时包含快捷键提示和选项文字，例如 `PageUp 真`、`PageDown 假`。选项文字不得放在按钮上方的独立说明文本里。

键盘和鼠标必须进入同一个业务入口：

```csharp
SubmitInput(InputSide side, InputSource source);
```

```csharp
public enum InputSource
{
    Keyboard,
    Mouse
}
```

无论输入来源如何，都必须执行相同的：

* 顺序检查。
* 状态保存。
* 时间轴激活。
* 时间校正。
* 日志记录。
* UI 刷新。

---

# 7. 时间轴启动

程序启动或重置后：

```text
逻辑时间：00:15.000
状态：Armed
```

时间轴保持冻结。

第一次有效输入执行顺序：

```text
1. 获取当前逻辑时间 00:15.000
2. 保存输入
3. 记录输入日志
4. 启动计时器
5. 刷新当前输入和界面
```

第一次输入的逻辑时间必须记录为：

```text
00:15.000
```

无效点击、重复按键或锁定输入不能启动时间轴。

---

# 8. 输入顺序

程序维护全局输入顺序：

| order |  理论时间 | 区域    | 输入      | 左侧 | 右侧 |
| ----: | ----: | ----- | ------- | -- | -- |
|     1 | 00:10 | 卡欧斯   | 大十字1真假  | 真  | 假  |
|     2 | 00:15 | 艾克斯迪司 | 第一次真假   | 真  | 假  |
|     3 | 00:15 | 艾克斯迪司 | 第一次属性   | 火  | 水  |
|     4 | 00:19 | 卡欧斯   | 大十字1时长  | 短  | 长  |
|     5 | 00:25 | 卡欧斯   | 大十字2真假  | 真  | 假  |
|     6 | 00:30 | 艾克斯迪司 | 第二次真假   | 真  | 假  |
|     7 | 01:12 | 凯夫卡   | 劈啪啪暴雷真假 | 真  | 假  |
|     8 | 01:30 | 凯夫卡   | 扩大大冰封真假 | 真  | 假  |

当前输入项必须：

```text
已经开放
尚未完成
order 最小
```

玩家输入可能比观察时间晚 0～10 秒。

输入超时后：

* 仍然接受输入。
* 不自动跳过。
* 不自动推测。
* 输入行可以增强边框表示仍在等待。

---

# 9. 输入配置

每个输入项的 `id` 必须全局唯一，并同时作为：

* 运行时状态键。
* 输出规则引用键。
* 撤销目标。
* 日志标识。
* 测试标识。

示例：

```jsonc
{
  "id": "chaos1-truth",
  "order": 1,
  "enableAt": "00:10.000",

  "left": {
    "value": "true",
    "text": "真"
  },

  "right": {
    "value": "false",
    "text": "假"
  }
}
```

输入项不包含 `label`。

程序需要根据选项自动生成输入说明：

```text
真 / 假
火 / 水
短 / 长
```

---

# 10. 机制配置

所有机制保存在同一份 `timeline.jsonc` 中。

## 10.1 读条机制

```jsonc
{
  "id": "chaos-grand-cross-1",
  "region": "chaos",
  "title": "大十字1",
  "start": "00:10.000",
  "resolve": "00:19.000",

  "inputs": [
    {
      "id": "chaos1-truth",
      "order": 1,
      "enableAt": "00:10.000",

      "left": {
        "value": "true",
        "text": "真"
      },

      "right": {
        "value": "false",
        "text": "假"
      }
    },

    {
      "id": "chaos1-duration",
      "order": 4,
      "enableAt": "00:19.000",

      "left": {
        "value": "short",
        "text": "短"
      },

      "right": {
        "value": "long",
        "text": "长"
      }
    }
  ]
}
```

## 10.2 瞬时机制

```jsonc
{
  "id": "curse-howl-1",
  "region": "chaos",
  "title": "诅咒之嚎",
  "at": "01:18.000",
  "inputs": []
}
```

---

# 11. 时间校正

时间轴由玩家输入启动，因此只代表估算时间。

输入理论时间为：

```text
anchorTime
```

玩家允许延迟：

```text
0～10秒
```

合理输入区间：

```text
[anchorTime, anchorTime + 10秒]
```

输入处于合理区间内时不校正。

超出区间时产生有限校正：

```jsonc
"sync": {
  "enabled": true,
  "maxInputDelaySeconds": 10,
  "maxCorrectionPerInputSeconds": 0.5,
  "maxTotalCorrectionSeconds": 2.0,
  "correctionSpeedPerSecond": 0.25
}
```

规则：

* 单次输入最多修正 0.5 秒。
* 全场累计校正不超过正负 2 秒。
* 校正平滑应用。
* 逻辑时间不得倒退。
* 首次输入只启动时间轴，不参与校正。
* 同一 `enableAt` 的多个输入只使用顺序最前的一项作为校正锚点。

---

# 12. 输出规则

支持三种规则：

```text
map
conditionalMap
literal
```

## 12.1 map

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

## 12.2 conditionalMap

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

## 12.3 literal

```jsonc
{
  "type": "literal",
  "text": "集合"
}
```

输出配置不包含 `missing`。

当引用值缺失时，由程序统一生成提示。

自动生成格式：

```text
缺少输入：大十字1（真 / 假）
```

生成依据：

* 输入所属机制的 `title`。
* 输入项 `left.text`。
* 输入项 `right.text`。

若条件输入缺失：

```text
缺少输入：大十字1（短 / 长）
```

若规则引用不存在的输入 ID，则属于配置错误，应在启动验证阶段阻止程序运行，而不是在战斗中显示。

---

# 13. 核心输出规则

## 01:09

```text
如果 chaos1-duration == short
    使用 chaos1-truth
否则
    使用 chaos2-truth

true  → 雷出 · 闲静
false → 水出 · 闲动
```

同时：

```text
chaos1-truth == true  → 眼静
chaos1-truth == false → 眼动
```

## 01:18

```text
chaos1-truth == true  → 人前
chaos1-truth == false → 人后
```

## 01:24

```text
如果 exdeath1-element == fire
    使用 exdeath1-truth
否则
    使用 exdeath2-truth

true  → 钢铁
false → 月环
```

## 01:34

```text
如果 chaos1-duration == long
    使用 chaos1-truth
否则
    使用 chaos2-truth

true  → 雷出 · 闲静
false → 水出 · 闲动
```

同时：

```text
chaos2-truth == true  → 眼静
chaos2-truth == false → 眼动
```

## 01:42

```text
chaos2-truth == true  → 人前
chaos2-truth == false → 人后
```

## 01:48

```text
kefka-thunder → 暴雷：真 / 假
kefka-ice     → 大冰封：真 / 假
```

以及：

```text
如果 exdeath1-element == water
    使用 exdeath1-truth
否则
    使用 exdeath2-truth

true  → 月环
false → 钢铁
```

---

# 14. 顶层配置结构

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
    "mechanicShowBeforeSeconds": 8,
    "mechanicKeepAfterSeconds": 8,
    "outputShowBeforeSeconds": 5,
    "outputKeepAfterSeconds": 3,
    "maxCardsPerRegion": 2
  },

  "regions": {
    "exdeath": {
      "title": "艾克斯迪司",
      "position": "TopLeft"
    },

    "chaos": {
      "title": "卡欧斯",
      "position": "TopRight"
    },

    "kefka": {
      "title": "凯夫卡",
      "position": "BottomLeft"
    },

    "output": {
      "position": "BottomRight"
    }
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

纯视觉参数不放入配置，包括：

* 进度条颜色。
* 动画阈值。
* 脉冲速度。
* 边框粗细。
* 字体大小。
* 渐隐动画。
* 卡片缩放比例。

---

# 15. 日志要求

每次程序运行创建独立会话目录：

```text
Logs/Sessions/<session-id>/
├─ session.jsonl
├─ config.snapshot.jsonc
└─ Screenshots/
```

`session.jsonl` 是会话的唯一状态和事件记录。

需要记录：

* 会话启动和结束。
* 配置加载与验证结果。
* PageUp/PageDown 原始事件。
* 鼠标点击事件。
* 输入接受、拒绝和撤销。
* 时间轴启动、暂停、恢复和重置。
* 时间校正计算和应用结果。
* 机制显示状态变化。
* 输出计算、显示和触发。
* TTS 和图片状态。
* 未处理异常。
* 定期状态快照。

每条日志至少包含：

```text
sequence
eventType
utcTime
monotonicMs
timelineMs
clockState
payload
```

正常退出时：

```text
写入最终 StateSnapshot
写入 SessionEnded
刷新并关闭日志
```

异常时：

```text
写入 UnhandledException
在 payload 中包含当前状态快照
立即刷新日志
```

不单独创建：

```text
final-state.json
crash.json
```

配置快照必须保留，保证后续修改配置后仍可复盘旧会话。

日志只记录 PageUp、PageDown 和应用内部事件，不记录其他键盘输入。

---

# 16. 测试要求

测试分为：

* 核心逻辑单元测试。
* WPF 控件和绑定测试。
* 少量 UI 自动化测试。
* 日志复盘测试。

必须能够替换真实时钟，使用虚拟时间直接跳转到任意时间点。

核心测试范围：

* 初始冻结在 00:15。
* 首次有效输入启动时间轴。
* 键盘和鼠标产生相同业务结果。
* 输入顺序正确。
* 长按不会连续输入。
* 所有输出规则组合正确。
* 缺少输入时自动生成正确提示。
* 时间校正限制和平滑应用正确。
* 每个输出只触发一次。
* 重置清空状态并重新冻结。
* 日志能够重建最终输入状态和输出结果。
* 正式 `timeline.jsonc` 始终通过配置验证。

UI 自动化只验证关键流程，不做严格像素级截图比较。

---

# 17. 项目结构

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
├─ OverlayShellWindow.xaml
├─ MechanicRegionControl.xaml
├─ OutputRegionControl.xaml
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

---

# 18. 第一版本范围

第一版本实现：

1. 一个 WPF 悬浮窗口，内部包含四个固定区域。
2. 单文件 `timeline.jsonc`。
3. 配置加载和验证。
4. 初始冻结在 00:15。
5. PageUp/PageDown 全局输入。
6. 鼠标点击输入。
7. 首次输入后启动时间轴。
8. 输入顺序管理。
9. 连续机制进度条。
10. 连续输出进度条。
11. 颜色、边框和脉冲状态。
12. 输出规则计算。
13. 自动缺失输入提示。
14. 小幅时间校正。
15. 重置和撤销。
16. 完整会话日志。
17. 配置快照。
18. 虚拟时间测试模式。
19. 日志复盘能力。
20. 核心自动化测试。

后续实现：

* TTS。
* 小图片。
* 多显示器布局编辑。
* 配置编辑器。
* 更完善的复盘界面。

---

# 19. 核心实现原则

1. 时间轴、输入、输出、UI 和日志相互解耦。
2. 所有业务配置保存在一份 `timeline.jsonc` 中。
3. 输入 `id` 全局唯一并作为状态键。
4. 输入项不配置 `label`。
5. 输出规则不配置 `missing`。
6. 缺失输入提示由程序根据机制标题和选项文字生成。
7. PageUp 永远代表左侧选项。
8. PageDown 永远代表右侧选项。
9. 鼠标点击和键盘输入使用同一业务入口。
10. 首次有效输入先保存，再启动时间轴。
11. 时间轴初始冻结在 00:15。
12. 后续输入只允许有限、平滑的小幅校正。
13. 所有倒计时统一使用连续进度条。
14. 机制区不显示阶段文字。
15. 输出区不显示机制来源和精确时间数字。
16. 视觉阈值和动画参数由程序内置。
17. 缺少输入时不得推测结果。
18. 键盘 Hook 回调保持轻量。
19. 实际时间来自可替换时钟服务。
20. `session.jsonl` 是唯一会话事件记录。
