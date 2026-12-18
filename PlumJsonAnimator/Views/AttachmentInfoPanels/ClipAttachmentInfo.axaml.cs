using System.Collections.ObjectModel;
using Avalonia.Controls;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Models.Attachments;
using PlumJsonAnimator.ViewModels;

namespace PlumJsonAnimator.Views;

public partial class ClipAttachmentInfo : UserControl
{
    public ClipAttachmentInfo(
        ClipAttachment clipAttachment,
        ObservableCollection<Slot>? availableSlotNames
    )
    {
        InitializeComponent();
        DataContext = new ClipAttachmentInfoViewModel(clipAttachment, availableSlotNames);
    }
}
