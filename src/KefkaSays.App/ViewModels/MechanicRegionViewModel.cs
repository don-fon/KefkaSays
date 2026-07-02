using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KefkaSays.App.Services;
using KefkaSays.Core.Models;

namespace KefkaSays.App.ViewModels;

public sealed partial class MechanicRegionViewModel : ObservableObject
{
    private readonly InputSubmissionService _inputSubmissionService;
    private readonly string _regionKey;
    private readonly IReadOnlyDictionary<string, string> _regionByInputId;

    [ObservableProperty]
    private string _currentInputText = "Waiting";

    [ObservableProperty]
    private string _lastResultText = "";

    [ObservableProperty]
    private bool _hasActiveInput;

    public MechanicRegionViewModel(TimelineConfig config, string regionKey, InputSubmissionService inputSubmissionService)
    {
        _regionKey = regionKey;
        _inputSubmissionService = inputSubmissionService;
        Title = config.Regions[regionKey].Title;
        _regionByInputId = config.Mechanics
            .SelectMany(mechanic => mechanic.Inputs.Select(input => new { input.Id, mechanic.Region }))
            .ToDictionary(item => item.Id, item => item.Region, StringComparer.OrdinalIgnoreCase);
        _inputSubmissionService.SubmissionCompleted += (_, _) => Refresh();
        Refresh();
    }

    public string Title { get; }

    [RelayCommand(CanExecute = nameof(HasActiveInput))]
    private async Task SubmitLeftAsync() => await SubmitAsync(InputSide.Left);

    [RelayCommand(CanExecute = nameof(HasActiveInput))]
    private async Task SubmitRightAsync() => await SubmitAsync(InputSide.Right);

    private async Task SubmitAsync(InputSide side)
    {
        var result = await _inputSubmissionService.SubmitAsync(side, InputSource.Mouse);
        LastResultText = result.Accepted
            ? $"{result.Input!.InputId}: {result.Input.Value}"
            : result.RejectionReason ?? "";
        Refresh();
    }

    public void Refresh()
    {
        var current = _inputSubmissionService.CurrentInput;
        HasActiveInput = current is not null &&
            _regionByInputId.TryGetValue(current.Id, out var region) &&
            string.Equals(region, _regionKey, StringComparison.OrdinalIgnoreCase);
        CurrentInputText = HasActiveInput && current is not null
            ? current.DisplayText
            : "Waiting";
        SubmitLeftCommand.NotifyCanExecuteChanged();
        SubmitRightCommand.NotifyCanExecuteChanged();
    }
}
