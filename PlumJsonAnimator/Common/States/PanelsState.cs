using CommunityToolkit.Mvvm.ComponentModel;

namespace PlumJsonAnimator.Common.States;

public partial class PanelState : ObservableObject
{
    [ObservableProperty]
    private object? _currentInfoPanel;
}
