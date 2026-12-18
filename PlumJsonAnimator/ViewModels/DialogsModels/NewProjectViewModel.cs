using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Models.Common;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Services;
using PlumJsonAnimator.Common.States;

namespace PlumJsonAnimator.ViewModels;

// TODO: rename dialogs localization
public partial class NewProjectViewModel : ViewModelBase
{
    public NewProjectViewModel(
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

    public bool NewProject(string? projectName, string? projectPath)
    {
        return PlumApp.NewProject(projectName, projectPath);
    }
}
