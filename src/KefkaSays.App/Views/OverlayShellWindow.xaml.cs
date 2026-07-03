using KefkaSays.App.ViewModels;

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
}
