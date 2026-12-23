using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PlumJsonAnimator.Common.Constants.Command;
using PlumJsonAnimator.Common.Converters;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.Attachments;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Services;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace PlumJsonAnimator.ViewModels;

public partial class AttachmentInfoViewModel : ReactiveObject
{
    public Attachment? CurrentAttachment
    {
        get => MainEntitiesState.SelectedItem as Attachment;
        set
        {
            if (value is null)
            {
                MainEntitiesState.SelectedItem = null;
                this.RaisePropertyChanged(nameof(CurrentAttachment));
                return;
            }

            if (value is Attachment attachment && MainEntitiesState.SelectedItem != attachment)
            {
                MainEntitiesState.SelectedItem = (IPresentableItem?)attachment;
                this.RaisePropertyChanged(nameof(CurrentAttachment));
            }
        }
    }

    public ObservableCollection<Slot> Slots => MainEntitiesState.CurrentProject.Slots;
    private Slot? _selectedSlot = null;
    public Slot? SelectedSlot
    {
        get => _selectedSlot;
        set
        {
            if (_selectedSlot != value)
            {
                this.RaiseAndSetIfChanged(ref _selectedSlot, value);
            }
        }
    }

    public ObservableCollection<Skin> Skins => MainEntitiesState.CurrentProject.Skins;
    private Skin? _selectedSkin = null;
    public Skin? SelectedSkin
    {
        get => _selectedSkin;
        set
        {
            if (_selectedSkin != value)
            {
                this.RaiseAndSetIfChanged(ref _selectedSkin, value);
            }
        }
    }

    [Reactive]
    public string Type { get; set; }

    [Reactive]
    public object? CurrentAttachmentProperties { get; set; } = null;

    public ICommand OpenSlot { get; }

    public readonly MainEntitiesState MainEntitiesState;
    private readonly HistoryManager _historyManager;

    public AttachmentInfoViewModel(
        MainEntitiesState mainEntitiesState,
        HistoryManager historyManager,
        AttachmentTypeConverter attachmentTypeConverter,
        Slot selectedSlot
    )
    {
        MainEntitiesState = mainEntitiesState;
        _historyManager = historyManager;

        Type = attachmentTypeConverter.GetAttachmentTypeString(CurrentAttachment!.AttachmentType);
        SelectedSlot = selectedSlot;
        SelectedSkin = Skins.FirstOrDefault(s => s == MainEntitiesState.CurrentProject.CurrentSkin);
        CurrentAttachmentProperties = CurrentAttachment.CreateInfoPanel();

        OpenSlot = new Command(_ =>
        {
            MainEntitiesState.SelectedItem = SelectedSlot;
        });
    }
}
