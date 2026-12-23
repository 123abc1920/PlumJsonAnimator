using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.DTO;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.Resources;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Models.Attachments;
using PlumJsonAnimator.Services;
using PlumJsonAnimator.ViewModels;

namespace PlumJsonAnimator.Views;

public partial class BoneInfo : UserControl, IInfoPanel
{
    public static PanelTypes InfoPanelType => PanelTypes.BONEINFO;

    public BoneInfo(MainEntitiesState mainEntitiesState, HistoryManager historyManager)
    {
        InitializeComponent();
        DataContext = new BoneInfoViewModel(mainEntitiesState, historyManager);
    }

    private void OnSlotSelectionChanged(object sender, TappedEventArgs e)
    {
        Slot? selectedSlot = SlotsList.SelectedItem as Slot;
        if (selectedSlot != null)
        {
            if (DataContext is BoneInfoViewModel viewModel)
            {
                viewModel.MainEntitiesState.SelectedItem = selectedSlot;
            }
        }
    }

    private void OnListBoxDrop(object sender, DragEventArgs e)
    {
        var listBox = (ListBox)sender;
        var point = e.GetPosition(listBox);
        var item = listBox.InputHitTest(point) as Visual;

        while (item != null && !(item is ListBoxItem))
        {
            item = item.Parent as Visual;
        }

        if (item is ListBoxItem listBoxItem)
        {
            if (
                e.Data.Get(Consts.ResourceDragData) is ImageRes imageRes
                && listBoxItem.DataContext is Slot slot
            )
            {
                if (DataContext is MainWindowViewModel viewModel)
                {
                    viewModel.CurrentProject.CurrentSkin.BindSlotAttachment(
                        slot,
                        viewModel._attachmentFactory.CreateAttachmentByType(
                            AttachmentTypes.REGION,
                            new AttachmentDTO() { Name = imageRes.Name, Res = imageRes }
                        )
                    );
                }
                e.Handled = true;
            }
        }
    }

    private void OnAttachmentDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is BoneInfoViewModel vm)
        {
            vm.OpenAttachment.Execute(null);
        }
    }

    public static IInfoPanel Create(InfoPanelDTO infoPanelDTO)
    {
        return new BoneInfo(infoPanelDTO.MainEntitiesState!, infoPanelDTO.HistoryManager!);
    }
}
