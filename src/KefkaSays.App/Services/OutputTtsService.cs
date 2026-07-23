using KefkaSays.Core.Models;
using System.Runtime.InteropServices;

namespace KefkaSays.App.Services;

public interface ISpeechSynthesizer
{
    void Speak(string text);
}

public sealed class OutputTtsService : IDisposable
{
    private readonly ISpeechSynthesizer _speaker;
    private readonly HashSet<string> _excludedOutputIds;
    private readonly int _repeatCount;
    private readonly TimeSpan _repeatInterval;
    private readonly CancellationTokenSource _shutdown = new();
    private bool _disposed;

    public OutputTtsService(TtsConfig config, ISpeechSynthesizer speaker)
    {
        IsEnabled = config.Enabled;
        _speaker = speaker;
        _excludedOutputIds = new HashSet<string>(config.ExcludedOutputIds, StringComparer.OrdinalIgnoreCase);
        _repeatCount = Math.Max(1, config.RepeatCount);
        _repeatInterval = TimeSpan.FromSeconds(Math.Max(0, config.RepeatIntervalSeconds));
    }

    public bool IsEnabled { get; set; }

    public void SpeakTriggeredOutputs(IEnumerable<OutputDisplayState> outputs)
    {
        if (_disposed)
        {
            return;
        }

        _ = SpeakTriggeredOutputsSafelyAsync(outputs);
    }

    public Task SpeakTriggeredOutputsAsync(IEnumerable<OutputDisplayState> outputs) =>
        SpeakTriggeredOutputsAsync(outputs, CancellationToken.None);

    private async Task SpeakTriggeredOutputsAsync(
        IEnumerable<OutputDisplayState> outputs,
        CancellationToken cancellationToken)
    {
        if (_disposed || !IsEnabled || cancellationToken.IsCancellationRequested)
        {
            return;
        }

        foreach (var output in outputs)
        {
            if (!output.Triggered || _excludedOutputIds.Contains(output.OutputId))
            {
                continue;
            }

            var text = OutputTextFormatter.FormatNormalLines(output);
            if (!string.IsNullOrWhiteSpace(text))
            {
                await SpeakRepeatedAsync(text, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task SpeakTriggeredOutputsSafelyAsync(IEnumerable<OutputDisplayState> outputs)
    {
        try
        {
            await SpeakTriggeredOutputsAsync(outputs, _shutdown.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_disposed)
        {
        }
    }

    private async Task SpeakRepeatedAsync(string text, CancellationToken cancellationToken)
    {
        for (var index = 0; index < _repeatCount; index++)
        {
            if (index > 0 && _repeatInterval > TimeSpan.Zero)
            {
                await Task.Delay(_repeatInterval, cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            _speaker.Speak(text);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _shutdown.Cancel();
        _shutdown.Dispose();
        if (_speaker is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}

public sealed class SapiSpeechSynthesizer : ISpeechSynthesizer, IDisposable
{
    private const int SpeakAsync = 1;
    private const int PurgeBeforeSpeak = 2;
    private object? _voice;

    public SapiSpeechSynthesizer(int volume)
    {
        var voiceType = Type.GetTypeFromProgID("SAPI.SpVoice");
        _voice = voiceType is null ? null : Activator.CreateInstance(voiceType);
        if (_voice is not null)
        {
            _voice.GetType().InvokeMember(
                "Volume",
                System.Reflection.BindingFlags.SetProperty,
                null,
                _voice,
                [Math.Clamp(volume, 0, 100)]);
        }
    }

    public void Speak(string text)
    {
        if (_voice is null)
        {
            return;
        }

        _ = _voice.GetType().InvokeMember(
            "Speak",
            System.Reflection.BindingFlags.InvokeMethod,
            null,
            _voice,
            [text, SpeakAsync]);
    }

    public void Dispose()
    {
        var voice = _voice;
        if (voice is null)
        {
            return;
        }

        _voice = null;
        try
        {
            _ = voice.GetType().InvokeMember(
                "Speak",
                System.Reflection.BindingFlags.InvokeMethod,
                null,
                voice,
                ["", PurgeBeforeSpeak]);
        }
        catch
        {
        }
        finally
        {
            try
            {
                if (Marshal.IsComObject(voice))
                {
                    Marshal.FinalReleaseComObject(voice);
                }
            }
            catch
            {
            }
        }
    }
}
