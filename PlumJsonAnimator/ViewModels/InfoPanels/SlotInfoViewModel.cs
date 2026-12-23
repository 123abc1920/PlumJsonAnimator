using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Constants.Command;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.Attachments;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Services;
using ReactiveUI;

namespace PlumJsonAnimator.ViewModels;

public partial class SlotInfoViewModel : ReactiveObject
{
    public Slot? CurrentSlot
    {
        get => MainEntitiesState.SelectedItem as Slot;
        set
        {
            if (value is null)
            {
                MainEntitiesState.SelectedItem = null;
                this.RaisePropertyChanged(nameof(CurrentSlot));
                return;
            }

            if (value is Slot slot && MainEntitiesState.SelectedItem != slot)
            {
                MainEntitiesState.SelectedItem = (IPresentableItem?)slot;
                this.RaisePropertyChanged(nameof(CurrentSlot));
            }
        }
    }

    public ObservableCollection<Bone> Bones => MainEntitiesState.CurrentProject.MainSkeleton.Bones;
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

    public MainEntitiesState MainEntitiesState { get; }
    private readonly HistoryManager _historyManager;
    private readonly AttachmentFactory _attachmentFactory;

    public SlotInfoViewModel(
        MainEntitiesState mainEntitiesState,
        HistoryManager historyManager,
        AttachmentFactory attachmentFactory
    )
    {
        MainEntitiesState = mainEntitiesState;
        _historyManager = historyManager;
        _attachmentFactory = attachmentFactory;

        SelectedBone = Bones.FirstOrDefault(b => b == CurrentSlot.BoundedBone);
        SelectedAttachment = CurrentSlot.CurrentAttachment;

        OpenBone = new Command(_ =>
        {
            MainEntitiesState.SelectedItem = SelectedBone;
        });
        OpenAttachment = new Command(_ =>
        {
            MainEntitiesState.SelectedItem = SelectedAttachment;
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
                        CurrentProject = MainEntitiesState.CurrentProject,
                    }
                );
                MainEntitiesState.CurrentProject?.CurrentSkin.BindSlotAttachment(
                    CurrentSlot,
                    SelectedAttachment
                );
            }
        });
        DeleteAttachment = new Command(_ =>
        {
            SelectedAttachment = null;
            MainEntitiesState.CurrentProject?.CurrentSkin.DeleteAttachment(CurrentSlot);
            CurrentSlot.CurrentAttachment = null;
        });
    }
}
