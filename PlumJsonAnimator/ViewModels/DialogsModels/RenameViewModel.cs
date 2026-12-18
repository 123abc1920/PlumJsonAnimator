using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Models.Common;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Services;
using PlumJsonAnimator.Common.States;

namespace PlumJsonAnimator.ViewModels;

public partial class RenameViewModel : ViewModelBase
{
    public IRenamable? RenamableObject { get; set; } = null;

    public RenameViewModel(
        GlobalState globalState,
        Dialogs dialogs,
        AppSettings appSettings,
        LocalizationService localizationService,
        ImageExporter imageExporter,
        ViewModelFactory viewModelFactory,
        PlumApp plumApp
    )
        : base(
            globalState,
            dialogs,
            appSettings,
            localizationService,
            imageExporter,
            viewModelFactory,
            plumApp
        ) { }
}
