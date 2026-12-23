using PlumJsonAnimator.Common.Commands;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Constants.Command;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Services;
using ReactiveUI;

namespace PlumJsonAnimator.ViewModels;

public partial class BoneInfoViewModel : ReactiveObject
{
    public Bone? CurrentBone
    {
        get => MainEntitiesState.SelectedItem as Bone;
        set
        {
            if (value is null)
            {
                MainEntitiesState.SelectedItem = null;
                this.RaisePropertyChanged(nameof(CurrentBone));
                return;
            }

            if (value is Bone bone && MainEntitiesState.SelectedItem != bone)
            {
                MainEntitiesState.SelectedItem = (IPresentableItem?)bone;
                bone.UpdateSlots(MainEntitiesState.CurrentProject.CurrentSkin);
                this.RaisePropertyChanged(nameof(CurrentBone));
            }
        }
    }

    private Slot? _selectedSlot;
    public Slot? SelectedSlot
    {
        get => _selectedSlot;
        set => this.RaiseAndSetIfChanged(ref _selectedSlot, value);
    }

    public System.Windows.Input.ICommand AddSlot { get; }
    public System.Windows.Input.ICommand DeleteSlot { get; }
    public System.Windows.Input.ICommand RenameSlot { get; }
    public System.Windows.Input.ICommand OpenAttachment { get; }

    public MainEntitiesState MainEntitiesState { get; }
    private readonly HistoryManager _historyManager;

    public BoneInfoViewModel(MainEntitiesState mainEntitiesState, HistoryManager historyManager)
    {
        MainEntitiesState = mainEntitiesState;
        _historyManager = historyManager;

        AddSlot = new Command(_ =>
        {
            if (MainEntitiesState.SelectedItem is Bone bone)
            {
                Slot s = new Slot(
                    MainEntitiesState.CurrentProject.CurrentAnimation,
                    $"slot{Counter.GenerateNamePostfix()}",
                    bone
                );
                AddSlotCommand addSlotCommand = new AddSlotCommand(
                    MainEntitiesState.CurrentProject,
                    s,
                    bone
                );
                _historyManager.DoCommand(addSlotCommand);
            }
        });

        DeleteSlot = new Command(execute: _ =>
        {
            if (MainEntitiesState.SelectedItem is Bone bone && SelectedSlot is Slot slot)
            {
                _historyManager.DoCommand(
                    new DeleteSlotCommand(MainEntitiesState.CurrentProject, slot, bone)
                );
            }
        });

        OpenAttachment = new Command(execute: _ =>
        {
            MainEntitiesState.SelectedItem = SelectedSlot;
            MainEntitiesState.SelectedItem = SelectedSlot?.CurrentAttachment;
        });
    }
}
