using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class KefkaWindow
{
    public KefkaWindow(MechanicRegionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
