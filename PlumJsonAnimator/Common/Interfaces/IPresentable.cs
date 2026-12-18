using Avalonia.Media;
using PlumJsonAnimator.Common.DTO;
using PlumJsonAnimator.Views;

namespace PlumJsonAnimator.Common.Interfaces;

public interface IPresentableItem
{
    public PanelTypes PanelType { get; }
    public void Draw(DrawingContext context);
    public InfoPanelDTO GetInfoPanelDTO();
}
