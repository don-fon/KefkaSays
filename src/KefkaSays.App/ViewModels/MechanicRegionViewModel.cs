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
    private readonly Func<InputSide, Task> _submitAsync;

    public MechanicRegionViewModel(TimelineConfig config, string regionKey, InputSubmissionService inputSubmissionService)
    {
        _regionKey = regionKey;
        _inputSubmissionService = inputSubmissionService;
        _displayService = new TimelineDisplayService(config);
        _submitAsync = SubmitAsync;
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

        var hadActiveInput = HasActiveInput;
        if (!TryUpdateCards(cards))
        {
            RebuildCards(cards);
        }

        if (hadActiveInput != HasActiveInput)
        {
            OnPropertyChanged(nameof(HasActiveInput));
        }
    }

    private async Task SubmitAsync(InputSide side)
    {
        await _inputSubmissionService.SubmitAsync(side, InputSource.Mouse);
        Refresh();
    }

    private bool TryUpdateCards(IReadOnlyList<MechanicCardState> cards)
    {
        if (Cards.Count != cards.Count)
        {
            return false;
        }

        for (var index = 0; index < cards.Count; index++)
        {
            if (!Cards[index].TryUpdate(cards[index]))
            {
                return false;
            }
        }

        return true;
    }

    private void RebuildCards(IReadOnlyList<MechanicCardState> cards)
    {
        Cards.Clear();
        foreach (var card in cards)
        {
            Cards.Add(new MechanicCardViewModel(card, _submitAsync));
        }

        OnPropertyChanged(nameof(HasActiveInput));
    }
}

public sealed partial class MechanicCardViewModel : ObservableObject
{
    public MechanicCardViewModel(
        MechanicCardState state,
        Func<InputSide, Task> submitAsync)
    {
        MechanicId = state.MechanicId;
        Title = state.Title;
        Inputs = state.Inputs
            .Select(input => new InputRowViewModel(input, submitAsync))
            .ToList();
        Update(state);
    }

    public string MechanicId { get; }

    public string Title { get; }

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private bool _isResolved;

    [ObservableProperty]
    private bool _isActive;

    [ObservableProperty]
    private double _opacity = 1.0;

    public IReadOnlyList<InputRowViewModel> Inputs { get; }

    public bool TryUpdate(MechanicCardState state)
    {
        if (!string.Equals(MechanicId, state.MechanicId, StringComparison.OrdinalIgnoreCase) ||
            Inputs.Count != state.Inputs.Count)
        {
            return false;
        }

        for (var index = 0; index < state.Inputs.Count; index++)
        {
            if (!string.Equals(Inputs[index].InputId, state.Inputs[index].InputId, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        Update(state);
        return true;
    }

    private void Update(MechanicCardState state)
    {
        Progress = state.Progress;
        IsResolved = state.IsResolved;
        IsActive = state.IsActive;
        Opacity = IsResolved ? 0.62 : 1.0;

        for (var index = 0; index < state.Inputs.Count; index++)
        {
            Inputs[index].Update(state.Inputs[index]);
        }
    }
}

public sealed partial class InputRowViewModel : ObservableObject
{
    public InputRowViewModel(
        InputRowState state,
        Func<InputSide, Task> submitAsync)
    {
        InputId = state.InputId;
        LeftButtonText = state.LeftText;
        RightButtonText = state.RightText;
        SubmitLeftCommand = new AsyncRelayCommand(
            () => submitAsync(InputSide.Left),
            () => IsActive);
        SubmitRightCommand = new AsyncRelayCommand(
            () => submitAsync(InputSide.Right),
            () => IsActive);
        Update(state);
    }

    public string InputId { get; }

    public string LeftButtonText { get; }

    public string RightButtonText { get; }

    [ObservableProperty]
    private string _recordedValue = "";

    [ObservableProperty]
    private bool _isActive;

    [ObservableProperty]
    private bool _isHighlighted;

    [ObservableProperty]
    private bool _isLeftSelected;

    [ObservableProperty]
    private bool _isRightSelected;

    [ObservableProperty]
    private string _leftOptionState = "";

    [ObservableProperty]
    private string _rightOptionState = "";

    [ObservableProperty]
    private bool _isCompleted;

    public IAsyncRelayCommand SubmitLeftCommand { get; }

    public IAsyncRelayCommand SubmitRightCommand { get; }

    public void Update(InputRowState state)
    {
        RecordedValue = state.RecordedValue ?? "";
        IsActive = state.IsActive;
        IsHighlighted = state.IsActive;
        IsLeftSelected = state.SelectedSide == InputSide.Left;
        IsRightSelected = state.SelectedSide == InputSide.Right;
        LeftOptionState = IsLeftSelected ? "Selected" : "";
        RightOptionState = IsRightSelected ? "Selected" : "";
        IsCompleted = state.IsCompleted;
    }

    partial void OnIsActiveChanged(bool value)
    {
        SubmitLeftCommand.NotifyCanExecuteChanged();
        SubmitRightCommand.NotifyCanExecuteChanged();
    }
}
