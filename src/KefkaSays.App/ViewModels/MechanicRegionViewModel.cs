using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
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
    private readonly int _maxCardSlots;
    private readonly Func<string, InputSide, Task> _submitAsync;

    public MechanicRegionViewModel(TimelineConfig config, string regionKey, InputSubmissionService inputSubmissionService)
    {
        _regionKey = regionKey;
        _inputSubmissionService = inputSubmissionService;
        _displayService = new TimelineDisplayService(config);
        _maxCardSlots = config.Display.MaxCardsPerRegion;
        _submitAsync = SubmitAsync;
        Title = config.Regions[regionKey].Title;
        EnsureSlotCount();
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
        ApplyCardsToSlots(cards);

        if (hadActiveInput != HasActiveInput)
        {
            OnPropertyChanged(nameof(HasActiveInput));
        }
    }

    private async Task SubmitAsync(string inputId, InputSide side)
    {
        await _inputSubmissionService.SubmitMouseAsync(inputId, side);
        Refresh();
    }

    private void EnsureSlotCount()
    {
        while (Cards.Count < _maxCardSlots)
        {
            Cards.Add(MechanicCardViewModel.CreatePlaceholder(_submitAsync));
        }

        while (Cards.Count > _maxCardSlots)
        {
            Cards.RemoveAt(Cards.Count - 1);
        }
    }

    private void ApplyCardsToSlots(IReadOnlyList<MechanicCardState> cards)
    {
        EnsureSlotCount();

        var remaining = cards.ToList();
        var assigned = new bool[Cards.Count];

        for (var slot = 0; slot < Cards.Count; slot++)
        {
            if (Cards[slot].IsPlaceholder)
            {
                continue;
            }

            var index = remaining.FindIndex(card =>
                string.Equals(card.MechanicId, Cards[slot].MechanicId, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                continue;
            }

            Cards[slot].Update(remaining[index]);
            remaining.RemoveAt(index);
            assigned[slot] = true;
        }

        for (var slot = 0; slot < Cards.Count; slot++)
        {
            if (assigned[slot])
            {
                continue;
            }

            if (remaining.Count > 0)
            {
                Cards[slot].Update(remaining[0]);
                remaining.RemoveAt(0);
            }
            else
            {
                Cards[slot].Clear();
            }
        }

        OnPropertyChanged(nameof(HasActiveInput));
    }
}

public sealed partial class MechanicCardViewModel : ObservableObject
{
    public MechanicCardViewModel(
        MechanicCardState state,
        Func<string, InputSide, Task> submitAsync)
    {
        _submitAsync = submitAsync;
        Update(state);
    }

    private readonly Func<string, InputSide, Task> _submitAsync;

    public static MechanicCardViewModel CreatePlaceholder(Func<string, InputSide, Task> submitAsync) => new(submitAsync);

    private MechanicCardViewModel(Func<string, InputSide, Task> submitAsync)
    {
        _submitAsync = submitAsync;
    }

    [ObservableProperty]
    private string _mechanicId = "";

    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private bool _isResolved;

    [ObservableProperty]
    private bool _isActive;

    [ObservableProperty]
    private string _phaseStyle = "";

    [ObservableProperty]
    private double _opacity = 1.0;

    [ObservableProperty]
    private bool _isPlaceholder = true;

    public Visibility SlotVisibility => IsPlaceholder ? Visibility.Hidden : Visibility.Visible;

    public ObservableCollection<InputRowViewModel> Inputs { get; } = [];

    public ObservableCollection<BuffIconViewModel> Buffs { get; } = [];

    public void Update(MechanicCardState state)
    {
        MechanicId = state.MechanicId;
        Title = state.Title;
        Progress = state.Progress;
        IsResolved = state.IsResolved;
        IsActive = state.IsActive;
        PhaseStyle = state.Phase.ToString();
        Opacity = IsResolved ? 0.62 : 1.0;
        IsPlaceholder = false;

        if (!TryUpdateInputs(state.Inputs))
        {
            RebuildInputs(state.Inputs);
        }

        if (!TryUpdateBuffs(state.Buffs))
        {
            RebuildBuffs(state.Buffs);
        }
    }

    public void Clear()
    {
        MechanicId = "";
        Title = "";
        Progress = 0;
        IsResolved = false;
        IsActive = false;
        PhaseStyle = "";
        Opacity = 0;
        IsPlaceholder = true;
        Inputs.Clear();
        Buffs.Clear();
    }

    private bool TryUpdateInputs(IReadOnlyList<InputRowState> inputs)
    {
        if (Inputs.Count != inputs.Count)
        {
            return false;
        }

        for (var index = 0; index < inputs.Count; index++)
        {
            if (!string.Equals(Inputs[index].InputId, inputs[index].InputId, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        for (var index = 0; index < inputs.Count; index++)
        {
            Inputs[index].Update(inputs[index]);
        }

        return true;
    }

    private void RebuildInputs(IReadOnlyList<InputRowState> inputs)
    {
        Inputs.Clear();
        foreach (var input in inputs)
        {
            Inputs.Add(new InputRowViewModel(input, _submitAsync));
        }
    }

    private bool TryUpdateBuffs(IReadOnlyList<MechanicBuffIconState> buffs)
    {
        if (Buffs.Count != buffs.Count)
        {
            return false;
        }

        for (var index = 0; index < buffs.Count; index++)
        {
            if (!string.Equals(Buffs[index].BuffId, buffs[index].Id, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        for (var index = 0; index < buffs.Count; index++)
        {
            Buffs[index].Update(buffs[index]);
        }

        return true;
    }

    private void RebuildBuffs(IReadOnlyList<MechanicBuffIconState> buffs)
    {
        Buffs.Clear();
        foreach (var buff in buffs)
        {
            Buffs.Add(new BuffIconViewModel(buff));
        }
    }

    partial void OnIsPlaceholderChanged(bool value)
    {
        OnPropertyChanged(nameof(SlotVisibility));
    }
}

public sealed partial class BuffIconViewModel : ObservableObject
{
    public BuffIconViewModel(MechanicBuffIconState state)
    {
        BuffId = state.Id;
        Update(state);
    }

    public string BuffId { get; }

    [ObservableProperty]
    private string _iconPath = "";

    public void Update(MechanicBuffIconState state)
    {
        IconPath = Path.IsPathRooted(state.IconPath)
            ? state.IconPath
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, state.IconPath));
    }
}

public sealed partial class InputRowViewModel : ObservableObject
{
    public InputRowViewModel(
        InputRowState state,
        Func<string, InputSide, Task> submitAsync)
    {
        InputId = state.InputId;
        LeftButtonText = state.LeftText;
        RightButtonText = state.RightText;
        SubmitLeftCommand = new AsyncRelayCommand(
            () => submitAsync(InputId, InputSide.Left),
            () => CanSubmit);
        SubmitRightCommand = new AsyncRelayCommand(
            () => submitAsync(InputId, InputSide.Right),
            () => CanSubmit);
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

    public bool CanSubmit => IsActive || IsCompleted;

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
        OnPropertyChanged(nameof(CanSubmit));
        SubmitLeftCommand.NotifyCanExecuteChanged();
        SubmitRightCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsActiveChanged(bool value)
    {
        OnPropertyChanged(nameof(CanSubmit));
        SubmitLeftCommand.NotifyCanExecuteChanged();
        SubmitRightCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsCompletedChanged(bool value)
    {
        OnPropertyChanged(nameof(CanSubmit));
        SubmitLeftCommand.NotifyCanExecuteChanged();
        SubmitRightCommand.NotifyCanExecuteChanged();
    }
}
