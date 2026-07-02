using System.Windows;
using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class ExdeathWindow
{
    public ExdeathWindow(MechanicRegionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
