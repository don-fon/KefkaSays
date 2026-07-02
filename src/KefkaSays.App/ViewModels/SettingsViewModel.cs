using CommunityToolkit.Mvvm.ComponentModel;

namespace KefkaSays.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _windowsLocked;
}
