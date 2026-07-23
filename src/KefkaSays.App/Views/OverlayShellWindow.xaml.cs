using KefkaSays.App.ViewModels;
using KefkaSays.App.Services;
using KefkaSays.Core.Models;
using System.Windows;

namespace KefkaSays.App.Views;

public partial class OverlayShellWindow
{
    private readonly OutputTtsService _outputTts;
    private readonly OutputGameTextService _outputGameText;
    private readonly Func<Task> _resetAsync;

    public OverlayShellWindow(
        MechanicRegionViewModel exdeath,
        MechanicRegionViewModel chaos,
        MechanicRegionViewModel kefka,
        OutputRegionViewModel output,
        OutputTtsService outputTts,
        OutputGameTextService outputGameText,
        DisplayConfig display,
        Func<Task> resetAsync)
    {
        _outputTts = outputTts;
        _outputGameText = outputGameText;
        _resetAsync = resetAsync;
        InitializeComponent();
        Width = display.OverlayWidth;
        Height = display.OverlayHeight;
        MinHeight = display.OverlayHeight;
        Opacity = display.OverlayOpacity;
        ExdeathHost.Content = new MechanicRegionControl(exdeath);
        ChaosHost.Content = new MechanicRegionControl(chaos);
        KefkaHost.Content = new MechanicRegionControl(kefka);
        OutputHost.Content = new OutputRegionControl(output);
        TtsToggle.IsChecked = _outputTts.IsEnabled;
        GameTextToggle.IsChecked = _outputGameText.IsEnabled;
    }

    private void CloseButtonClick(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void MinimizeButtonClick(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private async void ResetButtonClick(object sender, RoutedEventArgs e)
    {
        await _resetAsync();
    }

    private void TtsToggleChanged(object sender, RoutedEventArgs e)
    {
        _outputTts.IsEnabled = TtsToggle.IsChecked == true;
    }

    private void GameTextToggleChanged(object sender, RoutedEventArgs e)
    {
        _outputGameText.IsEnabled = GameTextToggle.IsChecked == true;
    }
}
