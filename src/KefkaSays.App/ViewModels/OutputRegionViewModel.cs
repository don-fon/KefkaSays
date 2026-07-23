using System.Collections.ObjectModel;
using System.IO;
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

    public IReadOnlyList<OutputDisplayState> Refresh()
    {
        var outputs = _tracker.GetVisibleOutputs(_clock.LogicalTime, _state);
        VisibleOutputs.Clear();
        foreach (var output in outputs)
        {
            VisibleOutputs.Add(new OutputItemViewModel(
                output.OutputId,
                output.Title,
                string.Join(Environment.NewLine, output.Lines),
                output.IsSpan,
                output.Progress,
                output.Phase.ToString(),
                output.Buffs));
        }

        return outputs;
    }
}

public sealed partial class OutputItemViewModel : ObservableObject
{
    public OutputItemViewModel(
        string outputId,
        string title,
        string text,
        bool isSpan,
        double progress,
        string phaseStyle,
        IReadOnlyList<OutputBuffIconState> buffs)
    {
        OutputId = outputId;
        Title = title;
        Text = text;
        IsSpan = isSpan;
        Progress = progress;
        PhaseStyle = phaseStyle;
        foreach (var buff in buffs)
        {
            Buffs.Add(new OutputBuffIconViewModel(buff));
        }
    }

    public string OutputId { get; }

    public string Title { get; }

    public bool IsSpan { get; }

    public ObservableCollection<OutputBuffIconViewModel> Buffs { get; } = [];

    [ObservableProperty]
    private string _text;

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private string _phaseStyle;
}

public sealed partial class OutputBuffIconViewModel : ObservableObject
{
    public OutputBuffIconViewModel(OutputBuffIconState state)
    {
        BuffId = state.Id;
        IconPath = Path.IsPathRooted(state.IconPath)
            ? state.IconPath
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, state.IconPath));
    }

    public string BuffId { get; }

    [ObservableProperty]
    private string _iconPath;
}
