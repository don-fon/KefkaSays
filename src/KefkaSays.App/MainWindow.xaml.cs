using System.Windows;
using KefkaSays.App.Services;
using KefkaSays.Core.Models;

namespace KefkaSays.App;

public partial class MainWindow : Window
{
    private readonly InputSubmissionService _inputSubmissionService;

    public MainWindow(InputSubmissionService inputSubmissionService)
    {
        _inputSubmissionService = inputSubmissionService;
        InitializeComponent();
        Refresh();
    }

    private void SubmitLeft(object sender, RoutedEventArgs e) => Submit(InputSide.Left);

    private void SubmitRight(object sender, RoutedEventArgs e) => Submit(InputSide.Right);

    private async void Submit(InputSide side)
    {
        var result = await _inputSubmissionService.SubmitAsync(side, InputSource.Mouse);
        LastResultText.Text = result.Accepted
            ? $"Accepted {result.Input!.InputId}: {result.Input.Value}"
            : result.RejectionReason;
        Refresh();
    }

    private void Refresh()
    {
        var current = _inputSubmissionService.CurrentInput;
        CurrentInputText.Text = current is null
            ? "No active input"
            : $"{current.Id}: {current.DisplayText}";
    }
}
