using Avalonia.Controls;
using PlumJsonAnimator.Common.Converters;
using PlumJsonAnimator.Common.DTO;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Services;
using PlumJsonAnimator.ViewModels;

namespace PlumJsonAnimator.Views;

public partial class AttachmentInfo : UserControl, IInfoPanel
{
    public static PanelTypes InfoPanelType => PanelTypes.ATTACHMENTINFO;

    public AttachmentInfo(
        GlobalState globalState,
        HistoryManager historyManager,
        AttachmentTypeConverter attachmentTypeConverter,
        Slot slot
    )
    {
        InitializeComponent();
        DataContext = new AttachmentInfoViewModel(
            globalState,
            historyManager,
            attachmentTypeConverter,
            slot
        );
    }

    public static IInfoPanel Create(InfoPanelDTO infoPanelDTO)
    {
        return new AttachmentInfo(
            infoPanelDTO.GlobalState!,
            infoPanelDTO.HistoryManager!,
            infoPanelDTO.AttachmentTypeConverter!,
            infoPanelDTO.Slot!
        );
    }
}
