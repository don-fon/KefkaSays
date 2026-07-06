using KefkaSays.App.ViewModels;
using System.Windows;

namespace KefkaSays.App.Views;

public partial class OverlayShellWindow
{
    public OverlayShellWindow(
        MechanicRegionViewModel exdeath,
        MechanicRegionViewModel chaos,
        MechanicRegionViewModel kefka,
        OutputRegionViewModel output)
    {
        InitializeComponent();
        ExdeathHost.Content = new MechanicRegionControl(exdeath);
        ChaosHost.Content = new MechanicRegionControl(chaos);
        KefkaHost.Content = new MechanicRegionControl(kefka);
        OutputHost.Content = new OutputRegionControl(output);
    }

    private void CloseButtonClick(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void MinimizeButtonClick(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }
}
