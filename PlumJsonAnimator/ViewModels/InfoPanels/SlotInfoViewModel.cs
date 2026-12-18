using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Constants.Command;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Models.Attachments;
using PlumJsonAnimator.Services;
using ReactiveUI;

namespace PlumJsonAnimator.ViewModels;

public partial class SlotInfoViewModel : ReactiveObject
{
    public Slot? CurrentSlot
    {
        get => GlobalState.SelectedItem as Slot;
        set
        {
            if (value is null)
            {
                GlobalState.SelectedItem = null;
                this.RaisePropertyChanged(nameof(CurrentSlot));
                return;
            }

            if (value is Slot slot && GlobalState.SelectedItem != slot)
            {
                GlobalState.SelectedItem = (IPresentableItem?)slot;
                this.RaisePropertyChanged(nameof(CurrentSlot));
            }
        }
    }

    public ObservableCollection<Bone> Bones => GlobalState.CurrentProject.MainSkeleton.Bones;
    private Bone? _selectedBone = null;
    public Bone? SelectedBone
    {
        get => _selectedBone;
        set
        {
            if (_selectedBone != value)
            {
                this.RaiseAndSetIfChanged(ref _selectedBone, value);
                CurrentSlot.BoundedBone = value;
            }
        }
    }

    private Attachment? _selectedAttachment;
    public Attachment? SelectedAttachment
    {
        get => _selectedAttachment;
        set => this.RaiseAndSetIfChanged(ref _selectedAttachment, value);
    }

    public ICommand OpenBone { get; }
    public ICommand OpenAttachment { get; }
    public ICommand AddAttachment { get; }
    public ICommand DeleteAttachment { get; }

    public readonly GlobalState GlobalState;
    private readonly HistoryManager _historyManager;
    private readonly AttachmentFactory _attachmentFactory;

    public SlotInfoViewModel(
        GlobalState globalState,
        HistoryManager historyManager,
        AttachmentFactory attachmentFactory
    )
    {
        GlobalState = globalState;
        _historyManager = historyManager;
        _attachmentFactory = attachmentFactory;

        SelectedBone = Bones.FirstOrDefault(b => b == CurrentSlot.BoundedBone);
        SelectedAttachment = CurrentSlot.CurrentAttachment;

        OpenBone = new Command(_ =>
        {
            GlobalState.SelectedItem = SelectedBone;
        });
        OpenAttachment = new Command(_ =>
        {
            GlobalState.SelectedItem = SelectedAttachment;
        });
        AddAttachment = new Command(parameter =>
        {
            if (parameter is AttachmentTypes type)
            {
                SelectedAttachment = _attachmentFactory.CreateAttachmentByType(
                    type,
                    new AttachmentDTO()
                    {
                        Name = $"attachment{Counter.GenerateNamePostfix()}",
                        CurrentProject = GlobalState.CurrentProject,
                    }
                );
                GlobalState.CurrentProject?.CurrentSkin.BindSlotAttachment(
                    CurrentSlot,
                    SelectedAttachment
                );
            }
        });
        DeleteAttachment = new Command(_ =>
        {
            SelectedAttachment = null;
            GlobalState.CurrentProject?.CurrentSkin.DeleteAttachment(CurrentSlot);
            CurrentSlot.CurrentAttachment = null;
        });
    }
}
