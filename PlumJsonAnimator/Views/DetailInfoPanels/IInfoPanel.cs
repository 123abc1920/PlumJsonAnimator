using PlumJsonAnimator.Common.DTO;

namespace PlumJsonAnimator.Views;

public interface IInfoPanel
{
    static abstract PanelTypes InfoPanelType { get; }
    static abstract IInfoPanel Create(InfoPanelDTO infoPanelDTO);
}
