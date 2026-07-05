using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.ViewModels;

public sealed class OutputRegionViewModel
{
    private readonly OutputLifecycleTracker _tracker;
    private readonly FightState _state;
    private readonly IFightClock _clock;

    public OutputRegionViewModel(OutputLifecycleTracker tracker, FightState state, IFightClock clock)
    {
        _tracker = tracker;
        _state = state;
        _clock = clock;
        Refresh();
    }

    public ObservableCollection<OutputItemViewModel> VisibleOutputs { get; } = [];

    public void Refresh()
    {
        var outputs = _tracker.GetVisibleOutputs(_clock.LogicalTime, _state);
        VisibleOutputs.Clear();
        foreach (var output in outputs)
        {
            VisibleOutputs.Add(new OutputItemViewModel(
                output.OutputId,
                string.Join(Environment.NewLine, output.Lines),
                output.Progress,
                output.Phase.ToString()));
        }
    }
}

public sealed partial class OutputItemViewModel : ObservableObject
{
    public OutputItemViewModel(string outputId, string text, double progress, string phaseStyle)
    {
        OutputId = outputId;
        Text = text;
        Progress = progress;
        PhaseStyle = phaseStyle;
    }

    public string OutputId { get; }

    [ObservableProperty]
    private string _text;

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private string _phaseStyle;
}
