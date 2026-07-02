using CommunityToolkit.Mvvm.ComponentModel;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.ViewModels;

public sealed partial class OutputRegionViewModel : ObservableObject
{
    private readonly OutputLifecycleTracker _tracker;
    private readonly FightState _state;
    private readonly IFightClock _clock;

    [ObservableProperty]
    private string _outputText = "";

    [ObservableProperty]
    private double _progress;

    public OutputRegionViewModel(OutputLifecycleTracker tracker, FightState state, IFightClock clock)
    {
        _tracker = tracker;
        _state = state;
        _clock = clock;
        Refresh();
    }

    public void Refresh()
    {
        var output = _tracker.GetVisibleOutputs(_clock.LogicalTime, _state).LastOrDefault();
        OutputText = output is null ? "" : string.Join(Environment.NewLine, output.Lines);
        Progress = output?.Progress ?? 0;
    }
}
