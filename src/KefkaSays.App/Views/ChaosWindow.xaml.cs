using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class ChaosWindow
{
    public ChaosWindow(MechanicRegionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
