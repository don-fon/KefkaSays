using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class OutputWindow
{
    public OutputWindow(OutputRegionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
