using PlumJsonAnimator.Common.Converters;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Common.DTO;

public class InfoPanelDTO
{
    public AttachmentFactory? AttachmentFactory { get; set; }
    public MainEntitiesState? MainEntitiesState { get; set; }
    public HistoryManager? HistoryManager { get; set; }
    public AttachmentTypeConverter? AttachmentTypeConverter { get; set; }
    public Slot? Slot { get; set; }
}
