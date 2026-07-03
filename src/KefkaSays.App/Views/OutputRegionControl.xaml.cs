using System.Windows.Controls;
using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class OutputRegionControl : UserControl
{
    public OutputRegionControl(OutputRegionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
