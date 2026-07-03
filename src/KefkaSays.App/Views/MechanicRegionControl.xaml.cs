using System.Windows.Controls;
using System.Windows.Input;
using KefkaSays.App.ViewModels;

namespace KefkaSays.App.Views;

public partial class MechanicRegionControl : UserControl
{
    public MechanicRegionControl(MechanicRegionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void SubmitButtonPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Button button || button.Command is null)
        {
            return;
        }

        var parameter = button.CommandParameter;
        if (!button.Command.CanExecute(parameter))
        {
            return;
        }

        button.Command.Execute(parameter);
        e.Handled = true;
    }
}
