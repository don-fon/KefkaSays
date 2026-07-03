using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KefkaSays.App.Services;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.ViewModels;

public sealed partial class MechanicRegionViewModel : ObservableObject
{
    private readonly TimelineDisplayService _displayService;
    private readonly InputSubmissionService _inputSubmissionService;
    private readonly string _regionKey;
    private readonly string _leftHotkey;
    private readonly string _rightHotkey;

    [ObservableProperty]
    private string _lastResultText = "";

    public MechanicRegionViewModel(TimelineConfig config, string regionKey, InputSubmissionService inputSubmissionService)
    {
        _regionKey = regionKey;
        _inputSubmissionService = inputSubmissionService;
        _displayService = new TimelineDisplayService(config);
        _leftHotkey = config.Hotkeys.Left;
        _rightHotkey = config.Hotkeys.Right;
        Title = config.Regions[regionKey].Title;
        _inputSubmissionService.SubmissionCompleted += (_, _) => Refresh();
        Refresh();
    }

    public string Title { get; }

    public ObservableCollection<MechanicCardViewModel> Cards { get; } = [];

    public bool HasActiveInput => Cards.SelectMany(card => card.Inputs).Any(input => input.IsActive);

    public void Refresh()
    {
        var cards = _displayService.GetVisibleMechanicCards(
            _regionKey,
            _inputSubmissionService.LogicalTime,
            _inputSubmissionService.State,
            _inputSubmissionService.CurrentInput);

        Cards.Clear();
        foreach (var card in cards)
        {
            Cards.Add(new MechanicCardViewModel(
                card,
                _leftHotkey,
                _rightHotkey,
                side => SubmitAsync(side)));
        }

        OnPropertyChanged(nameof(HasActiveInput));
    }

    private async Task SubmitAsync(InputSide side)
    {
        var result = await _inputSubmissionService.SubmitAsync(side, InputSource.Mouse);
        LastResultText = result.Accepted
            ? $"{result.Input!.InputId}: {result.Input.Value}"
            : result.RejectionReason ?? "";
        Refresh();
    }
}

public sealed class MechanicCardViewModel
{
    public MechanicCardViewModel(
        MechanicCardState state,
        string leftHotkey,
        string rightHotkey,
        Func<InputSide, Task> submitAsync)
    {
        MechanicId = state.MechanicId;
        Title = state.Title;
        Progress = state.Progress;
        IsResolved = state.IsResolved;
        IsActive = state.IsActive;
        Opacity = IsResolved ? 0.62 : 1.0;
        Inputs = state.Inputs
            .Select(input => new InputRowViewModel(input, leftHotkey, rightHotkey, submitAsync))
            .ToList();
    }

    public string MechanicId { get; }

    public string Title { get; }

    public double Progress { get; }

    public bool IsResolved { get; }

    public bool IsActive { get; }

    public double Opacity { get; }

    public IReadOnlyList<InputRowViewModel> Inputs { get; }
}

public sealed class InputRowViewModel
{
    public InputRowViewModel(
        InputRowState state,
        string leftHotkey,
        string rightHotkey,
        Func<InputSide, Task> submitAsync)
    {
        InputId = state.InputId;
        LeftButtonText = $"{leftHotkey} {state.LeftText}";
        RightButtonText = $"{rightHotkey} {state.RightText}";
        RecordedValue = state.RecordedValue ?? "";
        IsActive = state.IsActive;
        IsCompleted = state.IsCompleted;
        SubmitLeftCommand = new AsyncRelayCommand(
            () => submitAsync(InputSide.Left),
            () => IsActive);
        SubmitRightCommand = new AsyncRelayCommand(
            () => submitAsync(InputSide.Right),
            () => IsActive);
    }

    public string InputId { get; }

    public string LeftButtonText { get; }

    public string RightButtonText { get; }

    public string RecordedValue { get; }

    public bool IsActive { get; }

    public bool IsCompleted { get; }

    public IAsyncRelayCommand SubmitLeftCommand { get; }

    public IAsyncRelayCommand SubmitRightCommand { get; }
}
