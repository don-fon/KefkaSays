using KefkaSays.App.Services;
using KefkaSays.Core.Models;

namespace KefkaSays.App.Tests;

public sealed class OutputGameTextServiceTests
{
    [Fact]
    public void WindowsKeyboardSenderUsesNativeInputStructureSize()
    {
        Assert.Equal(Environment.Is64BitProcess ? 40 : 28, WindowsKeyboardGameTextSender.GetNativeInputSize());
    }

    [Fact]
    public async Task SendTriggeredOutputsExecutesConfiguredOperationsWithOutputText()
    {
        var sender = new RecordingGameTextSender();
        var logs = new List<string>();
        var service = new OutputGameTextService(
            new GameTextConfig
            {
                Enabled = true,
                Operations =
                [
                    new GameTextOperationConfig { Type = "key", Key = "Enter" },
                    new GameTextOperationConfig { Type = "text", Text = "/s {text}" },
                    new GameTextOperationConfig { Type = "key", Key = "Enter" }
                ]
            },
            sender,
            (eventType, _) =>
            {
                logs.Add(eventType);
                return Task.CompletedTask;
            });

        await service.SendTriggeredOutputsAsync([Output("spoken-output", true, ["first", "second"])]);

        Assert.Equal(
            ["key:Enter", "text:/s first, second", "key:Enter"],
            sender.Actions);
        Assert.Equal(["GameTextOutputTriggered", "GameTextMessageSent"], logs);
    }

    [Fact]
    public async Task SendTriggeredOutputsCanSplitMultilineTextIntoRepeatedOperations()
    {
        var sender = new RecordingGameTextSender();
        var service = new OutputGameTextService(
            new GameTextConfig
            {
                Enabled = true,
                SplitLines = true,
                Operations =
                [
                    new GameTextOperationConfig { Type = "key", Key = "Enter" },
                    new GameTextOperationConfig { Type = "text", Text = "/s {text}" },
                    new GameTextOperationConfig { Type = "key", Key = "Enter" }
                ]
            },
            sender);

        await service.SendTriggeredOutputsAsync([Output("spoken-output", true, ["first\n\nsecond"])]);

        Assert.Equal(
            ["key:Enter", "text:/s first", "key:Enter", "key:Enter", "text:/s second", "key:Enter"],
            sender.Actions);
    }

    [Fact]
    public async Task SendTriggeredOutputsKeepsMultilineTextTogetherWhenSplitLinesIsDisabled()
    {
        var sender = new RecordingGameTextSender();
        var service = new OutputGameTextService(
            new GameTextConfig
            {
                Enabled = true,
                SplitLines = false,
                Operations =
                [
                    new GameTextOperationConfig { Type = "text", Text = "/s {text}" }
                ]
            },
            sender);

        await service.SendTriggeredOutputsAsync([Output("spoken-output", true, ["first\nsecond"])]);

        Assert.Equal(["text:/s first\nsecond"], sender.Actions);
    }

    [Fact]
    public async Task SendTriggeredOutputsSkipsDisabledExcludedAndUntriggeredOutputs()
    {
        var sender = new RecordingGameTextSender();
        var disabled = new OutputGameTextService(new GameTextConfig { Enabled = false }, sender);

        await disabled.SendTriggeredOutputsAsync([Output("disabled-output", true, ["disabled"])]);

        var enabled = new OutputGameTextService(
            new GameTextConfig
            {
                Enabled = true,
                ExcludedOutputIds = ["excluded-output"],
                Operations =
                [
                    new GameTextOperationConfig { Type = "text", Text = "{text}" }
                ]
            },
            sender);

        await enabled.SendTriggeredOutputsAsync(
        [
            Output("excluded-output", true, ["excluded"]),
            Output("untriggered-output", false, ["untriggered"])
        ]);

        Assert.Empty(sender.Actions);
    }

    [Fact]
    public async Task SendTriggeredOutputsOmitsDiagnosticMissingInputLines()
    {
        var sender = new RecordingGameTextSender();
        var service = new OutputGameTextService(
            new GameTextConfig
            {
                Enabled = true,
                Operations =
                [
                    new GameTextOperationConfig { Type = "text", Text = "{text}" }
                ]
            },
            sender);

        await service.SendTriggeredOutputsAsync(
        [
            Output(
                "mixed-output",
                true,
                [
                    NormalLine("压缩水"),
                    DiagnosticLine("缺少输入：大十字1（真 / 假）"),
                    DiagnosticLine("Missing input: chaos1-duration"),
                    DiagnosticLine("Missing combo map: short|true"),
                    NormalLine("眼静")
                ]),
            Output("diagnostic-only-output", true, [DiagnosticLine("缺少输入：大十字2（真 / 假）")])
        ]);

        Assert.Equal(["text:压缩水, 眼静"], sender.Actions);
    }

    [Fact]
    public async Task DisposeStopsFutureGameTextOutput()
    {
        var sender = new RecordingGameTextSender();
        var service = new OutputGameTextService(
            new GameTextConfig
            {
                Enabled = true,
                Operations =
                [
                    new GameTextOperationConfig { Type = "text", Text = "{text}" }
                ]
            },
            sender);

        service.Dispose();
        await service.SendTriggeredOutputsAsync([Output("spoken-output", true, ["spoken"])]);
        service.SendTriggeredOutputs([Output("fire-and-forget-output", true, ["ignored"])]);

        Assert.Empty(sender.Actions);
    }

    [Fact]
    public async Task SendTriggeredOutputsLogsMessageFailures()
    {
        var sender = new RecordingGameTextSender { ThrowOnText = true };
        var logs = new List<string>();
        var service = new OutputGameTextService(
            new GameTextConfig
            {
                Enabled = true,
                Operations =
                [
                    new GameTextOperationConfig { Type = "text", Text = "{text}" }
                ]
            },
            sender,
            (eventType, _) =>
            {
                logs.Add(eventType);
                return Task.CompletedTask;
            });

        await service.SendTriggeredOutputsAsync([Output("spoken-output", true, ["spoken"])]);

        Assert.Equal(["GameTextOutputTriggered", "GameTextMessageFailed"], logs);
    }

    private static OutputDisplayState Output(string id, bool triggered, IReadOnlyList<string> lines) =>
        Output(id, triggered, lines.Select(NormalLine).ToList());

    private static OutputDisplayState Output(string id, bool triggered, IReadOnlyList<OutputLine> lines) =>
        new(
            id,
            "",
            false,
            null,
            TimeSpan.Zero,
            0,
            DisplayPhase.Current,
            triggered,
            [],
            lines);

    private static OutputLine NormalLine(string text) => new(text, OutputLineKind.Normal);

    private static OutputLine DiagnosticLine(string text) => new(text, OutputLineKind.Diagnostic);

    private sealed class RecordingGameTextSender : IGameTextSender
    {
        public List<string> Actions { get; } = [];

        public bool ThrowOnText { get; init; }

        public Task SendKeyAsync(string key, CancellationToken cancellationToken)
        {
            Actions.Add($"key:{key}");
            return Task.CompletedTask;
        }

        public Task SendTextAsync(string text, CancellationToken cancellationToken)
        {
            if (ThrowOnText)
            {
                throw new InvalidOperationException("text failed");
            }

            Actions.Add($"text:{text}");
            return Task.CompletedTask;
        }
    }
}
