using System.IO;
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
    private GlobalInputService? _globalInputService;
    private SessionLogWriter? _sessionLogWriter;
    private InputSubmissionService? _inputSubmissionService;
    private IFightClock? _clock;
    private DispatcherTimer? _refreshTimer;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var loader = new TimelineConfigLoader();
        var configPath = Path.Combine(AppContext.BaseDirectory, "Config", "timeline.jsonc");
        var config = await loader.LoadAsync(configPath);
        new TimelineConfigValidator().ValidateOrThrow(config);

        var monotonicClock = new SystemMonotonicClock();
        var clock = new FightClock(
            monotonicClock,
            TimelineTime.Parse(config.Clock.InitialTime),
            config.Sync.CorrectionSpeedPerSecond);
        var coordinator = new InputCoordinator(config, clock, new TimelineSynchronizer(config));
        _clock = clock;
        _sessionLogWriter = await SessionLogWriter.CreateAsync(Path.Combine(AppContext.BaseDirectory, "Logs", "Sessions"), configPath);
        _inputSubmissionService = new InputSubmissionService(coordinator, clock, _sessionLogWriter);

        _globalInputService = new GlobalInputService(new HotkeyInputFilter(config.Hotkeys.Left, config.Hotkeys.Right));
        _globalInputService.InputSubmitted += async (_, side) => await _inputSubmissionService.SubmitAsync(side, InputSource.Keyboard);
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
        var autoReset = new AutoResetService(config);

        var shell = new OverlayShellWindow(exdeath, chaos, kefka, output);
        MainWindow = shell;
        shell.Show();

        _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(config.Clock.RefreshIntervalMs) };
        _refreshTimer.Tick += async (_, _) =>
        {
            coordinator.DelayClockForMissingCurrentInput();

            var reset = autoReset.Evaluate(
                clock.LogicalTime,
                monotonicClock.Elapsed,
                clock.State,
                _inputSubmissionService.State);
            if (reset.ShouldReset)
            {
                await _inputSubmissionService.ResetAsync(reset.Reason);
                outputTracker.Reset();
            }

            exdeath.Refresh();
            chaos.Refresh();
            kefka.Refresh();
            output.Refresh();
        };
        _refreshTimer.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _globalInputService?.Dispose();
        _refreshTimer?.Stop();
        if (_sessionLogWriter is not null && _clock is not null && _inputSubmissionService is not null)
        {
            _sessionLogWriter.WriteStateSnapshotAsync(_inputSubmissionService.State, _clock.LogicalTime, _clock.State)
                .GetAwaiter()
                .GetResult();
            _sessionLogWriter.WriteSessionEndedAsync(_clock.LogicalTime, _clock.State)
                .GetAwaiter()
                .GetResult();
            _sessionLogWriter.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }

        base.OnExit(e);
    }
}
