using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class SettingsWindow
{
    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
