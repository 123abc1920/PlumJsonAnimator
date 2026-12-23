using Avalonia.Controls;
using PlumJsonAnimator.Common.DTO;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;
using PlumJsonAnimator.ViewModels;

namespace PlumJsonAnimator.Views;

public partial class SlotInfo : UserControl, IInfoPanel
{
    public static PanelTypes InfoPanelType => PanelTypes.SLOTINFO;

    public SlotInfo(
        MainEntitiesState mainEntitiesState,
        HistoryManager historyManager,
        AttachmentFactory attachmentFactory
    )
    {
        InitializeComponent();
        DataContext = new SlotInfoViewModel(mainEntitiesState, historyManager, attachmentFactory);
    }

    public static IInfoPanel Create(InfoPanelDTO infoPanelDTO)
    {
        return new SlotInfo(
            infoPanelDTO.MainEntitiesState!,
            infoPanelDTO.HistoryManager!,
            infoPanelDTO.AttachmentFactory!
        );
    }
}
