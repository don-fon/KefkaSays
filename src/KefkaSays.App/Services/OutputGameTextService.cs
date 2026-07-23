using KefkaSays.Core.Models;

namespace KefkaSays.App.Services;

public interface IGameTextSender
{
    Task SendKeyAsync(string key, CancellationToken cancellationToken);
    Task SendTextAsync(string text, CancellationToken cancellationToken);
}

public sealed class OutputGameTextService : IDisposable
{
    private readonly IGameTextSender _sender;
    private readonly IReadOnlyList<GameTextOperationConfig> _operations;
    private readonly HashSet<string> _excludedOutputIds;
    private readonly Func<string, object, Task> _logAsync;
    private readonly bool _splitLines;
    private readonly CancellationTokenSource _shutdown = new();
    private bool _disposed;

    public OutputGameTextService(
        GameTextConfig config,
        IGameTextSender sender,
        Func<string, object, Task>? logAsync = null)
    {
        IsEnabled = config.Enabled;
        _sender = sender;
        _operations = config.Operations;
        _excludedOutputIds = new HashSet<string>(config.ExcludedOutputIds, StringComparer.OrdinalIgnoreCase);
        _logAsync = logAsync ?? ((_, _) => Task.CompletedTask);
        _splitLines = config.SplitLines;
    }

    public bool IsEnabled { get; set; }

    public void SendTriggeredOutputs(IEnumerable<OutputDisplayState> outputs)
    {
        if (_disposed)
        {
            return;
        }

        _ = SendTriggeredOutputsSafelyAsync(outputs);
    }

    public Task SendTriggeredOutputsAsync(IEnumerable<OutputDisplayState> outputs) =>
        SendTriggeredOutputsAsync(outputs, CancellationToken.None);

    private async Task SendTriggeredOutputsAsync(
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
                await SafeLogAsync(
                    "GameTextOutputTriggered",
                    new { outputId = output.OutputId, text, splitLines = _splitLines },
                    cancellationToken).ConfigureAwait(false);

                foreach (var message in GetMessages(text))
                {
                    try
                    {
                        await ExecuteOperationsAsync(message, cancellationToken).ConfigureAwait(false);
                        await SafeLogAsync(
                            "GameTextMessageSent",
                            new { outputId = output.OutputId, message },
                            cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception exception)
                    {
                        await SafeLogAsync(
                            "GameTextMessageFailed",
                            new { outputId = output.OutputId, message, exception = exception.ToString() },
                            cancellationToken).ConfigureAwait(false);
                    }
                }
            }
        }
    }

    private IEnumerable<string> GetMessages(string text)
    {
        if (!_splitLines)
        {
            yield return text;
            yield break;
        }

        foreach (var line in text.Replace("\r\n", "\n").Split('\n'))
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                yield return line;
            }
        }
    }

    private async Task SendTriggeredOutputsSafelyAsync(IEnumerable<OutputDisplayState> outputs)
    {
        try
        {
            await SendTriggeredOutputsAsync(outputs, _shutdown.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_disposed)
        {
        }
        catch (Exception exception)
        {
            await SafeLogAsync(
                "GameTextSendFailed",
                new { exception = exception.ToString() },
                CancellationToken.None).ConfigureAwait(false);
        }
    }

    private async Task SafeLogAsync(string eventType, object payload, CancellationToken cancellationToken)
    {
        try
        {
            await _logAsync(eventType, payload).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
        }
    }

    private async Task ExecuteOperationsAsync(string outputText, CancellationToken cancellationToken)
    {
        foreach (var operation in _operations)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (operation.Type.Equals("key", StringComparison.OrdinalIgnoreCase))
            {
                await _sender.SendKeyAsync(operation.Key ?? "", cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (operation.Type.Equals("text", StringComparison.OrdinalIgnoreCase))
            {
                await _sender.SendTextAsync((operation.Text ?? "").Replace("{text}", outputText), cancellationToken)
                    .ConfigureAwait(false);
                continue;
            }

            if (operation.Type.Equals("delay", StringComparison.OrdinalIgnoreCase) && operation.DelayMs > 0)
            {
                await Task.Delay(operation.DelayMs, cancellationToken).ConfigureAwait(false);
            }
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
    }
}
