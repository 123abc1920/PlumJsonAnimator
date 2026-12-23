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
        MainEntitiesState mainEbtitiesState,
        HistoryManager historyManager,
        AttachmentTypeConverter attachmentTypeConverter,
        Slot slot
    )
    {
        InitializeComponent();
        DataContext = new AttachmentInfoViewModel(
            mainEbtitiesState,
            historyManager,
            attachmentTypeConverter,
            slot
        );
    }

    public static IInfoPanel Create(InfoPanelDTO infoPanelDTO)
    {
        return new AttachmentInfo(
            infoPanelDTO.MainEntitiesState!,
            infoPanelDTO.HistoryManager!,
            infoPanelDTO.AttachmentTypeConverter!,
            infoPanelDTO.Slot!
        );
    }
}
