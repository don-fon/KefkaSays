using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using KefkaSays.App.Services;
using KefkaSays.App.ViewModels;
using KefkaSays.App.Views;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App;

public partial class App : Application
{
    private bool _forceExitStarted;
    private GlobalInputService? _globalInputService;
    private SessionLogWriter? _sessionLogWriter;
    private InputSubmissionService? _inputSubmissionService;
    private IFightClock? _clock;
    private DispatcherTimer? _refreshTimer;
    private OutputTtsService? _outputTts;
    private OutputGameTextService? _outputGameText;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        TerminateStaleSamePathInstances();

        var loader = new TimelineConfigLoader();
        var configPath = Path.Combine(AppContext.BaseDirectory, "Config", "timeline.jsonc");
        var config = await loader.LoadAsync(configPath);
        new TimelineConfigValidator().ValidateOrThrow(config);

        var monotonicClock = new SystemMonotonicClock();
        var clock = new FightClock(
            monotonicClock,
            TimelineTime.Parse(config.Clock.InitialTime));
        var coordinator = new InputCoordinator(config, clock, new TimelineSynchronizer(config));
        _clock = clock;
        _sessionLogWriter = await SessionLogWriter.CreateAsync(Path.Combine(AppContext.BaseDirectory, "Logs", "Sessions"), configPath);
        _inputSubmissionService = new InputSubmissionService(coordinator, clock, _sessionLogWriter);

        _globalInputService = new GlobalInputService(new HotkeyInputFilter(config.Hotkeys.Left, config.Hotkeys.Right));
        _globalInputService.InputSubmitted += (_, side) =>
            Dispatcher.BeginInvoke(() => _ = _inputSubmissionService.SubmitAsync(side, InputSource.Keyboard));
        _globalInputService.Start();

        DispatcherUnhandledException += async (_, args) =>
        {
            if (_sessionLogWriter is not null && _clock is not null && _inputSubmissionService is not null)
            {
                await _sessionLogWriter.WriteUnhandledExceptionAsync(
                    args.Exception,
                    _inputSubmissionService.State,
                    _clock.LogicalTime,
                    _clock.State);
            }
        };

        var exdeath = new MechanicRegionViewModel(config, "exdeath", _inputSubmissionService);
        var chaos = new MechanicRegionViewModel(config, "chaos", _inputSubmissionService);
        var kefka = new MechanicRegionViewModel(config, "kefka", _inputSubmissionService);
        var outputTracker = new OutputLifecycleTracker(config, new OutputRuleEvaluator(config));
        var output = new OutputRegionViewModel(
            outputTracker,
            _inputSubmissionService.State,
            clock);
        _outputTts = new OutputTtsService(config.Tts, new SapiSpeechSynthesizer(config.Tts.Volume));
        _outputGameText = new OutputGameTextService(
            config.GameText,
            new WindowsKeyboardGameTextSender(),
            (eventType, payload) => _sessionLogWriter.WriteAsync(eventType, clock.LogicalTime, clock.State, payload));
        var autoReset = new AutoResetService(config);

        var shell = new OverlayShellWindow(
            exdeath,
            chaos,
            kefka,
            output,
            _outputTts,
            _outputGameText,
            config.Display,
            () => ResetSessionAsync(AutoResetReason.Manual));
        MainWindow = shell;
        shell.Show();

        _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(config.Clock.RefreshIntervalMs) };
        _refreshTimer.Tick += async (_, _) =>
        {
            var reset = autoReset.Evaluate(
                clock.LogicalTime,
                monotonicClock.Elapsed,
                clock.State,
                _inputSubmissionService.State);
            if (reset.ShouldReset)
            {
                await ResetSessionAsync(reset.Reason);
            }

            exdeath.Refresh();
            chaos.Refresh();
            kefka.Refresh();
            var triggeredOutputs = output.Refresh();
            _outputTts.SpeakTriggeredOutputs(triggeredOutputs);
            _outputGameText.SendTriggeredOutputs(triggeredOutputs);
        };
        _refreshTimer.Start();

        async Task ResetSessionAsync(AutoResetReason reason)
        {
            await _inputSubmissionService.ResetAsync(reason);
            outputTracker.Reset();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _globalInputService?.Dispose();
        _refreshTimer?.Stop();
        _outputTts?.Dispose();
        _outputGameText?.Dispose();
        if (_sessionLogWriter is not null && _clock is not null && _inputSubmissionService is not null)
        {
            _sessionLogWriter.WriteStateSnapshotAsync(_inputSubmissionService.State, _clock.LogicalTime, _clock.State)
                .GetAwaiter()
                .GetResult();
            _sessionLogWriter.WriteSessionEndedAsync(_clock.LogicalTime, _clock.State)
                .GetAwaiter()
                .GetResult();
        }

        ForceTerminateCurrentProcess();
        base.OnExit(e);
    }

    private static void TerminateStaleSamePathInstances()
    {
        using var current = Process.GetCurrentProcess();
        var currentPath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(currentPath))
        {
            return;
        }

        foreach (var process in Process.GetProcessesByName(current.ProcessName))
        {
            using (process)
            {
                if (process.Id == current.Id)
                {
                    continue;
                }

                string? processPath;
                try
                {
                    processPath = process.MainModule?.FileName;
                }
                catch
                {
                    continue;
                }

                if (!string.Equals(processPath, currentPath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch
                {
                }
            }
        }
    }

    private void ForceTerminateCurrentProcess()
    {
        if (_forceExitStarted)
        {
            return;
        }

        _forceExitStarted = true;
        Environment.FailFast("KefkaSays shutdown cleanup completed.");
    }
}
