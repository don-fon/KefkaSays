using KefkaSays.App.Services;
using KefkaSays.Core.Models;

namespace KefkaSays.App.Tests;

public sealed class OutputTtsServiceTests
{
    [Fact]
    public async Task SpeakTriggeredOutputsSkipsExcludedOutput()
    {
        var speaker = new RecordingSpeechSynthesizer();
        var service = new OutputTtsService(
            new TtsConfig
            {
                Enabled = true,
                RepeatCount = 2,
                ExcludedOutputIds = ["excluded-output"]
            },
            speaker);

        await service.SpeakTriggeredOutputsAsync(
        [
            Output("spoken-output", true, ["spoken"]),
            Output("excluded-output", true, ["excluded"])
        ]);

        Assert.Equal(["spoken", "spoken"], speaker.Spoken);
    }

    [Fact]
    public async Task SpeakTriggeredOutputsIgnoresUntriggeredOutputsAndDisabledConfig()
    {
        var speaker = new RecordingSpeechSynthesizer();
        var service = new OutputTtsService(new TtsConfig { Enabled = true }, speaker);

        await service.SpeakTriggeredOutputsAsync([Output("upcoming-output", false, ["upcoming"])]);

        Assert.Empty(speaker.Spoken);

        var disabled = new OutputTtsService(new TtsConfig { Enabled = false }, speaker);
        await disabled.SpeakTriggeredOutputsAsync([Output("triggered-output", true, ["triggered"])]);

        Assert.Empty(speaker.Spoken);
    }

    [Fact]
    public async Task SpeakTriggeredOutputsUsesRuntimeEnabledState()
    {
        var speaker = new RecordingSpeechSynthesizer();
        var service = new OutputTtsService(new TtsConfig { Enabled = true }, speaker)
        {
            IsEnabled = false
        };

        await service.SpeakTriggeredOutputsAsync([Output("muted-output", true, ["muted"])]);

        Assert.Empty(speaker.Spoken);

        service.IsEnabled = true;
        await service.SpeakTriggeredOutputsAsync([Output("spoken-output", true, ["spoken"])]);

        Assert.Equal(["spoken"], speaker.Spoken);
    }

    [Fact]
    public async Task SpeakTriggeredOutputsUsesConfiguredRepeatCount()
    {
        var speaker = new RecordingSpeechSynthesizer();
        var service = new OutputTtsService(
            new TtsConfig
            {
                Enabled = true,
                RepeatCount = 3,
                RepeatIntervalSeconds = 0
            },
            speaker);

        await service.SpeakTriggeredOutputsAsync([Output("spoken-output", true, ["spoken"])]);

        Assert.Equal(["spoken", "spoken", "spoken"], speaker.Spoken);
    }

    [Fact]
    public async Task SpeakTriggeredOutputsOmitsDiagnosticLines()
    {
        var speaker = new RecordingSpeechSynthesizer();
        var service = new OutputTtsService(new TtsConfig { Enabled = true }, speaker);

        await service.SpeakTriggeredOutputsAsync(
        [
            Output(
                "mixed-output",
                true,
                [
                    NormalLine("水出"),
                    DiagnosticLine("缺少输入：大十字1（真 / 假）"),
                    NormalLine("眼静")
                ]),
            Output("diagnostic-only-output", true, [DiagnosticLine("缺少输入：大十字2（真 / 假）")])
        ]);

        Assert.Equal(["水出, 眼静"], speaker.Spoken);
    }

    [Fact]
    public async Task DisposeStopsFutureSpeechAndDisposesSpeaker()
    {
        var speaker = new RecordingSpeechSynthesizer();
        var service = new OutputTtsService(new TtsConfig { Enabled = true }, speaker);

        service.Dispose();
        await service.SpeakTriggeredOutputsAsync([Output("spoken-output", true, ["spoken"])]);
        service.SpeakTriggeredOutputs([Output("fire-and-forget-output", true, ["ignored"])]);

        Assert.True(speaker.Disposed);
        Assert.Empty(speaker.Spoken);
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

    private sealed class RecordingSpeechSynthesizer : ISpeechSynthesizer, IDisposable
    {
        public List<string> Spoken { get; } = [];

        public bool Disposed { get; private set; }

        public void Speak(string text)
        {
            Spoken.Add(text);
        }

        public void Dispose()
        {
            Disposed = true;
        }
    }
}
