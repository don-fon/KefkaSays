using System.Windows.Controls;
using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class MechanicRegionControl : UserControl
{
    public MechanicRegionControl(MechanicRegionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
